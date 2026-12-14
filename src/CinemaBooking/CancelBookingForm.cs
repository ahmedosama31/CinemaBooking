using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    public partial class CancelBookingForm : Form
    {
        Controller controllerObj;
        int bookingId;
        string refundText;

        public CancelBookingForm(int bookingId)
        {
            InitializeComponent();
            this.bookingId = bookingId;
        }

        private void CancelBookingForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            DataTable dt = controllerObj.GetBookingDetails(bookingId);
            if (dt == null)
            {
                MessageBox.Show("Booking not found.");
                this.Close();
                return;
            }

            DataRow row = dt.Rows[0];

            if (row["PaidAmount"] == DBNull.Value)
                refundText = "No refund (not paid)";
            else
                refundText = row["PaidAmount"].ToString() + " EGP";

            detailsLabel.Text =
                "Booking No:  " + row["BookingID"] + "\n" +
                "Customer:  " + row["CustomerName"] + "\n" +
                "Movie:  " + row["Title"] + "\n" +
                "Hall:  " + row["HallName"] + "\n" +
                "Starts at:  " + row["StartsAt"] + "\n" +
                "Status:  " + row["Status"] + "\n" +
                "Total:  " + row["TotalAmount"] + " EGP\n" +
                "Refund:  " + refundText;
        }

        private void confirmBtn_Click(object sender, EventArgs e)
        {
            int result = controllerObj.CancelBooking(bookingId, CurrentUser.AccountID);
            if (result > 0)
            {
                MessageBox.Show("Booking cancelled. Refund: " + refundText);
                this.Close();
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CancelBookingForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
