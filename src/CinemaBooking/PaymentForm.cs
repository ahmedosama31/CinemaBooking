using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    public partial class PaymentForm : Form
    {
        Controller controllerObj;
        int bookingId;
        decimal quotedTotal;
        int secondsLeft = 0;

        public bool PaymentSucceeded { get; private set; }

        public PaymentForm(int bookingId)
        {
            InitializeComponent();
            this.bookingId = bookingId;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            // Cash is only allowed for clerks at the counter
            methodCombo.Items.Add("Card");
            if (CurrentUser.Role == "CLERK")
                methodCombo.Items.Add("Cash");
            methodCombo.SelectedIndex = 0;

            controllerObj.ReleaseExpiredHolds();

            // Re-quote from current prices before charging
            bool canPay = true;
            DataTable dt = controllerObj.GetBookingForPayment(bookingId);
            if (dt != null && dt.Rows[0]["Status"].ToString() == "PENDING")
            {
                DataTable quote = controllerObj.QuoteBooking(bookingId, CurrentUser.AccountID);
                if (quote == null)
                    canPay = false;
                else if (quote.Rows[0]["Note"] != DBNull.Value)
                    MessageBox.Show(quote.Rows[0]["Note"].ToString());
            }

            LoadBooking();
            if (!canPay)
            {
                holdTimer.Stop();
                payButton.Enabled = false;
            }
        }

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

            seatsGrid.DataSource = controllerObj.GetHeldSeats(bookingId);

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
                secondsLeft = controllerObj.GetHoldSecondsLeft(bookingId);
                payButton.Enabled = true;
                holdTimer.Start();
                UpdateTimeLeft();
            }
        }

        private void holdTimer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            UpdateTimeLeft();
        }

        private void UpdateTimeLeft()
        {
            if (secondsLeft <= 0)
            {
                holdTimer.Stop();
                payButton.Enabled = false;
                controllerObj.ReleaseExpiredHolds();
                timeLeftLabel.Text = "The 10-minute seat hold has run out. Please choose the seats again.";
                return;
            }
            timeLeftLabel.Text = "Time left to pay:  " + (secondsLeft / 60) + ":" + (secondsLeft % 60).ToString("00");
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
                // Card ending in 0000 simulates a decline
                cardApproved = !card.EndsWith("0000");
            }

            DataTable result = controllerObj.PayBooking(bookingId, CurrentUser.AccountID, method, cardApproved, quotedTotal);
            if (result == null)
            {
                // Reload in case price or promo changed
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
