-- 02_views.sql
-- Views: pricing (matching rules, seat prices) and screens (schedule, seat map, booking and ticket details).
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.

USE CinemaDB;
GO

-- ===== Pricing views =====
-- How much a seat costs: screening base price + seat category surcharge + every matching pricing rule.
-- Pay uses vw_ScreeningMatchingRules to save the rules on each ticket, and the booking forms show vw_SeatPrice.

-- Matching rules: one row for every active pricing rule that applies to a screening.
-- A rule matches when every condition it has is true: dates (ValidTo not included), time window,
-- day type (WEEKEND = Friday and Saturday, WEEKDAY = the other days) and format.
-- Example: SELECT * FROM vw_ScreeningMatchingRules WHERE ScreeningID = @ScreeningID;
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

-- Rules amount: the total of the matching rules of each screening (0 when none match).
-- Example: SELECT RulesAmount FROM vw_ScreeningRulesAmount WHERE ScreeningID = @ScreeningID;
CREATE VIEW vw_ScreeningRulesAmount AS
SELECT s.ScreeningID,
       ISNULL(SUM(m.AdjustmentAmount), 0) AS RulesAmount
FROM Screening s
LEFT JOIN vw_ScreeningMatchingRules m ON m.ScreeningID = s.ScreeningID
GROUP BY s.ScreeningID;
GO

-- Seat price: every seat of every screening with its price before the promo code.
-- Status shows a hold whose 10 minutes are over as AVAILABLE. A price below 0 is shown as 0.
-- Example: SELECT * FROM vw_SeatPrice WHERE ScreeningID = @ScreeningID ORDER BY RowLabel, SeatNumber;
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
