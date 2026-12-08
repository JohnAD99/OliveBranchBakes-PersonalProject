using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOPProject.Models;
using OOPProject.Services;

namespace OOPProject.Forms
{
    // final check, OK = placed, Cancel = back to edit
    public partial class OrderSummaryForm : Form
    {
        private readonly Order draft;

        public OrderSummaryForm(Order draftOrder)
        {
            InitializeComponent();
            draft = draftOrder;
            ApplyTheme();
            ShowOrder();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;

            lblItemsHeading.Font = BakeryTheme.SubHeaderFont;
            lblItemsHeading.ForeColor = BakeryTheme.WarmBrown;

            pnlAllergyAlert.BackColor = BakeryTheme.LightBeige;
            lblAllergyAlertText.Font = BakeryTheme.ButtonFont;
            lblAllergyAlertText.ForeColor = BakeryTheme.DangerAlert;

            lblPickupNotice.Font = BakeryTheme.BodyFont;
            lblPickupNotice.ForeColor = BakeryTheme.WarmBrown;

            lblFinalTotal.Font = BakeryTheme.SubHeaderFont;
            lblFinalTotal.ForeColor = BakeryTheme.WarmBrown;

            lblGuestName.Font = BakeryTheme.BodyFont;
            lblGuestName.ForeColor = BakeryTheme.WarmBrown;
            lblGuestPhone.Font = BakeryTheme.BodyFont;
            lblGuestPhone.ForeColor = BakeryTheme.WarmBrown;

            btnBackToEdit.BackColor = BakeryTheme.WarmBrown;
            btnBackToEdit.ForeColor = Color.White;
            btnBackToEdit.Font = BakeryTheme.ButtonFont;

            btnConfirmOrder.BackColor = BakeryTheme.OliveGreen;
            btnConfirmOrder.ForeColor = Color.White;
            btnConfirmOrder.Font = BakeryTheme.ButtonFont;
        }

        // fill screen from the order
        private void ShowOrder()
        {
            lstOrderReview.Items.Clear();
            foreach (OrderItem line in draft.Items)
            {
                lstOrderReview.Items.Add(line);
            }

            ShowAllergyStatus();

            lblPickupNotice.Text = $"Pickup: {draft.RequestedPickupTime:dddd, MMMM d 'at' h:mm tt} at the Olive Branch kitchen";

            // same pricing as saved order
            PriceBreakdown price = AppServices.Orders.PriceItems(draft.Items);
            lblFinalTotal.Text = price.ToDisplayText().Replace("Total:", "Total Due at Pickup:");

            // only guests fill in name/phone
            bool isGuest = draft.IsGuestOrder;
            lblGuestName.Visible = isGuest;
            txtGuestName.Visible = isGuest;
            lblGuestPhone.Visible = isGuest;
            txtGuestPhone.Visible = isGuest;
        }

        // say why its flagged
        private void ShowAllergyStatus()
        {
            if (!draft.NeedsAllergyReview)
            {
                lblAllergyAlertText.ForeColor = BakeryTheme.OliveGreen;
                lblAllergyAlertText.Text = "No allergies noted. If anyone eating this has a food allergy, " +
                                           "please go back and let us know so our baker can be careful.";
                return;
            }

            List<string> reasons = new List<string>();
            if (draft.ContainsNutItems) reasons.Add("it has tree nuts");
            if (!string.IsNullOrWhiteSpace(draft.AllergyNotes)) reasons.Add($"you noted: \"{draft.AllergyNotes}\"");
            if (draft.AllergyFlaggedByCustomer && reasons.Count == 0) reasons.Add("you asked us to");

            lblAllergyAlertText.ForeColor = BakeryTheme.DangerAlert;
            lblAllergyAlertText.Text = "Our baker will double-check this order for allergens (" +
                                       string.Join("; ", reasons) + ").";
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            // guests need name and phone
            if (draft.IsGuestOrder)
            {
                if (string.IsNullOrWhiteSpace(txtGuestName.Text))
                {
                    MessageBox.Show("What name should we put on the order?", "Name Needed");
                    txtGuestName.Focus();
                    return;
                }
                if (!CustomerService.IsValidPhone(txtGuestPhone.Text))
                {
                    MessageBox.Show("Could you add a 10-digit phone number, like 205-555-0101? That way we can reach you about your order.", "Phone Needed");
                    txtGuestPhone.Focus();
                    return;
                }

                draft.CustomerName = txtGuestName.Text.Trim();
                draft.CustomerPhone = CustomerService.NormalizePhone(txtGuestPhone.Text);
            }

            string message;
            if (!AppServices.Orders.TryPlaceOrder(draft, out message))
            {
                // day probably filled up
                MessageBox.Show(message + "\n\nPlease go back and pick another pickup time.",
                    "Order Not Placed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string allergyLine = draft.NeedsAllergyReview
                ? "\n\nOur baker will double-check your order for allergens before baking."
                : "";

            MessageBox.Show(
                $"Thanks so much, {draft.CustomerName}! Your order (#{draft.OrderId}) is in.\n\n" +
                $"Total due at pickup: {draft.TotalAmount:C}\n{message}{allergyLine}",
                "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // close and tell order screen it worked
            this.DialogResult = DialogResult.OK;
        }

        private void btnBackToEdit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
