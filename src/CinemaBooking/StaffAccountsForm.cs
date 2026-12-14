using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: see all staff accounts, create clerks and other admins, and deactivate staff (audited).
    public partial class StaffAccountsForm : Form
    {
        Controller controllerObj;

        public StaffAccountsForm()
        {
            InitializeComponent();
        }

        private void StaffAccountsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            roleCombo.SelectedIndex = 0;   // Clerk
            LoadStaff();
        }

        private void LoadStaff()
        {
            staffGrid.DataSource = controllerObj.GetStaffAccountList();
            if (staffGrid.Columns["AccountID"] != null)
                staffGrid.Columns["AccountID"].Visible = false;   // used by the code, never shown
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            string fullName = fullNameTextBox.Text.Trim();
            string username = usernameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string phone = phoneTextBox.Text.Trim();
            string role = roleCombo.SelectedIndex == 1 ? "ADMIN" : "CLERK";

            if (fullName == "" || username == "" || email == "" || passwordTextBox.Text == "")
            {
                MessageBox.Show("Please fill in the name, username, email and password.");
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

            int result = controllerObj.CreateStaffAccount(username, passwordTextBox.Text, fullName, email,
                                                          phone, role, CurrentUser.AccountID);
            if (result > 0)
            {
                MessageBox.Show(roleCombo.Text + " account created for " + fullName +
                                ". Give them the username and password; they can change the password after signing in.");
                ClearFields();
                LoadStaff();
            }
        }

        private void deactivateButton_Click(object sender, EventArgs e)
        {
            if (staffGrid.CurrentRow == null || staffGrid.CurrentRow.Cells["AccountID"].Value == null)
            {
                MessageBox.Show("Please select a staff account.");
                return;
            }

            int accountId = Convert.ToInt32(staffGrid.CurrentRow.Cells["AccountID"].Value);
            string name = staffGrid.CurrentRow.Cells["Name"].Value.ToString();

            if (staffGrid.CurrentRow.Cells["Status"].Value.ToString() == "Deactivated")
            {
                MessageBox.Show(name + "'s account is already deactivated.");
                return;
            }
            if (accountId == CurrentUser.AccountID)
            {
                MessageBox.Show("You cannot deactivate your own account.");
                return;
            }

            DialogResult answer = MessageBox.Show("Deactivate " + name + "'s account? They will no longer be able to sign in.",
                                                  "Deactivate account", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            // The procedure deactivates the account and writes the audit row together
            int result = controllerObj.DeactivateAccount(accountId, CurrentUser.AccountID);
            if (result > 0)
            {
                MessageBox.Show(name + "'s account was deactivated.");
                LoadStaff();
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            fullNameTextBox.Text = "";
            usernameTextBox.Text = "";
            emailTextBox.Text = "";
            phoneTextBox.Text = "";
            passwordTextBox.Text = "";
            confirmTextBox.Text = "";
            roleCombo.SelectedIndex = 0;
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

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StaffAccountsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
