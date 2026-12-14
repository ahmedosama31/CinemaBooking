using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    // Payment, releasing expired seat holds, and ticket validation at the door.
    public partial class Controller
    {
        // Frees the seats of every checkout whose 10-minute hold ran out (see sp_ReleaseExpiredHolds).
        // Call it before showing or changing seats. Returns the number of rows changed (0 = nothing had expired).
        public int ReleaseExpiredHolds()
        {
            return dbMan.ExecuteNonQuery("EXEC sp_ReleaseExpiredHolds;");
        }

        // The booking to pay: movie, hall, time, customer, promo code, discount and the quoted total.
        public DataTable GetBookingForPayment(int bookingId)
        {
            string query = "SELECT BookingID, Status, CustomerName, Title, HallName, StartsAt, " +
                           "PromoCode, DiscountAmount, TotalAmount " +
                           "FROM vw_BookingDetails WHERE BookingID = @BookingID;";
            var p = new Dictionary<string, object> { { "@BookingID", bookingId } };
            return dbMan.ExecuteReader(query, p);
        }

        // The seats a booking is holding, with each seat's current price and when the hold runs out.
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

        // Prices a held booking from the current prices and saves that total on the booking, without charging.
        // Returns one row (Status QUOTED, Amount, Note), or null if the booking cannot be paid (the reason is shown).
        // Note is filled when an expired or used-up promo code was removed from the booking.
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

        // Pays a booking (see sp_PayBooking). acceptedTotal is the total shown to the user.
        // Returns one row (PaymentID, Status, Amount) where Status is SUCCEEDED or FAILED (declined card),
        // or null if the payment was refused; the reason is shown in a message
        // (for example the price changed, and the booking now has the new total to accept).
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

        // One ticket with its movie, hall, seat and status, so the clerk can check it before admitting it.
        public DataTable GetTicketForValidation(int ticketId)
        {
            string query = "SELECT TicketID, CustomerName, Title, HallName, StartsAt, EndsAt, ScreeningStatus, " +
                           "BookingStatus, RowLabel, SeatNumber, CategoryName, Status, UsedAt, ValidatedByName " +
                           "FROM vw_TicketDetails WHERE TicketID = @TicketID;";
            var p = new Dictionary<string, object> { { "@TicketID", ticketId } };
            return dbMan.ExecuteReader(query, p);
        }

        // Admits a ticket (see sp_ValidateTicket). Returns the admitted ticket's details,
        // or null if it was refused; the reason (already used, not open yet...) is shown in a message.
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
