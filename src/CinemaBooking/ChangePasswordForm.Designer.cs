namespace CinemaBooking
{
    partial class ChangePasswordForm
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
            this.accountLabel = new System.Windows.Forms.Label();
            this.currentLabel = new System.Windows.Forms.Label();
            this.currentTextBox = new System.Windows.Forms.TextBox();
            this.newLabel = new System.Windows.Forms.Label();
            this.newTextBox = new System.Windows.Forms.TextBox();
            this.confirmLabel = new System.Windows.Forms.Label();
            this.confirmTextBox = new System.Windows.Forms.TextBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(170, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Change password";
            //
            // accountLabel
            //
            this.accountLabel.AutoSize = true;
            this.accountLabel.Location = new System.Drawing.Point(22, 50);
            this.accountLabel.Name = "accountLabel";
            this.accountLabel.Size = new System.Drawing.Size(50, 13);
            this.accountLabel.TabIndex = 1;
            this.accountLabel.Text = "Account:";
            //
            // currentLabel
            //
            this.currentLabel.AutoSize = true;
            this.currentLabel.Location = new System.Drawing.Point(22, 83);
            this.currentLabel.Name = "currentLabel";
            this.currentLabel.Size = new System.Drawing.Size(90, 13);
            this.currentLabel.TabIndex = 2;
            this.currentLabel.Text = "Current password";
            //
            // currentTextBox
            //
            this.currentTextBox.Location = new System.Drawing.Point(140, 80);
            this.currentTextBox.Name = "currentTextBox";
            this.currentTextBox.PasswordChar = '*';
            this.currentTextBox.Size = new System.Drawing.Size(190, 20);
            this.currentTextBox.TabIndex = 3;
            //
            // newLabel
            //
            this.newLabel.AutoSize = true;
            this.newLabel.Location = new System.Drawing.Point(22, 115);
            this.newLabel.Name = "newLabel";
            this.newLabel.Size = new System.Drawing.Size(77, 13);
            this.newLabel.TabIndex = 4;
            this.newLabel.Text = "New password";
            //
            // newTextBox
            //
            this.newTextBox.Location = new System.Drawing.Point(140, 112);
            this.newTextBox.Name = "newTextBox";
            this.newTextBox.PasswordChar = '*';
            this.newTextBox.Size = new System.Drawing.Size(190, 20);
            this.newTextBox.TabIndex = 5;
            //
            // confirmLabel
            //
            this.confirmLabel.AutoSize = true;
            this.confirmLabel.Location = new System.Drawing.Point(22, 147);
            this.confirmLabel.Name = "confirmLabel";
            this.confirmLabel.Size = new System.Drawing.Size(114, 13);
            this.confirmLabel.TabIndex = 6;
            this.confirmLabel.Text = "Confirm new password";
            //
            // confirmTextBox
            //
            this.confirmTextBox.Location = new System.Drawing.Point(140, 144);
            this.confirmTextBox.Name = "confirmTextBox";
            this.confirmTextBox.PasswordChar = '*';
            this.confirmTextBox.Size = new System.Drawing.Size(190, 20);
            this.confirmTextBox.TabIndex = 7;
            //
            // saveButton
            //
            this.saveButton.Location = new System.Drawing.Point(25, 185);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(150, 35);
            this.saveButton.TabIndex = 8;
            this.saveButton.Text = "Change password";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            //
            // backButton
            //
            this.backButton.Location = new System.Drawing.Point(180, 185);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(150, 35);
            this.backButton.TabIndex = 9;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            //
            // ChangePasswordForm
            //
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(356, 240);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.accountLabel);
            this.Controls.Add(this.currentLabel);
            this.Controls.Add(this.currentTextBox);
            this.Controls.Add(this.newLabel);
            this.Controls.Add(this.newTextBox);
            this.Controls.Add(this.confirmLabel);
            this.Controls.Add(this.confirmTextBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.backButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ChangePasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change password";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ChangePasswordForm_FormClosed);
            this.Load += new System.EventHandler(this.ChangePasswordForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label accountLabel;
        private System.Windows.Forms.Label currentLabel;
        private System.Windows.Forms.TextBox currentTextBox;
        private System.Windows.Forms.Label newLabel;
        private System.Windows.Forms.TextBox newTextBox;
        private System.Windows.Forms.Label confirmLabel;
        private System.Windows.Forms.TextBox confirmTextBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button backButton;
    }
}
