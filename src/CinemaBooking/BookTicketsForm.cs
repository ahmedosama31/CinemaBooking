using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Customer: find a movie (by title and genre), pick a screening, choose seats on the seat map,
    // optionally check a promo code, then hold the seats for 10 minutes and pay.
    public partial class BookTicketsForm : Form
    {
        Controller controllerObj;
        int selectedMovieId = 0;
        int selectedScreeningId = 0;
        DataTable seats;
        string rulesText = "";        // the matching pricing rules of the chosen screening, e.g. "3D glasses +20.00"
        decimal promoPercent = 0;     // discount of the checked promo code, 0 = none
        int heldBookingId = 0;        // the booking on hold now, 0 = none
        int secondsLeft = 0;

        public BookTicketsForm()
        {
            InitializeComponent();
        }

        private void BookTicketsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            // Genre list with "All genres" (ID 0) at the top
            DataTable genres = controllerObj.GetAllGenres();
            if (genres == null)
            {
                genres = new DataTable();
                genres.Columns.Add("GenreID", typeof(int));
                genres.Columns.Add("Name", typeof(string));
            }
            DataRow all = genres.NewRow();
            all["GenreID"] = 0;
            all["Name"] = "All genres";
            genres.Rows.InsertAt(all, 0);
            genreCombo.DisplayMember = "Name";
            genreCombo.ValueMember = "GenreID";
            genreCombo.DataSource = genres;

            LoadMovies();
        }

        private void LoadMovies()
        {
            moviesGrid.DataSource = controllerObj.SearchMovies(titleTxtbox.Text.Trim(), (int)genreCombo.SelectedValue);
            if (moviesGrid.Columns["MovieID"] != null)
                moviesGrid.Columns["MovieID"].Visible = false;
            if (moviesGrid.DataSource == null)
            {
                selectedMovieId = 0;
                LoadScreenings();
            }
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            LoadMovies();
            if (moviesGrid.DataSource == null)
                MessageBox.Show("No movies found.");
        }

        private void moviesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (moviesGrid.CurrentRow == null || moviesGrid.CurrentRow.Cells["MovieID"].Value == null)
                return;
            selectedMovieId = Convert.ToInt32(moviesGrid.CurrentRow.Cells["MovieID"].Value);
            LoadScreenings();
        }

        private void LoadScreenings()
        {
            screeningsGrid.DataSource = selectedMovieId > 0 ? controllerObj.GetMovieScreenings(selectedMovieId) : null;
            if (screeningsGrid.Columns["ScreeningID"] != null)
                screeningsGrid.Columns["ScreeningID"].Visible = false;
            if (screeningsGrid.DataSource == null)
            {
                selectedScreeningId = 0;
                seats = null;
                seatMap.LoadSeats(null);
                UpdateChosenLabel();
            }
        }

        private void screeningsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (screeningsGrid.CurrentRow == null || screeningsGrid.CurrentRow.Cells["ScreeningID"].Value == null)
                return;
            selectedScreeningId = Convert.ToInt32(screeningsGrid.CurrentRow.Cells["ScreeningID"].Value);

            rulesText = "";
            DataTable rules = controllerObj.GetScreeningRules(selectedScreeningId);
            if (rules != null)
            {
                foreach (DataRow r in rules.Rows)
                {
                    decimal amount = Convert.ToDecimal(r["AdjustmentAmount"]);
                    rulesText += (rulesText == "" ? "" : ", ") + r["RuleName"] + " " + (amount >= 0 ? "+" : "") + amount;
                }
            }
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

        // The price breakdown of the chosen seats, for example:
        //   Chosen seats: A1 140.00, D6 190.00
        //   Seat price = base price 120.00 + seat surcharge (Standard 0.00, Premium 50.00) + pricing rules (3D glasses +20.00)
        // and in totalLabel:  Subtotal 330.00 EGP   Promo 10% -33.00 EGP   Total 297.00 EGP
        private void UpdateChosenLabel()
        {
            if (seats == null || seatMap.SelectedSeatIds.Count == 0)
            {
                chosenLabel.Text = "Chosen seats: none";
                totalLabel.Text = "";
                return;
            }

            string seatsText = "";
            string surchargesText = "";
            string basePrice = "";
            decimal subtotal = 0;
            foreach (DataRow r in seats.Rows)
            {
                if (seatMap.SelectedSeatIds.Contains(Convert.ToInt32(r["SeatID"])))
                {
                    seatsText += (seatsText == "" ? "" : ", ") + r["RowLabel"] + r["SeatNumber"] + " " + r["SeatPrice"];
                    subtotal += Convert.ToDecimal(r["SeatPrice"]);
                    basePrice = r["BasePrice"].ToString();

                    // each seat category once, e.g. "Standard 0.00"
                    string category = r["CategoryName"] + " " + r["Surcharge"];
                    if (!surchargesText.Contains(category))
                        surchargesText += (surchargesText == "" ? "" : ", ") + category;
                }
            }

            chosenLabel.Text = "Chosen seats: " + seatsText + "\n" +
                               "Seat price = base price " + basePrice + " + seat surcharge (" + surchargesText + ")" +
                               " + pricing rules (" + (rulesText == "" ? "none" : rulesText) + ")";

            decimal discount = Math.Round(subtotal * promoPercent / 100, 2);
            totalLabel.Text = "Subtotal " + subtotal + " EGP";
            if (discount > 0)
                totalLabel.Text += "   Promo " + promoPercent.ToString("0.##") + "% -" + discount + " EGP";
            totalLabel.Text += "   Total " + (subtotal - discount) + " EGP";
        }

        // A changed code has not been checked yet, so stop showing the old discount
        private void promoTxtbox_TextChanged(object sender, EventArgs e)
        {
            promoPercent = 0;
            UpdateChosenLabel();
        }

        private void checkPromoBtn_Click(object sender, EventArgs e)
        {
            promoPercent = 0;
            if (promoTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a promo code.");
            }
            else
            {
                decimal percent = controllerObj.GetPromoDiscount(promoTxtbox.Text);
                if (percent < 0)
                    MessageBox.Show("This promo code is not valid, has expired, or has no uses left.");
                else
                {
                    promoPercent = percent;
                    MessageBox.Show("Promo code accepted: " + percent.ToString("0.##") + "% off.");
                }
            }
            UpdateChosenLabel();
        }

        private void holdBtn_Click(object sender, EventArgs e)
        {
            if (heldBookingId > 0)
            {
                MessageBox.Show("You already have booking number " + heldBookingId + " on hold. Pay for it, or wait for the hold to end.");
                return;
            }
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
            if (promoTxtbox.Text.Trim() != "" && controllerObj.GetPromoDiscount(promoTxtbox.Text) < 0)
            {
                MessageBox.Show("This promo code is not valid, has expired, or has no uses left. Change it or clear it.");
                return;
            }

            int bookingId = controllerObj.HoldSeats(selectedScreeningId, seatMap.SelectedSeatIds, CurrentUser.AccountID,
                null, null, null, promoTxtbox.Text);

            if (bookingId > 0)
            {
                heldBookingId = bookingId;
                secondsLeft = controllerObj.GetHoldSecondsLeft(bookingId);
                payBtn.Enabled = true;
                ShowTimeLeft();
                holdTimer.Start();
                MessageBox.Show("Your seats are held as booking number " + bookingId + ". Please pay within 10 minutes.");
            }

            // Show the seat map again: your seats are now orange, or someone else's if the hold failed
            LoadSeatMap();
        }

        private void holdTimer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            if (secondsLeft > 0)
            {
                ShowTimeLeft();
                return;
            }

            holdTimer.Stop();
            controllerObj.ReleaseExpiredHolds();
            heldBookingId = 0;
            payBtn.Enabled = false;
            holdLabel.Text = "";
            MessageBox.Show("Your 10 minutes are over. The seats were released.");
            if (selectedScreeningId > 0)
                LoadSeatMap();
        }

        private void ShowTimeLeft()
        {
            holdLabel.Text = "Booking " + heldBookingId + " held: " + (secondsLeft / 60) + ":" + (secondsLeft % 60).ToString("00") + " left";
        }

        private void payBtn_Click(object sender, EventArgs e)
        {
            // The payment form has its own timer, so stop this one while it is open
            holdTimer.Stop();
            PaymentForm form = new PaymentForm(heldBookingId);
            form.ShowDialog();

            if (form.PaymentSucceeded)
            {
                // Paid: the seats are now sold, and the customer can book again
                heldBookingId = 0;
                payBtn.Enabled = false;
                holdLabel.Text = "";
                promoTxtbox.Text = "";
                LoadSeatMap();
                return;
            }

            // Not paid yet: carry on counting down from the time the hold really has left
            secondsLeft = controllerObj.GetHoldSecondsLeft(heldBookingId);
            if (secondsLeft > 0)
            {
                ShowTimeLeft();
                holdTimer.Start();
            }
            else
            {
                heldBookingId = 0;
                payBtn.Enabled = false;
                holdLabel.Text = "";
                LoadSeatMap();
            }
        }

        private void BookTicketsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            holdTimer.Stop();
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
