using System;
using System.Drawing;
using System.Windows.Forms;
using OOPProject.Models;
using OOPProject.Services;

namespace OOPProject.Forms
{
    // new customers fill it all in, returning just phone + password
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;

            lblName.Font = BakeryTheme.BodyFont;
            lblName.ForeColor = BakeryTheme.WarmBrown;

            lblPhone.Font = BakeryTheme.BodyFont;
            lblPhone.ForeColor = BakeryTheme.WarmBrown;

            lblEmail.Font = BakeryTheme.BodyFont;
            lblEmail.ForeColor = BakeryTheme.WarmBrown;

            lblPassword.Font = BakeryTheme.BodyFont;
            lblPassword.ForeColor = BakeryTheme.WarmBrown;

            lblAllergies.Font = BakeryTheme.BodyFont;
            lblAllergies.ForeColor = BakeryTheme.DangerAlert;

            btnSaveProfile.BackColor = BakeryTheme.OliveGreen;
            btnSaveProfile.ForeColor = Color.White;
            btnSaveProfile.Font = BakeryTheme.ButtonFont;

            btnSignIn.BackColor = BakeryTheme.HoneyGold;
            btnSignIn.ForeColor = BakeryTheme.WarmBrown;
            btnSignIn.Font = BakeryTheme.ButtonFont;

            btnCancel.BackColor = BakeryTheme.WarmBrown;
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = BakeryTheme.ButtonFont;
        }

        // create account, checks are in CustomerService
        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            Customer customer;
            string message;

            bool created = AppServices.Customers.TryRegister(
                txtName.Text, txtPhone.Text, txtEmail.Text, txtAllergies.Text, txtPassword.Text,
                out customer, out message);

            if (!created)
            {
                MessageBox.Show(message, "Almost There", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(message, "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OpenOrderForm(customer);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("To sign in, just enter the phone number and password you signed up with.", "Sign In");
                return;
            }

            Customer customer;
            string message;
            if (!AppServices.Customers.TrySignIn(txtPhone.Text, txtPassword.Text, out customer, out message))
            {
                MessageBox.Show(message, "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // save new allergy notes if they typed some
            if (!string.IsNullOrWhiteSpace(txtAllergies.Text) && txtAllergies.Text.Trim() != customer.KnownAllergies)
            {
                AppServices.Customers.UpdateAllergies(customer, txtAllergies.Text);
                message += "\nWe've updated your allergy notes too.";
            }

            MessageBox.Show(message, "Signed In");
            OpenOrderForm(customer);
        }

        // open order screen, welcome comes back after
        private void OpenOrderForm(Customer customer)
        {
            CustomerOrderForm orderForm = new CustomerOrderForm(customer);
            orderForm.FormClosed += (s, args) =>
            {
                Form welcome = Application.OpenForms["WelcomeForm"];
                if (welcome != null) welcome.Show();
            };
            orderForm.Show();

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
