using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCB_Bank
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            DateTime.Now.Date.ToShortDateString();
            DateTime dateTime = Convert.ToDateTime("07/07/2094");
            if (DateTime.Now.Date <= dateTime)
            {

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
            else
            {
                MessageBox.Show("License Expired...", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
        }
    }
}

