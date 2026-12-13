namespace CinemaBooking
{
    partial class PricingRulesForm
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
            this.rulesGrid = new System.Windows.Forms.DataGridView();
            this.nameLbl = new System.Windows.Forms.Label();
            this.nameTxtbox = new System.Windows.Forms.TextBox();
            this.validFromLbl = new System.Windows.Forms.Label();
            this.validFromPicker = new System.Windows.Forms.DateTimePicker();
            this.validToLbl = new System.Windows.Forms.Label();
            this.validToPicker = new System.Windows.Forms.DateTimePicker();
            this.useTimeCheck = new System.Windows.Forms.CheckBox();
            this.timeFromLbl = new System.Windows.Forms.Label();
            this.timeFromPicker = new System.Windows.Forms.DateTimePicker();
            this.timeToLbl = new System.Windows.Forms.Label();
            this.timeToPicker = new System.Windows.Forms.DateTimePicker();
            this.dayTypeLbl = new System.Windows.Forms.Label();
            this.dayTypeCombo = new System.Windows.Forms.ComboBox();
            this.formatLbl = new System.Windows.Forms.Label();
            this.formatCombo = new System.Windows.Forms.ComboBox();
            this.adjustmentLbl = new System.Windows.Forms.Label();
            this.adjustmentNum = new System.Windows.Forms.NumericUpDown();
            this.activeCheck = new System.Windows.Forms.CheckBox();
            this.addRuleBtn = new System.Windows.Forms.Button();
            this.updateRuleBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.rulesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.adjustmentNum)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(210, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Manage pricing rules";
            //
            // rulesGrid
            //
            this.rulesGrid.AllowUserToAddRows = false;
            this.rulesGrid.AllowUserToDeleteRows = false;
            this.rulesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.rulesGrid.Location = new System.Drawing.Point(24, 55);
            this.rulesGrid.MultiSelect = false;
            this.rulesGrid.Name = "rulesGrid";
            this.rulesGrid.ReadOnly = true;
            this.rulesGrid.RowHeadersVisible = false;
            this.rulesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.rulesGrid.Size = new System.Drawing.Size(840, 220);
            this.rulesGrid.TabIndex = 1;
            this.rulesGrid.SelectionChanged += new System.EventHandler(this.rulesGrid_SelectionChanged);
            //
            // nameLbl
            //
            this.nameLbl.AutoSize = true;
            this.nameLbl.Location = new System.Drawing.Point(21, 290);
            this.nameLbl.Name = "nameLbl";
            this.nameLbl.Size = new System.Drawing.Size(58, 13);
            this.nameLbl.TabIndex = 2;
            this.nameLbl.Text = "Rule name";
            //
            // nameTxtbox
            //
            this.nameTxtbox.Location = new System.Drawing.Point(24, 307);
            this.nameTxtbox.Name = "nameTxtbox";
            this.nameTxtbox.Size = new System.Drawing.Size(230, 20);
            this.nameTxtbox.TabIndex = 3;
            //
            // validFromLbl
            //
            this.validFromLbl.AutoSize = true;
            this.validFromLbl.Location = new System.Drawing.Point(270, 290);
            this.validFromLbl.Name = "validFromLbl";
            this.validFromLbl.Size = new System.Drawing.Size(54, 13);
            this.validFromLbl.TabIndex = 4;
            this.validFromLbl.Text = "Valid from";
            //
            // validFromPicker
            //
            this.validFromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.validFromPicker.Location = new System.Drawing.Point(273, 307);
            this.validFromPicker.Name = "validFromPicker";
            this.validFromPicker.Size = new System.Drawing.Size(120, 20);
            this.validFromPicker.TabIndex = 5;
            //
            // validToLbl
            //
            this.validToLbl.AutoSize = true;
            this.validToLbl.Location = new System.Drawing.Point(406, 290);
            this.validToLbl.Name = "validToLbl";
            this.validToLbl.Size = new System.Drawing.Size(44, 13);
            this.validToLbl.TabIndex = 6;
            this.validToLbl.Text = "Valid to";
            //
            // validToPicker
            //
            this.validToPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.validToPicker.Location = new System.Drawing.Point(409, 307);
            this.validToPicker.Name = "validToPicker";
            this.validToPicker.Size = new System.Drawing.Size(120, 20);
            this.validToPicker.TabIndex = 7;
            //
            // useTimeCheck
            //
            this.useTimeCheck.AutoSize = true;
            this.useTimeCheck.Location = new System.Drawing.Point(550, 309);
            this.useTimeCheck.Name = "useTimeCheck";
            this.useTimeCheck.Size = new System.Drawing.Size(110, 17);
            this.useTimeCheck.TabIndex = 8;
            this.useTimeCheck.Text = "Use time window";
            this.useTimeCheck.UseVisualStyleBackColor = true;
            this.useTimeCheck.CheckedChanged += new System.EventHandler(this.useTimeCheck_CheckedChanged);
            //
            // timeFromLbl
            //
            this.timeFromLbl.AutoSize = true;
            this.timeFromLbl.Location = new System.Drawing.Point(675, 290);
            this.timeFromLbl.Name = "timeFromLbl";
            this.timeFromLbl.Size = new System.Drawing.Size(55, 13);
            this.timeFromLbl.TabIndex = 9;
            this.timeFromLbl.Text = "Time from";
            //
            // timeFromPicker
            //
            this.timeFromPicker.CustomFormat = "HH:mm";
            this.timeFromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.timeFromPicker.Location = new System.Drawing.Point(678, 307);
            this.timeFromPicker.Name = "timeFromPicker";
            this.timeFromPicker.ShowUpDown = true;
            this.timeFromPicker.Size = new System.Drawing.Size(85, 20);
            this.timeFromPicker.TabIndex = 10;
            //
            // timeToLbl
            //
            this.timeToLbl.AutoSize = true;
            this.timeToLbl.Location = new System.Drawing.Point(776, 290);
            this.timeToLbl.Name = "timeToLbl";
            this.timeToLbl.Size = new System.Drawing.Size(44, 13);
            this.timeToLbl.TabIndex = 11;
            this.timeToLbl.Text = "Time to";
            //
            // timeToPicker
            //
            this.timeToPicker.CustomFormat = "HH:mm";
            this.timeToPicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.timeToPicker.Location = new System.Drawing.Point(779, 307);
            this.timeToPicker.Name = "timeToPicker";
            this.timeToPicker.ShowUpDown = true;
            this.timeToPicker.Size = new System.Drawing.Size(85, 20);
            this.timeToPicker.TabIndex = 12;
            //
            // dayTypeLbl
            //
            this.dayTypeLbl.AutoSize = true;
            this.dayTypeLbl.Location = new System.Drawing.Point(21, 342);
            this.dayTypeLbl.Name = "dayTypeLbl";
            this.dayTypeLbl.Size = new System.Drawing.Size(49, 13);
            this.dayTypeLbl.TabIndex = 13;
            this.dayTypeLbl.Text = "Day type";
            //
            // dayTypeCombo
            //
            this.dayTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dayTypeCombo.FormattingEnabled = true;
            this.dayTypeCombo.Location = new System.Drawing.Point(24, 359);
            this.dayTypeCombo.Name = "dayTypeCombo";
            this.dayTypeCombo.Size = new System.Drawing.Size(140, 21);
            this.dayTypeCombo.TabIndex = 14;
            //
            // formatLbl
            //
            this.formatLbl.AutoSize = true;
            this.formatLbl.Location = new System.Drawing.Point(180, 342);
            this.formatLbl.Name = "formatLbl";
            this.formatLbl.Size = new System.Drawing.Size(39, 13);
            this.formatLbl.TabIndex = 15;
            this.formatLbl.Text = "Format";
            //
            // formatCombo
            //
            this.formatCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.formatCombo.FormattingEnabled = true;
            this.formatCombo.Location = new System.Drawing.Point(183, 359);
            this.formatCombo.Name = "formatCombo";
            this.formatCombo.Size = new System.Drawing.Size(120, 21);
            this.formatCombo.TabIndex = 16;
            //
            // adjustmentLbl
            //
            this.adjustmentLbl.AutoSize = true;
            this.adjustmentLbl.Location = new System.Drawing.Point(320, 342);
            this.adjustmentLbl.Name = "adjustmentLbl";
            this.adjustmentLbl.Size = new System.Drawing.Size(170, 13);
            this.adjustmentLbl.TabIndex = 17;
            this.adjustmentLbl.Text = "Adjustment EGP (negative = off)";
            //
            // adjustmentNum
            //
            this.adjustmentNum.DecimalPlaces = 2;
            this.adjustmentNum.Location = new System.Drawing.Point(323, 359);
            this.adjustmentNum.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.adjustmentNum.Minimum = new decimal(new int[] { 5000, 0, 0, -2147483648 });
            this.adjustmentNum.Name = "adjustmentNum";
            this.adjustmentNum.Size = new System.Drawing.Size(140, 20);
            this.adjustmentNum.TabIndex = 18;
            //
            // activeCheck
            //
            this.activeCheck.AutoSize = true;
            this.activeCheck.Checked = true;
            this.activeCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.activeCheck.Location = new System.Drawing.Point(490, 361);
            this.activeCheck.Name = "activeCheck";
            this.activeCheck.Size = new System.Drawing.Size(56, 17);
            this.activeCheck.TabIndex = 19;
            this.activeCheck.Text = "Active";
            this.activeCheck.UseVisualStyleBackColor = true;
            //
            // addRuleBtn
            //
            this.addRuleBtn.Location = new System.Drawing.Point(24, 405);
            this.addRuleBtn.Name = "addRuleBtn";
            this.addRuleBtn.Size = new System.Drawing.Size(150, 34);
            this.addRuleBtn.TabIndex = 20;
            this.addRuleBtn.Text = "Add rule";
            this.addRuleBtn.UseVisualStyleBackColor = true;
            this.addRuleBtn.Click += new System.EventHandler(this.addRuleBtn_Click);
            //
            // updateRuleBtn
            //
            this.updateRuleBtn.Location = new System.Drawing.Point(190, 405);
            this.updateRuleBtn.Name = "updateRuleBtn";
            this.updateRuleBtn.Size = new System.Drawing.Size(150, 34);
            this.updateRuleBtn.TabIndex = 21;
            this.updateRuleBtn.Text = "Update selected";
            this.updateRuleBtn.UseVisualStyleBackColor = true;
            this.updateRuleBtn.Click += new System.EventHandler(this.updateRuleBtn_Click);
            //
            // clearBtn
            //
            this.clearBtn.Location = new System.Drawing.Point(356, 405);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(120, 34);
            this.clearBtn.TabIndex = 22;
            this.clearBtn.Text = "Clear form";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            //
            // PricingRulesForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 460);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.rulesGrid);
            this.Controls.Add(this.nameLbl);
            this.Controls.Add(this.nameTxtbox);
            this.Controls.Add(this.validFromLbl);
            this.Controls.Add(this.validFromPicker);
            this.Controls.Add(this.validToLbl);
            this.Controls.Add(this.validToPicker);
            this.Controls.Add(this.useTimeCheck);
            this.Controls.Add(this.timeFromLbl);
            this.Controls.Add(this.timeFromPicker);
            this.Controls.Add(this.timeToLbl);
            this.Controls.Add(this.timeToPicker);
            this.Controls.Add(this.dayTypeLbl);
            this.Controls.Add(this.dayTypeCombo);
            this.Controls.Add(this.formatLbl);
            this.Controls.Add(this.formatCombo);
            this.Controls.Add(this.adjustmentLbl);
            this.Controls.Add(this.adjustmentNum);
            this.Controls.Add(this.activeCheck);
            this.Controls.Add(this.addRuleBtn);
            this.Controls.Add(this.updateRuleBtn);
            this.Controls.Add(this.clearBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PricingRulesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage pricing rules";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PricingRulesForm_FormClosed);
            this.Load += new System.EventHandler(this.PricingRulesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rulesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.adjustmentNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView rulesGrid;
        private System.Windows.Forms.Label nameLbl;
        private System.Windows.Forms.TextBox nameTxtbox;
        private System.Windows.Forms.Label validFromLbl;
        private System.Windows.Forms.DateTimePicker validFromPicker;
        private System.Windows.Forms.Label validToLbl;
        private System.Windows.Forms.DateTimePicker validToPicker;
        private System.Windows.Forms.CheckBox useTimeCheck;
        private System.Windows.Forms.Label timeFromLbl;
        private System.Windows.Forms.DateTimePicker timeFromPicker;
        private System.Windows.Forms.Label timeToLbl;
        private System.Windows.Forms.DateTimePicker timeToPicker;
        private System.Windows.Forms.Label dayTypeLbl;
        private System.Windows.Forms.ComboBox dayTypeCombo;
        private System.Windows.Forms.Label formatLbl;
        private System.Windows.Forms.ComboBox formatCombo;
        private System.Windows.Forms.Label adjustmentLbl;
        private System.Windows.Forms.NumericUpDown adjustmentNum;
        private System.Windows.Forms.CheckBox activeCheck;
        private System.Windows.Forms.Button addRuleBtn;
        private System.Windows.Forms.Button updateRuleBtn;
        private System.Windows.Forms.Button clearBtn;
    }
}
