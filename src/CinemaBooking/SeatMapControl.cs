using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Reusable seat map: one button per seat, colored by its status. Click a free seat to choose it, click again to undo.
    // Used by the counter sale and the customer booking forms.
    //
    // How to use it in a form:
    //     seatMap.LoadSeats(controllerObj.GetSeatMap(screeningId));
    //     List<int> chosen = seatMap.SelectedSeatIds;
    // and handle the SelectionChanged event to update the price shown.
    public class SeatMapControl : UserControl
    {
        List<int> selectedSeatIds = new List<int>();
        ToolTip seatToolTip = new ToolTip();

        // Fires every time a seat is chosen or un-chosen
        public event EventHandler SelectionChanged;

        public SeatMapControl()
        {
            AutoScroll = true;
            BorderStyle = BorderStyle.FixedSingle;
        }

        // The SeatIDs the user has chosen
        public List<int> SelectedSeatIds
        {
            get { return selectedSeatIds; }
        }

        // Draws the seats. The table needs the columns SeatID, RowLabel, SeatNumber, CategoryName, Surcharge and Status
        // (Controller.GetSeatMap returns exactly that).
        public void LoadSeats(DataTable seats)
        {
            Controls.Clear();
            selectedSeatIds.Clear();
            if (seats == null)
                return;

            // Every row label gets its own line, in the order they come
            List<string> rows = new List<string>();
            foreach (DataRow r in seats.Rows)
            {
                string row = r["RowLabel"].ToString();
                if (!rows.Contains(row))
                    rows.Add(row);
            }

            foreach (DataRow r in seats.Rows)
            {
                string row = r["RowLabel"].ToString();
                int number = Convert.ToInt32(r["SeatNumber"]);
                string status = r["Status"].ToString();

                Button seatButton = new Button();
                seatButton.Text = row + number;
                seatButton.Size = new Size(44, 30);
                seatButton.Location = new Point(10 + (number - 1) * 48, 10 + rows.IndexOf(row) * 34);
                seatButton.FlatStyle = FlatStyle.Flat;
                seatButton.BackColor = ColorOfStatus(status);
                seatButton.Enabled = (status == "AVAILABLE");
                seatButton.Tag = Convert.ToInt32(r["SeatID"]);
                seatButton.Click += seatButton_Click;
                seatToolTip.SetToolTip(seatButton, r["CategoryName"] + ", surcharge " + r["Surcharge"]);
                Controls.Add(seatButton);
            }
        }

        private void seatButton_Click(object sender, EventArgs e)
        {
            Button seatButton = (Button)sender;
            int seatId = (int)seatButton.Tag;

            if (selectedSeatIds.Contains(seatId))
            {
                selectedSeatIds.Remove(seatId);
                seatButton.BackColor = ColorOfStatus("AVAILABLE");
            }
            else
            {
                selectedSeatIds.Add(seatId);
                seatButton.BackColor = Color.Gold;
            }

            if (SelectionChanged != null)
                SelectionChanged(this, EventArgs.Empty);
        }

        // Green = free, orange = held, red = sold, gray = blocked (chosen seats are gold)
        private Color ColorOfStatus(string status)
        {
            if (status == "AVAILABLE") return Color.LightGreen;
            if (status == "HELD") return Color.Orange;
            if (status == "CONFIRMED") return Color.IndianRed;
            return Color.DarkGray;
        }
    }
}
