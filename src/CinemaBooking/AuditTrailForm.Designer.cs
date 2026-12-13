namespace CinemaBooking
{
    partial class AuditTrailForm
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
            this.fromLabel = new System.Windows.Forms.Label();
            this.fromPicker = new System.Windows.Forms.DateTimePicker();
            this.toLabel = new System.Windows.Forms.Label();
            this.toPicker = new System.Windows.Forms.DateTimePicker();
            this.actionLabel = new System.Windows.Forms.Label();
            this.actionCombo = new System.Windows.Forms.ComboBox();
            this.staffLabel = new System.Windows.Forms.Label();
            this.staffCombo = new System.Windows.Forms.ComboBox();
            this.textLabel = new System.Windows.Forms.Label();
            this.textTxtbox = new System.Windows.Forms.TextBox();
            this.searchBtn = new System.Windows.Forms.Button();
            this.auditGrid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.auditGrid)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(105, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Audit trail";
            //
            // fromLabel
            //
            this.fromLabel.AutoSize = true;
            this.fromLabel.Location = new System.Drawing.Point(21, 55);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(30, 13);
            this.fromLabel.TabIndex = 1;
            this.fromLabel.Text = "From";
            //
            // fromPicker
            //
            this.fromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fromPicker.Location = new System.Drawing.Point(24, 72);
            this.fromPicker.Name = "fromPicker";
            this.fromPicker.Size = new System.Drawing.Size(100, 20);
            this.fromPicker.TabIndex = 2;
            //
            // toLabel
            //
            this.toLabel.AutoSize = true;
            this.toLabel.Location = new System.Drawing.Point(132, 55);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(20, 13);
            this.toLabel.TabIndex = 3;
            this.toLabel.Text = "To";
            //
            // toPicker
            //
            this.toPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.toPicker.Location = new System.Drawing.Point(135, 72);
            this.toPicker.Name = "toPicker";
            this.toPicker.Size = new System.Drawing.Size(100, 20);
            this.toPicker.TabIndex = 4;
            //
            // actionLabel
            //
            this.actionLabel.AutoSize = true;
            this.actionLabel.Location = new System.Drawing.Point(243, 55);
            this.actionLabel.Name = "actionLabel";
            this.actionLabel.Size = new System.Drawing.Size(37, 13);
            this.actionLabel.TabIndex = 5;
            this.actionLabel.Text = "Action";
            //
            // actionCombo
            //
            this.actionCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.actionCombo.Items.AddRange(new object[] {
            "All actions",
            "BOOKING_CANCELLED",
            "SCREENING_CANCELLED",
            "PRICE_CHANGED",
            "PROMOTION_CHANGED",
            "ACCOUNT_DEACTIVATED"});
            this.actionCombo.Location = new System.Drawing.Point(246, 71);
            this.actionCombo.Name = "actionCombo";
            this.actionCombo.Size = new System.Drawing.Size(160, 21);
            this.actionCombo.TabIndex = 6;
            //
            // staffLabel
            //
            this.staffLabel.AutoSize = true;
            this.staffLabel.Location = new System.Drawing.Point(414, 55);
            this.staffLabel.Name = "staffLabel";
            this.staffLabel.Size = new System.Drawing.Size(48, 13);
            this.staffLabel.TabIndex = 7;
            this.staffLabel.Text = "Done by";
            //
            // staffCombo
            //
            this.staffCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.staffCombo.Location = new System.Drawing.Point(417, 71);
            this.staffCombo.Name = "staffCombo";
            this.staffCombo.Size = new System.Drawing.Size(170, 21);
            this.staffCombo.TabIndex = 8;
            //
            // textLabel
            //
            this.textLabel.AutoSize = true;
            this.textLabel.Location = new System.Drawing.Point(595, 55);
            this.textLabel.Name = "textLabel";
            this.textLabel.Size = new System.Drawing.Size(150, 13);
            this.textLabel.TabIndex = 9;
            this.textLabel.Text = "Text or record number";
            //
            // textTxtbox
            //
            this.textTxtbox.Location = new System.Drawing.Point(598, 72);
            this.textTxtbox.Name = "textTxtbox";
            this.textTxtbox.Size = new System.Drawing.Size(170, 20);
            this.textTxtbox.TabIndex = 10;
            //
            // searchBtn
            //
            this.searchBtn.Location = new System.Drawing.Point(776, 70);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(88, 24);
            this.searchBtn.TabIndex = 11;
            this.searchBtn.Text = "Search";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            //
            // auditGrid
            //
            this.auditGrid.AllowUserToAddRows = false;
            this.auditGrid.AllowUserToDeleteRows = false;
            this.auditGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.auditGrid.Location = new System.Drawing.Point(24, 105);
            this.auditGrid.Name = "auditGrid";
            this.auditGrid.ReadOnly = true;
            this.auditGrid.RowHeadersVisible = false;
            this.auditGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.auditGrid.Size = new System.Drawing.Size(840, 400);
            this.auditGrid.TabIndex = 12;
            //
            // AuditTrailForm
            //
            this.AcceptButton = this.searchBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 525);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.fromPicker);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.toPicker);
            this.Controls.Add(this.actionLabel);
            this.Controls.Add(this.actionCombo);
            this.Controls.Add(this.staffLabel);
            this.Controls.Add(this.staffCombo);
            this.Controls.Add(this.textLabel);
            this.Controls.Add(this.textTxtbox);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.auditGrid);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AuditTrailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Audit trail";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AuditTrailForm_FormClosed);
            this.Load += new System.EventHandler(this.AuditTrailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.auditGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.DateTimePicker fromPicker;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.DateTimePicker toPicker;
        private System.Windows.Forms.Label actionLabel;
        private System.Windows.Forms.ComboBox actionCombo;
        private System.Windows.Forms.Label staffLabel;
        private System.Windows.Forms.ComboBox staffCombo;
        private System.Windows.Forms.Label textLabel;
        private System.Windows.Forms.TextBox textTxtbox;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.DataGridView auditGrid;
    }
}
