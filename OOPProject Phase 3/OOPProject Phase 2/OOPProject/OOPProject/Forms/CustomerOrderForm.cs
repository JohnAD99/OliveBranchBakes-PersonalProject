using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOPProject.Models;
using OOPProject.Services;

namespace OOPProject.Forms
{
    // order screen, just ui, rules are in services and Cart
    public partial class CustomerOrderForm : Form
    {
        // null = guest
        private readonly Customer customer;

        private readonly Cart cart = new Cart();

        // stops events firing during setup
        private bool isLoading;

        public CustomerOrderForm(Customer signedInCustomer)
        {
            InitializeComponent();
            customer = signedInCustomer;

            isLoading = true;
            ApplyTheme();
            SetupPickupControls();
            LoadCategories();
            PrefillCustomerDetails();
            isLoading = false;

            RefreshMenu();
            RefreshTray();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblHeader.Font = BakeryTheme.HeaderFont;
            lblHeader.ForeColor = BakeryTheme.WarmBrown;

            pnlAllergyNotice.BackColor = BakeryTheme.LightBeige;
            lblAllergyWarning.Font = BakeryTheme.ButtonFont;
            lblAllergyWarning.ForeColor = BakeryTheme.DangerAlert;

            lblMenuTitle.Font = BakeryTheme.SubHeaderFont;
            lblMenuTitle.ForeColor = BakeryTheme.WarmBrown;
            lblCategory.ForeColor = BakeryTheme.WarmBrown;
            lblItemDetails.ForeColor = BakeryTheme.WarmBrown;

            lblTrayTitle.Font = BakeryTheme.SubHeaderFont;
            lblTrayTitle.ForeColor = BakeryTheme.WarmBrown;

            lblAllergyNotes.Font = BakeryTheme.BodyFont;
            lblAllergyNotes.ForeColor = BakeryTheme.DangerAlert;

            lblQuantity.Font = BakeryTheme.BodyFont;
            lblQuantity.ForeColor = BakeryTheme.WarmBrown;

            lblPickup.Font = BakeryTheme.BodyFont;
            lblPickup.ForeColor = BakeryTheme.WarmBrown;

            lblSubtotal.Font = BakeryTheme.SubHeaderFont;
            lblSubtotal.ForeColor = BakeryTheme.WarmBrown;

            StyleButton(btnAddToCart, BakeryTheme.OliveGreen, Color.White);
            StyleButton(btnProceed, BakeryTheme.OliveGreen, Color.White);
            StyleButton(btnBack, BakeryTheme.WarmBrown, Color.White);
            StyleButton(btnChangeQty, BakeryTheme.HoneyGold, BakeryTheme.WarmBrown);
            StyleButton(btnRemove, BakeryTheme.LightBeige, BakeryTheme.DangerAlert);
        }

        private static void StyleButton(Button button, Color back, Color fore)
        {
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = BakeryTheme.ButtonFont;
        }

        // setup

        // fill pickup times, default 2 days out skipping sunday
        private void SetupPickupControls()
        {
            // no past dates
            dtpPickupDate.MinDate = DateTime.Today;

            cboPickupTime.Items.Clear();
            for (int hour = VariantCard.FirstPickupHour; hour <= VariantCard.LastPickupHour; hour++)
            {
                cboPickupTime.Items.Add(DateTime.Today.AddHours(hour).ToString("h:mm tt"));
            }

            DateTime defaultDay = DateTime.Today.AddDays(2);
            while (defaultDay.DayOfWeek == VariantCard.ClosedDay)
            {
                defaultDay = defaultDay.AddDays(1);
            }
            dtpPickupDate.Value = defaultDay;

            // default 10am or first slot
            int tenAmIndex = 10 - VariantCard.FirstPickupHour;
            cboPickupTime.SelectedIndex = (tenAmIndex >= 0 && tenAmIndex < cboPickupTime.Items.Count) ? tenAmIndex : 0;
        }

        private void LoadCategories()
        {
            cboCategory.Items.Clear();
            foreach (string category in AppServices.Menu.GetCategories())
            {
                cboCategory.Items.Add(category);
            }
            cboCategory.SelectedIndex = 0;
        }

        // greet signed in customer, fill allergies
        private void PrefillCustomerDetails()
        {
            if (customer == null)
            {
                lblHeader.Text = "Olive Branch Bakes - What can we bake for you?";
                return;
            }

            lblHeader.Text = "Olive Branch Bakes - " + customer.GetGreeting();
            if (customer.HasKnownAllergies)
            {
                txtAllergyNotes.Text = customer.KnownAllergies;
                chkAllergyConfirmed.Checked = true;
            }
        }

        // refresh stuff

        // rebuild menu for category and date
        private void RefreshMenu()
        {
            string category = cboCategory.SelectedItem as string;
            List<BakeryItem> items = AppServices.Menu.GetVisibleItems(dtpPickupDate.Value.Date, category);

            lstMenu.BeginUpdate();
            lstMenu.Items.Clear();
            foreach (BakeryItem item in items)
            {
                lstMenu.Items.Add(item);
            }
            lstMenu.EndUpdate();

            lblItemDetails.Text = items.Count == 0
                ? "Nothing in this category for that day, try another category or date."
                : "Click an item to see what's in it.";
        }

        // redraw tray and total
        private void RefreshTray()
        {
            int previousSelection = lstTray.SelectedIndex;

            lstTray.BeginUpdate();
            lstTray.Items.Clear();
            foreach (OrderItem line in cart.Lines)
            {
                lstTray.Items.Add(line);
            }
            lstTray.EndUpdate();

            // keep same row selected
            if (previousSelection >= 0 && previousSelection < lstTray.Items.Count)
            {
                lstTray.SelectedIndex = previousSelection;
            }

            PriceBreakdown price = AppServices.Orders.PriceItems(cart.Lines);
            lblSubtotal.Text = $"Your Total So Far ({cart.TotalItemCount} items)\n" + price.ToDisplayText();

            UpdatePickupInfo();
        }

        // show how busy the day is and if the time works
        private void UpdatePickupInfo()
        {
            if (cboPickupTime.SelectedIndex < 0) return;

            DateTime pickup = GetRequestedPickup();
            int booked = AppServices.Orders.GetItemsBookedOn(pickup);
            ScheduleResult check = AppServices.Orders.CheckPickup(pickup, cart.TotalItemCount);

            if (check.IsAllowed)
            {
                lblPickupInfo.ForeColor = BakeryTheme.OliveGreen;
                lblPickupInfo.Text = $"Good news, that time works! ({booked} of {VariantCard.DailyItemCapacity} items " +
                                     $"are already booked for {pickup:dddd, MMM d}.)";
            }
            else
            {
                lblPickupInfo.ForeColor = BakeryTheme.DangerAlert;
                lblPickupInfo.Text = check.Message;
            }
        }

        // date + time into one
        private DateTime GetRequestedPickup()
        {
            int hour = VariantCard.FirstPickupHour + Math.Max(0, cboPickupTime.SelectedIndex);
            return dtpPickupDate.Value.Date.AddHours(hour);
        }

        // events

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            RefreshMenu();
        }

        // item details, red if nuts
        private void lstMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            BakeryItem item = lstMenu.SelectedItem as BakeryItem;
            if (item == null) return;

            lblItemDetails.Text = $"{item.Description}  Allergens: {item.AllergenNotice}";
            lblItemDetails.ForeColor = item.ContainsNuts ? BakeryTheme.DangerAlert : BakeryTheme.WarmBrown;
        }

        // put selected line qty in qty box
        private void lstTray_SelectedIndexChanged(object sender, EventArgs e)
        {
            OrderItem line = lstTray.SelectedItem as OrderItem;
            if (line == null) return;

            numQuantity.Value = Math.Min(numQuantity.Maximum, Math.Max(numQuantity.Minimum, line.Quantity));
        }

        // new date can knock seasonal stuff out so pull it from the tray
        private void dtpPickupDate_ValueChanged(object sender, EventArgs e)
        {
            if (isLoading) return;

            List<string> removed = cart.RemoveItemsUnavailableOn(dtpPickupDate.Value.Date);
            if (removed.Count > 0)
            {
                MessageBox.Show(
                    "Heads up, these seasonal treats aren't available on that day, so we took them out of your tray:\n\n" +
                    string.Join("\n", removed),
                    "Out of Season", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            RefreshMenu();
            RefreshTray();
        }

        private void cboPickupTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            UpdatePickupInfo();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            BakeryItem item = lstMenu.SelectedItem as BakeryItem;
            if (item == null)
            {
                MessageBox.Show("Pick something from the menu first, then click Add To Tray.", "Nothing Selected");
                return;
            }

            // double check nut items if theres allergy notes
            bool hasAllergyNotes = !string.IsNullOrWhiteSpace(txtAllergyNotes.Text) || chkAllergyConfirmed.Checked;
            if (item.ContainsNuts && hasAllergyNotes)
            {
                DialogResult answer = MessageBox.Show(
                    $"Just checking, {item.Name} has tree nuts in it and this order has allergy notes.\n\nDo you still want to add it?",
                    "Nut Allergy Check", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes) return;
            }

            cart.Add(item, (int)numQuantity.Value);

            // nut items flag it so tick the box
            if (item.ContainsNuts)
            {
                chkAllergyConfirmed.Checked = true;
            }

            RefreshTray();
        }

        private void btnChangeQty_Click(object sender, EventArgs e)
        {
            if (lstTray.SelectedIndex < 0)
            {
                MessageBox.Show("Click an item in your tray, set the new amount in the Qty box, then click Change Qty.", "Nothing Selected");
                return;
            }

            cart.ChangeQuantity(lstTray.SelectedIndex, (int)numQuantity.Value);
            RefreshTray();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstTray.SelectedIndex < 0)
            {
                MessageBox.Show("Click the item in your tray you'd like to remove.", "Nothing Selected");
                return;
            }

            cart.Remove(lstTray.SelectedIndex);
            RefreshTray();
        }

        // check pickup, build order, open summary, close if confirmed
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (cart.IsEmpty)
            {
                MessageBox.Show("Your tray is empty, add a treat or two first!", "Empty Tray");
                return;
            }

            DateTime pickup = GetRequestedPickup();
            ScheduleResult check = AppServices.Orders.CheckPickup(pickup, cart.TotalItemCount);
            if (!check.IsAllowed)
            {
                MessageBox.Show(check.Message, "Pickup Time Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Order draft = new Order
            {
                CustomerId = customer?.Id ?? 0,
                CustomerName = customer?.FullName,
                CustomerPhone = customer?.PhoneNumber,
                RequestedPickupTime = pickup,
                AllergyNotes = txtAllergyNotes.Text.Trim(),
                AllergyFlaggedByCustomer = chkAllergyConfirmed.Checked,

                // copy lines so tray edits dont change this
                Items = cart.Lines.Select(l => new OrderItem { Item = l.Item, Quantity = l.Quantity, UnitPrice = l.UnitPrice }).ToList()
            };

            using (OrderSummaryForm summary = new OrderSummaryForm(draft))
            {
                if (summary.ShowDialog(this) == DialogResult.OK)
                {
                    this.Close();
                }
                else
                {
                    // bookings might have changed meanwhile
                    UpdatePickupInfo();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
