using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOPProject.Models;
using OOPProject.Services;

namespace OOPProject.Forms
{
    // admin screen, orders allergy filter status cancel tests
    public partial class AdminConsoleForm : Form
    {
        private readonly Administrator admin;

        // whats showing, same order as list rows
        private List<Order> displayedOrders = new List<Order>();

        private bool showingAllergyOnly;
        private bool showingTestResults;

        public AdminConsoleForm(Administrator signedInAdmin)
        {
            InitializeComponent();
            admin = signedInAdmin;
            ApplyTheme();
            LoadQueue();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;

            lblSubtitle.Font = BakeryTheme.BodyFont;
            lblSubtitle.ForeColor = BakeryTheme.WarmBrown;
            lblSubtitle.Text = $"Hi {admin.FullName}, here's everything on the schedule. Allergy orders are marked.";

            lblQueue.Font = BakeryTheme.SubHeaderFont;
            lblQueue.ForeColor = BakeryTheme.WarmBrown;

            StyleButton(btnMarkReady, BakeryTheme.OliveGreen, Color.White);
            StyleButton(btnAllergyFilter, BakeryTheme.DangerAlert, Color.White);
            StyleButton(btnResetQueue, BakeryTheme.HoneyGold, BakeryTheme.WarmBrown);
            StyleButton(btnCancelOrder, BakeryTheme.LightBeige, BakeryTheme.DangerAlert);
            StyleButton(btnRunTests, BakeryTheme.LightBeige, BakeryTheme.WarmBrown);
            StyleButton(btnLogout, BakeryTheme.WarmBrown, Color.White);
        }

        private static void StyleButton(Button button, Color back, Color fore)
        {
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = BakeryTheme.ButtonFont;
        }

        // reload list, keep selection
        private void LoadQueue()
        {
            int? selectedId = GetSelectedOrder()?.OrderId;

            showingTestResults = false;
            displayedOrders = showingAllergyOnly
                ? AppServices.Orders.GetAllergyReviewOrders()
                : AppServices.Orders.GetAllOrders();

            lstActiveOrders.BeginUpdate();
            lstActiveOrders.Items.Clear();
            foreach (Order order in displayedOrders)
            {
                lstActiveOrders.Items.Add(order.GetQueueLine());
            }
            lstActiveOrders.EndUpdate();

            int flagged = displayedOrders.Count(o => o.NeedsAllergyReview);
            lblQueue.Text = showingAllergyOnly
                ? $"Orders to check for allergies ({displayedOrders.Count}):"
                : $"All orders ({displayedOrders.Count}, {flagged} need an allergy check):";

            if (selectedId.HasValue)
            {
                int index = displayedOrders.FindIndex(o => o.OrderId == selectedId.Value);
                if (index >= 0) lstActiveOrders.SelectedIndex = index;
            }
        }

        // selected order or null
        private Order GetSelectedOrder()
        {
            if (showingTestResults) return null;

            int index = lstActiveOrders.SelectedIndex;
            if (index < 0 || index >= displayedOrders.Count) return null;
            return displayedOrders[index];
        }

        private void btnMarkReady_Click(object sender, EventArgs e)
        {
            Order order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Click an order in the list first.", "Nothing Selected");
                return;
            }

            string message;
            AppServices.Orders.TryAdvanceStatus(order.OrderId, out message);
            LoadQueue();
            MessageBox.Show(message, "Status Updated");
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            Order order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Click an order in the list first.", "Nothing Selected");
                return;
            }

            // cant undo a cancel so ask first
            DialogResult answer = MessageBox.Show($"Are you sure you want to cancel order #{order.OrderId} for {order.CustomerName}?",
                "Cancel Order?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            AppServices.Orders.UpdateOrderStatus(order.OrderId, OrderStatus.Cancelled);
            LoadQueue();
        }

        private void btnAllergyFilter_Click(object sender, EventArgs e)
        {
            showingAllergyOnly = true;
            LoadQueue();
        }

        private void btnResetQueue_Click(object sender, EventArgs e)
        {
            showingAllergyOnly = false;
            LoadQueue();
        }

        // run tests, show pass/fail
        private void btnRunTests_Click(object sender, EventArgs e)
        {
            TestTableRunner runner = new TestTableRunner(AppServices.Pricing, AppServices.Scheduling);
            List<TestRow> results = runner.RunAll();

            showingTestResults = true;
            lstActiveOrders.BeginUpdate();
            lstActiveOrders.Items.Clear();
            foreach (TestRow row in results)
            {
                lstActiveOrders.Items.Add(row.ToString());
            }
            lstActiveOrders.EndUpdate();

            int passed = results.Count(r => r.Passed);
            lblQueue.Text = $"Test results: {passed} of {results.Count} passed (Show All Orders to go back)";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
