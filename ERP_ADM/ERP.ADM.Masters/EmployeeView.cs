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
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Reflection;
namespace atACC.ADM.Masters
{
    public partial class EmployeeView : SearchFormBase2
    {
        #region Private Varibales
        Employee m_Employee;
        Employee EmpName;
        EmployeeDTL m_EmployeeDTL;
        UserRole m_UserRole;
        AccountLedger Ledger;
        List<Employee> m_Employees;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        List<AccountLedger> entCashAccounts;
        List<AccountLedger> entBankAccounts;
        List<Branch> entDepots;
        ANIHelper aniHelper;
        List<MasterValue> entMasterValue;
        List<CommissionSlabHDR> entComSlabHDRs;
        CommissionSlabHDR entComSlabHDR;
        bool onLoad = true;
        #endregion

        #region Constructors
        public EmployeeView()
        {
            InitializeComponent();
            iContextID = 43;
            aniHelper = new ANIHelper();
        }
        public EmployeeView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 43;
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Public Properties
        public int CurrentEmployeeType;// For Loading From Other UI
        public int CurrentUserRole;
        public Employee CurrentEmployee { get; set; }
        public int CurrentEmployeeID { get; set; }
        #endregion

        #region Populate Events
        private void LoadSettings()
        {
            lblAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            txtAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
        }
        private void SelectButtonContactDetails()
        {
            try
            {
                tabEmployeeView.SelectedTab = tabContactDetails;
                btnContactDetails.BackColor = Color.White;
                btnContactDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnMobileSettings1.BackColor = Color.Transparent;
                btnMobileSettings1.ForeColor = Color.White;
                btnMobileSettings2.BackColor = Color.Transparent;
                btnMobileSettings2.ForeColor = Color.White;
                btnSelected.Top = btnContactDetails.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectMobileSettings1()
        {
            try
            {
                tabEmployeeView.SelectedTab = tabsettings1;
                btnMobileSettings1.BackColor = Color.White;
                btnMobileSettings1.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor  = Color.Transparent;
                btnContactDetails.ForeColor  = Color.White;
                btnMobileSettings2.BackColor = Color.Transparent;
                btnMobileSettings2.ForeColor = Color.White;
                btnSelected.Top = btnMobileSettings1.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectMobileSettings2()
        {
            try
            {
                tabEmployeeView.SelectedTab = tabsettings2;
                btnMobileSettings2.BackColor = Color.White;
                btnMobileSettings2.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = Color.White;
                btnMobileSettings1.BackColor = Color.Transparent;
                btnMobileSettings1.ForeColor = Color.White;
                btnSelected.Top = btnMobileSettings2.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateEntities()
        {
            try
            {
                m_Employees = db.Employees
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .ToList();
                entCashAccounts = aniHelper.GetCashAccounts(db);
                entBankAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 26)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .ToList();
                entMasterValue = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.Mobileprivilege).ToList();
                int ibranchtype = (int)ENMVBranchType.Depot;
                entDepots  = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                             .Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCountry()
        {
            try
            {
                CmbCountry.DataSource = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateUserAttribute()
        {
            try
            {
                //**To Fill UserRole**//
                List<UserRole> m_UserRoles = db.UserRoles.OrderBy(x => x.RoleName).ToList();
                m_UserRole = new UserRole();
                m_UserRole.id = 0;
                m_UserRole.RoleName = MessageKeys.MsgNone;
                m_UserRoles.Insert(0, m_UserRole);
                
                objLib.fnFillCombo(ref cmbMobilePrivilege, entMasterValue, "Name", "id");
                objLib.fnFillCombo(ref cmbUserRole, m_UserRoles, "RoleName", "id");
                objLib.fnFillCombo(ref cmbCashAccount, entCashAccounts, "LedgerName", "id");
                objLib.fnFillCombo(ref cmbBankAccount, entBankAccounts, "LedgerName", "id");
                objLib.fnFillCombo(ref cmbDepot, entDepots, "Name", "id");
                //**To Fill EmployeeType**//
                cmbEmployeeType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == 20).OrderBy(x=>x.Name).ToList();
                cmbEmployeeType.DisplayMember = "Description";
                cmbEmployeeType.ValueMember = "id";
                cmbEmployeeType.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCommissionSlab() 
        {
            try
            {
                entComSlabHDRs = db.CommissionSlabHDRs.ToList();
                entComSlabHDR = new CommissionSlabHDR();
                entComSlabHDR.id = 0;
                entComSlabHDR.Name = MessageKeys.MsgNone;
                entComSlabHDRs.Insert(0, entComSlabHDR);
                objLib.fnFillCombo(ref cmbCommissionSlab, entComSlabHDRs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Employee, 0, 0,txtCode.Text);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cmbEmployeeType, MessageKeys.MsgChooseEmployeeType);
                tooltip.SetToolTip(cmbUserRole, MessageKeys.MsgChooseUserRole);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtinactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtAddress1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtAddress2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtAddress3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPostalCode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Employee employee = db.Employees.Where(x => x.Code == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (employee != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(employee.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtAccount.Text = txtName.Text;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbEmployeeType_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbEmployeeType.SelectedValue.ToInt32() == (int)ENMVEmployeeType.SalesMan && GlobalFunctions.blnMobileIntegration)
            {
                chkAllowMobileLogin.Visible = true;
            }
            else
            {
                chkAllowMobileLogin.Visible = false;
            }
            if (cmbEmployeeType.SelectedValue.ToInt32() == (int)ENMVEmployeeType.SalesMan && GlobalFunctions.blnEnableSalesmanCommissionInSales)
            {
                lblCommission.Enabled = cmbCommissionSlab.Enabled = true;
            }
            else 
            {
                lblCommission.Enabled = cmbCommissionSlab.Enabled = false;
            }
        }
        private void rbtActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter && !chkAllowMobileLogin.Visible)
                {
                    SelectButtonContactDetails();
                    e.Handled = true;
                    txtAddress1.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtinactive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter && !chkAllowMobileLogin.Visible)
                {
                    SelectButtonContactDetails();
                    e.Handled = true;
                    txtAddress1.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkAllowMobileLogin_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    e.Handled = true;
                    txtAddress1.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkAllowMobileLogin_Click(object sender, EventArgs e)
        {
            if (chkAllowMobileLogin.Checked)
            {
                btnContactDetails.Visible = true;
                btnMobileSettings1.Visible = true;
                btnMobileSettings2.Visible = true;
                btnSelected.Visible = true;
                SelectButtonContactDetails();
                txtAddress1.Focus();
            }
            else
            {
                btnContactDetails.Visible = false;
                btnMobileSettings1.Visible = true;
                btnMobileSettings2.Visible = true;
                btnSelected.Visible = false;
                SelectButtonContactDetails();
            }
        }
        private void btnContactDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonContactDetails();
                txtAddress1.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnMobileIntegration_Click(object sender, EventArgs e)
        {
            try
            {
                SelectMobileSettings1();
                cmbMobilePrivilege.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnMobileSettings2_Click(object sender, EventArgs e)
        {
            try
            {
                SelectMobileSettings2();

            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return && chkAllowMobileLogin.Checked)
                {
                    SelectMobileSettings1();
                    e.Handled = true;
                    cmbMobilePrivilege.Focus();
                }
                else
                {
                    if (e.KeyCode == Keys.Return)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbMobilePrivilege_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbMobilePrivilege.SelectedValue.ToInt32() == (int)ENMVMobileprivilege.MISReport)
            {
                lblDepot.Enabled = lblCashAccount.Enabled = lblBankAccount.Enabled = false;
                cmbDepot.Enabled = cmbCashAccount.Enabled = cmbBankAccount.Enabled = false;
                grpAdditionalPrivillages.Enabled = false;
            }
            else
            {
                lblDepot.Enabled = lblCashAccount.Enabled = lblBankAccount.Enabled = true;
                cmbDepot.Enabled = cmbCashAccount.Enabled = cmbBankAccount.Enabled = true;
                grpAdditionalPrivillages.Enabled = true;
            }
        }
        private void chkReceipt_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework events
        private void EmployeeView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Employee = new Employee();
                Ledger = new AccountLedger();
                EmpName = new Employee();
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper();
                entCashAccounts = new List<AccountLedger>();
                entBankAccounts = new List<AccountLedger>();
                entDepots = new List<Branch>();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void EmployeeView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                ShowToolTip();
                PopulateEntities();
                PopulateCountry();
                PopulateUserAttribute();
                PopulateCommissionSlab();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                if (CurrentEmployeeType != 0)
                {
                    cmbEmployeeType.SelectedValue = CurrentEmployeeType;
                    cmbEmployeeType.Enabled = false;
                }
                if (CurrentUserRole != 0)
                {
                    cmbUserRole.SelectedValue = CurrentUserRole;
                    cmbUserRole.Enabled = false;
                }
                btnContactDetails.Visible = btnMobileSettings1.Visible = btnSelected.Visible = false;
                lblCommission.Visible = cmbCommissionSlab.Visible = GlobalFunctions.blnEnableSalesmanCommissionInSales;
                lblCommission.Enabled = cmbCommissionSlab.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void EmployeeView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_Employee = new Employee();
                txtCode.Focus();
                rbtActive.Checked = true;
                SelectButtonContactDetails();
                GetSeqNo();
                onLoad = true;
                PopulateEntities();
                PopulateUserAttribute();
                PopulateCommissionSlab();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                btnContactDetails.Visible = btnMobileSettings1.Visible= btnMobileSettings2.Visible = btnSelected.Visible = false;
                lblCommission.Enabled = cmbCommissionSlab.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool EmployeeView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cmbEmployeeType.Text.Trim() == "") { errProvider.SetError(cmbEmployeeType, MessageKeys.MsgSelectEmployeeType); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPostalCode.Text))
                {
                    errProvider.SetError(txtPostalCode, MessageKeys.MsgInvalidPincode);
                    SelectButtonContactDetails();
                    txtPostalCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text))
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    SelectButtonContactDetails();
                    txtMobile.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    SelectButtonContactDetails();
                    txtEmail.Focus();
                    return false;
                }
                if (chkAllowMobileLogin.Checked)
                {
                    if (txtMobile.Text.Trim() == "")
                    {
                        errProvider.SetError(txtMobile, MessageKeys.MsgMobileNumberMustBeEntered);
                        SelectButtonContactDetails();
                        txtMobile.Focus();
                        return false;
                    }
                    if (txtMobile.Text != string.Empty)
                    {
                        string strPhone = txtMobile.Text;
                        if (strPhone.Substring(0, 1) != "+")
                        {
                            errProvider.SetError(txtMobile, MessageKeys.MsgCountry + " " + MessageKeys.MsgCodeMustBeEntered);
                            SelectButtonContactDetails();
                            txtMobile.Focus();
                            return false;
                        }
                    }
                    if (NewRecord)
                    {
                        var _EmployeeMobile = db.EmployeeDTLs.Where(x => x.Mobile != null && x.Mobile == txtMobile.Text).SingleOrDefault();
                        if (_EmployeeMobile != null)
                        {
                            errProvider.SetError(txtMobile, MessageKeys.MsgMobileNumber+ " " + MessageKeys.MsgAlreadyExist);
                            SelectButtonContactDetails();
                            txtMobile.Focus();
                            return false;
                        }
                        int iDepotID = cmbDepot.SelectedValue.ToInt32();
                        var _Depot = db.Employees.Where(y => y.FK_DepotID == iDepotID).SingleOrDefault();
                        if (_Depot != null)
                        {
                            errProvider.SetError(cmbDepot, MessageKeys.MsgDepotHasAlreadyAssignedToAnotherUser);
                            SelectMobileSettings1();
                            cmbDepot.Focus();
                            return false;
                        }
                    }
                    else
                    {
                        var _EmployeeMobile = db.EmployeeDTLs.Where(x => x.Mobile != null && x.FK_EmployeeID!= m_Employee.id && x.Mobile == txtMobile.Text).SingleOrDefault();
                        if (_EmployeeMobile != null)
                        {
                            errProvider.SetError(txtMobile, MessageKeys.MsgMobileNumber+" " + MessageKeys.MsgAlreadyExist);
                            SelectButtonContactDetails();
                            txtMobile.Focus();
                            return false;
                        }
                        int iDepotID = cmbDepot.SelectedValue.ToInt32();
                        var _Depot = db.Employees.Where(y => y.FK_DepotID == iDepotID && y.id != m_Employee.id).SingleOrDefault();
                        if (_Depot != null)
                        {
                            errProvider.SetError(cmbDepot, MessageKeys.MsgDepotHasAlreadyAssignedToAnotherUser);
                            SelectMobileSettings1();
                            cmbDepot.Focus();
                            return false;
                        }
                    }
                    if ((cmbMobilePrivilege.SelectedValue.ToInt32() == (int)ENMVMobileprivilege.Transaction || cmbMobilePrivilege.SelectedValue.ToInt32() == (int)ENMVMobileprivilege.All))
                    {
                        if (cmbDepot.SelectedValue == null)
                        {
                            errProvider.SetError(cmbDepot, MessageKeys.MsgDepoMustbeSelected);
                            SelectMobileSettings1();
                            cmbDepot.Focus();
                            return false;
                        }
                        if (cmbCashAccount.SelectedValue == null)
                        {
                            errProvider.SetError(cmbCashAccount, MessageKeys.MsgCashAccountMustBeSelected);
                            SelectMobileSettings1();
                            cmbCashAccount.Focus();
                            return false;
                        }
                        if (cmbBankAccount.SelectedValue == null)
                        {
                            errProvider.SetError(cmbBankAccount,MessageKeys.MsgBankAccount + " " +MessageKeys.MsgMustbeSelected);
                            SelectMobileSettings1();
                            cmbBankAccount.Focus();
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool EmployeeView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = db.Companies.Select(X => X.FK_Currency).Single().Value;
                    Ledger = objHelper.CreateAccount(ref db, 43,txtCode.Text, txtAccount.Text, 41, CurrencyID, rbtActive.Checked ? 1 : 0,txtAccountDescription.Text);
                }
                if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = db.Companies.Select(X => X.FK_Currency).Single().Value;
                    objHelper.UpdateAccount(ref db, 43, txtAccount.Text, 41, CurrencyID, rbtActive.Checked ? 1 : 0, Ledger, txtAccountDescription.Text);
                }

                if (NewRecord)
                {
                    m_Employee = new Employee();
                    m_EmployeeDTL = new EmployeeDTL();
                }

                //** Main Details ** Table = TB_ADM_Employee **//
                m_Employee.ContextID = iContextID;
                m_Employee.LocationID = GlobalFunctions.LoginLocationID;
                m_Employee.LoginUserID = GlobalFunctions.LoginUserID;
                m_Employee.Code = txtCode.Text;
                m_Employee.Name = txtName.Text;
                m_Employee.FK_Account = Ledger.id;
                m_Employee.Description = txtDescription.Text;
                m_Employee.SalesManWiseCustomers = chksalesmanwisecustomer.Checked;
                m_Employee.HideCashReceived = chkhidecashreceived.Checked;
                m_Employee.HideCardReceived = chkhidecardreceived.Checked;
                m_Employee.HideRoundoff = chkhideroundoff.Checked;
                m_Employee.HideTotalStock = chkHideTotalStock.Checked;
                if (cmbEmployeeType.SelectedValue != null)
                {
                    m_Employee.FK_MVEmployeeTypeID = cmbEmployeeType.SelectedValue.ToString2().ToInt32();
                }
                if (cmbUserRole.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_Employee.FK_UserRoleID = cmbUserRole.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_Employee.FK_UserRoleID = null;
                }
                if (cmbCommissionSlab.SelectedValue != null && cmbCommissionSlab.SelectedValue.ToInt32() != 0)
                {
                    m_Employee.FK_CommissionSlabID = cmbCommissionSlab.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_Employee.FK_CommissionSlabID = null;
                }

                m_Employee.Status = rbtActive.Checked ? 1 : 0;
                m_Employee.FK_BranchID = GlobalFunctions.LoginLocationID;
                if (GlobalFunctions.blnMobileIntegration && chkAllowMobileLogin.Checked && cmbEmployeeType.SelectedValue.ToInt32() == (int)ENMVEmployeeType.SalesMan)
                {
                    m_Employee.mobileLogin = chkAllowMobileLogin.Checked;
                    m_Employee.FK_MobilePrevilage = cmbMobilePrivilege.SelectedValue.ToInt32();
                    m_Employee.FK_DepotID = cmbDepot.SelectedValue.ToInt32();
                    m_Employee.FK_CashAccountID = cmbCashAccount.SelectedValue.ToInt32();
                    m_Employee.FK_BankAccountID = cmbBankAccount.SelectedValue.ToInt32();
                    m_Employee.RateEdit = chkRateEdit.Checked;
                    m_Employee.DateEdit = chkDateEdit.Checked;
                    m_Employee.Receipt = chkReceipt.Checked;
                    m_Employee.SalesReport = chkSalesReport.Checked;
                    m_Employee.StockVisiblity = chkStockVisiblity.Checked;
                    m_Employee.HidePurchaseRate = chkhideprate.Checked;
                    m_Employee.ArabicPrint = chkArabicPrint.Checked;
                    m_Employee.SalesRateLessThanPurchaseRate = chkblockpratelessthansalesrate.Checked;
                    m_Employee.ImageSelection = chkImageSelection.Checked;
                    m_Employee.blockNegativeStock = chkblocknegativestock.Checked;
                    m_Employee.BlockSalesRateLessThanMinimumSalesRate = chksalesratelessthanminimum.Checked;
                }
                else
                {
                    m_Employee.mobileLogin = false;
                    m_Employee.FK_MobilePrevilage = null;
                    m_Employee.FK_DepotID = null;
                    m_Employee.FK_CashAccountID = null;
                    m_Employee.FK_BankAccountID = null;
                    m_Employee.RateEdit = false;
                    m_Employee.DateEdit = false;
                    m_Employee.Receipt = false;
                    m_Employee.SalesReport = false;
                    m_Employee.StockVisiblity = false;
                    m_Employee.HidePurchaseRate = false;
                    m_Employee.ArabicPrint = false;
                    m_Employee.SalesRateLessThanPurchaseRate = false;
                    m_Employee.ImageSelection = false;
                    m_Employee.blockNegativeStock = false;
                    m_Employee.BlockSalesRateLessThanMinimumSalesRate = false;
                }
                //**Contact Details ** Table = TB_ADM_EmployeeDTL//
                m_EmployeeDTL.ContextID = iContextID;
                m_EmployeeDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_EmployeeDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_EmployeeDTL.Address1 = txtAddress1.Text;
                m_EmployeeDTL.Address2 = txtAddress2.Text;
                m_EmployeeDTL.Address3 = txtAddress3.Text;
                m_EmployeeDTL.City = txtCity.Text;
                m_EmployeeDTL.State = txtState.Text;
                if (CmbCountry.SelectedValue != null)
                {
                    m_EmployeeDTL.FK_CountryID = CmbCountry.SelectedValue.ToString2().ToInt32();
                }
                m_EmployeeDTL.PostalCode = txtPostalCode.Text;
                m_EmployeeDTL.Telephone = txtTelephone.Text;
                m_EmployeeDTL.Mobile = txtMobile.Text;
                m_EmployeeDTL.Email = txtEmail.Text;
                m_EmployeeDTL.FK_EmployeeID = m_Employee.id;
                m_EmployeeDTL.EmployeeImage = atImageframe.ImageData;
                m_EmployeeDTL.CreditLimit = txtCreditLimit.Value;
                if (NewRecord)
                {
                    db.Employees.AddObject(m_Employee);
                    db.EmployeeDTLs.AddObject(m_EmployeeDTL);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Employee, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_EmployeeDTL, EntityState.Modified);
                }
                db.SaveChanges();
                if (GlobalFunctions.blnMobileIntegration)
                {
                    if (m_Employee.mobileLogin.toBool())
                    {
                        GlobalFunctions.AddToFireBase("ALLUSERS", "0");
                    }
                }
                CurrentEmployee = m_Employee;
                CurrentEmployeeID = m_Employee.id;
                if (FromOtherForm)
                {
                    try
                    {
                        Assembly assembly = Assembly.LoadFile(Application.StartupPath + "\\ERP.UI.exe");
                        Type type = assembly.GetType("atACC.UI.UIClasses.UICommon");
                        IUICommon _uicommon = (IUICommon)Activator.CreateInstance(type);
                        _uicommon.ShowLoginEmployeeImage();
                    }
                    catch { }
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_EmployeeCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return EmployeeView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_EmployeeName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgEmployee + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtAccount.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool EmployeeView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void EmployeeView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mEmployee = m_Employees.Select(x => new { id = x.id, Code = x.Code, Name = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = mEmployee;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            m_Employee=db.Employees.Where(x => x.id == ID).SingleOrDefault();
            if (m_Employee != null)
            {
                //**Main Details**//
                txtCode.Text = m_Employee.Code;
                txtName.Text = m_Employee.Name;
                Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_Employee.FK_Account).First();
                txtAccount.Text = Ledger.LedgerName;
                txtAccountDescription.Text = Ledger.LedgerName2;
                txtDescription.Text = m_Employee.Description;
                cmbEmployeeType.SelectedValue = m_Employee.FK_MVEmployeeTypeID.ToString2().ToInt32();
                cmbUserRole.SelectedValue = m_Employee.FK_UserRoleID.ToString2().ToInt32();
                rbtActive.Checked = m_Employee.Status == 1 ? true : false;
                rbtinactive.Checked = m_Employee.Status == 1 ? false : true;
                chkAllowMobileLogin.Checked = m_Employee.mobileLogin.toBool()==true? true: false;
                chksalesmanwisecustomer.Checked = m_Employee.SalesManWiseCustomers.toBool();
                chkArabicPrint.Checked = m_Employee.ArabicPrint.toBool();
                chkImageSelection.Checked = m_Employee.ImageSelection.toBool();
                chkblockpratelessthansalesrate.Checked = m_Employee.SalesRateLessThanPurchaseRate.toBool();
                chkblocknegativestock.Checked = m_Employee.blockNegativeStock.toBool();
                chksalesratelessthanminimum.Checked = m_Employee.BlockSalesRateLessThanMinimumSalesRate.toBool();
                chkhidecashreceived.Checked = m_Employee.HideCashReceived.toBool();
                chkhidecardreceived.Checked = m_Employee.HideCardReceived.toBool();
                chkhideroundoff.Checked = m_Employee.HideRoundoff.toBool();
                chkHideTotalStock.Checked = m_Employee.HideTotalStock.toBool();
                if (m_Employee.FK_CommissionSlabID != null)
                {
                    cmbCommissionSlab.SelectedValue = m_Employee.FK_CommissionSlabID;
                }
                if (chkAllowMobileLogin.Checked)
                {
                    btnContactDetails.Visible = true;
                    btnMobileSettings1.Visible = true;
                    btnMobileSettings2.Visible = true;
                    btnSelected.Visible = true;
                }
                else
                {
                    btnContactDetails.Visible = false;
                    btnMobileSettings1.Visible = false;
                    btnMobileSettings2.Visible = false;
                    btnSelected.Visible = false;
                }
                cmbMobilePrivilege.SelectedValue = m_Employee.FK_MobilePrevilage == null ? (int)ENMVMobileprivilege.Transaction : m_Employee.FK_MobilePrevilage;
                if (m_Employee.FK_DepotID != null)
                {
                    cmbDepot.SelectedValue = m_Employee.FK_DepotID;
                }
                if (m_Employee.FK_CashAccountID != null)
                {
                    cmbCashAccount.SelectedValue = m_Employee.FK_CashAccountID;
                }
                if (m_Employee.FK_BankAccountID != null)
                {
                    cmbBankAccount.SelectedValue = m_Employee.FK_BankAccountID;
                }
                chkRateEdit.Checked = m_Employee.RateEdit.toBool() == true ? true : false;
                chkDateEdit.Checked = m_Employee.DateEdit.toBool() == true ? true : false;
                chkReceipt.Checked = m_Employee.Receipt.toBool() == true ? true : false;
                chkhideprate.Checked = m_Employee.HidePurchaseRate.toBool();
                chkSalesReport.Checked = m_Employee.SalesReport.toBool() == true ? true : false;
                chkStockVisiblity.Checked = m_Employee.StockVisiblity.toBool() == true ? true : false;
                m_EmployeeDTL = db.EmployeeDTLs.Where(x => x.FK_EmployeeID == m_Employee.id).Single();

                //**Contact Details**//
                txtAddress1.Text = m_EmployeeDTL.Address1;
                txtAddress2.Text = m_EmployeeDTL.Address2;
                txtAddress3.Text = m_EmployeeDTL.Address3;
                txtCity.Text = m_EmployeeDTL.City;
                txtState.Text = m_EmployeeDTL.State;
                CmbCountry.SelectedValue = m_EmployeeDTL.FK_CountryID.ToString2().ToInt32();
                txtPostalCode.Text = m_EmployeeDTL.PostalCode;
                txtTelephone.Text = m_EmployeeDTL.Telephone;
                txtMobile.Text = m_EmployeeDTL.Mobile;
                txtEmail.Text = m_EmployeeDTL.Email;
                atImageframe.ImageData = m_EmployeeDTL.EmployeeImage;
                txtCreditLimit.Value = m_EmployeeDTL.CreditLimit ?? 0;
            }
        }
        private bool EmployeeView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mEmployee = new { id = 0, Code = "", Name = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mEmployee).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private void EmployeeView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtCode.Focus();
                if (cmbEmployeeType.SelectedValue.ToInt32() == (int)ENMVEmployeeType.SalesMan && GlobalFunctions.blnEnableSalesmanCommissionInSales)
                {
                    lblCommission.Enabled = cmbCommissionSlab.Enabled = true;
                }
                else
                {
                    lblCommission.Enabled = cmbCommissionSlab.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool EmployeeView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(Ledger);
                db.DeleteObject(m_EmployeeDTL);
                db.DeleteObject(m_Employee);
                db.SaveChanges();
                PopulateEntities();
                PopulateCommissionSlab();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void EmployeeView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
}

