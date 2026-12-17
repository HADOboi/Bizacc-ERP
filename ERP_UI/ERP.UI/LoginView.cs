using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.UI.UIClasses;
using atACC.Common;
using System.Globalization;
using LocalORM;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using atACC.ADM.Masters;
using atACCFramework;

namespace atACC.UI
{
    public partial class LoginView : FormBase
    {
        atACCContextEntities db;
        DateTime dtCurrent;
        List<LoginUser> loginUsers;
        List<FinanPeriod> financialPeriods;
        List<Branch> branches;
        FinanPeriod entfiscalPeriod;

        protected override void OnPaint(PaintEventArgs e)
        {
            this.RoundCorner(50);
            base.OnPaint(e);
        }
        
        public LoginView()
        {
            if (GlobalFunctions.LanguageCulture == null)
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions.LanguageCulture);
            }
            db = atContext.CreateContext();
            InitializeComponent();
            this.Icon = UICommon._currentICon;
            if (atLocalSettings.Default.SecondDisplay)
            {
                Screen[] _screens = Screen.AllScreens;
                this.Location = _screens[0].WorkingArea.Location;
            }


        }
        #region Public Methods
        private void EnableButtons(bool blnEnable)
        {
            btnOK.Enabled = btnCancel.Enabled = blnEnable;
        }
        private void Populations()
        {
            cmbFinancialPeriod.DataSource = financialPeriods;
            cmbFinancialPeriod.DisplayMember = "Name";
            cmbFinancialPeriod.ValueMember = "id";
            PopulateLocations();
        }
        private void PopulateLocations()
        {
            LoginUser _loginUser = db.LoginUsers.Where(x => x.UserName == txtUserName.Text && x.Status == true).FirstOrDefault();
            if (_loginUser == null) { cmbLocation.DataSource = null;  return; }
            GlobalFunctions.ANISettings = db.ANISetings.ToList();
            GlobalFunctions.blnUserWiseBranch = GlobalFunctions.GetANISettings((int)ENANISettings.UserwiseBranch);
            if (_loginUser.FK_RoleID!=(int)ENUserRole.Administrators && _loginUser.FK_RoleID!=(int)ENUserRole.PowerUsers && GlobalFunctions.blnUserWiseBranch)
            {
                branches = (from br in db.Branches
                            join map in db.UserBranchMappings on br.id equals map.FK_BranchID
                            join user in db.LoginUsers on map.FK_UserID equals user.id
                            where user.UserName == txtUserName.Text
                            select br).OrderBy(x=>x.id).ToList();
            }
            else
            {
                branches = db.Branches.Where(x=>x.FK_BranchType==(int)ENMVBranchType.HeadOffice
                || x.FK_BranchType==(int)ENMVBranchType.LocalBranch).OrderBy(x => x.id).ToList();
            }
            cmbLocation.DataSource = branches;
            cmbLocation.DisplayMember = "Name";
            cmbLocation.ValueMember = "id";
#if !DEBUG
            if (branches.Count > 1)
            {
                cmbLocation.SelectedIndex = -1;
            }
#endif 
        }
        #endregion
        private void LoginView_Load(object sender, EventArgs e)
        {
            if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition)
            {
                cmbLocation.Enabled = false;
            }
            dtCurrent = DateTime.Now.ToEnd();
            financialPeriods = db.FinanPeriods.OrderByDescending(x=>x.ToDate).ToList();
            Populations();
            txtUserName.Focus();

            RegistrationHelper regHelper = new RegistrationHelper();
            if (!regHelper.isClientRegistered()) { Close(); }
        }
        private bool ValidateLogin()
        {
            errProvider.Clear();
            if (txtUserName.Text.Trim() == "") { errProvider.SetError(txtUserName, MessageKeys.MsgUsernameMustBeEntered);return false; }
            if (txtPassword.Text.Trim() == "") { errProvider.SetError(txtPassword, MessageKeys.MsgPasswordMustBeEntered); return false; }
            if (cmbFinancialPeriod.SelectedValue.ToString2().ToInt32() == 0) { errProvider.SetError(cmbFinancialPeriod, "Financial Period Must be Selected!"); return false; }
            if (cmbLocation.SelectedValue.ToString2().ToInt32() == 0) { errProvider.SetError(cmbLocation, "Location Must be selected!"); cmbLocation.Focus(); cmbLocation.DroppedDown = true; return false; };
            int ifinPeriodID=cmbFinancialPeriod.SelectedValue.ToString2().ToInt32();
            string sMonthAndYear=dtCurrent.ToMonthName() + "-" + dtCurrent.Year;
            List<FinanPeriodDTL> fdtl =( from fis in db.FinanPeriods
                       join dtl in db.FinanPeriodDTLs on fis.id equals dtl.FK_FinanPeriodID
                       where (fis.id ==ifinPeriodID)
                       && (dtl.MonthName == sMonthAndYear)
                       && (dtl.Status == (int)ENMVFinancialYearStatus.Open
                       && fis.ToDate >= dtCurrent
                       )
                       select dtl).ToList();
            GlobalFunctions.CurrentFiscalPeriodID = GlobalFunctions2.CurrentFiscalPeriodID = ifinPeriodID;
            if (fdtl.Count > 0)
            {
                GlobalFunctions.CurrentMonthID = fdtl.FirstOrDefault().id;
            }
            //if (fdtl.Count <= 0)
            //{
            //    //errProvider.SetError(cmbFinancialPeriod, "Current month must be open or Current date can't fall with in from date and to date!");
            //    //return false;
            //}
            //else
            //{
            //    GlobalFunctions.CurrentFiscalPeriodID = ifinPeriodID;
            //    GlobalFunctions.CurrentMonthID = fdtl.Single().id;
            //}

            

            return true;

        }
        private void btnOK_Click(object sender, EventArgs e)
        {
#if DEBUG
            if (txtUserName.Text.Trim() == "")
            {
                txtUserName.Text = "admin";
                txtPassword.Text = PasswordEncryption.Decrypt(db.LoginUsers.Where(x=> x.UserName == "admin").Select(x=> x.Password).Single());
                PopulateLocations();
            }
           // cmbLocation.SelectedIndex = 0;
#endif
            try
            {
                EnableButtons(false);
                GlobalFunctions.LoadAutoBackupSettings();
                if (!ValidateLogin()) { EnableButtons(true); return; }
                if (GlobalFunctions.ANISettings == null)
                {
                    GlobalFunctions.ANISettings = db.ANISetings.ToList();
                }
                GlobalFunctions.blnFilterBranchInMasters = GlobalFunctions.GetANISettings((int)ENANISettings.FilterBranchInMasters);
                GlobalFunctions.blnMultiBranchManagement = GlobalFunctions.GetANISettings((int)ENANISettings.MultiBranch);
                LoginUser _currentUser;
                string sEncryptPassword = PasswordEncryption.Encrypt(txtPassword.Text);
                _currentUser = db.LoginUsers.Where(x => x.UserName.ToUpper() == txtUserName.Text.ToUpper()
                        &&
                        (x.Password == sEncryptPassword)
                        ).FirstOrDefault();

                if (_currentUser == null)
                {
                    atMessageBox.Show("Invalid User Name or Password!");
                    UICommon.isLogined = false;
                    txtUserName.Focus();
                }
                else
                {
                    List<int> entUserLocations = new List<int>();
                    if ((GlobalFunctions.blnFilterBranchInMasters || GlobalFunctions.blnMultiBranchManagement)
                        && _currentUser.FK_RoleID != (int)ENUserRole.Administrators
                        && _currentUser.FK_RoleID != (int)ENUserRole.BuiltinAdmin && _currentUser.FK_RoleID != (int)ENUserRole.PowerUsers
                        && !GlobalFunctions.blnUserWiseBranch
                        )
                    {
                        GlobalFunctions.LoginLocationID = GlobalFunctions2.LoginLocationID = cmbLocation.SelectedValue.ToString2().ToInt32();
                        GlobalFunctions.sLoginLocation = cmbLocation.Text;
                        ANIHelper _anihelper = new ANIHelper();
                        int iUserLocationID = _currentUser.LocationID.ToInt32();
                        entUserLocations = _anihelper.GetBranchIDs(iUserLocationID);
                        if (!entUserLocations.Contains(GlobalFunctions.LoginLocationID))
                        {
                            MessageBox.Show("User Not in this Location!");
                            UICommon.isLogined = false;
                            txtUserName.Focus();
                            EnableButtons(true);
                            return;
                        }
                    }

                    UICommon.isLogined = true;
                    LoginUser loginUser = db.LoginUsers.Where(x => x.UserName.ToUpper() == txtUserName.Text.ToUpper()).SingleOrDefault();
                    if (GlobalFunctions.blnModernDashboard)
                    {
                        UICommon.frmNewDashboard.lblUserName.Text = loginUser.UserName;
                        UICommon.frmNewDashboard.lblUserName.Tag = null;
                        UICommon.frmNewDashboard.lblUserName.Visible = true;
                    }
                    else
                    {
                        DashboardSingleton.Instance.lnkEmployeeName.Text = loginUser.UserName;
                        DashboardSingleton.Instance.lnkEmployeeName.Tag = null;
                        DashboardSingleton.Instance.lnkEmployeeName.Visible = true;
                    }
                    GlobalFunctions.LoginUserID = GlobalFunctions2.LoginUserID = loginUser.id;
                    GlobalFunctions.LoginLocationID = GlobalFunctions2.LoginLocationID = cmbLocation.SelectedValue.ToString2().ToInt32();
                    GlobalFunctions.sLoginLocation = cmbLocation.Text;
                    ANIHelper _anihelp = new ANIHelper();
                    GlobalFunctions.entCurrentLocations = GlobalFunctions2.entCurrentLocations = _anihelp.GetBranchIDs(GlobalFunctions.LoginLocationID);
                    GlobalFunctions.fnLoadANISettings();
                    if(GlobalFunctions.blnTransactionAnalysis)
                    {
                        Branch branch = db.Branches.Where(x => x.id == GlobalFunctions.LoginLocationID).SingleOrDefault();
                        if(branch != null)
                        {
                            GlobalFunctions.iLoginBranchAnalysisType = branch.FK_MTAnalysisType ?? 0;
                            GlobalFunctions.iLoginBranchAnalysisValue = branch.FK_MVAnalysisValue ?? 0;
                        }
                    }
                    string sMdiCaption = "";
                    if (GlobalFunctions.blnModernDashboard)
                    {
                        sMdiCaption = "Company:                   " + GlobalFunctions.DatabaseName                                  
                                  + "\nLocation:                     " + cmbLocation.Text
                                  + "\nFinancial Period:       " + GlobalFunctions.sfinancialPeriodName;
                        UICommon.frmNewDashboard.sCaption = sMdiCaption;
                    }
                    else
                    {
                        sMdiCaption = MessageKeys.MsgApplicationName + "        Current Company:  " + GlobalFunctions.DatabaseName
                        + "        Financial Period:  " + GlobalFunctions.sfinancialPeriodName + "         Login User: " + txtUserName.Text
                        + "     Location : " + cmbLocation.Text;
                        UICommon.frmMdi.Text = sMdiCaption;
                    }
                    ANIHelper anihelper = new ANIHelper();
                    GlobalFunctions.LoginSessionID = anihelper.GetSessionID(loginUser.id);

                    if (GlobalFunctions.sAutoBackupPath != "" && GlobalFunctions.blnBackupWhileLogin)
                    {
                        UICommon.AutoBackup(true);
                    }

                    
                    this.DialogResult = DialogResult.OK;

                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            finally
            {
                EnableButtons(true);
            }
        }
        
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            PopulateLocations();
        }

        private void LoginView_Activated(object sender, EventArgs e)
        {
            txtUserName.Focus();
        }

        private void LoginView_Shown(object sender, EventArgs e)
        {
            txtUserName.Focus();
        }

        private void LoginView_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void LoginView_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F12)
            {
                UICommon.EncryptAllUserPasswords();
                AdminVerificationView verificationView = new AdminVerificationView();
                if (verificationView.ShowDialog() == DialogResult.OK)
                {
                    if (verificationView.blnSuccess)
                    {
                        DatabaseManagerView frm = new DatabaseManagerView();
                        frm.ShowDialog();
                        
                    }
                }
            }
        }
    }
}
