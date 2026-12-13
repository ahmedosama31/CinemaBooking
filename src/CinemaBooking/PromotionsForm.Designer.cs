namespace CinemaBooking
{
    partial class PromotionsForm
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
            this.promosGrid = new System.Windows.Forms.DataGridView();
            this.codeLbl = new System.Windows.Forms.Label();
            this.codeTxtbox = new System.Windows.Forms.TextBox();
            this.occasionLbl = new System.Windows.Forms.Label();
            this.occasionTxtbox = new System.Windows.Forms.TextBox();
            this.discountLbl = new System.Windows.Forms.Label();
            this.discountNum = new System.Windows.Forms.NumericUpDown();
            this.limitLbl = new System.Windows.Forms.Label();
            this.limitNum = new System.Windows.Forms.NumericUpDown();
            this.validFromLbl = new System.Windows.Forms.Label();
            this.validFromPicker = new System.Windows.Forms.DateTimePicker();
            this.validToLbl = new System.Windows.Forms.Label();
            this.validToPicker = new System.Windows.Forms.DateTimePicker();
            this.activeCheck = new System.Windows.Forms.CheckBox();
            this.usedValueLbl = new System.Windows.Forms.Label();
            this.addPromoBtn = new System.Windows.Forms.Button();
            this.updatePromoBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.promosGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.limitNum)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(205, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Manage promotions";
            //
            // promosGrid
            //
            this.promosGrid.AllowUserToAddRows = false;
            this.promosGrid.AllowUserToDeleteRows = false;
            this.promosGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.promosGrid.Location = new System.Drawing.Point(24, 55);
            this.promosGrid.MultiSelect = false;
            this.promosGrid.Name = "promosGrid";
            this.promosGrid.ReadOnly = true;
            this.promosGrid.RowHeadersVisible = false;
            this.promosGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.promosGrid.Size = new System.Drawing.Size(800, 210);
            this.promosGrid.TabIndex = 1;
            this.promosGrid.SelectionChanged += new System.EventHandler(this.promosGrid_SelectionChanged);
            //
            // codeLbl
            //
            this.codeLbl.AutoSize = true;
            this.codeLbl.Location = new System.Drawing.Point(21, 280);
            this.codeLbl.Name = "codeLbl";
            this.codeLbl.Size = new System.Drawing.Size(65, 13);
            this.codeLbl.TabIndex = 2;
            this.codeLbl.Text = "Promo code";
            //
            // codeTxtbox
            //
            this.codeTxtbox.Location = new System.Drawing.Point(24, 297);
            this.codeTxtbox.MaxLength = 30;
            this.codeTxtbox.Name = "codeTxtbox";
            this.codeTxtbox.Size = new System.Drawing.Size(150, 20);
            this.codeTxtbox.TabIndex = 3;
            //
            // occasionLbl
            //
            this.occasionLbl.AutoSize = true;
            this.occasionLbl.Location = new System.Drawing.Point(190, 280);
            this.occasionLbl.Name = "occasionLbl";
            this.occasionLbl.Size = new System.Drawing.Size(52, 13);
            this.occasionLbl.TabIndex = 4;
            this.occasionLbl.Text = "Occasion";
            //
            // occasionTxtbox
            //
            this.occasionTxtbox.Location = new System.Drawing.Point(193, 297);
            this.occasionTxtbox.MaxLength = 100;
            this.occasionTxtbox.Name = "occasionTxtbox";
            this.occasionTxtbox.Size = new System.Drawing.Size(260, 20);
            this.occasionTxtbox.TabIndex = 5;
            //
            // discountLbl
            //
            this.discountLbl.AutoSize = true;
            this.discountLbl.Location = new System.Drawing.Point(470, 280);
            this.discountLbl.Name = "discountLbl";
            this.discountLbl.Size = new System.Drawing.Size(60, 13);
            this.discountLbl.TabIndex = 6;
            this.discountLbl.Text = "Discount %";
            //
            // discountNum
            //
            this.discountNum.DecimalPlaces = 2;
            this.discountNum.Location = new System.Drawing.Point(473, 297);
            this.discountNum.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.discountNum.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.discountNum.Name = "discountNum";
            this.discountNum.Size = new System.Drawing.Size(100, 20);
            this.discountNum.TabIndex = 7;
            this.discountNum.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // limitLbl
            //
            this.limitLbl.AutoSize = true;
            this.limitLbl.Location = new System.Drawing.Point(590, 280);
            this.limitLbl.Name = "limitLbl";
            this.limitLbl.Size = new System.Drawing.Size(60, 13);
            this.limitLbl.TabIndex = 8;
            this.limitLbl.Text = "Usage limit";
            //
            // limitNum
            //
            this.limitNum.Location = new System.Drawing.Point(593, 297);
            this.limitNum.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.limitNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.limitNum.Name = "limitNum";
            this.limitNum.Size = new System.Drawing.Size(110, 20);
            this.limitNum.TabIndex = 9;
            this.limitNum.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // validFromLbl
            //
            this.validFromLbl.AutoSize = true;
            this.validFromLbl.Location = new System.Drawing.Point(21, 334);
            this.validFromLbl.Name = "validFromLbl";
            this.validFromLbl.Size = new System.Drawing.Size(54, 13);
            this.validFromLbl.TabIndex = 10;
            this.validFromLbl.Text = "Valid from";
            //
            // validFromPicker
            //
            this.validFromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.validFromPicker.Location = new System.Drawing.Point(24, 351);
            this.validFromPicker.Name = "validFromPicker";
            this.validFromPicker.Size = new System.Drawing.Size(140, 20);
            this.validFromPicker.TabIndex = 11;
            //
            // validToLbl
            //
            this.validToLbl.AutoSize = true;
            this.validToLbl.Location = new System.Drawing.Point(180, 334);
            this.validToLbl.Name = "validToLbl";
            this.validToLbl.Size = new System.Drawing.Size(44, 13);
            this.validToLbl.TabIndex = 12;
            this.validToLbl.Text = "Valid to";
            //
            // validToPicker
            //
            this.validToPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.validToPicker.Location = new System.Drawing.Point(183, 351);
            this.validToPicker.Name = "validToPicker";
            this.validToPicker.Size = new System.Drawing.Size(140, 20);
            this.validToPicker.TabIndex = 13;
            //
            // activeCheck
            //
            this.activeCheck.AutoSize = true;
            this.activeCheck.Checked = true;
            this.activeCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.activeCheck.Location = new System.Drawing.Point(345, 353);
            this.activeCheck.Name = "activeCheck";
            this.activeCheck.Size = new System.Drawing.Size(56, 17);
            this.activeCheck.TabIndex = 14;
            this.activeCheck.Text = "Active";
            this.activeCheck.UseVisualStyleBackColor = true;
            //
            // usedValueLbl
            //
            this.usedValueLbl.AutoSize = true;
            this.usedValueLbl.Location = new System.Drawing.Point(430, 354);
            this.usedValueLbl.Name = "usedValueLbl";
            this.usedValueLbl.Size = new System.Drawing.Size(120, 13);
            this.usedValueLbl.TabIndex = 15;
            this.usedValueLbl.Text = "Confirmed uses: —";
            //
            // addPromoBtn
            //
            this.addPromoBtn.Location = new System.Drawing.Point(24, 395);
            this.addPromoBtn.Name = "addPromoBtn";
            this.addPromoBtn.Size = new System.Drawing.Size(150, 34);
            this.addPromoBtn.TabIndex = 16;
            this.addPromoBtn.Text = "Add promotion";
            this.addPromoBtn.UseVisualStyleBackColor = true;
            this.addPromoBtn.Click += new System.EventHandler(this.addPromoBtn_Click);
            //
            // updatePromoBtn
            //
            this.updatePromoBtn.Location = new System.Drawing.Point(190, 395);
            this.updatePromoBtn.Name = "updatePromoBtn";
            this.updatePromoBtn.Size = new System.Drawing.Size(150, 34);
            this.updatePromoBtn.TabIndex = 17;
            this.updatePromoBtn.Text = "Update selected";
            this.updatePromoBtn.UseVisualStyleBackColor = true;
            this.updatePromoBtn.Click += new System.EventHandler(this.updatePromoBtn_Click);
            //
            // clearBtn
            //
            this.clearBtn.Location = new System.Drawing.Point(356, 395);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(120, 34);
            this.clearBtn.TabIndex = 18;
            this.clearBtn.Text = "Clear form";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            //
            // PromotionsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(848, 450);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.promosGrid);
            this.Controls.Add(this.codeLbl);
            this.Controls.Add(this.codeTxtbox);
            this.Controls.Add(this.occasionLbl);
            this.Controls.Add(this.occasionTxtbox);
            this.Controls.Add(this.discountLbl);
            this.Controls.Add(this.discountNum);
            this.Controls.Add(this.limitLbl);
            this.Controls.Add(this.limitNum);
            this.Controls.Add(this.validFromLbl);
            this.Controls.Add(this.validFromPicker);
            this.Controls.Add(this.validToLbl);
            this.Controls.Add(this.validToPicker);
            this.Controls.Add(this.activeCheck);
            this.Controls.Add(this.usedValueLbl);
            this.Controls.Add(this.addPromoBtn);
            this.Controls.Add(this.updatePromoBtn);
            this.Controls.Add(this.clearBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PromotionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage promotions";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PromotionsForm_FormClosed);
            this.Load += new System.EventHandler(this.PromotionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.promosGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.limitNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView promosGrid;
        private System.Windows.Forms.Label codeLbl;
        private System.Windows.Forms.TextBox codeTxtbox;
        private System.Windows.Forms.Label occasionLbl;
        private System.Windows.Forms.TextBox occasionTxtbox;
        private System.Windows.Forms.Label discountLbl;
        private System.Windows.Forms.NumericUpDown discountNum;
        private System.Windows.Forms.Label limitLbl;
        private System.Windows.Forms.NumericUpDown limitNum;
        private System.Windows.Forms.Label validFromLbl;
        private System.Windows.Forms.DateTimePicker validFromPicker;
        private System.Windows.Forms.Label validToLbl;
        private System.Windows.Forms.DateTimePicker validToPicker;
        private System.Windows.Forms.CheckBox activeCheck;
        private System.Windows.Forms.Label usedValueLbl;
        private System.Windows.Forms.Button addPromoBtn;
        private System.Windows.Forms.Button updatePromoBtn;
        private System.Windows.Forms.Button clearBtn;
    }
}
