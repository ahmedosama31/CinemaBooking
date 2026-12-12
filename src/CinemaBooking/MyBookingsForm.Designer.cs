namespace CinemaBooking
{
    partial class MyBookingsForm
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
            this.titleLabel.Size = new System.Drawing.Size(120, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "My bookings";
            //
            // bookingsGrid
            //
            this.bookingsGrid.AllowUserToAddRows = false;
            this.bookingsGrid.AllowUserToDeleteRows = false;
            this.bookingsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.bookingsGrid.Location = new System.Drawing.Point(24, 55);
            this.bookingsGrid.MultiSelect = false;
            this.bookingsGrid.Name = "bookingsGrid";
            this.bookingsGrid.ReadOnly = true;
            this.bookingsGrid.RowHeadersVisible = false;
            this.bookingsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.bookingsGrid.Size = new System.Drawing.Size(740, 200);
            this.bookingsGrid.TabIndex = 1;
            this.bookingsGrid.SelectionChanged += new System.EventHandler(this.bookingsGrid_SelectionChanged);
            //
            // ticketsLabel
            //
            this.ticketsLabel.AutoSize = true;
            this.ticketsLabel.Location = new System.Drawing.Point(21, 270);
            this.ticketsLabel.Name = "ticketsLabel";
            this.ticketsLabel.Size = new System.Drawing.Size(160, 13);
            this.ticketsLabel.TabIndex = 2;
            this.ticketsLabel.Text = "Tickets of the selected booking";
            //
            // ticketsGrid
            //
            this.ticketsGrid.AllowUserToAddRows = false;
            this.ticketsGrid.AllowUserToDeleteRows = false;
            this.ticketsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ticketsGrid.Location = new System.Drawing.Point(24, 290);
            this.ticketsGrid.Name = "ticketsGrid";
            this.ticketsGrid.ReadOnly = true;
            this.ticketsGrid.RowHeadersVisible = false;
            this.ticketsGrid.Size = new System.Drawing.Size(740, 130);
            this.ticketsGrid.TabIndex = 3;
            //
            // cancelBtn
            //
            this.cancelBtn.Location = new System.Drawing.Point(24, 435);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(200, 35);
            this.cancelBtn.TabIndex = 4;
            this.cancelBtn.Text = "Cancel selected booking";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            //
            // MyBookingsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 490);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.bookingsGrid);
            this.Controls.Add(this.ticketsLabel);
            this.Controls.Add(this.ticketsGrid);
            this.Controls.Add(this.cancelBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MyBookingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My bookings";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MyBookingsForm_FormClosed);
            this.Load += new System.EventHandler(this.MyBookingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bookingsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ticketsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView bookingsGrid;
        private System.Windows.Forms.Label ticketsLabel;
        private System.Windows.Forms.DataGridView ticketsGrid;
        private System.Windows.Forms.Button cancelBtn;
    }
}
