namespace CinemaBooking
{
    partial class HallsSeatsForm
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
            this.hallLbl = new System.Windows.Forms.Label();
            this.hallCombo = new System.Windows.Forms.ComboBox();
            this.newHallLbl = new System.Windows.Forms.Label();
            this.newHallTxtbox = new System.Windows.Forms.TextBox();
            this.addHallBtn = new System.Windows.Forms.Button();
            this.categoriesLbl = new System.Windows.Forms.Label();
            this.categoriesGrid = new System.Windows.Forms.DataGridView();
            this.catNameLbl = new System.Windows.Forms.Label();
            this.catNameTxtbox = new System.Windows.Forms.TextBox();
            this.surchargeLbl = new System.Windows.Forms.Label();
            this.surchargeNum = new System.Windows.Forms.NumericUpDown();
            this.addCatBtn = new System.Windows.Forms.Button();
            this.updateCatBtn = new System.Windows.Forms.Button();
            this.seatsLbl = new System.Windows.Forms.Label();
            this.seatsGrid = new System.Windows.Forms.DataGridView();
            this.rowLabelLbl = new System.Windows.Forms.Label();
            this.rowLabelTxtbox = new System.Windows.Forms.TextBox();
            this.fromSeatLbl = new System.Windows.Forms.Label();
            this.fromSeatNum = new System.Windows.Forms.NumericUpDown();
            this.toSeatLbl = new System.Windows.Forms.Label();
            this.toSeatNum = new System.Windows.Forms.NumericUpDown();
            this.seatCatLbl = new System.Windows.Forms.Label();
            this.seatCategoryCombo = new System.Windows.Forms.ComboBox();
            this.addSeatsBtn = new System.Windows.Forms.Button();
            this.toggleUsableBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.surchargeNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.seatsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fromSeatNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toSeatNum)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(225, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Manage halls and seats";
            //
            // hallLbl
            //
            this.hallLbl.AutoSize = true;
            this.hallLbl.Location = new System.Drawing.Point(21, 55);
            this.hallLbl.Name = "hallLbl";
            this.hallLbl.Size = new System.Drawing.Size(60, 13);
            this.hallLbl.TabIndex = 1;
            this.hallLbl.Text = "Auditorium";
            //
            // hallCombo
            //
            this.hallCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hallCombo.FormattingEnabled = true;
            this.hallCombo.Location = new System.Drawing.Point(24, 72);
            this.hallCombo.Name = "hallCombo";
            this.hallCombo.Size = new System.Drawing.Size(310, 21);
            this.hallCombo.TabIndex = 2;
            this.hallCombo.SelectedIndexChanged += new System.EventHandler(this.hallCombo_SelectedIndexChanged);
            //
            // newHallLbl
            //
            this.newHallLbl.AutoSize = true;
            this.newHallLbl.Location = new System.Drawing.Point(21, 105);
            this.newHallLbl.Name = "newHallLbl";
            this.newHallLbl.Size = new System.Drawing.Size(80, 13);
            this.newHallLbl.TabIndex = 3;
            this.newHallLbl.Text = "New hall name";
            //
            // newHallTxtbox
            //
            this.newHallTxtbox.Location = new System.Drawing.Point(24, 122);
            this.newHallTxtbox.Name = "newHallTxtbox";
            this.newHallTxtbox.Size = new System.Drawing.Size(200, 20);
            this.newHallTxtbox.TabIndex = 4;
            //
            // addHallBtn
            //
            this.addHallBtn.Location = new System.Drawing.Point(234, 119);
            this.addHallBtn.Name = "addHallBtn";
            this.addHallBtn.Size = new System.Drawing.Size(100, 26);
            this.addHallBtn.TabIndex = 5;
            this.addHallBtn.Text = "Add hall";
            this.addHallBtn.UseVisualStyleBackColor = true;
            this.addHallBtn.Click += new System.EventHandler(this.addHallBtn_Click);
            //
            // categoriesLbl
            //
            this.categoriesLbl.AutoSize = true;
            this.categoriesLbl.Location = new System.Drawing.Point(21, 162);
            this.categoriesLbl.Name = "categoriesLbl";
            this.categoriesLbl.Size = new System.Drawing.Size(90, 13);
            this.categoriesLbl.TabIndex = 6;
            this.categoriesLbl.Text = "Seat categories";
            //
            // categoriesGrid
            //
            this.categoriesGrid.AllowUserToAddRows = false;
            this.categoriesGrid.AllowUserToDeleteRows = false;
            this.categoriesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.categoriesGrid.Location = new System.Drawing.Point(24, 180);
            this.categoriesGrid.MultiSelect = false;
            this.categoriesGrid.Name = "categoriesGrid";
            this.categoriesGrid.ReadOnly = true;
            this.categoriesGrid.RowHeadersVisible = false;
            this.categoriesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.categoriesGrid.Size = new System.Drawing.Size(310, 150);
            this.categoriesGrid.TabIndex = 7;
            this.categoriesGrid.SelectionChanged += new System.EventHandler(this.categoriesGrid_SelectionChanged);
            //
            // catNameLbl
            //
            this.catNameLbl.AutoSize = true;
            this.catNameLbl.Location = new System.Drawing.Point(21, 342);
            this.catNameLbl.Name = "catNameLbl";
            this.catNameLbl.Size = new System.Drawing.Size(82, 13);
            this.catNameLbl.TabIndex = 8;
            this.catNameLbl.Text = "Category name";
            //
            // catNameTxtbox
            //
            this.catNameTxtbox.Location = new System.Drawing.Point(24, 359);
            this.catNameTxtbox.Name = "catNameTxtbox";
            this.catNameTxtbox.Size = new System.Drawing.Size(180, 20);
            this.catNameTxtbox.TabIndex = 9;
            //
            // surchargeLbl
            //
            this.surchargeLbl.AutoSize = true;
            this.surchargeLbl.Location = new System.Drawing.Point(214, 342);
            this.surchargeLbl.Name = "surchargeLbl";
            this.surchargeLbl.Size = new System.Drawing.Size(88, 13);
            this.surchargeLbl.TabIndex = 10;
            this.surchargeLbl.Text = "Surcharge (EGP)";
            //
            // surchargeNum
            //
            this.surchargeNum.DecimalPlaces = 2;
            this.surchargeNum.Location = new System.Drawing.Point(217, 359);
            this.surchargeNum.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.surchargeNum.Name = "surchargeNum";
            this.surchargeNum.Size = new System.Drawing.Size(117, 20);
            this.surchargeNum.TabIndex = 11;
            //
            // addCatBtn
            //
            this.addCatBtn.Location = new System.Drawing.Point(24, 392);
            this.addCatBtn.Name = "addCatBtn";
            this.addCatBtn.Size = new System.Drawing.Size(145, 32);
            this.addCatBtn.TabIndex = 12;
            this.addCatBtn.Text = "Add category";
            this.addCatBtn.UseVisualStyleBackColor = true;
            this.addCatBtn.Click += new System.EventHandler(this.addCatBtn_Click);
            //
            // updateCatBtn
            //
            this.updateCatBtn.Location = new System.Drawing.Point(189, 392);
            this.updateCatBtn.Name = "updateCatBtn";
            this.updateCatBtn.Size = new System.Drawing.Size(145, 32);
            this.updateCatBtn.TabIndex = 13;
            this.updateCatBtn.Text = "Update category";
            this.updateCatBtn.UseVisualStyleBackColor = true;
            this.updateCatBtn.Click += new System.EventHandler(this.updateCatBtn_Click);
            //
            // seatsLbl
            //
            this.seatsLbl.AutoSize = true;
            this.seatsLbl.Location = new System.Drawing.Point(365, 55);
            this.seatsLbl.Name = "seatsLbl";
            this.seatsLbl.Size = new System.Drawing.Size(120, 13);
            this.seatsLbl.TabIndex = 14;
            this.seatsLbl.Text = "Seats in selected hall";
            //
            // seatsGrid
            //
            this.seatsGrid.AllowUserToAddRows = false;
            this.seatsGrid.AllowUserToDeleteRows = false;
            this.seatsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.seatsGrid.Location = new System.Drawing.Point(368, 72);
            this.seatsGrid.MultiSelect = false;
            this.seatsGrid.Name = "seatsGrid";
            this.seatsGrid.ReadOnly = true;
            this.seatsGrid.RowHeadersVisible = false;
            this.seatsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.seatsGrid.Size = new System.Drawing.Size(500, 290);
            this.seatsGrid.TabIndex = 15;
            //
            // rowLabelLbl
            //
            this.rowLabelLbl.AutoSize = true;
            this.rowLabelLbl.Location = new System.Drawing.Point(365, 376);
            this.rowLabelLbl.Name = "rowLabelLbl";
            this.rowLabelLbl.Size = new System.Drawing.Size(30, 13);
            this.rowLabelLbl.TabIndex = 16;
            this.rowLabelLbl.Text = "Row";
            //
            // rowLabelTxtbox
            //
            this.rowLabelTxtbox.Location = new System.Drawing.Point(368, 393);
            this.rowLabelTxtbox.MaxLength = 3;
            this.rowLabelTxtbox.Name = "rowLabelTxtbox";
            this.rowLabelTxtbox.Size = new System.Drawing.Size(55, 20);
            this.rowLabelTxtbox.TabIndex = 17;
            this.rowLabelTxtbox.Text = "A";
            //
            // fromSeatLbl
            //
            this.fromSeatLbl.AutoSize = true;
            this.fromSeatLbl.Location = new System.Drawing.Point(432, 376);
            this.fromSeatLbl.Name = "fromSeatLbl";
            this.fromSeatLbl.Size = new System.Drawing.Size(40, 13);
            this.fromSeatLbl.TabIndex = 18;
            this.fromSeatLbl.Text = "From #";
            //
            // fromSeatNum
            //
            this.fromSeatNum.Location = new System.Drawing.Point(435, 393);
            this.fromSeatNum.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.fromSeatNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.fromSeatNum.Name = "fromSeatNum";
            this.fromSeatNum.Size = new System.Drawing.Size(60, 20);
            this.fromSeatNum.TabIndex = 19;
            this.fromSeatNum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // toSeatLbl
            //
            this.toSeatLbl.AutoSize = true;
            this.toSeatLbl.Location = new System.Drawing.Point(504, 376);
            this.toSeatLbl.Name = "toSeatLbl";
            this.toSeatLbl.Size = new System.Drawing.Size(30, 13);
            this.toSeatLbl.TabIndex = 20;
            this.toSeatLbl.Text = "To #";
            //
            // toSeatNum
            //
            this.toSeatNum.Location = new System.Drawing.Point(507, 393);
            this.toSeatNum.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.toSeatNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.toSeatNum.Name = "toSeatNum";
            this.toSeatNum.Size = new System.Drawing.Size(60, 20);
            this.toSeatNum.TabIndex = 21;
            this.toSeatNum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // seatCatLbl
            //
            this.seatCatLbl.AutoSize = true;
            this.seatCatLbl.Location = new System.Drawing.Point(577, 376);
            this.seatCatLbl.Name = "seatCatLbl";
            this.seatCatLbl.Size = new System.Drawing.Size(50, 13);
            this.seatCatLbl.TabIndex = 22;
            this.seatCatLbl.Text = "Category";
            //
            // seatCategoryCombo
            //
            this.seatCategoryCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.seatCategoryCombo.FormattingEnabled = true;
            this.seatCategoryCombo.Location = new System.Drawing.Point(580, 393);
            this.seatCategoryCombo.Name = "seatCategoryCombo";
            this.seatCategoryCombo.Size = new System.Drawing.Size(145, 21);
            this.seatCategoryCombo.TabIndex = 23;
            //
            // addSeatsBtn
            //
            this.addSeatsBtn.Location = new System.Drawing.Point(738, 389);
            this.addSeatsBtn.Name = "addSeatsBtn";
            this.addSeatsBtn.Size = new System.Drawing.Size(130, 28);
            this.addSeatsBtn.TabIndex = 24;
            this.addSeatsBtn.Text = "Add seat(s)";
            this.addSeatsBtn.UseVisualStyleBackColor = true;
            this.addSeatsBtn.Click += new System.EventHandler(this.addSeatsBtn_Click);
            //
            // toggleUsableBtn
            //
            this.toggleUsableBtn.Location = new System.Drawing.Point(368, 430);
            this.toggleUsableBtn.Name = "toggleUsableBtn";
            this.toggleUsableBtn.Size = new System.Drawing.Size(260, 32);
            this.toggleUsableBtn.TabIndex = 25;
            this.toggleUsableBtn.Text = "Toggle damaged / repaired seat";
            this.toggleUsableBtn.UseVisualStyleBackColor = true;
            this.toggleUsableBtn.Click += new System.EventHandler(this.toggleUsableBtn_Click);
            //
            // HallsSeatsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(892, 480);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.hallLbl);
            this.Controls.Add(this.hallCombo);
            this.Controls.Add(this.newHallLbl);
            this.Controls.Add(this.newHallTxtbox);
            this.Controls.Add(this.addHallBtn);
            this.Controls.Add(this.categoriesLbl);
            this.Controls.Add(this.categoriesGrid);
            this.Controls.Add(this.catNameLbl);
            this.Controls.Add(this.catNameTxtbox);
            this.Controls.Add(this.surchargeLbl);
            this.Controls.Add(this.surchargeNum);
            this.Controls.Add(this.addCatBtn);
            this.Controls.Add(this.updateCatBtn);
            this.Controls.Add(this.seatsLbl);
            this.Controls.Add(this.seatsGrid);
            this.Controls.Add(this.rowLabelLbl);
            this.Controls.Add(this.rowLabelTxtbox);
            this.Controls.Add(this.fromSeatLbl);
            this.Controls.Add(this.fromSeatNum);
            this.Controls.Add(this.toSeatLbl);
            this.Controls.Add(this.toSeatNum);
            this.Controls.Add(this.seatCatLbl);
            this.Controls.Add(this.seatCategoryCombo);
            this.Controls.Add(this.addSeatsBtn);
            this.Controls.Add(this.toggleUsableBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "HallsSeatsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage halls and seats";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HallsSeatsForm_FormClosed);
            this.Load += new System.EventHandler(this.HallsSeatsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.categoriesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.surchargeNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.seatsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fromSeatNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toSeatNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label hallLbl;
        private System.Windows.Forms.ComboBox hallCombo;
        private System.Windows.Forms.Label newHallLbl;
        private System.Windows.Forms.TextBox newHallTxtbox;
        private System.Windows.Forms.Button addHallBtn;
        private System.Windows.Forms.Label categoriesLbl;
        private System.Windows.Forms.DataGridView categoriesGrid;
        private System.Windows.Forms.Label catNameLbl;
        private System.Windows.Forms.TextBox catNameTxtbox;
        private System.Windows.Forms.Label surchargeLbl;
        private System.Windows.Forms.NumericUpDown surchargeNum;
        private System.Windows.Forms.Button addCatBtn;
        private System.Windows.Forms.Button updateCatBtn;
        private System.Windows.Forms.Label seatsLbl;
        private System.Windows.Forms.DataGridView seatsGrid;
        private System.Windows.Forms.Label rowLabelLbl;
        private System.Windows.Forms.TextBox rowLabelTxtbox;
        private System.Windows.Forms.Label fromSeatLbl;
        private System.Windows.Forms.NumericUpDown fromSeatNum;
        private System.Windows.Forms.Label toSeatLbl;
        private System.Windows.Forms.NumericUpDown toSeatNum;
        private System.Windows.Forms.Label seatCatLbl;
        private System.Windows.Forms.ComboBox seatCategoryCombo;
        private System.Windows.Forms.Button addSeatsBtn;
        private System.Windows.Forms.Button toggleUsableBtn;
    }
}
