-- Triggers for account role checks and audit log protection

USE CinemaDB;
GO

-- Booking role check
CREATE TRIGGER trg_Booking_CheckRoles
ON Booking
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted i
               JOIN Account a ON a.AccountID = i.CustomerAccountID
               WHERE a.Role <> 'CUSTOMER')
        THROW 51001, 'A booking can only belong to a customer account.', 1;

    IF EXISTS (SELECT * FROM inserted i
               JOIN Account a ON a.AccountID = i.SoldByAccountID
               WHERE a.Role <> 'CLERK')
        THROW 51002, 'Only a clerk can be recorded as the seller of a counter booking.', 1;
END
GO

-- Payment role check
CREATE TRIGGER trg_Payment_CheckRoles
ON Payment
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted i
               JOIN Account a ON a.AccountID = i.RecordedByAccountID
               WHERE a.Role <> 'CLERK')
        THROW 51003, 'Only a clerk can record a counter payment.', 1;
END
GO

-- Ticket role check
CREATE TRIGGER trg_Ticket_CheckRoles
ON Ticket
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted i
               JOIN Account a ON a.AccountID = i.ValidatedByAccountID
               WHERE a.Role <> 'CLERK')
        THROW 51004, 'Only a clerk can validate a ticket.', 1;
END
GO

-- Account creator role check and role immutability
CREATE TRIGGER trg_Account_CheckRoles
ON Account
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted i
               JOIN Account a ON a.AccountID = i.CreatedByAccountID
               WHERE a.Role <> 'ADMIN')
        THROW 51005, 'Only an administrator can create staff accounts.', 1;

    IF EXISTS (SELECT * FROM inserted i
               JOIN deleted d ON d.AccountID = i.AccountID
               WHERE i.Role <> d.Role)
        THROW 51006, 'The role of an account cannot be changed.', 1;
END
GO

-- AuditLog actor role and target existence check
CREATE TRIGGER trg_AuditLog_CheckInsert
ON AuditLog
AFTER INSERT
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted i
               JOIN Account a ON a.AccountID = i.ActorAccountID
               WHERE a.Role NOT IN ('CLERK', 'ADMIN'))
        THROW 51007, 'Only clerks and administrators can appear in the audit log.', 1;

    IF EXISTS (SELECT * FROM inserted i
               WHERE (i.TargetType = 'BOOKING'       AND NOT EXISTS (SELECT * FROM Booking      WHERE BookingID   = i.TargetReference))
                  OR (i.TargetType = 'SCREENING'     AND NOT EXISTS (SELECT * FROM Screening    WHERE ScreeningID = i.TargetReference))
                  OR (i.TargetType = 'SEAT_CATEGORY' AND NOT EXISTS (SELECT * FROM SeatCategory WHERE CategoryID  = i.TargetReference))
                  OR (i.TargetType = 'PRICING_RULE'  AND NOT EXISTS (SELECT * FROM PricingRule  WHERE RuleID      = i.TargetReference))
                  OR (i.TargetType = 'PROMOTION'     AND NOT EXISTS (SELECT * FROM Promotion    WHERE PromotionID = i.TargetReference))
                  OR (i.TargetType = 'ACCOUNT'       AND NOT EXISTS (SELECT * FROM Account      WHERE AccountID   = i.TargetReference)))
        THROW 51008, 'The audit entry points to a record that does not exist.', 1;
END
GO

-- Prevent updates and deletes on AuditLog
CREATE TRIGGER trg_AuditLog_NoChanges
ON AuditLog
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    THROW 51009, 'Audit log entries cannot be changed or deleted.', 1;
END
GO
