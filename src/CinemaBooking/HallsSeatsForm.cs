using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: create auditoriums, manage seat categories and surcharges (audited),
    // add seats, and mark seats damaged or repaired.
    public partial class HallsSeatsForm : Form
    {
        Controller controllerObj;
        int selectedCategoryId = 0;

        public HallsSeatsForm()
        {
            InitializeComponent();
        }

        private void HallsSeatsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            LoadAuditoriums();
            LoadCategories();
        }

        private void LoadAuditoriums()
        {
            DataTable dt = controllerObj.GetAuditoriums();
            hallCombo.DataSource = null;
            if (dt == null) return;

            hallCombo.DisplayMember = "Name";
            hallCombo.ValueMember = "AuditoriumID";
            hallCombo.DataSource = dt;
        }

        private void LoadCategories()
        {
            DataTable dt = controllerObj.GetSeatCategories();
            categoriesGrid.DataSource = dt;
            if (categoriesGrid.Columns["CategoryID"] != null)
                categoriesGrid.Columns["CategoryID"].Visible = false;

            seatCategoryCombo.DataSource = null;
            if (dt != null)
            {
                seatCategoryCombo.DisplayMember = "Name";
                seatCategoryCombo.ValueMember = "CategoryID";
                seatCategoryCombo.DataSource = dt.Copy();
            }
        }

        private void LoadSeats()
        {
            if (hallCombo.SelectedValue == null || !(hallCombo.SelectedValue is int))
                return;

            int auditoriumId = (int)hallCombo.SelectedValue;
            seatsGrid.DataSource = controllerObj.GetSeatsByAuditorium(auditoriumId);
            if (seatsGrid.Columns["SeatID"] != null)
                seatsGrid.Columns["SeatID"].Visible = false;
            if (seatsGrid.Columns["CategoryID"] != null)
                seatsGrid.Columns["CategoryID"].Visible = false;
        }

        private void hallCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSeats();
        }

        private void addHallBtn_Click(object sender, EventArgs e)
        {
            if (newHallTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a hall name.");
                return;
            }

            int result = controllerObj.AddAuditorium(newHallTxtbox.Text);
            if (result > 0)
            {
                newHallTxtbox.Text = "";
                LoadAuditoriums();
                MessageBox.Show("Auditorium added.");
            }
        }

        private void categoriesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (categoriesGrid.CurrentRow == null || categoriesGrid.CurrentRow.Cells["CategoryID"].Value == null)
                return;
            if (categoriesGrid.CurrentRow.Cells["CategoryID"].Value == DBNull.Value)
                return;

            selectedCategoryId = Convert.ToInt32(categoriesGrid.CurrentRow.Cells["CategoryID"].Value);
            catNameTxtbox.Text = categoriesGrid.CurrentRow.Cells["Name"].Value.ToString();
            surchargeNum.Value = Convert.ToDecimal(categoriesGrid.CurrentRow.Cells["Surcharge"].Value);
        }

        private void addCatBtn_Click(object sender, EventArgs e)
        {
            if (catNameTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            int result = controllerObj.AddSeatCategory(catNameTxtbox.Text, surchargeNum.Value);
            if (result > 0)
            {
                catNameTxtbox.Text = "";
                surchargeNum.Value = 0;
                LoadCategories();
                MessageBox.Show("Seat category added.");
            }
        }

        private void updateCatBtn_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId <= 0)
            {
                MessageBox.Show("Please select a seat category to update.");
                return;
            }
            if (catNameTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            int result = controllerObj.UpdateSeatCategory(
                selectedCategoryId,
                catNameTxtbox.Text,
                surchargeNum.Value,
                CurrentUser.AccountID);

            if (result > 0)
            {
                LoadCategories();
                LoadSeats();
                MessageBox.Show("Seat category updated.");
            }
        }

        private void addSeatsBtn_Click(object sender, EventArgs e)
        {
            if (hallCombo.SelectedValue == null || !(hallCombo.SelectedValue is int))
            {
                MessageBox.Show("Please select an auditorium.");
                return;
            }
            if (seatCategoryCombo.SelectedValue == null || !(seatCategoryCombo.SelectedValue is int))
            {
                MessageBox.Show("Please select a seat category.");
                return;
            }
            if (rowLabelTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a row label (e.g. A).");
                return;
            }
            if (toSeatNum.Value < fromSeatNum.Value)
            {
                MessageBox.Show("'To' seat number must be greater than or equal to 'From' seat number.");
                return;
            }

            int auditoriumId = (int)hallCombo.SelectedValue;
            int categoryId = (int)seatCategoryCombo.SelectedValue;
            string rowLabel = rowLabelTxtbox.Text.Trim().ToUpper();
            int from = (int)fromSeatNum.Value;
            int to = (int)toSeatNum.Value;

            int added = 0;
            for (int num = from; num <= to; num++)
            {
                int res = controllerObj.AddSeat(auditoriumId, categoryId, rowLabel, num);
                if (res > 0)
                    added++;
            }

            if (added > 0)
            {
                LoadSeats();
                MessageBox.Show(added + " seat(s) added.");
            }
        }

        private void toggleUsableBtn_Click(object sender, EventArgs e)
        {
            if (seatsGrid.CurrentRow == null || seatsGrid.CurrentRow.Cells["SeatID"].Value == null)
            {
                MessageBox.Show("Please select a seat.");
                return;
            }

            int seatId = Convert.ToInt32(seatsGrid.CurrentRow.Cells["SeatID"].Value);
            bool currentUsable = Convert.ToBoolean(seatsGrid.CurrentRow.Cells["Usable"].Value);
            bool newUsable = !currentUsable;

            int result = controllerObj.SetSeatUsability(seatId, newUsable);
            if (result > 0)
            {
                LoadSeats();
                MessageBox.Show(newUsable
                    ? "Seat marked repaired (future blocked slots freed)."
                    : "Seat marked damaged (future available slots blocked).");
            }
        }

        private void HallsSeatsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
