using System;
using System.Drawing;
using System.Windows.Forms;
using OOPProject.Models;
using OOPProject.Services;

namespace OOPProject.Forms
{
    // owner login
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;

            lblUsername.Font = BakeryTheme.BodyFont;
            lblUsername.ForeColor = BakeryTheme.WarmBrown;

            lblPassword.Font = BakeryTheme.BodyFont;
            lblPassword.ForeColor = BakeryTheme.WarmBrown;

            btnLogin.BackColor = BakeryTheme.OliveGreen;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = BakeryTheme.ButtonFont;

            btnCancel.BackColor = BakeryTheme.WarmBrown;
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = BakeryTheme.ButtonFont;

            // hide password
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your username and password.", "Sign In");
                return;
            }

            Administrator admin;
            string message;
            if (!AppServices.Customers.TrySignInAdmin(txtUsername.Text, txtPassword.Text, out admin, out message))
            {
                MessageBox.Show(message, "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // hide while console is open, close with it
            this.Hide();
            AdminConsoleForm console = new AdminConsoleForm(admin);
            console.FormClosed += (s, args) => this.Close();
            console.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
