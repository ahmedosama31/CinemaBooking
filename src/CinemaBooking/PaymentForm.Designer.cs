namespace CinemaBooking
{
    partial class PaymentForm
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
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this.detailsLabel = new System.Windows.Forms.Label();
            this.seatsLabel = new System.Windows.Forms.Label();
            this.seatsGrid = new System.Windows.Forms.DataGridView();
            this.timeLeftLabel = new System.Windows.Forms.Label();
            this.methodLabel = new System.Windows.Forms.Label();
            this.methodCombo = new System.Windows.Forms.ComboBox();
            this.cardLabel = new System.Windows.Forms.Label();
            this.cardTextBox = new System.Windows.Forms.TextBox();
            this.noteLabel = new System.Windows.Forms.Label();
            this.payButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.ticketsLabel = new System.Windows.Forms.Label();
            this.ticketsGrid = new System.Windows.Forms.DataGridView();
            this.holdTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.seatsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ticketsGrid)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Payment";
            //
            // detailsLabel
            //
            this.detailsLabel.Location = new System.Drawing.Point(22, 50);
            this.detailsLabel.Name = "detailsLabel";
            this.detailsLabel.Size = new System.Drawing.Size(510, 110);
            this.detailsLabel.TabIndex = 1;
            this.detailsLabel.Text = "Booking details";
            //
            // seatsLabel
            //
            this.seatsLabel.AutoSize = true;
            this.seatsLabel.Location = new System.Drawing.Point(22, 165);
            this.seatsLabel.Name = "seatsLabel";
            this.seatsLabel.TabIndex = 2;
            this.seatsLabel.Text = "Seats";
            //
            // seatsGrid
            //
            this.seatsGrid.AllowUserToAddRows = false;
            this.seatsGrid.AllowUserToDeleteRows = false;
            this.seatsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.seatsGrid.Location = new System.Drawing.Point(24, 183);
            this.seatsGrid.MultiSelect = false;
            this.seatsGrid.Name = "seatsGrid";
            this.seatsGrid.ReadOnly = true;
            this.seatsGrid.RowHeadersVisible = false;
            this.seatsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.seatsGrid.Size = new System.Drawing.Size(510, 110);
            this.seatsGrid.TabIndex = 3;
            //
            // timeLeftLabel
            //
            this.timeLeftLabel.AutoSize = true;
            this.timeLeftLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.timeLeftLabel.Location = new System.Drawing.Point(22, 302);
            this.timeLeftLabel.Name = "timeLeftLabel";
            this.timeLeftLabel.TabIndex = 4;
            this.timeLeftLabel.Text = "Time left to pay:";
            //
            // methodLabel
            //
            this.methodLabel.AutoSize = true;
            this.methodLabel.Location = new System.Drawing.Point(22, 335);
            this.methodLabel.Name = "methodLabel";
            this.methodLabel.TabIndex = 5;
            this.methodLabel.Text = "Payment method";
            //
            // methodCombo
            //
            this.methodCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.methodCombo.FormattingEnabled = true;
            this.methodCombo.Location = new System.Drawing.Point(130, 332);
            this.methodCombo.Name = "methodCombo";
            this.methodCombo.Size = new System.Drawing.Size(180, 21);
            this.methodCombo.TabIndex = 6;
            this.methodCombo.SelectedIndexChanged += new System.EventHandler(this.methodCombo_SelectedIndexChanged);
            //
            // cardLabel
            //
            this.cardLabel.AutoSize = true;
            this.cardLabel.Location = new System.Drawing.Point(22, 367);
            this.cardLabel.Name = "cardLabel";
            this.cardLabel.TabIndex = 7;
            this.cardLabel.Text = "Card number";
            //
            // cardTextBox
            //
            this.cardTextBox.Location = new System.Drawing.Point(130, 364);
            this.cardTextBox.MaxLength = 19;
            this.cardTextBox.Name = "cardTextBox";
            this.cardTextBox.Size = new System.Drawing.Size(180, 20);
            this.cardTextBox.TabIndex = 8;
            //
            // noteLabel
            //
            this.noteLabel.AutoSize = true;
            this.noteLabel.ForeColor = System.Drawing.Color.DimGray;
            this.noteLabel.Location = new System.Drawing.Point(22, 395);
            this.noteLabel.Name = "noteLabel";
            this.noteLabel.TabIndex = 9;
            this.noteLabel.Text = "Simulated payment, no real money is taken. A card number ending in 0000 is declined.";
            //
            // payButton
            //
            this.payButton.Location = new System.Drawing.Point(25, 420);
            this.payButton.Name = "payButton";
            this.payButton.Size = new System.Drawing.Size(150, 35);
            this.payButton.TabIndex = 10;
            this.payButton.Text = "Pay";
            this.payButton.UseVisualStyleBackColor = true;
            this.payButton.Click += new System.EventHandler(this.payButton_Click);
            //
            // closeButton
            //
            this.closeButton.Location = new System.Drawing.Point(384, 420);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(150, 35);
            this.closeButton.TabIndex = 11;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            //
            // ticketsLabel
            //
            this.ticketsLabel.AutoSize = true;
            this.ticketsLabel.Location = new System.Drawing.Point(22, 470);
            this.ticketsLabel.Name = "ticketsLabel";
            this.ticketsLabel.TabIndex = 12;
            this.ticketsLabel.Text = "Tickets (shown after payment)";
            //
            // ticketsGrid
            //
            this.ticketsGrid.AllowUserToAddRows = false;
            this.ticketsGrid.AllowUserToDeleteRows = false;
            this.ticketsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ticketsGrid.Location = new System.Drawing.Point(24, 488);
            this.ticketsGrid.MultiSelect = false;
            this.ticketsGrid.Name = "ticketsGrid";
            this.ticketsGrid.ReadOnly = true;
            this.ticketsGrid.RowHeadersVisible = false;
            this.ticketsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ticketsGrid.Size = new System.Drawing.Size(510, 110);
            this.ticketsGrid.TabIndex = 13;
            //
            // holdTimer
            //
            this.holdTimer.Interval = 1000;
            this.holdTimer.Tick += new System.EventHandler(this.holdTimer_Tick);
            //
            // PaymentForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 620);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.detailsLabel);
            this.Controls.Add(this.seatsLabel);
            this.Controls.Add(this.seatsGrid);
            this.Controls.Add(this.timeLeftLabel);
            this.Controls.Add(this.methodLabel);
            this.Controls.Add(this.methodCombo);
            this.Controls.Add(this.cardLabel);
            this.Controls.Add(this.cardTextBox);
            this.Controls.Add(this.noteLabel);
            this.Controls.Add(this.payButton);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.ticketsLabel);
            this.Controls.Add(this.ticketsGrid);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PaymentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PaymentForm_FormClosed);
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.seatsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ticketsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label detailsLabel;
        private System.Windows.Forms.Label seatsLabel;
        private System.Windows.Forms.DataGridView seatsGrid;
        private System.Windows.Forms.Label timeLeftLabel;
        private System.Windows.Forms.Label methodLabel;
        private System.Windows.Forms.ComboBox methodCombo;
        private System.Windows.Forms.Label cardLabel;
        private System.Windows.Forms.TextBox cardTextBox;
        private System.Windows.Forms.Label noteLabel;
        private System.Windows.Forms.Button payButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Label ticketsLabel;
        private System.Windows.Forms.DataGridView ticketsGrid;
        private System.Windows.Forms.Timer holdTimer;
    }
}
