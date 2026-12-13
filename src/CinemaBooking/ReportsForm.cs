using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CinemaBooking
{
    // Admin: pick a report and a date range, see it in the grid and as a chart.
    public partial class ReportsForm : Form
    {
        Controller controllerObj;

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            reportCombo.Items.Add("Sales per day / week");          // statistical
            reportCombo.Items.Add("Occupancy per screening");       // statistical
            reportCombo.Items.Add("Sales and refunds per movie");   // detailed
            reportCombo.Items.Add("Sales and refunds per genre");   // detailed
            reportCombo.Items.Add("Promo code usage");              // detailed
            reportCombo.Items.Add("Clerk activity");                // detailed
            reportCombo.Items.Add("Manager dashboard");             // managerial
            reportCombo.SelectedIndex = 0;
            groupingCombo.SelectedIndex = 0;

            // Default range: the last 30 days
            fromPicker.Value = DateTime.Today.AddDays(-30);
            toPicker.Value = DateTime.Today;
        }

        // "Per day / week" only matters for the first report
        private void reportCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            groupingCombo.Enabled = (reportCombo.SelectedIndex == 0);
        }

        private void showBtn_Click(object sender, EventArgs e)
        {
            DateTime from = fromPicker.Value.Date;
            DateTime to = toPicker.Value.Date;
            if (to < from)
            {
                MessageBox.Show("The To date must be on or after the From date.");
                return;
            }

            DataTable dt = null;
            string basis = "";      // which date each report counts by
            string xColumn = null, yColumn = null;
            SeriesChartType chartType = SeriesChartType.Column;

            switch (reportCombo.SelectedIndex)
            {
                case 0:
                    dt = controllerObj.ReportSalesByPeriod(from, to, groupingCombo.SelectedIndex == 1);
                    basis = "Sales are counted on the payment date, refunds on the refund date.";
                    xColumn = "Period Start"; yColumn = "Net";
                    break;
                case 1:
                    dt = controllerObj.ReportOccupancy(from, to);
                    basis = "Screenings that start between the dates. Occupancy = sold seats / usable (not blocked) seats.";
                    xColumn = "Movie"; yColumn = "Occupancy %";
                    break;
                case 2:
                    dt = controllerObj.ReportSalesByMovie(from, to);
                    basis = "Sales are counted on the payment date, refunds on the refund date.";
                    xColumn = "Movie"; yColumn = "Net"; chartType = SeriesChartType.Bar;
                    break;
                case 3:
                    dt = controllerObj.ReportSalesByGenre(from, to);
                    basis = "Sales on the payment date, refunds on the refund date. A movie with two genres counts in both.";
                    xColumn = "Genre"; yColumn = "Net"; chartType = SeriesChartType.Bar;
                    break;
                case 4:
                    dt = controllerObj.ReportPromotionUsage(from, to);
                    basis = "Total uses = every paid booking with the code. The period columns use the payment date.";
                    xColumn = "Code"; yColumn = "Total Uses";
                    break;
                case 5:
                    dt = controllerObj.ReportClerkActivity(from, to);
                    basis = "Sales and payments by payment date, tickets checked by the time they were used.";
                    xColumn = "Clerk"; yColumn = "Money Collected";
                    break;
                case 6:
                    dt = controllerObj.ReportDashboard(from, to);   // a list of measures, no chart
                    basis = "Money by payment and refund date, occupancy of screenings that start between the dates.";
                    break;
            }

            basisLabel.Text = "From " + from.ToShortDateString() + " to " + to.ToShortDateString() + " (both included). " + basis;
            reportGrid.DataSource = dt;
            if (reportGrid.Columns["ScreeningID"] != null)
                reportGrid.Columns["ScreeningID"].Visible = false;

            DrawChart(dt, xColumn, yColumn, chartType);

            if (dt == null)
                MessageBox.Show("No data for this report in these dates.");
        }

        // One series: a bar for every row, labelled by xColumn, sized by yColumn
        private void DrawChart(DataTable dt, string xColumn, string yColumn, SeriesChartType chartType)
        {
            reportChart.Series.Clear();
            reportChart.Titles.Clear();
            if (dt == null || xColumn == null)
                return;

            reportChart.Titles.Add(yColumn + " by " + xColumn);
            Series series = new Series(yColumn);
            series.ChartType = chartType;
            series.IsValueShownAsLabel = true;
            foreach (DataRow r in dt.Rows)
            {
                string x = r[xColumn].ToString();
                if (r[xColumn] is DateTime)
                    x = ((DateTime)r[xColumn]).ToShortDateString();
                // Occupancy has a bar per screening, so add its start time: "Inception (15/12 18:00)"
                if (dt.Columns.Contains("Starts At"))
                    x += " (" + ((DateTime)r["Starts At"]).ToString("dd/MM HH:mm") + ")";
                double y = r[yColumn] == DBNull.Value ? 0 : Convert.ToDouble(r[yColumn]);
                series.Points.AddXY(x, y);
            }
            reportChart.Series.Add(series);

            // A label under every bar (slanted on column charts, so long labels fit)
            reportChart.ChartAreas[0].AxisX.Interval = 1;
            if (chartType == SeriesChartType.Column)
                reportChart.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            else
                reportChart.ChartAreas[0].AxisX.LabelStyle.Angle = 0;
        }

        private void ReportsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
