using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPProject.Forms
{
    // start screen, hides when another opens, comes back after
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;
            this.StartPosition = FormStartPosition.CenterScreen;

            // center title and subtitle
            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;
            lblTitle.Top = 45;
            lblTitle.Left = (this.ClientSize.Width - lblTitle.Width) / 2;

            lblSubtitle.Font = BakeryTheme.SubHeaderFont;
            lblSubtitle.ForeColor = BakeryTheme.WarmBrown;
            lblSubtitle.Top = 95;
            lblSubtitle.Left = (this.ClientSize.Width - lblSubtitle.Width) / 2;

            btnStartOrder.BackColor = BakeryTheme.OliveGreen;
            btnStartOrder.ForeColor = Color.White;
            btnStartOrder.Font = BakeryTheme.ButtonFont;

            btnCustomerAccount.BackColor = BakeryTheme.WarmBrown;
            btnCustomerAccount.ForeColor = Color.White;
            btnCustomerAccount.Font = BakeryTheme.ButtonFont;

            btnProjectInfo.BackColor = BakeryTheme.LightBeige;
            btnProjectInfo.ForeColor = BakeryTheme.WarmBrown;
            btnProjectInfo.Font = BakeryTheme.ButtonFont;

            btnAdminPortal.BackColor = BakeryTheme.HoneyGold;
            btnAdminPortal.ForeColor = BakeryTheme.WarmBrown;
            btnAdminPortal.Font = BakeryTheme.ButtonFont;
        }

        // guest order, no account
        private void btnStartOrder_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerOrderForm orderForm = new CustomerOrderForm(null);
            orderForm.FormClosed += (s, args) => this.Show();
            orderForm.Show();
        }

        private void btnCustomerAccount_Click(object sender, EventArgs e)
        {
            this.Hide();
            AccountForm accountForm = new AccountForm();
            accountForm.FormClosed += (s, args) =>
            {
                // stay hidden if account went to ordering
                if (Application.OpenForms["CustomerOrderForm"] == null)
                {
                    this.Show();
                }
            };
            accountForm.Show();
        }

        private void btnAdminPortal_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminLoginForm adminLogin = new AdminLoginForm();
            adminLogin.FormClosed += (s, args) => this.Show();
            adminLogin.Show();
        }

        private void btnProjectInfo_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 infoForm = new Form1();
            infoForm.FormClosed += (s, args) => this.Show();
            infoForm.Show();
        }
    }
}
