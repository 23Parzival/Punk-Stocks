using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punk_Stocks
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Services.DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Services.LanguageManager.Get("Login_SeedError") + "\n" + ex.Message, Services.LanguageManager.Get("Error_Title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Forms.LoginForm());
        }
    }
}
