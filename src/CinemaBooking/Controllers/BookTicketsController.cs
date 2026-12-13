using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    // Customer booking: browse movies, pick a screening, check a promo code, and the hold timer.
    // The seat map and holding the seats are in CounterSaleController (GetSeatMap, HoldSeats).
    public partial class Controller
    {
        // Published movies whose title contains the search text. genreId 0 = every genre.
        public DataTable SearchMovies(string title, int genreId)
        {
            string query =
                "SELECT m.MovieID, m.Title, m.DurationMinutes AS [Duration (min)], m.AgeRating AS [Age Rating], " +
                "STRING_AGG(g.Name, ', ') AS Genres " +
                "FROM Movie m " +
                "LEFT JOIN MovieGenre mg ON mg.MovieID = m.MovieID " +
                "LEFT JOIN Genre g ON g.GenreID = mg.GenreID " +
                "WHERE m.IsPublished = 1 AND m.Title LIKE '%' + @Title + '%' " +
                "AND (@GenreID = 0 OR m.MovieID IN (SELECT MovieID FROM MovieGenre WHERE GenreID = @GenreID)) " +
                "GROUP BY m.MovieID, m.Title, m.DurationMinutes, m.AgeRating " +
                "ORDER BY m.Title;";
            var p = new Dictionary<string, object> { { "@Title", title }, { "@GenreID", genreId } };
            return dbMan.ExecuteReader(query, p);
        }

        // Upcoming screenings of one movie, with free seats and the cheapest seat price.
        public DataTable GetMovieScreenings(int movieId)
        {
            string query =
                "SELECT s.ScreeningID, s.StartsAt AS [Starts At], s.Format, s.HallName AS Hall, " +
                "(SELECT COUNT(*) FROM vw_SeatPrice sp WHERE sp.ScreeningID = s.ScreeningID AND sp.Status = 'AVAILABLE') AS [Free Seats], " +
                "(SELECT MIN(sp.SeatPrice) FROM vw_SeatPrice sp WHERE sp.ScreeningID = s.ScreeningID AND sp.Status <> 'BLOCKED') AS [Price From] " +
                "FROM vw_Schedule s " +
                "WHERE s.MovieID = @MovieID AND s.Status = 'SCHEDULED' AND s.StartsAt > GETDATE() " +
                "ORDER BY s.StartsAt;";
            var p = new Dictionary<string, object> { { "@MovieID", movieId } };
            return dbMan.ExecuteReader(query, p);
        }

        // The pricing rules that apply to a screening, for the price breakdown
        public DataTable GetScreeningRules(int screeningId)
        {
            string query = "SELECT RuleName, AdjustmentAmount FROM vw_ScreeningMatchingRules " +
                           "WHERE ScreeningID = @ScreeningID ORDER BY RuleName;";
            var p = new Dictionary<string, object> { { "@ScreeningID", screeningId } };
            return dbMan.ExecuteReader(query, p);
        }

        // The discount % of a promo code that can be used now (active, in its dates, uses left), or -1 if it can't.
        // A use = a booking with a successful payment.
        public decimal GetPromoDiscount(string code)
        {
            string query =
                "SELECT DiscountPercent FROM Promotion p " +
                "WHERE p.Code = @Code AND p.IsActive = 1 AND GETDATE() BETWEEN p.ValidFrom AND p.ValidTo " +
                "AND (SELECT COUNT(*) FROM Booking b WHERE b.PromotionID = p.PromotionID " +
                "     AND EXISTS (SELECT 1 FROM Payment pay WHERE pay.BookingID = b.BookingID AND pay.Status = 'SUCCEEDED')) < p.UsageLimit;";
            var p = new Dictionary<string, object> { { "@Code", code.Trim().ToUpper() } };
            object result = dbMan.ExecuteScalar(query, p);
            if (result == null || result == DBNull.Value)
                return -1;
            return Convert.ToDecimal(result);
        }

        // Seconds left on a booking's hold, by the database clock (0 when it is over).
        public int GetHoldSecondsLeft(int bookingId)
        {
            string query = "SELECT DATEDIFF(SECOND, GETDATE(), MIN(HoldExpiresAt)) FROM SeatAllocation " +
                           "WHERE BookingID = @BookingID AND Status = 'HELD';";
            var p = new Dictionary<string, object> { { "@BookingID", bookingId } };
            object result = dbMan.ExecuteScalar(query, p);
            if (result == null || result == DBNull.Value)
                return 0;
            return Math.Max(0, Convert.ToInt32(result));
        }
    }
}
