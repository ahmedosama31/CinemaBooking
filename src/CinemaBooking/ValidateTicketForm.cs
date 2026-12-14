using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    public partial class ValidateTicketForm : Form
    {
        Controller controllerObj;

        public ValidateTicketForm()
        {
            InitializeComponent();
        }

        private void ValidateTicketForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
        }

        private int ReadTicketNumber()
        {
            int ticketId;
            if (!int.TryParse(ticketTextBox.Text.Trim(), out ticketId) || ticketId <= 0)
            {
                MessageBox.Show("Please enter the ticket number printed on the ticket.");
                return 0;
            }
            return ticketId;
        }

        private void lookupButton_Click(object sender, EventArgs e)
        {
            int ticketId = ReadTicketNumber();
            if (ticketId == 0)
                return;
            ShowTicket(ticketId);
        }

        private void ShowTicket(int ticketId)
        {
            DataTable dt = controllerObj.GetTicketForValidation(ticketId);
            if (dt == null)
            {
                detailsLabel.Text = "Ticket not found.";
                return;
            }

            DataRow row = dt.Rows[0];
            string ticketStatus = row["Status"].ToString();
            if (ticketStatus == "USED")
                ticketStatus += " at " + row["UsedAt"] + " (admitted by " + row["ValidatedByName"] + ")";

            detailsLabel.Text =
                "Ticket No:  " + row["TicketID"] + "\n" +
                "Customer:  " + row["CustomerName"] + "\n" +
                "Movie:  " + row["Title"] + "\n" +
                "Hall:  " + row["HallName"] + "\n" +
                "Starts at:  " + row["StartsAt"] + "   Ends at:  " + row["EndsAt"] + "\n" +
                "Seat:  Row " + row["RowLabel"] + ", seat " + row["SeatNumber"] + " (" + row["CategoryName"] + ")\n" +
                "Ticket:  " + ticketStatus + "\n" +
                "Booking:  " + row["BookingStatus"] + "    Screening:  " + row["ScreeningStatus"];
        }

        private void admitButton_Click(object sender, EventArgs e)
        {
            int ticketId = ReadTicketNumber();
            if (ticketId == 0)
                return;

            DataTable result = controllerObj.ValidateTicket(ticketId, CurrentUser.AccountID);
            if (result == null)
            {
                ShowTicket(ticketId);
                return;
            }

            DataRow row = result.Rows[0];
            MessageBox.Show("Admitted: Row " + row["RowLabel"] + ", seat " + row["SeatNumber"] + "\n" +
                            row["Title"] + " in " + row["HallName"]);
            ShowTicket(ticketId);

            ticketTextBox.Text = "";
            ticketTextBox.Focus();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ValidateTicketForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
