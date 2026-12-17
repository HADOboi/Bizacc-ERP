using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.UI.UIClasses;
using atACCORM;
using atACC.CommonMessages;
using LocalORM;
using atACC.CommonExtensions;
using System.Threading;
using atACCFramework.BaseClasses;
using atACCFramework.UserControls;
using atACCFramework.Common;
using atACC.UI.UserControls;
using System.Runtime.InteropServices;
using atACC.ADM.Tools;
using atACC.ADM.Masters;
using System.Data.SqlClient;
using System.Data.Objects;
using atACC.UI.SubForms;
using System.Diagnostics;
using System.Windows.Documents;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Newtonsoft.Json;

namespace atACC.UI
{
    public partial class NewDashboardView : Form, ISynchronizeInvoke
    {
      
        #region private Variables
        atACCContextEntities db;
        public List<MenuDetail> m_MenuDetails;
        List<DefaultMenu> m_DefaultMenus;
        public List<Module> m_Modules;
        public ImageList tabImages;
        public ContextMenu userContext;
        MenuItem menuItemUser;
        MenuItem menuItemOpenCompany;
        ContextMenu favouriteContext;
        ContextMenuStrip menuStripAcc;
        TabPage tbpDash;
        List<AllMenuClass> entAllMenuList;
        ListBox lstAllmenus;
        bool blnAddComponentThreadEnd = true;
        DateTime _dtLastReminderTime;
        DateTime dtLastDBRefreshTime;
        #endregion
        #region Public Properties
        public string sCaption { get; set; }
        #endregion 
        #region Constructor
        public NewDashboardView()
        {
            db = atContext.CreateContext();
            ApplyListboxDesign();
            InitializeComponent();
            tbpDash = tabMain.TabPages["tbpDashboard"];
            UICommon.CurrentDashboardState = DashboardState.Opened;
            if(Properties.Settings.Default.HideLeftPanel)
            {
                ToggleDashboard();
            }
            if (atLocalSettings.Default.SecondDisplay)
            {
                Screen[] _screens = Screen.AllScreens;
                this.Location = _screens[0].WorkingArea.Location;
            }
            
        }
        #endregion
        #region private Methods
        private void UpdateReminder()
        {
            if (!UICommon.isLogined) return;
            if (GlobalFunctions.POSMode) return;

            int iRemHeight = 0;
            int iRemCount = 0;
            int iSlNo = 0;
            pnlReminderItems.Controls.Clear();
            iRemHeight += pnlReminderHeading.Height;
            if (GlobalFunctions.blnStockReceiveReminder)
            {                
                SqlHelper sqlHelper = new SqlHelper();
                List<SqlParameter> sqlParameter = new List<SqlParameter>();
                sqlParameter.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                DataTable dtReminder = sqlHelper.ExecuteProcedure("SPStockReceiptPendingReminder", sqlParameter).Tables[0];
                iRemCount += dtReminder.Rows.Count;
                
                foreach (DataRow dr in dtReminder.Rows)
                {
                    StockReceeptReminderView reminderListView = new StockReceeptReminderView()
                    {
                        VoucherNo = dr["VoucherNo"].ToString2(),
                        VoucherDate = Convert.ToDateTime(dr["VoucherDate"]).ToShortDateString(),
                        FromDepo = dr["FromDepo"].ToString2(),
                        ToDepo = dr["ToDepo"].ToString2(),
                        SlNo = ++iSlNo
                    };
                    reminderListView.RemoveReminder += (s, e) => UpdateReminder();
                    reminderListView.Margin = new Padding(0, 0, 0, 0);
                    //reminderListView.BorderStyle = BorderStyle.FixedSingle;
                    pnlReminderItems.Controls.Add(reminderListView);
                    iRemHeight += reminderListView.Height;
                }

            }

            if(GlobalFunctions.blnMultiSanctioningLevelPurchaseEstimation || GlobalFunctions.blnMultiSanctioningLevelPurchaseOrder)
            {
                SqlHelper sqlHelper = new SqlHelper();
                List<SqlParameter> sqlParameter = new List<SqlParameter>();
                sqlParameter.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                sqlParameter.Add(new SqlParameter("UserLevel", GlobalFunctions.iUsrSanctionLevel));
                DataTable dtReminder = sqlHelper.ExecuteProcedure("SPSanctioningPendingReminder", sqlParameter).Tables[0];
                iRemCount += dtReminder.Rows.Count;
                iSlNo = 0;
                foreach (DataRow dr in dtReminder.Rows)
                {
                    SanctioningReminderView reminderListView = new SanctioningReminderView()
                    {
                        Caption = dr["TransactionType"].ToString2(),
                        VoucherNo = dr["VoucherNo"].ToString2(),
                        VoucherDate = Convert.ToDateTime(dr["VoucherDate"]).ToShortDateString(),
                        Party = dr["LedgerName"].ToString2(),
                        GrandTotal = Convert.ToDecimal(dr["GrandTotal"]).ToString(GlobalFunctions.getFormatString(GlobalFunctions.CompanyNoofDecimals)),
                        SlNo = ++iSlNo
                    };
                    reminderListView.RemoveReminder += (s, e) => UpdateReminder();
                    reminderListView.Margin = new Padding(0, 0, 0, 0);
                    //reminderListView.BorderStyle = BorderStyle.FixedSingle;
                    pnlReminderItems.Controls.Add(reminderListView);
                    iRemHeight += reminderListView.Height;
                }
            }

            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                SqlHelper sqlHelper = new SqlHelper();
                DataTable dtReminder = sqlHelper.FillData("select VoucherNo, VoucherDate, isnull(ACstate,'NOT SUBMITTED') ACstate, isnull(InvHash,'') InvHash, isnull(CreatedDate,VoucherDate) CreatedDate from TB_ANI_EInvoiceHDR where isnull(ACstate,'') not in ('CLEARED', 'REPORTED', 'RESUBMITTED', 'REPORTED_SUCCESSFULLY_EARLIER') order by id");
                iRemCount += dtReminder.Rows.Count;
                List<string> pendingVNos = new List<string>();
                List<string> rejectedVNos = new List<string>();
                foreach (DataRow dr in dtReminder.Rows)
                {
                    EInvoiceReminder reminder = new EInvoiceReminder()
                    {
                        VoucherNo = dr["VoucherNo"].ToString2(),
                        VoucherDate = Convert.ToDateTime(dr["VoucherDate"]).ToShortDateString() + " " + Convert.ToDateTime(dr["VoucherDate"]).ToShortTimeString(),
                        Status = GlobalFunctions.GetZStatus( dr["ACstate"].ToString2()),
                        SlNo = ++iSlNo
                    };
                    reminder.RemoveReminder += (s, e) => UpdateReminder();
                    reminder.Margin = new Padding(0, 0, 0, 0);
                    //reminderListView.BorderStyle = BorderStyle.FixedSingle;
                    pnlReminderItems.Controls.Add(reminder);
                    iRemHeight += reminder.Height;

                    if (dr["InvHash"].ToString2() == "" && Convert.ToDateTime(dr["CreatedDate"]) < DateTime.Now.AddMinutes(-1)
                        || reminder.Status.Contains("ERROR")
                        || reminder.Status == "NOT SUBMITTED" && Convert.ToDateTime(dr["VoucherDate"]) < DateTime.Now.AddHours(-1)
                        )
                        pendingVNos.Add(reminder.VoucherNo);

                    if (dr["InvHash"].ToString2() != "" && reminder.Status == "REJECTED"
                        && ValidateEInvoiceError(reminder.VoucherNo)
                        )
                        rejectedVNos.Add(reminder.VoucherNo);

                }
                if (GlobalFunctions.blnSubmitPendingEInvoice && pendingVNos.Count > 0 && !_IsSubmittingEInvoice)
                {
                    SubmitPendingEInvoice(pendingVNos);
                }
                if (GlobalFunctions.blnSubmitPendingEInvoice && rejectedVNos.Count > 0 && !_IsSubmittingEInvoice)
                {
                    SubmitPendingEInvoice(rejectedVNos, true);
                }
            }


            iRemHeight += 5;
            _dtLastReminderTime = DateTime.Now;
            _dtLastReminderTime.AddSeconds(-1 * _dtLastReminderTime.Second);
            pnlRemindContain.Height = iRemHeight > 700 ? 700 : iRemHeight;
            pnlRemindContain.Width = iRemHeight > 700 ? 385 : 365;
            pnlRemindContain.Left = tabMain.Width - pnlRemindContain.Width - 25;
            lblnoofNotifications.Text = iRemCount.ToString();
            lblnoofNotifications.Visible = iRemCount > 0;
        }

        private bool ValidateEInvoiceError(string voucherNo)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                EInvoiceHDR hdr = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == voucherNo);
                // Read the JSON content
                byte[] data = Convert.FromBase64String(hdr.OutLog);
                string jsonContent = Encoding.UTF8.GetString(data);
                try
                {
                    // Deserialize the JSON data into the ApiResponse object
                    ApiResponse response = JsonConvert.DeserializeObject<ApiResponse>(jsonContent);

                    foreach (var info in response.ErrorMessages)
                    {
                        if (info.MessageText.Contains("UUID"))
                        {
                            return true;
                        }
                        if (info.MessageText.Contains("Unable to execute Business Rules validation"))
                        {
                            return true;
                        }
                        if(info.MessageText.Contains("Invoice was already Reported successfully earlier."))
                        {
                            hdr.ACstate = hdr.InvoiceSubType.StartsWith("01") ? "CLEARED" : "REPORTED";
                        }
                    }
                }
                catch
                {


                }
                db.SaveChanges();

            }
            return false;

        }
        bool _IsSubmittingEInvoice = false;
        private void SubmitPendingEInvoice(List<string> pendingVNos, bool isSubmitInly = false)
        {
            Thread thread = new Thread(() =>
            {
                _IsSubmittingEInvoice = true;
                SqlHelper sqlHelper = new SqlHelper();
                string ZConnString = sqlHelper.getConnectionString().Replace(" ", ",");
                
                foreach (var item in pendingVNos)
                {
                    
                    if (!isSubmitInly)
                    {
                        using (Process process = new Process())
                        {
                            ProcessStartInfo startInfo = new ProcessStartInfo();
                            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                            startInfo.FileName = Application.StartupPath + "\\ZATCA\\ZatcaEaseOnboard.exe";
                            startInfo.Arguments = item + " \"" + ZConnString + "\" 1";
                            process.StartInfo = startInfo;
                            process.Start();
                            process.WaitForExit();
                        }
                    }
                    using (Process process = new Process())
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo();
                        startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                        startInfo.FileName = Application.StartupPath + "\\ZATCA\\ZatcaEaseOnboard.exe";
                        startInfo.Arguments = item + " \"" + ZConnString + "\" 2";
                        process.StartInfo = startInfo;
                        process.Start();
                        process.WaitForExit();
                    }
                }
                _IsSubmittingEInvoice = false;
            });

            thread.Start();
        }
        public void CreateFavouriteContext()
        {
            favouriteContext = new ContextMenu();
            favouriteContext.MenuItems.Clear();
            MenuItem favMenuItem = new MenuItem("Delete");
            favMenuItem.Click += new EventHandler(favMenuItem_Click);
            favouriteContext.MenuItems.Add(favMenuItem);
        }
        public void PopulateMenuDetails()
        {
            db = atContext.CreateContext();
            GlobalFunctions.LoadMenuDetails(ref db);
            m_MenuDetails = GlobalFunctions.entMenuDetails;
            if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition || GlobalFunctions.POSMode)
            {
                m_Modules = db.Modules.Where(x => x.id == 1 || x.id == 8).Where(x => x.id != 6 && x.id != 9 && x.id != 11).ToList(); // Accounting and Inventory / Administration modules
            }
            else
            {
                m_Modules = db.Modules.Where(x => x.id != 6 && x.id != 9 && x.id != 11).ToList();
            }
        }
        public void ShowLoginEmployeeImage()
        {
            btnUserImage.BackgroundImage = null;
            atACCContextEntities db = atContext.CreateContext();
            Employee employee = (from emp in db.Employees
                                 join user in db.LoginUsers on emp.id equals user.FK_EmployeeID
                                 where user.id == GlobalFunctions.LoginUserID
                                 select emp).FirstOrDefault();
            if (employee != null)
            {
                int iEmployeeID = employee.id;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    lblUserName.Text = employee.Name + " " + MessageKeys.MsgHello;
                }
                else 
                {
                    lblUserName.Text = MessageKeys.MsgHello + " " + employee.Name;
                }
                lblUserName.Tag = employee.id;
                EmployeeDTL empDtl = db.EmployeeDTLs.Where(x => x.FK_EmployeeID == iEmployeeID).FirstOrDefault();
                if (empDtl != null && empDtl.EmployeeImage != null)
                {
                    btnUserImage.Image = null;
                    btnUserImage.BackgroundImage = ANIHelper.byteArrayToImage(empDtl.EmployeeImage);
                }
                else
                {
                    btnUserImage.Image = Properties.Resources.User;
                    btnUserImage.BackgroundImage = null;
                }
            }
            else
            {
                btnUserImage.Image = Properties.Resources.User;
                btnUserImage.BackgroundImage = null;
            }

            btnUserImage.Refresh();
        }
        public void ShowSubscriptionEndNotification()
        {
            if (GlobalFunctions.iCurrentRegistrationMode != (int)ENRegistrationModes.Subscription)
            {
                return;
            }
            ContextMenu contextmenu = new ContextMenu();
            contextmenu.MenuItems.Clear();
            MenuItem menuItemRenewSubscription = new MenuItem("Renew Subscription");
            menuItemRenewSubscription.Click += new EventHandler(menuItemRenewSubscription_Click);
            contextmenu.MenuItems.Add(menuItemRenewSubscription);
            MenuItem menuItemShowAllSubscriptions = new MenuItem("Show All Subscription");
            menuItemShowAllSubscriptions.Click += new EventHandler(menuItemShowAllSubscriptions_Click);
            contextmenu.MenuItems.Add(menuItemShowAllSubscriptions);
            MenuItem menuItemRegistration = new MenuItem("One Time Registration");
            menuItemRegistration.Click += new EventHandler(menuItemRegistration_Click);
            contextmenu.MenuItems.Add(menuItemRegistration);
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                Registration _registration = sdb.Registrations.Where(x => x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                    ).OrderByDescending(x => x.id).FirstOrDefault();

                if (_registration != null)
                {
                    int daydiff = (_registration.SubscriptionEndDate.Value.Date - DateTime.Now.Date).Days;
                    if (daydiff <= 3)
                    {
                        SubscriptionNotificationView frm = new SubscriptionNotificationView(_registration, daydiff);
                        frm.ShowDialog();
                    }
                    else if (daydiff <= 15)
                    {
                        string sSubscriptionText = daydiff + " Day(s) to end your Subscription \n";
                        sSubscriptionText += " Subscription End Date:" + _registration.SubscriptionEndDate.Value.Date.ToEnd();
                        notify.Visible = true;
                        notify.Text = "Subscription";
                        notify.ContextMenu = contextmenu;
                        notify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        notify.BalloonTipText = sSubscriptionText;
                        notify.Icon = SystemIcons.Warning;
                        notify.BalloonTipClicked += new EventHandler(notify_BalloonTipClicked);
                        notify.ShowBalloonTip(1000);
                    }
                }
            }
        }
        private void CheckSystemDateAndInstallationDate()
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                Installation _Installation = sdb.Installations.ToList().SingleOrDefault();
                //MessageBox.Show(_Installation.InstallationDate.Value.ToShortDateString());
                if (_Installation != null && _Installation.InstallationDate >= DateTime.Now)
                {
                    if (DialogResult.OK == atMessageBox.Show("Installation date and system date are not matching"))
                    {
                        this.Close();
                    }
                }
            }
        }
        void notify_BalloonTipClicked(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("ERP.UI", "atACC.UI.SubscriptionView");
        }
        void menuItemRegistration_Click(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("ERP.UI", "atACC.UI.OneTimeRegistrationWizard");
        }
        void menuItemShowAllSubscriptions_Click(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("ERP.UI", "atACC.UI.RegistrationDetailsView");
        }
        void menuItemRenewSubscription_Click(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("ERP.UI", "atACC.UI.SubscriptionView");
        }
        #endregion
        #region Populate Dashboard 
        private atDashbutton CreateDashButton()
        {
            atDashbutton btn = new atDashbutton();
            btn.ForeColor = System.Drawing.Color.White;
            btn.Image = Properties.Resources.Dashboard;
            btn.Name = "btnDashboard";
            btn.Size = new System.Drawing.Size(195, 35);
            btn.Text = MessageKeys.MsgDashboard;
            btn.fnClick += (sndr, eee) =>
            {
                if (tbpDash == null) { return; }
                tabMain.SelectedTab = tbpDash;
                AddComponents();

            };
            return btn;
        }
        private atDashbutton CreateNewModuleButton(Module _module, string sCaption)
        {
            atDashbutton btn = new atDashbutton();
            btn.ForeColor = System.Drawing.Color.White;
            switch (_module.id)
            {
                case 1:
                    btn.Image = Properties.Resources.AccountingInventory;
                    break;
                case 2:
                    btn.Image = Properties.Resources.Fixed_Asset;
                    break;
                case 3:
                    btn.Image = Properties.Resources.Payroll;
                    break;
                case 4:
                    btn.Image = Properties.Resources.ServiceManagement;
                    break;
                case 5:
                    btn.Image = Properties.Resources.Hospital;
                    break;
                case 6:
                    btn.Image = Properties.Resources.Restaurent;
                    break;
                case 7:
                    btn.Image = Properties.Resources.CRM;
                    break;
                case 8:
                    btn.Image = Properties.Resources.Administration;
                    break;
                case 10:
                    btn.Image = Properties.Resources.Production;
                    break;
            }
            
            btn.Name = _module.ModuleName;
            btn.Size = new System.Drawing.Size(195, 35);
            btn.Tag = _module;
            btn.Text =" " + sCaption;
            btn.fnClick += (sndr, eee) =>
            {
                Module _md=(Module)btn.Tag;
                fnPopulateMenuByModuleID(btn,_md.id);
            };
            btn.fnMouseClick += (snd, eee) =>
            {
               if (btn.ContextMenuStrip != null)
                {
                    btn.ContextMenuStrip.Show(btn, new Point((pnlLeft.Width < 50 ? pnlLeft.Width - 5 : 100), eee.Y)); //pnlLeft.Width - 5
                }
            };
            
            return btn;
        }       
        public void fnPopulateModules()
        {
            try
            {
                pnlMainMenus.Controls.Clear();
                pnlMainMenus.Controls.Add(CreateDashButton());

                // Move Administration Module to last position
                m_Modules = m_Modules.OrderBy(x => x.id == 8 ? 100 : x.id).ToList();

                foreach (Module module in m_Modules.Where(x => x.status.Value).ToList())
                {
                    if (isVisibleMenuInsideModule(module.id))
                    {
                        string lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                        switch (GlobalFunctions.LanguageCulture.ToString2())
                        {
                            case "":
                                lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                                break;
                            case "en-US":
                                lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                                break;
                            case "ar-QA":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionArabic);
                                break;
                            case "fr-FR":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionFrench);
                                break;
                            case "ml-IN":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionMalayalam);
                                break;
                            case "hi-IN":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionHindi);
                                break;
                            case "es-ES":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionSpanish);
                                break;
                            case "si-LK":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionSinhala);
                                break;
                        }
                        atDashbutton btn = CreateNewModuleButton(module, lineAlignedLeft.Trim());
                        pnlMainMenus.Controls.Add(btn);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ApplyDesign(ref ToolStripMenuItem menuItem)
        {
            menuItem.BackColor = Color.FromArgb(27, 33, 51);
            menuItem.ForeColor = Color.White;
            menuItem.AutoSize = true;
            menuItem.Font = new System.Drawing.Font("Open Sans", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //menuItem.Size = new Size(130, 35);
        }
        private void fnPopulateMenuByModuleID(atDashbutton parent, int ModuleID)
        {
            try
            {
                menuStripAcc = new ContextMenuStrip();
                foreach (MenuDetail md in m_MenuDetails.Where(x => x.Parentid == 0 && x.FK_ModuleID == ModuleID).OrderBy(x => x.DisplayPosition).ToList())
                {
                    if (md.MenuVisible.toBool())
                    {
                        ToolStripMenuItem menuItem = new ToolStripMenuItem(md.MenuName);
                        ApplyDesign(ref menuItem);
                        switch (GlobalFunctions.LanguageCulture.ToString2())
                        {
                            case "":
                                menuItem.Text = md.MenuCaption;
                                break;
                            case "en-US":
                                menuItem.Text = md.MenuCaption;
                                break;
                            case "ar-QA":
                                menuItem.Text = md.CaptionArabic == null ? md.MenuCaption : md.CaptionArabic;
                                break;
                            case "fr-FR":
                                menuItem.Text = md.CaptionFrench == null ? md.MenuCaption : md.CaptionFrench;
                                break;
                            case "ml-IN":
                                menuItem.Text = md.CaptionMalayalam == null ? md.MenuCaption : md.CaptionMalayalam;
                                break;
                            case "hi-IN":
                                menuItem.Text = md.CaptionHindi == null ? md.MenuCaption : md.CaptionHindi;
                                break;
                            case "es-ES":
                                menuItem.Text = md.CaptionSpanish == null ? md.MenuCaption : md.CaptionSpanish;
                                break;
                            case "si-LK":
                                menuItem.Text = md.CaptionSinhala == null ? md.MenuCaption : md.CaptionSinhala;
                                break;
                        }
                        menuItem.Text = menuItem.Text.PadRight(20);
                        menuItem.Name = md.MenuName;
                        
                        menuItem.MouseEnter += new EventHandler(menuItem_MouseEnter);
                        menuItem.MouseHover += new EventHandler(menuItem_MouseHover);
                        menuItem.MouseLeave += new EventHandler(menuItem_MouseLeave);
                        if(md.id == (int)EnContextID.ADM_SettingsView)
                            menuItem.Click += new EventHandler(ToolStripMenuItem_Click);
                        menuItem.Tag = md;
                        menuItem.Image = UICommon.byteArrayToImage(md.Icon);
                        menuStripAcc.Items.Add(menuItem);
                        fnAddChildMenu(menuItem, md.id);
                    }
                }
                parent.ContextMenuStrip = menuStripAcc;  
                
            }
            catch (Exception)
            {

                throw;
            }

        }
        void menuItem_MouseEnter(object sender, EventArgs e)
        {
            ((ToolStripMenuItem)sender).ForeColor = Color.DarkBlue;
        }
        void menuItem_MouseLeave(object sender, EventArgs e)
        {
            ((ToolStripMenuItem)sender).ForeColor = Color.White; 
        }
        void menuItem_MouseHover(object sender, EventArgs e)
        {
            ((ToolStripMenuItem)sender).ForeColor = Color.DarkBlue;
        }
        private void fnAddChildMenu(ToolStripMenuItem MenuItem, int MenueID)
        {
            try
            {
                foreach (MenuDetail md in m_MenuDetails.Where(x => x.Parentid == MenueID).OrderBy(x => x.DisplayPosition).ToList())
                {
                    if (md.MenuVisible.toBool())
                    {
                        ToolStripMenuItem menuItem = new ToolStripMenuItem(md.MenuName);
                        menuItem.Tag = md;
                        ApplyDesign(ref menuItem);
                        switch (GlobalFunctions.LanguageCulture.ToString2())
                        {
                            case "":
                                menuItem.Text = md.MenuCaption;
                                break;
                            case "en-US":
                                menuItem.Text = md.MenuCaption;
                                break;
                            case "ar-QA":
                                menuItem.Text = md.CaptionArabic == null ? md.MenuCaption : md.CaptionArabic;
                                break;
                            case "fr-FR":
                                menuItem.Text = md.CaptionFrench == null ? md.MenuCaption : md.CaptionFrench;
                                break;
                            case "ml-IN":
                                menuItem.Text = md.CaptionMalayalam == null ? md.MenuCaption : md.CaptionMalayalam;
                                break;
                            case "hi-IN":
                                menuItem.Text = md.CaptionHindi == null ? md.MenuCaption : md.CaptionHindi;
                                break;
                            case "es-ES":
                                menuItem.Text = md.CaptionSpanish == null ? md.MenuCaption : md.CaptionSpanish;
                                break;
                            case "si-LK":
                                menuItem.Text = md.CaptionSinhala == null ? md.MenuCaption : md.CaptionSinhala;
                                break;
                        }
                        menuItem.Name = md.MenuName;
                        menuItem.Image = UICommon.byteArrayToImage(md.Icon);
                        menuItem.Click += new EventHandler(ToolStripMenuItem_Click);
                        menuItem.MouseEnter += new EventHandler(menuItem_MouseEnter);
                        menuItem.MouseHover += new EventHandler(menuItem_MouseHover);
                        menuItem.MouseLeave += new EventHandler(menuItem_MouseLeave);
                        if (md.ShortCutID != null && md.ShortCutID.toInt32()!=0)
                        {
                            menuItem.ShortcutKeys =getShortCutKeys(md.ShortCutID.toInt32());
                        }
                        MenuItem.DropDownItems.Add(menuItem);

                        fnAddChildMenu(menuItem, md.id);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void PopulateDummyMenus()
        {
            List<MenuDetail> formMenus = m_MenuDetails.Where(x => x.isForm == true
             && x.MenuVisible == true).ToList();
            dummymenustrip.Items.Clear();
            foreach (MenuDetail md in formMenus)
            {
                ToolStripMenuItem menuItem = new ToolStripMenuItem(md.MenuName);
                menuItem.Tag = md;
                menuItem.Name = md.MenuName;
                menuItem.Image = UICommon.byteArrayToImage(md.Icon);
                menuItem.Click += new EventHandler(ToolStripMenuItem_Click);
                if (md.ShortCutID != null && md.ShortCutID.toInt32() != 0)
                {
                    menuItem.ShortcutKeys = getShortCutKeys(md.ShortCutID.toInt32());
                }
                dummymenustrip.Items.Add(menuItem);

            }
        }
        public Keys getShortCutKeys(int id)
        {
            Keys _key = (Keys)id;
            return _key;
        }
        public bool isVisibleMenuInsideModule(int iModuleID)
        {
            if (m_MenuDetails.Where(x => x.FK_ModuleID == iModuleID && x.MenuVisible == true).ToList().Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void PopulateTabImages()
        {
            tabImages = new ImageList();
            foreach (MenuDetail md in db.MenuDetails.ToList())
            {
                if (md.Icon != null)
                {
                    tabImages.Images.Add(md.id.ToString(), ANIHelper.byteArrayToImage(md.Icon));
                }
            }
            tabMain.ImageList = tabImages;
        }
        public void InitUserMenu()
        {
            userContext = new ContextMenu();
            userContext.MenuItems.Clear();
            menuItemUser = new MenuItem("Log In");
            menuItemUser.Click += new EventHandler(menuItemUser_Click);            
            userContext.MenuItems.Add(menuItemUser);

            menuItemOpenCompany = new MenuItem("Open Company");
            menuItemOpenCompany.Click += MenuItemCompany_Click;
            userContext.MenuItems.Add(menuItemOpenCompany);
        }

        private void MenuItemCompany_Click(object sender, EventArgs e)
        {
            if (UICommon.isLogined)
            {
                LogOut(false);
            }
            frmOpenCompany frm = new frmOpenCompany();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                NewDashboardView_Load(null, null);
            }
        }

        private void AddComponents()
        {
            if (blnAddComponentThreadEnd)
            {
                blnAddComponentThreadEnd = false;
                atdashflowpanel.Controls.Clear();
                usrBanner bnr = new usrBanner();
                bnr.lblCaption.BackColor = Color.Transparent;
                bnr.lblCaption.Text = sCaption;
                bnr.ShowCompanyLogo();
                bnr.Width = atdashflowpanel.Width - 20;
                bnr.Dock = DockStyle.Top;
                atdashflowpanel.Controls.Add(bnr);
                
                Thread thread = new Thread(AddComponentsInThread);
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
            }
        }

        private void AddComponentsInThread()
        {
            try
            {
                int iMargin = 10;
                Padding padding = new System.Windows.Forms.Padding(iMargin, iMargin, 0, 0);
                //this.InvokeEx(x =>lblLoading.Visible = true);
                if (!GlobalFunctions.blnDisableGraphInDashboard)
                {
                    if (GlobalFunctions.blnCashandBankBalancesInDashboard)
                    {
                        usrBalancesView _usrBalance = new usrBalancesView();
                        _usrBalance.lblUsrCap.Text = MessageKeys.MsgCash + " && " + MessageKeys.MsgBank;
                        _usrBalance.spName = "spDashboardCashAndBankBalances";
                        _usrBalance.Margin = padding;
                        _usrBalance.fnPopulateBalances();
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(_usrBalance));
                    }

                    if (GlobalFunctions.blnPartyBalancesInDashboard)
                    {
                        usrBalancesView _usrDebtorsBalance = new usrBalancesView();
                        _usrDebtorsBalance.lblUsrCap.Text = MessageKeys.MsgParty;
                        _usrDebtorsBalance.spName = "spDashboardDebtorsBalances";
                        _usrDebtorsBalance.Margin = padding;
                        _usrDebtorsBalance.fnPopulateBalances();
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(_usrDebtorsBalance));
                    }

                    if (GlobalFunctions.blnSupplierBalancesInDashboard)
                    {
                        usrBalancesView _usrCreditorsBalance = new usrBalancesView();
                        _usrCreditorsBalance.lblUsrCap.Text = MessageKeys.MsgSupplier;
                        _usrCreditorsBalance.spName = "spDashboardCreditosBalances";
                        _usrCreditorsBalance.Margin = padding;
                        _usrCreditorsBalance.fnPopulateBalances();
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(_usrCreditorsBalance));
                    }
                    if (GlobalFunctions.blnGraphIncomeExpense)
                    {
                        atGraphIncomeExpense atIncomeExpence = new atGraphIncomeExpense();
                        atIncomeExpence.PopulateGraph();
                        atIncomeExpence.BorderStyle = BorderStyle.None;
                        atIncomeExpence.Size = new System.Drawing.Size(545, 300);
                        atIncomeExpence.Margin = padding;
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(atIncomeExpence));
                    }
                    if (GlobalFunctions.blnGraphAccountGroup)
                    {
                        atGraphAccountGroupBalance atAccountGroup = new atGraphAccountGroupBalance();
                        atAccountGroup.PopulateGraph();
                        atAccountGroup.BorderStyle = BorderStyle.None;
                        atAccountGroup.Size = new System.Drawing.Size(545, 300);
                        atAccountGroup.Margin = padding;
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(atAccountGroup));
                    }
                    if (GlobalFunctions.blnGraphSales)
                    {
                        atGraphSales atGrSales = new atGraphSales();
                        atGrSales.PopulateGraph();
                        atGrSales.BorderStyle = BorderStyle.None;
                        atGrSales.Size = new System.Drawing.Size(545, 300);
                        atGrSales.Margin = padding;
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(atGrSales));
                    }
                    if (GlobalFunctions.blnGraphPurchase)
                    {
                        atGraphPurchase atGrPurchase = new atGraphPurchase();
                        atGrPurchase.PopulateGraph();
                        atGrPurchase.BorderStyle = BorderStyle.None;
                        atGrPurchase.Size = new System.Drawing.Size(545, 300);
                        atGrPurchase.Margin = padding;
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(atGrPurchase));
                    }
                    if (GlobalFunctions.blnReorderReminderInDashboard)
                    {
                        ReorderReminderView reorderRemView = new ReorderReminderView();
                        reorderRemView.fnPopulateReorder();
                        reorderRemView.Size = new System.Drawing.Size(545, 300);
                        reorderRemView.Margin = padding;
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(reorderRemView));
                    }
                    if (GlobalFunctions.blnGraphFastMovingItems)
                    {
                        GraphFastMovingItems fastMoving = new GraphFastMovingItems();
                        fastMoving.PopulateGraph();
                        fastMoving.Size = new System.Drawing.Size(545, 300);
                        fastMoving.Margin = padding;
                        this.InvokeEx(x => atdashflowpanel.Controls.Add(fastMoving));
                    }

                }
                int _UserID = GlobalFunctions.LoginUserID.ToInt32();
                int _Receipt = db.ChequeReminderSettings.Where(x => x.FK_UserID == _UserID).Select(x => x.Receipt).SingleOrDefault().ToInt32();
                int _Payment = db.ChequeReminderSettings.Where(x => x.FK_UserID == _UserID).Select(x => x.Payment).SingleOrDefault().ToInt32();
                int _DocRemindStatus = db.DocumentReminderSettings.Where(x => x.FK_UserID == _UserID).Select(x => x.Status).SingleOrDefault().ToInt32();
                if (_Receipt != 0)
                {
                    ChequeReminderView chequereminder = new ChequeReminderView();
                    chequereminder.fnPopulateChequeReminderReceipt();
                    chequereminder.lblUsrCap.Text = MessageKeys.MsgChequeReminderReceipt;
                    chequereminder.Size = new System.Drawing.Size(545, 300);
                    chequereminder.Margin = padding;
                    this.InvokeEx(x => atdashflowpanel.Controls.Add(chequereminder));
                }
                if (_Payment != 0)
                {
                    ChequeReminderView chequereminder = new ChequeReminderView();
                    chequereminder.fnPopulateChequeReminderPayment();
                    chequereminder.lblUsrCap.Text = MessageKeys.MsgChequeReminderPayment;
                    chequereminder.Size = new System.Drawing.Size(545, 300);
                    chequereminder.Margin = padding;
                    this.InvokeEx(x => atdashflowpanel.Controls.Add(chequereminder));
                }
                if (_DocRemindStatus == 1)
                {
                    DocumentReminderView documentreminder = new DocumentReminderView();
                    documentreminder.fnPopulateDocumentReminderReceipt();
                    documentreminder.Size = new System.Drawing.Size(545, 300);
                    documentreminder.Margin = padding;
                    this.InvokeEx(x => atdashflowpanel.Controls.Add(documentreminder));
                    if (!documentreminder.IsEmpty)
                    {
                        this.InvokeEx(x =>
                        {
                            DocumentExpiryReminderView view = new DocumentExpiryReminderView(documentreminder.DataSource.Copy());
                            view.ShowDialog();
                        });
                    }
                }
                if (GlobalFunctions.iBatchExpiryDays != -1)
                {
                    BatchExpiryView batchExpiryView = new BatchExpiryView();
                    batchExpiryView.fnPopulateBatchExpiry();
                    batchExpiryView.lblUsrCap.Text = MessageKeys.MsgBatchExpiry;
                    batchExpiryView.Size = new System.Drawing.Size(545, 300);
                    batchExpiryView.Margin = padding;
                    this.InvokeEx(x => atdashflowpanel.Controls.Add(batchExpiryView));
                    if (!batchExpiryView.IsEmpty)
                    {
                        this.InvokeEx(x =>
                        {
                            BatchExpiryReminderView view = new BatchExpiryReminderView(batchExpiryView.DataSource.Copy());
                            view.ShowDialog();
                        });
                    }
                }
                if (db.ServiceContracts.Any())
                {
                    ServiceContractReminderView amcRemView = new ServiceContractReminderView();
                    amcRemView.fnPopulateServiceContractReminder();
                    amcRemView.Size = new System.Drawing.Size(545, 300);
                    amcRemView.Margin = padding;
                    this.InvokeEx(x => atdashflowpanel.Controls.Add(amcRemView));
                }
                if(GlobalFunctions.blnManpowerSupplyManagement)
                {
                    DataSet dataSet = new DataSet();
                    SqlHelper sqlHelper = new SqlHelper();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("ProductID",  -1),
                        new SqlParameter("BranchID", GlobalFunctions.LoginLocationID),
                        new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID),
                        new SqlParameter("ExpiryDays", 100)
                    };
                    dataSet = sqlHelper.ExecuteProcedure("SPProfileDocumentsReport", sqlParameters);
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        ProfileDocumentsExpiryReminderView view = new ProfileDocumentsExpiryReminderView(dataSet.Tables[0]);
                        view.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            finally
            {
                blnAddComponentThreadEnd = true;
                //this.InvokeEx(x => lblLoading.Visible = false);
            }

        }
        private void Login()
        {
            LoginView frmLogin = new UI.LoginView();
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                if (UICommon.IsNewCompany)
                {
                    MenuDetail menuDetail = db.MenuDetails.Where(x => x.id == (int)EnContextID.ADM_CompanyView).SingleOrDefault();
                    NewDash.fnActivateDialog("ERP.ADM.Masters", "atACC.ADM.Masters.CompanyView", menuDetail);
                    
                    if(GlobalFunctions.POSMode)
                    {
                        //Enabling POS
                        ANISeting seting = db.ANISetings.Where(x => x.id == (int)ENANISettings.POS).SingleOrDefault();
                        seting.Value = true;
                        db.SaveChanges();

                        //Adding to Favorites
                        MenuDetail menudetail = db.MenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSView).SingleOrDefault();
                        string sMenuCaption = db.MenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSView).Select(x => x.MenuCaption).SingleOrDefault();

                        bool blnFavFound = false;
                        foreach (atDashbutton btn in pnlFavourites.Controls)
                        {
                            FavouriteItem itm = (FavouriteItem)btn.Tag;
                            MenuDetail menuItm = (MenuDetail)itm.menuItem;
                            if (menuItm.id == menudetail.id)
                            {
                                blnFavFound = true;
                            }
                        }
                        if (!blnFavFound)
                        {
                            FavouriteItem favouriteItem = new FavouriteItem
                            {
                                Text = sMenuCaption,
                                menuItem = menudetail
                            };
                            favouriteItem.Path = favouriteItem.Text;
                            AddToFavouriteList(favouriteItem);
                            AddFavouriteDb(favouriteItem.Path, menudetail.id);
                        }
                    }
                    UICommon.IsNewCompany = false;
                }
                tbpDash.BackgroundImage = null;
                UICommon.isLogined = true;
                menuItemUser.Text = "Log Out";
                lblCompany.Text = GlobalFunctions.DatabaseName + "  |  " + GlobalFunctions.sLoginLocation;
                PopulateMenuDetails();
                ShowLoginEmployeeImage();
                fnPopulateModules();
                PopulateFavourites();
                FillAllMenus();
                AddComponents();
                PopulateDummyMenus();
                UpdateReminder();
                atdashflowpanel.Visible = tabMain.Visible = lblTime.Visible = btnTime.Visible =
                    grpsearch.Visible = true;
            }
        }
        public void LogOut(bool blnShowLogIn = true)
        {
            menuItemUser.Text = "Log In";
            UICommon.isLogined = false;
            pnlMainMenus.Controls.Clear();
            pnlMainMenus.Controls.Add(CreateDashButton());
            pnlFavourites.Controls.Clear();
            tbpDash = tabMain.TabPages["tbpDashboard"];
            tbpDash.Text = "Dashboard";
            tabMain.TabPages.Clear();
            tabMain.TabPages.Add(tbpDash);
            atdashflowpanel.Controls.Clear();
            lstAllmenus.Visible = false;
            lblUserName.Text = "---";
            pnlRemindContain.Visible = false;
            lblnoofNotifications.Visible = false;
            atdashflowpanel.Visible = tabMain.Visible = lblTime.Visible = btnTime.Visible =
                grpsearch.Visible = pnlRemindContain.Visible = false;
            SetBackGroundImage();
            if (blnShowLogIn)
            {
                Login();
            }
        }
        private void AddToFavourite()
        {
            int _menuid=0;
            string sMenuCaption = "";
            if (ActiveForm is NewDashboardView)
            {
                TabPage tbp = tabMain.SelectedTab;
                if (tbp == null) { atMessageBox.Show(MessageKeys.MsgNothingToAdd); return; }
                if (tbp.Tag == null) { atMessageBox.Show(MessageKeys.MsgNothingToAdd); return; }
                _menuid = (int)tbp.Tag;
                sMenuCaption = tbp.Text;
            }
            else
            {
               
            }
            MenuDetail menudetail = db.MenuDetails.Where(x => x.id == _menuid).SingleOrDefault();
            if (menudetail == null) { MessageBox.Show(MessageKeys.MsgNothingToAdd); return; }
            if (!menudetail.isForm.toBool()) { atMessageBox.Show(MessageKeys.MsgInvalidMenu); return; }
            foreach (atDashbutton btn in pnlFavourites.Controls)
            {
                FavouriteItem itm = (FavouriteItem)btn.Tag;
                MenuDetail menuItm = (MenuDetail)itm.menuItem;
                if (menuItm.id == menudetail.id)
                {
                    atMessageBox.Show(MessageKeys.MsgMenuAlreadyExists);
                    return;
                }
            }
            FavouriteItem favouriteItem = new FavouriteItem();
            favouriteItem.Text = sMenuCaption;
            favouriteItem.menuItem = menudetail;
            favouriteItem.Path = favouriteItem.Text;
            AddToFavouriteList(favouriteItem);
            AddFavouriteDb(favouriteItem.Path, menudetail.id);
        }
        public Size ResizeKeepAspect(Size src, int maxWidth, int maxHeight, bool enlarge = false)
        {
            maxWidth = enlarge ? maxWidth : Math.Min(maxWidth, src.Width);
            maxHeight = enlarge ? maxHeight : Math.Min(maxHeight, src.Height);

            decimal rnd = Math.Min(maxWidth / (decimal)src.Width, maxHeight / (decimal)src.Height);
            return new Size((int)Math.Round(src.Width * rnd), (int)Math.Round(src.Height * rnd));
        }
        public void AddToFavouriteList(FavouriteItem favouriteItem)
        {
            MenuDetail menudetail = (MenuDetail)favouriteItem.menuItem;
            atDashbutton btn = new atDashbutton();
            btn.ForeColor = System.Drawing.Color.White;
            btn.Name = menudetail.MenuName;
            btn.Size = new System.Drawing.Size(190, 35);
            btn.Font = new Font("Open Sans", 9f);
            switch (GlobalFunctions.LanguageCulture.ToString2())
            {
                case "":
                    btn.Text = menudetail.FullCaption;
                    break;
                case "en-US":
                    btn.Text = menudetail.FullCaption;
                    break;
                case "ar-QA":
                    btn.Text = menudetail.FullCaptionArabic == null ? menudetail.FullCaption : menudetail.FullCaptionArabic;
                    break;
                case "fr-FR":
                    btn.Text = menudetail.CaptionFrench == null ? menudetail.MenuCaption : menudetail.CaptionFrench;
                    break;
                case "ml-IN":
                    btn.Text = menudetail.CaptionMalayalam == null ? menudetail.MenuCaption : menudetail.CaptionMalayalam;
                    break;
                case "hi-IN":
                    btn.Text = menudetail.CaptionHindi == null ? menudetail.MenuCaption : menudetail.CaptionHindi;
                    break;
                case "es-ES":
                    btn.Text = menudetail.CaptionSpanish == null ? menudetail.MenuCaption : menudetail.CaptionSpanish;
                    break;
                case "si-LK":
                    btn.Text = menudetail.CaptionSinhala == null ? menudetail.MenuCaption : menudetail.CaptionSinhala;
                    break;
            }
            btn.Tag = favouriteItem;
            if (menudetail.Icon != null)
            {
                Image favImage = UICommon.byteArrayToImage(menudetail.Icon);
                Size destSize = ResizeKeepAspect(favImage.Size, 30, 30, false);
                Bitmap bmp = new Bitmap(favImage, destSize);
                btn.Image = bmp;
            }
            tooltips.SetToolTip(btn, favouriteItem.Path);
            btn.ContextMenu = favouriteContext;
            btn.fnMouseDown += (snd, e) =>
                {
                      if (e.Button == System.Windows.Forms.MouseButtons.Right)
                      {
                            favouriteContext.Show(btn, e.Location);
                      }
                
                };
            btn.fnMouseClick += (snd, e) =>
            {
                try
                    {
                        if (menudetail.isDialog.toBool())
                        {
                            if (menudetail.AssemblyName == "")
                            {
                                this.Cursor = Cursors.WaitCursor;
                                NewDash.fnActivateProcess(menudetail.ClassName, menudetail);
                                this.Cursor = Cursors.Arrow;
                            }
                            else
                            {
                                NewDash.fnActivateDialog(menudetail.AssemblyName, menudetail.ClassName,menudetail);
                            }
                        }
                        else
                        {
                            if (menudetail.AssemblyName == "")
                            {
                                this.Cursor = Cursors.WaitCursor;
                                NewDash.fnActivateProcess(menudetail.ClassName, menudetail);
                                this.Cursor = Cursors.Arrow;
                            }
                            else
                            {
                                this.Cursor = Cursors.WaitCursor;
                                NewDash.fnActivateForm(menudetail.AssemblyName, menudetail.ClassName, menudetail);
                                this.Cursor = Cursors.Arrow;
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
            };
            pnlFavourites.Controls.Add(btn);
        }
        public void AddFavouriteDb(string sFavouritePath, int imenuid)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                if (sdb.Favourites.Where(x => x.id == imenuid).Any())
                {
                    Favourite favExisting = sdb.Favourites.Where(x => x.id == imenuid).SingleOrDefault();
                    sdb.Favourites.DeleteObject(favExisting);
                }
                Favourite favourite = new Favourite();
                favourite.id = imenuid;
                favourite.FavouritePath = sFavouritePath;
                sdb.Favourites.AddObject(favourite);
                sdb.SaveChanges();
            }
        }
        public void DeleteFromFavourite(int imenuid)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                if (sdb.Favourites.Where(x => x.id == imenuid).Any())
                {
                    Favourite favExisting = sdb.Favourites.Where(x => x.id == imenuid).SingleOrDefault();
                    sdb.Favourites.DeleteObject(favExisting);
                }
                sdb.SaveChanges();
            }
        }
        public void PopulateFavourites()
        {
            pnlFavourites.Controls.Clear();
            List<Favourite> entFavourites = new List<Favourite>();
            SettingsDbEntities sdb = new SettingsDbEntities();
            entFavourites = sdb.Favourites.ToList();
            foreach (Favourite favourite in entFavourites)
            {
                MenuDetail menudetail = GlobalFunctions.entMenuDetails.Where(x => x.id == favourite.id).SingleOrDefault();
                if (menudetail != null && menudetail.MenuVisible.toBool())
                {
                    FavouriteItem favouriteItem = new FavouriteItem();
                    favouriteItem.Text = favourite.FavouritePath;
                    favouriteItem.menuItem = menudetail;
                    favouriteItem.Path = favourite.FavouritePath;
                    AddToFavouriteList(favouriteItem);
                }
            }
        }
        private void ApplyListboxDesign()
        {
            lstAllmenus = new ListBox();
           
            lstAllmenus.BackColor = System.Drawing.Color.White;
            lstAllmenus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            lstAllmenus.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lstAllmenus.ForeColor = System.Drawing.Color.Blue;
            lstAllmenus.FormattingEnabled = true;
            lstAllmenus.HorizontalScrollbar = true;
            lstAllmenus.ItemHeight = 15;
            lstAllmenus.Location = new System.Drawing.Point(6, 60);
            lstAllmenus.Name = "lstAllmenus";
            lstAllmenus.Size = new System.Drawing.Size(350, 345);
            lstAllmenus.TabIndex = 41;
            lstAllmenus.Visible = false;
            lstAllmenus.Items.Clear();
            lstAllmenus.Click += (sndr, ee) =>
                {
                    lstAllmenus.Visible = false;
                    ActivateSearchListForm();
                    txtSearch.Text = "";
                    txtSearch.Focus();
                    
                };
            this.Controls.Add(lstAllmenus);
            
        }
        private void ActivateSearchListForm()
        {
            if (UICommon.isLogined && lstAllmenus.SelectedItem != null)
            {
                AllMenuClass allmenuclass = (AllMenuClass)lstAllmenus.SelectedItem;
                MenuDetail menudetail = allmenuclass.Md;
                UICommon common = new UICommon();
                if (menudetail.AssemblyName == "")
                {
                    this.Cursor = Cursors.WaitCursor;
                    NewDash.fnActivateProcess(menudetail.ClassName, menudetail);
                    this.Cursor = Cursors.Arrow;
                }
                else
                {
                    if (menudetail.isDialog.toBool())
                    {
                        NewDash.fnActivateDialog(menudetail.AssemblyName, menudetail.ClassName, menudetail);
                    }
                    else
                    {
                        this.Cursor = Cursors.WaitCursor;
                        NewDash.fnActivateForm(menudetail.AssemblyName, menudetail.ClassName, menudetail);
                        this.Cursor = Cursors.Arrow;
                    }
                }
            }
        }
        public void FillAllMenus()
        {  
            entAllMenuList = new List<AllMenuClass>();
            entAllMenuList = (from md in m_MenuDetails
                              join parent in m_MenuDetails
                              on md.Parentid equals parent.id
                              join mdl in m_Modules
                              on parent.FK_ModuleID equals mdl.id
                              where md.isForm == true && md.MenuVisible == true && parent.MenuVisible == true && mdl.status == true
                              select new AllMenuClass
                              {
                                  id = md.id,
                                  Md = md,
                                  MenuName = md.MenuName,
                                  MenuCaption = md.FullCaption,
                                  Parent = parent
                              }).ToList();
            foreach (AllMenuClass allmenu in entAllMenuList)
            {
                switch (GlobalFunctions.LanguageCulture.ToString2())
                {
                    case "":
                        allmenu.MenuCaption = allmenu.Parent.MenuCaption + @" \ " + allmenu.MenuCaption;
                        break;
                    case "en-US":
                        allmenu.MenuCaption = allmenu.Parent.MenuCaption + @" \ " + allmenu.MenuCaption;
                        break;
                    case "ar-QA":
                        allmenu.MenuCaption = allmenu.Parent.CaptionArabic + @" \ " + allmenu.Md.CaptionArabic;
                        break;
                    case "fr-FR":
                        allmenu.MenuCaption = allmenu.Parent.CaptionFrench + @" \ " + allmenu.Md.CaptionFrench;
                        break;
                    case "ml-IN":
                        allmenu.MenuCaption = allmenu.Parent.CaptionMalayalam + @" \ " + allmenu.Md.CaptionMalayalam;
                        break;
                    case "hi-IN":
                        allmenu.MenuCaption = allmenu.Parent.CaptionHindi + @" \ " + allmenu.Md.CaptionHindi;
                        break;
                    case "es-ES":
                        allmenu.MenuCaption = allmenu.Parent.CaptionSpanish + @" \ " + allmenu.Md.CaptionSpanish;
                        break;
                    case "si-LK":
                        allmenu.MenuCaption = allmenu.Parent.CaptionSinhala + @" \ " + allmenu.Md.CaptionSinhala;
                        break;
                }
            }
            lstAllmenus.DisplayMember = "MenuCaption";
            lstAllmenus.ValueMember = "MenuName";
            bndAllmenus.DataSource = entAllMenuList;
            lstAllmenus.DataSource = bndAllmenus;
        }
        public void ToggleDashboard()
        {
            if (UICommon.CurrentDashboardState == DashboardState.Opened)
            {
                pnlfavline1.Visible = false;
                btnFavourites.Visible = false;
                UICommon.CurrentDashboardState = DashboardState.Closed;
                pnlLeft.Width = 45;
                Properties.Settings.Default.HideLeftPanel = true;
                Properties.Settings.Default.Save();
            }
            else
            {
                pnlfavline1.Visible = true;
                btnFavourites.Visible = true;
                UICommon.CurrentDashboardState = DashboardState.Opened;
                pnlLeft.Width = 200;
                Properties.Settings.Default.HideLeftPanel = false;
                Properties.Settings.Default.Save();
            }
            if (!UICommon.isLogined)
            {
                SetBackGroundImage();
            }
        }
        private void RefreshDatabaseConnection()
        {
            if ((DateTime.Now - dtLastDBRefreshTime).Minutes >= GlobalFunctions.iRefreshDBInterval)
            {
                db.Companies.FirstOrDefault();
                dtLastDBRefreshTime = DateTime.Now;
            }
        }
        #endregion
        #region Control Events
        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem menuItem = (ToolStripMenuItem)sender;
                if (menuItem.Tag != null)
                {
                    if (menuItem.Tag is MenuDetail)
                    {
                        int menuid = ((MenuDetail)menuItem.Tag).id;
                        MenuDetail md = m_MenuDetails.Where(x => x.id == menuid).Single();
                        UICommon common = new UICommon();
                        if (md.AssemblyName != "" && md.ClassName != "")
                        {
                            if (md.isDialog.toBool())
                            {
                                NewDash.fnActivateDialog(md.AssemblyName, md.ClassName, md);
                            }
                            else
                            {
                                this.Cursor = Cursors.WaitCursor;
                                NewDash.fnActivateForm(md.AssemblyName, md.ClassName, md);
                            }
                        }
                        else if (md.ClassName != "")
                        {
                            this.Cursor = Cursors.WaitCursor;
                            NewDash.fnActivateProcess(md.ClassName, md);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }
        void menuItemUser_Click(object sender, EventArgs e)
        {
           if (UICommon.isLogined)
            {
                LogOut();
            }
            else
            {
                Login();
            }
        }
        private void SetBackGroundImage()
        {
            pnlCenter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            if (GlobalFunctions.iCurrentRegistrationMode == (int)ENRegistrationModes.Demo)
            {
                pnlCenter.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.MDIDemo);
            }
            else
            {
                if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition || GlobalFunctions.iCurrentEdition == (int)ENEditions.POSStandardEdition)
                {
                    pnlCenter.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.MDIBasic);
                }
                else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.StandardEdition)
                {
                    pnlCenter.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.MDIStandard);
                }
                else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.PremiumEdition)
                {
                    pnlCenter.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.MDIPremium);
                }
                else
                {
                    pnlCenter.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.MDIBasic);
                }
            }
        }
        private void NewDashboardView_Load(object sender, EventArgs e)
        {
            try
            {
                if (atLocalSettings.Default.SecondDisplay)
                {
                    GlobalFunctions.frmSecond = new SecondDisplayView();
                    GlobalFunctions.frmSecond.Show();
                }
                this.Text = MessageKeys.MsgApplicationName;
                lblCompany.Text = GlobalFunctions.DatabaseName;
                picBox.BackgroundImage = UICommon.byteArrayToImage(GlobalFunctions._oemData.POSLogo);
                pnlMainMenus.Controls.Clear();
                pnlMainMenus.Controls.Add(CreateDashButton());
                m_DefaultMenus = db.DefaultMenus.ToList();
                GlobalFunctions.fnLoadCompanyDetails();
                PopulateTabImages();
                InitUserMenu();
                CreateFavouriteContext();
                atdashflowpanel.Controls.Clear();
                SetBackGroundImage();
                atdashflowpanel.Visible = tabMain.Visible = false;
                if(sender !=null) btnMaximize_Click(null, null);
                this.Refresh();
                Login();
                ShowSubscriptionEndNotification();
                CheckSystemDateAndInstallationDate();

                
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                Close();
            }
        }
        private void NewDashboardView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (GlobalFunctions.sAutoBackupPath != "" && GlobalFunctions.blnBackupWhileLogoff)
            {
                UICommon.AutoBackup(false);
            }
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClose, MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
                this.Height = Screen.PrimaryScreen.WorkingArea.Height;
                this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            }
            else
            {
                WindowState = FormWindowState.Maximized;
            }
        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btnUserImage_MouseClick(object sender, MouseEventArgs e)
        {
            userContext.Show(btnUserImage, new Point(e.X, e.Y));
        }
        private void btnFav_Click(object sender, EventArgs e)
        {
            AddToFavourite();
        }
        void favMenuItem_Click(object sender, EventArgs e)
        {
            if (favouriteContext.SourceControl != null)
            {
                FavouriteItem item = (FavouriteItem)((atDashbutton)favouriteContext.SourceControl).Tag;
                MenuDetail menudetail = (MenuDetail)item.menuItem;
                DeleteFromFavourite(menudetail.id);
                PopulateFavourites();
            }

        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (UICommon.isLogined == false) { lstAllmenus.Visible = false; return; }
            bndAllmenus.DataSource = entAllMenuList.Where(x => x.MenuCaption.ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
            lstAllmenus.Top = grpsearch.Top + grpsearch.Height;// txtSearch.Top + txtSearch.Height+10;
            lstAllmenus.Left = grpsearch.Left + txtSearch.Left;// pnlHeader.Left + grpsearch.Left;
            if (lstAllmenus.Width < grpsearch.Width) lstAllmenus.Width = grpsearch.Width;
            if (txtSearch.Text != "")
            {
                lstAllmenus.Visible = true;
            }
            else
            {
                lstAllmenus.Visible = false;
            }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    lstAllmenus.Visible = false;
                    break;
                case Keys.Down:
                    if (lstAllmenus.SelectedIndex < lstAllmenus.Items.Count - 1)
                    {
                        lstAllmenus.SelectedIndex = lstAllmenus.SelectedIndex + 1;
                        e.Handled = true;
                    }
                    break;
                case Keys.Up:
                    if (lstAllmenus.SelectedIndex!=0)
                    {
                        lstAllmenus.SelectedIndex = lstAllmenus.SelectedIndex - 1;
                        e.Handled = true;
                    }
                    break;
                case Keys.Return:
                    lstAllmenus.Visible = false;
                    ActivateSearchListForm();
                    txtSearch.Text = "";
                    txtSearch.Focus();
                    break;
            }
            
        }
        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (!UICommon.isLogined)
            {
                tbpDash.BackgroundImage = null;
            }
            ToggleDashboard();
            usrBanner bnr = new usrBanner();
            bnr.Dock = DockStyle.Top;
        }
        private void tmrdash_Tick(object sender, EventArgs e)
        {
            if (UICommon.CurrentDashboardState == DashboardState.Closed)
            {
                if (pnlLeft.Width > 60)
                {
                    pnlLeft.Width = pnlLeft.Width - 30;
                }
                else
                {
                    pnlLeft.Width = 60;
                    tmrdash.Stop();
                    tmrdash.Enabled = false;
                    if (!UICommon.isLogined)
                    {
                        SetBackGroundImage();
                    }
                }
            }
            else
            {
                if (pnlLeft.Width < 185)
                {
                    pnlLeft.Width = pnlLeft.Width + 30;
                }
                else
                {
                    pnlLeft.Width = 185;
                    tmrdash.Stop();
                    tmrdash.Enabled = false;
                    if (!UICommon.isLogined)
                    {
                        SetBackGroundImage();
                    }
                }

            }
            pnlLeft.Invalidate();
            pnlLeft.Refresh();
            this.Refresh();

           
        }

        private void NewDashboardView_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control==true && e.KeyCode==Keys.F12)
            {
                ShowStockMonitor();
            }
            if(e.Control==true && e.KeyCode==Keys.F9)
            {
                ShowPurchaseSalesHistory();
            }
            if(e.Control==true && e.KeyCode==Keys.F11)
            {
                MenuDetail _posMenu = GlobalFunctions.entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSView).SingleOrDefault();
                if (_posMenu!=null && _posMenu.MenuVisible.toBool())
                {
                    UIHelper uIHelper = new UIHelper();
                    uIHelper.ActivateDialog((int)EnContextID.ANI_POSView);
                }
                
            }
            if (e.Control == true && e.Shift == true && e.KeyCode == Keys.P && GlobalFunctions.blnEnablePOS)
            {
                MenuDetail menudetail = db.MenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSView).SingleOrDefault();
                 string sMenuCaption  = db.MenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSView).Select(x=>x.MenuCaption).SingleOrDefault();

                foreach (atDashbutton btn in pnlFavourites.Controls)
                {
                    FavouriteItem itm = (FavouriteItem)btn.Tag;
                    MenuDetail menuItm = (MenuDetail)itm.menuItem;
                    if (menuItm.id == menudetail.id)
                    {
                        atMessageBox.Show(MessageKeys.MsgMenuAlreadyExists);
                        return;
                    }
                }

                FavouriteItem favouriteItem = new FavouriteItem();
                favouriteItem.Text = sMenuCaption;
                favouriteItem.menuItem = menudetail;
                favouriteItem.Path = favouriteItem.Text;
                AddToFavouriteList(favouriteItem);
                AddFavouriteDb(favouriteItem.Path, menudetail.id);
            }
        }
        private void ShowStockMonitor()
        {
            try
            {
                StockMonitorView _stockMonitor = new StockMonitorView(0);
                _stockMonitor.ShowDialog();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void ShowPurchaseSalesHistory()
        {
            try
            {
                PurchaseSalesHistoryView _frm = new PurchaseSalesHistoryView();
                _frm.ShowDialog();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        

        private void NewDashboardView_Shown(object sender, EventArgs e)
        {
            //SetBackGroundImage();
            
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                #region Save Previous Page
                if (tabMain.SelectedTab != null)
                {
                    if (UICommon.PreviousPages.Contains(tabMain.SelectedTab))
                    {
                        UICommon.PreviousPages.Remove(tabMain.SelectedTab);
                    }
                    UICommon.PreviousPages.Insert(0, tabMain.SelectedTab);
                }
                #endregion
            }
            catch
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = blnAddComponentThreadEnd ? DateTime.Now.ToShortDateString() + "   " + DateTime.Now.ToString("hh:mm tt") : lblLoading.Text;
            if (GlobalFunctions.blnRefreshNotification || (DateTime.Now - _dtLastReminderTime).TotalSeconds > 60)
            {
                UpdateReminder();
                GlobalFunctions.blnRefreshNotification = false;
            }            
            if (GlobalFunctions.blnRefreshDatabaseConnection)
            {
                RefreshDatabaseConnection();
            }
        }

        private void btnNotify_Click(object sender, EventArgs e)
        {
            if (pnlRemindContain.Visible)
            {
                pnlRemindContain.Visible = false;
            }
            else
            {
                UpdateReminder();
                pnlRemindContain.Visible = true;
            }
        }

        private void lblCloseReminder_Click(object sender, EventArgs e)
        {
            pnlRemindContain.Visible = false;
        }

        private void lblRemindCap_Click(object sender, EventArgs e)
        {
            UpdateReminder();
        }


        #endregion

        //private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //if (tabMain.SelectedTab == tbpDashboard)
        //    //{
        //    //    AddComponents();
        //    //}
        //}
    }


    public class ApiResponse
    {
        [JsonProperty("infoMessages")]
        public List<Message> InfoMessages { get; set; }

        [JsonProperty("warningMessages")]
        public List<Message> WarningMessages { get; set; }

        [JsonProperty("errorMessages")]
        public List<Message> ErrorMessages { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }
    public class Message
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("message")]
        public string MessageText { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }
}
