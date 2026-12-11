using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // First form of the app. The login logic (check the SHA-256 hash, fill CurrentUser,
    // open the menu form for the role) is part of the accounts work.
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

            // TODO (accounts): check the username and password, set CurrentUser, open the menu for the role.
        }
    }
}
