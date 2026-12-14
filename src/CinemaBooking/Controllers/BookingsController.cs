using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    public partial class Controller
    {
        public DataTable GetMyBookings(int accountId)
        {
            string query = "SELECT BookingID AS [Booking No], Title AS Movie, HallName AS Hall, StartsAt AS [Starts At], " +
                           "Status, TotalAmount AS Total, PaidAmount AS Paid, RefundAmount AS Refunded " +
                           "FROM vw_BookingDetails WHERE CustomerAccountID = @AccountID ORDER BY StartsAt DESC;";
            var p = new Dictionary<string, object> { { "@AccountID", accountId } };
            return dbMan.ExecuteReader(query, p);
        }

        public DataTable FindBookings(string search)
        {
            string query = "SELECT BookingID AS [Booking No], CustomerName AS Customer, CustomerPhone AS Phone, " +
                           "Title AS Movie, StartsAt AS [Starts At], Status, TotalAmount AS Total, " +
                           "PaidAmount AS Paid, RefundAmount AS Refunded " +
                           "FROM vw_BookingDetails " +
                           "WHERE CAST(BookingID AS NVARCHAR(20)) = @Search " +
                           "OR CustomerName LIKE '%' + @Search + '%' " +
                           "OR CustomerPhone = @Search " +
                           "OR CustomerEmail LIKE '%' + @Search + '%' " +
                           "ORDER BY StartsAt DESC;";
            var p = new Dictionary<string, object> { { "@Search", search } };
            return dbMan.ExecuteReader(query, p);
        }

        public DataTable GetBookingTickets(int bookingId)
        {
            string query = "SELECT TicketID AS [Ticket No], RowLabel AS [Row], SeatNumber AS Seat, " +
                           "CategoryName AS Category, ChargedPrice AS Price, Status " +
                           "FROM vw_TicketDetails WHERE BookingID = @BookingID ORDER BY RowLabel, SeatNumber;";
            var p = new Dictionary<string, object> { { "@BookingID", bookingId } };
            return dbMan.ExecuteReader(query, p);
        }

        public DataTable GetBookingDetails(int bookingId)
        {
            string query = "SELECT * FROM vw_BookingDetails WHERE BookingID = @BookingID;";
            var p = new Dictionary<string, object> { { "@BookingID", bookingId } };
            return dbMan.ExecuteReader(query, p);
        }

        public int CancelBooking(int bookingId, int actorAccountId)
        {
            string query = "EXEC sp_CancelBooking @BookingID, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@BookingID", bookingId },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }
    }
}
