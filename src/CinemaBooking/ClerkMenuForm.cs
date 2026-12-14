using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Main menu for clerks. Each button opens the form of one task.
    // When you build your form, replace the MessageBox in your button with:
    //     YourForm form = new YourForm();
    //     form.Show();
    public partial class ClerkMenuForm : Form
    {
        public ClerkMenuForm()
        {
            InitializeComponent();
            welcomeLabel.Text = "Welcome, " + CurrentUser.FullName;
        }

        private void counterSaleButton_Click(object sender, EventArgs e)
        {
            CounterSaleForm form = new CounterSaleForm();
            form.Show();
        }

        private void findBookingButton_Click(object sender, EventArgs e)
        {
            FindBookingForm form = new FindBookingForm();
            form.Show();
        }

        private void validateTicketButton_Click(object sender, EventArgs e)
        {
            ValidateTicketForm form = new ValidateTicketForm();
            form.Show();
        }

        private void changePasswordButton_Click(object sender, EventArgs e)
        {
            ChangePasswordForm form = new ChangePasswordForm();
            form.ShowDialog();
        }

        private void signOutButton_Click(object sender, EventArgs e)
        {
            // Closing the menu takes the user back to the login form.
            this.Close();
        }
    }
}
