using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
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

        // Hide login while the role menu is open; sign out when it closes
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

            CurrentUser.Logout();
            usernameTextBox.Text = "";
            passwordTextBox.Text = "";
            this.Show();
        }
    }
}
