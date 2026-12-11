namespace CinemaBooking
{
    partial class ClerkMenuForm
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
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.counterSaleButton = new System.Windows.Forms.Button();
            this.findBookingButton = new System.Windows.Forms.Button();
            this.validateTicketButton = new System.Windows.Forms.Button();
            this.changePasswordButton = new System.Windows.Forms.Button();
            this.signOutButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(40, 25);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(150, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Clerk menu";
            //
            // welcomeLabel
            //
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Location = new System.Drawing.Point(42, 60);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(55, 13);
            this.welcomeLabel.TabIndex = 1;
            this.welcomeLabel.Text = "Welcome";
            //
            // counterSaleButton
            //
            this.counterSaleButton.Location = new System.Drawing.Point(45, 95);
            this.counterSaleButton.Name = "counterSaleButton";
            this.counterSaleButton.Size = new System.Drawing.Size(215, 35);
            this.counterSaleButton.TabIndex = 2;
            this.counterSaleButton.Text = "Counter sale";
            this.counterSaleButton.UseVisualStyleBackColor = true;
            this.counterSaleButton.Click += new System.EventHandler(this.counterSaleButton_Click);
            //
            // findBookingButton
            //
            this.findBookingButton.Location = new System.Drawing.Point(45, 140);
            this.findBookingButton.Name = "findBookingButton";
            this.findBookingButton.Size = new System.Drawing.Size(215, 35);
            this.findBookingButton.TabIndex = 3;
            this.findBookingButton.Text = "Find booking";
            this.findBookingButton.UseVisualStyleBackColor = true;
            this.findBookingButton.Click += new System.EventHandler(this.findBookingButton_Click);
            //
            // validateTicketButton
            //
            this.validateTicketButton.Location = new System.Drawing.Point(45, 185);
            this.validateTicketButton.Name = "validateTicketButton";
            this.validateTicketButton.Size = new System.Drawing.Size(215, 35);
            this.validateTicketButton.TabIndex = 4;
            this.validateTicketButton.Text = "Validate ticket";
            this.validateTicketButton.UseVisualStyleBackColor = true;
            this.validateTicketButton.Click += new System.EventHandler(this.validateTicketButton_Click);
            //
            // changePasswordButton
            //
            this.changePasswordButton.Location = new System.Drawing.Point(45, 230);
            this.changePasswordButton.Name = "changePasswordButton";
            this.changePasswordButton.Size = new System.Drawing.Size(215, 35);
            this.changePasswordButton.TabIndex = 5;
            this.changePasswordButton.Text = "Change password";
            this.changePasswordButton.UseVisualStyleBackColor = true;
            this.changePasswordButton.Click += new System.EventHandler(this.changePasswordButton_Click);
            //
            // signOutButton
            //
            this.signOutButton.Location = new System.Drawing.Point(45, 275);
            this.signOutButton.Name = "signOutButton";
            this.signOutButton.Size = new System.Drawing.Size(215, 35);
            this.signOutButton.TabIndex = 6;
            this.signOutButton.Text = "Sign out";
            this.signOutButton.UseVisualStyleBackColor = true;
            this.signOutButton.Click += new System.EventHandler(this.signOutButton_Click);
            //
            // ClerkMenuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(304, 340);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.counterSaleButton);
            this.Controls.Add(this.findBookingButton);
            this.Controls.Add(this.validateTicketButton);
            this.Controls.Add(this.changePasswordButton);
            this.Controls.Add(this.signOutButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ClerkMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clerk menu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Button counterSaleButton;
        private System.Windows.Forms.Button findBookingButton;
        private System.Windows.Forms.Button validateTicketButton;
        private System.Windows.Forms.Button changePasswordButton;
        private System.Windows.Forms.Button signOutButton;
    }
}
