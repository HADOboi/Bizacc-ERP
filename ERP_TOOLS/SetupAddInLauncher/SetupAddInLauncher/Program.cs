using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SetupAddInLauncher
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] sArgs)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Setup(sArgs[0], sArgs[1]));
        }
    }
}
