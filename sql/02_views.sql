-- 02_views.sql
-- Views: pricing (matching rules, seat prices) and screens (schedule, seat map, booking and ticket details).
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.

USE CinemaDB;
GO

-- ===== Screen views =====
-- Ready-made joins that forms can read from, so each form doesn't have to repeat them.

-- Schedule: every screening with its movie and hall.
-- Example: SELECT * FROM vw_Schedule WHERE Status = 'SCHEDULED' AND StartsAt > GETDATE() ORDER BY StartsAt;
CREATE VIEW vw_Schedule AS
SELECT s.ScreeningID,
       s.MovieID,
       m.Title,
       m.AgeRating,
       m.DurationMinutes,
       s.AuditoriumID,
       a.Name AS HallName,
       s.StartsAt,
       s.EndsAt,
       s.Format,
       s.BasePrice,
       s.Status
FROM Screening s
JOIN Movie m      ON s.MovieID = m.MovieID
JOIN Auditorium a ON s.AuditoriumID = a.AuditoriumID;
GO

-- Seat map: every seat of every screening with its status (AVAILABLE, HELD, CONFIRMED, BLOCKED).
-- Example: SELECT * FROM vw_SeatMap WHERE ScreeningID = @ScreeningID ORDER BY RowLabel, SeatNumber;
CREATE VIEW vw_SeatMap AS
SELECT sa.AllocationID,
       sa.ScreeningID,
       sa.SeatID,
       se.RowLabel,
       se.SeatNumber,
       c.Name AS CategoryName,
       c.Surcharge,
       sa.Status,
       sa.BookingID,
       sa.HoldExpiresAt
FROM SeatAllocation sa
JOIN Seat se        ON sa.SeatID = se.SeatID
JOIN SeatCategory c ON se.CategoryID = c.CategoryID;
GO

-- Booking details: every booking with who it is for, the screening, and its payment and refund.
-- CustomerName and CustomerPhone come from the account, or from the walk-in fields.
-- Example: SELECT * FROM vw_BookingDetails WHERE CustomerAccountID = @AccountID ORDER BY StartsAt DESC;
CREATE VIEW vw_BookingDetails AS
SELECT b.BookingID,
       b.BookedAt,
       b.Status,
       b.CustomerAccountID,
       ISNULL(cu.FullName, b.WalkInName) AS CustomerName,
       ISNULL(cu.Phone, b.WalkInPhone)   AS CustomerPhone,
       cu.Email                          AS CustomerEmail,
       clerk.FullName                    AS SoldByName,
       b.ScreeningID,
       m.Title,
       a.Name AS HallName,
       s.StartsAt,
       s.Format,
       pr.Code AS PromoCode,
       b.DiscountAmount,
       b.TotalAmount,
       p.Method     AS PaymentMethod,
       p.Amount     AS PaidAmount,
       r.Amount     AS RefundAmount,
       r.RefundedAt
FROM Booking b
JOIN Screening s       ON b.ScreeningID = s.ScreeningID
JOIN Movie m           ON s.MovieID = m.MovieID
JOIN Auditorium a      ON s.AuditoriumID = a.AuditoriumID
LEFT JOIN Account cu    ON b.CustomerAccountID = cu.AccountID
LEFT JOIN Account clerk ON b.SoldByAccountID = clerk.AccountID
LEFT JOIN Promotion pr  ON b.PromotionID = pr.PromotionID
LEFT JOIN Payment p     ON p.BookingID = b.BookingID AND p.Status = 'SUCCEEDED'
LEFT JOIN Refund r      ON r.PaymentID = p.PaymentID;
GO

-- Ticket details: every ticket with its seat, screening and price.
-- Example: SELECT * FROM vw_TicketDetails WHERE BookingID = @BookingID ORDER BY RowLabel, SeatNumber;
CREATE VIEW vw_TicketDetails AS
SELECT t.TicketID,
       t.BookingID,
       b.Status AS BookingStatus,
       ISNULL(cu.FullName, b.WalkInName) AS CustomerName,
       m.Title,
       a.Name AS HallName,
       s.StartsAt,
       s.EndsAt,
       s.Status AS ScreeningStatus,
       se.RowLabel,
       se.SeatNumber,
       c.Name AS CategoryName,
       t.BasePriceAtSale,
       t.SurchargeAtSale,
       t.ChargedPrice,
       t.Status,
       t.UsedAt,
       clerk.FullName AS ValidatedByName
FROM Ticket t
JOIN Booking b         ON t.BookingID = b.BookingID
JOIN Screening s       ON b.ScreeningID = s.ScreeningID
JOIN Movie m           ON s.MovieID = m.MovieID
JOIN Auditorium a      ON s.AuditoriumID = a.AuditoriumID
JOIN SeatAllocation sa ON t.AllocationID = sa.AllocationID
JOIN Seat se           ON sa.SeatID = se.SeatID
JOIN SeatCategory c    ON se.CategoryID = c.CategoryID
LEFT JOIN Account cu    ON b.CustomerAccountID = cu.AccountID
LEFT JOIN Account clerk ON t.ValidatedByAccountID = clerk.AccountID;
GO
