using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    public partial class Controller
    {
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

        public DataTable GetSeatMap(int screeningId)
        {
            string query = "SELECT SeatID, RowLabel, SeatNumber, CategoryName, BasePrice, Surcharge, RulesAmount, SeatPrice, Status " +
                           "FROM vw_SeatPrice WHERE ScreeningID = @ScreeningID ORDER BY RowLabel, SeatNumber;";
            var p = new Dictionary<string, object> { { "@ScreeningID", screeningId } };
            return dbMan.ExecuteReader(query, p);
        }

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

        // Online: customerId set; Counter: soldById set with customerId or walk-in name/phone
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
