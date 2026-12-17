using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;
using atACC.CommonExtensions;
using System.Runtime.CompilerServices;
using RMS.Reports;
using System.IO;

namespace RMS.Forms
{
    public partial class Dashboard : Form
    {
        #region Private Variable
        TabPage _tbpDash;
        public Point downPoint = Point.Empty;
        #endregion

        #region Constructor
        public Dashboard()
        {
            InitializeComponent();
            Common.OEMData = Common.ReadOEMData();
            piclogo.BackgroundImage = Common.byteArrayToImage(Common.OEMData.RMSLogo);
        }
        #endregion

        #region Private Methods
        private bool Login()
        {
            LoginView frmLog = new LoginView();
            if (frmLog.ShowDialog() == DialogResult.OK)
            {
                
                Common.isLogined = true;
                Common.iCurrentUserID = frmLog.iSelectedUserID;
                Common.sCurrentUserName = frmLog.selectedUserName;
                Common.iCurrentLoginWaiterID = Common.getWaiterIDFromLoginUserID(Common.iCurrentUserID);
                Common.LoadUserSetting();
                Common.iSessionID = Common.GetSessionID(Common.iCurrentUserID);
                if (Common.iSessionID == 0) { Common.iSessionID = null; }
                btnWaiter.Enabled = Common.blnUsrWaiter;
                btnFloor.Enabled = Common.blnUsrFloor;
                btnTable.Enabled =Common.blnUsrTable;
                btnModifiers.Enabled = Common.blnUsrModifiers;
                btnDeliveryMan.Enabled =Common.blnUsrDeliveryMan;
                btnSales.Enabled = Common.blnUsrSalesReport;
                btnCashCollected.Enabled = Common.blnUsrCloseCash;
                //btnbookingreport.Enabled = Common.blnUsrBooking;
                btnProductWise.Enabled = true;
                btnFastMovingItem.Enabled = true;
                tbpDash = tabMain.TabPages["tbpDash"];
                tbpDash.Text = "Dashboard";
                tabMain.TabPages.Clear();
                tabMain.TabPages.Add(tbpDash);
                pnlMenuContain.Visible = true;
                btnLogin.Text = "LogOut";
                btnLogin.Image = Properties.Resources.Log_Out;
                lblLoginName.Text = "Hi " + Common.sCurrentUserName;
                
                string sql = @"select CompanyName,Email,Mobile,Address1,Address2,Address3,City,State,FK_Country,FK_Currency,NoofDecimals
                    , NoofDecimalinQty, GSTNumber, VATNumber,isnull(EmailPassword,'') as EmailPassword from TB_ADM_Company ";
                DataTable dtCompany = new DataTable();
                dtCompany = DbHelper.FillData(sql);
                if (dtCompany.Rows.Count > 0)
                {
                    Common.sCompanyName = dtCompany.Rows[0]["CompanyName"].ToString();
                    Common.sAddress1 = dtCompany.Rows[0]["Address1"].ToString();
                    Common.sAddress2 = dtCompany.Rows[0]["Address2"].ToString();
                    Common.sAddress3 = dtCompany.Rows[0]["Address3"].ToString();
                    Common.sCity = dtCompany.Rows[0]["City"].ToString();
                    Common.sState = dtCompany.Rows[0]["State"].ToString();
                    Common.iCountryID = dtCompany.Rows[0]["FK_Country"].ToString().ToInt32();
                    Common.iCurrencyID = dtCompany.Rows[0]["FK_Currency"].ToString().ToInt32();
                    Common.iNoofDecimals = dtCompany.Rows[0]["NoofDecimals"].ToString().ToInt32();
                    Common.iNoofDecimalsQty = dtCompany.Rows[0]["NoofDecimalinQty"].ToString().ToInt32();
                    Common.sGSTNumber = dtCompany.Rows[0]["GSTNumber"].ToString();
                    Common.sVatNumber = dtCompany.Rows[0]["VATNumber"].ToString();
                    Common.sEmail = dtCompany.Rows[0]["Email"].ToString();
                    Common.sMobile = dtCompany.Rows[0]["Mobile"].ToString();
                    Common.sEmailPassword= dtCompany.Rows[0]["EmailPassword"].ToString();


                    lblCompanyDetails.Text = Common.sCompanyName + " , " + Common.sAddress1 + " " + Common.sMobile;

                }
                sql = @"select p.id, isnull(grp.PrinterName,'') as PrinterName,grp.Name as GroupName
                ,isnull(PrinterName2,'') as PrinterName2  from TB_ADM_Product p 
                    inner join TB_ADM_ProductGroup grp on p.FK_ProductGroupID=grp.id
                        where (isnull(grp.PrinterName,'')<>'' or isnull(grp.PrinterName2,'')<>'') order by p.id asc ";
                DataTable dtResult = DbHelper.FillData(sql);
                Common.entGroupPrinterMapping = new Dictionary<int, GroupPrinterMapp>();
                foreach (DataRow drow in dtResult.Rows)
                {
                    GroupPrinterMapp mapp = new GroupPrinterMapp();
                    mapp.id = drow["id"].ToString().ToInt32();
                    mapp.GroupName = drow["GroupName"].ToString();
                    mapp.PrinterName = drow["PrinterName"].ToString();
                    mapp.PrinterName2 = drow["PrinterName2"].ToString();
                    Common.entGroupPrinterMapping.Add(mapp.id, mapp);

                }
                sql = @"select id, Name as GroupName,isnull(PrinterName,'') as PrinterName,isnull(PrinterName2,'') as PrinterName2 from TB_ADM_ProductGroup 
                    where isnull(PrinterName,'')<>'' order by Name asc
                    ";
                Common.dtGroupPrinters = DbHelper.FillData(sql);
                Common.LoadANISettings();
                Common.LoadAllCashAccounts();
                btnDining.Visible = Common.blnUsrDining;
                btnTakeaway.Visible = Common.blnUsrTakeAway;
                btnDelivery.Visible = Common.blnUsrDelivery;
                btnDriveThru.Visible = Common.blnUsrDriveThru;
                btnQuickServe.Visible = Common.blnUsrQuickServe;
                btnBooking.Visible = Common.blnUsrBooking;
                btnTableList.Visible = Common.blnUsrTableList;
                btnTableList.Visible = Common.blnUsrKOT;
                //btnbookingreport.Visible = Common.blnUsrBooking;
                btnSettings.Visible = Common.blnUsrSettings;
                
                btnproduction.Visible = Common.blnUsrCloseCash;
                Common.initReportFormats();
                lblBranch.Visible = true;
                lblFinancialPeriod.Visible = true;
                lblBranch.Text = Common.sCurrentBranchName;
                lblFinancialPeriod.Text = Common.sCurrentFinancialPeriodName;

                return true;
            }
            else
            {
                return false;
            }
        }
        private void LogOut()
        {
            btnWaiter.Enabled = false;
            btnFloor.Enabled = false;
            btnTable.Enabled = false;
            btnModifiers.Enabled = false;
            btnDeliveryMan.Enabled = false;
            btnSales.Enabled = false;
            btnCashCollected.Enabled = false;
            //btnbookingreport.Enabled = false;
            btnProductWise.Enabled = false;
            btnFastMovingItem.Enabled = false;
            tbpDash = tabMain.TabPages["tbpDash"];
            tbpDash.Text = "Dashboard";
            tabMain.TabPages.Clear();
            tabMain.TabPages.Add(tbpDash);
            pnlMenuContain.Visible = false;
            Common.isLogined = false;
            pnlMenuContain.Visible = false;
            btnLogin.Text = "Login";
            btnLogin.Image = Properties.Resources.LogIn;
            lblBranch.Visible = false;
            lblFinancialPeriod.Visible =false;
            lblCompanyDetails.Text = "";
        }
        public void CreateNewPage(Form obj)
        {
            obj.TopLevel = false;
            TabPage tbp = new TabPage(obj.Text);
            tbp.Tag ="";
            tabMain.TabPages.Add(tbp);
            tabMain.SelectedTab = tbp;
            tbp.Controls.Add(obj);
            obj.FormClosing += new FormClosingEventHandler(obj_FormClosing);
            //obj.StartPosition = FormStartPosition.CenterParent;
            obj.StartPosition = FormStartPosition.Manual;
            obj.Left = (tbp.Width - obj.Width) / 2;
            obj.Top = (tbp.Height - obj.Height) / 2;
            obj.Show();

            obj.Focus();
            obj.BringToFront();
        }
        private void obj_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form frm = (Form)sender;
            if (frm.Parent is TabPage)
            {
                TabPage tbp = (TabPage)frm.Parent;
                tabMain.TabPages.Remove(tbp);
                tabMain.SelectedTab = tabMain.TabPages[tabMain.TabPages.Count - 1];
                frm.Dispose();
            }
        }
        #endregion

        #region Public Events
        private void BtnSelectedPosition(Button BtnName)
        {
            btnSelected.Visible = true;
            btnSelected.Top = BtnName.Top;
        }
        private void FullScreenMode()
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
        #endregion

        #region Form Events
        private void Dashboard_Load(object sender, EventArgs e)
        {
            lblSystemName.Text = System.Environment.MachineName;
            timer.Start();

            string sUserNamePassword = "";
            string spath = Application.StartupPath + @"\RMSAuthentication.txt";
            if (File.Exists(spath))
            {
                sUserNamePassword = File.ReadAllText(spath);
                var sresult = sUserNamePassword.Split('\n');
                if(sresult.Length==2)
                {
                    DbHelper.sSqlUserName = sresult[0].Replace("\r","").Trim();
                    DbHelper.sSqlPassword = sresult[1].Replace("\r", "").Trim();
                }
            }
            if (Properties.Settings.Default.DefaultServerName != "" && Properties.Settings.Default.DefaultDatabaseName != "")
            {
                DbHelper.sConnectionstring = @"Server=" + Properties.Settings.Default.DefaultServerName + ";Integrated Security=False;User ID=" + DbHelper.sSqlUserName + ";Password=" + DbHelper.sSqlPassword + ";database=" + Properties.Settings.Default.DefaultDatabaseName + ";";
                Login();
            }
            else
            {
                OpenCompanyView frm = new OpenCompanyView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DbHelper.sConnectionstring = @"Server=" + frm.selectedServerName + ";Integrated Security=False;User ID=" + DbHelper.sSqlUserName + ";Password=" + DbHelper.sSqlPassword + ";database=" + frm.selectedDatabaseName + ";";
                    Login();
                }
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("dddd , MMM dd yyyy, hh:mm:ss tt");
        }
        private void btnCustomers_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnWaiter);
        }
        private void btnTable_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnTable);
        }
        private void btnFloor_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnFloor);
        }
        private void btnProduct_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnModifiers);
        }
        private void btnSales_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnSales);
        }
        private void btnCashCollected_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnCashCollected);
        }
        private void btnProductWise_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnProductWise);
        }

        private void btnFastMovingItem_MouseHover(object sender, EventArgs e)
        {
            BtnSelectedPosition(btnFastMovingItem);
        }
       
        private void btnCustomers_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnFloor_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnTable_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnProduct_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnSales_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnCashCollected_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnProductWise_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnFastMovingItem_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void btnMore_MouseLeave(object sender, EventArgs e)
        {
            btnSelected.Visible = false;
        }
        private void pnlHead_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void pnlHead_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void pnlHead_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
        #endregion

        private void btnDriveThru_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            KOTView objKot = new KOTView(0, "", 0, ENMVKOTType.DriveThru);
            objKot.ShowDialog();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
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
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (Common.isLogined)
            {
                LogOut();
            }
            else
            {
                Login();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsView frm = new SettingsView();
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }

        private void btnTableList_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            KOTView objKot = new KOTView(0, "", 0, 0);
            objKot.ShowDialog();
        }

        private void btnDining_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            KOTView objKot = new KOTView(0, "", 0,ENMVKOTType.Dinein);
            objKot.ShowDialog();
        }

        private void btnTakeaway_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            KOTView objKot = new KOTView(0, "", 0, ENMVKOTType.TakeAway);
            objKot.ShowDialog();
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            KOTView objKot = new KOTView(0, "", 0, ENMVKOTType.Delivery);
            objKot.ShowDialog();
        }

        private void btnQuickServe_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            KOTView objKot = new KOTView(0, "", 0, ENMVKOTType.QuickServe);
            objKot.ShowDialog();
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            BookingView frm = new BookingView();
            CreateNewPage(frm);
        }

        private void btnFloor_Click(object sender, EventArgs e)
        {
            FloorView frm = new FloorView();
            CreateNewPage(frm);
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            TableView frm = new TableView();
            CreateNewPage(frm);
        }

        private void btnWaiter_Click(object sender, EventArgs e)
        {
            WaiterView frm = new WaiterView();
            CreateNewPage(frm);
        }

        private void btnDeliveryMan_Click(object sender, EventArgs e)
        {
            DeliveryManView frm = new DeliveryManView();
            CreateNewPage(frm);
        }

        private void btnModifiers_Click(object sender, EventArgs e)
        {
            ProductModifierView frm = new ProductModifierView();
            CreateNewPage(frm);
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SalesReportView frm = new SalesReportView();
            CreateNewPage(frm);
        }

        private void btnCashCollected_Click(object sender, EventArgs e)
        {
            CloseCashReportView frm = new CloseCashReportView();
            CreateNewPage(frm);
        }

        private void btnProductWise_Click(object sender, EventArgs e)
        {
            frmProductWiseSalesReport frm = new frmProductWiseSalesReport();
            CreateNewPage(frm);
        }

        private void btnCloseCash_Click(object sender, EventArgs e)
        {
            CloseCashReportView frm = new CloseCashReportView();
            CreateNewPage(frm);
        }

        private void btnbookingreport_Click(object sender, EventArgs e)
        {
            BookingReportView frm = new BookingReportView();
            CreateNewPage(frm);
        }

        private void btnBookingRepo_Click(object sender, EventArgs e)
        {
            BookingReportView frm = new BookingReportView();
            CreateNewPage(frm);
        }

        private void btnclosesession_Click(object sender, EventArgs e)
        {
            CloseSessionView frm = new CloseSessionView();
            frm.ShowDialog();
        }

        private void btnFastMovingItem_Click(object sender, EventArgs e)
        {
            frmFastMovingItemReport frm = new frmFastMovingItemReport();
            CreateNewPage(frm);
        }

        private void btnDeliveryPayment_Click(object sender, EventArgs e)
        {
            DeliveryManWisePaymentView frm = new DeliveryManWisePaymentView();
            frm.ShowDialog();
        }

        private void btnproduction_Click(object sender, EventArgs e)
        {
            if (!Common.ValidateDefaultSettings()) { return; }
            ProductionView frm = new ProductionView();
            frm.ShowDialog();

        }

        private void tbpDash_Click(object sender, EventArgs e)
        {

        }

        private void btnAuditLog_Click(object sender, EventArgs e)
        {
            RMSAuditLogReport frm = new RMSAuditLogReport();
            frm.ShowDialog();
        }
    }
}
