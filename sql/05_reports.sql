-- 05_reports.sql
-- Report procedures, each taking @From and @To dates (statistical, detailed, managerial).
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.
--
-- Money rules used by every report:
--   a sale    = a SUCCEEDED payment, counted on the day it was paid
--   a refund  = a Refund row, counted on the day it was refunded
--   net       = sales - refunds
-- @To is included (a report "from 1 Dec to 7 Dec" includes 7 Dec).

USE CinemaDB;
GO

-- ===== Reports =====

-- First day of the day or week a date is in (weeks start on Monday).
-- Example: SELECT dbo.fn_PeriodStart(GETDATE(), 'WEEK');
CREATE FUNCTION fn_PeriodStart (@Date DATETIME, @Grouping NVARCHAR(4))
RETURNS DATE
AS
BEGIN
    IF @Grouping = 'WEEK'
        RETURN DATEADD(DAY, -(DATEDIFF(DAY, '19000101', @Date) % 7), CAST(@Date AS DATE));
    RETURN CAST(@Date AS DATE);
END
GO

-- Statistical 1: sales per day or per week (paid bookings, tickets, money in, refunds, net).
-- Example: EXEC sp_Report_SalesByPeriod @From = '2026-12-01', @To = '2026-12-31', @Grouping = 'WEEK';
CREATE PROCEDURE sp_Report_SalesByPeriod
    @From     DATE,
    @To       DATE,
    @Grouping NVARCHAR(4)      -- DAY or WEEK
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));

    -- every day/week that had a sale or a refund
    SELECT *, Sales - Refunds AS Net
    FROM (
        SELECT d.PeriodStart AS [Period Start],
               (SELECT COUNT(*) FROM Payment p
                WHERE p.Status = 'SUCCEEDED' AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd
                  AND dbo.fn_PeriodStart(p.AttemptedAt, @Grouping) = d.PeriodStart) AS [Paid Bookings],
               (SELECT COUNT(*) FROM Payment p JOIN Ticket t ON t.BookingID = p.BookingID
                WHERE p.Status = 'SUCCEEDED' AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd
                  AND dbo.fn_PeriodStart(p.AttemptedAt, @Grouping) = d.PeriodStart) AS [Tickets Sold],
               (SELECT ISNULL(SUM(p.Amount), 0) FROM Payment p
                WHERE p.Status = 'SUCCEEDED' AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd
                  AND dbo.fn_PeriodStart(p.AttemptedAt, @Grouping) = d.PeriodStart) AS Sales,
               (SELECT ISNULL(SUM(r.Amount), 0) FROM Refund r
                WHERE r.RefundedAt >= @From AND r.RefundedAt < @ToEnd
                  AND dbo.fn_PeriodStart(r.RefundedAt, @Grouping) = d.PeriodStart) AS Refunds
        FROM (SELECT dbo.fn_PeriodStart(AttemptedAt, @Grouping) AS PeriodStart FROM Payment
              WHERE Status = 'SUCCEEDED' AND AttemptedAt >= @From AND AttemptedAt < @ToEnd
              UNION
              SELECT dbo.fn_PeriodStart(RefundedAt, @Grouping) FROM Refund
              WHERE RefundedAt >= @From AND RefundedAt < @ToEnd) d
    ) p
    ORDER BY [Period Start];
END
GO

-- Statistical 2: occupancy of each screening that starts in the period (sold seats out of usable seats).
-- Example: EXEC sp_Report_Occupancy @From = '2026-12-01', @To = '2026-12-31';
CREATE PROCEDURE sp_Report_Occupancy
    @From DATE,
    @To   DATE
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));

    SELECT s.ScreeningID,
           m.Title AS Movie,
           a.Name AS Hall,
           s.StartsAt AS [Starts At],
           s.Format,
           SUM(CASE WHEN sa.Status <> 'BLOCKED' THEN 1 ELSE 0 END) AS [Usable Seats],
           SUM(CASE WHEN sa.Status = 'CONFIRMED' THEN 1 ELSE 0 END) AS [Sold Seats],
           CAST(100.0 * SUM(CASE WHEN sa.Status = 'CONFIRMED' THEN 1 ELSE 0 END)
                / NULLIF(SUM(CASE WHEN sa.Status <> 'BLOCKED' THEN 1 ELSE 0 END), 0) AS DECIMAL(5,2)) AS [Occupancy %]
    FROM Screening s
    JOIN Movie m           ON s.MovieID = m.MovieID
    JOIN Auditorium a      ON s.AuditoriumID = a.AuditoriumID
    JOIN SeatAllocation sa ON sa.ScreeningID = s.ScreeningID
    WHERE s.Status = 'SCHEDULED'
      AND s.StartsAt >= @From AND s.StartsAt < @ToEnd
    GROUP BY s.ScreeningID, m.Title, a.Name, s.StartsAt, s.Format
    ORDER BY s.StartsAt;
END
GO

-- Detailed 1: sales and refunds of each movie.
-- Example: EXEC sp_Report_SalesByMovie @From = '2026-12-01', @To = '2026-12-31';
CREATE PROCEDURE sp_Report_SalesByMovie
    @From DATE,
    @To   DATE
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));

    SELECT *, Sales - Refunds AS Net
    FROM (
        SELECT m.Title AS Movie,
               (SELECT COUNT(*) FROM Payment p
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                WHERE s.MovieID = m.MovieID AND p.Status = 'SUCCEEDED'
                  AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Paid Bookings],
               (SELECT COUNT(*) FROM Payment p
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                JOIN Ticket t ON t.BookingID = b.BookingID
                WHERE s.MovieID = m.MovieID AND p.Status = 'SUCCEEDED'
                  AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Tickets Sold],
               (SELECT ISNULL(SUM(p.Amount), 0) FROM Payment p
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                WHERE s.MovieID = m.MovieID AND p.Status = 'SUCCEEDED'
                  AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS Sales,
               (SELECT ISNULL(SUM(r.Amount), 0) FROM Refund r
                JOIN Payment p ON r.PaymentID = p.PaymentID
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                WHERE s.MovieID = m.MovieID
                  AND r.RefundedAt >= @From AND r.RefundedAt < @ToEnd) AS Refunds
        FROM Movie m
    ) ms
    WHERE Sales > 0 OR Refunds > 0
    ORDER BY Sales - Refunds DESC;
END
GO

-- Detailed 2: sales and refunds of each genre.
-- A movie with two genres is counted in both, so the genre rows can add up to more than the total.
-- Example: EXEC sp_Report_SalesByGenre @From = '2026-12-01', @To = '2026-12-31';
CREATE PROCEDURE sp_Report_SalesByGenre
    @From DATE,
    @To   DATE
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));

    SELECT *, Sales - Refunds AS Net
    FROM (
        SELECT g.Name AS Genre,
               (SELECT COUNT(*) FROM Payment p
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                JOIN MovieGenre mg ON mg.MovieID = s.MovieID
                WHERE mg.GenreID = g.GenreID AND p.Status = 'SUCCEEDED'
                  AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Paid Bookings],
               (SELECT COUNT(*) FROM Payment p
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                JOIN MovieGenre mg ON mg.MovieID = s.MovieID JOIN Ticket t ON t.BookingID = b.BookingID
                WHERE mg.GenreID = g.GenreID AND p.Status = 'SUCCEEDED'
                  AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Tickets Sold],
               (SELECT ISNULL(SUM(p.Amount), 0) FROM Payment p
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                JOIN MovieGenre mg ON mg.MovieID = s.MovieID
                WHERE mg.GenreID = g.GenreID AND p.Status = 'SUCCEEDED'
                  AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS Sales,
               (SELECT ISNULL(SUM(r.Amount), 0) FROM Refund r
                JOIN Payment p ON r.PaymentID = p.PaymentID
                JOIN Booking b ON p.BookingID = b.BookingID JOIN Screening s ON b.ScreeningID = s.ScreeningID
                JOIN MovieGenre mg ON mg.MovieID = s.MovieID
                WHERE mg.GenreID = g.GenreID
                  AND r.RefundedAt >= @From AND r.RefundedAt < @ToEnd) AS Refunds
        FROM Genre g
    ) gs
    WHERE Sales > 0 OR Refunds > 0
    ORDER BY Sales - Refunds DESC;
END
GO

-- Detailed 3: promo code usage. A use = a booking with a successful payment (same as the promo limit).
-- Example: EXEC sp_Report_PromotionUsage @From = '2026-12-01', @To = '2026-12-31';
CREATE PROCEDURE sp_Report_PromotionUsage
    @From DATE,
    @To   DATE
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));

    SELECT pr.Code,
           pr.Occasion,
           pr.DiscountPercent AS [Discount %],
           pr.UsageLimit AS [Usage Limit],
           (SELECT COUNT(*) FROM Booking b
            WHERE b.PromotionID = pr.PromotionID
              AND EXISTS (SELECT 1 FROM Payment p WHERE p.BookingID = b.BookingID AND p.Status = 'SUCCEEDED')) AS [Total Uses],
           (SELECT COUNT(*) FROM Booking b JOIN Payment p ON p.BookingID = b.BookingID
            WHERE b.PromotionID = pr.PromotionID AND p.Status = 'SUCCEEDED'
              AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Uses In Period],
           (SELECT ISNULL(SUM(b.DiscountAmount), 0) FROM Booking b JOIN Payment p ON p.BookingID = b.BookingID
            WHERE b.PromotionID = pr.PromotionID AND p.Status = 'SUCCEEDED'
              AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Discount Given In Period],
           pr.IsActive AS Active
    FROM Promotion pr
    ORDER BY [Uses In Period] DESC, pr.Code;
END
GO

-- Detailed 4: what each clerk did (counter sales, payments taken, money collected, tickets checked at the door).
-- Example: EXEC sp_Report_ClerkActivity @From = '2026-12-01', @To = '2026-12-31';
CREATE PROCEDURE sp_Report_ClerkActivity
    @From DATE,
    @To   DATE
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));

    SELECT a.FullName AS Clerk,
           (SELECT COUNT(*) FROM Booking b JOIN Payment p ON p.BookingID = b.BookingID
            WHERE b.SoldByAccountID = a.AccountID AND p.Status = 'SUCCEEDED'
              AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Counter Sales],
           (SELECT COUNT(*) FROM Payment p
            WHERE p.RecordedByAccountID = a.AccountID AND p.Status = 'SUCCEEDED'
              AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Payments Taken],
           (SELECT ISNULL(SUM(p.Amount), 0) FROM Payment p
            WHERE p.RecordedByAccountID = a.AccountID AND p.Status = 'SUCCEEDED'
              AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd) AS [Money Collected],
           (SELECT COUNT(*) FROM Ticket t
            WHERE t.ValidatedByAccountID = a.AccountID
              AND t.UsedAt >= @From AND t.UsedAt < @ToEnd) AS [Tickets Checked]
    FROM Account a
    WHERE a.Role = 'CLERK'
    ORDER BY a.FullName;
END
GO

-- Managerial: one dashboard for the manager, as a list of measures (one row each):
-- money, tickets, average occupancy, top movies and busiest time slots.
-- Example: EXEC sp_Report_Dashboard @From = '2026-12-01', @To = '2026-12-31';
CREATE PROCEDURE sp_Report_Dashboard
    @From DATE,
    @To   DATE
AS
BEGIN
    DECLARE @ToEnd DATETIME = DATEADD(DAY, 1, CAST(@To AS DATETIME));
    DECLARE @Sales DECIMAL(12,2), @Refunds DECIMAL(12,2), @Tickets INT, @Screenings INT;
    DECLARE @Occupancy DECIMAL(5,2), @TopMovies NVARCHAR(1000), @BusiestTimes NVARCHAR(100);

    SELECT @Sales = ISNULL(SUM(Amount), 0) FROM Payment
    WHERE Status = 'SUCCEEDED' AND AttemptedAt >= @From AND AttemptedAt < @ToEnd;

    SELECT @Refunds = ISNULL(SUM(Amount), 0) FROM Refund
    WHERE RefundedAt >= @From AND RefundedAt < @ToEnd;

    SELECT @Tickets = COUNT(*) FROM Payment p JOIN Ticket t ON t.BookingID = p.BookingID
    WHERE p.Status = 'SUCCEEDED' AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd;

    -- screenings in the period, and how full they were on average
    SELECT @Screenings = COUNT(*), @Occupancy = AVG(Occupancy)
    FROM (SELECT 100.0 * SUM(CASE WHEN sa.Status = 'CONFIRMED' THEN 1 ELSE 0 END)
                 / NULLIF(SUM(CASE WHEN sa.Status <> 'BLOCKED' THEN 1 ELSE 0 END), 0) AS Occupancy
          FROM Screening s JOIN SeatAllocation sa ON sa.ScreeningID = s.ScreeningID
          WHERE s.Status = 'SCHEDULED' AND s.StartsAt >= @From AND s.StartsAt < @ToEnd
          GROUP BY s.ScreeningID) x;

    -- the 3 movies with the most money in, e.g. "Inception, Dune, Joker"
    SELECT @TopMovies = STRING_AGG(Title, ', ') WITHIN GROUP (ORDER BY Money DESC)
    FROM (SELECT TOP 3 m.Title, SUM(p.Amount) AS Money
          FROM Payment p
          JOIN Booking b   ON p.BookingID = b.BookingID
          JOIN Screening s ON b.ScreeningID = s.ScreeningID
          JOIN Movie m     ON s.MovieID = m.MovieID
          WHERE p.Status = 'SUCCEEDED' AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd
          GROUP BY m.Title
          ORDER BY SUM(p.Amount) DESC) x;

    -- the 3 screening start hours that sold the most tickets, e.g. "18:00, 20:00, 21:00"
    SELECT @BusiestTimes = STRING_AGG(RIGHT('0' + CAST(StartHour AS NVARCHAR(2)), 2) + ':00', ', ')
                           WITHIN GROUP (ORDER BY Tickets DESC)
    FROM (SELECT TOP 3 DATEPART(HOUR, s.StartsAt) AS StartHour, COUNT(*) AS Tickets
          FROM Payment p
          JOIN Booking b   ON p.BookingID = b.BookingID
          JOIN Screening s ON b.ScreeningID = s.ScreeningID
          JOIN Ticket t    ON t.BookingID = b.BookingID
          WHERE p.Status = 'SUCCEEDED' AND p.AttemptedAt >= @From AND p.AttemptedAt < @ToEnd
          GROUP BY DATEPART(HOUR, s.StartsAt)
          ORDER BY COUNT(*) DESC) x;

    SELECT 'Sales (EGP)' AS Measure, CAST(@Sales AS NVARCHAR(50)) AS Value
    UNION ALL SELECT 'Refunds (EGP)', CAST(@Refunds AS NVARCHAR(50))
    UNION ALL SELECT 'Net (EGP)', CAST(@Sales - @Refunds AS NVARCHAR(50))
    UNION ALL SELECT 'Tickets sold', CAST(@Tickets AS NVARCHAR(50))
    UNION ALL SELECT 'Screenings', CAST(@Screenings AS NVARCHAR(50))
    UNION ALL SELECT 'Average occupancy %', ISNULL(CAST(@Occupancy AS NVARCHAR(50)), '-')
    UNION ALL SELECT 'Top movies (by sales)', ISNULL(@TopMovies, '-')
    UNION ALL SELECT 'Busiest start times (by tickets)', ISNULL(@BusiestTimes, '-');
END
GO
