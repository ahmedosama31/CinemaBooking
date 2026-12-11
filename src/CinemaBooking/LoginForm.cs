using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // First form of the app. The login logic (check the SHA-256 hash, fill CurrentUser)
    // is part of the accounts work. OpenMenu() then shows the menu for the role.
    public partial class LoginForm : Form
    {
        Controller controllerObj;

        public LoginForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            if (usernameTextBox.Text == "" || passwordTextBox.Text == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            // TODO (accounts): check the username and password and set CurrentUser,
            // then call OpenMenu().
        }

        // Opens the main menu for the signed-in user's role.
        // The login form hides while the menu is open, and comes back when the user signs out.
        private void OpenMenu()
        {
            Form menu;
            if (CurrentUser.Role == "ADMIN")
                menu = new AdminMenuForm();
            else if (CurrentUser.Role == "CLERK")
                menu = new ClerkMenuForm();
            else
                menu = new CustomerMenuForm();

            this.Hide();
            menu.ShowDialog();

            // The menu was closed: sign out and show the login form again.
            CurrentUser.Logout();
            usernameTextBox.Text = "";
            passwordTextBox.Text = "";
            this.Show();
        }
    }
}
