using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Clerk: find a booking by its number or by the customer's name, phone or email, see its tickets, and cancel it.
    public partial class FindBookingForm : Form
    {
        Controller controllerObj;

        public FindBookingForm()
        {
            InitializeComponent();
        }

        private void FindBookingForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            if (searchTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a booking number, or the customer's name, phone or email.");
                return;
            }

            LoadResults();
            if (bookingsGrid.DataSource == null)
            {
                MessageBox.Show("No bookings found.");
            }
        }

        private void LoadResults()
        {
            controllerObj.ReleaseExpiredHolds();
            bookingsGrid.DataSource = controllerObj.FindBookings(searchTxtbox.Text.Trim());
            if (bookingsGrid.DataSource == null)
            {
                ticketsGrid.DataSource = null;
            }
        }

        // Show the tickets of the booking the clerk clicked on
        private void bookingsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (bookingsGrid.CurrentRow == null || bookingsGrid.CurrentRow.Cells["Booking No"].Value == null)
                return;

            int bookingId = Convert.ToInt32(bookingsGrid.CurrentRow.Cells["Booking No"].Value);
            ticketsGrid.DataSource = controllerObj.GetBookingTickets(bookingId);
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            if (bookingsGrid.CurrentRow == null)
            {
                MessageBox.Show("Please search and select a booking.");
                return;
            }

            string status = bookingsGrid.CurrentRow.Cells["Status"].Value.ToString();
            if (status != "PENDING" && status != "CONFIRMED")
            {
                MessageBox.Show("This booking is already cancelled or expired.");
                return;
            }

            DateTime startsAt = Convert.ToDateTime(bookingsGrid.CurrentRow.Cells["Starts At"].Value);
            if (startsAt <= DateTime.Now)
            {
                MessageBox.Show("The screening has already started, so this booking cannot be cancelled.");
                return;
            }

            int bookingId = Convert.ToInt32(bookingsGrid.CurrentRow.Cells["Booking No"].Value);

            // ShowDialog waits until the cancel form is closed, then the results are loaded again
            CancelBookingForm form = new CancelBookingForm(bookingId);
            form.ShowDialog();
            if (searchTxtbox.Text.Trim() != "")
                LoadResults();
        }

        private void FindBookingForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
