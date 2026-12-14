using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();
            welcomeLabel.Text = "Welcome, " + CurrentUser.FullName;
        }

        private void moviesButton_Click(object sender, EventArgs e)
        {
            MoviesForm form = new MoviesForm();
            form.Show();
        }

        private void hallsAndSeatsButton_Click(object sender, EventArgs e)
        {
            HallsSeatsForm form = new HallsSeatsForm();
            form.Show();
        }

        private void screeningsButton_Click(object sender, EventArgs e)
        {
            ScreeningsForm form = new ScreeningsForm();
            form.Show();
        }

        private void cancelScreeningButton_Click(object sender, EventArgs e)
        {
            CancelScreeningForm form = new CancelScreeningForm();
            form.Show();
        }

        private void pricingRulesButton_Click(object sender, EventArgs e)
        {
            PricingRulesForm form = new PricingRulesForm();
            form.Show();
        }

        private void promotionsButton_Click(object sender, EventArgs e)
        {
            PromotionsForm form = new PromotionsForm();
            form.Show();
        }

        private void staffAccountsButton_Click(object sender, EventArgs e)
        {
            StaffAccountsForm form = new StaffAccountsForm();
            form.Show();
        }

        private void reportsButton_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.Show();
        }

        private void auditTrailButton_Click(object sender, EventArgs e)
        {
            AuditTrailForm form = new AuditTrailForm();
            form.Show();
        }

        private void changePasswordButton_Click(object sender, EventArgs e)
        {
            ChangePasswordForm form = new ChangePasswordForm();
            form.ShowDialog();
        }

        private void signOutButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
