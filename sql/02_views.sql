-- Views for pricing and screens

USE CinemaDB;
GO

-- Pricing views

CREATE VIEW vw_ScreeningMatchingRules AS
SELECT s.ScreeningID,
       r.RuleID,
       r.Name AS RuleName,
       r.AdjustmentAmount
FROM Screening s
JOIN PricingRule r ON r.IsActive = 1
WHERE CAST(s.StartsAt AS DATE) >= r.ValidFrom
  AND CAST(s.StartsAt AS DATE) < r.ValidTo
  AND (r.TimeFrom IS NULL OR (CAST(s.StartsAt AS TIME) >= r.TimeFrom AND CAST(s.StartsAt AS TIME) < r.TimeTo))
  AND (r.DayType IS NULL
       OR (r.DayType = 'WEEKEND' AND DATENAME(WEEKDAY, s.StartsAt) IN ('Friday', 'Saturday'))
       OR (r.DayType = 'WEEKDAY' AND DATENAME(WEEKDAY, s.StartsAt) NOT IN ('Friday', 'Saturday')))
  AND (r.Format IS NULL OR r.Format = s.Format);
GO

-- Total adjustment from matching rules per screening
CREATE VIEW vw_ScreeningRulesAmount AS
SELECT s.ScreeningID,
       ISNULL(SUM(m.AdjustmentAmount), 0) AS RulesAmount
FROM Screening s
LEFT JOIN vw_ScreeningMatchingRules m ON m.ScreeningID = s.ScreeningID
GROUP BY s.ScreeningID;
GO

-- Seat price before promo code (expired holds show as AVAILABLE)
CREATE VIEW vw_SeatPrice AS
SELECT sa.AllocationID,
       sa.ScreeningID,
       sa.SeatID,
       se.RowLabel,
       se.SeatNumber,
       c.Name AS CategoryName,
       s.BasePrice,
       c.Surcharge,
       ra.RulesAmount,
       CASE WHEN s.BasePrice + c.Surcharge + ra.RulesAmount < 0 THEN 0
            ELSE s.BasePrice + c.Surcharge + ra.RulesAmount END AS SeatPrice,
       CASE WHEN sa.Status = 'HELD' AND sa.HoldExpiresAt < GETDATE() THEN 'AVAILABLE' ELSE sa.Status END AS Status
FROM SeatAllocation sa
JOIN Screening s                ON sa.ScreeningID = s.ScreeningID
JOIN Seat se                    ON sa.SeatID = se.SeatID
JOIN SeatCategory c             ON se.CategoryID = c.CategoryID
JOIN vw_ScreeningRulesAmount ra ON sa.ScreeningID = ra.ScreeningID;
GO

-- Screen views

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
