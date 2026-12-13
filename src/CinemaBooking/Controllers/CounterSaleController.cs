using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    // Hold seats, the seat map, and the clerk's counter sale.
    public partial class Controller
    {
        // Upcoming screenings with their free seats. Empty search = all of them.
        public DataTable GetUpcomingScreenings(string search)
        {
            string query = "SELECT s.ScreeningID, s.Title AS Movie, s.HallName AS Hall, s.StartsAt AS [Starts At], " +
                           "s.Format, s.BasePrice AS [Base Price], " +
                           "(SELECT COUNT(*) FROM SeatAllocation sa WHERE sa.ScreeningID = s.ScreeningID " +
                           " AND (sa.Status = 'AVAILABLE' OR (sa.Status = 'HELD' AND sa.HoldExpiresAt < GETDATE()))) AS [Free Seats] " +
                           "FROM vw_Schedule s " +
                           "WHERE s.Status = 'SCHEDULED' AND s.StartsAt > GETDATE() " +
                           "AND s.Title LIKE '%' + @Search + '%' " +
                           "ORDER BY s.StartsAt;";
            var p = new Dictionary<string, object> { { "@Search", search } };
            return dbMan.ExecuteReader(query, p);
        }

        // The seats of one screening for the seat map. A hold whose 10 minutes are over is shown as AVAILABLE.
        public DataTable GetSeatMap(int screeningId)
        {
            string query = "SELECT SeatID, RowLabel, SeatNumber, CategoryName, Surcharge, " +
                           "CASE WHEN Status = 'HELD' AND HoldExpiresAt < GETDATE() THEN 'AVAILABLE' ELSE Status END AS Status " +
                           "FROM vw_SeatMap WHERE ScreeningID = @ScreeningID ORDER BY RowLabel, SeatNumber;";
            var p = new Dictionary<string, object> { { "@ScreeningID", screeningId } };
            return dbMan.ExecuteReader(query, p);
        }

        // Active customer accounts whose name or email contains the search text, or whose phone is the search text.
        public DataTable SearchCustomers(string search)
        {
            string query = "SELECT AccountID, FullName + ' (' + ISNULL(Phone, Email) + ')' AS DisplayName " +
                           "FROM Account " +
                           "WHERE Role = 'CUSTOMER' AND IsActive = 1 " +
                           "AND (FullName LIKE '%' + @Search + '%' OR Email LIKE '%' + @Search + '%' OR Phone = @Search) " +
                           "ORDER BY FullName;";
            var p = new Dictionary<string, object> { { "@Search", search } };
            return dbMan.ExecuteReader(query, p);
        }

        // Holds the seats for 10 minutes (see sp_HoldSeats). Returns the new booking number, or 0 if it failed.
        // Online: customerId set, soldById null. Counter: soldById set, and either customerId or walk-in name and phone.
        public int HoldSeats(int screeningId, List<int> seatIds, int? customerId, int? soldById,
                             string walkInName, string walkInPhone, string promoCode)
        {
            string query = "EXEC sp_HoldSeats @ScreeningID, @SeatIDs, @CustomerAccountID, @SoldByAccountID, " +
                           "@WalkInName, @WalkInPhone, @PromoCode;";
            var p = new Dictionary<string, object>
            {
                { "@ScreeningID", screeningId },
                { "@SeatIDs", string.Join(",", seatIds) },
                { "@CustomerAccountID", customerId },
                { "@SoldByAccountID", soldById },
                { "@WalkInName", walkInName },
                { "@WalkInPhone", walkInPhone },
                { "@PromoCode", string.IsNullOrWhiteSpace(promoCode) ? null : promoCode.Trim().ToUpper() }
            };
            object result = dbMan.ExecuteScalar(query, p);
            if (result == null || result == DBNull.Value)
                return 0;
            return Convert.ToInt32(result);
        }
    }
}
