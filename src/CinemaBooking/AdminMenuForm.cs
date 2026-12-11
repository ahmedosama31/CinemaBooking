using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Main menu for admins. Each button opens the form of one task.
    // When you build your form, replace the MessageBox in your button with:
    //     YourForm form = new YourForm();
    //     form.Show();
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();
            welcomeLabel.Text = "Welcome, " + CurrentUser.FullName;
        }

        private void moviesButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Movies is not built yet.");
        }

        private void hallsAndSeatsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Halls and seats is not built yet.");
        }

        private void screeningsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Screenings is not built yet.");
        }

        private void cancelScreeningButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cancel screening is not built yet.");
        }

        private void pricingRulesButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pricing rules is not built yet.");
        }

        private void promotionsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Promotions is not built yet.");
        }

        private void staffAccountsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Staff accounts is not built yet.");
        }

        private void reportsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports is not built yet.");
        }

        private void auditTrailButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Audit trail is not built yet.");
        }

        private void changePasswordButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Change password is not built yet.");
        }

        private void signOutButton_Click(object sender, EventArgs e)
        {
            // Closing the menu takes the user back to the login form.
            this.Close();
        }
    }
}
