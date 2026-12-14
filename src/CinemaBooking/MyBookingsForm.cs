using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Customer: see all my bookings, the tickets of the selected one, and cancel it.
    public partial class MyBookingsForm : Form
    {
        Controller controllerObj;

        public MyBookingsForm()
        {
            InitializeComponent();
        }

        private void MyBookingsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            LoadBookings();
        }

        private void LoadBookings()
        {
            controllerObj.ReleaseExpiredHolds();
            bookingsGrid.DataSource = controllerObj.GetMyBookings(CurrentUser.AccountID);
            if (bookingsGrid.DataSource == null)
            {
                ticketsGrid.DataSource = null;
            }
        }

        // Show the tickets of the booking the user clicked on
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
                MessageBox.Show("Please select a booking.");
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

            // ShowDialog waits until the cancel form is closed, then the list is loaded again
            CancelBookingForm form = new CancelBookingForm(bookingId);
            form.ShowDialog();
            LoadBookings();
        }

        private void MyBookingsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
