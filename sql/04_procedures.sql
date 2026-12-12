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
