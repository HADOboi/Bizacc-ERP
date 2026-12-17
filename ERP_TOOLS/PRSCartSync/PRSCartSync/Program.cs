using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.Common;
namespace PRSCartSync
{
    static class Program
    {
        private static Mutex mutex = null;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] sArgs)
        {
            if (sArgs.Length == 0)
            {
                const string appName = "PRSCartSync";
                bool createdNew;

                mutex = new Mutex(true, appName, out createdNew);

                if (!createdNew)
                {
                    MessageBox.Show(" is already running! Exiting the application.");
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
            }
            FireHelper.OpenDatabaseConnection();
            FireHelper.initCompanyDetails();
            FireHelper.LoadHashes();
            if (sArgs.Length == 0 && FireHelper.ValidateUI())
            {
                FireHelper.StartSync();
            }
            FireHelper.sArgs = sArgs;
            if (sArgs.Length == 0)
            {
                Application.Run(new PRSCartMain());
            }
            else
            {
                Task.Run(async () =>
                {
                    await FireHelper.StartSingleUpdate();

                }).GetAwaiter().GetResult();

            }
        }
    }
}
