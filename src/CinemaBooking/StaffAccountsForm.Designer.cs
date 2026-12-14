namespace CinemaBooking
{
    partial class StaffAccountsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.staffLabel = new System.Windows.Forms.Label();
            this.staffGrid = new System.Windows.Forms.DataGridView();
            this.deactivateButton = new System.Windows.Forms.Button();
            this.newLabel = new System.Windows.Forms.Label();
            this.fullNameLabel = new System.Windows.Forms.Label();
            this.fullNameTextBox = new System.Windows.Forms.TextBox();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.emailLabel = new System.Windows.Forms.Label();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.phoneTextBox = new System.Windows.Forms.TextBox();
            this.roleLabel = new System.Windows.Forms.Label();
            this.roleCombo = new System.Windows.Forms.ComboBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.confirmLabel = new System.Windows.Forms.Label();
            this.confirmTextBox = new System.Windows.Forms.TextBox();
            this.createButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.staffGrid)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Staff accounts";
            //
            // staffLabel
            //
            this.staffLabel.AutoSize = true;
            this.staffLabel.Location = new System.Drawing.Point(22, 55);
            this.staffLabel.Name = "staffLabel";
            this.staffLabel.TabIndex = 1;
            this.staffLabel.Text = "Clerks and administrators";
            //
            // staffGrid
            //
            this.staffGrid.AllowUserToAddRows = false;
            this.staffGrid.AllowUserToDeleteRows = false;
            this.staffGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.staffGrid.Location = new System.Drawing.Point(24, 75);
            this.staffGrid.MultiSelect = false;
            this.staffGrid.Name = "staffGrid";
            this.staffGrid.ReadOnly = true;
            this.staffGrid.RowHeadersVisible = false;
            this.staffGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.staffGrid.Size = new System.Drawing.Size(560, 300);
            this.staffGrid.TabIndex = 2;
            //
            // deactivateButton
            //
            this.deactivateButton.Location = new System.Drawing.Point(24, 385);
            this.deactivateButton.Name = "deactivateButton";
            this.deactivateButton.Size = new System.Drawing.Size(200, 35);
            this.deactivateButton.TabIndex = 3;
            this.deactivateButton.Text = "Deactivate selected account";
            this.deactivateButton.UseVisualStyleBackColor = true;
            this.deactivateButton.Click += new System.EventHandler(this.deactivateButton_Click);
            //
            // newLabel
            //
            this.newLabel.AutoSize = true;
            this.newLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.newLabel.Location = new System.Drawing.Point(610, 55);
            this.newLabel.Name = "newLabel";
            this.newLabel.TabIndex = 4;
            this.newLabel.Text = "New staff account";
            //
            // fullNameLabel
            //
            this.fullNameLabel.AutoSize = true;
            this.fullNameLabel.Location = new System.Drawing.Point(610, 88);
            this.fullNameLabel.Name = "fullNameLabel";
            this.fullNameLabel.TabIndex = 5;
            this.fullNameLabel.Text = "Full name";
            //
            // fullNameTextBox
            //
            this.fullNameTextBox.Location = new System.Drawing.Point(720, 85);
            this.fullNameTextBox.MaxLength = 100;
            this.fullNameTextBox.Name = "fullNameTextBox";
            this.fullNameTextBox.Size = new System.Drawing.Size(180, 20);
            this.fullNameTextBox.TabIndex = 6;
            //
            // usernameLabel
            //
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Location = new System.Drawing.Point(610, 120);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.TabIndex = 7;
            this.usernameLabel.Text = "Username";
            //
            // usernameTextBox
            //
            this.usernameTextBox.Location = new System.Drawing.Point(720, 117);
            this.usernameTextBox.MaxLength = 50;
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(180, 20);
            this.usernameTextBox.TabIndex = 8;
            //
            // emailLabel
            //
            this.emailLabel.AutoSize = true;
            this.emailLabel.Location = new System.Drawing.Point(610, 152);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.TabIndex = 9;
            this.emailLabel.Text = "Email";
            //
            // emailTextBox
            //
            this.emailTextBox.Location = new System.Drawing.Point(720, 149);
            this.emailTextBox.MaxLength = 100;
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(180, 20);
            this.emailTextBox.TabIndex = 10;
            //
            // phoneLabel
            //
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Location = new System.Drawing.Point(610, 184);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.TabIndex = 11;
            this.phoneLabel.Text = "Phone (optional)";
            //
            // phoneTextBox
            //
            this.phoneTextBox.Location = new System.Drawing.Point(720, 181);
            this.phoneTextBox.MaxLength = 20;
            this.phoneTextBox.Name = "phoneTextBox";
            this.phoneTextBox.Size = new System.Drawing.Size(180, 20);
            this.phoneTextBox.TabIndex = 12;
            //
            // roleLabel
            //
            this.roleLabel.AutoSize = true;
            this.roleLabel.Location = new System.Drawing.Point(610, 216);
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.TabIndex = 13;
            this.roleLabel.Text = "Role";
            //
            // roleCombo
            //
            this.roleCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleCombo.FormattingEnabled = true;
            this.roleCombo.Items.AddRange(new object[] {
            "Clerk",
            "Admin"});
            this.roleCombo.Location = new System.Drawing.Point(720, 213);
            this.roleCombo.Name = "roleCombo";
            this.roleCombo.Size = new System.Drawing.Size(180, 21);
            this.roleCombo.TabIndex = 14;
            //
            // passwordLabel
            //
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new System.Drawing.Point(610, 248);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.TabIndex = 15;
            this.passwordLabel.Text = "Password";
            //
            // passwordTextBox
            //
            this.passwordTextBox.Location = new System.Drawing.Point(720, 245);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.Size = new System.Drawing.Size(180, 20);
            this.passwordTextBox.TabIndex = 16;
            //
            // confirmLabel
            //
            this.confirmLabel.AutoSize = true;
            this.confirmLabel.Location = new System.Drawing.Point(610, 280);
            this.confirmLabel.Name = "confirmLabel";
            this.confirmLabel.TabIndex = 17;
            this.confirmLabel.Text = "Confirm password";
            //
            // confirmTextBox
            //
            this.confirmTextBox.Location = new System.Drawing.Point(720, 277);
            this.confirmTextBox.Name = "confirmTextBox";
            this.confirmTextBox.PasswordChar = '*';
            this.confirmTextBox.Size = new System.Drawing.Size(180, 20);
            this.confirmTextBox.TabIndex = 18;
            //
            // createButton
            //
            this.createButton.Location = new System.Drawing.Point(613, 317);
            this.createButton.Name = "createButton";
            this.createButton.Size = new System.Drawing.Size(140, 35);
            this.createButton.TabIndex = 19;
            this.createButton.Text = "Create account";
            this.createButton.UseVisualStyleBackColor = true;
            this.createButton.Click += new System.EventHandler(this.createButton_Click);
            //
            // clearButton
            //
            this.clearButton.Location = new System.Drawing.Point(760, 317);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(140, 35);
            this.clearButton.TabIndex = 20;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            //
            // closeButton
            //
            this.closeButton.Location = new System.Drawing.Point(760, 385);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(140, 35);
            this.closeButton.TabIndex = 21;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            //
            // StaffAccountsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(930, 440);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.staffLabel);
            this.Controls.Add(this.staffGrid);
            this.Controls.Add(this.deactivateButton);
            this.Controls.Add(this.newLabel);
            this.Controls.Add(this.fullNameLabel);
            this.Controls.Add(this.fullNameTextBox);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.usernameTextBox);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.phoneTextBox);
            this.Controls.Add(this.roleLabel);
            this.Controls.Add(this.roleCombo);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.confirmLabel);
            this.Controls.Add(this.confirmTextBox);
            this.Controls.Add(this.createButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.closeButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StaffAccountsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Staff accounts";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StaffAccountsForm_FormClosed);
            this.Load += new System.EventHandler(this.StaffAccountsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.staffGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label staffLabel;
        private System.Windows.Forms.DataGridView staffGrid;
        private System.Windows.Forms.Button deactivateButton;
        private System.Windows.Forms.Label newLabel;
        private System.Windows.Forms.Label fullNameLabel;
        private System.Windows.Forms.TextBox fullNameTextBox;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.TextBox phoneTextBox;
        private System.Windows.Forms.Label roleLabel;
        private System.Windows.Forms.ComboBox roleCombo;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label confirmLabel;
        private System.Windows.Forms.TextBox confirmTextBox;
        private System.Windows.Forms.Button createButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button closeButton;
    }
}
