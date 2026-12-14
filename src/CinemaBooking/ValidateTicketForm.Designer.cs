namespace CinemaBooking
{
    partial class ValidateTicketForm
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
            this.ticketLabel = new System.Windows.Forms.Label();
            this.ticketTextBox = new System.Windows.Forms.TextBox();
            this.lookupButton = new System.Windows.Forms.Button();
            this.detailsLabel = new System.Windows.Forms.Label();
            this.admitButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.infoLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Validate ticket";
            //
            // ticketLabel
            //
            this.ticketLabel.AutoSize = true;
            this.ticketLabel.Location = new System.Drawing.Point(22, 63);
            this.ticketLabel.Name = "ticketLabel";
            this.ticketLabel.TabIndex = 1;
            this.ticketLabel.Text = "Ticket number";
            //
            // ticketTextBox
            //
            this.ticketTextBox.Location = new System.Drawing.Point(110, 60);
            this.ticketTextBox.MaxLength = 10;
            this.ticketTextBox.Name = "ticketTextBox";
            this.ticketTextBox.Size = new System.Drawing.Size(140, 20);
            this.ticketTextBox.TabIndex = 2;
            //
            // lookupButton
            //
            this.lookupButton.Location = new System.Drawing.Point(260, 57);
            this.lookupButton.Name = "lookupButton";
            this.lookupButton.Size = new System.Drawing.Size(110, 26);
            this.lookupButton.TabIndex = 3;
            this.lookupButton.Text = "Look up";
            this.lookupButton.UseVisualStyleBackColor = true;
            this.lookupButton.Click += new System.EventHandler(this.lookupButton_Click);
            //
            // detailsLabel
            //
            this.detailsLabel.Location = new System.Drawing.Point(22, 95);
            this.detailsLabel.Name = "detailsLabel";
            this.detailsLabel.Size = new System.Drawing.Size(400, 130);
            this.detailsLabel.TabIndex = 4;
            this.detailsLabel.Text = "Type a ticket number and press Look up or Admit.";
            //
            // admitButton
            //
            this.admitButton.Location = new System.Drawing.Point(25, 235);
            this.admitButton.Name = "admitButton";
            this.admitButton.Size = new System.Drawing.Size(170, 35);
            this.admitButton.TabIndex = 5;
            this.admitButton.Text = "Admit (mark as used)";
            this.admitButton.UseVisualStyleBackColor = true;
            this.admitButton.Click += new System.EventHandler(this.admitButton_Click);
            //
            // closeButton
            //
            this.closeButton.Location = new System.Drawing.Point(252, 235);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(170, 35);
            this.closeButton.TabIndex = 6;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            //
            // infoLabel
            //
            this.infoLabel.AutoSize = true;
            this.infoLabel.ForeColor = System.Drawing.Color.DimGray;
            this.infoLabel.Location = new System.Drawing.Point(22, 282);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.TabIndex = 7;
            this.infoLabel.Text = "Admission: from 30 minutes before the start until the screening ends.";
            //
            // ValidateTicketForm
            //
            this.AcceptButton = this.lookupButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 310);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.ticketLabel);
            this.Controls.Add(this.ticketTextBox);
            this.Controls.Add(this.lookupButton);
            this.Controls.Add(this.detailsLabel);
            this.Controls.Add(this.admitButton);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.infoLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ValidateTicketForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Validate ticket";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ValidateTicketForm_FormClosed);
            this.Load += new System.EventHandler(this.ValidateTicketForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label ticketLabel;
        private System.Windows.Forms.TextBox ticketTextBox;
        private System.Windows.Forms.Button lookupButton;
        private System.Windows.Forms.Label detailsLabel;
        private System.Windows.Forms.Button admitButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Label infoLabel;
    }
}
