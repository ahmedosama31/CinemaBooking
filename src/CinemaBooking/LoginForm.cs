using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // First form of the app. Checks the username and password (as a SHA-256 hash), fills CurrentUser,
    // and OpenMenu() then shows the menu for the role. New customers can open the sign up form from here.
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
            if (usernameTextBox.Text.Trim() == "" || passwordTextBox.Text == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            DataTable dt = controllerObj.Login(usernameTextBox.Text.Trim(), passwordTextBox.Text);
            if (dt == null)
            {
                // The same message for every failure, so nobody can find out which usernames exist
                MessageBox.Show("Wrong username or password, or the account is deactivated.");
                passwordTextBox.Text = "";
                return;
            }

            DataRow row = dt.Rows[0];
            CurrentUser.AccountID = Convert.ToInt32(row["AccountID"]);
            CurrentUser.Username = row["Username"].ToString();
            CurrentUser.FullName = row["FullName"].ToString();
            CurrentUser.Role = row["Role"].ToString();

            OpenMenu();
        }

        // A new customer creates an account, then signs in with it here
        private void signUpButton_Click(object sender, EventArgs e)
        {
            SignUpForm form = new SignUpForm();
            form.ShowDialog();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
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
