using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // A new customer creates their own account. Opened from the login form.
    public partial class SignUpForm : Form
    {
        Controller controllerObj;

        public SignUpForm()
        {
            InitializeComponent();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            string fullName = fullNameTextBox.Text.Trim();
            string username = usernameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string phone = phoneTextBox.Text.Trim();

            // Check the input before calling the database
            if (fullName == "" || username == "" || email == "" || passwordTextBox.Text == "")
            {
                MessageBox.Show("Please fill in your name, username, email and password.");
                return;
            }
            if (username.Contains(" ") || username.Length < 3)
            {
                MessageBox.Show("The username must be at least 3 characters, with no spaces.");
                return;
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }
            if (phone != "" && !IsDigits(phone))
            {
                MessageBox.Show("The phone number can only contain digits.");
                return;
            }
            if (passwordTextBox.Text.Length < 6)
            {
                MessageBox.Show("The password must be at least 6 characters.");
                return;
            }
            if (passwordTextBox.Text != confirmTextBox.Text)
            {
                MessageBox.Show("The two passwords do not match.");
                return;
            }
            if (controllerObj.UsernameExists(username))
            {
                MessageBox.Show("This username is already taken. Please choose another one.");
                return;
            }

            int result = controllerObj.SignUp(username, passwordTextBox.Text, fullName, email, phone);
            if (result > 0)
            {
                MessageBox.Show("Your account was created. You can now sign in as " + username + ".");
                this.Close();
            }
        }

        private bool IsDigits(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SignUpForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
