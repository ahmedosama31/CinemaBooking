namespace CinemaBooking
{
    partial class ReportsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.titleLabel = new System.Windows.Forms.Label();
            this.reportLabel = new System.Windows.Forms.Label();
            this.reportCombo = new System.Windows.Forms.ComboBox();
            this.fromLabel = new System.Windows.Forms.Label();
            this.fromPicker = new System.Windows.Forms.DateTimePicker();
            this.toLabel = new System.Windows.Forms.Label();
            this.toPicker = new System.Windows.Forms.DateTimePicker();
            this.groupingLabel = new System.Windows.Forms.Label();
            this.groupingCombo = new System.Windows.Forms.ComboBox();
            this.showBtn = new System.Windows.Forms.Button();
            this.basisLabel = new System.Windows.Forms.Label();
            this.reportGrid = new System.Windows.Forms.DataGridView();
            this.reportChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.reportGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportChart)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(80, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Reports";
            //
            // reportLabel
            //
            this.reportLabel.AutoSize = true;
            this.reportLabel.Location = new System.Drawing.Point(21, 55);
            this.reportLabel.Name = "reportLabel";
            this.reportLabel.Size = new System.Drawing.Size(39, 13);
            this.reportLabel.TabIndex = 1;
            this.reportLabel.Text = "Report";
            //
            // reportCombo
            //
            this.reportCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.reportCombo.Location = new System.Drawing.Point(24, 72);
            this.reportCombo.Name = "reportCombo";
            this.reportCombo.Size = new System.Drawing.Size(260, 21);
            this.reportCombo.TabIndex = 2;
            this.reportCombo.SelectedIndexChanged += new System.EventHandler(this.reportCombo_SelectedIndexChanged);
            //
            // fromLabel
            //
            this.fromLabel.AutoSize = true;
            this.fromLabel.Location = new System.Drawing.Point(297, 55);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(30, 13);
            this.fromLabel.TabIndex = 3;
            this.fromLabel.Text = "From";
            //
            // fromPicker
            //
            this.fromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fromPicker.Location = new System.Drawing.Point(300, 72);
            this.fromPicker.Name = "fromPicker";
            this.fromPicker.Size = new System.Drawing.Size(110, 20);
            this.fromPicker.TabIndex = 4;
            //
            // toLabel
            //
            this.toLabel.AutoSize = true;
            this.toLabel.Location = new System.Drawing.Point(422, 55);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(20, 13);
            this.toLabel.TabIndex = 5;
            this.toLabel.Text = "To";
            //
            // toPicker
            //
            this.toPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.toPicker.Location = new System.Drawing.Point(425, 72);
            this.toPicker.Name = "toPicker";
            this.toPicker.Size = new System.Drawing.Size(110, 20);
            this.toPicker.TabIndex = 6;
            //
            // groupingLabel
            //
            this.groupingLabel.AutoSize = true;
            this.groupingLabel.Location = new System.Drawing.Point(547, 55);
            this.groupingLabel.Name = "groupingLabel";
            this.groupingLabel.Size = new System.Drawing.Size(30, 13);
            this.groupingLabel.TabIndex = 7;
            this.groupingLabel.Text = "Per";
            //
            // groupingCombo
            //
            this.groupingCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.groupingCombo.Items.AddRange(new object[] { "Day", "Week" });
            this.groupingCombo.Location = new System.Drawing.Point(550, 71);
            this.groupingCombo.Name = "groupingCombo";
            this.groupingCombo.Size = new System.Drawing.Size(80, 21);
            this.groupingCombo.TabIndex = 8;
            //
            // showBtn
            //
            this.showBtn.Location = new System.Drawing.Point(645, 70);
            this.showBtn.Name = "showBtn";
            this.showBtn.Size = new System.Drawing.Size(110, 24);
            this.showBtn.TabIndex = 9;
            this.showBtn.Text = "Show report";
            this.showBtn.UseVisualStyleBackColor = true;
            this.showBtn.Click += new System.EventHandler(this.showBtn_Click);
            //
            // basisLabel
            //
            this.basisLabel.AutoSize = true;
            this.basisLabel.Location = new System.Drawing.Point(21, 103);
            this.basisLabel.Name = "basisLabel";
            this.basisLabel.Size = new System.Drawing.Size(0, 13);
            this.basisLabel.TabIndex = 12;
            //
            // reportGrid
            //
            this.reportGrid.AllowUserToAddRows = false;
            this.reportGrid.AllowUserToDeleteRows = false;
            this.reportGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.reportGrid.Location = new System.Drawing.Point(24, 125);
            this.reportGrid.Name = "reportGrid";
            this.reportGrid.ReadOnly = true;
            this.reportGrid.RowHeadersVisible = false;
            this.reportGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.reportGrid.Size = new System.Drawing.Size(840, 200);
            this.reportGrid.TabIndex = 10;
            //
            // reportChart
            //
            chartArea1.Name = "ChartArea1";
            this.reportChart.ChartAreas.Add(chartArea1);
            this.reportChart.Location = new System.Drawing.Point(24, 335);
            this.reportChart.Name = "reportChart";
            this.reportChart.Size = new System.Drawing.Size(840, 270);
            this.reportChart.TabIndex = 11;
            //
            // ReportsForm
            //
            this.AcceptButton = this.showBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 625);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.reportLabel);
            this.Controls.Add(this.reportCombo);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.fromPicker);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.toPicker);
            this.Controls.Add(this.groupingLabel);
            this.Controls.Add(this.groupingCombo);
            this.Controls.Add(this.showBtn);
            this.Controls.Add(this.basisLabel);
            this.Controls.Add(this.reportGrid);
            this.Controls.Add(this.reportChart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ReportsForm_FormClosed);
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.reportGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label reportLabel;
        private System.Windows.Forms.ComboBox reportCombo;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.DateTimePicker fromPicker;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.DateTimePicker toPicker;
        private System.Windows.Forms.Label groupingLabel;
        private System.Windows.Forms.ComboBox groupingCombo;
        private System.Windows.Forms.Button showBtn;
        private System.Windows.Forms.Label basisLabel;
        private System.Windows.Forms.DataGridView reportGrid;
        private System.Windows.Forms.DataVisualization.Charting.Chart reportChart;
    }
}
