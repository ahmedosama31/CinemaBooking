namespace CinemaBooking
{
    partial class CustomerMenuForm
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
            this.bookTicketsButton = new System.Windows.Forms.Button();
            this.myBookingsButton = new System.Windows.Forms.Button();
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
            this.titleLabel.Text = "Customer menu";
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
            // bookTicketsButton
            //
            this.bookTicketsButton.Location = new System.Drawing.Point(45, 95);
            this.bookTicketsButton.Name = "bookTicketsButton";
            this.bookTicketsButton.Size = new System.Drawing.Size(215, 35);
            this.bookTicketsButton.TabIndex = 2;
            this.bookTicketsButton.Text = "Book tickets";
            this.bookTicketsButton.UseVisualStyleBackColor = true;
            this.bookTicketsButton.Click += new System.EventHandler(this.bookTicketsButton_Click);
            //
            // myBookingsButton
            //
            this.myBookingsButton.Location = new System.Drawing.Point(45, 140);
            this.myBookingsButton.Name = "myBookingsButton";
            this.myBookingsButton.Size = new System.Drawing.Size(215, 35);
            this.myBookingsButton.TabIndex = 3;
            this.myBookingsButton.Text = "My bookings";
            this.myBookingsButton.UseVisualStyleBackColor = true;
            this.myBookingsButton.Click += new System.EventHandler(this.myBookingsButton_Click);
            //
            // changePasswordButton
            //
            this.changePasswordButton.Location = new System.Drawing.Point(45, 185);
            this.changePasswordButton.Name = "changePasswordButton";
            this.changePasswordButton.Size = new System.Drawing.Size(215, 35);
            this.changePasswordButton.TabIndex = 4;
            this.changePasswordButton.Text = "Change password";
            this.changePasswordButton.UseVisualStyleBackColor = true;
            this.changePasswordButton.Click += new System.EventHandler(this.changePasswordButton_Click);
            //
            // signOutButton
            //
            this.signOutButton.Location = new System.Drawing.Point(45, 230);
            this.signOutButton.Name = "signOutButton";
            this.signOutButton.Size = new System.Drawing.Size(215, 35);
            this.signOutButton.TabIndex = 5;
            this.signOutButton.Text = "Sign out";
            this.signOutButton.UseVisualStyleBackColor = true;
            this.signOutButton.Click += new System.EventHandler(this.signOutButton_Click);
            //
            // CustomerMenuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(304, 295);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.bookTicketsButton);
            this.Controls.Add(this.myBookingsButton);
            this.Controls.Add(this.changePasswordButton);
            this.Controls.Add(this.signOutButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer menu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Button bookTicketsButton;
        private System.Windows.Forms.Button myBookingsButton;
        private System.Windows.Forms.Button changePasswordButton;
        private System.Windows.Forms.Button signOutButton;
    }
}
