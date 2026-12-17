using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using atACC.Common;
using LocalORM;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Entity;
using atACC.CommonMessages;
namespace Import
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// development change
        /// change 2
        /// </summary>
        [STAThread]
        static void Main(string[] sArgs)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                if (sArgs.Length > 0)
            {
                
                    using (SettingsDbEntities sdb = new SettingsDbEntities())
                    {
                        ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
                        GlobalFunctions.DbUserName = serverDetail.ServerUserName;
                        GlobalFunctions.DbPassword = serverDetail.ServerPassword;
                        GlobalFunctions.IsLocalDB = serverDetail.islocaldb ?? false;
                    }
                    GlobalFunctions.ServerName = sArgs[0];
                    GlobalFunctions.DatabaseName = sArgs[1];
                    GlobalFunctions.LoginLocationID = sArgs[2].ToInt32();
                    GlobalFunctions.CurrentFiscalPeriodID = sArgs[3].ToInt32();
                    GlobalFunctions.LoginUserID = sArgs[4].ToInt32();
                    GlobalFunctions.CompanyCurrencyID = sArgs[5].ToInt32();
                    GlobalFunctions.GenerateEntityConnection();
                    atACC.CommonMessages.MessageKeys.MsgApplicationName = "Import";
                


                Application.Run(new ImportView());
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
            }
        }
    }
}
