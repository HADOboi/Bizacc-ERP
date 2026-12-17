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
namespace atACC.ANI.Masters
{
    public partial class ChartofAccountView : SearchFormBase2
    {
        #region Constructor
        public ChartofAccountView(int _iTab)
            : this()
        {
            blnFromOtherWindow = true;
            iTab = _iTab;
            tacAccount.SelectTab(iTab);
        }
        public ChartofAccountView()
        {
            InitializeComponent();
            iContextID = 41;
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            db = atContext.CreateContext();
            _TreeFont = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
        }
        #endregion

        #region Private Variables
        AccountGroup m_AccountGroup;
		AccountGroup m_OldAccountGroup;
        List<AccountGroup> m_AccountGroups;
        AccountLedger m_AccountLedger;
		AccountLedger m_OldAccountLedger;
        List<AccountLedger> m_AccountLedgers;
        atACCContextEntities db;
        List<AccountGroup> m_ParentGroups;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        ContextMenu ContextMenusGroup;
        ContextMenu ContextMenusLedger;
        TreeNode RightclickedNode;
        List<CurrencyClass> entCurrencys;
        bool blnFromOtherWindow = false;
        int iTab;
        ToolTip tooltip;
        Font _TreeFont;
        bool onLoad = true;
        #endregion

        #region Public Properties
        public AccountLedger CurrentAccountLedger { get; set; }
        public AccountGroup CurrentAccountGroup { get; set; }
        #endregion

        #region Public Methods
        public override void ReLoadData(int ID)
        {
            try
            {
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
					ClearAll();
                    db = atContext.CreateContext();
                    m_AccountGroup = db.AccountGroups.Where(x => x.id == ID).SingleOrDefault();
					m_AccountGroup.CopyTo(m_OldAccountGroup);
                    if (m_AccountGroup != null)
                    {
                        ShowAccountGroup(m_AccountGroup);
                    }
                }
                else
                {
					ClearAll();
                    db = atContext.CreateContext();
                    m_AccountLedger = db.AccountLedgers.Where(x => x.id == ID).SingleOrDefault();
					m_AccountLedger.CopyTo(m_OldAccountLedger);
                    if (m_AccountLedger != null)
                    {
                        ShowLedger(m_AccountLedger);
                    }
                   
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void AfterOnPopulate()
        {
            try
            {
                base.AfterOnPopulate();
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    DeleteButton.Enabled = !(m_AccountGroup.BuiltIn ?? false);
                    EditButton.Enabled = !(m_AccountGroup.BuiltIn ?? false);
                }
                else
                {
                    if (isValidParentGroup(false))
                    {
                        DeleteButton.Enabled = !(m_AccountLedger.BuiltIn ?? false);
                        cmbParentGroup2.Enabled = !(m_AccountLedger.BuiltIn ?? false);
                        //EditButton.Enabled = !(m_AccountLedger.BuiltIn ?? false);
                    }
                    else
                    {
                         DeleteButton.Enabled=false;
                        EditButton.Enabled =false;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Private Methods
		private void LoadSettings()
		{
			txtExRate.Format = "N" + GlobalFunctions.CompanyNoofDecimals;
			txtTaxRate.Format = "N" + GlobalFunctions.CompanyNoofDecimals;

            lblGroupDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            lblDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            txtGroupName2.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            txtledgername2.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
        }
		private void ClearAll()
		{
			ClearForm();
			ClearEntities();
			InitControls();
		}
		private void ClearEntities()
		{
			m_AccountGroup = new AccountGroup();
			m_AccountLedger = new AccountLedger();
			m_OldAccountLedger = new AccountLedger();
			m_OldAccountGroup = new AccountGroup();
		}
		private void InitControls()
		{
			lblBuiltInGroup.Visible = false;
			lblBuiltInLedger.Visible = false;
            lblCannotEditorDelete.Visible = false;
			rbtActive1.Checked = true;
			rbtActive2.Checked = true;
			pnlAccountGroup.Enabled = true;
			pnlAccountLedger.Enabled = true;
			btnAccountGroup.Enabled = true;
			btnAccountLedger.Enabled = true;
			cmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
			txtTaxRate.Enabled = chkTaxableAccount.Checked;
		}
        private List<AccountGroup> fnGetAccountGroupsUnder(int UnderID)
        {
            try
            {
                return m_AccountGroups.Where(x => x.Under.Value == UnderID).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNoGroup()
        {
            try
            {
                txtGroupCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AccountGroup, 0, 0, txtGroupCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNoLedger()
        {
            try
            {
                txtLedCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AccountLedger, 0, 0, txtLedCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateParentGroupCombo()
        {
            try
            {
                m_ParentGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
                objLib.fnFillCombo(ref cmbParentGroup1, m_ParentGroups, "GroupName", "id");
                objLib.fnFillCombo(ref cmbParentGroup2, m_ParentGroups, "GroupName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void InitEntities()
        {
            try
            {
                m_AccountGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
                m_AccountLedgers = db.AccountLedgers
                    .Where(x => (x.Visible ?? true) && (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn==true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.LedgerName).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCountry()
        {
            try
            {
                entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { Id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
                cmbCountry.DisplayMember = "CurrencyName";
                cmbCountry.ValueMember = "Id";
                cmbCountry.DataSource = entCurrencys;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectCompanyCurrencyExRate()
        {
            try
            {
                if (cmbCountry.SelectedValue.ToString2().ToInt32() == GlobalFunctions.CompanyCurrencyID)
                {
                    txtExRate.Enabled = false;
                    return;
                }
                else
                {
                    txtExRate.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableMulticurrency()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
                {
                    cmbCountry.Visible = false;
                    txtExRate.Visible = false;
                    lblCountry.Visible = false;
                    lblExchangingRate.Visible = false;
                    lblMandatory7.Visible = false;
                    lblMandatory8.Visible = false;
                    pnlStatus2.Top = cmbCountry.Top;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableWACAccountsSettings()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.WAC))
                {
                    gbWACTaxSett.Visible = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowAccountGroup(AccountGroup Group)
        {
            try
            {
                m_AccountGroup = Group;
                if (m_AccountGroup != null)
                {
                    txtGroupCode.Text = m_AccountGroup.Code;
                    txtGroupName.Text = m_AccountGroup.GroupName;
                    txtGroupName2.Text = m_AccountGroup.GroupName2;
                    cmbParentGroup1.SelectedValue = m_AccountGroup.Under;
                    rbtActive1.Checked = m_AccountGroup.Status == 1 ? true : false;
                    rbtInactive1.Checked = m_AccountGroup.Status == 1 ? false : true;
                    DeleteButton.Enabled = !(m_AccountGroup.BuiltIn ?? false);
                    EditButton.Enabled = !(m_AccountGroup.BuiltIn ?? false);
                    lblBuiltInGroup.Visible = (m_AccountGroup.BuiltIn ?? false);
                    if (lblBuiltInGroup.Visible)
                    {
                        lblBuiltInGroup.Text = MessageKeys.MsgCannotDeleteOrEditBulitinAccount;
                    }
                    DisableAccGroup();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowLedger(AccountLedger Ledger)
        {
            try
            {
                m_AccountLedger = Ledger;
                if (m_AccountLedger != null)
                {
                    txtLedCode.Text = m_AccountLedger.LedgerCode;
                    txtLedName.Text = m_AccountLedger.LedgerName;
                    txtledgername2.Text = m_AccountLedger.LedgerName2;
                    cmbParentGroup2.SelectedValue = m_AccountLedger.FK_AccountGroupID;
                    if (m_AccountLedger.FK_CurrencyHDRID != null)
                    {
                        cmbCountry.SelectedValue = m_AccountLedger.FK_CurrencyHDRID;
                    }
                    rbtActive2.Checked = m_AccountLedger.Status == 1 ? true : false;
                    rbtInactive2.Checked = m_AccountLedger.Status == 1 ? false : true;
                    DeleteButton.Enabled = !(Ledger.BuiltIn ?? false);
                    cmbParentGroup2.Enabled = !(Ledger.BuiltIn ?? false);
                    lblBuiltInLedger.Visible = (Ledger.BuiltIn ?? false);
                    if (lblBuiltInLedger.Visible)
                    {
                        lblBuiltInLedger.Text = MessageKeys.MsgCannotChangeParentGroupOfBuiltInAccounts;
                    }
                    lblCannotEditorDelete.Visible = (!isValidParentGroup());
                    if (lblCannotEditorDelete.Visible)
                    {
                        lblCannotEditorDelete.Text = MessageKeys.MsgCannotDeleteOrEditBulitinAccount;
                    }
					chkTaxAccount.Checked = (Ledger.TaxAccount ?? false);
					chkTaxableAccount.Checked = (Ledger.TaxableAccount ?? false);
					txtTaxRate.Value = (Ledger.TaxRate ?? 0);
                    DisableAccLedger();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                PopulateCountry();

                PopulateParentGroupCombo();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool isValidUnderGroup()
        {
            try
            {
                int groupID = tacAccount.SelectedTab == tabAccountGroup ? cmbParentGroup1.SelectedValue.ToInt32() : cmbParentGroup2.SelectedValue.ToInt32();

                switch (groupID)
                {
                    case (int)ENAccountGroups.BalanceSheet:
                    case (int)ENAccountGroups.ProfitandLossAccount:                    
                    case (int)ENAccountGroups.Income:
                    case (int)ENAccountGroups.Expenses:
                        if (tacAccount.SelectedTab == tabAccountGroup)
                        {
                            errProvider.SetError(cmbParentGroup1, MessageKeys.MsgCannotCreateGroupLedgerUnder
                                + " " + cmbParentGroup1.Text);
                        }
                        else
                        {
                            errProvider.SetError(cmbParentGroup2, MessageKeys.MsgCannotCreateGroupLedgerUnder
                                + " " + cmbParentGroup2.Text);
                        }
                        return false;
                    default:
                        return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool IsGroupHaveCircularReference()
        {
            int iParentGroupID = cmbParentGroup1.SelectedValue.ToInt32();
            int iLevel = 0;
            while (iParentGroupID != 0 && iLevel < 1000)
            {
                iLevel++;
                if (iParentGroupID == m_AccountGroup.id)
                {
                    errProvider.SetError(cmbParentGroup1, "Cannot set selected parent due to circular reference");
                    return false;
                }
                AccountGroup group = db.AccountGroups.Where(x => x.id == iParentGroupID).SingleOrDefault();
                if (group != null)
                    iParentGroupID = group.Under.ToInt32();
                else
                    iParentGroupID = 0;
            }
            return true;
        }
        private bool isValidParentGroup(bool isForSave=true)
        {
            try
            {
                int igroupselected = cmbParentGroup2.SelectedValue.ToInt32();
                List<AccountGroup> ListofDebtors = aniHelper.GetAccountGroups((int)ENAccountGroups.Debtors);
                List<AccountGroup> ListofCreditors = aniHelper.GetAccountGroups((int)ENAccountGroups.Creditors);
                List<AccountGroup> ListofBanks = aniHelper.GetAccountGroups((int)ENAccountGroups.Banks);
                List<AccountGroup> ListofEmployee = aniHelper.GetAccountGroups((int)ENAccountGroups.SalaryPayable);
                List<AccountGroup> ListofAgent = aniHelper.GetAccountGroups((int)ENAccountGroups.AgentCommision);
                if (ListofDebtors.Union(ListofCreditors).Union(ListofBanks).Union(ListofEmployee).Union(ListofAgent).Where(x => x.id == igroupselected).Any())
                {
                    if (isForSave)
                    {
                        errProvider.SetError(cmbParentGroup2, MessageKeys.MsgYouCannotCreateAccountUnder
                                   + " " + cmbParentGroup2.Text);
                    }
                    return false;
                }
                return true;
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
                tooltip.SetToolTip(txtGroupCode, MessageKeys.MsgEnterGroupCode);
                tooltip.SetToolTip(txtGroupName, MessageKeys.MsgEnter + " " + MessageKeys.MsgGroupName);
                tooltip.SetToolTip(cmbParentGroup1, MessageKeys.MsgChooseGroupUnder);
                tooltip.SetToolTip(txtLedCode, MessageKeys.MsgEnter + " " + MessageKeys.MsgLedgerCode);
                tooltip.SetToolTip(txtLedName, MessageKeys.MsgEnter + " " + MessageKeys.MsgLedgerName);
                tooltip.SetToolTip(cmbParentGroup2, MessageKeys.MsgChooseGroupUnder);
                tooltip.SetToolTip(cmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtExRate, MessageKeys.MsgEnterExchangeRate);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DisableAccLedger()
        {
            pnlAccountGroup.Enabled = false;
            btnAccountGroup.Enabled = false;
            btnAccountLedger.Enabled = false;
        }
        private void DisableAccGroup()
        {
            pnlAccountGroup.Enabled = false;
            btnAccountGroup.Enabled = false;
            btnAccountLedger.Enabled = false;
        }
        //**For FormDesign**//
        private void SelectButtonAccountGroup()
        {
            try
            {
				if(tacAccount.SelectedTab != tabAccountGroup)
				{
					tacAccount.SelectedTab = tabAccountGroup;
					btnAccountGroup.BackColor = Color.White;
					btnAccountGroup.ForeColor = Color.FromArgb(61, 77, 125);
					btnAccountLedger.BackColor = Color.Transparent;
					btnAccountLedger.ForeColor = Color.White;
					btnSelected.Top = btnAccountGroup.Top;
				}
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonAccountLedger()
        {
            try
            {
				if(tacAccount.SelectedTab != tabAccountLedger)
				{
					tacAccount.SelectedTab = tabAccountLedger;
					btnAccountLedger.BackColor = Color.White;
					btnAccountLedger.ForeColor = Color.FromArgb(61, 77, 125);
					btnAccountGroup.BackColor = Color.Transparent;
					btnAccountGroup.ForeColor = Color.White;
					btnSelected.Top = btnAccountLedger.Top;
				}
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region FormEvents
        private void ChartofAccountView_Activated(object sender, EventArgs e)
        {
            txtGroupCode.Focus();
            //SelectButtonAccountLedger();
            //txtLedCode.Focus();
        }
        private void txtGroupCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtGroupCode.IsTextChanged())
                {
                    AccountGroup entAccountGroup = db.AccountGroups.Where(x => x.Code == txtGroupCode.Text.Trim()).SingleOrDefault();
                    if (entAccountGroup != null && txtGroupCode.IsTextChanged())
                    {
                        ReLoadData(entAccountGroup.id);
                        onPopulate();
                        AfterOnPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLedCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtLedCode.IsTextChanged())
                {
                    AccountLedger entAccountLedger = db.AccountLedgers.Where(x => x.LedgerCode == txtLedCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (entAccountLedger != null && txtLedCode.IsTextChanged())
                    {
                        ReLoadData(entAccountLedger.id);
                        onPopulate();
                        AfterOnPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChartofAccountView_Load(object sender, EventArgs e)
        {
            try
            {
                SelectButtonAccountGroup();
                txtGroupCode.Focus();
                rbtActive1.Checked = true;
                rbtActive2.Checked = true;
                lblBuiltInGroup.Visible = false;
                lblBuiltInLedger.Visible = false;
                lblCannotEditorDelete.Visible = false;
                if (blnFromOtherWindow)
                {
                    if (iTab == 0)
                    {
                        SelectButtonAccountGroup();
                        txtGroupCode.Focus();
                    }
                    else
                    {
                        SelectButtonAccountLedger();
                        txtLedCode.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChartofAccountView_KeyDown(object sender, KeyEventArgs e)
        {
            if (tacAccount.SelectedTab == tabAccountLedger)
            {
                if (e.KeyCode == Keys.F9 && e.Control)
                {
                    atACCFramework.UserControls.AccountSearchView frm = new AccountSearchView(-1);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        ReLoadData(frm.selectedAccountID);
                        onPopulate();
                        AfterOnPopulate();

                    }
                }
            }
        }
        #endregion

        #region FrameWork Events
        private void ChartofAccountView_atInitialise()
        {
            try
            {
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
        private void ChartofAccountView_atAfterInitialise()
        {
            try
            {
                txtGroupCode.Focus();
                lblBuiltInGroup.Visible = false;
                lblBuiltInLedger.Visible = false;
                lblCannotEditorDelete.Visible = false;
                rbtActive1.Checked = true;
                rbtActive2.Checked = true;
                pnlAccountGroup.Enabled = true;
                pnlAccountLedger.Enabled = true;
                btnAccountGroup.Enabled = true;
                btnAccountLedger.Enabled = true;
				gbWACTaxSett.Visible = true;  // will change in future
				txtTaxRate.Enabled = false;
				LoadSettings();
                ShowToolTip();
                PopulateCombos();
                InitEntities();
                PopulateTreeView();
                EnableMulticurrency();
                EnableWACAccountsSettings();
                GetSeqNoGroup();
                GetSeqNoLedger();
                cmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
				ClearEntities();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
                return;
            }
        }
        private void ChartofAccountView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
				ClearEntities();
                PopulateCombos();
                InitEntities();
                onLoad = true;
                EnableMulticurrency();
                EnableWACAccountsSettings();
                GetSeqNoGroup();
                GetSeqNoLedger();
				InitControls();
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    txtGroupCode.Focus();
                }
                else
                {
                    txtLedCode.Focus();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ChartofAccountView_atValidate(object source)
        {
            try
            {
                errProvider.Clear();
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    if (txtGroupCode.Text == "") { errProvider.SetError(txtGroupCode, MessageKeys.MsgGroupCodeMustBeEntered); return false; }
                    if (txtGroupName.Text == "") { errProvider.SetError(txtGroupName, MessageKeys.MsgGroupNameMustBeEntered); return false; }
                    if (cmbParentGroup1.Text == "") { errProvider.SetError(cmbParentGroup1, MessageKeys.MsgAccountShouldBeSelected); return false; }
                    if (db.AccountGroups.Where(x => x.GroupName.ToUpper() == txtGroupName.Text.ToUpper() && x.id != m_AccountGroup.id).Any())
                    {
                        errProvider.SetError(txtGroupName, MessageKeys.MsgGroupWithSameNameAlreadyExist);
                        txtGroupName.Focus();
                        return false;
                    }
                    if (!isValidUnderGroup()) { return false; }
                    if(!IsGroupHaveCircularReference()) { return false; }
                }
                else
                {
                    if (txtLedCode.Text == "") { errProvider.SetError(txtLedCode, MessageKeys.MsgLedgerCodeMustBeEntered); return false; }
                    if (txtLedName.Text == "") { errProvider.SetError(txtLedName, MessageKeys.MsgLedgerNameMustBeEntered); return false; }
                    if (cmbParentGroup2.Text == "") { errProvider.SetError(cmbParentGroup2, MessageKeys.MsgLedgerNameMustBeEntered); return false; }
                    if (db.AccountLedgers.Where(x => x.LedgerName.ToUpper() == txtLedName.Text.ToUpper() && x.id != m_AccountLedger.id).Any())
                    {
                        errProvider.SetError(txtLedName, MessageKeys.MsgLedgerWithSameNameAlreadyExists);
                        txtLedName.Focus();
                        return false;
                    }
                    if (!isValidUnderGroup() || !isValidParentGroup()) { return false; }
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
        private bool ChartofAccountView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    if (NewRecord)
                    {
                        GetSeqNoGroup();
                        m_AccountGroup = new AccountGroup();
                    }
                    m_AccountGroup.ContextID = iContextID;
                    m_AccountGroup.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountGroup.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountGroup.Code = txtGroupCode.Text;
                    m_AccountGroup.GroupName = txtGroupName.Text;
                    m_AccountGroup.GroupName2 = txtGroupName2.Text;
                    m_AccountGroup.Under = cmbParentGroup1.SelectedValue == null ? 0 : cmbParentGroup1.SelectedValue.ToString().ToInt32();
                    m_AccountGroup.Status = rbtActive1.Checked ? 1 : 0;

                    if (NewRecord)
                    {
                        db.AccountGroups.AddObject(m_AccountGroup);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_AccountGroup, EntityState.Modified);
                    }
                    db.SaveChanges();
                    CurrentAccountGroup = m_AccountGroup;
                    if (blnFromOtherWindow)
                    {
                        this.DialogResult = DialogResult.OK;
                    }
                    return true;
                }
                else
                {
                    if (NewRecord)
                    {
                        GetSeqNoLedger();
                        m_AccountLedger = new AccountLedger();
                    }
                    m_AccountLedger.ContextID = iContextID;
                    m_AccountLedger.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountLedger.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountLedger.LedgerCode = txtLedCode.Text;
                    m_AccountLedger.LedgerName = txtLedName.Text;
                    m_AccountLedger.LedgerName2 = txtledgername2.Text;
                    m_AccountLedger.FK_AccountGroupID = cmbParentGroup2.SelectedValue.ToString().ToInt32();

                    if (cmbCountry.SelectedValue != null)
                    {
                        m_AccountLedger.FK_CurrencyHDRID = cmbCountry.SelectedValue.ToString().ToInt32();
                    }
                    m_AccountLedger.ExRate = txtExRate.Text.ToDecimal();
                    m_AccountLedger.Status = rbtActive2.Checked ? 1 : 0;
					m_AccountLedger.TaxAccount = chkTaxAccount.Checked;
					m_AccountLedger.TaxableAccount = chkTaxableAccount.Checked;
					m_AccountLedger.TaxRate = txtTaxRate.Value;
                    if (NewRecord)
                    {
                        db.AccountLedgers.AddObject(m_AccountLedger);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_AccountLedger, EntityState.Modified);
                    }

                    aniHelper.UpdateExchangeRate(db, iContextID, cmbCountry.SelectedValue.ToString2().ToInt32(), txtExRate.Text.ToDecimal());
                    db.SaveChanges();
                    CurrentAccountLedger = m_AccountLedger;
                    if (blnFromOtherWindow)
                    {
                        this.DialogResult = DialogResult.OK;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool ChartofAccountView_atAfterSave(object source)
        {
            try
            {
                PopulateCombos();
                InitEntities();
                UpdateTreeView();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void ChartofAccountView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    var vAccountGroup = m_AccountGroups.Select(x => new { id = x.id, GroupCode = x.Code, GroupName = x.GroupName }).OrderByDescending(x => x.GroupName);
                    e.SearchEntityList = vAccountGroup;
                }
                else
                {
                    var vAccountLedger = m_AccountLedgers.Select(x => new { id = x.id, LedgerCode = x.LedgerCode, LedgerName = x.LedgerName }).OrderByDescending(x => x.LedgerName);
                    e.SearchEntityList = vAccountLedger;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool ChartofAccountView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    if (e.GetSelectedEntity() != null)
                    {
                        var vAccountGroup = new { id = 0, GroupCode = "", GroupName = "" };
                        onLoad = false;
                        ReLoadData(e.GetSelectedEntity().Cast(vAccountGroup).id);
                    }
                }
                else
                {
                    if (e.GetSelectedEntity() != null)
                    {
                        NewClick();
                        var vAccountLedger = new { id = 0, LedgerCode = "", LedgerName = "" };
                        m_AccountLedger.id = e.GetSelectedEntity().Cast(vAccountLedger).id;
                        onLoad = false;
                        ReLoadData(e.GetSelectedEntity().Cast(vAccountLedger).id);
                    }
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
        private bool ChartofAccountView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                SaveButton.Enabled = true;
                if (SaveButton.Enabled == true)
                {
                    EditButton.Enabled = false;
                }
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    pnlAccountGroup.Enabled = true;
                    btnAccountGroup.Enabled = true;
                    btnAccountLedger.Enabled = false;
                }
                else
                {
                    pnlAccountLedger.Enabled = true;
                    btnAccountLedger.Enabled = true;
                    btnAccountGroup.Enabled = false;
                }
                return true;
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChartofAccountView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                SelectCompanyCurrencyExRate();
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    txtGroupCode.Focus();
                }
                else if (tacAccount.SelectedTab == tabAccountLedger)
                {
                    txtLedCode.Focus();
                    cmbParentGroup2.Enabled = !(m_AccountLedger.BuiltIn ?? false);
                }
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ChartofAccountView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (tacAccount.SelectedTab == tabAccountGroup)
                {
                    db.DeleteObject(m_AccountGroup);
                    db.SaveChanges();
                }
                else
                {
                    db.DeleteObject(m_AccountLedger);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.Delete);
				return false;
            }
        }
        private void ChartofAccountView_atAfterDelete(object source)
        {
            try
            {
                PopulateCombos();
                InitEntities();
                UpdateTreeView();
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
            }
        }
        #endregion

        #region Treeview Methods
        private bool IsPlusMinusClicked(TreeView trv, Point location)
        {
            var hitTest = trv.HitTest(location);
            return hitTest.Location == TreeViewHitTestLocations.PlusMinus;
        }
        private void PopulateTreeView()
        {
            try
            {
                InitEntities();
                trvMenue.Nodes.Clear();
                trvMenue.Nodes.Add("Accounts");
                trvMenue.Nodes[0].Expand();
                PopulateTreeAccountGroups(trvMenue.Nodes[0], 0);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void UpdateTreeView()
        {
            int GrpID = tacAccount.SelectedTab == tabAccountGroup ? m_AccountGroup.Under.ToInt32() : m_AccountLedger.FK_AccountGroupID;

            string nodeName = "G_" + GrpID.ToString();
            TreeNode[] parentNode = trvMenue.Nodes.Find(nodeName, true);
            if (parentNode.Count() > 0)
            {
                parentNode[0].Nodes.Clear();
                PopulateTreeAccountGroups(parentNode[0], GrpID);
                PopulateTreeAccountLedgers(parentNode[0], GrpID);
            }

			int OldGrpID = tacAccount.SelectedTab == tabAccountGroup ? m_OldAccountGroup.Under.ToInt32() : m_OldAccountLedger.FK_AccountGroupID;
			if(OldGrpID != GrpID)
			{
				nodeName = "G_" + OldGrpID.ToString();
				parentNode = trvMenue.Nodes.Find(nodeName, true);
				if(parentNode.Count() > 0)
				{
					parentNode[0].Nodes.Clear();
					PopulateTreeAccountGroups(parentNode[0], OldGrpID);
					PopulateTreeAccountLedgers(parentNode[0], OldGrpID);
				}
			}
        }
        private void PopulateTreeAccountGroups(TreeNode ParentNode, int GroupID)
        {
            try
            {
                foreach (AccountGroup accountgroup in fnGetAccountGroupsUnder(GroupID))
                {
                    TreeNode tnode = new TreeNode()
                    {
                        Text = accountgroup.GroupName,
                        Name = "G_" + accountgroup.id,
                        Tag = accountgroup,
                        ForeColor = Color.Red,
                        NodeFont = _TreeFont
                    };
                    ParentNode.Nodes.Add(tnode);
                    if (GroupID != accountgroup.id)
                    {
                        PopulateTreeAccountGroups(tnode, accountgroup.id);
                    }
					PopulateTreeAccountLedgers(tnode, accountgroup.id);
                    if (GroupID == 0)
                    {
                        ParentNode.Expand();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTreeAccountLedgers(TreeNode ParentNode, int GroupID)
        {
            try
            {
                foreach (AccountLedger ledger in m_AccountLedgers.Where(x => x.FK_AccountGroupID == GroupID).ToList())
                {
                    TreeNode tnode = new TreeNode()
                    {
                        Name = "L_" + ledger.id,
                        Text = ledger.LedgerName,
                        Tag = ledger,
                        NodeFont = _TreeFont,
                        ForeColor = Color.Blue
                    };
                    ParentNode.Nodes.Add(tnode);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Context Menu Methods
        public void CreateContextMenuGroup(TreeNode node)
        {
            try
            {
                //**Add Group**//
                ContextMenusGroup = new ContextMenu();
                ContextMenusGroup.MenuItems.Clear();
                MenuItem menuItemAdd = new MenuItem(MessageKeys.MsgAddGroup);
                menuItemAdd.Click -= new EventHandler(menuItemAddGroup_Click);
                menuItemAdd.Click += new EventHandler(menuItemAddGroup_Click);
                menuItemAdd.Tag = node;
                ContextMenusGroup.MenuItems.Add(menuItemAdd);

                //**Edit Group**//
                MenuItem menuItemEdit = new MenuItem(MessageKeys.MsgEditGroup);
                menuItemEdit.Click -= new EventHandler(menuItemEdit_Click);
                menuItemEdit.Click += new EventHandler(menuItemEdit_Click);
                menuItemEdit.Enabled = EditButton.Enabled;
                menuItemEdit.Tag = node;
                ContextMenusGroup.MenuItems.Add(menuItemEdit);

                //**Delete Group**//
                MenuItem menuItemDelete = new MenuItem(MessageKeys.MsgDeleteGroup);
                menuItemDelete.Click -= new EventHandler(menuItemDelete_Click);
                menuItemDelete.Click += new EventHandler(menuItemDelete_Click);
                menuItemDelete.Enabled = DeleteButton.Enabled;
                menuItemDelete.Tag = node;
                ContextMenusGroup.MenuItems.Add(menuItemDelete);

                //**Add Ledger
                menuItemAdd = new MenuItem(MessageKeys.MsgAddLedger);
                menuItemAdd.Click -= new EventHandler(menuItemAddLedger_Click);
                menuItemAdd.Click += new EventHandler(menuItemAddLedger_Click);
                menuItemAdd.Tag = node;
                ContextMenusGroup.MenuItems.Add(menuItemAdd);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void CreateContextMenuledger(TreeNode node)
        {
            try
            {
                ContextMenusLedger = new ContextMenu();
                ContextMenusLedger.MenuItems.Clear();

                MenuItem menuItemAdd = new MenuItem(MessageKeys.MsgAddLedger);
                menuItemAdd.Click -= new EventHandler(menuItemAddLedger_Click);
                menuItemAdd.Click += new EventHandler(menuItemAddLedger_Click);
                menuItemAdd.Tag = node;
                ContextMenusLedger.MenuItems.Add(menuItemAdd);

                //**Edit Ledger**//
                MenuItem menuItemEdit = new MenuItem(MessageKeys.MsgEditLedger);
                menuItemEdit.Click -= new EventHandler(menuItemEdit_Click);
                menuItemEdit.Click += new EventHandler(menuItemEdit_Click);
                menuItemEdit.Enabled = EditButton.Enabled;
                ContextMenusLedger.MenuItems.Add(menuItemEdit);

                //**Delete Ledger**//
                MenuItem menuItemDelete = new MenuItem(MessageKeys.MsgDeleteLedger);
                menuItemDelete.Click -= new EventHandler(menuItemDelete_Click);
                menuItemDelete.Click += new EventHandler(menuItemDelete_Click);
                menuItemDelete.Enabled = DeleteButton.Enabled;
                ContextMenusLedger.MenuItems.Add(menuItemDelete);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Context Menu Events
        void menuItemRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                NewClick();
            }
            catch (Exception)
            {
                throw;
            }
        }
        void menuItemDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteClick(e);
            }
            catch (Exception)
            {
                throw;
            }
        }
        void menuItemAddGroup_Click(object sender, EventArgs e)
        {
            try
            {
                TreeNode currNode = (TreeNode)((MenuItem)sender).Tag;
                NewClick();
                tacAccount.SelectedTab = tabAccountGroup;
                AccountGroup accGroup = (AccountGroup)currNode.Tag;
                if (accGroup != null)
                    cmbParentGroup1.SelectedValue = accGroup.id;
                else
                    cmbParentGroup1.SelectedValue = null;
                txtGroupCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        void menuItemAddLedger_Click(object sender, EventArgs e)
        {
            try
            {
                TreeNode currNode = (TreeNode)((MenuItem)sender).Tag;
                NewClick();
                tacAccount.SelectedTab = tabAccountLedger;
                if (currNode.ForeColor == Color.Red)
                {
                    AccountGroup accGroup = (AccountGroup)currNode.Tag;
                    if (accGroup != null)
                        cmbParentGroup2.SelectedValue = accGroup.id;
                }
                else
                {
                    AccountLedger accLedger = (AccountLedger)currNode.Tag;
                    if (accLedger != null)
                        cmbParentGroup2.SelectedValue = accLedger.FK_AccountGroupID;
                }
                txtLedCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        void menuItemEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.EditClick(e);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Control Events
		private void chkTaxableAccount_CheckedChanged(object sender, EventArgs e)
		{
			chkTaxAccount.Checked = chkTaxableAccount.Checked ? false : chkTaxAccount.Checked;
			txtTaxRate.Enabled = chkTaxableAccount.Checked;
            lblTaxRate.Enabled = chkTaxableAccount.Checked;
		}
		private void chkTaxAccount_CheckedChanged(object sender, EventArgs e)
		{
			chkTaxableAccount.Checked = chkTaxAccount.Checked ? false : chkTaxableAccount.Checked;
		}
        private void trvMenue_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (IsPlusMinusClicked(trvMenue, e.Location)) { return; }

            if (e.Button == MouseButtons.Right)
            {
                RightclickedNode = e.Node;
                if (e.Node.ForeColor == Color.Red)
                {
                    CreateContextMenuGroup(e.Node);
                    ContextMenusGroup.Show(trvMenue, e.Location);
                }
                else
                {
                    CreateContextMenuledger(e.Node);
                    ContextMenusLedger.Show(trvMenue, e.Location);
                }
            }
            else
            {
                if (e.Node.Tag.ToString2() != string.Empty && e.Node.Tag != null)
                {
                    if (e.Node.ForeColor == Color.Blue)
                    {
                        //db = atContext.CreateContext();
                        SelectButtonAccountLedger();
                        //SaveButton.Enabled = false;
                        //EditButton.Enabled = true;
                        DisableAccLedger();
                        //ShowLedger((AccountLedger)e.Node.Tag);
                        ReLoadData(((AccountLedger)e.Node.Tag).id);
                    }
                    else
                    {
                        //db = atContext.CreateContext();
                        SelectButtonAccountGroup();
                        //SaveButton.Enabled = false;
                        //EditButton.Enabled = true;
                        DisableAccGroup();
                        //ShowAccountGroup((AccountGroup)e.Node.Tag);
                        ReLoadData(((AccountGroup)e.Node.Tag).id);
                    }
                    this.onPopulate();
                    this.AfterOnPopulate();
                }
            }
        }
        private void rbtActive1_KeyDown(object sender, KeyEventArgs e)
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
        private void rbtInactive1_KeyDown(object sender, KeyEventArgs e)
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
        private void rbtActive2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return && gbWACTaxSett.Visible == false)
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
        private void rbtInactive2_KeyDown(object sender, KeyEventArgs e)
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
        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCountry.SelectedValue != null)
                {
                    int iCurrencyID = cmbCountry.SelectedValue.ToString2().ToInt32();
                    CurrencyClass entCurrency = entCurrencys.Where(x => x.Id == iCurrencyID).SingleOrDefault();
                    Company company = db.Companies.Single();
                    int _sourcecurrencyId = company.FK_Currency.toInt32();
                    int _destinationCurrencyID = entCurrency.Id;
                    txtExRate.Value = aniHelper.getExchangeRate(_sourcecurrencyId, _destinationCurrencyID).ToDecimal();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCountry_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                SelectCompanyCurrencyExRate();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnAccountGroup_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonAccountGroup();
                txtGroupCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnAccountLedger_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonAccountLedger();
                txtLedCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbParentGroup1_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                if (isValidUnderGroup())
                    errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbParentGroup2_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                if (isValidUnderGroup() && isValidParentGroup())
                {
                    errProvider.Clear();
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
		private void txtTaxRate_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.Shift == false && e.KeyCode == Keys.Return)
			{
				e.Handled = true;
				SaveClick();
			}
		}
		private void chkTaxableAccount_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.Shift == false && e.KeyCode == Keys.Return && txtTaxRate.Enabled == false)
			{
				e.Handled = true;
				SaveClick();
			}
		}
        #endregion
    }
}
