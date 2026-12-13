namespace CinemaBooking
{
    partial class CancelScreeningForm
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
            this.summaryLabel = new System.Windows.Forms.Label();
            this.cancelScreeningBtn = new System.Windows.Forms.Button();
            this.backBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(260, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Cancel future screening";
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
            this.screeningsGrid.Size = new System.Drawing.Size(740, 230);
            this.screeningsGrid.TabIndex = 1;
            this.screeningsGrid.SelectionChanged += new System.EventHandler(this.screeningsGrid_SelectionChanged);
            //
            // summaryLabel
            //
            this.summaryLabel.Location = new System.Drawing.Point(24, 300);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(740, 95);
            this.summaryLabel.TabIndex = 2;
            this.summaryLabel.Text = "Select a screening to view details.";
            //
            // cancelScreeningBtn
            //
            this.cancelScreeningBtn.Location = new System.Drawing.Point(24, 405);
            this.cancelScreeningBtn.Name = "cancelScreeningBtn";
            this.cancelScreeningBtn.Size = new System.Drawing.Size(240, 35);
            this.cancelScreeningBtn.TabIndex = 3;
            this.cancelScreeningBtn.Text = "Cancel selected screening";
            this.cancelScreeningBtn.UseVisualStyleBackColor = true;
            this.cancelScreeningBtn.Click += new System.EventHandler(this.cancelScreeningBtn_Click);
            //
            // backBtn
            //
            this.backBtn.Location = new System.Drawing.Point(280, 405);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(140, 35);
            this.backBtn.TabIndex = 4;
            this.backBtn.Text = "Back";
            this.backBtn.UseVisualStyleBackColor = true;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            //
            // CancelScreeningForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 460);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.screeningsGrid);
            this.Controls.Add(this.summaryLabel);
            this.Controls.Add(this.cancelScreeningBtn);
            this.Controls.Add(this.backBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CancelScreeningForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cancel screening";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CancelScreeningForm_FormClosed);
            this.Load += new System.EventHandler(this.CancelScreeningForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView screeningsGrid;
        private System.Windows.Forms.Label summaryLabel;
        private System.Windows.Forms.Button cancelScreeningBtn;
        private System.Windows.Forms.Button backBtn;
    }
}
