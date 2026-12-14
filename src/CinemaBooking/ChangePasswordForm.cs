using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    public partial class ChangePasswordForm : Form
    {
        Controller controllerObj;

        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            accountLabel.Text = "Account: " + CurrentUser.Username;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (currentTextBox.Text == "" || newTextBox.Text == "" || confirmTextBox.Text == "")
            {
                MessageBox.Show("Please fill in all three fields.");
                return;
            }
            if (newTextBox.Text.Length < 6)
            {
                MessageBox.Show("The new password must be at least 6 characters.");
                return;
            }
            if (newTextBox.Text != confirmTextBox.Text)
            {
                MessageBox.Show("The new password and its confirmation do not match.");
                return;
            }
            if (newTextBox.Text == currentTextBox.Text)
            {
                MessageBox.Show("The new password must be different from the current one.");
                return;
            }

            // 0 rows affected means the current password didn't match
            int result = controllerObj.ChangePassword(CurrentUser.AccountID, currentTextBox.Text, newTextBox.Text);
            if (result > 0)
            {
                MessageBox.Show("Your password was changed.");
                this.Close();
            }
            else
            {
                MessageBox.Show("The current password is not correct.");
                currentTextBox.Text = "";
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChangePasswordForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
