using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: add, edit, publish/withdraw movies, manage genres, and assign genres to movies.
    public partial class MoviesForm : Form
    {
        Controller controllerObj;
        int selectedMovieId = 0;

        public MoviesForm()
        {
            InitializeComponent();
        }

        private void MoviesForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            ageRatingCombo.Items.AddRange(new object[] { "ALL", "12+", "16+", "18+" });
            ageRatingCombo.SelectedIndex = 0;
            LoadGenres();
            LoadMovies();
        }

        private void LoadGenres()
        {
            genresCheckedList.Items.Clear();
            DataTable dt = controllerObj.GetAllGenres();
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                genresCheckedList.Items.Add(new GenreItem(
                    Convert.ToInt32(row["GenreID"]),
                    row["Name"].ToString()));
            }
        }

        private void LoadMovies()
        {
            moviesGrid.DataSource = controllerObj.GetAllMovies();
            if (moviesGrid.Columns["MovieID"] != null)
                moviesGrid.Columns["MovieID"].Visible = false;
        }

        private void moviesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (moviesGrid.CurrentRow == null || moviesGrid.CurrentRow.Cells["MovieID"].Value == null)
                return;
            if (moviesGrid.CurrentRow.Cells["MovieID"].Value == DBNull.Value)
                return;

            selectedMovieId = Convert.ToInt32(moviesGrid.CurrentRow.Cells["MovieID"].Value);
            titleTxtbox.Text = moviesGrid.CurrentRow.Cells["Title"].Value.ToString();
            durationNum.Value = Convert.ToDecimal(moviesGrid.CurrentRow.Cells["Duration (min)"].Value);
            ageRatingCombo.SelectedItem = moviesGrid.CurrentRow.Cells["Age Rating"].Value.ToString();
            publishedCheck.Checked = Convert.ToBoolean(moviesGrid.CurrentRow.Cells["Published"].Value);

            for (int i = 0; i < genresCheckedList.Items.Count; i++)
                genresCheckedList.SetItemChecked(i, false);

            DataTable movieGenres = controllerObj.GetMovieGenreIds(selectedMovieId);
            if (movieGenres != null)
            {
                HashSet<int> ids = new HashSet<int>();
                foreach (DataRow r in movieGenres.Rows)
                    ids.Add(Convert.ToInt32(r["GenreID"]));

                for (int i = 0; i < genresCheckedList.Items.Count; i++)
                {
                    GenreItem item = (GenreItem)genresCheckedList.Items[i];
                    if (ids.Contains(item.GenreID))
                        genresCheckedList.SetItemChecked(i, true);
                }
            }
        }

        private List<int> GetSelectedGenreIds()
        {
            List<int> ids = new List<int>();
            foreach (object obj in genresCheckedList.CheckedItems)
                ids.Add(((GenreItem)obj).GenreID);
            return ids;
        }

        private bool ValidateMovieInputs(out List<int> genreIds)
        {
            genreIds = GetSelectedGenreIds();
            if (titleTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a movie title.");
                return false;
            }
            if (durationNum.Value <= 0)
            {
                MessageBox.Show("Duration must be greater than 0 minutes.");
                return false;
            }
            if (ageRatingCombo.SelectedItem == null)
            {
                MessageBox.Show("Please select an age rating.");
                return false;
            }
            if (genreIds.Count == 0)
            {
                MessageBox.Show("Please select at least one genre.");
                return false;
            }
            return true;
        }

        private void addMovieBtn_Click(object sender, EventArgs e)
        {
            List<int> genreIds;
            if (!ValidateMovieInputs(out genreIds))
                return;

            int newId = controllerObj.AddMovie(
                titleTxtbox.Text,
                (int)durationNum.Value,
                ageRatingCombo.SelectedItem.ToString(),
                publishedCheck.Checked,
                genreIds);

            if (newId > 0)
            {
                MessageBox.Show("Movie added.");
                LoadMovies();
                ClearFields();
            }
        }

        private void updateMovieBtn_Click(object sender, EventArgs e)
        {
            if (selectedMovieId <= 0)
            {
                MessageBox.Show("Please select a movie to update.");
                return;
            }

            List<int> genreIds;
            if (!ValidateMovieInputs(out genreIds))
                return;

            int result = controllerObj.UpdateMovie(
                selectedMovieId,
                titleTxtbox.Text,
                (int)durationNum.Value,
                ageRatingCombo.SelectedItem.ToString(),
                publishedCheck.Checked,
                genreIds);

            if (result > 0)
            {
                MessageBox.Show("Movie updated.");
                LoadMovies();
            }
        }

        private void addGenreBtn_Click(object sender, EventArgs e)
        {
            if (newGenreTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a genre name.");
                return;
            }

            int result = controllerObj.AddGenre(newGenreTxtbox.Text);
            if (result > 0)
            {
                newGenreTxtbox.Text = "";
                LoadGenres();
                MessageBox.Show("Genre added.");
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedMovieId = 0;
            titleTxtbox.Text = "";
            durationNum.Value = 120;
            ageRatingCombo.SelectedIndex = 0;
            publishedCheck.Checked = true;
            for (int i = 0; i < genresCheckedList.Items.Count; i++)
                genresCheckedList.SetItemChecked(i, false);
        }

        private void MoviesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }

        private class GenreItem
        {
            public int GenreID { get; private set; }
            public string Name { get; private set; }

            public GenreItem(int genreId, string name)
            {
                GenreID = genreId;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}
