using System;
using System.Linq;
using System.Windows.Forms;
using atACC.UI.UIClasses;
using atACC.Common;
using LocalORM;
using System.Threading;
using atACC.CommonExtensions;
using System.Diagnostics;
using System.IO;
using atACCFramework.Common;

namespace atACC.UI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

#if POSMODE
            GlobalFunctions.POSMode = true;
#else
            GlobalFunctions.POSMode = false;
#endif
            GlobalFunctions._oemData = GlobalFunctions2._oemData = UICommon.ReadOEMData();
            if (GlobalFunctions._oemData == null)
            {
                atMessageBox.Show("Sensitive file missing!");
                return;
            }
     

            atACC.CommonMessages.MessageKeys.MsgApplicationName = GlobalFunctions._oemData.ProductName;
            if (GlobalFunctions.POSMode)
                atACC.CommonMessages.MessageKeys.MsgApplicationName = atACC.CommonMessages.MessageKeys.MsgApplicationName.Replace("ERP", "POS");

            GlobalFunctions.UpdateSettingsDBColumn();
            SettingsDbEntities sdb;
            try
            {
                sdb = new SettingsDbEntities();
            }
            catch (Exception ex)
            {
                if (ex.Message == "Configuration system failed to initialize")
                {
                    string sAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                    if (sAppDataPath.Contains(@"\Roaming")) sAppDataPath = sAppDataPath.Replace(@"\Roaming", "");
                    string[] sAppFolders = { @"\Local\BIZACC_ERP", @"\Local\ERP_ERP", @"\Local\ERP_POS", @"\Local\ERP" };
                    foreach (string item in sAppFolders)
                    {
                        if(System.IO.Directory.Exists(sAppDataPath + item))
                        {
                            string[] fils = Directory.GetFiles(sAppDataPath + item, "*", SearchOption.AllDirectories);
                            foreach (var fil in fils)
                            {
                                File.Delete(fil);
                            }
                        }
                    }
                    MessageBox.Show("Application setting file has been corrupted and reset. Please try again.", atACC.CommonMessages.MessageKeys.MsgApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    atMessageBox.Show(ex.Message);
                    throw;
                }
            }
            Language lng = sdb.Languages.Where(x => x.Active == true).SingleOrDefault();
            if (lng != null)
            {
                GlobalFunctions.LanguageCulture = lng.Culture;
            }

            UpdateLiveUpdateExe();

            ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
            GlobalFunctions.DbUserName = serverDetail.ServerUserName;
            GlobalFunctions.DbPassword = serverDetail.ServerPassword;
            RegistrationHelper regHelper = new RegistrationHelper();
            GlobalFunctions.boolSubScriptionExpired = GlobalFunctions2.boolSubScriptionExpired = false;
            if (!regHelper.isRegistered())
            {

                RegistrationView frmReg = new RegistrationView();
                if (frmReg.ShowDialog() == DialogResult.OK)
                {
                    if (frmReg.SelectedRegistrationMode == ENRegistrationModes.Demo)
                    {
                        // Check for Any Previous Subscription
                        string sProductID = regHelper.GetUUID();
                        Registration subscriptionReg = sdb.Registrations.Where(x => x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                            && x.ProductID == sProductID
                            ).OrderByDescending(x=> x.RegistrationDate)
                            .FirstOrDefault();
                        if (subscriptionReg != null)
                        {
                            GlobalFunctions.iCurrentRegistrationMode = (int)ENRegistrationModes.Subscription;
                            GlobalFunctions.boolSubScriptionExpired = GlobalFunctions2.boolSubScriptionExpired = true;
                            GlobalFunctions.boolIsClientSystem = subscriptionReg.isClient ?? false;
                        }
                        else
                        {
                            GlobalFunctions.iCurrentRegistrationMode = (int)frmReg.SelectedRegistrationMode;
                            GlobalFunctions.boolSubScriptionExpired = GlobalFunctions2.boolSubScriptionExpired = false;
                            GlobalFunctions.boolIsClientSystem = false;
                            if (!UICommon.ValidateDemo())
                            {
                                return;
                            }
                        }
                    }
                    else if (frmReg.SelectedRegistrationMode == ENRegistrationModes.OneTime)
                    {
                        GlobalFunctions.iCurrentRegistrationMode = (int)frmReg.SelectedRegistrationMode;
                        GlobalFunctions.iCurrentEdition = (int)frmReg.SelectedEdition;
                        GlobalFunctions.boolIsClientSystem = frmReg.SelectedIsClient;
                        GlobalFunctions.boolSubScriptionExpired = GlobalFunctions2.boolSubScriptionExpired = false;
                    }
                    else if (frmReg.SelectedRegistrationMode == ENRegistrationModes.Subscription)
                    {
                        GlobalFunctions.iCurrentRegistrationMode = (int)frmReg.SelectedRegistrationMode;
                        GlobalFunctions.iCurrentEdition = (int)frmReg.SelectedEdition;
                        GlobalFunctions.boolIsClientSystem = frmReg.SelectedIsClient;
                        GlobalFunctions.boolSubScriptionExpired = GlobalFunctions2.boolSubScriptionExpired = false;
                    }
                }
                else
                {
                    return;

                }

            }
            Thread thread = new Thread(new ThreadStart(UICommon.CheckRegistraionBlock));
            thread.Start();
            try
            {
                if (serverDetail.DefaultServer != "" &&
                    serverDetail.DefaultDatabase.Trim() != "") // Auto Open Company
                {

                    GlobalFunctions.ServerName = serverDetail.DefaultServer;
                    GlobalFunctions.DatabaseName = serverDetail.DefaultDatabase;
                    GlobalFunctions.sWindowsAuthenticationConnectionString = @"Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + GlobalFunctions.DatabaseName + ";";
                    GlobalFunctions.sSqlAuthenticationConnectionString = @"Server=" + GlobalFunctions.ServerName + ";Integrated Security=False;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword + ";database=" + GlobalFunctions.DatabaseName + ";";
                    try
                    {
                        if (UICommon.isUpgradeRequired(false))
                        {
                            if (atMessageBox.Show("Database Version is less than Application Version, Do you want to upgrade now?\n\nDatabase Version : \t    " + UICommon.GetVersionFormat(GlobalFunctions.DatabaseVersion) + "\nApplication Version: \t    " + UICommon.GetVersionFormat(GlobalFunctions.BuildVersion), MessageBoxButtons.YesNo) == DialogResult.No)
                                return ;
                            UICommon.UpgradeView(false);
                            
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Invalid auto open company! reset it through settings");
                        frmOpenCompany frm = new frmOpenCompany();

                        if (frm.ShowDialog() == DialogResult.Cancel) { return; }
                    }
                    GlobalFunctions.GenerateEntityConnection();

                    if (UICommon.IsUpgradeForCompany)
                        UICommon.EncryptAllUserPasswords();
                }
                else
                {
                    frmOpenCompany frm = new frmOpenCompany();
                    if (frm.ShowDialog() == DialogResult.Cancel) { return; }
                }

            }
            catch(Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            atACCORM.atACCContextEntities db = atACCORM.atContext.CreateContext();
            //(System.Data.EntityClient.EntityConnection)db.Connection;
            bool done = false;
            try
            {
                // Initial Query
#if !DEBUG
                ThreadPool.QueueUserWorkItem((x) =>
                {
                    using (var splashForm = new SplashScreenView())
                    {
                        splashForm.Show();
                        while (!done)
                            Application.DoEvents();
                        splashForm.Close();
                    }
                });

                atACCORM.Company company = db.Companies.SingleOrDefault();
                done = true;
#endif
            }
            catch (Exception ex)
            {
                frmOpenCompany frm = new frmOpenCompany();
                if (frm.ShowDialog() == DialogResult.Cancel) { return; }
                db = atACCORM.atContext.CreateContext();
                atACCORM.Company company = db.Companies.SingleOrDefault();
                done = true;
            }
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            var varModernDash = db.ANISetings.Where(x => x.id == (int)ENANISettings.ModernDashboard).Select(x => x.Value).SingleOrDefault();
            if (varModernDash != null)
            {
                GlobalFunctions.blnModernDashboard = varModernDash.Value;
            }
            UICommon._currentICon = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.IConData).ToIcon();
            if (GlobalFunctions.blnModernDashboard)
            {
                UICommon.frmNewDashboard = new NewDashboardView();
                UICommon.frmNewDashboard.Icon = UICommon._currentICon;
                Application.Run(UICommon.frmNewDashboard);
            }
            else
            {
                UICommon.frmMdi = new atMDI();
                UICommon.frmMdi.Icon = UICommon._currentICon;
                Application.Run(UICommon.frmMdi);

            }


        }

        

        private static void UpdateLiveUpdateExe()
        {
            try
            {
                string sNewUpgraderFile = Application.StartupPath + "\\LiveUpdater-new.exe";
                if (System.IO.File.Exists(sNewUpgraderFile))
                {
                    string sOldUpgraderFile = Application.StartupPath + "\\LiveUpdater.exe";
                    if (System.IO.File.Exists(sOldUpgraderFile)) System.IO.File.Delete(sOldUpgraderFile);
                    System.IO.File.Move(sNewUpgraderFile, sOldUpgraderFile);
                    System.IO.File.Delete(sNewUpgraderFile);
                }
            }
            catch { }
        }

        
        static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            
        }
    }
}
