using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using ERP.POS.UI.UIClasses;
using LocalORM;
using atACCFramework.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCORM;
using atACC.UI;

namespace ERP.POS.UI
{
    public partial class MDI : FormBase
    {
        atACCContextEntities db;
        public List<MenuDetail> m_MenuDetails;
        public MDI()
        {
            InitializeComponent();

            
            
            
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
            //menuItemRenewSubscription.Click += new EventHandler(menuItemRenewSubscription_Click);
            contextmenu.MenuItems.Add(menuItemRenewSubscription);
            MenuItem menuItemShowAllSubscriptions = new MenuItem("Show All Subscription");
            //menuItemShowAllSubscriptions.Click += new EventHandler(menuItemShowAllSubscriptions_Click);
            contextmenu.MenuItems.Add(menuItemShowAllSubscriptions);
            MenuItem menuItemRegistration = new MenuItem("One Time Registration");
            //menuItemRegistration.Click += new EventHandler(menuItemRegistration_Click);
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
        void notify_BalloonTipClicked(object sender, EventArgs e)
        {
            atACC.UI.UIClasses.UICommon.fnActivateForm("ERP.UI", "atACC.UI.SubscriptionView");
        }
        private void CheckSystemDateAndInstallationDate()
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                Installation _Installation = sdb.Installations.ToList().SingleOrDefault();
                if (_Installation != null && _Installation.InstallationDate >= DateTime.Now)
                {
                    if (DialogResult.OK == atMessageBox.Show("Installation date and system date are not matching"))
                    {
                        this.Close();
                    }
                }
            }
        }
        private void Login()
        {
            LoginView frmLogin = new UI.LoginView();
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                UICommon.isLogined = true;
                PopulateMenuDetails();
                NewDash.fnActivateDialog("atACC.ANI.Transactions", "atACC.ANI.Transactions.POSView");
                LogOut();
            }
            else
            {
                if (frmLogin.ShowOpenCompany)
                {
                    frmOpenCompany frm = new frmOpenCompany();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //Dashboard_Load(null, null);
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
            //llblLogOut.Text = MessageKeys.MsgLogIn;
            UICommon.isLogined = false;
            Login();
        }
        public void PopulateMenuDetails()
        {
            db = atContext.CreateContext();
            GlobalFunctions.LoadMenuDetails(ref db);
            m_MenuDetails = GlobalFunctions.entMenuDetails;

        }

        private void MDI_Load(object sender, EventArgs e)
        {
            GlobalFunctions.fnLoadCompanyDetails();

            this.Hide();
            this.Text = MessageKeys.MsgApplicationName;
            UICommon.frmNewDashboard = this;
            ShowSubscriptionEndNotification();
            CheckSystemDateAndInstallationDate();
            Login();
            
        }
    }
}
