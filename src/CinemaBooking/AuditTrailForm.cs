using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: search the audit log by dates, action, who did it, and text.
    public partial class AuditTrailForm : Form
    {
        Controller controllerObj;

        public AuditTrailForm()
        {
            InitializeComponent();
        }

        private void AuditTrailForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            fromPicker.Value = DateTime.Today.AddDays(-30);
            toPicker.Value = DateTime.Today;
            actionCombo.SelectedIndex = 0;

            // Staff list with "Everyone" (ID 0) at the top
            DataTable staff = controllerObj.GetStaffAccounts();
            if (staff == null)
            {
                staff = new DataTable();
                staff.Columns.Add("AccountID", typeof(int));
                staff.Columns.Add("DisplayName", typeof(string));
            }
            DataRow everyone = staff.NewRow();
            everyone["AccountID"] = 0;
            everyone["DisplayName"] = "Everyone";
            staff.Rows.InsertAt(everyone, 0);
            staffCombo.DisplayMember = "DisplayName";
            staffCombo.ValueMember = "AccountID";
            staffCombo.DataSource = staff;

            Search();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            if (toPicker.Value.Date < fromPicker.Value.Date)
            {
                MessageBox.Show("The To date must be on or after the From date.");
                return;
            }
            Search();
            if (auditGrid.DataSource == null)
                MessageBox.Show("No audit entries match the search.");
        }

        private void Search()
        {
            string actionType = actionCombo.SelectedIndex == 0 ? "" : actionCombo.Text;
            auditGrid.DataSource = controllerObj.SearchAuditLog(fromPicker.Value, toPicker.Value, actionType,
                (int)staffCombo.SelectedValue, textTxtbox.Text.Trim());
        }

        private void AuditTrailForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
