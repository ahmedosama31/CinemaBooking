namespace CinemaBooking
{
    partial class CancelBookingForm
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
            this.detailsLabel = new System.Windows.Forms.Label();
            this.confirmBtn = new System.Windows.Forms.Button();
            this.backBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(145, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Cancel booking";
            //
            // detailsLabel
            //
            this.detailsLabel.Location = new System.Drawing.Point(22, 55);
            this.detailsLabel.Name = "detailsLabel";
            this.detailsLabel.Size = new System.Drawing.Size(320, 130);
            this.detailsLabel.TabIndex = 1;
            this.detailsLabel.Text = "Booking details";
            //
            // confirmBtn
            //
            this.confirmBtn.Location = new System.Drawing.Point(25, 195);
            this.confirmBtn.Name = "confirmBtn";
            this.confirmBtn.Size = new System.Drawing.Size(150, 35);
            this.confirmBtn.TabIndex = 2;
            this.confirmBtn.Text = "Cancel booking";
            this.confirmBtn.UseVisualStyleBackColor = true;
            this.confirmBtn.Click += new System.EventHandler(this.confirmBtn_Click);
            //
            // backBtn
            //
            this.backBtn.Location = new System.Drawing.Point(190, 195);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(150, 35);
            this.backBtn.TabIndex = 3;
            this.backBtn.Text = "Back";
            this.backBtn.UseVisualStyleBackColor = true;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            //
            // CancelBookingForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(366, 250);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.detailsLabel);
            this.Controls.Add(this.confirmBtn);
            this.Controls.Add(this.backBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CancelBookingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cancel booking";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CancelBookingForm_FormClosed);
            this.Load += new System.EventHandler(this.CancelBookingForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label detailsLabel;
        private System.Windows.Forms.Button confirmBtn;
        private System.Windows.Forms.Button backBtn;
    }
}
