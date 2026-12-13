using System;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Admin: create, edit and deactivate promo codes and inspect confirmed usage counts (audited).
    public partial class PromotionsForm : Form
    {
        Controller controllerObj;
        int selectedPromoId = 0;

        public PromotionsForm()
        {
            InitializeComponent();
        }

        private void PromotionsForm_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            validFromPicker.Value = DateTime.Today;
            validToPicker.Value = DateTime.Today.AddMonths(1);
            LoadPromotions();
        }

        private void LoadPromotions()
        {
            promosGrid.DataSource = controllerObj.GetPromotionsWithUsage();
            if (promosGrid.Columns["PromotionID"] != null)
                promosGrid.Columns["PromotionID"].Visible = false;
        }

        private void promosGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (promosGrid.CurrentRow == null || promosGrid.CurrentRow.Cells["PromotionID"].Value == null)
                return;
            if (promosGrid.CurrentRow.Cells["PromotionID"].Value == DBNull.Value)
                return;

            DataGridViewRow row = promosGrid.CurrentRow;
            selectedPromoId = Convert.ToInt32(row.Cells["PromotionID"].Value);
            codeTxtbox.Text = row.Cells["Code"].Value.ToString();
            codeTxtbox.Enabled = false;
            occasionTxtbox.Text = row.Cells["Occasion"].Value.ToString();
            discountNum.Value = Convert.ToDecimal(row.Cells["Discount %"].Value);
            validFromPicker.Value = Convert.ToDateTime(row.Cells["Valid From"].Value);
            validToPicker.Value = Convert.ToDateTime(row.Cells["Valid To"].Value);
            limitNum.Value = Convert.ToDecimal(row.Cells["Limit"].Value);
            activeCheck.Checked = Convert.ToBoolean(row.Cells["Active"].Value);
            usedValueLbl.Text = "Paid uses: " + row.Cells["Used"].Value + " / " + row.Cells["Limit"].Value;
        }

        private bool ValidatePromoInputs(bool isCreate)
        {
            if (isCreate && codeTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a promo code.");
                return false;
            }
            if (occasionTxtbox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter an occasion/description.");
                return false;
            }
            if (discountNum.Value <= 0 || discountNum.Value > 100)
            {
                MessageBox.Show("Discount percent must be between 0.01 and 100.");
                return false;
            }
            if (validToPicker.Value.Date < validFromPicker.Value.Date)
            {
                MessageBox.Show("Valid To cannot be before Valid From.");
                return false;
            }
            if (limitNum.Value <= 0)
            {
                MessageBox.Show("Usage limit must be greater than 0.");
                return false;
            }
            return true;
        }

        private void addPromoBtn_Click(object sender, EventArgs e)
        {
            if (!ValidatePromoInputs(true))
                return;

            int result = controllerObj.CreatePromotion(
                codeTxtbox.Text,
                occasionTxtbox.Text,
                discountNum.Value,
                validFromPicker.Value,
                validToPicker.Value,
                (int)limitNum.Value,
                CurrentUser.AccountID);

            if (result > 0)
            {
                MessageBox.Show("Promotion created.");
                LoadPromotions();
                ClearFields();
            }
        }

        private void updatePromoBtn_Click(object sender, EventArgs e)
        {
            if (selectedPromoId <= 0)
            {
                MessageBox.Show("Please select a promotion to update.");
                return;
            }
            if (!ValidatePromoInputs(false))
                return;

            int result = controllerObj.UpdatePromotion(
                selectedPromoId,
                occasionTxtbox.Text,
                discountNum.Value,
                validFromPicker.Value,
                validToPicker.Value,
                (int)limitNum.Value,
                activeCheck.Checked,
                CurrentUser.AccountID);

            if (result > 0)
            {
                MessageBox.Show("Promotion updated.");
                LoadPromotions();
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedPromoId = 0;
            codeTxtbox.Text = "";
            codeTxtbox.Enabled = true;
            occasionTxtbox.Text = "";
            discountNum.Value = 10;
            validFromPicker.Value = DateTime.Today;
            validToPicker.Value = DateTime.Today.AddMonths(1);
            limitNum.Value = 100;
            activeCheck.Checked = true;
            usedValueLbl.Text = "Paid uses: —";
        }

        private void PromotionsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (controllerObj != null)
                controllerObj.TerminateConnection();
        }
    }
}
