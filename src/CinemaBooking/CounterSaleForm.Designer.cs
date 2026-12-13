namespace CinemaBooking
{
    partial class CounterSaleForm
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
            this.screeningsGrid = new System.Windows.Forms.DataGridView();
            this.seatsLabel = new System.Windows.Forms.Label();
            this.seatMap = new CinemaBooking.SeatMapControl();
            this.chosenLabel = new System.Windows.Forms.Label();
            this.customerGroup = new System.Windows.Forms.GroupBox();
            this.registeredRadio = new System.Windows.Forms.RadioButton();
            this.customerSearchTxtbox = new System.Windows.Forms.TextBox();
            this.customerSearchBtn = new System.Windows.Forms.Button();
            this.customerCombo = new System.Windows.Forms.ComboBox();
            this.walkInRadio = new System.Windows.Forms.RadioButton();
            this.walkInNameLabel = new System.Windows.Forms.Label();
            this.walkInNameTxtbox = new System.Windows.Forms.TextBox();
            this.walkInPhoneLabel = new System.Windows.Forms.Label();
            this.walkInPhoneTxtbox = new System.Windows.Forms.TextBox();
            this.promoLabel = new System.Windows.Forms.Label();
            this.promoTxtbox = new System.Windows.Forms.TextBox();
            this.holdBtn = new System.Windows.Forms.Button();
            this.paymentBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).BeginInit();
            this.customerGroup.SuspendLayout();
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
            this.titleLabel.Text = "Counter sale";
            //
            // searchLabel
            //
            this.searchLabel.AutoSize = true;
            this.searchLabel.Location = new System.Drawing.Point(21, 55);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(180, 13);
            this.searchLabel.TabIndex = 1;
            this.searchLabel.Text = "Movie title (empty = all screenings)";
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
            // screeningsGrid
            //
            this.screeningsGrid.AllowUserToAddRows = false;
            this.screeningsGrid.AllowUserToDeleteRows = false;
            this.screeningsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.screeningsGrid.Location = new System.Drawing.Point(24, 105);
            this.screeningsGrid.MultiSelect = false;
            this.screeningsGrid.Name = "screeningsGrid";
            this.screeningsGrid.ReadOnly = true;
            this.screeningsGrid.RowHeadersVisible = false;
            this.screeningsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.screeningsGrid.Size = new System.Drawing.Size(840, 150);
            this.screeningsGrid.TabIndex = 4;
            this.screeningsGrid.SelectionChanged += new System.EventHandler(this.screeningsGrid_SelectionChanged);
            //
            // seatsLabel
            //
            this.seatsLabel.AutoSize = true;
            this.seatsLabel.Location = new System.Drawing.Point(21, 265);
            this.seatsLabel.Name = "seatsLabel";
            this.seatsLabel.Size = new System.Drawing.Size(420, 13);
            this.seatsLabel.TabIndex = 5;
            this.seatsLabel.Text = "Seats: green = free, gold = chosen, orange = held, red = sold, gray = blocked";
            //
            // seatMap
            //
            this.seatMap.Location = new System.Drawing.Point(24, 285);
            this.seatMap.Name = "seatMap";
            this.seatMap.Size = new System.Drawing.Size(840, 200);
            this.seatMap.TabIndex = 6;
            this.seatMap.SelectionChanged += new System.EventHandler(this.seatMap_SelectionChanged);
            //
            // chosenLabel
            //
            this.chosenLabel.AutoSize = true;
            this.chosenLabel.Location = new System.Drawing.Point(21, 495);
            this.chosenLabel.Name = "chosenLabel";
            this.chosenLabel.Size = new System.Drawing.Size(105, 13);
            this.chosenLabel.TabIndex = 7;
            this.chosenLabel.Text = "Chosen seats: none";
            //
            // customerGroup
            //
            this.customerGroup.Controls.Add(this.registeredRadio);
            this.customerGroup.Controls.Add(this.customerSearchTxtbox);
            this.customerGroup.Controls.Add(this.customerSearchBtn);
            this.customerGroup.Controls.Add(this.customerCombo);
            this.customerGroup.Controls.Add(this.walkInRadio);
            this.customerGroup.Controls.Add(this.walkInNameLabel);
            this.customerGroup.Controls.Add(this.walkInNameTxtbox);
            this.customerGroup.Controls.Add(this.walkInPhoneLabel);
            this.customerGroup.Controls.Add(this.walkInPhoneTxtbox);
            this.customerGroup.Location = new System.Drawing.Point(24, 520);
            this.customerGroup.Name = "customerGroup";
            this.customerGroup.Size = new System.Drawing.Size(520, 115);
            this.customerGroup.TabIndex = 8;
            this.customerGroup.TabStop = false;
            this.customerGroup.Text = "Customer";
            //
            // registeredRadio
            //
            this.registeredRadio.AutoSize = true;
            this.registeredRadio.Location = new System.Drawing.Point(15, 22);
            this.registeredRadio.Name = "registeredRadio";
            this.registeredRadio.Size = new System.Drawing.Size(125, 17);
            this.registeredRadio.TabIndex = 0;
            this.registeredRadio.TabStop = true;
            this.registeredRadio.Text = "Registered customer";
            this.registeredRadio.UseVisualStyleBackColor = true;
            this.registeredRadio.CheckedChanged += new System.EventHandler(this.registeredRadio_CheckedChanged);
            //
            // customerSearchTxtbox
            //
            this.customerSearchTxtbox.Location = new System.Drawing.Point(170, 20);
            this.customerSearchTxtbox.Name = "customerSearchTxtbox";
            this.customerSearchTxtbox.Size = new System.Drawing.Size(250, 20);
            this.customerSearchTxtbox.TabIndex = 1;
            //
            // customerSearchBtn
            //
            this.customerSearchBtn.Location = new System.Drawing.Point(430, 18);
            this.customerSearchBtn.Name = "customerSearchBtn";
            this.customerSearchBtn.Size = new System.Drawing.Size(75, 24);
            this.customerSearchBtn.TabIndex = 2;
            this.customerSearchBtn.Text = "Find";
            this.customerSearchBtn.UseVisualStyleBackColor = true;
            this.customerSearchBtn.Click += new System.EventHandler(this.customerSearchBtn_Click);
            //
            // customerCombo
            //
            this.customerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.customerCombo.Location = new System.Drawing.Point(170, 48);
            this.customerCombo.Name = "customerCombo";
            this.customerCombo.Size = new System.Drawing.Size(335, 21);
            this.customerCombo.TabIndex = 3;
            //
            // walkInRadio
            //
            this.walkInRadio.AutoSize = true;
            this.walkInRadio.Location = new System.Drawing.Point(15, 82);
            this.walkInRadio.Name = "walkInRadio";
            this.walkInRadio.Size = new System.Drawing.Size(62, 17);
            this.walkInRadio.TabIndex = 4;
            this.walkInRadio.TabStop = true;
            this.walkInRadio.Text = "Walk-in";
            this.walkInRadio.UseVisualStyleBackColor = true;
            //
            // walkInNameLabel
            //
            this.walkInNameLabel.AutoSize = true;
            this.walkInNameLabel.Location = new System.Drawing.Point(167, 84);
            this.walkInNameLabel.Name = "walkInNameLabel";
            this.walkInNameLabel.Size = new System.Drawing.Size(35, 13);
            this.walkInNameLabel.TabIndex = 5;
            this.walkInNameLabel.Text = "Name";
            //
            // walkInNameTxtbox
            //
            this.walkInNameTxtbox.Location = new System.Drawing.Point(208, 81);
            this.walkInNameTxtbox.MaxLength = 100;
            this.walkInNameTxtbox.Name = "walkInNameTxtbox";
            this.walkInNameTxtbox.Size = new System.Drawing.Size(130, 20);
            this.walkInNameTxtbox.TabIndex = 6;
            //
            // walkInPhoneLabel
            //
            this.walkInPhoneLabel.AutoSize = true;
            this.walkInPhoneLabel.Location = new System.Drawing.Point(345, 84);
            this.walkInPhoneLabel.Name = "walkInPhoneLabel";
            this.walkInPhoneLabel.Size = new System.Drawing.Size(38, 13);
            this.walkInPhoneLabel.TabIndex = 7;
            this.walkInPhoneLabel.Text = "Phone";
            //
            // walkInPhoneTxtbox
            //
            this.walkInPhoneTxtbox.Location = new System.Drawing.Point(388, 81);
            this.walkInPhoneTxtbox.MaxLength = 20;
            this.walkInPhoneTxtbox.Name = "walkInPhoneTxtbox";
            this.walkInPhoneTxtbox.Size = new System.Drawing.Size(117, 20);
            this.walkInPhoneTxtbox.TabIndex = 8;
            //
            // promoLabel
            //
            this.promoLabel.AutoSize = true;
            this.promoLabel.Location = new System.Drawing.Point(565, 525);
            this.promoLabel.Name = "promoLabel";
            this.promoLabel.Size = new System.Drawing.Size(115, 13);
            this.promoLabel.TabIndex = 9;
            this.promoLabel.Text = "Promo code (optional)";
            //
            // promoTxtbox
            //
            this.promoTxtbox.Location = new System.Drawing.Point(568, 542);
            this.promoTxtbox.Name = "promoTxtbox";
            this.promoTxtbox.Size = new System.Drawing.Size(150, 20);
            this.promoTxtbox.TabIndex = 10;
            //
            // holdBtn
            //
            this.holdBtn.Location = new System.Drawing.Point(568, 590);
            this.holdBtn.Name = "holdBtn";
            this.holdBtn.Size = new System.Drawing.Size(140, 35);
            this.holdBtn.TabIndex = 11;
            this.holdBtn.Text = "Hold seats";
            this.holdBtn.UseVisualStyleBackColor = true;
            this.holdBtn.Click += new System.EventHandler(this.holdBtn_Click);
            //
            // paymentBtn
            //
            this.paymentBtn.Enabled = false;
            this.paymentBtn.Location = new System.Drawing.Point(714, 590);
            this.paymentBtn.Name = "paymentBtn";
            this.paymentBtn.Size = new System.Drawing.Size(150, 35);
            this.paymentBtn.TabIndex = 12;
            this.paymentBtn.Text = "Take payment";
            this.paymentBtn.UseVisualStyleBackColor = true;
            this.paymentBtn.Click += new System.EventHandler(this.paymentBtn_Click);
            //
            // CounterSaleForm
            //
            this.AcceptButton = this.searchBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 650);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.searchLabel);
            this.Controls.Add(this.searchTxtbox);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.screeningsGrid);
            this.Controls.Add(this.seatsLabel);
            this.Controls.Add(this.seatMap);
            this.Controls.Add(this.chosenLabel);
            this.Controls.Add(this.customerGroup);
            this.Controls.Add(this.promoLabel);
            this.Controls.Add(this.promoTxtbox);
            this.Controls.Add(this.holdBtn);
            this.Controls.Add(this.paymentBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CounterSaleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Counter sale";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CounterSaleForm_FormClosed);
            this.Load += new System.EventHandler(this.CounterSaleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).EndInit();
            this.customerGroup.ResumeLayout(false);
            this.customerGroup.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TextBox searchTxtbox;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.DataGridView screeningsGrid;
        private System.Windows.Forms.Label seatsLabel;
        private SeatMapControl seatMap;
        private System.Windows.Forms.Label chosenLabel;
        private System.Windows.Forms.GroupBox customerGroup;
        private System.Windows.Forms.RadioButton registeredRadio;
        private System.Windows.Forms.TextBox customerSearchTxtbox;
        private System.Windows.Forms.Button customerSearchBtn;
        private System.Windows.Forms.ComboBox customerCombo;
        private System.Windows.Forms.RadioButton walkInRadio;
        private System.Windows.Forms.Label walkInNameLabel;
        private System.Windows.Forms.TextBox walkInNameTxtbox;
        private System.Windows.Forms.Label walkInPhoneLabel;
        private System.Windows.Forms.TextBox walkInPhoneTxtbox;
        private System.Windows.Forms.Label promoLabel;
        private System.Windows.Forms.TextBox promoTxtbox;
        private System.Windows.Forms.Button holdBtn;
        private System.Windows.Forms.Button paymentBtn;
    }
}
