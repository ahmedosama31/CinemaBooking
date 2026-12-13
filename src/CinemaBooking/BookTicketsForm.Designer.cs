namespace CinemaBooking
{
    partial class BookTicketsForm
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
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this.titleSearchLabel = new System.Windows.Forms.Label();
            this.titleTxtbox = new System.Windows.Forms.TextBox();
            this.genreLabel = new System.Windows.Forms.Label();
            this.genreCombo = new System.Windows.Forms.ComboBox();
            this.searchBtn = new System.Windows.Forms.Button();
            this.moviesGrid = new System.Windows.Forms.DataGridView();
            this.screeningsLabel = new System.Windows.Forms.Label();
            this.screeningsGrid = new System.Windows.Forms.DataGridView();
            this.seatsLabel = new System.Windows.Forms.Label();
            this.seatMap = new CinemaBooking.SeatMapControl();
            this.chosenLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.promoLabel = new System.Windows.Forms.Label();
            this.promoTxtbox = new System.Windows.Forms.TextBox();
            this.checkPromoBtn = new System.Windows.Forms.Button();
            this.holdBtn = new System.Windows.Forms.Button();
            this.payBtn = new System.Windows.Forms.Button();
            this.holdLabel = new System.Windows.Forms.Label();
            this.holdTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.moviesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).BeginInit();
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
            this.titleLabel.Text = "Book tickets";
            //
            // titleSearchLabel
            //
            this.titleSearchLabel.AutoSize = true;
            this.titleSearchLabel.Location = new System.Drawing.Point(21, 55);
            this.titleSearchLabel.Name = "titleSearchLabel";
            this.titleSearchLabel.Size = new System.Drawing.Size(150, 13);
            this.titleSearchLabel.TabIndex = 1;
            this.titleSearchLabel.Text = "Movie title (empty = all movies)";
            //
            // titleTxtbox
            //
            this.titleTxtbox.Location = new System.Drawing.Point(24, 72);
            this.titleTxtbox.Name = "titleTxtbox";
            this.titleTxtbox.Size = new System.Drawing.Size(200, 20);
            this.titleTxtbox.TabIndex = 2;
            //
            // genreLabel
            //
            this.genreLabel.AutoSize = true;
            this.genreLabel.Location = new System.Drawing.Point(232, 55);
            this.genreLabel.Name = "genreLabel";
            this.genreLabel.Size = new System.Drawing.Size(36, 13);
            this.genreLabel.TabIndex = 3;
            this.genreLabel.Text = "Genre";
            //
            // genreCombo
            //
            this.genreCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.genreCombo.Location = new System.Drawing.Point(235, 71);
            this.genreCombo.Name = "genreCombo";
            this.genreCombo.Size = new System.Drawing.Size(120, 21);
            this.genreCombo.TabIndex = 4;
            //
            // searchBtn
            //
            this.searchBtn.Location = new System.Drawing.Point(364, 70);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(80, 24);
            this.searchBtn.TabIndex = 5;
            this.searchBtn.Text = "Search";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            //
            // moviesGrid
            //
            this.moviesGrid.AllowUserToAddRows = false;
            this.moviesGrid.AllowUserToDeleteRows = false;
            this.moviesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.moviesGrid.Location = new System.Drawing.Point(24, 105);
            this.moviesGrid.MultiSelect = false;
            this.moviesGrid.Name = "moviesGrid";
            this.moviesGrid.ReadOnly = true;
            this.moviesGrid.RowHeadersVisible = false;
            this.moviesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.moviesGrid.Size = new System.Drawing.Size(420, 160);
            this.moviesGrid.TabIndex = 6;
            this.moviesGrid.SelectionChanged += new System.EventHandler(this.moviesGrid_SelectionChanged);
            //
            // screeningsLabel
            //
            this.screeningsLabel.AutoSize = true;
            this.screeningsLabel.Location = new System.Drawing.Point(457, 85);
            this.screeningsLabel.Name = "screeningsLabel";
            this.screeningsLabel.Size = new System.Drawing.Size(200, 13);
            this.screeningsLabel.TabIndex = 7;
            this.screeningsLabel.Text = "Screenings of the chosen movie";
            //
            // screeningsGrid
            //
            this.screeningsGrid.AllowUserToAddRows = false;
            this.screeningsGrid.AllowUserToDeleteRows = false;
            this.screeningsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.screeningsGrid.Location = new System.Drawing.Point(460, 105);
            this.screeningsGrid.MultiSelect = false;
            this.screeningsGrid.Name = "screeningsGrid";
            this.screeningsGrid.ReadOnly = true;
            this.screeningsGrid.RowHeadersVisible = false;
            this.screeningsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.screeningsGrid.Size = new System.Drawing.Size(404, 160);
            this.screeningsGrid.TabIndex = 8;
            this.screeningsGrid.SelectionChanged += new System.EventHandler(this.screeningsGrid_SelectionChanged);
            //
            // seatsLabel
            //
            this.seatsLabel.AutoSize = true;
            this.seatsLabel.Location = new System.Drawing.Point(21, 275);
            this.seatsLabel.Name = "seatsLabel";
            this.seatsLabel.Size = new System.Drawing.Size(420, 13);
            this.seatsLabel.TabIndex = 9;
            this.seatsLabel.Text = "Seats: green = free, gold = chosen, orange = held, red = sold, gray = blocked (hover a seat for its price)";
            //
            // seatMap
            //
            this.seatMap.Location = new System.Drawing.Point(24, 295);
            this.seatMap.Name = "seatMap";
            this.seatMap.Size = new System.Drawing.Size(840, 200);
            this.seatMap.TabIndex = 10;
            this.seatMap.SelectionChanged += new System.EventHandler(this.seatMap_SelectionChanged);
            //
            // chosenLabel
            //
            this.chosenLabel.Location = new System.Drawing.Point(21, 503);
            this.chosenLabel.Name = "chosenLabel";
            this.chosenLabel.Size = new System.Drawing.Size(843, 45);
            this.chosenLabel.TabIndex = 11;
            this.chosenLabel.Text = "Chosen seats: none";
            //
            // totalLabel
            //
            this.totalLabel.AutoSize = true;
            this.totalLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.totalLabel.Location = new System.Drawing.Point(21, 552);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(0, 17);
            this.totalLabel.TabIndex = 18;
            //
            // promoLabel
            //
            this.promoLabel.AutoSize = true;
            this.promoLabel.Location = new System.Drawing.Point(21, 585);
            this.promoLabel.Name = "promoLabel";
            this.promoLabel.Size = new System.Drawing.Size(115, 13);
            this.promoLabel.TabIndex = 12;
            this.promoLabel.Text = "Promo code (optional)";
            //
            // promoTxtbox
            //
            this.promoTxtbox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.promoTxtbox.Location = new System.Drawing.Point(24, 602);
            this.promoTxtbox.MaxLength = 30;
            this.promoTxtbox.Name = "promoTxtbox";
            this.promoTxtbox.Size = new System.Drawing.Size(150, 20);
            this.promoTxtbox.TabIndex = 13;
            this.promoTxtbox.TextChanged += new System.EventHandler(this.promoTxtbox_TextChanged);
            //
            // checkPromoBtn
            //
            this.checkPromoBtn.Location = new System.Drawing.Point(182, 600);
            this.checkPromoBtn.Name = "checkPromoBtn";
            this.checkPromoBtn.Size = new System.Drawing.Size(90, 24);
            this.checkPromoBtn.TabIndex = 14;
            this.checkPromoBtn.Text = "Check code";
            this.checkPromoBtn.UseVisualStyleBackColor = true;
            this.checkPromoBtn.Click += new System.EventHandler(this.checkPromoBtn_Click);
            //
            // holdBtn
            //
            this.holdBtn.Location = new System.Drawing.Point(568, 590);
            this.holdBtn.Name = "holdBtn";
            this.holdBtn.Size = new System.Drawing.Size(140, 35);
            this.holdBtn.TabIndex = 15;
            this.holdBtn.Text = "Hold seats (10 min)";
            this.holdBtn.UseVisualStyleBackColor = true;
            this.holdBtn.Click += new System.EventHandler(this.holdBtn_Click);
            //
            // payBtn
            //
            this.payBtn.Enabled = false;
            this.payBtn.Location = new System.Drawing.Point(714, 590);
            this.payBtn.Name = "payBtn";
            this.payBtn.Size = new System.Drawing.Size(150, 35);
            this.payBtn.TabIndex = 16;
            this.payBtn.Text = "Pay";
            this.payBtn.UseVisualStyleBackColor = true;
            this.payBtn.Click += new System.EventHandler(this.payBtn_Click);
            //
            // holdLabel
            //
            this.holdLabel.AutoSize = true;
            this.holdLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.holdLabel.Location = new System.Drawing.Point(565, 635);
            this.holdLabel.Name = "holdLabel";
            this.holdLabel.Size = new System.Drawing.Size(0, 20);
            this.holdLabel.TabIndex = 17;
            //
            // holdTimer
            //
            this.holdTimer.Interval = 1000;
            this.holdTimer.Tick += new System.EventHandler(this.holdTimer_Tick);
            //
            // BookTicketsForm
            //
            this.AcceptButton = this.searchBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 670);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.titleSearchLabel);
            this.Controls.Add(this.titleTxtbox);
            this.Controls.Add(this.genreLabel);
            this.Controls.Add(this.genreCombo);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.moviesGrid);
            this.Controls.Add(this.screeningsLabel);
            this.Controls.Add(this.screeningsGrid);
            this.Controls.Add(this.seatsLabel);
            this.Controls.Add(this.seatMap);
            this.Controls.Add(this.chosenLabel);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.promoLabel);
            this.Controls.Add(this.promoTxtbox);
            this.Controls.Add(this.checkPromoBtn);
            this.Controls.Add(this.holdBtn);
            this.Controls.Add(this.payBtn);
            this.Controls.Add(this.holdLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BookTicketsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Book tickets";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.BookTicketsForm_FormClosed);
            this.Load += new System.EventHandler(this.BookTicketsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.moviesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.screeningsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label titleSearchLabel;
        private System.Windows.Forms.TextBox titleTxtbox;
        private System.Windows.Forms.Label genreLabel;
        private System.Windows.Forms.ComboBox genreCombo;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.DataGridView moviesGrid;
        private System.Windows.Forms.Label screeningsLabel;
        private System.Windows.Forms.DataGridView screeningsGrid;
        private System.Windows.Forms.Label seatsLabel;
        private SeatMapControl seatMap;
        private System.Windows.Forms.Label chosenLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label promoLabel;
        private System.Windows.Forms.TextBox promoTxtbox;
        private System.Windows.Forms.Button checkPromoBtn;
        private System.Windows.Forms.Button holdBtn;
        private System.Windows.Forms.Button payBtn;
        private System.Windows.Forms.Label holdLabel;
        private System.Windows.Forms.Timer holdTimer;
    }
}
