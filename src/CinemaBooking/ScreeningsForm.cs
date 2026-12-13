using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: schedule new screenings (with overlap check and seat allocation) and update base prices (audited).
    public partial class ScreeningsForm : Form
    {
        Controller controllerObj;
        int selectedScreeningId = 0;

        public ScreeningsForm()
        {
            InitializeComponent();
        }

        private void ScreeningsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            formatCombo.Items.AddRange(new object[] { "2D", "3D", "IMAX" });
            formatCombo.SelectedIndex = 0;

            startDatePicker.Value = DateTime.Today.AddDays(1);
            startTimePicker.Value = DateTime.Today.AddHours(18);

            LoadMoviesAndHalls();
            LoadScreenings();
        }

        private void LoadMoviesAndHalls()
        {
            DataTable movies = controllerObj.GetPublishedMovies();
            movieCombo.DataSource = null;
            if (movies != null)
            {
                movieCombo.DisplayMember = "Title";
                movieCombo.ValueMember = "MovieID";
                movieCombo.DataSource = movies;
            }

            DataTable halls = controllerObj.GetAuditoriums();
            hallCombo.DataSource = null;
            if (halls != null)
            {
                hallCombo.DisplayMember = "Name";
                hallCombo.ValueMember = "AuditoriumID";
                hallCombo.DataSource = halls;
            }
        }

        private void LoadScreenings()
        {
            screeningsGrid.DataSource = controllerObj.GetAllScreenings();
            if (screeningsGrid.Columns["ScreeningID"] != null)
                screeningsGrid.Columns["ScreeningID"].Visible = false;
        }

        private void screeningsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (screeningsGrid.CurrentRow == null || screeningsGrid.CurrentRow.Cells["ScreeningID"].Value == null)
                return;
            if (screeningsGrid.CurrentRow.Cells["ScreeningID"].Value == DBNull.Value)
                return;

            selectedScreeningId = Convert.ToInt32(screeningsGrid.CurrentRow.Cells["ScreeningID"].Value);
            string movie = screeningsGrid.CurrentRow.Cells["Movie"].Value.ToString();
            string hall = screeningsGrid.CurrentRow.Cells["Hall"].Value.ToString();
            string starts = screeningsGrid.CurrentRow.Cells["Starts At"].Value.ToString();
            selectedInfoLabel.Text = movie + " — " + hall + " (" + starts + ")";
            editBasePriceNum.Value = Convert.ToDecimal(screeningsGrid.CurrentRow.Cells["Base Price"].Value);
        }

        private void scheduleBtn_Click(object sender, EventArgs e)
        {
            if (movieCombo.SelectedValue == null || !(movieCombo.SelectedValue is int))
            {
                MessageBox.Show("Please select a published movie.");
                return;
            }
            if (hallCombo.SelectedValue == null || !(hallCombo.SelectedValue is int))
            {
                MessageBox.Show("Please select an auditorium.");
                return;
            }
            if (formatCombo.SelectedItem == null)
            {
                MessageBox.Show("Please select a format.");
                return;
            }

            DateTime startsAt = startDatePicker.Value.Date.Add(startTimePicker.Value.TimeOfDay);
            if (startsAt <= DateTime.Now)
            {
                MessageBox.Show("Screening start time must be in the future.");
                return;
            }

            int result = controllerObj.CreateScreening(
                (int)movieCombo.SelectedValue,
                (int)hallCombo.SelectedValue,
                startsAt,
                formatCombo.SelectedItem.ToString(),
                basePriceNum.Value);

            if (result > 0)
            {
                MessageBox.Show("Screening scheduled and seats created.");
                LoadScreenings();
            }
        }

        private void updatePriceBtn_Click(object sender, EventArgs e)
        {
            if (selectedScreeningId <= 0)
            {
                MessageBox.Show("Please select a screening.");
                return;
            }

            int result = controllerObj.UpdateScreeningBasePrice(
                selectedScreeningId,
                editBasePriceNum.Value,
                CurrentUser.AccountID);

            if (result > 0)
            {
                MessageBox.Show("Base price updated.");
                LoadScreenings();
            }
        }

        private void ScreeningsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
