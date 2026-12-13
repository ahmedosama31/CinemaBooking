using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: create, edit and activate/deactivate pricing rules (all changes audited).
    public partial class PricingRulesForm : Form
    {
        Controller controllerObj;
        int selectedRuleId = 0;

        public PricingRulesForm()
        {
            InitializeComponent();
        }

        private void PricingRulesForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            dayTypeCombo.Items.AddRange(new object[] { "(Any)", "WEEKDAY", "WEEKEND" });
            dayTypeCombo.SelectedIndex = 0;

            formatCombo.Items.AddRange(new object[] { "(Any)", "2D", "3D", "IMAX" });
            formatCombo.SelectedIndex = 0;

            validFromPicker.Value = DateTime.Today;
            validToPicker.Value = DateTime.Today.AddMonths(3);
            timeFromPicker.Value = DateTime.Today.AddHours(18);
            timeToPicker.Value = DateTime.Today.AddHours(23);
            UpdateTimePickersEnabled();

            LoadRules();
        }

        private void LoadRules()
        {
            rulesGrid.DataSource = controllerObj.GetPricingRules();
            if (rulesGrid.Columns["RuleID"] != null)
                rulesGrid.Columns["RuleID"].Visible = false;
        }

        private void UpdateTimePickersEnabled()
        {
            timeFromPicker.Enabled = useTimeCheck.Checked;
            timeToPicker.Enabled = useTimeCheck.Checked;
        }

        private void useTimeCheck_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTimePickersEnabled();
        }

        private void rulesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (rulesGrid.CurrentRow == null || rulesGrid.CurrentRow.Cells["RuleID"].Value == null)
                return;
            if (rulesGrid.CurrentRow.Cells["RuleID"].Value == DBNull.Value)
                return;

            DataGridViewRow row = rulesGrid.CurrentRow;
            selectedRuleId = Convert.ToInt32(row.Cells["RuleID"].Value);
            nameTxtbox.Text = row.Cells["Name"].Value.ToString();
            validFromPicker.Value = Convert.ToDateTime(row.Cells["Valid From"].Value);
            validToPicker.Value = Convert.ToDateTime(row.Cells["Valid To"].Value);

            if (row.Cells["Time From"].Value == DBNull.Value || row.Cells["Time To"].Value == DBNull.Value)
            {
                useTimeCheck.Checked = false;
            }
            else
            {
                useTimeCheck.Checked = true;
                TimeSpan tf = (TimeSpan)row.Cells["Time From"].Value;
                TimeSpan tt = (TimeSpan)row.Cells["Time To"].Value;
                timeFromPicker.Value = DateTime.Today.Add(tf);
                timeToPicker.Value = DateTime.Today.Add(tt);
            }

            dayTypeCombo.SelectedItem = row.Cells["Day Type"].Value == DBNull.Value
                ? "(Any)"
                : row.Cells["Day Type"].Value.ToString();

            formatCombo.SelectedItem = row.Cells["Format"].Value == DBNull.Value
                ? "(Any)"
                : row.Cells["Format"].Value.ToString();

            adjustmentNum.Value = Convert.ToDecimal(row.Cells["Adjustment"].Value);
            activeCheck.Checked = Convert.ToBoolean(row.Cells["Active"].Value);
        }

        private bool ValidateRuleInputs(out TimeSpan? timeFrom, out TimeSpan? timeTo, out string dayType, out string format)
        {
            timeFrom = null;
            timeTo = null;
            dayType = dayTypeCombo.SelectedIndex <= 0 ? null : dayTypeCombo.SelectedItem.ToString();
            format = formatCombo.SelectedIndex <= 0 ? null : formatCombo.SelectedItem.ToString();

            if (nameTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a rule name.");
                return false;
            }
            if (validToPicker.Value.Date <= validFromPicker.Value.Date)
            {
                MessageBox.Show("Valid To date must be after Valid From date.");
                return false;
            }
            if (useTimeCheck.Checked)
            {
                timeFrom = timeFromPicker.Value.TimeOfDay;
                timeTo = timeToPicker.Value.TimeOfDay;
                if (timeTo <= timeFrom)
                {
                    MessageBox.Show("Time To must be after Time From (split overnight windows into two rules).");
                    return false;
                }
            }
            return true;
        }

        private void addRuleBtn_Click(object sender, EventArgs e)
        {
            TimeSpan? tf, tt;
            string dayType, format;
            if (!ValidateRuleInputs(out tf, out tt, out dayType, out format))
                return;

            int result = controllerObj.CreatePricingRule(
                nameTxtbox.Text,
                validFromPicker.Value,
                validToPicker.Value,
                tf,
                tt,
                dayType,
                format,
                adjustmentNum.Value,
                CurrentUser.AccountID);

            if (result > 0)
            {
                MessageBox.Show("Pricing rule created.");
                LoadRules();
                ClearFields();
            }
        }

        private void updateRuleBtn_Click(object sender, EventArgs e)
        {
            if (selectedRuleId <= 0)
            {
                MessageBox.Show("Please select a pricing rule to update.");
                return;
            }

            TimeSpan? tf, tt;
            string dayType, format;
            if (!ValidateRuleInputs(out tf, out tt, out dayType, out format))
                return;

            int result = controllerObj.UpdatePricingRule(
                selectedRuleId,
                nameTxtbox.Text,
                validFromPicker.Value,
                validToPicker.Value,
                tf,
                tt,
                dayType,
                format,
                adjustmentNum.Value,
                activeCheck.Checked,
                CurrentUser.AccountID);

            if (result > 0)
            {
                MessageBox.Show("Pricing rule updated.");
                LoadRules();
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedRuleId = 0;
            nameTxtbox.Text = "";
            validFromPicker.Value = DateTime.Today;
            validToPicker.Value = DateTime.Today.AddMonths(3);
            useTimeCheck.Checked = false;
            dayTypeCombo.SelectedIndex = 0;
            formatCombo.SelectedIndex = 0;
            adjustmentNum.Value = 0;
            activeCheck.Checked = true;
        }

        private void PricingRulesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
