namespace CinemaBooking
{
    partial class FindBookingForm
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
            this.searchLabel = new System.Windows.Forms.Label();
            this.searchTxtbox = new System.Windows.Forms.TextBox();
            this.searchBtn = new System.Windows.Forms.Button();
            this.bookingsGrid = new System.Windows.Forms.DataGridView();
            this.ticketsLabel = new System.Windows.Forms.Label();
            this.ticketsGrid = new System.Windows.Forms.DataGridView();
            this.cancelBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.bookingsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ticketsGrid)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(125, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Find booking";
            //
            // searchLabel
            //
            this.searchLabel.AutoSize = true;
            this.searchLabel.Location = new System.Drawing.Point(21, 55);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(250, 13);
            this.searchLabel.TabIndex = 1;
            this.searchLabel.Text = "Booking number, or customer name, phone or email";
            //
            // searchTxtbox
            //
            this.searchTxtbox.Location = new System.Drawing.Point(24, 72);
            this.searchTxtbox.Name = "searchTxtbox";
            this.searchTxtbox.Size = new System.Drawing.Size(300, 20);
            this.searchTxtbox.TabIndex = 2;
            //
            // searchBtn
            //
            this.searchBtn.Location = new System.Drawing.Point(335, 70);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(100, 24);
            this.searchBtn.TabIndex = 3;
            this.searchBtn.Text = "Search";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            //
            // bookingsGrid
            //
            this.bookingsGrid.AllowUserToAddRows = false;
            this.bookingsGrid.AllowUserToDeleteRows = false;
            this.bookingsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.bookingsGrid.Location = new System.Drawing.Point(24, 105);
            this.bookingsGrid.MultiSelect = false;
            this.bookingsGrid.Name = "bookingsGrid";
            this.bookingsGrid.ReadOnly = true;
            this.bookingsGrid.RowHeadersVisible = false;
            this.bookingsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.bookingsGrid.Size = new System.Drawing.Size(840, 190);
            this.bookingsGrid.TabIndex = 4;
            this.bookingsGrid.SelectionChanged += new System.EventHandler(this.bookingsGrid_SelectionChanged);
            //
            // ticketsLabel
            //
            this.ticketsLabel.AutoSize = true;
            this.ticketsLabel.Location = new System.Drawing.Point(21, 310);
            this.ticketsLabel.Name = "ticketsLabel";
            this.ticketsLabel.Size = new System.Drawing.Size(160, 13);
            this.ticketsLabel.TabIndex = 5;
            this.ticketsLabel.Text = "Tickets of the selected booking";
            //
            // ticketsGrid
            //
            this.ticketsGrid.AllowUserToAddRows = false;
            this.ticketsGrid.AllowUserToDeleteRows = false;
            this.ticketsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ticketsGrid.Location = new System.Drawing.Point(24, 330);
            this.ticketsGrid.Name = "ticketsGrid";
            this.ticketsGrid.ReadOnly = true;
            this.ticketsGrid.RowHeadersVisible = false;
            this.ticketsGrid.Size = new System.Drawing.Size(840, 130);
            this.ticketsGrid.TabIndex = 6;
            //
            // cancelBtn
            //
            this.cancelBtn.Location = new System.Drawing.Point(24, 475);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(200, 35);
            this.cancelBtn.TabIndex = 7;
            this.cancelBtn.Text = "Cancel selected booking";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            //
            // FindBookingForm
            //
            this.AcceptButton = this.searchBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 530);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.searchLabel);
            this.Controls.Add(this.searchTxtbox);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.bookingsGrid);
            this.Controls.Add(this.ticketsLabel);
            this.Controls.Add(this.ticketsGrid);
            this.Controls.Add(this.cancelBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FindBookingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Find booking";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FindBookingForm_FormClosed);
            this.Load += new System.EventHandler(this.FindBookingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bookingsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ticketsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TextBox searchTxtbox;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.DataGridView bookingsGrid;
        private System.Windows.Forms.Label ticketsLabel;
        private System.Windows.Forms.DataGridView ticketsGrid;
        private System.Windows.Forms.Button cancelBtn;
    }
}
