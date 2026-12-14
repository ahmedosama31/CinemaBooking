using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    public partial class Controller
    {
        public int ReleaseExpiredHolds()
        {
            return dbMan.ExecuteNonQuery("EXEC sp_ReleaseExpiredHolds;");
        }

        public DataTable GetBookingForPayment(int bookingId)
        {
            string query = "SELECT BookingID, Status, CustomerName, Title, HallName, StartsAt, " +
                           "PromoCode, DiscountAmount, TotalAmount " +
                           "FROM vw_BookingDetails WHERE BookingID = @BookingID;";
            var p = new Dictionary<string, object> { { "@BookingID", bookingId } };
            return dbMan.ExecuteReader(query, p);
        }

        public DataTable GetHeldSeats(int bookingId)
        {
            string query = "SELECT sm.RowLabel AS [Row], sm.SeatNumber AS Seat, sm.CategoryName AS Category, " +
                           "sp.SeatPrice AS Price, sm.Status, sm.HoldExpiresAt AS [Held Until] " +
                           "FROM vw_SeatMap sm " +
                           "JOIN vw_SeatPrice sp ON sp.AllocationID = sm.AllocationID " +
                           "WHERE sm.BookingID = @BookingID ORDER BY sm.RowLabel, sm.SeatNumber;";
            var p = new Dictionary<string, object> { { "@BookingID", bookingId } };
            return dbMan.ExecuteReader(query, p);
        }

        // Quote booking using current prices without charging
        public DataTable QuoteBooking(int bookingId, int actorAccountId)
        {
            string query = "EXEC sp_PayBooking @BookingID, @ActorAccountID, 'CARD', 0, NULL;";
            var p = new Dictionary<string, object>
            {
                { "@BookingID", bookingId },
                { "@ActorAccountID", actorAccountId }
            };
            return dbMan.ExecuteReader(query, p);
        }

        // Returns SUCCEEDED or FAILED row, or null if refused (e.g. price changed)
        public DataTable PayBooking(int bookingId, int actorAccountId, string method, bool cardApproved, decimal acceptedTotal)
        {
            string query = "EXEC sp_PayBooking @BookingID, @ActorAccountID, @Method, @CardApproved, @AcceptedTotal;";
            var p = new Dictionary<string, object>
            {
                { "@BookingID", bookingId },
                { "@ActorAccountID", actorAccountId },
                { "@Method", method },
                { "@CardApproved", cardApproved },
                { "@AcceptedTotal", acceptedTotal }
            };
            return dbMan.ExecuteReader(query, p);
        }

        public DataTable GetTicketForValidation(int ticketId)
        {
            string query = "SELECT TicketID, CustomerName, Title, HallName, StartsAt, EndsAt, ScreeningStatus, " +
                           "BookingStatus, RowLabel, SeatNumber, CategoryName, Status, UsedAt, ValidatedByName " +
                           "FROM vw_TicketDetails WHERE TicketID = @TicketID;";
            var p = new Dictionary<string, object> { { "@TicketID", ticketId } };
            return dbMan.ExecuteReader(query, p);
        }

        public DataTable ValidateTicket(int ticketId, int clerkAccountId)
        {
            string query = "EXEC sp_ValidateTicket @TicketID, @ClerkAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@TicketID", ticketId },
                { "@ClerkAccountID", clerkAccountId }
            };
            return dbMan.ExecuteReader(query, p);
        }
    }
}
