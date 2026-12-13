namespace CinemaBooking
{
    partial class ScreeningsForm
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
            this.screeningsGrid = new System.Windows.Forms.DataGridView();
            this.newGroupLbl = new System.Windows.Forms.Label();
            this.movieLbl = new System.Windows.Forms.Label();
            this.movieCombo = new System.Windows.Forms.ComboBox();
            this.hallLbl = new System.Windows.Forms.Label();
            this.hallCombo = new System.Windows.Forms.ComboBox();
            this.dateLbl = new System.Windows.Forms.Label();
            this.startDatePicker = new System.Windows.Forms.DateTimePicker();
            this.timeLbl = new System.Windows.Forms.Label();
            this.startTimePicker = new System.Windows.Forms.DateTimePicker();
            this.formatLbl = new System.Windows.Forms.Label();
            this.formatCombo = new System.Windows.Forms.ComboBox();
            this.basePriceLbl = new System.Windows.Forms.Label();
            this.basePriceNum = new System.Windows.Forms.NumericUpDown();
            this.scheduleBtn = new System.Windows.Forms.Button();
            this.editGroupLbl = new System.Windows.Forms.Label();
            this.selectedInfoLabel = new System.Windows.Forms.Label();
            this.editPriceLbl = new System.Windows.Forms.Label();
            this.editBasePriceNum = new System.Windows.Forms.NumericUpDown();
            this.updatePriceBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basePriceNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.editBasePriceNum)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(200, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Manage screenings";
            //
            // screeningsGrid
            //
            this.screeningsGrid.AllowUserToAddRows = false;
            this.screeningsGrid.AllowUserToDeleteRows = false;
            this.screeningsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.screeningsGrid.Location = new System.Drawing.Point(24, 55);
            this.screeningsGrid.MultiSelect = false;
            this.screeningsGrid.Name = "screeningsGrid";
            this.screeningsGrid.ReadOnly = true;
            this.screeningsGrid.RowHeadersVisible = false;
            this.screeningsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.screeningsGrid.Size = new System.Drawing.Size(610, 410);
            this.screeningsGrid.TabIndex = 1;
            this.screeningsGrid.SelectionChanged += new System.EventHandler(this.screeningsGrid_SelectionChanged);
            //
            // newGroupLbl
            //
            this.newGroupLbl.AutoSize = true;
            this.newGroupLbl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.newGroupLbl.Location = new System.Drawing.Point(652, 55);
            this.newGroupLbl.Name = "newGroupLbl";
            this.newGroupLbl.Size = new System.Drawing.Size(160, 17);
            this.newGroupLbl.TabIndex = 2;
            this.newGroupLbl.Text = "Schedule new screening";
            //
            // movieLbl
            //
            this.movieLbl.AutoSize = true;
            this.movieLbl.Location = new System.Drawing.Point(652, 82);
            this.movieLbl.Name = "movieLbl";
            this.movieLbl.Size = new System.Drawing.Size(36, 13);
            this.movieLbl.TabIndex = 3;
            this.movieLbl.Text = "Movie";
            //
            // movieCombo
            //
            this.movieCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.movieCombo.FormattingEnabled = true;
            this.movieCombo.Location = new System.Drawing.Point(655, 99);
            this.movieCombo.Name = "movieCombo";
            this.movieCombo.Size = new System.Drawing.Size(250, 21);
            this.movieCombo.TabIndex = 4;
            //
            // hallLbl
            //
            this.hallLbl.AutoSize = true;
            this.hallLbl.Location = new System.Drawing.Point(652, 130);
            this.hallLbl.Name = "hallLbl";
            this.hallLbl.Size = new System.Drawing.Size(60, 13);
            this.hallLbl.TabIndex = 5;
            this.hallLbl.Text = "Auditorium";
            //
            // hallCombo
            //
            this.hallCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hallCombo.FormattingEnabled = true;
            this.hallCombo.Location = new System.Drawing.Point(655, 147);
            this.hallCombo.Name = "hallCombo";
            this.hallCombo.Size = new System.Drawing.Size(250, 21);
            this.hallCombo.TabIndex = 6;
            //
            // dateLbl
            //
            this.dateLbl.AutoSize = true;
            this.dateLbl.Location = new System.Drawing.Point(652, 178);
            this.dateLbl.Name = "dateLbl";
            this.dateLbl.Size = new System.Drawing.Size(55, 13);
            this.dateLbl.TabIndex = 7;
            this.dateLbl.Text = "Start date";
            //
            // startDatePicker
            //
            this.startDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDatePicker.Location = new System.Drawing.Point(655, 195);
            this.startDatePicker.Name = "startDatePicker";
            this.startDatePicker.Size = new System.Drawing.Size(140, 20);
            this.startDatePicker.TabIndex = 8;
            //
            // timeLbl
            //
            this.timeLbl.AutoSize = true;
            this.timeLbl.Location = new System.Drawing.Point(805, 178);
            this.timeLbl.Name = "timeLbl";
            this.timeLbl.Size = new System.Drawing.Size(55, 13);
            this.timeLbl.TabIndex = 9;
            this.timeLbl.Text = "Start time";
            //
            // startTimePicker
            //
            this.startTimePicker.CustomFormat = "HH:mm";
            this.startTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.startTimePicker.Location = new System.Drawing.Point(808, 195);
            this.startTimePicker.Name = "startTimePicker";
            this.startTimePicker.ShowUpDown = true;
            this.startTimePicker.Size = new System.Drawing.Size(97, 20);
            this.startTimePicker.TabIndex = 10;
            //
            // formatLbl
            //
            this.formatLbl.AutoSize = true;
            this.formatLbl.Location = new System.Drawing.Point(652, 226);
            this.formatLbl.Name = "formatLbl";
            this.formatLbl.Size = new System.Drawing.Size(39, 13);
            this.formatLbl.TabIndex = 11;
            this.formatLbl.Text = "Format";
            //
            // formatCombo
            //
            this.formatCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.formatCombo.FormattingEnabled = true;
            this.formatCombo.Location = new System.Drawing.Point(655, 243);
            this.formatCombo.Name = "formatCombo";
            this.formatCombo.Size = new System.Drawing.Size(115, 21);
            this.formatCombo.TabIndex = 12;
            //
            // basePriceLbl
            //
            this.basePriceLbl.AutoSize = true;
            this.basePriceLbl.Location = new System.Drawing.Point(780, 226);
            this.basePriceLbl.Name = "basePriceLbl";
            this.basePriceLbl.Size = new System.Drawing.Size(92, 13);
            this.basePriceLbl.TabIndex = 13;
            this.basePriceLbl.Text = "Base price (EGP)";
            //
            // basePriceNum
            //
            this.basePriceNum.DecimalPlaces = 2;
            this.basePriceNum.Location = new System.Drawing.Point(783, 243);
            this.basePriceNum.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.basePriceNum.Name = "basePriceNum";
            this.basePriceNum.Size = new System.Drawing.Size(122, 20);
            this.basePriceNum.TabIndex = 14;
            this.basePriceNum.Value = new decimal(new int[] { 120, 0, 0, 0 });
            //
            // scheduleBtn
            //
            this.scheduleBtn.Location = new System.Drawing.Point(655, 278);
            this.scheduleBtn.Name = "scheduleBtn";
            this.scheduleBtn.Size = new System.Drawing.Size(250, 34);
            this.scheduleBtn.TabIndex = 15;
            this.scheduleBtn.Text = "Schedule screening";
            this.scheduleBtn.UseVisualStyleBackColor = true;
            this.scheduleBtn.Click += new System.EventHandler(this.scheduleBtn_Click);
            //
            // editGroupLbl
            //
            this.editGroupLbl.AutoSize = true;
            this.editGroupLbl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.editGroupLbl.Location = new System.Drawing.Point(652, 336);
            this.editGroupLbl.Name = "editGroupLbl";
            this.editGroupLbl.Size = new System.Drawing.Size(185, 17);
            this.editGroupLbl.TabIndex = 16;
            this.editGroupLbl.Text = "Edit selected base price";
            //
            // selectedInfoLabel
            //
            this.selectedInfoLabel.Location = new System.Drawing.Point(652, 358);
            this.selectedInfoLabel.Name = "selectedInfoLabel";
            this.selectedInfoLabel.Size = new System.Drawing.Size(253, 30);
            this.selectedInfoLabel.TabIndex = 17;
            this.selectedInfoLabel.Text = "Select a screening from the table";
            //
            // editPriceLbl
            //
            this.editPriceLbl.AutoSize = true;
            this.editPriceLbl.Location = new System.Drawing.Point(652, 394);
            this.editPriceLbl.Name = "editPriceLbl";
            this.editPriceLbl.Size = new System.Drawing.Size(90, 13);
            this.editPriceLbl.TabIndex = 18;
            this.editPriceLbl.Text = "New base price";
            //
            // editBasePriceNum
            //
            this.editBasePriceNum.DecimalPlaces = 2;
            this.editBasePriceNum.Location = new System.Drawing.Point(655, 411);
            this.editBasePriceNum.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.editBasePriceNum.Name = "editBasePriceNum";
            this.editBasePriceNum.Size = new System.Drawing.Size(115, 20);
            this.editBasePriceNum.TabIndex = 19;
            //
            // updatePriceBtn
            //
            this.updatePriceBtn.Location = new System.Drawing.Point(780, 408);
            this.updatePriceBtn.Name = "updatePriceBtn";
            this.updatePriceBtn.Size = new System.Drawing.Size(125, 28);
            this.updatePriceBtn.TabIndex = 20;
            this.updatePriceBtn.Text = "Update price";
            this.updatePriceBtn.UseVisualStyleBackColor = true;
            this.updatePriceBtn.Click += new System.EventHandler(this.updatePriceBtn_Click);
            //
            // ScreeningsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(930, 485);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.screeningsGrid);
            this.Controls.Add(this.newGroupLbl);
            this.Controls.Add(this.movieLbl);
            this.Controls.Add(this.movieCombo);
            this.Controls.Add(this.hallLbl);
            this.Controls.Add(this.hallCombo);
            this.Controls.Add(this.dateLbl);
            this.Controls.Add(this.startDatePicker);
            this.Controls.Add(this.timeLbl);
            this.Controls.Add(this.startTimePicker);
            this.Controls.Add(this.formatLbl);
            this.Controls.Add(this.formatCombo);
            this.Controls.Add(this.basePriceLbl);
            this.Controls.Add(this.basePriceNum);
            this.Controls.Add(this.scheduleBtn);
            this.Controls.Add(this.editGroupLbl);
            this.Controls.Add(this.selectedInfoLabel);
            this.Controls.Add(this.editPriceLbl);
            this.Controls.Add(this.editBasePriceNum);
            this.Controls.Add(this.updatePriceBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ScreeningsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage screenings";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ScreeningsForm_FormClosed);
            this.Load += new System.EventHandler(this.ScreeningsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basePriceNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.editBasePriceNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView screeningsGrid;
        private System.Windows.Forms.Label newGroupLbl;
        private System.Windows.Forms.Label movieLbl;
        private System.Windows.Forms.ComboBox movieCombo;
        private System.Windows.Forms.Label hallLbl;
        private System.Windows.Forms.ComboBox hallCombo;
        private System.Windows.Forms.Label dateLbl;
        private System.Windows.Forms.DateTimePicker startDatePicker;
        private System.Windows.Forms.Label timeLbl;
        private System.Windows.Forms.DateTimePicker startTimePicker;
        private System.Windows.Forms.Label formatLbl;
        private System.Windows.Forms.ComboBox formatCombo;
        private System.Windows.Forms.Label basePriceLbl;
        private System.Windows.Forms.NumericUpDown basePriceNum;
        private System.Windows.Forms.Button scheduleBtn;
        private System.Windows.Forms.Label editGroupLbl;
        private System.Windows.Forms.Label selectedInfoLabel;
        private System.Windows.Forms.Label editPriceLbl;
        private System.Windows.Forms.NumericUpDown editBasePriceNum;
        private System.Windows.Forms.Button updatePriceBtn;
    }
}
