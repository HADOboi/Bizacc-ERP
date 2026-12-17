using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.Common;
using LocalORM;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Entity;
using System.Windows.Forms;
namespace atACC.AutoBackupProcess
{
    class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] sArgs)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (sArgs.Length > 0)
            {
                using (SettingsDbEntities sdb = new SettingsDbEntities())
                {
                    ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
                    GlobalFunctions.DbUserName = serverDetail.ServerUserName;
                    GlobalFunctions.DbPassword = serverDetail.ServerPassword;
                }
                GlobalFunctions.ServerName = sArgs[0];

                if (sArgs.Length == 1)
                {
                    Common.IsBackupAllCompanies = true;
                }
                else
                {
                    GlobalFunctions.DatabaseName = sArgs[1];
                    Common.CurrentAction = sArgs[2] == "0" ? ENActionType.Login : ENActionType.Logoff;                    
                }
                if (GlobalFunctions.sAutoBackupPath == null || GlobalFunctions.sAutoBackupLocalPath == null)
                {
                    using (SettingsDbEntities sdb = new SettingsDbEntities())
                    {
                        AutoBackup bkp = sdb.AutoBackups.FirstOrDefault();
                        if (bkp != null)
                        {
                            GlobalFunctions.sAutoBackupPath = bkp.BackupPath;
                            GlobalFunctions.sAutoBackupLocalPath = bkp.LocalBackupPath;
                            GlobalFunctions.blnBackupWhileLogin = bkp.BackupWhileLogin.toBool();
                            GlobalFunctions.blnBackupWhileLogoff = bkp.BackupWhileLogoff.toBool();
                            GlobalFunctions.iBackupLimit = bkp.BackupLimit.toInt32();
                            GlobalFunctions.blnHideBackupWindow = bkp.HideBackupWindow.toBool();
                        }
                        else
                        {
                            GlobalFunctions.sAutoBackupPath = GlobalFunctions.sAutoBackupLocalPath =  "";
                        }
                    }
                }
                BackUpView frm = new BackUpView();
                if (GlobalFunctions.blnHideBackupWindow)
                {
                    frm.WindowState = FormWindowState.Minimized;
                }
                Application.Run(frm);
                
                
            }
        }
    }
}
