namespace CinemaBooking
{
    partial class MoviesForm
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
            this.moviesGrid = new System.Windows.Forms.DataGridView();
            this.movieTitleLbl = new System.Windows.Forms.Label();
            this.titleTxtbox = new System.Windows.Forms.TextBox();
            this.durationLbl = new System.Windows.Forms.Label();
            this.durationNum = new System.Windows.Forms.NumericUpDown();
            this.ageRatingLbl = new System.Windows.Forms.Label();
            this.ageRatingCombo = new System.Windows.Forms.ComboBox();
            this.publishedCheck = new System.Windows.Forms.CheckBox();
            this.genresLbl = new System.Windows.Forms.Label();
            this.genresCheckedList = new System.Windows.Forms.CheckedListBox();
            this.addMovieBtn = new System.Windows.Forms.Button();
            this.updateMovieBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.newGenreLbl = new System.Windows.Forms.Label();
            this.newGenreTxtbox = new System.Windows.Forms.TextBox();
            this.addGenreBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.moviesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.durationNum)).BeginInit();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(170, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Manage movies";
            //
            // moviesGrid
            //
            this.moviesGrid.AllowUserToAddRows = false;
            this.moviesGrid.AllowUserToDeleteRows = false;
            this.moviesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.moviesGrid.Location = new System.Drawing.Point(24, 55);
            this.moviesGrid.MultiSelect = false;
            this.moviesGrid.Name = "moviesGrid";
            this.moviesGrid.ReadOnly = true;
            this.moviesGrid.RowHeadersVisible = false;
            this.moviesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.moviesGrid.Size = new System.Drawing.Size(540, 405);
            this.moviesGrid.TabIndex = 1;
            this.moviesGrid.SelectionChanged += new System.EventHandler(this.moviesGrid_SelectionChanged);
            //
            // movieTitleLbl
            //
            this.movieTitleLbl.AutoSize = true;
            this.movieTitleLbl.Location = new System.Drawing.Point(585, 55);
            this.movieTitleLbl.Name = "movieTitleLbl";
            this.movieTitleLbl.Size = new System.Drawing.Size(30, 13);
            this.movieTitleLbl.TabIndex = 2;
            this.movieTitleLbl.Text = "Title";
            //
            // titleTxtbox
            //
            this.titleTxtbox.Location = new System.Drawing.Point(588, 72);
            this.titleTxtbox.Name = "titleTxtbox";
            this.titleTxtbox.Size = new System.Drawing.Size(260, 20);
            this.titleTxtbox.TabIndex = 3;
            //
            // durationLbl
            //
            this.durationLbl.AutoSize = true;
            this.durationLbl.Location = new System.Drawing.Point(585, 104);
            this.durationLbl.Name = "durationLbl";
            this.durationLbl.Size = new System.Drawing.Size(95, 13);
            this.durationLbl.TabIndex = 4;
            this.durationLbl.Text = "Duration (minutes)";
            //
            // durationNum
            //
            this.durationNum.Location = new System.Drawing.Point(588, 121);
            this.durationNum.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.durationNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.durationNum.Name = "durationNum";
            this.durationNum.Size = new System.Drawing.Size(115, 20);
            this.durationNum.TabIndex = 5;
            this.durationNum.Value = new decimal(new int[] { 120, 0, 0, 0 });
            //
            // ageRatingLbl
            //
            this.ageRatingLbl.AutoSize = true;
            this.ageRatingLbl.Location = new System.Drawing.Point(720, 104);
            this.ageRatingLbl.Name = "ageRatingLbl";
            this.ageRatingLbl.Size = new System.Drawing.Size(60, 13);
            this.ageRatingLbl.TabIndex = 6;
            this.ageRatingLbl.Text = "Age rating";
            //
            // ageRatingCombo
            //
            this.ageRatingCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ageRatingCombo.FormattingEnabled = true;
            this.ageRatingCombo.Location = new System.Drawing.Point(723, 121);
            this.ageRatingCombo.Name = "ageRatingCombo";
            this.ageRatingCombo.Size = new System.Drawing.Size(125, 21);
            this.ageRatingCombo.TabIndex = 7;
            //
            // publishedCheck
            //
            this.publishedCheck.AutoSize = true;
            this.publishedCheck.Checked = true;
            this.publishedCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.publishedCheck.Location = new System.Drawing.Point(588, 154);
            this.publishedCheck.Name = "publishedCheck";
            this.publishedCheck.Size = new System.Drawing.Size(125, 17);
            this.publishedCheck.TabIndex = 8;
            this.publishedCheck.Text = "Published (visible)";
            this.publishedCheck.UseVisualStyleBackColor = true;
            //
            // genresLbl
            //
            this.genresLbl.AutoSize = true;
            this.genresLbl.Location = new System.Drawing.Point(585, 182);
            this.genresLbl.Name = "genresLbl";
            this.genresLbl.Size = new System.Drawing.Size(45, 13);
            this.genresLbl.TabIndex = 9;
            this.genresLbl.Text = "Genres";
            //
            // genresCheckedList
            //
            this.genresCheckedList.CheckOnClick = true;
            this.genresCheckedList.FormattingEnabled = true;
            this.genresCheckedList.Location = new System.Drawing.Point(588, 199);
            this.genresCheckedList.Name = "genresCheckedList";
            this.genresCheckedList.Size = new System.Drawing.Size(260, 124);
            this.genresCheckedList.TabIndex = 10;
            //
            // addMovieBtn
            //
            this.addMovieBtn.Location = new System.Drawing.Point(588, 336);
            this.addMovieBtn.Name = "addMovieBtn";
            this.addMovieBtn.Size = new System.Drawing.Size(125, 32);
            this.addMovieBtn.TabIndex = 11;
            this.addMovieBtn.Text = "Add movie";
            this.addMovieBtn.UseVisualStyleBackColor = true;
            this.addMovieBtn.Click += new System.EventHandler(this.addMovieBtn_Click);
            //
            // updateMovieBtn
            //
            this.updateMovieBtn.Location = new System.Drawing.Point(723, 336);
            this.updateMovieBtn.Name = "updateMovieBtn";
            this.updateMovieBtn.Size = new System.Drawing.Size(125, 32);
            this.updateMovieBtn.TabIndex = 12;
            this.updateMovieBtn.Text = "Update selected";
            this.updateMovieBtn.UseVisualStyleBackColor = true;
            this.updateMovieBtn.Click += new System.EventHandler(this.updateMovieBtn_Click);
            //
            // clearBtn
            //
            this.clearBtn.Location = new System.Drawing.Point(588, 374);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(260, 28);
            this.clearBtn.TabIndex = 13;
            this.clearBtn.Text = "Clear form";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            //
            // newGenreLbl
            //
            this.newGenreLbl.AutoSize = true;
            this.newGenreLbl.Location = new System.Drawing.Point(585, 415);
            this.newGenreLbl.Name = "newGenreLbl";
            this.newGenreLbl.Size = new System.Drawing.Size(65, 13);
            this.newGenreLbl.TabIndex = 14;
            this.newGenreLbl.Text = "New genre";
            //
            // newGenreTxtbox
            //
            this.newGenreTxtbox.Location = new System.Drawing.Point(588, 434);
            this.newGenreTxtbox.Name = "newGenreTxtbox";
            this.newGenreTxtbox.Size = new System.Drawing.Size(155, 20);
            this.newGenreTxtbox.TabIndex = 15;
            //
            // addGenreBtn
            //
            this.addGenreBtn.Location = new System.Drawing.Point(753, 431);
            this.addGenreBtn.Name = "addGenreBtn";
            this.addGenreBtn.Size = new System.Drawing.Size(95, 26);
            this.addGenreBtn.TabIndex = 16;
            this.addGenreBtn.Text = "Add genre";
            this.addGenreBtn.UseVisualStyleBackColor = true;
            this.addGenreBtn.Click += new System.EventHandler(this.addGenreBtn_Click);
            //
            // MoviesForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(874, 480);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.moviesGrid);
            this.Controls.Add(this.movieTitleLbl);
            this.Controls.Add(this.titleTxtbox);
            this.Controls.Add(this.durationLbl);
            this.Controls.Add(this.durationNum);
            this.Controls.Add(this.ageRatingLbl);
            this.Controls.Add(this.ageRatingCombo);
            this.Controls.Add(this.publishedCheck);
            this.Controls.Add(this.genresLbl);
            this.Controls.Add(this.genresCheckedList);
            this.Controls.Add(this.addMovieBtn);
            this.Controls.Add(this.updateMovieBtn);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.newGenreLbl);
            this.Controls.Add(this.newGenreTxtbox);
            this.Controls.Add(this.addGenreBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MoviesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage movies";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MoviesForm_FormClosed);
            this.Load += new System.EventHandler(this.MoviesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.moviesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.durationNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView moviesGrid;
        private System.Windows.Forms.Label movieTitleLbl;
        private System.Windows.Forms.TextBox titleTxtbox;
        private System.Windows.Forms.Label durationLbl;
        private System.Windows.Forms.NumericUpDown durationNum;
        private System.Windows.Forms.Label ageRatingLbl;
        private System.Windows.Forms.ComboBox ageRatingCombo;
        private System.Windows.Forms.CheckBox publishedCheck;
        private System.Windows.Forms.Label genresLbl;
        private System.Windows.Forms.CheckedListBox genresCheckedList;
        private System.Windows.Forms.Button addMovieBtn;
        private System.Windows.Forms.Button updateMovieBtn;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Label newGenreLbl;
        private System.Windows.Forms.TextBox newGenreTxtbox;
        private System.Windows.Forms.Button addGenreBtn;
    }
}
