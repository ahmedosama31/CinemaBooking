using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Clerk: find a screening, choose seats on the seat map, and hold them for a registered customer or a walk-in.
    // The clerk then takes the payment for the held booking.
    public partial class CounterSaleForm : Form
    {
        Controller controllerObj;
        int selectedScreeningId = 0;
        decimal selectedBasePrice = 0;
        DataTable seats;
        int heldBookingId = 0;

        public CounterSaleForm()
        {
            InitializeComponent();
        }

        private void CounterSaleForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            registeredRadio.Checked = true;
            UpdateCustomerInputs();
            LoadScreenings();
        }

        private void LoadScreenings()
        {
            screeningsGrid.DataSource = controllerObj.GetUpcomingScreenings(searchTxtbox.Text.Trim());
            if (screeningsGrid.Columns["ScreeningID"] != null)
                screeningsGrid.Columns["ScreeningID"].Visible = false;
            if (screeningsGrid.DataSource == null)
            {
                selectedScreeningId = 0;
                seatMap.LoadSeats(null);
                UpdateChosenLabel();
            }
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            LoadScreenings();
            if (screeningsGrid.DataSource == null)
                MessageBox.Show("No upcoming screenings found.");
        }

        // Show the seats of the screening the clerk clicked on
        private void screeningsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (screeningsGrid.CurrentRow == null || screeningsGrid.CurrentRow.Cells["ScreeningID"].Value == null)
                return;

            selectedScreeningId = Convert.ToInt32(screeningsGrid.CurrentRow.Cells["ScreeningID"].Value);
            selectedBasePrice = Convert.ToDecimal(screeningsGrid.CurrentRow.Cells["Base Price"].Value);
            LoadSeatMap();
        }

        private void LoadSeatMap()
        {
            seats = controllerObj.GetSeatMap(selectedScreeningId);
            seatMap.LoadSeats(seats);
            UpdateChosenLabel();
        }

        private void seatMap_SelectionChanged(object sender, EventArgs e)
        {
            UpdateChosenLabel();
        }

        // Shows the chosen seats and a price quote (base price + seat surcharge).
        // Time, day and format rules and the promo discount are added when the booking is paid.
        private void UpdateChosenLabel()
        {
            if (seats == null || seatMap.SelectedSeatIds.Count == 0)
            {
                chosenLabel.Text = "Chosen seats: none";
                return;
            }

            string names = "";
            decimal total = 0;
            foreach (DataRow r in seats.Rows)
            {
                if (seatMap.SelectedSeatIds.Contains(Convert.ToInt32(r["SeatID"])))
                {
                    names += r["RowLabel"].ToString() + r["SeatNumber"] + " ";
                    total += selectedBasePrice + Convert.ToDecimal(r["Surcharge"]);
                }
            }
            chosenLabel.Text = "Chosen seats: " + names + "   Price before pricing rules and promo: " + total + " EGP";
        }

        private void registeredRadio_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCustomerInputs();
        }

        private void UpdateCustomerInputs()
        {
            bool registered = registeredRadio.Checked;
            customerSearchTxtbox.Enabled = registered;
            customerSearchBtn.Enabled = registered;
            customerCombo.Enabled = registered;
            walkInNameTxtbox.Enabled = !registered;
            walkInPhoneTxtbox.Enabled = !registered;
        }

        private void customerSearchBtn_Click(object sender, EventArgs e)
        {
            if (customerSearchTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the customer's name, phone or email.");
                return;
            }

            DataTable dt = controllerObj.SearchCustomers(customerSearchTxtbox.Text.Trim());
            customerCombo.DataSource = null;
            if (dt == null)
            {
                MessageBox.Show("No customers found.");
                return;
            }
            customerCombo.DisplayMember = "DisplayName";
            customerCombo.ValueMember = "AccountID";
            customerCombo.DataSource = dt;
        }

        private void holdBtn_Click(object sender, EventArgs e)
        {
            if (selectedScreeningId <= 0)
            {
                MessageBox.Show("Please choose a screening.");
                return;
            }
            if (seatMap.SelectedSeatIds.Count == 0)
            {
                MessageBox.Show("Please choose at least one seat.");
                return;
            }

            int? customerId = null;
            string walkInName = null;
            string walkInPhone = null;

            if (registeredRadio.Checked)
            {
                if (customerCombo.SelectedValue == null || !(customerCombo.SelectedValue is int))
                {
                    MessageBox.Show("Please find and choose the customer.");
                    return;
                }
                customerId = (int)customerCombo.SelectedValue;
            }
            else
            {
                if (walkInNameTxtbox.Text.Trim() == "" || walkInPhoneTxtbox.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter the walk-in customer's name and phone.");
                    return;
                }
                walkInName = walkInNameTxtbox.Text.Trim();
                walkInPhone = walkInPhoneTxtbox.Text.Trim();
            }

            int bookingId = controllerObj.HoldSeats(selectedScreeningId, seatMap.SelectedSeatIds, customerId,
                CurrentUser.AccountID, walkInName, walkInPhone, promoTxtbox.Text);

            if (bookingId > 0)
            {
                heldBookingId = bookingId;
                paymentBtn.Enabled = true;
                MessageBox.Show("Booking number " + bookingId + " is held for 10 minutes. Take the payment now.");
            }

            // Show the seat map again: the held seats are now orange, or someone else's seats if the hold failed
            LoadSeatMap();
        }

        private void paymentBtn_Click(object sender, EventArgs e)
        {
            PaymentForm form = new PaymentForm(heldBookingId);
            form.ShowDialog();

            // Paid: the booking is done, and its seats are now sold
            if (form.PaymentSucceeded)
            {
                heldBookingId = 0;
                paymentBtn.Enabled = false;
                LoadSeatMap();
            }
        }

        private void CounterSaleForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
