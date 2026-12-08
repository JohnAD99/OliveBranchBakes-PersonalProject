using System;
using System.Drawing;
using System.Windows.Forms;
using OOPProject.Forms;
using OOPProject.Models;

namespace OOPProject
{
    //Project info screen
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Did this for easier updating later on rather than in having to go into label properties for everything.
            this.Text = "Olive Branch Bakes - Project Information";
            this.BackColor = BakeryTheme.Cream;

            lblProjectName.Text = "Project: Olive Branch Bakes";
            lblStudentName.Text = "Developer: John Darden";
            lblPhase.Text = "Current Phase: Phase 3 (D) - newly completed ordering system";
            lblClassInfo.Text = "Class: Object-Oriented Programming";

            // Date is read from PC clock rather than typed
            lblDate.Text = "Date: " + DateTime.Today.ToString("MMMM d, yyyy");

            // extablishing max size for auto size for better UI
            lblDescription.MaximumSize = new Size(this.ClientSize.Width - 30, 0);
            lblDescription.Text =
                "Description: An ordering system for a bakery. Customers can browse the menu by category " +
                "(seasonal items appear only in season), build a tray, choose a time to pick up, and flag allergies." +
                "\n\nBusiness rules (Variant Card): " + VariantCard.Describe();

            foreach (Control control in this.Controls)
            {
                control.Font = BakeryTheme.BodyFont;
                control.ForeColor = BakeryTheme.WarmBrown;
            }
            lblProjectName.Font = BakeryTheme.SubHeaderFont;
        }
    }
}
