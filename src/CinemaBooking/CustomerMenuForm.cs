using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Main menu for customers. Each button opens the form of one task.
    // When you build your form, replace the MessageBox in your button with:
    //     YourForm form = new YourForm();
    //     form.Show();
    public partial class CustomerMenuForm : Form
    {
        public CustomerMenuForm()
        {
            InitializeComponent();
            welcomeLabel.Text = "Welcome, " + CurrentUser.FullName;
        }

        private void bookTicketsButton_Click(object sender, EventArgs e)
        {
            BookTicketsForm form = new BookTicketsForm();
            form.Show();
        }

        private void myBookingsButton_Click(object sender, EventArgs e)
        {
            MyBookingsForm form = new MyBookingsForm();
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
