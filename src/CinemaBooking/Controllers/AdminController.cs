using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    // Admin setup (movies, genres, halls, seat categories, seats, screenings,
    // pricing rules, promotions) and cancel screening.
    public partial class Controller
    {
        // ===== Movies & genres =====

        public DataTable GetAllMovies()
        {
            string query =
                "SELECT m.MovieID, m.Title, m.DurationMinutes AS [Duration (min)], " +
                "m.AgeRating AS [Age Rating], m.IsPublished AS Published, " +
                "STRING_AGG(g.Name, ', ') AS Genres " +
                "FROM Movie m " +
                "LEFT JOIN MovieGenre mg ON mg.MovieID = m.MovieID " +
                "LEFT JOIN Genre g ON g.GenreID = mg.GenreID " +
                "GROUP BY m.MovieID, m.Title, m.DurationMinutes, m.AgeRating, m.IsPublished " +
                "ORDER BY m.Title;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetAllGenres()
        {
            string query = "SELECT GenreID, Name FROM Genre ORDER BY Name;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetMovieGenreIds(int movieId)
        {
            string query = "SELECT GenreID FROM MovieGenre WHERE MovieID = @MovieID;";
            var p = new Dictionary<string, object> { { "@MovieID", movieId } };
            return dbMan.ExecuteReader(query, p);
        }

        public int AddGenre(string name)
        {
            string query = "INSERT INTO Genre (Name) VALUES (@Name);";
            var p = new Dictionary<string, object> { { "@Name", name.Trim() } };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int AddMovie(string title, int durationMinutes, string ageRating, bool isPublished, List<int> genreIds)
        {
            if (genreIds == null || genreIds.Count == 0)
                return 0;

            string insertMovie =
                "INSERT INTO Movie (Title, DurationMinutes, AgeRating, IsPublished) " +
                "VALUES (@Title, @DurationMinutes, @AgeRating, @IsPublished); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var p = new Dictionary<string, object>
            {
                { "@Title", title.Trim() },
                { "@DurationMinutes", durationMinutes },
                { "@AgeRating", ageRating },
                { "@IsPublished", isPublished }
            };

            object newIdObj = dbMan.ExecuteScalar(insertMovie, p);
            if (newIdObj == null || newIdObj == DBNull.Value)
                return 0;

            int newMovieId = Convert.ToInt32(newIdObj);
            foreach (int genreId in genreIds)
            {
                string insertGenre = "INSERT INTO MovieGenre (MovieID, GenreID) VALUES (@MovieID, @GenreID);";
                var gp = new Dictionary<string, object>
                {
                    { "@MovieID", newMovieId },
                    { "@GenreID", genreId }
                };
                dbMan.ExecuteNonQuery(insertGenre, gp);
            }
            return newMovieId;
        }

        public int UpdateMovie(int movieId, string title, int durationMinutes, string ageRating, bool isPublished, List<int> genreIds)
        {
            if (genreIds == null || genreIds.Count == 0)
                return 0;

            string updateQuery =
                "UPDATE Movie SET Title = @Title, DurationMinutes = @DurationMinutes, " +
                "AgeRating = @AgeRating, IsPublished = @IsPublished WHERE MovieID = @MovieID;";
            var p = new Dictionary<string, object>
            {
                { "@MovieID", movieId },
                { "@Title", title.Trim() },
                { "@DurationMinutes", durationMinutes },
                { "@AgeRating", ageRating },
                { "@IsPublished", isPublished }
            };

            int rows = dbMan.ExecuteNonQuery(updateQuery, p);
            if (rows == 0)
                return 0;

            dbMan.ExecuteNonQuery("DELETE FROM MovieGenre WHERE MovieID = @MovieID;",
                new Dictionary<string, object> { { "@MovieID", movieId } });

            foreach (int genreId in genreIds)
            {
                dbMan.ExecuteNonQuery("INSERT INTO MovieGenre (MovieID, GenreID) VALUES (@MovieID, @GenreID);",
                    new Dictionary<string, object> { { "@MovieID", movieId }, { "@GenreID", genreId } });
            }
            return rows;
        }

        // ===== Auditoriums, seat categories and seats =====

        public DataTable GetAuditoriums()
        {
            string query = "SELECT AuditoriumID, Name FROM Auditorium ORDER BY Name;";
            return dbMan.ExecuteReader(query);
        }

        public int AddAuditorium(string name)
        {
            string query = "INSERT INTO Auditorium (Name) VALUES (@Name);";
            var p = new Dictionary<string, object> { { "@Name", name.Trim() } };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public DataTable GetSeatCategories()
        {
            string query = "SELECT CategoryID, Name, Surcharge FROM SeatCategory ORDER BY Name;";
            return dbMan.ExecuteReader(query);
        }

        public int AddSeatCategory(string name, decimal surcharge)
        {
            string query = "INSERT INTO SeatCategory (Name, Surcharge) VALUES (@Name, @Surcharge);";
            var p = new Dictionary<string, object>
            {
                { "@Name", name.Trim() },
                { "@Surcharge", surcharge }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int UpdateSeatCategory(int categoryId, string name, decimal newSurcharge, int actorAccountId)
        {
            string query = "EXEC sp_UpdateSeatCategory @CategoryID, @Name, @NewSurcharge, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@CategoryID", categoryId },
                { "@Name", name.Trim() },
                { "@NewSurcharge", newSurcharge },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public DataTable GetSeatsByAuditorium(int auditoriumId)
        {
            string query =
                "SELECT s.SeatID, s.RowLabel AS [Row], s.SeatNumber AS [Seat], " +
                "c.Name AS Category, s.CategoryID, c.Surcharge, s.IsUsable AS Usable " +
                "FROM Seat s " +
                "JOIN SeatCategory c ON s.CategoryID = c.CategoryID " +
                "WHERE s.AuditoriumID = @AuditoriumID " +
                "ORDER BY s.RowLabel, s.SeatNumber;";
            var p = new Dictionary<string, object> { { "@AuditoriumID", auditoriumId } };
            return dbMan.ExecuteReader(query, p);
        }

        public int AddSeat(int auditoriumId, int categoryId, string rowLabel, int seatNumber)
        {
            string query = "EXEC sp_AddSeat @AuditoriumID, @CategoryID, @RowLabel, @SeatNumber;";
            var p = new Dictionary<string, object>
            {
                { "@AuditoriumID", auditoriumId },
                { "@CategoryID", categoryId },
                { "@RowLabel", rowLabel.Trim().ToUpper() },
                { "@SeatNumber", seatNumber }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int SetSeatUsability(int seatId, bool isUsable)
        {
            string query = "EXEC sp_SetSeatUsability @SeatID, @IsUsable;";
            var p = new Dictionary<string, object>
            {
                { "@SeatID", seatId },
                { "@IsUsable", isUsable }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        // ===== Screenings & cancel screening =====

        public DataTable GetAllScreenings()
        {
            string query =
                "SELECT ScreeningID, Title AS Movie, HallName AS Hall, " +
                "StartsAt AS [Starts At], EndsAt AS [Ends At], Format, BasePrice AS [Base Price], Status " +
                "FROM vw_Schedule ORDER BY StartsAt DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetFutureScheduledScreenings()
        {
            string query =
                "SELECT ScreeningID, " +
                "Title + ' | ' + HallName + ' | ' + CONVERT(VARCHAR(16), StartsAt, 120) + ' (' + Format + ')' AS DisplayText, " +
                "Title AS Movie, HallName AS Hall, StartsAt AS [Starts At], EndsAt AS [Ends At], " +
                "Format, BasePrice AS [Base Price] " +
                "FROM vw_Schedule " +
                "WHERE Status = 'SCHEDULED' AND StartsAt > GETDATE() " +
                "ORDER BY StartsAt;";
            return dbMan.ExecuteReader(query);
        }

        public int CreateScreening(int movieId, int auditoriumId, DateTime startsAt, string format, decimal basePrice)
        {
            string query = "EXEC sp_CreateScreening @MovieID, @AuditoriumID, @StartsAt, @Format, @BasePrice;";
            var p = new Dictionary<string, object>
            {
                { "@MovieID", movieId },
                { "@AuditoriumID", auditoriumId },
                { "@StartsAt", startsAt },
                { "@Format", format },
                { "@BasePrice", basePrice }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int UpdateScreeningBasePrice(int screeningId, decimal newBasePrice, int actorAccountId)
        {
            string query = "EXEC sp_UpdateScreeningBasePrice @ScreeningID, @NewBasePrice, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@ScreeningID", screeningId },
                { "@NewBasePrice", newBasePrice },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public DataTable GetScreeningCancelSummary(int screeningId)
        {
            string query =
                "SELECT s.ScreeningID, s.Title, s.HallName, s.StartsAt, s.Format, s.Status, " +
                "(SELECT COUNT(*) FROM Booking b WHERE b.ScreeningID = s.ScreeningID AND b.Status IN ('PENDING', 'CONFIRMED')) AS ActiveBookings, " +
                "(SELECT COUNT(*) FROM Ticket t JOIN Booking b ON t.BookingID = b.BookingID WHERE b.ScreeningID = s.ScreeningID AND t.Status IN ('VALID', 'USED')) AS ActiveTickets, " +
                "ISNULL((SELECT SUM(p.Amount) FROM Payment p JOIN Booking b ON p.BookingID = b.BookingID WHERE b.ScreeningID = s.ScreeningID AND p.Status = 'SUCCEEDED' AND NOT EXISTS (SELECT 1 FROM Refund r WHERE r.PaymentID = p.PaymentID)), 0) AS TotalRefundAmount " +
                "FROM vw_Schedule s WHERE s.ScreeningID = @ScreeningID;";
            var p = new Dictionary<string, object> { { "@ScreeningID", screeningId } };
            return dbMan.ExecuteReader(query, p);
        }

        public int CancelScreening(int screeningId, int actorAccountId)
        {
            string query = "EXEC sp_CancelScreening @ScreeningID, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@ScreeningID", screeningId },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        // ===== Pricing rules =====

        public DataTable GetPricingRules()
        {
            string query =
                "SELECT RuleID, Name, ValidFrom AS [Valid From], ValidTo AS [Valid To], " +
                "TimeFrom AS [Time From], TimeTo AS [Time To], DayType AS [Day Type], " +
                "Format, AdjustmentAmount AS Adjustment, IsActive AS Active " +
                "FROM PricingRule ORDER BY ValidFrom DESC, Name;";
            return dbMan.ExecuteReader(query);
        }

        public int CreatePricingRule(string name, DateTime validFrom, DateTime validTo,
            TimeSpan? timeFrom, TimeSpan? timeTo, string dayType, string format,
            decimal adjustmentAmount, int actorAccountId)
        {
            string query =
                "EXEC sp_CreatePricingRule @Name, @ValidFrom, @ValidTo, @TimeFrom, @TimeTo, " +
                "@DayType, @Format, @AdjustmentAmount, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@Name", name.Trim() },
                { "@ValidFrom", validFrom.Date },
                { "@ValidTo", validTo.Date },
                { "@TimeFrom", timeFrom },
                { "@TimeTo", timeTo },
                { "@DayType", string.IsNullOrEmpty(dayType) ? null : dayType },
                { "@Format", string.IsNullOrEmpty(format) ? null : format },
                { "@AdjustmentAmount", adjustmentAmount },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int UpdatePricingRule(int ruleId, string name, DateTime validFrom, DateTime validTo,
            TimeSpan? timeFrom, TimeSpan? timeTo, string dayType, string format,
            decimal adjustmentAmount, bool isActive, int actorAccountId)
        {
            string query =
                "EXEC sp_UpdatePricingRule @RuleID, @Name, @ValidFrom, @ValidTo, @TimeFrom, @TimeTo, " +
                "@DayType, @Format, @AdjustmentAmount, @IsActive, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@RuleID", ruleId },
                { "@Name", name.Trim() },
                { "@ValidFrom", validFrom.Date },
                { "@ValidTo", validTo.Date },
                { "@TimeFrom", timeFrom },
                { "@TimeTo", timeTo },
                { "@DayType", string.IsNullOrEmpty(dayType) ? null : dayType },
                { "@Format", string.IsNullOrEmpty(format) ? null : format },
                { "@AdjustmentAmount", adjustmentAmount },
                { "@IsActive", isActive },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        // ===== Promotions =====

        // Used = bookings with a successful payment (a refund does not give the use back).
        public DataTable GetPromotionsWithUsage()
        {
            string query =
                "SELECT p.PromotionID, p.Code, p.Occasion, p.DiscountPercent AS [Discount %], " +
                "p.ValidFrom AS [Valid From], p.ValidTo AS [Valid To], " +
                "(SELECT COUNT(*) FROM Booking b JOIN Payment pay ON pay.BookingID = b.BookingID " +
                " WHERE b.PromotionID = p.PromotionID AND pay.Status = 'SUCCEEDED') AS Used, " +
                "p.UsageLimit AS [Limit], p.IsActive AS Active " +
                "FROM Promotion p " +
                "ORDER BY p.ValidTo DESC, p.Code;";
            return dbMan.ExecuteReader(query);
        }

        public int CreatePromotion(string code, string occasion, decimal discountPercent,
            DateTime validFrom, DateTime validTo, int usageLimit, int actorAccountId)
        {
            string query =
                "EXEC sp_CreatePromotion @Code, @Occasion, @DiscountPercent, @ValidFrom, @ValidTo, @UsageLimit, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@Code", code.Trim().ToUpper() },
                { "@Occasion", occasion.Trim() },
                { "@DiscountPercent", discountPercent },
                { "@ValidFrom", validFrom.Date },
                { "@ValidTo", validTo.Date.AddDays(1).AddSeconds(-1) },   // the code works until the end of that day
                { "@UsageLimit", usageLimit },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int UpdatePromotion(int promotionId, string occasion, decimal discountPercent,
            DateTime validFrom, DateTime validTo, int usageLimit, bool isActive, int actorAccountId)
        {
            string query =
                "EXEC sp_UpdatePromotion @PromotionID, @Occasion, @DiscountPercent, @ValidFrom, @ValidTo, @UsageLimit, @IsActive, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@PromotionID", promotionId },
                { "@Occasion", occasion.Trim() },
                { "@DiscountPercent", discountPercent },
                { "@ValidFrom", validFrom.Date },
                { "@ValidTo", validTo.Date.AddDays(1).AddSeconds(-1) },   // the code works until the end of that day
                { "@UsageLimit", usageLimit },
                { "@IsActive", isActive },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }
    }
}
