-- 04_procedures.sql
-- Stored procedures for actions with several steps that must all happen or none (hold, pay, cancel, create screening...).
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.

USE CinemaDB;
GO

-- ===== Cancel booking =====
-- Cancels a whole booking, by the customer who owns it or by a clerk or admin.
-- Allowed only before the screening starts and if no ticket of the booking is used.
-- In one transaction: booking -> CANCELLED, tickets -> VOID, seats freed,
-- a refund for the successful payment (if any), and an audit row when staff cancel.
-- Example: EXEC sp_CancelBooking @BookingID = 5, @ActorAccountID = 3;
CREATE PROCEDURE sp_CancelBooking
    @BookingID      INT,
    @ActorAccountID INT
AS
BEGIN
    DECLARE @Status NVARCHAR(10), @CustomerID INT, @StartsAt DATETIME;
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @PaymentID INT, @PaidAmount DECIMAL(10,2);

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Read the booking and its screening time
        SELECT @Status = b.Status, @CustomerID = b.CustomerAccountID, @StartsAt = s.StartsAt
        FROM Booking b
        JOIN Screening s ON b.ScreeningID = s.ScreeningID
        WHERE b.BookingID = @BookingID;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;

        -- Checks
        IF @Status IS NULL
            THROW 50001, 'Booking not found.', 1;
        IF @ActorRole IS NULL
            THROW 50002, 'Account not found or not active.', 1;
        IF @ActorRole = 'CUSTOMER' AND (@CustomerID IS NULL OR @CustomerID <> @ActorAccountID)
            THROW 50003, 'You can only cancel your own bookings.', 1;
        IF @Status NOT IN ('PENDING', 'CONFIRMED')
            THROW 50004, 'This booking is already cancelled or expired.', 1;
        IF @StartsAt <= GETDATE()
            THROW 50005, 'The screening has already started, so the booking cannot be cancelled.', 1;
        IF EXISTS (SELECT * FROM Ticket WHERE BookingID = @BookingID AND Status = 'USED')
            THROW 50006, 'A ticket of this booking was already used, so it cannot be cancelled.', 1;

        -- The successful payment, if the booking was paid
        SELECT @PaymentID = PaymentID, @PaidAmount = Amount
        FROM Payment
        WHERE BookingID = @BookingID AND Status = 'SUCCEEDED';

        UPDATE Booking SET Status = 'CANCELLED' WHERE BookingID = @BookingID;

        UPDATE Ticket SET Status = 'VOID' WHERE BookingID = @BookingID;

        -- Free the seats. A seat that was marked damaged meanwhile goes to BLOCKED instead.
        UPDATE SeatAllocation
        SET Status = 'BLOCKED', BookingID = NULL, HoldExpiresAt = NULL
        WHERE BookingID = @BookingID
          AND SeatID IN (SELECT SeatID FROM Seat WHERE IsUsable = 0);

        UPDATE SeatAllocation
        SET Status = 'AVAILABLE', BookingID = NULL, HoldExpiresAt = NULL
        WHERE BookingID = @BookingID;

        -- Full refund of the successful payment. An unpaid booking has nothing to refund.
        IF @PaymentID IS NOT NULL
            INSERT INTO Refund (PaymentID, Amount) VALUES (@PaymentID, @PaidAmount);

        -- Staff cancellations are written to the audit log
        IF @ActorRole IN ('CLERK', 'ADMIN')
            INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
            VALUES (@ActorAccountID, 'BOOKING_CANCELLED', 'BOOKING', @BookingID,
                    'Status=' + @Status,
                    'Status=CANCELLED, Refund=' + ISNULL(CAST(@PaidAmount AS NVARCHAR(20)), '0.00'));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Hold seats =====
-- Holds seats of one screening for 10 minutes and makes a PENDING booking. All seats or none.
-- Used online (customer books for themself) and at the counter (clerk sells to a registered customer or a walk-in).
--   Online:             @CustomerAccountID set, @SoldByAccountID NULL
--   Counter, registered: @CustomerAccountID and @SoldByAccountID set
--   Counter, walk-in:    @WalkInName, @WalkInPhone and @SoldByAccountID set
-- @SeatIDs is a comma separated list of SeatIDs, e.g. '12,13,14'.
-- The promo code is only checked for being active and in its dates here; the usage limit is checked when paying.
-- Returns the new BookingID.
-- Example: EXEC sp_HoldSeats @ScreeningID = 10, @SeatIDs = '5,6', @CustomerAccountID = 7, @SoldByAccountID = NULL,
--                            @WalkInName = NULL, @WalkInPhone = NULL, @PromoCode = NULL;
CREATE PROCEDURE sp_HoldSeats
    @ScreeningID       INT,
    @SeatIDs           NVARCHAR(1000),
    @CustomerAccountID INT,
    @SoldByAccountID   INT,
    @WalkInName        NVARCHAR(100),
    @WalkInPhone       NVARCHAR(20),
    @PromoCode         NVARCHAR(30)
AS
BEGIN
    DECLARE @Status NVARCHAR(10), @StartsAt DATETIME;
    DECLARE @PromotionID INT;
    DECLARE @SeatCount INT, @HeldCount INT;
    DECLARE @NewBookingID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Lock the screening, so two holds on it run one after the other
        SELECT @Status = Status, @StartsAt = StartsAt
        FROM Screening WITH (UPDLOCK, HOLDLOCK)
        WHERE ScreeningID = @ScreeningID;

        IF @Status IS NULL
            THROW 50070, 'Screening not found.', 1;
        IF @Status <> 'SCHEDULED' OR @StartsAt <= GETDATE()
            THROW 50071, 'This screening is cancelled or has already started.', 1;

        SELECT @SeatCount = COUNT(*) FROM STRING_SPLIT(@SeatIDs, ',');
        IF @SeatCount = 0
            THROW 50072, 'Please choose at least one seat.', 1;

        -- Promo code (optional)
        IF @PromoCode IS NOT NULL AND @PromoCode <> ''
        BEGIN
            SELECT @PromotionID = PromotionID
            FROM Promotion
            WHERE Code = @PromoCode AND IsActive = 1
              AND GETDATE() BETWEEN ValidFrom AND ValidTo;

            IF @PromotionID IS NULL
                THROW 50073, 'This promo code is not valid.', 1;
        END

        -- Free the seats of this screening whose 10 minutes are over (their booking becomes EXPIRED).
        -- A seat that was marked damaged meanwhile goes to BLOCKED.
        UPDATE Booking
        SET Status = 'EXPIRED'
        WHERE Status = 'PENDING'
          AND BookingID IN (SELECT BookingID FROM SeatAllocation
                            WHERE ScreeningID = @ScreeningID AND Status = 'HELD' AND HoldExpiresAt < GETDATE());

        UPDATE sa
        SET sa.Status = CASE WHEN se.IsUsable = 1 THEN 'AVAILABLE' ELSE 'BLOCKED' END,
            sa.BookingID = NULL, sa.HoldExpiresAt = NULL
        FROM SeatAllocation sa
        JOIN Seat se ON sa.SeatID = se.SeatID
        WHERE sa.ScreeningID = @ScreeningID AND sa.Status = 'HELD' AND sa.HoldExpiresAt < GETDATE();

        -- The booking. The table's CHECK makes sure it is either a customer or a walk-in sold by a clerk.
        INSERT INTO Booking (ScreeningID, CustomerAccountID, SoldByAccountID, PromotionID, WalkInName, WalkInPhone)
        VALUES (@ScreeningID, @CustomerAccountID, @SoldByAccountID, @PromotionID, @WalkInName, @WalkInPhone);

        SET @NewBookingID = SCOPE_IDENTITY();

        -- Hold the chosen seats, only the ones that are still AVAILABLE
        UPDATE SeatAllocation
        SET Status = 'HELD', BookingID = @NewBookingID, HoldExpiresAt = DATEADD(MINUTE, 10, GETDATE())
        WHERE ScreeningID = @ScreeningID
          AND Status = 'AVAILABLE'
          AND SeatID IN (SELECT CAST(value AS INT) FROM STRING_SPLIT(@SeatIDs, ','));

        SET @HeldCount = @@ROWCOUNT;

        -- All or none: if someone else took a seat first, undo everything
        IF @HeldCount <> @SeatCount
            THROW 50074, 'Some of the chosen seats were just taken. Please choose again.', 1;

        COMMIT TRANSACTION;

        SELECT @NewBookingID AS BookingID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Create screening =====
-- Schedules a screening for a published movie in an auditorium that has usable seats.
-- Rejects overlapping SCHEDULED screenings in the same auditorium (back-to-back is allowed).
-- Creates one SeatAllocation row per physical seat (AVAILABLE if usable, BLOCKED if damaged).
-- Example: EXEC sp_CreateScreening @MovieID = 1, @AuditoriumID = 1, @StartsAt = '2026-12-20 18:00', @Format = '2D', @BasePrice = 120;
CREATE PROCEDURE sp_CreateScreening
    @MovieID      INT,
    @AuditoriumID INT,
    @StartsAt     DATETIME,
    @Format       NVARCHAR(4),
    @BasePrice    DECIMAL(10,2)
AS
BEGIN
    DECLARE @DurationMinutes INT, @IsPublished BIT;
    DECLARE @HallExists INT;
    DECLARE @EndsAt DATETIME;
    DECLARE @NewScreeningID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @BasePrice < 0
            THROW 50010, 'Base price cannot be negative.', 1;
        IF @Format NOT IN ('2D', '3D', 'IMAX')
            THROW 50011, 'Format must be 2D, 3D or IMAX.', 1;
        IF @StartsAt <= GETDATE()
            THROW 50012, 'Screening start time must be in the future.', 1;

        SELECT @DurationMinutes = DurationMinutes, @IsPublished = IsPublished
        FROM Movie
        WHERE MovieID = @MovieID;

        IF @DurationMinutes IS NULL
            THROW 50013, 'Movie not found.', 1;
        IF @IsPublished = 0
            THROW 50014, 'Only published movies can be scheduled.', 1;

        -- Lock the auditorium row so concurrent scheduling cannot create overlapping screenings
        SELECT @HallExists = AuditoriumID
        FROM Auditorium WITH (UPDLOCK, HOLDLOCK)
        WHERE AuditoriumID = @AuditoriumID;

        IF @HallExists IS NULL
            THROW 50015, 'Auditorium not found.', 1;

        IF NOT EXISTS (SELECT 1 FROM Seat WHERE AuditoriumID = @AuditoriumID AND IsUsable = 1)
            THROW 50016, 'This auditorium has no usable seats.', 1;

        SET @EndsAt = DATEADD(MINUTE, @DurationMinutes, @StartsAt);

        IF EXISTS (
            SELECT 1
            FROM Screening WITH (UPDLOCK, HOLDLOCK)
            WHERE AuditoriumID = @AuditoriumID
              AND Status = 'SCHEDULED'
              AND StartsAt < @EndsAt
              AND EndsAt > @StartsAt
        )
            THROW 50017, 'This screening overlaps with another scheduled screening in the same auditorium.', 1;

        INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
        VALUES (@MovieID, @AuditoriumID, @StartsAt, @EndsAt, @Format, @BasePrice);

        SET @NewScreeningID = SCOPE_IDENTITY();

        INSERT INTO SeatAllocation (ScreeningID, SeatID, Status)
        SELECT @NewScreeningID, SeatID,
               CASE WHEN IsUsable = 1 THEN 'AVAILABLE' ELSE 'BLOCKED' END
        FROM Seat
        WHERE AuditoriumID = @AuditoriumID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Cancel screening =====
-- Cancels a future SCHEDULED screening: blocks all its seats, cancels all its bookings,
-- voids all their tickets (including USED tickets), refunds all unrefunded succeeded payments,
-- and writes an AuditLog row in the same transaction.
-- Example: EXEC sp_CancelScreening @ScreeningID = 10, @ActorAccountID = 1;
CREATE PROCEDURE sp_CancelScreening
    @ScreeningID    INT,
    @ActorAccountID INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @Status NVARCHAR(10), @StartsAt DATETIME;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role
        FROM Account
        WHERE AccountID = @ActorAccountID AND IsActive = 1;

        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50020, 'Only an active administrator can cancel a screening.', 1;

        SELECT @Status = Status, @StartsAt = StartsAt
        FROM Screening WITH (UPDLOCK, HOLDLOCK)
        WHERE ScreeningID = @ScreeningID;

        IF @Status IS NULL
            THROW 50021, 'Screening not found.', 1;
        IF @Status = 'CANCELLED'
            THROW 50022, 'This screening is already cancelled.', 1;
        IF @StartsAt <= GETDATE()
            THROW 50023, 'Only future screenings can be cancelled.', 1;

        UPDATE Screening
        SET Status = 'CANCELLED'
        WHERE ScreeningID = @ScreeningID;

        UPDATE SeatAllocation
        SET Status = 'BLOCKED', BookingID = NULL, HoldExpiresAt = NULL
        WHERE ScreeningID = @ScreeningID;

        UPDATE Booking
        SET Status = 'CANCELLED'
        WHERE ScreeningID = @ScreeningID
          AND Status IN ('PENDING', 'CONFIRMED');

        -- Clear UsedAt and ValidatedByAccountID as well to satisfy the Ticket status CHECK constraint
        UPDATE Ticket
        SET Status = 'VOID', UsedAt = NULL, ValidatedByAccountID = NULL
        WHERE BookingID IN (SELECT BookingID FROM Booking WHERE ScreeningID = @ScreeningID)
          AND Status <> 'VOID';

        INSERT INTO Refund (PaymentID, Amount)
        SELECT p.PaymentID, p.Amount
        FROM Payment p
        JOIN Booking b ON p.BookingID = b.BookingID
        WHERE b.ScreeningID = @ScreeningID
          AND p.Status = 'SUCCEEDED'
          AND NOT EXISTS (SELECT 1 FROM Refund r WHERE r.PaymentID = p.PaymentID);

        INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
        VALUES (@ActorAccountID, 'SCREENING_CANCELLED', 'SCREENING', @ScreeningID,
                'Status=SCHEDULED', 'Status=CANCELLED');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Damaged / repaired seats & adding seats =====
-- Marks a seat damaged (IsUsable = 0) or repaired (IsUsable = 1) and updates future SCHEDULED screenings.
-- Held or sold seats remain untouched; past screenings are never modified.
-- Example: EXEC sp_SetSeatUsability @SeatID = 8, @IsUsable = 1;
CREATE PROCEDURE sp_SetSeatUsability
    @SeatID   INT,
    @IsUsable BIT
AS
BEGIN
    DECLARE @CurrentUsable BIT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @CurrentUsable = IsUsable
        FROM Seat WITH (UPDLOCK, HOLDLOCK)
        WHERE SeatID = @SeatID;

        IF @CurrentUsable IS NULL
            THROW 50030, 'Seat not found.', 1;

        UPDATE Seat
        SET IsUsable = @IsUsable
        WHERE SeatID = @SeatID;

        IF @IsUsable = 0
        BEGIN
            UPDATE sa
            SET sa.Status = 'BLOCKED'
            FROM SeatAllocation sa
            JOIN Screening sc ON sa.ScreeningID = sc.ScreeningID
            WHERE sa.SeatID = @SeatID
              AND sa.Status = 'AVAILABLE'
              AND sc.Status = 'SCHEDULED'
              AND sc.StartsAt > GETDATE();
        END
        ELSE
        BEGIN
            UPDATE sa
            SET sa.Status = 'AVAILABLE'
            FROM SeatAllocation sa
            JOIN Screening sc ON sa.ScreeningID = sc.ScreeningID
            WHERE sa.SeatID = @SeatID
              AND sa.Status = 'BLOCKED'
              AND sc.Status = 'SCHEDULED'
              AND sc.StartsAt > GETDATE();
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Adds a physical seat to an auditorium and creates AVAILABLE allocations for future scheduled screenings.
CREATE PROCEDURE sp_AddSeat
    @AuditoriumID INT,
    @CategoryID   INT,
    @RowLabel     NVARCHAR(3),
    @SeatNumber   INT
AS
BEGIN
    DECLARE @NewSeatID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @SeatNumber <= 0
            THROW 50031, 'Seat number must be greater than 0.', 1;

        INSERT INTO Seat (AuditoriumID, CategoryID, RowLabel, SeatNumber, IsUsable)
        VALUES (@AuditoriumID, @CategoryID, UPPER(LTRIM(RTRIM(@RowLabel))), @SeatNumber, 1);

        SET @NewSeatID = SCOPE_IDENTITY();

        INSERT INTO SeatAllocation (ScreeningID, SeatID, Status)
        SELECT ScreeningID, @NewSeatID, 'AVAILABLE'
        FROM Screening
        WHERE AuditoriumID = @AuditoriumID
          AND Status = 'SCHEDULED'
          AND StartsAt > GETDATE();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Audited admin price & promotion updates =====

-- Updates a scheduled screening's BasePrice and writes an AuditLog entry.
CREATE PROCEDURE sp_UpdateScreeningBasePrice
    @ScreeningID    INT,
    @NewBasePrice   DECIMAL(10,2),
    @ActorAccountID INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @OldPrice DECIMAL(10,2), @Status NVARCHAR(10);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50040, 'Only an active administrator can change screening prices.', 1;

        IF @NewBasePrice < 0
            THROW 50041, 'Base price cannot be negative.', 1;

        SELECT @OldPrice = BasePrice, @Status = Status
        FROM Screening WITH (UPDLOCK, HOLDLOCK)
        WHERE ScreeningID = @ScreeningID;

        IF @Status IS NULL
            THROW 50042, 'Screening not found.', 1;
        IF @Status = 'CANCELLED'
            THROW 50043, 'Cannot change the price of a cancelled screening.', 1;

        UPDATE Screening
        SET BasePrice = @NewBasePrice
        WHERE ScreeningID = @ScreeningID;

        IF @OldPrice <> @NewBasePrice
            INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
            VALUES (@ActorAccountID, 'PRICE_CHANGED', 'SCREENING', @ScreeningID,
                    'BasePrice=' + CAST(@OldPrice AS NVARCHAR(20)),
                    'BasePrice=' + CAST(@NewBasePrice AS NVARCHAR(20)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Updates a seat category's name and surcharge, auditing surcharge changes.
CREATE PROCEDURE sp_UpdateSeatCategory
    @CategoryID     INT,
    @Name           NVARCHAR(50),
    @NewSurcharge   DECIMAL(10,2),
    @ActorAccountID INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @OldSurcharge DECIMAL(10,2);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50044, 'Only an active administrator can update seat categories.', 1;

        IF @NewSurcharge < 0
            THROW 50045, 'Surcharge cannot be negative.', 1;

        SELECT @OldSurcharge = Surcharge
        FROM SeatCategory WITH (UPDLOCK, HOLDLOCK)
        WHERE CategoryID = @CategoryID;

        IF @OldSurcharge IS NULL
            THROW 50046, 'Seat category not found.', 1;

        UPDATE SeatCategory
        SET Name = @Name, Surcharge = @NewSurcharge
        WHERE CategoryID = @CategoryID;

        IF @OldSurcharge <> @NewSurcharge
            INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
            VALUES (@ActorAccountID, 'PRICE_CHANGED', 'SEAT_CATEGORY', @CategoryID,
                    'Surcharge=' + CAST(@OldSurcharge AS NVARCHAR(20)),
                    'Surcharge=' + CAST(@NewSurcharge AS NVARCHAR(20)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Creates a pricing rule and logs it in AuditLog.
CREATE PROCEDURE sp_CreatePricingRule
    @Name             NVARCHAR(100),
    @ValidFrom        DATE,
    @ValidTo          DATE,
    @TimeFrom         TIME,
    @TimeTo           TIME,
    @DayType          NVARCHAR(7),
    @Format           NVARCHAR(4),
    @AdjustmentAmount DECIMAL(10,2),
    @ActorAccountID   INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @NewRuleID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50050, 'Only an active administrator can create pricing rules.', 1;

        IF @ValidTo <= @ValidFrom
            THROW 50051, 'Valid To date must be after Valid From date.', 1;
        IF (@TimeFrom IS NULL AND @TimeTo IS NOT NULL) OR (@TimeFrom IS NOT NULL AND @TimeTo IS NULL)
            THROW 50052, 'Both Time From and Time To must be set, or both left empty.', 1;
        IF @TimeFrom IS NOT NULL AND @TimeTo <= @TimeFrom
            THROW 50053, 'Time To must be after Time From (split overnight rules into two).', 1;

        INSERT INTO PricingRule (Name, ValidFrom, ValidTo, TimeFrom, TimeTo, DayType, Format, AdjustmentAmount, IsActive)
        VALUES (@Name, @ValidFrom, @ValidTo, @TimeFrom, @TimeTo, @DayType, @Format, @AdjustmentAmount, 1);

        SET @NewRuleID = SCOPE_IDENTITY();

        INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
        VALUES (@ActorAccountID, 'PRICE_CHANGED', 'PRICING_RULE', @NewRuleID,
                NULL,
                'Name=' + @Name + ', AdjustmentAmount=' + CAST(@AdjustmentAmount AS NVARCHAR(20)) + ', IsActive=1');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Updates a pricing rule and logs the change in AuditLog.
CREATE PROCEDURE sp_UpdatePricingRule
    @RuleID           INT,
    @Name             NVARCHAR(100),
    @ValidFrom        DATE,
    @ValidTo          DATE,
    @TimeFrom         TIME,
    @TimeTo           TIME,
    @DayType          NVARCHAR(7),
    @Format           NVARCHAR(4),
    @AdjustmentAmount DECIMAL(10,2),
    @IsActive         BIT,
    @ActorAccountID   INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @OldAdj DECIMAL(10,2), @OldActive BIT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50054, 'Only an active administrator can update pricing rules.', 1;

        IF @ValidTo <= @ValidFrom
            THROW 50051, 'Valid To date must be after Valid From date.', 1;
        IF (@TimeFrom IS NULL AND @TimeTo IS NOT NULL) OR (@TimeFrom IS NOT NULL AND @TimeTo IS NULL)
            THROW 50052, 'Both Time From and Time To must be set, or both left empty.', 1;
        IF @TimeFrom IS NOT NULL AND @TimeTo <= @TimeFrom
            THROW 50053, 'Time To must be after Time From (split overnight rules into two).', 1;

        SELECT @OldAdj = AdjustmentAmount, @OldActive = IsActive
        FROM PricingRule WITH (UPDLOCK, HOLDLOCK)
        WHERE RuleID = @RuleID;

        IF @OldAdj IS NULL
            THROW 50055, 'Pricing rule not found.', 1;

        UPDATE PricingRule
        SET Name = @Name, ValidFrom = @ValidFrom, ValidTo = @ValidTo,
            TimeFrom = @TimeFrom, TimeTo = @TimeTo, DayType = @DayType,
            Format = @Format, AdjustmentAmount = @AdjustmentAmount, IsActive = @IsActive
        WHERE RuleID = @RuleID;

        INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
        VALUES (@ActorAccountID, 'PRICE_CHANGED', 'PRICING_RULE', @RuleID,
                'AdjustmentAmount=' + CAST(@OldAdj AS NVARCHAR(20)) + ', IsActive=' + CAST(@OldActive AS NVARCHAR(1)),
                'AdjustmentAmount=' + CAST(@AdjustmentAmount AS NVARCHAR(20)) + ', IsActive=' + CAST(@IsActive AS NVARCHAR(1)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Creates a promotion code and logs it in AuditLog.
CREATE PROCEDURE sp_CreatePromotion
    @Code            NVARCHAR(30),
    @Occasion        NVARCHAR(100),
    @DiscountPercent DECIMAL(5,2),
    @ValidFrom       DATETIME,
    @ValidTo         DATETIME,
    @UsageLimit      INT,
    @ActorAccountID  INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @NewPromoID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50060, 'Only an active administrator can create promotions.', 1;

        IF @DiscountPercent <= 0 OR @DiscountPercent > 100
            THROW 50061, 'Discount percent must be between 0.01 and 100.', 1;
        IF @ValidTo <= @ValidFrom
            THROW 50062, 'Valid To must be after Valid From.', 1;
        IF @UsageLimit <= 0
            THROW 50063, 'Usage limit must be greater than 0.', 1;

        INSERT INTO Promotion (Code, Occasion, DiscountPercent, ValidFrom, ValidTo, UsageLimit, IsActive)
        VALUES (UPPER(LTRIM(RTRIM(@Code))), @Occasion, @DiscountPercent, @ValidFrom, @ValidTo, @UsageLimit, 1);

        SET @NewPromoID = SCOPE_IDENTITY();

        INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
        VALUES (@ActorAccountID, 'PROMOTION_CHANGED', 'PROMOTION', @NewPromoID,
                NULL,
                'Code=' + UPPER(LTRIM(RTRIM(@Code))) + ', Discount=' + CAST(@DiscountPercent AS NVARCHAR(10)) + '%, Limit=' + CAST(@UsageLimit AS NVARCHAR(10)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Updates a promotion code (preventing UsageLimit below paid uses) and logs it in AuditLog.
CREATE PROCEDURE sp_UpdatePromotion
    @PromotionID     INT,
    @Occasion        NVARCHAR(100),
    @DiscountPercent DECIMAL(5,2),
    @ValidFrom       DATETIME,
    @ValidTo         DATETIME,
    @UsageLimit      INT,
    @IsActive        BIT,
    @ActorAccountID  INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @UsedCount INT;
    DECLARE @OldDiscount DECIMAL(5,2), @OldLimit INT, @OldActive BIT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50064, 'Only an active administrator can update promotions.', 1;

        IF @DiscountPercent <= 0 OR @DiscountPercent > 100
            THROW 50061, 'Discount percent must be between 0.01 and 100.', 1;
        IF @ValidTo <= @ValidFrom
            THROW 50062, 'Valid To must be after Valid From.', 1;
        IF @UsageLimit <= 0
            THROW 50063, 'Usage limit must be greater than 0.', 1;

        SELECT @OldDiscount = DiscountPercent, @OldLimit = UsageLimit, @OldActive = IsActive
        FROM Promotion WITH (UPDLOCK, HOLDLOCK)
        WHERE PromotionID = @PromotionID;

        IF @OldLimit IS NULL
            THROW 50065, 'Promotion not found.', 1;

        -- A use = a booking with a successful payment. Refunds do not give the use back.
        SELECT @UsedCount = COUNT(*)
        FROM Booking b
        JOIN Payment p ON p.BookingID = b.BookingID
        WHERE b.PromotionID = @PromotionID
          AND p.Status = 'SUCCEEDED';

        IF @UsageLimit < @UsedCount
            THROW 50066, 'Usage limit cannot be lowered below the number of times the code has already been used.', 1;

        UPDATE Promotion
        SET Occasion = @Occasion, DiscountPercent = @DiscountPercent,
            ValidFrom = @ValidFrom, ValidTo = @ValidTo,
            UsageLimit = @UsageLimit, IsActive = @IsActive
        WHERE PromotionID = @PromotionID;

        INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
        VALUES (@ActorAccountID, 'PROMOTION_CHANGED', 'PROMOTION', @PromotionID,
                'Discount=' + CAST(@OldDiscount AS NVARCHAR(10)) + '%, Limit=' + CAST(@OldLimit AS NVARCHAR(10)) + ', IsActive=' + CAST(@OldActive AS NVARCHAR(1)),
                'Discount=' + CAST(@DiscountPercent AS NVARCHAR(10)) + '%, Limit=' + CAST(@UsageLimit AS NVARCHAR(10)) + ', IsActive=' + CAST(@IsActive AS NVARCHAR(1)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
