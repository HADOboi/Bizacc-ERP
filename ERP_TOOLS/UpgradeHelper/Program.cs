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
namespace atACC.Tools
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
            try
            {
                if (sArgs.Length > 3)
                    UpgradeHelper.sOEMFileName = sArgs[3];

                GlobalFunctions._oemData = UpgradeHelper.ReadOEMData();
                if (GlobalFunctions._oemData == null)
                {
                    MessageBox.Show("Sensitive file missing!" + ", Cannot read file");
                    return;
                }
                atACC.CommonMessages.MessageKeys.MsgApplicationName = GlobalFunctions._oemData.ProductName;
            }
            catch (Exception ex)
            {
                atMessageBox.Show("Upgrade Failed. " + ex.Message);
                ExceptionManager.Publish(ex);
            }
            if (sArgs.Length > 0)
            {
				try
				{
					using(SettingsDbEntities sdb = new SettingsDbEntities())
					{
						ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
						GlobalFunctions.DbUserName = serverDetail.ServerUserName;
						GlobalFunctions.DbPassword = serverDetail.ServerPassword;
                        GlobalFunctions.IsLocalDB = serverDetail.islocaldb ?? false;
					}
                    if (GlobalFunctions.IsLocalDB)
                    {
                        GlobalFunctions.ServerName = "(LocalDb)\\MSSQLLocalDB";
                        GlobalFunctions.DatabaseName = "Database";
                        string sStartPath = Application.StartupPath.Last() == '\\' ? Application.StartupPath : Application.StartupPath + "\\";
                        GlobalFunctions.sWindowsAuthenticationConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + sStartPath + "Data\\ERPDb.mdf;Integrated Security=True";
                        GlobalFunctions.sSqlAuthenticationConnectionString = GlobalFunctions.sWindowsAuthenticationConnectionString;
                    }
                    else
                    {

                        GlobalFunctions.ServerName = sArgs[0];
                        GlobalFunctions.DatabaseName = sArgs[1];
                        GlobalFunctions.sWindowsAuthenticationConnectionString = "Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + GlobalFunctions.DatabaseName + ";";
                        GlobalFunctions.sSqlAuthenticationConnectionString = @"Server=" + GlobalFunctions.ServerName + ";Integrated Security=False;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword + ";database=" + GlobalFunctions.DatabaseName + ";";
                    }
                    UpgradeCommon.windowsAuthenticationMode = sArgs[2].ToBool();
                    

                    Application.Run(new UpgradeDb());
				}
				catch(Exception ex)
				{
                    if (ex.Message.Contains("The specified store provider cannot be found in the configuration"))
                        atMessageBox.Show("SQL Server Compact Edition not installed, Upgrade Failed.");
                    else
					    atMessageBox.Show("Upgrade Failed. " + ex.Message + "\n" + ex.StackTrace);
					ExceptionManager.Publish(ex);
				}
            }
        }  
    }
}
