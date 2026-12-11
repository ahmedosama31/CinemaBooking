namespace CinemaBooking
{
    partial class AdminMenuForm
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
            this.moviesButton = new System.Windows.Forms.Button();
            this.hallsAndSeatsButton = new System.Windows.Forms.Button();
            this.screeningsButton = new System.Windows.Forms.Button();
            this.cancelScreeningButton = new System.Windows.Forms.Button();
            this.pricingRulesButton = new System.Windows.Forms.Button();
            this.promotionsButton = new System.Windows.Forms.Button();
            this.staffAccountsButton = new System.Windows.Forms.Button();
            this.reportsButton = new System.Windows.Forms.Button();
            this.auditTrailButton = new System.Windows.Forms.Button();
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
            this.titleLabel.Text = "Admin menu";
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
            // moviesButton
            //
            this.moviesButton.Location = new System.Drawing.Point(45, 95);
            this.moviesButton.Name = "moviesButton";
            this.moviesButton.Size = new System.Drawing.Size(215, 35);
            this.moviesButton.TabIndex = 2;
            this.moviesButton.Text = "Movies";
            this.moviesButton.UseVisualStyleBackColor = true;
            this.moviesButton.Click += new System.EventHandler(this.moviesButton_Click);
            //
            // hallsAndSeatsButton
            //
            this.hallsAndSeatsButton.Location = new System.Drawing.Point(45, 140);
            this.hallsAndSeatsButton.Name = "hallsAndSeatsButton";
            this.hallsAndSeatsButton.Size = new System.Drawing.Size(215, 35);
            this.hallsAndSeatsButton.TabIndex = 3;
            this.hallsAndSeatsButton.Text = "Halls and seats";
            this.hallsAndSeatsButton.UseVisualStyleBackColor = true;
            this.hallsAndSeatsButton.Click += new System.EventHandler(this.hallsAndSeatsButton_Click);
            //
            // screeningsButton
            //
            this.screeningsButton.Location = new System.Drawing.Point(45, 185);
            this.screeningsButton.Name = "screeningsButton";
            this.screeningsButton.Size = new System.Drawing.Size(215, 35);
            this.screeningsButton.TabIndex = 4;
            this.screeningsButton.Text = "Screenings";
            this.screeningsButton.UseVisualStyleBackColor = true;
            this.screeningsButton.Click += new System.EventHandler(this.screeningsButton_Click);
            //
            // cancelScreeningButton
            //
            this.cancelScreeningButton.Location = new System.Drawing.Point(45, 230);
            this.cancelScreeningButton.Name = "cancelScreeningButton";
            this.cancelScreeningButton.Size = new System.Drawing.Size(215, 35);
            this.cancelScreeningButton.TabIndex = 5;
            this.cancelScreeningButton.Text = "Cancel screening";
            this.cancelScreeningButton.UseVisualStyleBackColor = true;
            this.cancelScreeningButton.Click += new System.EventHandler(this.cancelScreeningButton_Click);
            //
            // pricingRulesButton
            //
            this.pricingRulesButton.Location = new System.Drawing.Point(45, 275);
            this.pricingRulesButton.Name = "pricingRulesButton";
            this.pricingRulesButton.Size = new System.Drawing.Size(215, 35);
            this.pricingRulesButton.TabIndex = 6;
            this.pricingRulesButton.Text = "Pricing rules";
            this.pricingRulesButton.UseVisualStyleBackColor = true;
            this.pricingRulesButton.Click += new System.EventHandler(this.pricingRulesButton_Click);
            //
            // promotionsButton
            //
            this.promotionsButton.Location = new System.Drawing.Point(45, 320);
            this.promotionsButton.Name = "promotionsButton";
            this.promotionsButton.Size = new System.Drawing.Size(215, 35);
            this.promotionsButton.TabIndex = 7;
            this.promotionsButton.Text = "Promotions";
            this.promotionsButton.UseVisualStyleBackColor = true;
            this.promotionsButton.Click += new System.EventHandler(this.promotionsButton_Click);
            //
            // staffAccountsButton
            //
            this.staffAccountsButton.Location = new System.Drawing.Point(280, 95);
            this.staffAccountsButton.Name = "staffAccountsButton";
            this.staffAccountsButton.Size = new System.Drawing.Size(215, 35);
            this.staffAccountsButton.TabIndex = 8;
            this.staffAccountsButton.Text = "Staff accounts";
            this.staffAccountsButton.UseVisualStyleBackColor = true;
            this.staffAccountsButton.Click += new System.EventHandler(this.staffAccountsButton_Click);
            //
            // reportsButton
            //
            this.reportsButton.Location = new System.Drawing.Point(280, 140);
            this.reportsButton.Name = "reportsButton";
            this.reportsButton.Size = new System.Drawing.Size(215, 35);
            this.reportsButton.TabIndex = 9;
            this.reportsButton.Text = "Reports";
            this.reportsButton.UseVisualStyleBackColor = true;
            this.reportsButton.Click += new System.EventHandler(this.reportsButton_Click);
            //
            // auditTrailButton
            //
            this.auditTrailButton.Location = new System.Drawing.Point(280, 185);
            this.auditTrailButton.Name = "auditTrailButton";
            this.auditTrailButton.Size = new System.Drawing.Size(215, 35);
            this.auditTrailButton.TabIndex = 10;
            this.auditTrailButton.Text = "Audit trail";
            this.auditTrailButton.UseVisualStyleBackColor = true;
            this.auditTrailButton.Click += new System.EventHandler(this.auditTrailButton_Click);
            //
            // changePasswordButton
            //
            this.changePasswordButton.Location = new System.Drawing.Point(280, 230);
            this.changePasswordButton.Name = "changePasswordButton";
            this.changePasswordButton.Size = new System.Drawing.Size(215, 35);
            this.changePasswordButton.TabIndex = 11;
            this.changePasswordButton.Text = "Change password";
            this.changePasswordButton.UseVisualStyleBackColor = true;
            this.changePasswordButton.Click += new System.EventHandler(this.changePasswordButton_Click);
            //
            // signOutButton
            //
            this.signOutButton.Location = new System.Drawing.Point(280, 275);
            this.signOutButton.Name = "signOutButton";
            this.signOutButton.Size = new System.Drawing.Size(215, 35);
            this.signOutButton.TabIndex = 12;
            this.signOutButton.Text = "Sign out";
            this.signOutButton.UseVisualStyleBackColor = true;
            this.signOutButton.Click += new System.EventHandler(this.signOutButton_Click);
            //
            // AdminMenuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 385);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.moviesButton);
            this.Controls.Add(this.hallsAndSeatsButton);
            this.Controls.Add(this.screeningsButton);
            this.Controls.Add(this.cancelScreeningButton);
            this.Controls.Add(this.pricingRulesButton);
            this.Controls.Add(this.promotionsButton);
            this.Controls.Add(this.staffAccountsButton);
            this.Controls.Add(this.reportsButton);
            this.Controls.Add(this.auditTrailButton);
            this.Controls.Add(this.changePasswordButton);
            this.Controls.Add(this.signOutButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin menu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Button moviesButton;
        private System.Windows.Forms.Button hallsAndSeatsButton;
        private System.Windows.Forms.Button screeningsButton;
        private System.Windows.Forms.Button cancelScreeningButton;
        private System.Windows.Forms.Button pricingRulesButton;
        private System.Windows.Forms.Button promotionsButton;
        private System.Windows.Forms.Button staffAccountsButton;
        private System.Windows.Forms.Button reportsButton;
        private System.Windows.Forms.Button auditTrailButton;
        private System.Windows.Forms.Button changePasswordButton;
        private System.Windows.Forms.Button signOutButton;
    }
}
