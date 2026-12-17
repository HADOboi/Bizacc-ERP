using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Threading;
using System.Runtime.InteropServices;
using atACC.Common;
using atACC.Common.Classes;
using atACC.CRM.UI.UIClasses;
using atACCORM;
using atACC.CRM.ORM;
using atACC.CommonMessages;
using LocalORM;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.UserControls;
using atACCFramework.Common;
using atACC.CRM.UI.User_Controls;
using atACC.CRM.UI.Graphs;

namespace atACC.CRM.UI
{
    public partial class Dashboard : FormBase
    {
        #region Private Fields
        atACCContextEntities db;
        public List<MenuDetail> m_MenuDetails;
        public ImageList tabImages;
        public ContextMenu userContext;
        ContextMenu favouriteContext;
        ContextMenuStrip roomContext;
        MenuItem menuItemUser;
        TabPage tbpDash;
        TabPage tbpHom;
        bool LanguageSet = false;
        string strAddCaption;
        string strHomeCaption;
        string strDashboardCaption;
        bool _OnLoad;
        DateTime _dtLastReminderTime;
        enum ENStyle
        {
            List, Calendar
        }
        #endregion

        #region Constructor
        public Dashboard()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            tbpDash = tabMain.TabPages["tbpDashboard"];
            strAddCaption = "Add";
            strDashboardCaption = "Dashboard";
            picBox.BackgroundImage = UICommon.byteArrayToImage(GlobalFunctions._oemData.POSLogo);
            lblVersion.Text = GlobalFunctions.BuildVersion;
        }
        #endregion

        #region Menu Methods
        public void PopulateMenuDetails()
        {
            db = atContext.CreateContext();
            GlobalFunctions.LoadMenuDetails(ref db);
            m_MenuDetails = GlobalFunctions.entMenuDetails;
        }
        private void fnPopulateMenuStrips()
        {
            fnPopulateMenuByParentID(btnLead, 1501);
            fnPopulateMenuByParentID(btnDeal, 1502);
            fnPopulateMenuByParentID(btnSales, 1503);
            fnPopulateMenuByParentID(btnSupport, 1504);
            fnPopulateMenuByParentID(btnWarranty, 1505);
            fnPopulateMenuByParentID(btnTask, 1506);
            fnPopulateMenuByParentID(btnReports, 1507);
            fnPopulateMenuByParentID(btnSettings, 1508);
            fnPopulateMenuByParentID(btnHelp, 1509);
        }
        private void ApplyDesign(ref ToolStripMenuItem menuItem)
        {
            menuItem.BackColor = Color.DimGray; //.FromArgb(27, 33, 51);
            menuItem.ForeColor = Color.MintCream;
            menuItem.AutoSize = true;
            menuItem.Font = new System.Drawing.Font("Open Sans", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //menuItem.Size = new Size(130, 35);
        }
        private void fnPopulateMenuByParentID(Button parent, int parentID)
        {
            try
            {
                ContextMenuStrip menuStripAcc = new ContextMenuStrip();
                foreach (MenuDetail md in m_MenuDetails.Where(x => x.Parentid == parentID).OrderBy(x => x.DisplayPosition).ToList())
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
                        menuItem.Click += new EventHandler(ToolStripMenuItem_Click);
                        menuItem.MouseEnter += new EventHandler(menuItem_MouseEnter);
                        menuItem.MouseHover += new EventHandler(menuItem_MouseHover);
                        menuItem.MouseLeave += new EventHandler(menuItem_MouseLeave);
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
            ((ToolStripMenuItem)sender).ForeColor = Color.MintCream;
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
                        if (md.ShortCutID != null && md.ShortCutID.toInt32() != 0)
                        {
                            menuItem.ShortcutKeys = getShortCutKeys(md.ShortCutID.toInt32());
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
        private Keys getShortCutKeys(int id)
        {
            Keys _key = (Keys)id;
            return _key;
        }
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
                                if (md.ClassName == "atACC.ADM.Tools.InvoiceDesignerView")
                                    NewDash.fnActivateForm(md.AssemblyName, md.ClassName, md, 6);
                                else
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
        private void ShowContextMenu(Button button)
        {
            if (button.ContextMenuStrip != null)
            {
                button.ContextMenuStrip.Show(button, new Point(pnlOptional.Width, 0));
            }
        }
        public void CreateFavouriteContext()
        {
            favouriteContext = new ContextMenu();
            favouriteContext.MenuItems.Clear();
            MenuItem favMenuItem = new MenuItem("Delete");
            favMenuItem.Click += new EventHandler(favMenuItem_Click);
            favouriteContext.MenuItems.Add(favMenuItem);
        }
        void favMenuItem_Click(object sender, EventArgs e)
        {
            if (favouriteContext.SourceControl != null)
            {
                FavouriteItem item = (FavouriteItem)((atFavoritesButton)favouriteContext.SourceControl).Tag;
                MenuDetail menudetail = (MenuDetail)item.menuItem;
                DeleteFromFavourite(menudetail.id);
                PopulateFavourites();
            }
        }
        #endregion

        #region Populate Events
        private void ShowMoreInfo()
        {
            //pnlMoreInfo.Visible = false;
            //lblDbName.Text = GlobalFunctions.DatabaseName;
            lblFinancialYear.Text = GlobalFunctions.sfinancialPeriodName;
            lblBranchName.Text = db.Branches.Where(x => x.id == GlobalFunctions.LoginLocationID).SingleOrDefault().Name;
            lblDbName.Text = GlobalFunctions.DatabaseName;
        }
        private void PopulateLanguage()
        {
            SettingsDbEntities sdb = new SettingsDbEntities();
            cmbLanguage.DataSource = sdb.Languages.Where(x => x.id == 1 || x.id == 2).ToList();
            cmbLanguage.DisplayMember = "Name";
            cmbLanguage.ValueMember = "id";

            Language lang = sdb.Languages.Where(x => x.Active == true).SingleOrDefault();
            cmbLanguage.SelectedValue = lang.id;
            lblLanguage.Text = cmbLanguage.Text;
            LanguageSet = true;
        }
        public void InitUserMenu()
        {
            userContext = new ContextMenu();
            userContext.MenuItems.Clear();
            menuItemUser = new MenuItem("Log In");
            userContext.MenuItems.Add(menuItemUser);
        }
        public void ShowLoginEmployeeImage()
        {
            btnUserImage.BackgroundImage = null;
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            atACC.CRM.ORM.Employee employee = (from emp in dbCRM.Employees
                                               join user in dbCRM.CRMLoginUsers on emp.id equals user.FK_EmployeeID
                                               where user.id == GlobalFunctions.LoginUserID
                                               select emp).FirstOrDefault();
            if (employee != null)
            {
                int iEmployeeID = employee.id;
                lblUserName.Text = "Hai, " + employee.Name;
                lblEmployeeType.Text = employee.TB_ADM_MasterValue1.Description;
                lblUserName.Tag = employee.id;
                atACC.CRM.ORM.EmployeeDTL empDtl = dbCRM.EmployeeDTLs.Where(x => x.FK_EmployeeID == iEmployeeID).FirstOrDefault();
                if (empDtl != null && empDtl.EmployeeImage != null)
                {
                    btnUserImage.Image = null;
                    btnUserImage.BackgroundImage = ANIHelper.byteArrayToImage(empDtl.EmployeeImage);
                }
                else
                {
                    btnUserImage.Image = Properties.Resources.User1;
                    btnUserImage.BackgroundImage = null;
                }
            }
            else
            {
                lblUserName.Text = "Hai, Admin!";
                lblEmployeeType.Text = "Administrator";
                btnUserImage.Image = Properties.Resources.User1;
                btnUserImage.BackgroundImage = null;
            }
            btnUserImage.Refresh();
        }
        public Size ResizeKeepAspect(Size src, int maxWidth, int maxHeight, bool enlarge = false)
        {
            maxWidth = enlarge ? maxWidth : Math.Min(maxWidth, src.Width);
            maxHeight = enlarge ? maxHeight : Math.Min(maxHeight, src.Height);

            decimal rnd = Math.Min(maxWidth / (decimal)src.Width, maxHeight / (decimal)src.Height);
            return new Size((int)Math.Round(src.Width * rnd), (int)Math.Round(src.Height * rnd));
        }
        public void AddFavouriteDb(string sFavouritePath, int imenuid)
        {
            using (atACCContextEntities3 sdb = atContext3.CreateContext())
            {
                CRM_Favorite favExisting = sdb.CRM_Favorites
                                            .Where(x => x.MenuID == imenuid && x.FK_LoginUserID == GlobalFunctions.LoginUserID)
                                            .SingleOrDefault();
                if (favExisting != null)
                {
                    sdb.CRM_Favorites.DeleteObject(favExisting);
                }
                CRM_Favorite favourite = new CRM_Favorite();
                favourite.MenuID = imenuid;
                favourite.MenuPath = sFavouritePath;
                favourite.FK_LoginUserID = GlobalFunctions.LoginUserID;
                sdb.CRM_Favorites.AddObject(favourite);
                sdb.SaveChanges();
            }
        }
        public void DeleteFromFavourite(int imenuid)
        {
            using (atACCContextEntities3 sdb = atContext3.CreateContext())
            {
                CRM_Favorite favExisting = sdb.CRM_Favorites
                                            .Where(x => x.MenuID == imenuid && x.FK_LoginUserID == GlobalFunctions.LoginUserID)
                                            .SingleOrDefault();
                if (favExisting != null)
                {
                    sdb.CRM_Favorites.DeleteObject(favExisting);
                }
                sdb.SaveChanges();
            }
        }
        public void PopulateFavourites()
        {
            pnlFavourites.Controls.Clear();
            List<CRM_Favorite> entFavourites = new List<CRM_Favorite>();
            using (atACCContextEntities3 sdb = atContext3.CreateContext())
            {
                entFavourites = sdb.CRM_Favorites.Where(x => x.FK_LoginUserID == GlobalFunctions.LoginUserID).ToList();
                foreach (CRM_Favorite favourite in entFavourites)
                {
                    MenuDetail menudetail = GlobalFunctions.entMenuDetails.Where(x => x.id == favourite.MenuID).SingleOrDefault();
                    if (menudetail != null && menudetail.MenuVisible.toBool())
                    {
                        FavouriteItem favouriteItem = new FavouriteItem();
                        favouriteItem.Text = favourite.MenuPath;
                        favouriteItem.menuItem = menudetail;
                        favouriteItem.Path = favourite.MenuPath;
                        AddToFavouriteList(favouriteItem);
                    }
                }
                AddToFavouriteList(new FavouriteItem() { Text = strAddCaption });  //Add To Favorites Button
            }
        }
        private void AddToFavourite()
        {
            int _menuid = 0;
            string sMenuCaption = "";
            if (ActiveForm is Dashboard)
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
            foreach (atFavoritesButton btn in pnlFavourites.Controls)
            {
                FavouriteItem itm = (FavouriteItem)btn.Tag;
                if (itm != null)
                {
                    MenuDetail menuItm = (MenuDetail)itm.menuItem;
                    if (menuItm.id == menudetail.id)
                    {
                        atMessageBox.Show(MessageKeys.MsgMenuAlreadyExists);
                        return;
                    }
                }
            }
            FavouriteItem favouriteItem = new FavouriteItem();
            favouriteItem.Text = sMenuCaption;
            favouriteItem.menuItem = menudetail;
            favouriteItem.Path = favouriteItem.Text;
            AddFavouriteDb(favouriteItem.Path, menudetail.id);
            PopulateFavourites();
        }
        public void AddToFavouriteList(FavouriteItem favouriteItem)
        {
            MenuDetail menudetail = (MenuDetail)favouriteItem.menuItem;
            atFavoritesButton btn = new atFavoritesButton();
            if (menudetail != null)
            {
                btn.Name = menudetail.MenuName;
                switch (GlobalFunctions.LanguageCulture.ToString2())
                {
                    case "":
                        btn.Text = menudetail.MenuCaption;
                        break;
                    case "en-US":
                        btn.Text = menudetail.MenuCaption;
                        break;
                    case "ar-QA":
                        btn.Text = menudetail.CaptionArabic == null ? menudetail.MenuCaption : menudetail.CaptionArabic;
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
                if (btn.Text.Length > 10)
                    btn.Text = btn.Text.Substring(0, 10);
                btn.Tag = favouriteItem;
                if (menudetail.Icon != null)
                {
                    Image favImage = UICommon.byteArrayToImage(menudetail.Icon);
                    Size destSize = ResizeKeepAspect(favImage.Size, 30, 30, false);
                    Bitmap bmp = new Bitmap(favImage, destSize);
                    btn.MenuImage = bmp;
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
            }
            else
            {
                btn.Name = btn.Text = favouriteItem.Text;
            }
            btn.fnMouseClick += (snd, e) =>
            {
                try
                {
                    if (menudetail == null)
                    {
                        if (favouriteItem.Text == strHomeCaption)
                        {
                            tabMain.SelectedTab = tbpHom;
                        }
                        else if (favouriteItem.Text == strDashboardCaption)
                        {
                            tabMain.SelectedTab = tbpDash;
                        }
                        else
                        {
                            AddToFavourite();
                        }
                    }
                    else if (menudetail.isDialog.toBool())
                    {
                        if (menudetail.AssemblyName == "")
                        {
                            this.Cursor = Cursors.WaitCursor;
                            NewDash.fnActivateProcess(menudetail.ClassName, menudetail);
                            this.Cursor = Cursors.Arrow;
                        }
                        else
                        {
                            NewDash.fnActivateDialog(menudetail.AssemblyName, menudetail.ClassName, menudetail);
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
        private void Login()
        {
            LoginView frmLogin = new UI.LoginView();
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                tbpDash.BackgroundImage = null;
                UICommon.isLogined = true;
                llblLogOut.Text = MessageKeys.MsgLogOut;
                PopulateMenuDetails();
                fnPopulateMenuStrips();
                ShowLoginEmployeeImage();
                ShowMoreInfo();
                PopulateFavourites();
                CRMGlobalMethods.LoadUserSettings();
                CRMGlobalMethods.LoadDefaultSettings();
                pnlDashboard.Visible = true;
                RefreshDashboard(false, true);
                AddOrUpdateReminder();
                timer.Enabled = true;
                pnlRemindContain.Visible = false;
                this.Show();
            }
            else
            {
                if (frmLogin.ShowOpenCompany)
                {
                    frmOpenCompany frm = new frmOpenCompany();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        Dashboard_Load(null, null);
                    }
                    else
                    {
                        this.Close();
                    }

                }
                else
                {
                    this.Close();
                }
            }
        }
        public void LogOut()
        {
            llblLogOut.Text = MessageKeys.MsgLogIn;
            UICommon.isLogined = false;
            timer.Enabled = false;
            pnlFavourites.Controls.Clear();
            tbpDash = tabMain.TabPages["tbpDashboard"];
            tbpDash.Text = MessageKeys.MsgDashboard;
            tabMain.TabPages.Clear();
            tabMain.TabPages.Add(tbpDash);
            pnlDashboard.Controls.Clear();
            pnlDashboard.Visible = false;
            this.Hide();
            Login();
        }
        void notify_BalloonTipClicked(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("atACC.UI", "atACC.UI.SubscriptionView");
        }
        void menuItemRegistration_Click(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("atACC.UI", "atACC.UI.OneTimeRegistrationWizard");
        }
        void menuItemShowAllSubscriptions_Click(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("atACC.UI", "atACC.UI.RegistrationDetailsView");
        }
        void menuItemRenewSubscription_Click(object sender, EventArgs e)
        {
            UIClasses.UICommon.fnActivateForm("atACC.UI", "atACC.UI.SubscriptionView");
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
                if (_Installation.InstallationDate >= DateTime.Now)
                {
                    if (DialogResult.OK == atMessageBox.Show("Installation date and system date are not matching"))
                    {
                        this.Close();
                    }
                }
            }
        }
        public void PopulateDashboardTab()
        {
            pnlDashboard.Controls.Clear(); 
            pnlDashboard.Controls.Add(new frmRatingView());
            pnlDashboard.Controls.Add(new frmLeadAndDealCount());
            pnlDashboard.Controls.Add(new frmDealWins());
            pnlDashboard.Controls.Add(new frmActivitiesList());
            pnlDashboard.Controls.Add(new frmRevenue());
            pnlDashboard.Controls.Add(new frmWarrantyList());
            pnlDashboard.Controls.Add(new frmSupportList());
        }
        private void RefreshDashboard(bool blnRefreshCombo = true, bool blnRefreshAllTabs = false)
        {
            if (tabMain.SelectedTab == tbpDash || blnRefreshAllTabs)
            {
                PopulateDashboardTab();
            }
        }
        private void AddOrUpdateReminder()
        {
            bool IsSupervisor = false;
            int EmployeeID = 0; int NoOfReminders = 0;
            if(GlobalFunctions.LoginUserID == 2 || GlobalFunctions.LoginUserID == 3)
            {
                IsSupervisor = true; EmployeeID = 0;
            }
            else
            {
                IsSupervisor = db.LoginUsers.Where(x=>x.id == GlobalFunctions.LoginUserID).SingleOrDefault().issupervisor.toBool();
                if(IsSupervisor)
                {
                    EmployeeID = 0;
                }
                else
                {
                    EmployeeID = db.LoginUsers.Where(x=>x.id == GlobalFunctions.LoginUserID).SingleOrDefault().FK_EmployeeID.ToInt32();
                }
            }

            SqlHelper3 sqlHelper = new SqlHelper3();
            List<SqlParameter> sqlParameter = new List<SqlParameter>();
            sqlParameter.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlParameter.Add(new SqlParameter("Employee", EmployeeID));
            sqlParameter.Add(new SqlParameter("AsOnDate", DateTime.Now.ToLocalTime()));
            sqlParameter.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_ReminderList", sqlParameter);
            pnlRemindContain.Controls.Clear();
            
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    NoOfReminders = ds.Tables[0].Rows.Count;
                    frmReminder frm = new frmReminder()
                    {
                        ReminderID = dr["id"].ToInt32(),
                        Message = dr["Message"].ToString(),
                        ReminderDateTime = dr["ReminderDateTime"].ToString().toDateTime(),
                        RegisteredBy = dr["RegisteredBy"].ToString(),
                        ReportTo = dr["ReportTo"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[1].Rows.Count;
                    frmTaskReminder frm = new frmTaskReminder()
                    {
                        TaskID = dr["id"].ToInt32(),
                        TaskName = dr["TaskName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        Subject = dr["Subject"].ToString(),
                        ReminderDateTime = dr["FromDate"].ToString().toDateTime(),
                        AssignedTo = dr["AssignedTo"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[2].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[2].Rows.Count;
                    frmTaskMeetingReminder frm = new frmTaskMeetingReminder()
                    {
                        TaskMeetingID = dr["id"].ToInt32(),
                        MeetingName = dr["MeetingName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        Subject = dr["Subject"].ToString(),
                        MeetingLocation = dr["MeetingLocation"].ToString(),
                        MeetingMode = dr["MeetingMode"].ToString(),
                        ReminderDateTime = dr["FromDate"].ToString().toDateTime(),
                        AssignedTo = dr["HandledBy"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[3].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[3].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[3].Rows.Count;
                    frmLeadDemoReminder frm = new frmLeadDemoReminder()
                    {
                        LeadDemoID = dr["id"].ToInt32(),
                        LeadName = dr["LeadName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        DemoFrom = dr["DemoFrom"].ToString().toDateTime(),
                        DemoMode = dr["DemoMode"].ToString(),
                        AssignedTo = dr["AssignedTo"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[4].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[4].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[4].Rows.Count;
                    frmDealDemoReminder frm = new frmDealDemoReminder()
                    {
                        DealDemoID = dr["id"].ToInt32(),
                        DealName = dr["DealName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        DemoFrom = dr["DemoFrom"].ToString().toDateTime(),
                        DemoMode = dr["DemoMode"].ToString(),
                        AssignedTo = dr["AssignedTo"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[5].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[5].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[5].Rows.Count;
                    frmLeadMeetingReminder frm = new frmLeadMeetingReminder()
                    {
                        LeadMeetingID = dr["id"].ToInt32(),
                        LeadName = dr["LeadName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        MeetingSubject = dr["MeetingSubject"].ToString(),
                        MeetingFrom = dr["MeetingFrom"].ToString().toDateTime(),
                        MeetingMode = dr["MeetingMode"].ToString(),
                        AssignedTo = dr["AssignedTo"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[6].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[6].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[6].Rows.Count;
                    frmDealMeetingReminder frm = new frmDealMeetingReminder()
                    {
                        DealMeetingID = dr["id"].ToInt32(),
                        DealName = dr["DealName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        MeetingSubject = dr["MeetingSubject"].ToString(),
                        MeetingFrom = dr["MeetingFrom"].ToString().toDateTime(),
                        MeetingMode = dr["MeetingMode"].ToString(),
                        AssignedTo = dr["AssignedTo"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[7].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[7].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[7].Rows.Count;
                    frmLeadTransferReminder frm = new frmLeadTransferReminder()
                    {
                        LeadTransferID = dr["id"].ToInt32(),
                        LeadName = dr["LeadName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        FromEmployee = dr["FromEmployee"].ToString(),
                        ToEmployee = dr["ToEmployee"].ToString(),
                        TransferingReason = dr["TransferingReason"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[8].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[8].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[8].Rows.Count;
                    frmDealTransferReminder frm = new frmDealTransferReminder()
                    {
                        DealTransferID = dr["id"].ToInt32(),
                        DealName = dr["DealName"].ToString(),
                        Customer = dr["Customer"].ToString(),
                        FromEmployee = dr["FromEmployee"].ToString(),
                        ToEmployee = dr["ToEmployee"].ToString(),
                        TransferingReason = dr["TransferingReason"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            if (ds.Tables[9].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[9].Rows)
                {
                    NoOfReminders = NoOfReminders + ds.Tables[9].Rows.Count;
                    frmSupportTransferReminder frm = new frmSupportTransferReminder()
                    {
                        SupportTransferID = dr["id"].ToInt32(),
                        Customer = dr["Customer"].ToString(),
                        TokenNumber = dr["TokenNumber"].ToString(),
                        FromEmployee = dr["FromEmployee"].ToString(),
                        ToEmployee = dr["ToEmployee"].ToString(),
                        TransferingReason = dr["TransferingReason"].ToString(),
                    };
                    frm.RemoveReminder += (s, e) => AddOrUpdateReminder();
                    pnlRemindContain.Controls.Add(frm);
                }
            }
            lblReminderCount.Text = NoOfReminders.ToString();
            lblReminderCount.Visible = NoOfReminders > 0;
            _dtLastReminderTime = DateTime.Now;
            _dtLastReminderTime.AddSeconds(-1 * _dtLastReminderTime.Second);
        }
        #endregion

        #region Form Events
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {

        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {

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
        private void lblDownArrowLanguage_Click(object sender, EventArgs e)
        {
            cmbLanguage.DroppedDown = true;
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }
        private void Dashboard_Load(object sender, EventArgs e)
        {
            try
            {
                _OnLoad = true;
                lblDate.Text = DateTime.Now.ToShortDateString();
                this.Text = MessageKeys.MsgApplicationName;
                PopulateLanguage();
                this.Hide();
                GlobalFunctions.fnLoadCompanyDetails();
                InitUserMenu();
                CreateFavouriteContext();
                pnlDashboard.Controls.Clear();
                pnlDashboard.Visible = false;
                Login();
                ShowSubscriptionEndNotification();
                CheckSystemDateAndInstallationDate();
                lblLanguage.Text = cmbLanguage.Text;
                _OnLoad = false; pnlRemindContain.Visible = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void llblLogOut_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
        private void cmbLanguage_SelectedValueChanged(object sender, EventArgs e)
        {
            SettingsDbEntities sdb = new SettingsDbEntities();
            Language lastlang = sdb.Languages.Where(x => x.Active == true).SingleOrDefault();
            if (LanguageSet == true && cmbLanguage.SelectedValue.ToInt32() != lastlang.id)
            {
                if (atMessageBox.Show(MessageKeys.MsgAreYouSureYouWantToChangeDisplayLanguage, MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    foreach (Language lang in sdb.Languages.ToList())
                    {
                        if (lang.id == cmbLanguage.SelectedValue.ToString2().ToInt32())
                        {
                            lang.Active = true;
                        }
                        else
                        {
                            lang.Active = false;
                        }
                        sdb.ObjectStateManager.ChangeObjectState(lang, System.Data.EntityState.Modified);
                    }
                    sdb.SaveChanges();
                    if (atMessageBox.Show(MessageKeys.MsgPleaseReLoginToApplyChanges, MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        LogOut();
                    }
                }
                else
                {
                    cmbLanguage.SelectedValue = lastlang.id;
                    LanguageSet = true;
                }
            }
        }
        private void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLanguage.Text != "")
            {
                lblLanguage.Text = cmbLanguage.Text;
            }
            else
            {
                lblLanguage.Text = "";
            }
        }
        private void btnMenu_Click(object sender, EventArgs e)
        {
            ShowContextMenu((Button)sender);
        }
        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab != null)
            {
                if (UICommon.PreviousPages.Contains(tabMain.SelectedTab))
                {
                    UICommon.PreviousPages.Remove(tabMain.SelectedTab);
                }
                UICommon.PreviousPages.Insert(0, tabMain.SelectedTab);
            }
            if (CRMGlobalProperties.RefreshDashboard && tabMain.SelectedIndex == 0)
            {
                RefreshDashboard();
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            if ((DateTime.Now - _dtLastReminderTime).Minutes >= 1)
            {
                AddOrUpdateReminder();
            }
        }
        private void Dashboard_Activated(object sender, EventArgs e)
        {
            if (CRMGlobalProperties.RefreshDashboard)
                RefreshDashboard();
        }
        private void btnNotification_Click(object sender, EventArgs e)
        {
            if (lblReminderCount.Text != "0")
            {
                if (pnlRemindContain.Visible)
                {
                    pnlRemindContain.Visible = false;
                }
                else
                {
                    pnlRemindContain.Visible = true;
                }
            }
            else
            {
                pnlRemindContain.Visible = false;
            }
        }
        #endregion
    }
}
