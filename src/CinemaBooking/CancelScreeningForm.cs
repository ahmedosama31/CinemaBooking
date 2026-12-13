using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: cancel a future scheduled screening, refunding all paid bookings and blocking seats (audited).
    public partial class CancelScreeningForm : Form
    {
        Controller controllerObj;
        int selectedScreeningId = 0;

        public CancelScreeningForm()
        {
            InitializeComponent();
        }

        private void CancelScreeningForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            LoadFutureScreenings();
        }

        private void LoadFutureScreenings()
        {
            selectedScreeningId = 0;
            summaryLabel.Text = "Select a future scheduled screening to see its bookings and refund total.";
            DataTable dt = controllerObj.GetFutureScheduledScreenings();
            screeningsGrid.DataSource = dt;
            if (screeningsGrid.Columns["ScreeningID"] != null)
                screeningsGrid.Columns["ScreeningID"].Visible = false;
            if (screeningsGrid.Columns["DisplayText"] != null)
                screeningsGrid.Columns["DisplayText"].Visible = false;
        }

        private void screeningsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (screeningsGrid.CurrentRow == null || screeningsGrid.CurrentRow.Cells["ScreeningID"].Value == null)
                return;
            if (screeningsGrid.CurrentRow.Cells["ScreeningID"].Value == DBNull.Value)
                return;

            selectedScreeningId = Convert.ToInt32(screeningsGrid.CurrentRow.Cells["ScreeningID"].Value);
            DataTable dt = controllerObj.GetScreeningCancelSummary(selectedScreeningId);
            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow r = dt.Rows[0];
            summaryLabel.Text =
                "Movie:  " + r["Title"] + " (" + r["Format"] + ")\n" +
                "Hall:  " + r["HallName"] + "   |   Starts at:  " + r["StartsAt"] + "\n" +
                "Active bookings to cancel:  " + r["ActiveBookings"] + "\n" +
                "Tickets to void:  " + r["ActiveTickets"] + "\n" +
                "Total refunds to issue:  " + r["TotalRefundAmount"] + " EGP";
        }

        private void cancelScreeningBtn_Click(object sender, EventArgs e)
        {
            if (selectedScreeningId <= 0)
            {
                MessageBox.Show("Please select a future scheduled screening.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Cancel this screening, void all its tickets, block all seats and refund all paid bookings?",
                "Confirm screening cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            int result = controllerObj.CancelScreening(selectedScreeningId, CurrentUser.AccountID);
            if (result > 0)
            {
                MessageBox.Show("Screening cancelled, all eligible bookings refunded, and action audited.");
                LoadFutureScreenings();
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CancelScreeningForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
