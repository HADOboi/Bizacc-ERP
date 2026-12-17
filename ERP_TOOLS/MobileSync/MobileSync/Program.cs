using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using LocalORM;

namespace MobileSync
{
    static class Program
    {
        private static System.Threading.Mutex mutex = null;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] sArgs)
        {
            //Test Change
            try
            {
                if (sArgs.Length == 0)
                {
                    const string appName = "MobileSync";
                    bool createdNew;

                    mutex = new System.Threading.Mutex(true, appName, out createdNew);

                    if (!createdNew)
                    {
                        MessageBox.Show(" is already running! Exiting the application.");
                        return;
                    }
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                }
                else
                {
                    if (!(Properties.Settings.Default.ItemsAndStocks ||
                          Properties.Settings.Default.Users || Properties.Settings.Default.Customers)
                           )
                   
                    {
                        Application.Exit();
                        return;
                    }

                }
                FireHelper.LoadLocalDefaultSettings();
                if (FireHelper.sDefaultServerName == "" || FireHelper.sDefaultDatabaseName == "")
                {
                    if (sArgs.Length == 0)
                    {
                        MessageBox.Show("Must set Default Company");
                    }
                    Application.Exit();
                    return;
                }
                GlobalFunctions.DbUserName = FireHelper.sUserName;
                GlobalFunctions.DbPassword = FireHelper.sUserPassword;
                GlobalFunctions.ServerName = FireHelper.sDefaultServerName;
                GlobalFunctions.DatabaseName = FireHelper.sDefaultDatabaseName;
                GlobalFunctions._oemData = UICommon.ReadOEMData();
                if (GlobalFunctions._oemData == null)
                {
                    MessageBox.Show("Sensitive file missing!");
                    return;
                }
                atACC.CommonMessages.MessageKeys.MsgApplicationName = GlobalFunctions._oemData.ProductName;
                // MessageBox.Show(GlobalFunctions.DbUserName + "-" + GlobalFunctions.DbPassword + "-" + GlobalFunctions.ServerName + "-" + GlobalFunctions.DatabaseName);
                try
                {
                    GlobalFunctions.GenerateEntityConnection();
                }
                catch (Exception ex)
                {
                    if (sArgs.Length == 0)
                    {
                        MessageBox.Show(ex.Message + " Error On Open Entity Connection");
                       
                    }
                    Application.Exit();
                }
                if (sArgs.Length == 0)
                {
                    try
                    {
                        using (SettingsDbEntities sdb = new SettingsDbEntities())
                        {
                            if (!sdb.MobileRegistrations.Any())
                            {
                                if (MessageBox.Show("Not Registered Do You Want to Register ?", "Mobile", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                {
                                    RegistrationView frm = new RegistrationView();
                                    frm.ShowDialog();

                                    FireHelper.LoadLocalDefaultSettings();
                                }
                                else
                                {

                                    FireHelper.blnisRegistered = false;
                                }
                            }
                            else
                            {
                                FireHelper.blnisRegistered = true;
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        if (sArgs.Length == 0)
                        {
                            atACCFramework.Common.ExceptionManager.Process(ex);
                           
                        }
                        Application.Exit();
                    }
                }
                if (FireHelper.blnisRegistered)
                {
                    if (FireHelper.CurrentMobRegistration == null)
                    {
                        if (sArgs.Length == 0) { MessageBox.Show("Invalid Registration"); }
                        FireHelper.blnisRegistered = false;

                    }
                    else
                    {
                        if (FireHelper.CurrentMobRegistration.Productid != FireHelper.GetUUID())
                        {
                            if (sArgs.Length == 0) { MessageBox.Show("Invalid Registration"); }
                            FireHelper.blnisRegistered = false;

                        }
                    }
                }
                FireHelper.LoadCompanyDetails();
                if (!FireHelper.blnMobileIntegration)
                {
                    if (sArgs.Length == 0)
                    {
                        MessageBox.Show("Must Enable Mobile Integration on Settings");
                        
                    }
                    Application.Exit();
                    return;
                }
                try
                {

                    GlobalFunctions.LoginLocationID = Properties.Settings.Default.LoginBranchID;
                    GlobalFunctions.CurrentFiscalPeriodID = Properties.Settings.Default.FinancialPeriodID;

                    if (FireHelper.sFirebaseCompany == "" || FireHelper.sFirebasePath == "" || FireHelper.sFirebaseSecret == "")
                    {
                        if (sArgs.Length == 0)
                        {
                            MessageBox.Show("Must set Firebase details on Company master");
                           
                        }
                        Application.Exit();
                        return;
                    }
                    GlobalFunctions.LoginUserID = (int)ENLoginUser.Admin;
                    ANIHelper anihelper = new ANIHelper();
                    GlobalFunctions.LoginSessionID = anihelper.GetSessionID((int)ENLoginUser.Admin);
                    FireHelper.initFirebase();
                    FireHelper.LoadUsers();
                    FireHelper.LoadHashes();
                    FireHelper.LoadStocks();
                    FireHelper.LoadSalesTypes();
                    if (Properties.Settings.Default.SyncReportData)
                    {
                        Timer tmrRpt = new Timer();
                        tmrRpt.Enabled = true;
                        tmrRpt.Interval = 1000 * Properties.Settings.Default.ReportDuration;
                        tmrRpt.Tick += TmrRpt_Tick;
                    }
                    try
                    {
                        if (sArgs.Length == 0)
                        {
                            if (Properties.Settings.Default.AskSyncDateWhileOpening)
                            {
                                SyncDateView frm = new SyncDateView();
                                if (frm.ShowDialog() == DialogResult.OK)
                                {
                                    FireHelper.dtSyncDate = frm.dtSelectedDate;
                                }
                                else
                                {
                                    FireHelper.dtSyncDate = DateTime.Now;
                                }
                            }
                            else
                            {
                                FireHelper.dtSyncDate = DateTime.Now;
                            }
                        }
                        if (sArgs.Length == 0 && GlobalFunctions.CurrentFiscalPeriodID != 0 && GlobalFunctions.LoginLocationID != 0)
                        {
                            FireHelper.StartSync();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (sArgs.Length == 0)
                        {
                            atACCFramework.Common.ExceptionManager.Process(ex);
                        }
                        Application.Exit();
                    }
                    FireHelper.sArgs = sArgs;
                    if (sArgs.Length == 0)
                    {
                        Application.Run(new MobileSync());
                    }
                    else
                    {
                        if (Properties.Settings.Default.ItemsAndStocks ||
                            Properties.Settings.Default.Users || Properties.Settings.Default.Customers
                             )
                        {
                                    Task.Run(async () =>
                                    {
                                        await FireHelper.StartSingleUpdate();
                                    // Do any async anything you need here without worry
                                }).GetAwaiter().GetResult();
                        }
                        Application.Exit();
                    }
                }
                catch (Exception ex)
                {
                    if (sArgs.Length == 0)
                    {                        
                        atACCFramework.Common.ExceptionManager.Process(ex);
                    }
                    Application.Exit();
                }
            }
            catch(Exception ex)
            {
                if(sArgs.Length==0)
                {
                    atACCFramework.Common.ExceptionManager.Process(ex);
                }
                Application.Exit();
            }

        }

        private async static void TmrRpt_Tick(object sender, EventArgs e)
        {
            if (!FireHelper.StartReportUpdate)
            {
                //FireHelper.StartReportUpdate = true;
                //await FireHelper.UpdateReports();
                //FireHelper.StartReportUpdate = false;
            }
        }
    }
}
