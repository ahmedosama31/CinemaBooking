using System;
using System.Windows.Forms;

namespace CinemaBooking
{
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
            this.Close();
        }
    }
}
