-- 06_seed.sql
-- Sample data: at least 20 rows in the major tables. Only the first admin is inserted by hand.
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.
--
-- Run it on an empty database, right after the other scripts (the IDs below assume that).
-- All dates are counted from today, so the data always has past, soon and future screenings.
--
-- Demo logins (username / password):
--   admin  / admin123      first admin
--   admin2 / admin123      second admin
--   omar, nada, youssef / clerk123      clerks  (khaled is a deactivated clerk)
--   sara, mona, ali ... / customer123   customers

USE CinemaDB;
GO

-- Dates used below: midnight today, and the days around it
DECLARE @Today DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);
DECLARE @DayM2 DATETIME = DATEADD(DAY, -2, @Today);
DECLARE @DayM1 DATETIME = DATEADD(DAY, -1, @Today);
DECLARE @Day1  DATETIME = DATEADD(DAY, 1, @Today);
DECLARE @Day2  DATETIME = DATEADD(DAY, 2, @Today);
DECLARE @Day3  DATETIME = DATEADD(DAY, 3, @Today);
DECLARE @Day4  DATETIME = DATEADD(DAY, 4, @Today);
DECLARE @Day5  DATETIME = DATEADD(DAY, 5, @Today);

-- Passwords are stored as SHA-256 in upper-case hex, the same format the app uses
DECLARE @AdminPass    NVARCHAR(100) = CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', 'admin123'), 2);
DECLARE @ClerkPass    NVARCHAR(100) = CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', 'clerk123'), 2);
DECLARE @CustomerPass NVARCHAR(100) = CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', 'customer123'), 2);

-- ===== Accounts =====

-- 1: the first admin, the only account created outside the app
INSERT INTO Account (Username, PasswordHash, FullName, Email, Phone, Role, CreatedByAccountID) VALUES
('admin', @AdminPass, 'Ahmed Samir', 'admin@cinema.com', '01000000001', 'ADMIN', NULL);

-- 2-6: staff accounts made by the first admin
INSERT INTO Account (Username, PasswordHash, FullName, Email, Phone, Role, IsActive, CreatedByAccountID) VALUES
('admin2',  @AdminPass, 'Rania Fouad',    'rania@cinema.com',   '01000000002', 'ADMIN', 1, 1),
('omar',    @ClerkPass, 'Omar Hassan',    'omar@cinema.com',    '01000000003', 'CLERK', 1, 1),
('nada',    @ClerkPass, 'Nada Ibrahim',   'nada@cinema.com',    '01000000004', 'CLERK', 1, 1),
('youssef', @ClerkPass, 'Youssef Adel',   'youssef@cinema.com', '01000000005', 'CLERK', 1, 1),
('khaled',  @ClerkPass, 'Khaled Mahmoud', 'khaled@cinema.com',  '01000000006', 'CLERK', 0, 1);

-- 7-22: customers who signed up themselves
INSERT INTO Account (Username, PasswordHash, FullName, Email, Phone, Role) VALUES
('sara',    @CustomerPass, 'Sara Ali',         'sara@mail.com',    '01011111107', 'CUSTOMER'),
('mona',    @CustomerPass, 'Mona Hassan',      'mona@mail.com',    '01011111108', 'CUSTOMER'),
('ali',     @CustomerPass, 'Ali Mostafa',      'ali@mail.com',     '01011111109', 'CUSTOMER'),
('hana',    @CustomerPass, 'Hana Sherif',      'hana@mail.com',    '01011111110', 'CUSTOMER'),
('karim',   @CustomerPass, 'Karim Nabil',      'karim@mail.com',   '01011111111', 'CUSTOMER'),
('salma',   @CustomerPass, 'Salma Tarek',      'salma@mail.com',   '01011111112', 'CUSTOMER'),
('mahmoud', @CustomerPass, 'Mahmoud Fathy',    'mahmoud@mail.com', '01011111113', 'CUSTOMER'),
('farida',  @CustomerPass, 'Farida Hany',      'farida@mail.com',  '01011111114', 'CUSTOMER'),
('mostafa', @CustomerPass, 'Mostafa Gamal',    'mostafa@mail.com', '01011111115', 'CUSTOMER'),
('jana',    @CustomerPass, 'Jana Wael',        'jana@mail.com',    '01011111116', 'CUSTOMER'),
('hassan',  @CustomerPass, 'Hassan Ashraf',    'hassan@mail.com',  '01011111117', 'CUSTOMER'),
('laila',   @CustomerPass, 'Laila Samy',       'laila@mail.com',   '01011111118', 'CUSTOMER'),
('ziad',    @CustomerPass, 'Ziad Emad',        'ziad@mail.com',    '01011111119', 'CUSTOMER'),
('malak',   @CustomerPass, 'Malak Ayman',      'malak@mail.com',   '01011111120', 'CUSTOMER'),
('amr',     @CustomerPass, 'Amr Khalil',       'amr@mail.com',     '01011111121', 'CUSTOMER'),
('nour',    @CustomerPass, 'Nour El Din Saad', 'nour@mail.com',    '01011111122', 'CUSTOMER');

-- ===== Movies and genres =====

INSERT INTO Genre (Name) VALUES
('Action'), ('Adventure'), ('Animation'), ('Comedy'), ('Crime'),
('Drama'), ('Family'), ('Horror'), ('Romance'), ('Sci-Fi');

-- 19 and 20 are not published yet (coming soon)
INSERT INTO Movie (Title, DurationMinutes, AgeRating, IsPublished) VALUES
('Inception', 148, '12+', 1),
('The Dark Knight', 152, '12+', 1),
('Interstellar', 169, '12+', 1),
('Toy Story', 81, 'ALL', 1),
('The Lion King', 88, 'ALL', 1),
('Avatar', 162, '12+', 1),
('Finding Nemo', 100, 'ALL', 1),
('Titanic', 195, '12+', 1),
('Frozen', 102, 'ALL', 1),
('The Godfather', 175, '18+', 1),
('Dune', 155, '12+', 1),
('Home Alone', 103, 'ALL', 1),
('Joker', 122, '18+', 1),
('Spider-Man: No Way Home', 148, '12+', 1),
('The Conjuring', 112, '16+', 1),
('La La Land', 128, '12+', 1),
('Gladiator', 155, '16+', 1),
('Inside Out', 95, 'ALL', 1),
('Oppenheimer', 180, '16+', 0),
('The Mask', 101, '12+', 0);

-- Genres: 1 Action, 2 Adventure, 3 Animation, 4 Comedy, 5 Crime, 6 Drama, 7 Family, 8 Horror, 9 Romance, 10 Sci-Fi
INSERT INTO MovieGenre (MovieID, GenreID) VALUES
(1, 1), (1, 10),
(2, 1), (2, 5),
(3, 6), (3, 10),
(4, 3), (4, 4), (4, 7),
(5, 3), (5, 7),
(6, 2), (6, 10),
(7, 3), (7, 7),
(8, 6), (8, 9),
(9, 3), (9, 7),
(10, 5), (10, 6),
(11, 2), (11, 10),
(12, 4), (12, 7),
(13, 5), (13, 6),
(14, 1), (14, 2),
(15, 8),
(16, 6), (16, 9),
(17, 1), (17, 6),
(18, 3), (18, 4), (18, 7),
(19, 6),
(20, 4);

-- ===== Halls and seats =====

INSERT INTO Auditorium (Name) VALUES ('Hall 1'), ('Hall 2'), ('IMAX Hall');

INSERT INTO SeatCategory (Name, Surcharge) VALUES ('Standard', 0), ('VIP', 50), ('Premium', 30);

-- Hall 1: rows A-E, 8 seats each, row E is VIP
INSERT INTO Seat (AuditoriumID, CategoryID, RowLabel, SeatNumber) VALUES
(1,1,'A',1),(1,1,'A',2),(1,1,'A',3),(1,1,'A',4),(1,1,'A',5),(1,1,'A',6),(1,1,'A',7),(1,1,'A',8),
(1,1,'B',1),(1,1,'B',2),(1,1,'B',3),(1,1,'B',4),(1,1,'B',5),(1,1,'B',6),(1,1,'B',7),(1,1,'B',8),
(1,1,'C',1),(1,1,'C',2),(1,1,'C',3),(1,1,'C',4),(1,1,'C',5),(1,1,'C',6),(1,1,'C',7),(1,1,'C',8),
(1,1,'D',1),(1,1,'D',2),(1,1,'D',3),(1,1,'D',4),(1,1,'D',5),(1,1,'D',6),(1,1,'D',7),(1,1,'D',8),
(1,2,'E',1),(1,2,'E',2),(1,2,'E',3),(1,2,'E',4),(1,2,'E',5),(1,2,'E',6),(1,2,'E',7),(1,2,'E',8);

-- Hall 2: rows A-D, 6 seats each, row D is VIP
INSERT INTO Seat (AuditoriumID, CategoryID, RowLabel, SeatNumber) VALUES
(2,1,'A',1),(2,1,'A',2),(2,1,'A',3),(2,1,'A',4),(2,1,'A',5),(2,1,'A',6),
(2,1,'B',1),(2,1,'B',2),(2,1,'B',3),(2,1,'B',4),(2,1,'B',5),(2,1,'B',6),
(2,1,'C',1),(2,1,'C',2),(2,1,'C',3),(2,1,'C',4),(2,1,'C',5),(2,1,'C',6),
(2,2,'D',1),(2,2,'D',2),(2,2,'D',3),(2,2,'D',4),(2,2,'D',5),(2,2,'D',6);

-- IMAX Hall: rows A-E, 8 seats each, rows D and E are Premium
INSERT INTO Seat (AuditoriumID, CategoryID, RowLabel, SeatNumber) VALUES
(3,1,'A',1),(3,1,'A',2),(3,1,'A',3),(3,1,'A',4),(3,1,'A',5),(3,1,'A',6),(3,1,'A',7),(3,1,'A',8),
(3,1,'B',1),(3,1,'B',2),(3,1,'B',3),(3,1,'B',4),(3,1,'B',5),(3,1,'B',6),(3,1,'B',7),(3,1,'B',8),
(3,1,'C',1),(3,1,'C',2),(3,1,'C',3),(3,1,'C',4),(3,1,'C',5),(3,1,'C',6),(3,1,'C',7),(3,1,'C',8),
(3,3,'D',1),(3,3,'D',2),(3,3,'D',3),(3,3,'D',4),(3,3,'D',5),(3,3,'D',6),(3,3,'D',7),(3,3,'D',8),
(3,3,'E',1),(3,3,'E',2),(3,3,'E',3),(3,3,'E',4),(3,3,'E',5),(3,3,'E',6),(3,3,'E',7),(3,3,'E',8);

-- Seat A8 in Hall 1 is damaged
UPDATE Seat SET IsUsable = 0 WHERE AuditoriumID = 1 AND RowLabel = 'A' AND SeatNumber = 8;

-- ===== Screenings =====
-- EndsAt = StartsAt + the movie's duration. No two screenings in the same hall overlap.

-- 1-7: in the past two days
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 18, @DayM2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 18, @DayM2)), '2D', 120 FROM Movie WHERE MovieID = 1;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 20, @DayM2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 20, @DayM2)), '3D', 120 FROM Movie WHERE MovieID = 2;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(HOUR, 19, @DayM2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 19, @DayM2)), 'IMAX', 180 FROM Movie WHERE MovieID = 3;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 15, @DayM1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 15, @DayM1)), '2D', 120 FROM Movie WHERE MovieID = 4;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 20, @DayM1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 20, @DayM1)), '2D', 120 FROM Movie WHERE MovieID = 5;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 18, @DayM1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 18, @DayM1)), '3D', 120 FROM Movie WHERE MovieID = 6;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(HOUR, 17, @DayM1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 17, @DayM1)), 'IMAX', 180 FROM Movie WHERE MovieID = 1;

-- 8: starts 20 minutes after the script runs, so admission (opens 30 minutes before) can be shown
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(MINUTE, 20, GETDATE()), DATEADD(MINUTE, 20 + DurationMinutes, GETDATE()), 'IMAX', 180 FROM Movie WHERE MovieID = 7;

-- 9-24: the next five days
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 14, @Day1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 14, @Day1)), '2D', 120 FROM Movie WHERE MovieID = 8;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 18, @Day1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 18, @Day1)), '2D', 120 FROM Movie WHERE MovieID = 1;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 16, @Day1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 16, @Day1)), '3D', 120 FROM Movie WHERE MovieID = 9;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 21, @Day1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 21, @Day1)), '2D', 120 FROM Movie WHERE MovieID = 10;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(HOUR, 15, @Day1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 15, @Day1)), 'IMAX', 180 FROM Movie WHERE MovieID = 3;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(HOUR, 20, @Day1), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 20, @Day1)), 'IMAX', 180 FROM Movie WHERE MovieID = 11;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 14, @Day2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 14, @Day2)), '2D', 120 FROM Movie WHERE MovieID = 12;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 19, @Day2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 19, @Day2)), '2D', 120 FROM Movie WHERE MovieID = 13;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 17, @Day2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 17, @Day2)), '3D', 120 FROM Movie WHERE MovieID = 14;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(HOUR, 21, @Day2), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 21, @Day2)), 'IMAX', 180 FROM Movie WHERE MovieID = 2;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 16, @Day3), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 16, @Day3)), '2D', 120 FROM Movie WHERE MovieID = 15;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 19, @Day3), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 19, @Day3)), '2D', 120 FROM Movie WHERE MovieID = 16;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 3, DATEADD(HOUR, 19, @Day3), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 19, @Day3)), 'IMAX', 180 FROM Movie WHERE MovieID = 5;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 20, @Day4), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 20, @Day4)), '2D', 120 FROM Movie WHERE MovieID = 17;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 2, DATEADD(HOUR, 18, @Day5), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 18, @Day5)), '3D', 120 FROM Movie WHERE MovieID = 18;
INSERT INTO Screening (MovieID, AuditoriumID, StartsAt, EndsAt, Format, BasePrice)
SELECT MovieID, 1, DATEADD(HOUR, 22, @Day5), DATEADD(MINUTE, DurationMinutes, DATEADD(HOUR, 22, @Day5)), '2D', 120 FROM Movie WHERE MovieID = 4;

-- One seat row per seat per screening. Damaged seats start as BLOCKED.
INSERT INTO SeatAllocation (ScreeningID, SeatID, Status)
SELECT sc.ScreeningID, se.SeatID, CASE WHEN se.IsUsable = 1 THEN 'AVAILABLE' ELSE 'BLOCKED' END
FROM Screening sc
JOIN Seat se ON se.AuditoriumID = sc.AuditoriumID;

-- ===== Pricing rules and promotions =====

INSERT INTO PricingRule (Name, ValidFrom, ValidTo, TimeFrom, TimeTo, DayType, Format, AdjustmentAmount, IsActive) VALUES
('3D glasses',        DATEADD(DAY, -60, @Today), DATEADD(DAY, 300, @Today), NULL, NULL, NULL, '3D', 20, 1),
('IMAX surcharge',    DATEADD(DAY, -60, @Today), DATEADD(DAY, 300, @Today), NULL, NULL, NULL, 'IMAX', 40, 1),
('Morning discount',  DATEADD(DAY, 14, @Today),  DATEADD(DAY, 300, @Today), '09:00', '12:00', NULL, NULL, -20, 1),
('Weekend evening',   DATEADD(DAY, 14, @Today),  DATEADD(DAY, 300, @Today), '18:00', '23:59', 'WEEKEND', NULL, 15, 1),
('Old summer offer',  DATEADD(DAY, -150, @Today), DATEADD(DAY, -60, @Today), NULL, NULL, NULL, '2D', -15, 1);

INSERT INTO Promotion (Code, Occasion, DiscountPercent, ValidFrom, ValidTo, UsageLimit, IsActive) VALUES
('WELCOME10', 'New customers',     10, DATEADD(DAY, -30, @Today),  DATEADD(DAY, 60, @Today),  100, 1),
('EID20',     'Eid holiday',       20, DATEADD(DAY, -5, @Today),   DATEADD(DAY, 10, @Today),  50,  1),
('STUDENT15', 'Student discount',  15, DATEADD(DAY, -60, @Today),  DATEADD(DAY, 120, @Today), 200, 1),
('SUMMER25',  'Summer offer',      25, DATEADD(DAY, -120, @Today), DATEADD(DAY, -30, @Today), 100, 1),
('OLD5',      'Old opening offer', 5,  DATEADD(DAY, -200, @Today), DATEADD(DAY, 100, @Today), 100, 0);

-- ===== Bookings =====
-- Each booking first gets its seats (SeatAllocation), then all tickets, prices and payments are made together below.

-- 1-8: past screenings
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (1, 7, DATEADD(DAY, -4, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 1
WHERE ScreeningID = 1 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'C' AND SeatNumber IN (4, 5));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (1, 8, DATEADD(DAY, -3, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 2
WHERE ScreeningID = 1 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'E' AND SeatNumber IN (1, 2));

INSERT INTO Booking (ScreeningID, SoldByAccountID, WalkInName, WalkInPhone, BookedAt, Status) VALUES (2, 3, 'Hany Mostafa', '01222222201', DATEADD(HOUR, 19, @DayM2), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 3
WHERE ScreeningID = 2 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'B' AND SeatNumber IN (3, 4));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (3, 9, DATEADD(DAY, -5, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 4
WHERE ScreeningID = 3 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'D' AND SeatNumber IN (5, 6));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (4, 10, DATEADD(DAY, -2, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 5
WHERE ScreeningID = 4 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'A' AND SeatNumber IN (3));

INSERT INTO Booking (ScreeningID, CustomerAccountID, PromotionID, BookedAt, Status) VALUES (5, 11, 1, DATEADD(DAY, -3, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 6
WHERE ScreeningID = 5 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'B' AND SeatNumber IN (1, 2, 3));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (6, 12, DATEADD(DAY, -2, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 7
WHERE ScreeningID = 6 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'C' AND SeatNumber IN (1, 2));

INSERT INTO Booking (ScreeningID, SoldByAccountID, WalkInName, WalkInPhone, BookedAt, Status) VALUES (7, 4, 'Laila Nabil', '01222222202', DATEADD(HOUR, 16, @DayM1), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 8
WHERE ScreeningID = 7 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'E' AND SeatNumber IN (5));

-- 9-10: the screening that starts soon
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (8, 13, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 9
WHERE ScreeningID = 8 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'C' AND SeatNumber IN (3, 4));

INSERT INTO Booking (ScreeningID, SoldByAccountID, WalkInName, WalkInPhone, BookedAt, Status) VALUES (8, 3, 'Tarek Fawzy', '01222222203', DATEADD(HOUR, -1, GETDATE()), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 10
WHERE ScreeningID = 8 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'A' AND SeatNumber IN (5));

-- 11-23: future screenings, paid
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (10, 7, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 11
WHERE ScreeningID = 10 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'D' AND SeatNumber IN (4, 5));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (9, 14, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 12
WHERE ScreeningID = 9 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'C' AND SeatNumber IN (6));

INSERT INTO Booking (ScreeningID, CustomerAccountID, PromotionID, BookedAt, Status) VALUES (11, 15, 2, DATEADD(DAY, -2, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 13
WHERE ScreeningID = 11 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'B' AND SeatNumber IN (2, 3));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (12, 16, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 14
WHERE ScreeningID = 12 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'A' AND SeatNumber IN (1, 2));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (13, 17, DATEADD(DAY, -3, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 15
WHERE ScreeningID = 13 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'E' AND SeatNumber IN (3, 4));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (14, 18, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 16
WHERE ScreeningID = 14 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'C' AND SeatNumber IN (5, 6, 7));

INSERT INTO Booking (ScreeningID, SoldByAccountID, WalkInName, WalkInPhone, BookedAt, Status) VALUES (15, 5, 'Nour Adel', '01222222204', DATEADD(HOUR, -3, GETDATE()), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 17
WHERE ScreeningID = 15 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'B' AND SeatNumber IN (5));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (16, 19, DATEADD(DAY, -2, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 18
WHERE ScreeningID = 16 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'D' AND SeatNumber IN (1, 2));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (17, 20, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 19
WHERE ScreeningID = 17 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'A' AND SeatNumber IN (4));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (18, 21, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 20
WHERE ScreeningID = 18 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'C' AND SeatNumber IN (8));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (19, 22, DATEADD(DAY, -2, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 21
WHERE ScreeningID = 19 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'E' AND SeatNumber IN (6, 7));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (20, 8, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 22
WHERE ScreeningID = 20 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'B' AND SeatNumber IN (6));

INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (21, 9, DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 23
WHERE ScreeningID = 21 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 3 AND RowLabel = 'D' AND SeatNumber IN (7));

-- 24-25: paid now, cancelled further down (by the customer, and by a clerk)
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status) VALUES (10, 10, DATEADD(DAY, -2, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 24
WHERE ScreeningID = 10 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 1 AND RowLabel = 'B' AND SeatNumber IN (1, 2));

INSERT INTO Booking (ScreeningID, SoldByAccountID, WalkInName, WalkInPhone, BookedAt, Status) VALUES (11, 4, 'Sherif Kamal', '01222222205', DATEADD(DAY, -1, @Today), 'CONFIRMED');
UPDATE SeatAllocation SET Status = 'CONFIRMED', BookingID = 25
WHERE ScreeningID = 11 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'A' AND SeatNumber IN (3));

-- 26: seats on hold right now, not paid yet (the hold ends 10 minutes after the script runs)
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status, TotalAmount) VALUES (12, 11, GETDATE(), 'PENDING', 120);
UPDATE SeatAllocation SET Status = 'HELD', BookingID = 26, HoldExpiresAt = DATEADD(MINUTE, 10, GETDATE())
WHERE ScreeningID = 12 AND SeatID IN (SELECT SeatID FROM Seat WHERE AuditoriumID = 2 AND RowLabel = 'C' AND SeatNumber IN (2));

-- 27-28: holds that ran out without payment (28 also had a failed card payment)
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status, TotalAmount) VALUES (9, 12, DATEADD(DAY, -1, @Today), 'EXPIRED', 120);
INSERT INTO Booking (ScreeningID, CustomerAccountID, BookedAt, Status, TotalAmount) VALUES (14, 13, DATEADD(DAY, -1, @Today), 'EXPIRED', 220);

-- ===== Tickets, prices and payments =====

-- A ticket for every sold seat, with the base price and seat surcharge saved on it
INSERT INTO Ticket (BookingID, AllocationID, BasePriceAtSale, SurchargeAtSale, ChargedPrice)
SELECT sa.BookingID, sa.AllocationID, sc.BasePrice, c.Surcharge, sc.BasePrice + c.Surcharge
FROM SeatAllocation sa
JOIN Screening sc   ON sa.ScreeningID = sc.ScreeningID
JOIN Seat se        ON sa.SeatID = se.SeatID
JOIN SeatCategory c ON se.CategoryID = c.CategoryID
WHERE sa.Status = 'CONFIRMED';

-- The 3D and IMAX rules apply to tickets of 3D and IMAX screenings
INSERT INTO TicketPricingRule (TicketID, RuleID, AppliedAmount)
SELECT t.TicketID, r.RuleID, r.AdjustmentAmount
FROM Ticket t
JOIN SeatAllocation sa ON t.AllocationID = sa.AllocationID
JOIN Screening sc      ON sa.ScreeningID = sc.ScreeningID
JOIN PricingRule r     ON r.Format = sc.Format
WHERE r.IsActive = 1
  AND CAST(sc.StartsAt AS DATE) >= r.ValidFrom
  AND CAST(sc.StartsAt AS DATE) < r.ValidTo;

UPDATE Ticket
SET ChargedPrice = ChargedPrice + ISNULL((SELECT SUM(AppliedAmount) FROM TicketPricingRule tp WHERE tp.TicketID = Ticket.TicketID), 0);

-- Promo codes: booking 6 used WELCOME10 (3 x 120 = 360, 10% off = 36),
-- booking 13 used EID20 (2 x 140 = 280, 20% off = 56)
UPDATE Ticket SET ChargedPrice = ChargedPrice * 0.90 WHERE BookingID = 6;
UPDATE Booking SET DiscountAmount = 36 WHERE BookingID = 6;
UPDATE Ticket SET ChargedPrice = ChargedPrice * 0.80 WHERE BookingID = 13;
UPDATE Booking SET DiscountAmount = 56 WHERE BookingID = 13;

-- Booking total = the sum of its tickets (unpaid bookings keep their quoted total)
UPDATE Booking
SET TotalAmount = (SELECT SUM(ChargedPrice) FROM Ticket WHERE Ticket.BookingID = Booking.BookingID)
WHERE EXISTS (SELECT * FROM Ticket WHERE Ticket.BookingID = Booking.BookingID);

-- Online bookings were paid by card
INSERT INTO Payment (BookingID, AttemptedAt, Amount, Method, Status)
SELECT BookingID, BookedAt, TotalAmount, 'CARD', 'SUCCEEDED'
FROM Booking WHERE Status = 'CONFIRMED' AND SoldByAccountID IS NULL;

-- Counter bookings were paid in cash to the clerk who sold them (booking 8 paid by card at the counter)
INSERT INTO Payment (BookingID, RecordedByAccountID, AttemptedAt, Amount, Method, Status)
SELECT BookingID, SoldByAccountID, BookedAt, TotalAmount, 'CASH', 'SUCCEEDED'
FROM Booking WHERE Status = 'CONFIRMED' AND SoldByAccountID IS NOT NULL;
UPDATE Payment SET Method = 'CARD' WHERE BookingID = 8;

-- Failed card payments: booking 12 succeeded on the second try, booking 28 never paid
UPDATE Payment SET AttemptedAt = DATEADD(MINUTE, 5, AttemptedAt) WHERE BookingID = 12 AND Status = 'SUCCEEDED';
INSERT INTO Payment (BookingID, AttemptedAt, Amount, Method, Status) VALUES
(12, DATEADD(MINUTE, 1, DATEADD(DAY, -1, @Today)), 120, 'CARD', 'FAILED'),
(28, DATEADD(MINUTE, 2, DATEADD(DAY, -1, @Today)), 220, 'CARD', 'FAILED');

-- ===== Admission =====
-- Tickets of past screenings that were scanned at the door (10 minutes before the start).
-- Bookings 5 and 7 did not show up, so their tickets stay VALID.
UPDATE Ticket SET Status = 'USED', ValidatedByAccountID = 3,
       UsedAt = (SELECT DATEADD(MINUTE, -10, StartsAt) FROM Screening WHERE ScreeningID = 1)
WHERE BookingID IN (1, 2);
UPDATE Ticket SET Status = 'USED', ValidatedByAccountID = 3,
       UsedAt = (SELECT DATEADD(MINUTE, -10, StartsAt) FROM Screening WHERE ScreeningID = 2)
WHERE BookingID = 3;
UPDATE Ticket SET Status = 'USED', ValidatedByAccountID = 4,
       UsedAt = (SELECT DATEADD(MINUTE, -10, StartsAt) FROM Screening WHERE ScreeningID = 3)
WHERE BookingID = 4;
UPDATE Ticket SET Status = 'USED', ValidatedByAccountID = 4,
       UsedAt = (SELECT DATEADD(MINUTE, -10, StartsAt) FROM Screening WHERE ScreeningID = 5)
WHERE BookingID = 6;
UPDATE Ticket SET Status = 'USED', ValidatedByAccountID = 5,
       UsedAt = (SELECT DATEADD(MINUTE, -10, StartsAt) FROM Screening WHERE ScreeningID = 7)
WHERE BookingID = 8;

-- ===== Cancellations =====

-- Booking 24 cancelled by the customer (Hana), booking 25 by clerk Nada: refund, void tickets, free seats, audit
EXEC sp_CancelBooking @BookingID = 24, @ActorAccountID = 10;
EXEC sp_CancelBooking @BookingID = 25, @ActorAccountID = 4;

-- Screening 24 was cancelled by the admin before anyone booked it, so its seats are blocked
UPDATE Screening SET Status = 'CANCELLED' WHERE ScreeningID = 24;
UPDATE SeatAllocation SET Status = 'BLOCKED' WHERE ScreeningID = 24;

-- ===== Audit log =====
-- The other admin actions from the last days (booking 25's cancellation was logged by the procedure)

INSERT INTO AuditLog (ActorAccountID, ActionAt, ActionType, TargetType, TargetReference, OldValue, NewValue) VALUES
(1, DATEADD(DAY, -20, @Today), 'PRICE_CHANGED',       'PRICING_RULE',  1,  'AdjustmentAmount=15.00', 'AdjustmentAmount=20.00'),
(1, DATEADD(DAY, -15, @Today), 'PRICE_CHANGED',       'SEAT_CATEGORY', 2,  'Surcharge=40.00',        'Surcharge=50.00'),
(2, DATEADD(DAY, -10, @Today), 'PROMOTION_CHANGED',   'PROMOTION',     5,  'IsActive=1',             'IsActive=0'),
(1, DATEADD(DAY, -7, @Today),  'ACCOUNT_DEACTIVATED', 'ACCOUNT',       6,  'IsActive=1',             'IsActive=0'),
(2, DATEADD(DAY, -1, @Today),  'SCREENING_CANCELLED', 'SCREENING',     24, 'Status=SCHEDULED',       'Status=CANCELLED');
GO
