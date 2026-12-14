using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Pays one booking whose seats are held (simulated payment, no real money).
    // Opened after checkout, with the booking number:
    //     PaymentForm form = new PaymentForm(bookingId);
    //     form.ShowDialog();
    //     if (form.PaymentSucceeded) { ... }
    // A customer pays by card. A clerk at the counter can take card or cash.
    // The card number is only checked for length here; it is never saved.
    public partial class PaymentForm : Form
    {
        Controller controllerObj;
        int bookingId;
        decimal quotedTotal;          // the total shown to the user, sent to the procedure as the accepted total
        DateTime holdUntil;           // when the seat hold runs out
        bool hasHold;

        // True after a successful payment, so the form that opened this one knows the booking is paid
        public bool PaymentSucceeded { get; private set; }

        public PaymentForm(int bookingId)
        {
            InitializeComponent();
            this.bookingId = bookingId;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            // Customers pay online by card; cash is only taken by a clerk at the counter
            methodCombo.Items.Add("Card");
            if (CurrentUser.Role == "CLERK")
                methodCombo.Items.Add("Cash");
            methodCombo.SelectedIndex = 0;

            controllerObj.ReleaseExpiredHolds();

            // Price the booking from the current prices first, so the total shown is the one that will be charged
            DataTable dt = controllerObj.GetBookingForPayment(bookingId);
            if (dt != null && dt.Rows[0]["Status"].ToString() == "PENDING")
            {
                DataTable quote = controllerObj.QuoteBooking(bookingId, CurrentUser.AccountID);
                if (quote != null && quote.Rows[0]["Note"] != DBNull.Value)
                    MessageBox.Show(quote.Rows[0]["Note"].ToString());
            }

            LoadBooking();
        }

        // Shows the booking, its seats and the time left. Called again after every payment attempt,
        // because the total, the promo code or the status may have changed.
        private void LoadBooking()
        {
            DataTable dt = controllerObj.GetBookingForPayment(bookingId);
            if (dt == null)
            {
                MessageBox.Show("Booking not found.");
                this.Close();
                return;
            }

            DataRow row = dt.Rows[0];
            string status = row["Status"].ToString();
            quotedTotal = Convert.ToDecimal(row["TotalAmount"]);

            string promo = "none";
            if (row["PromoCode"] != DBNull.Value)
                promo = row["PromoCode"] + " (" + row["DiscountAmount"] + " EGP off)";

            detailsLabel.Text =
                "Booking No:  " + row["BookingID"] + "\n" +
                "Customer:  " + row["CustomerName"] + "\n" +
                "Movie:  " + row["Title"] + "\n" +
                "Hall:  " + row["HallName"] + "\n" +
                "Starts at:  " + row["StartsAt"] + "\n" +
                "Promo code:  " + promo + "\n" +
                "Total to pay:  " + quotedTotal + " EGP";

            // The seats and when their hold runs out (all seats of a checkout share the same time)
            DataTable seats = controllerObj.GetHeldSeats(bookingId);
            seatsGrid.DataSource = seats;
            hasHold = false;
            if (seats != null)
            {
                foreach (DataRow seat in seats.Rows)
                {
                    if (seat["Held Until"] != DBNull.Value)
                    {
                        DateTime until = Convert.ToDateTime(seat["Held Until"]);
                        if (!hasHold || until < holdUntil)
                            holdUntil = until;
                        hasHold = true;
                    }
                }
            }

            if (status == "CONFIRMED")
            {
                holdTimer.Stop();
                payButton.Enabled = false;
                timeLeftLabel.Text = "This booking is paid.";
                ticketsGrid.DataSource = controllerObj.GetBookingTickets(bookingId);
            }
            else if (status != "PENDING")
            {
                holdTimer.Stop();
                payButton.Enabled = false;
                timeLeftLabel.Text = "This booking is " + status.ToLower() + ", so it cannot be paid.";
            }
            else
            {
                payButton.Enabled = true;
                holdTimer.Start();
                UpdateTimeLeft();
            }
        }

        // Runs every second while the booking is waiting for payment
        private void holdTimer_Tick(object sender, EventArgs e)
        {
            UpdateTimeLeft();
        }

        private void UpdateTimeLeft()
        {
            if (!hasHold)
            {
                timeLeftLabel.Text = "";
                return;
            }

            TimeSpan left = holdUntil - DateTime.Now;
            if (left.TotalSeconds <= 0)
            {
                holdTimer.Stop();
                payButton.Enabled = false;
                timeLeftLabel.Text = "The 10-minute seat hold has run out. Please choose the seats again.";
                return;
            }
            timeLeftLabel.Text = "Time left to pay:  " + left.Minutes.ToString("00") + ":" + left.Seconds.ToString("00");
        }

        private void methodCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cardTextBox.Enabled = methodCombo.Text == "Card";
        }

        private void payButton_Click(object sender, EventArgs e)
        {
            string method = methodCombo.Text == "Cash" ? "CASH" : "CARD";
            bool cardApproved = true;

            if (method == "CARD")
            {
                string card = cardTextBox.Text.Replace(" ", "");
                if (card.Length != 16 || !IsDigits(card))
                {
                    MessageBox.Show("Please enter the 16-digit card number.");
                    return;
                }
                // Simulated bank answer: a card number ending in 0000 is declined
                cardApproved = !card.EndsWith("0000");
            }

            DataTable result = controllerObj.PayBooking(bookingId, CurrentUser.AccountID, method, cardApproved, quotedTotal);
            if (result == null)
            {
                // Refused: the reason was shown. Reload, because the booking may now have a new total to accept.
                LoadBooking();
                return;
            }

            if (result.Rows[0]["Status"].ToString() == "FAILED")
            {
                MessageBox.Show("The card was declined. Nothing was charged.\n" +
                                "You can try another card while the seats are still held.");
                cardTextBox.Text = "";
                return;
            }

            PaymentSucceeded = true;
            cardTextBox.Text = "";
            LoadBooking();

            // List the ticket numbers (the references the customer shows at the door)
            string ticketNumbers = "";
            DataTable tickets = ticketsGrid.DataSource as DataTable;
            if (tickets != null)
            {
                foreach (DataRow ticket in tickets.Rows)
                {
                    if (ticketNumbers != "")
                        ticketNumbers += ", ";
                    ticketNumbers += ticket["Ticket No"].ToString();
                }
            }
            MessageBox.Show("Payment successful: " + result.Rows[0]["Amount"] + " EGP.\n" +
                            "Booking No: " + bookingId + "\nTicket numbers: " + ticketNumbers);
        }

        private bool IsDigits(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PaymentForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            holdTimer.Stop();
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
