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

        -- Lock the screening: a second hold on it waits here until this one finishes,
        -- so two customers can't take the same seats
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

        -- Lock the hall: a second scheduling in it waits here until this one finishes,
        -- so two overlapping screenings can't both pass the overlap check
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
            FROM Screening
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
        FROM Screening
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
        FROM Seat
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
        FROM Screening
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
        FROM SeatCategory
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
        FROM PricingRule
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
        FROM Promotion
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

-- ===== Accounts (Member 2) =====
-- Deactivates a staff account (clerk or admin) and writes the audit row in the same transaction.
-- A deactivated account can no longer log in, but all its history stays.
-- Example: EXEC sp_DeactivateAccount @TargetAccountID = 3, @ActorAccountID = 1;
CREATE PROCEDURE sp_DeactivateAccount
    @TargetAccountID INT,
    @ActorAccountID  INT
AS
BEGIN
    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @TargetRole NVARCHAR(10), @TargetActive BIT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'ADMIN'
            THROW 50100, 'Only an active administrator can deactivate accounts.', 1;

        SELECT @TargetRole = Role, @TargetActive = IsActive
        FROM Account WITH (UPDLOCK, HOLDLOCK)
        WHERE AccountID = @TargetAccountID;

        IF @TargetRole IS NULL
            THROW 50101, 'Account not found.', 1;
        IF @TargetRole = 'CUSTOMER'
            THROW 50102, 'Only staff accounts (clerks and administrators) can be deactivated here.', 1;
        IF @TargetAccountID = @ActorAccountID
            THROW 50103, 'You cannot deactivate your own account.', 1;
        IF @TargetActive = 0
            THROW 50104, 'This account is already deactivated.', 1;

        -- The actor is an active admin and is not the target, so at least one active admin always remains.
        UPDATE Account SET IsActive = 0 WHERE AccountID = @TargetAccountID;

        INSERT INTO AuditLog (ActorAccountID, ActionType, TargetType, TargetReference, OldValue, NewValue)
        VALUES (@ActorAccountID, 'ACCOUNT_DEACTIVATED', 'ACCOUNT', @TargetAccountID, 'IsActive=1', 'IsActive=0');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Release expired holds (Member 2) =====
-- A checkout holds its seats for 10 minutes. When a hold runs out without payment:
-- the booking becomes EXPIRED and its seats become AVAILABLE again (BLOCKED if the seat was marked damaged).
-- Call it before any seat operation (hold seats, pay) so expired holds are never in the way.
-- It returns no rows, so callers can run it with ExecuteNonQuery.
-- Example: EXEC sp_ReleaseExpiredHolds;
CREATE PROCEDURE sp_ReleaseExpiredHolds
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Bookings still waiting for payment whose hold has run out
        UPDATE Booking
        SET Status = 'EXPIRED'
        WHERE Status = 'PENDING'
          AND BookingID IN (SELECT BookingID FROM SeatAllocation
                            WHERE Status = 'HELD' AND HoldExpiresAt <= GETDATE());

        -- Free every seat still held by an expired booking
        UPDATE sa
        SET sa.Status = CASE WHEN se.IsUsable = 0 THEN 'BLOCKED' ELSE 'AVAILABLE' END,
            sa.BookingID = NULL,
            sa.HoldExpiresAt = NULL
        FROM SeatAllocation sa
        JOIN Seat se    ON sa.SeatID = se.SeatID
        JOIN Booking b  ON sa.BookingID = b.BookingID
        WHERE sa.Status = 'HELD'
          AND b.Status = 'EXPIRED';

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Pay (Member 2) =====
-- Pays a PENDING booking whose seats are still held (simulated payment).
--   @ActorAccountID: the customer paying online, or the clerk taking the payment at the counter.
--   @Method:         CARD or CASH (cash only at the counter, by a clerk).
--   @CardApproved:   the simulated card result (1 = approved, 0 = declined). Ignored for cash.
--   @AcceptedTotal:  the total the user saw and agreed to pay.
--                    NULL = only get the price (a quote): the current total is saved on the booking
--                    and returned with Status QUOTED, nothing is charged. The payment form does this first.
--
-- The booking is priced again from the current prices (an unpaid booking is always re-quoted):
--   seat price = max(0, base price + seat surcharge + every matching pricing rule)
--   total      = sum(seat prices) - promo discount
-- If the total is not the one the user accepted (prices changed, or the promo code is no longer
-- available), nothing is charged: the new total is saved on the booking and the user is asked to accept it.
--
-- Declined card: only a FAILED payment row is saved. The seats stay held (the hold is not extended).
-- Approved:      in one transaction a ticket per seat (with its price breakdown saved on it),
--                the applied pricing rules, seats CONFIRMED, booking CONFIRMED, and a SUCCEEDED payment.
-- Only a PENDING booking can be paid, so a booking can never have two successful payments.
-- Returns one row: PaymentID, Status (QUOTED, SUCCEEDED or FAILED), Amount, Note (why the promo code was removed, if it was).
-- Example: EXEC sp_PayBooking @BookingID = 26, @ActorAccountID = 11, @Method = 'CARD', @CardApproved = 1, @AcceptedTotal = NULL;  -- quote
--          EXEC sp_PayBooking @BookingID = 26, @ActorAccountID = 11, @Method = 'CARD', @CardApproved = 1, @AcceptedTotal = 120;   -- pay
CREATE PROCEDURE sp_PayBooking
    @BookingID      INT,
    @ActorAccountID INT,
    @Method         NVARCHAR(4),
    @CardApproved   BIT,
    @AcceptedTotal  DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @Status NVARCHAR(10), @CustomerID INT, @PromotionID INT, @ScreeningID INT;
    DECLARE @StartsAt DATETIME, @Format NVARCHAR(4), @BasePrice DECIMAL(10,2), @ScreeningStatus NVARCHAR(10);
    DECLARE @DayType NVARCHAR(7), @RulesTotal DECIMAL(10,2);
    DECLARE @Subtotal DECIMAL(10,2), @Discount DECIMAL(10,2), @Total DECIMAL(10,2), @Remainder DECIMAL(10,2);
    DECLARE @PromoCode NVARCHAR(30), @Percent DECIMAL(5,2), @PromoActive BIT;
    DECLARE @PromoFrom DATETIME, @PromoTo DATETIME, @Limit INT, @Used INT;
    DECLARE @PromoProblem NVARCHAR(200), @Message NVARCHAR(400);
    DECLARE @RecordedBy INT, @PaymentID INT;

    -- The pricing rules that match this screening, and the price of every seat of the booking
    DECLARE @Rules TABLE (RuleID INT PRIMARY KEY, AdjustmentAmount DECIMAL(10,2));
    DECLARE @Seats TABLE (AllocationID INT PRIMARY KEY, Surcharge DECIMAL(10,2),
                          SeatPrice DECIMAL(10,2), ChargedPrice DECIMAL(10,2));

    -- Free holds that ran out first. This runs in its own transaction, so it is kept even if the payment is refused.
    EXEC sp_ReleaseExpiredHolds;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Who is paying
        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ActorAccountID AND IsActive = 1;
        IF @ActorRole IS NULL
            THROW 50110, 'Account not found or not active.', 1;
        IF @ActorRole NOT IN ('CUSTOMER', 'CLERK')
            THROW 50111, 'Payments are made by the customer online or by a clerk at the counter.', 1;
        IF @Method IS NULL OR @Method NOT IN ('CARD', 'CASH')
            THROW 50112, 'Payment method must be CARD or CASH.', 1;
        IF @Method = 'CASH' AND @ActorRole <> 'CLERK'
            THROW 50113, 'Cash is only accepted at the counter.', 1;

        -- Lock the booking so two payments for the same booking cannot run at the same time
        SELECT @Status = Status, @CustomerID = CustomerAccountID,
               @PromotionID = PromotionID, @ScreeningID = ScreeningID
        FROM Booking WITH (UPDLOCK, HOLDLOCK)
        WHERE BookingID = @BookingID;

        IF @Status IS NULL
            THROW 50114, 'Booking not found.', 1;
        IF @ActorRole = 'CUSTOMER' AND (@CustomerID IS NULL OR @CustomerID <> @ActorAccountID)
            THROW 50115, 'You can only pay for your own bookings.', 1;
        IF @Status = 'CONFIRMED'
            THROW 50116, 'This booking is already paid.', 1;
        IF @Status = 'EXPIRED'
            THROW 50117, 'The 10-minute seat hold has run out. Please choose the seats again.', 1;
        IF @Status <> 'PENDING'
            THROW 50118, 'This booking is cancelled.', 1;

        SELECT @StartsAt = StartsAt, @Format = Format, @BasePrice = BasePrice, @ScreeningStatus = Status
        FROM Screening
        WHERE ScreeningID = @ScreeningID;

        IF @ScreeningStatus <> 'SCHEDULED'
            THROW 50119, 'This screening was cancelled.', 1;
        IF @StartsAt <= GETDATE()
            THROW 50120, 'The screening has already started.', 1;

        -- Every seat of the booking must still be held, and no hold may have run out
        IF NOT EXISTS (SELECT * FROM SeatAllocation WHERE BookingID = @BookingID)
            THROW 50121, 'This booking has no seats.', 1;
        IF EXISTS (SELECT * FROM SeatAllocation
                   WHERE BookingID = @BookingID AND (Status <> 'HELD' OR HoldExpiresAt <= GETDATE()))
            THROW 50117, 'The 10-minute seat hold has run out. Please choose the seats again.', 1;

        -- ----- Price the booking again from the current prices -----

        -- Day type of the screening start: 1 Jan 1900 was a Monday, so 4 = Friday and 5 = Saturday
        IF DATEDIFF(DAY, '19000101', @StartsAt) % 7 IN (4, 5)
            SET @DayType = 'WEEKEND';
        ELSE
            SET @DayType = 'WEEKDAY';

        -- A rule matches when it is active, valid on the screening date, and every condition it sets matches.
        -- Date and time windows include their start and exclude their end.
        INSERT INTO @Rules (RuleID, AdjustmentAmount)
        SELECT RuleID, AdjustmentAmount
        FROM PricingRule
        WHERE IsActive = 1
          AND CAST(@StartsAt AS DATE) >= ValidFrom
          AND CAST(@StartsAt AS DATE) <  ValidTo
          AND (TimeFrom IS NULL OR (CAST(@StartsAt AS TIME) >= TimeFrom AND CAST(@StartsAt AS TIME) < TimeTo))
          AND (DayType IS NULL OR DayType = @DayType)
          AND (Format IS NULL OR Format = @Format);

        SELECT @RulesTotal = ISNULL(SUM(AdjustmentAmount), 0) FROM @Rules;

        -- Seat price = max(0, base price + seat surcharge + matching rules)
        INSERT INTO @Seats (AllocationID, Surcharge, SeatPrice)
        SELECT sa.AllocationID, c.Surcharge,
               CASE WHEN @BasePrice + c.Surcharge + @RulesTotal < 0 THEN 0
                    ELSE @BasePrice + c.Surcharge + @RulesTotal END
        FROM SeatAllocation sa
        JOIN Seat se        ON sa.SeatID = se.SeatID
        JOIN SeatCategory c ON se.CategoryID = c.CategoryID
        WHERE sa.BookingID = @BookingID;

        SELECT @Subtotal = SUM(SeatPrice) FROM @Seats;

        -- Promo code: lock it, then check that it is active, valid now, and under its usage limit.
        -- A use = a booking with a successful payment (refunds do not give the use back).
        SET @Discount = 0;
        IF @PromotionID IS NOT NULL
        BEGIN
            SELECT @PromoCode = Code, @Percent = DiscountPercent, @PromoActive = IsActive,
                   @PromoFrom = ValidFrom, @PromoTo = ValidTo, @Limit = UsageLimit
            FROM Promotion WITH (UPDLOCK, HOLDLOCK)
            WHERE PromotionID = @PromotionID;

            SELECT @Used = COUNT(*)
            FROM Booking b
            JOIN Payment p ON p.BookingID = b.BookingID
            WHERE b.PromotionID = @PromotionID AND p.Status = 'SUCCEEDED';

            IF @PromoActive = 0 OR GETDATE() < @PromoFrom OR GETDATE() > @PromoTo OR @Used >= @Limit
                SET @PromoProblem = 'The promo code ' + @PromoCode + ' is no longer available, so it was removed.';
            ELSE
                SET @Discount = ROUND(@Subtotal * @Percent / 100, 2);
        END

        SET @Total = @Subtotal - @Discount;

        -- Quote only: save the current price on the booking and return it. Nothing is charged.
        IF @AcceptedTotal IS NULL
        BEGIN
            UPDATE Booking
            SET PromotionID = CASE WHEN @PromoProblem IS NULL THEN PromotionID ELSE NULL END,
                DiscountAmount = @Discount,
                TotalAmount = @Total
            WHERE BookingID = @BookingID;

            COMMIT TRANSACTION;

            SELECT NULL AS PaymentID, 'QUOTED' AS Status, @Total AS Amount, @PromoProblem AS Note;
            RETURN;
        END

        -- The total changed since the user saw it: save the new quote and ask the user to accept it.
        -- COMMIT first, so the new quote is kept, then stop with a message.
        IF @PromoProblem IS NOT NULL OR @Total <> @AcceptedTotal
        BEGIN
            UPDATE Booking
            SET PromotionID = CASE WHEN @PromoProblem IS NULL THEN PromotionID ELSE NULL END,
                DiscountAmount = @Discount,
                TotalAmount = @Total
            WHERE BookingID = @BookingID;

            COMMIT TRANSACTION;

            SET @Message = ISNULL(@PromoProblem + ' ', 'The price has changed. ')
                         + 'The new total is ' + CAST(@Total AS NVARCHAR(20))
                         + ' EGP. Nothing was charged. Press Pay again to accept the new total.';
            THROW 50122, @Message, 1;
        END

        -- A counter payment records the clerk who took it; an online payment has none
        IF @ActorRole = 'CLERK'
            SET @RecordedBy = @ActorAccountID;

        -- ----- Declined card: save the failed attempt only -----
        IF @Method = 'CARD' AND @CardApproved = 0
        BEGIN
            INSERT INTO Payment (BookingID, RecordedByAccountID, Amount, Method, Status)
            VALUES (@BookingID, @RecordedBy, @Total, 'CARD', 'FAILED');
            SET @PaymentID = SCOPE_IDENTITY();

            COMMIT TRANSACTION;

            SELECT @PaymentID AS PaymentID, 'FAILED' AS Status, @Total AS Amount, NULL AS Note;
            RETURN;
        END

        -- ----- Approved: tickets, seats, booking and payment together -----

        -- Each ticket carries its share of the promo discount, in proportion to its seat price
        UPDATE @Seats
        SET ChargedPrice = CASE WHEN @Subtotal = 0 THEN 0 ELSE ROUND(SeatPrice * @Total / @Subtotal, 2) END;

        -- Rounding: put the few piastres left over on the most expensive ticket, so the tickets add up to the total
        SELECT @Remainder = @Total - SUM(ChargedPrice) FROM @Seats;
        UPDATE @Seats
        SET ChargedPrice = ChargedPrice + @Remainder
        WHERE AllocationID = (SELECT TOP 1 AllocationID FROM @Seats ORDER BY ChargedPrice DESC, AllocationID);

        -- One ticket per seat, with its price breakdown saved (never recomputed later)
        INSERT INTO Ticket (BookingID, AllocationID, BasePriceAtSale, SurchargeAtSale, ChargedPrice)
        SELECT @BookingID, AllocationID, @BasePrice, Surcharge, ChargedPrice
        FROM @Seats;

        -- The rules applied to every ticket, with their amount at the time of sale
        INSERT INTO TicketPricingRule (TicketID, RuleID, AppliedAmount)
        SELECT t.TicketID, r.RuleID, r.AdjustmentAmount
        FROM Ticket t
        CROSS JOIN @Rules r
        WHERE t.BookingID = @BookingID;

        UPDATE SeatAllocation
        SET Status = 'CONFIRMED', HoldExpiresAt = NULL
        WHERE BookingID = @BookingID;

        UPDATE Booking
        SET Status = 'CONFIRMED', DiscountAmount = @Discount, TotalAmount = @Total
        WHERE BookingID = @BookingID;

        INSERT INTO Payment (BookingID, RecordedByAccountID, Amount, Method, Status)
        VALUES (@BookingID, @RecordedBy, @Total, @Method, 'SUCCEEDED');
        SET @PaymentID = SCOPE_IDENTITY();

        -- Money check: Booking.TotalAmount = sum of its tickets = the successful payment
        IF (SELECT SUM(ChargedPrice) FROM Ticket WHERE BookingID = @BookingID) <> @Total
            THROW 50123, 'The ticket prices do not add up to the booking total, so nothing was charged.', 1;

        COMMIT TRANSACTION;

        SELECT @PaymentID AS PaymentID, 'SUCCEEDED' AS Status, @Total AS Amount, NULL AS Note;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ===== Ticket validation (Member 2) =====
-- A clerk admits a ticket at the door and marks it USED (once).
-- Admission opens 30 minutes before the start and closes when the screening ends.
-- The ticket must be VALID, its booking CONFIRMED (paid) and its screening SCHEDULED.
-- Returns the admitted ticket's details (movie, hall, seat) to show to the clerk.
-- Example: EXEC sp_ValidateTicket @TicketID = 25, @ClerkAccountID = 3;
CREATE PROCEDURE sp_ValidateTicket
    @TicketID       INT,
    @ClerkAccountID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ActorRole NVARCHAR(10);
    DECLARE @TicketStatus NVARCHAR(5), @UsedAt DATETIME;
    DECLARE @BookingStatus NVARCHAR(10), @ScreeningStatus NVARCHAR(10);
    DECLARE @StartsAt DATETIME, @EndsAt DATETIME;
    DECLARE @Message NVARCHAR(200);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ActorRole = Role FROM Account WHERE AccountID = @ClerkAccountID AND IsActive = 1;
        IF @ActorRole IS NULL OR @ActorRole <> 'CLERK'
            THROW 50130, 'Only an active clerk can validate tickets.', 1;

        -- Lock the ticket so it cannot be admitted twice at the same moment
        SELECT @TicketStatus = t.Status, @UsedAt = t.UsedAt,
               @BookingStatus = b.Status, @ScreeningStatus = s.Status,
               @StartsAt = s.StartsAt, @EndsAt = s.EndsAt
        FROM Ticket t WITH (UPDLOCK, HOLDLOCK)
        JOIN Booking b   ON t.BookingID = b.BookingID
        JOIN Screening s ON b.ScreeningID = s.ScreeningID
        WHERE t.TicketID = @TicketID;

        IF @TicketStatus IS NULL
            THROW 50131, 'Ticket not found. Please check the ticket number.', 1;

        IF @TicketStatus = 'USED'
        BEGIN
            SET @Message = 'This ticket was already used at ' + CONVERT(NVARCHAR(16), @UsedAt, 120) + '.';
            THROW 50132, @Message, 1;
        END

        IF @TicketStatus = 'VOID'
            THROW 50133, 'This ticket is void because its booking or screening was cancelled.', 1;
        IF @BookingStatus <> 'CONFIRMED'
            THROW 50134, 'The booking of this ticket is not paid.', 1;
        IF @ScreeningStatus <> 'SCHEDULED'
            THROW 50135, 'This screening was cancelled.', 1;

        IF GETDATE() < DATEADD(MINUTE, -30, @StartsAt)
        BEGIN
            SET @Message = 'Admission for this screening opens at '
                         + CONVERT(NVARCHAR(16), DATEADD(MINUTE, -30, @StartsAt), 120)
                         + ' (30 minutes before the start).';
            THROW 50136, @Message, 1;
        END

        IF GETDATE() > @EndsAt
            THROW 50137, 'This screening has already ended.', 1;

        UPDATE Ticket
        SET Status = 'USED', UsedAt = GETDATE(), ValidatedByAccountID = @ClerkAccountID
        WHERE TicketID = @TicketID;

        COMMIT TRANSACTION;

        SELECT TicketID, CustomerName, Title, HallName, StartsAt, RowLabel, SeatNumber, CategoryName, UsedAt
        FROM vw_TicketDetails
        WHERE TicketID = @TicketID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
