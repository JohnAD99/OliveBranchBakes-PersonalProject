using System;
using System.Windows.Forms;
using OOPProject.Forms;
using OOPProject.Services;

namespace OOPProject
{
    internal static class Program
    {
        // start
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Pre-load stuff, if can't be read or written, display useful error message rather than vague.
            try
            {
                AppServices.Initialize();
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Olive Branch Bakes could not open the data folder:\n" + AppServices.DataFolder +
                                "\n\n" + ex.Message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new WelcomeForm());
        }
    }
}
