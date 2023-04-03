using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essentium3D.AgitoHMI
{
    static class Program
    {
        // JJF -- Eventually, we should have a UI that allows product selection even if it's hard coded/unconfigurable for production. 
        private static bool _run240Hmi = true;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AgitoTestFormHse240() as Form);
        }
    }
}
