-- 03_triggers.sql
-- Triggers: role checks on every link to an account, and the audit log can't be edited or deleted.
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.

USE CinemaDB;
GO

-- ===== Role checks (Member 2) =====
-- A CHECK constraint can only look at its own row, so it cannot see the role of the linked account.
-- These triggers look the role up in Account every time a link is saved, and cancel the change
-- (THROW rolls back the statement) when the linked account has the wrong role.

-- Booking: the customer must be a CUSTOMER account, the seller must be a CLERK.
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

-- Payment: the account that recorded a counter payment must be a CLERK.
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

-- Ticket: the account that validated (admitted) a ticket must be a CLERK.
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

-- Account: a staff account can only be created by an ADMIN, and an account's role never changes.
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

-- AuditLog: the actor must be a CLERK or an ADMIN, and the target must be a real row.
-- TargetType + TargetReference cannot be a foreign key (it points to a different table for each type),
-- so this trigger checks that a row with that ID exists in the table named by TargetType.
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

-- ===== Audit log can't be edited (Member 2) =====
-- INSTEAD OF runs in place of the UPDATE or DELETE, so the row is never changed.
CREATE TRIGGER trg_AuditLog_NoChanges
ON AuditLog
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    THROW 51009, 'Audit log entries cannot be changed or deleted.', 1;
END
GO
