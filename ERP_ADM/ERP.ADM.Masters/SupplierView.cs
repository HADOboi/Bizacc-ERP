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
using System.Text.RegularExpressions;
namespace atACC.ADM.Masters
{
    public partial class SupplierView : SearchFormBase2
    {
        #region Constructor
        public SupplierView()
        {
            InitializeComponent();
            iContextID = 37;
        }
        public SupplierView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 37;
        }
        #endregion

        #region Private Variables
        Supplier m_Supplier;
        List<Supplier> m_Suppliers;
        SupplierDTL m_SupplierDTL;
        AccountLedger Ledger;
        List<CurrencyClass> entCurrencys;
        MasterValue m_CustomerType;
        MultiRate m_MultiRate;
        ANIHelper aniHelper;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        string m_NumberFormat;
        List<BillWiseOpening> entBillwiseOpenings;
        List<BillWiseOpening> entBillWiseOpeningsOld;
        List<AccountGroup> m_ParentGroups;
		List<MasterValue> entStateCodes;
        List<Agent> entAgents;
        Agent entAgent;
        bool onLoad = true;
        #endregion

        #region Public Properties
        public Supplier CurrentSupplier { get; set; }
        #endregion

        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Supplier, 0, 0,txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateSuppliers()
        {
            try
            {
                m_Suppliers = db.Suppliers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.Name)
                    .ToList();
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
                entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { Id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).OrderBy(x=>x.CurrencyName).ToList();
                CmbCurrency.DisplayMember = "CurrencyName";
                CmbCurrency.ValueMember = "Id";
                CmbCurrency.DataSource = entCurrencys;
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
                CmbCountry.DataSource = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCreditorsGroup()
        {
            try
            {
                m_ParentGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Creditors);
                objLib.fnFillCombo(ref cmbParentGroup, m_ParentGroups, "GroupName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateTransactionDetails()
        {
            try
            {
                // **To Fill Opening Balance Type**
                CmbOpeningBalanceType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTDebitOrCredit).ToList();
                CmbOpeningBalanceType.DisplayMember = "Description";
                CmbOpeningBalanceType.ValueMember = "id";

                //**To Fill Customer Type**
                List<MasterValue> m_CustomerTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == 23).OrderBy(x => x.Name).ToList();
                m_CustomerType = new MasterValue();
                m_CustomerType.id = 0;
                m_CustomerType.Name = MessageKeys.MsgNone;
                m_CustomerTypes.Insert(0, m_CustomerType);
                objLib.fnFillCombo(ref CmbType, m_CustomerTypes, "Name", "id");

                //**To Fill MultiRate**
                List<MultiRate> m_MultiRates = db.MultiRates.OrderBy(x => x.RateName).ToList();
                m_MultiRate = new MultiRate();
                m_MultiRate.id = 0;
                m_MultiRate.RateName = MessageKeys.MsgNone;
                m_MultiRates.Insert(0, m_MultiRate);
                objLib.fnFillCombo(ref CmbMultiRate, m_MultiRates, "RateName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAgent()
        {
            try
            {
                entAgents = db.Agents.ToList();
                entAgent = new Agent();
                entAgent.id = 0;
                entAgent.Name = MessageKeys.MsgNone;
                entAgents.Insert(0, entAgent);
                objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupplierGroupAndAgent()
        {
            try
            {
                var SupplierGropAndAgent = db.SupplierDTLs.ToList();
                CmbSupplierGroup.DataSource = SupplierGropAndAgent
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).Where(x => x.SupplierGroup != "").OrderBy(x => x.SupplierGroup).ToList();
                CmbSupplierGroup.DisplayMember = "SupplierGroup";
                CmbSupplierGroup.ValueMember = "id";
                CmbSupplierGroup.SelectedIndex = -1;

                cmbRefAgentName.DataSource = SupplierGropAndAgent
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .GroupBy(x => x.AgentName).Select(y => y.FirstOrDefault()).Where(x => x.AgentName != "").OrderBy(x => x.AgentName).ToList();
                cmbRefAgentName.DisplayMember = "AgentName";
                cmbRefAgentName.ValueMember = "id";
                cmbRefAgentName.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void PopulateStateCodes()
		{
			if(GlobalFunctions.iCompanyCountryID == (int) ENMVCountryList.India)
			{
				entStateCodes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesIndia)
					.OrderBy(x => x.Name).ToList();
			}
			else if(GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.UnitedArabEmirates)
			{
				entStateCodes =(db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesUAE)).OrderBy(x => x.Name).ToList();
			}
			else
			{
				entStateCodes = new List<MasterValue>();
				cmbStateCode.Visible = false;
				lblStateCode.Visible = false;
			}
			objLib.fnFillCombo(ref cmbStateCode, entStateCodes.OrderBy(x => x.Name).ToList(), "Name", "id");
		}
        private void VisibleMultiCurrencyBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
                {
                    CmbCurrency.Visible = false;
                    txtExRate.Visible = false;
                    lblCurrency.Visible = false;
                    lblExRate.Visible = false;
                    lblMandatory5.Visible = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableMultiRateBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.MultiRate))
                {
                    CmbMultiRate.Enabled = false;
                    lblMultiRate.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableOpeningBalanceBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.OpeningBalanceinAccountCreation))
                {
                    lblOpeningBalance.Enabled = false;
                    txtOpeningBalance.Enabled = false;
                    CmbOpeningBalanceType.Enabled = false;
                    dtOBDate.Enabled = false;
                    btnBillWise.Enabled = false;

                }
                else
                {
                    btnBillWise.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableAgentBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.blnShowAgentInPurchaseInvoice)
                {
                    lblAgent.Enabled = cmbAgent.Enabled = false;
                }
                else
                {
                    lblAgent.Enabled = cmbAgent.Enabled = true;
                }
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
                if (CmbCurrency.SelectedValue.ToString2().ToInt32() == GlobalFunctions.CompanyCurrencyID)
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
        private void ChangeTaxNumberCaption()
        {
            try
            {
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        lblTax1Number.Text = ": " + MessageKeys.MsgGSTNumber;
                    }
                    else
                    {
                        lblTax1Number.Text = MessageKeys.MsgGSTNumber + " :";
                    }
                }
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        lblTax2Number.Text = ": " + MessageKeys.MsgVATNumber;
                    }
                    else
                    {
                        lblTax2Number.Text = MessageKeys.MsgVATNumber + " :";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonContactDetails()
        {
            try
            {
                tabSupplierView.SelectedTab = tabContactDetails;
                btnContactDetails.BackColor = Color.White;
                btnContactDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnTransactionDetails.BackColor = btnOtherDetails.BackColor = Color.Transparent;
                btnTransactionDetails.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnContactDetails.Top;
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void SelectButtonTransactionDetails()
        {
            try
            {
                tabSupplierView.SelectedTab = tabTransactionDetails;
                btnTransactionDetails.BackColor = Color.White;
                btnTransactionDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor =  btnOtherDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnTransactionDetails.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonOtherDetails()
        {
            try
            {
                tabSupplierView.SelectedTab = tabOtherDetails;
                btnOtherDetails.BackColor = Color.White;
                btnOtherDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnTransactionDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnTransactionDetails.ForeColor = Color.White;
                btnSelected.Top = btnOtherDetails.Top;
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterPartyName);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtInactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtContPerson, MessageKeys.MsgEnterContactPerson);
                tooltip.SetToolTip(txtAdd1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtAdd2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtAdd3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPostalCode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(txtLicenseNo, MessageKeys.MsgEnterLicenseNumber);
                tooltip.SetToolTip(txtOpeningBalance, MessageKeys.MsgEnter + " " + MessageKeys.MsgOpeningBalance);
                tooltip.SetToolTip(CmbOpeningBalanceType, MessageKeys.MsgChooseTransactionType);
                tooltip.SetToolTip(dtOBDate, MessageKeys.MsgChooseOpeningBalanceDate);
                tooltip.SetToolTip(btnBillWise, MessageKeys.MsgBillwiseOpeningBalanceWithShortcut);
                tooltip.SetToolTip(CmbType, MessageKeys.MsgChoose + " " + MessageKeys.MsgType);
                tooltip.SetToolTip(CmbMultiRate, MessageKeys.MsgChooseMultiRate);
                tooltip.SetToolTip(txtCreditLimit, MessageKeys.MsgEnter + " " + MessageKeys.MsgCreditLimit);
                tooltip.SetToolTip(txtDayLimit, MessageKeys.MsgEnter + " " + MessageKeys.MsgDayLimit);
                tooltip.SetToolTip(txtDueDays, MessageKeys.MsgEnter + " " + MessageKeys.MsgDueDays);
                tooltip.SetToolTip(txtMinBalance, MessageKeys.MsgEnter + " " + MessageKeys.MsgMinimumBalance);
                tooltip.SetToolTip(txtDiscPerc, MessageKeys.MsgEnter + " " + MessageKeys.MsgDiscountPerc);
                tooltip.SetToolTip(txtTax1, MessageKeys.MsgEnterTax1Number);
                tooltip.SetToolTip(txtTax2, MessageKeys.MsgEnterTax2Number);
                tooltip.SetToolTip(txtTax3, MessageKeys.MsgEnterTax3Number);
                tooltip.SetToolTip(txtBankName, MessageKeys.MsgEnterBankName);
                tooltip.SetToolTip(txtBankAccountName, MessageKeys.MsgEnter + " " + MessageKeys.MsgBankAccount + " " + MessageKeys.MsgName);
                tooltip.SetToolTip(txtAccountNo, MessageKeys.MsgEnterAccountNumber);
                if (GlobalFunctions.CompanyCurrencyID == 62817) //For India Only
                {
                    tooltip.SetToolTip(txtSWIFTCode, MessageKeys.MsgEnterIFSCCode);
                }
                else
                {
                    tooltip.SetToolTip(txtSWIFTCode, MessageKeys.MsgEnterSWIFTCode);
                }
                tooltip.SetToolTip(txtUserField1, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField1);
                tooltip.SetToolTip(txtUserField2, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField2);
                tooltip.SetToolTip(txtUserField3, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField3);
                tooltip.SetToolTip(txtUserField4, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField4);
                tooltip.SetToolTip(cmbAgent, MessageKeys.MsgChoose + " " + MessageKeys.MsgAgentName);
                tooltip.SetToolTip(cmbRefAgentName, MessageKeys.MsgEnter + " " + MessageKeys.MsgAgentName);
                tooltip.SetToolTip(CmbSupplierGroup, MessageKeys.MsgEnter + " " + MessageKeys.MsgSupplierGroup + " " + MessageKeys.MsgName);
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtExRate.Format = m_NumberFormat;
                txtOpeningBalance.Format = m_NumberFormat;
                txtCreditLimit.Format = m_NumberFormat;
                txtDayLimit.Format = m_NumberFormat;
                txtDueDays.Format = m_NumberFormat;
                txtMinBalance.Format = m_NumberFormat;
                txtDiscPerc.Format = m_NumberFormat;

                lblAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
                txtName2.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Supplier sup = db.Suppliers.Where(x => x.Code == txtCode.Text.Trim())
                          .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                          .SingleOrDefault();
                    if (sup != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(sup.id);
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
        private void btnContactDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonContactDetails();
                txtContPerson.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnTransactionDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonTransactionDetails();
                txtOpeningBalance.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnOtherDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonOtherDetails();
                txtBankName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnBillWise_Click(object sender, EventArgs e)
        {
            try
            {
                string sPartyName = txtName.Text;
                BillwiseOpeningView open = new BillwiseOpeningView(entBillwiseOpenings, sPartyName);
                if (open.ShowDialog() == DialogResult.OK)
                {
                    txtOpeningBalance.Value = open.dcmTotalBalance;
                    CmbOpeningBalanceType.SelectedValue = (open.strDebitCredit == MessageKeys.MsgCredit
                                                           ? (int)ENMVMTDebitOrCredit.Credit
                                                           : (int)ENMVMTDebitOrCredit.Debit);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                SelectButtonContactDetails();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtInactive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                SelectButtonContactDetails();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLicenseNo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    SelectButtonTransactionDetails();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void txtOpeningBalance_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (txtOpeningBalance.Enabled == true && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    e.Handled = true;
                    txtLicenseNo.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (txtOpeningBalance.Enabled == false && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    e.Handled = true;
                    txtLicenseNo.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtTax3_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return && !cmbStateCode.Visible)
                {
                    SelectButtonOtherDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStateCode_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    SelectButtonOtherDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtBankName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter && cmbStateCode.Visible)
                {
                    SelectButtonTransactionDetails();
                    e.Handled = true;
                    cmbStateCode.Focus();
                }
                else if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonTransactionDetails();
                    e.Handled = true;
                    txtTax3.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSupplierGroup_KeyDown(object sender, KeyEventArgs e)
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
        private void CmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (CmbCurrency.SelectedValue != null)
                {
                    int iCurrencyID = CmbCurrency.SelectedValue.ToString2().ToInt32();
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
        private void CmbCurrency_SelectedValueChanged(object sender, EventArgs e)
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
        #endregion

        #region Shortcut
        private void SupplierView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (tabSupplierView.SelectedTab == tabTransactionDetails && e.Alt && e.KeyCode == Keys.B)
                {
                    btnBillWise_Click(null, null);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region AccountPosting
        //**For OpeningBalance**//
        private void PostVoucher()
        {
            try
            {
                VoucherHDR entVoucherHdr;
                bool blnNewRecord;
                if (m_Supplier.FK_VoucherHDRID != null && m_Supplier.FK_VoucherHDRID != 0)
                {
                        aniHelper.DeleteVoucher(m_Supplier.FK_VoucherHDRID, ref db);
                }
                entVoucherHdr = new VoucherHDR();
                blnNewRecord = true;
                if (txtOpeningBalance.Value == 0)
                {
                    return;
                }
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtOBDate.Value
                    , CmbCurrency.SelectedValue.ToString().ToInt32(), txtOpeningBalance.Value, txtCode.Text, "OBS");
                if (CmbOpeningBalanceType.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Debit)
                {
                    // Debit Supplier Opening Balance
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, m_Supplier.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + m_Supplier.Name, txtExRate.Text.ToInt32(), (txtOpeningBalance.Value * txtExRate.Value), txtOpeningBalance.Value,"","");
                }
                else if (CmbOpeningBalanceType.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit)
                {
                    // Credit Supplier Opening Balance
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, m_Supplier.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + m_Supplier.Name, txtExRate.Text.ToInt32(), (txtOpeningBalance.Value * txtExRate.Value) * (-1), txtOpeningBalance.Value * (-1),"","");
                }
                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, true,null);
                m_Supplier.FK_VoucherHDRID = entVoucherHdr.id;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameWork Events
        private void SupplierView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Supplier = new Supplier();
                Ledger = new AccountLedger();
                aniHelper = new ANIHelper();
                objLib = new CommonLibClasses();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                entBillwiseOpenings = new List<BillWiseOpening>();
                entBillWiseOpeningsOld = new List<BillWiseOpening>();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void SupplierView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                ShowToolTip();
                LoadSettings();
                PopulateSuppliers();
                PopulateCountry();
                PopulateSupplierGroupAndAgent();
                PopulateTransactionDetails();
				PopulateStateCodes();
                PopulateAgent();
                SelectButtonContactDetails();
                ChangeTaxNumberCaption();
                VisibleMultiCurrencyBasedOnSettings();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableAgentBasedOnSettings();
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbOpeningBalanceType.SelectedValue = (int)ENMVMTDebitOrCredit.Credit;
                PopulateCreditorsGroup();
                if (GlobalFunctions.CompanyCurrencyID==62817 ) //For India Only
                {
                    lblSWIFTCode.Text = MessageKeys.MsgIFSCCode;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void SupplierView_atNewClick(object source)
        {
            try
            {
                m_Supplier = new Supplier();
                db = atContext.CreateContext();
                entBillwiseOpenings = new List<BillWiseOpening>();
                entBillWiseOpeningsOld = new List<BillWiseOpening>();
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                onLoad = true;
                PopulateSuppliers();
                PopulateCountry();
                PopulateSupplierGroupAndAgent();
                PopulateTransactionDetails();
                PopulateCreditorsGroup();
                PopulateAgent();
                PopulateStateCodes();
                SelectButtonContactDetails();
                ChangeTaxNumberCaption();
                VisibleMultiCurrencyBasedOnSettings();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableAgentBasedOnSettings();
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbOpeningBalanceType.SelectedValue = (int)ENMVMTDebitOrCredit.Credit;
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool SupplierView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (CmbCurrency.Text.Trim() == "") { errProvider.SetError(CmbCurrency, MessageKeys.MsgChooseCurrency); CmbCurrency.Focus(); return false; }
                if (txtExRate.Text.Trim() == "") { errProvider.SetError(txtExRate, MessageKeys.MsgEnterExchangeRate); txtExRate.Focus(); return false; }
                if (cmbParentGroup.Text.Trim() == "") { errProvider.SetError(cmbParentGroup, MessageKeys.MsgAccountGroup + MessageKeys.MsgMustbeSelected); cmbParentGroup.Focus(); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPostalCode.Text))
                {
                    SelectButtonContactDetails();
                    errProvider.SetError(txtPostalCode, MessageKeys.MsgInvalidPincode.GetMsg());
                    txtPostalCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text))
                {
                    SelectButtonContactDetails();
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    txtMobile.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {
                    SelectButtonContactDetails();
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress.GetMsg());
                    txtEmail.Focus();
                    return false;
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
        private bool SupplierView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    Ledger = objHelper.CreateAccount(ref db, 37, txtCode.Text,txtAccount.Text, cmbParentGroup.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0,txtName2.Text); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                }
                if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    objHelper.UpdateAccount(ref db, 37, txtAccount.Text, cmbParentGroup.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0, Ledger,txtName2.Text); //**To Update the AccountCreateion**Using Common Solution from atACCCommon.sln**//
                }
                if (NewRecord)
                {
                    m_Supplier = new Supplier();
                    m_SupplierDTL = new SupplierDTL();
                }

                //** Main Details ** Table = TB_ADM_Supplier//
                m_Supplier.ContextID = iContextID;
                m_Supplier.LocationID = GlobalFunctions.LoginLocationID;
                m_Supplier.LoginUserID = GlobalFunctions.LoginUserID;
                m_Supplier.Code = txtCode.Text;
                m_Supplier.Name = txtName.Text;
                m_Supplier.SupplierName2 = txtName2.Text;
                m_Supplier.FK_Account = Ledger.id;
                m_Supplier.FK_CurrencyHDRID = CmbCurrency.SelectedValue.ToString().ToInt32();
                m_Supplier.FK_AccountGroupID = cmbParentGroup.SelectedValue.ToString().ToInt32();
                if (txtExRate.Text.ToDecimal() == 0)
                {
                    txtExRate.Text = "1";
                }
                else
                {
                    m_Supplier.ExRate = txtExRate.Text.ToDecimal();
                }
                m_Supplier.Status = rbtActive.Checked ? 1 : 0; 

                //** Contact Details ** Table = TB_ADM_SupplierDTL **//
                m_SupplierDTL.ContextID = iContextID;
                m_SupplierDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_SupplierDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_SupplierDTL.ContactPerson = txtContPerson.Text;
                m_SupplierDTL.Address1 = txtAdd1.Text;
                m_SupplierDTL.Address2 = txtAdd2.Text;
                m_SupplierDTL.Address3 = txtAdd3.Text;
                m_SupplierDTL.City = txtCity.Text;
                m_SupplierDTL.State = txtState.Text;
                m_SupplierDTL.Country = CmbCountry.Text;
                m_SupplierDTL.PostalCode = txtPostalCode.Text;
                m_SupplierDTL.TelephoneNumber = txtTelephone.Text;
                m_SupplierDTL.MobileNumber = txtMobile.Text;
                m_SupplierDTL.Email = txtEmail.Text;
                m_SupplierDTL.LicenseNo = txtLicenseNo.Text;
                m_SupplierDTL.FK_SupplierID = m_Supplier.id;
                m_SupplierDTL.OBDate = dtOBDate.Value;
                m_SupplierDTL.SupplierImage = atImageframe.ImageData;

                //** Transaction Details ** Table = TB_ADM_SupplierDTL **//
                if (txtOpeningBalance.Text != null)
                {
                    m_SupplierDTL.OpeningBalance = txtOpeningBalance.Text.ToDecimal();
                }
                if (CmbOpeningBalanceType.SelectedValue != null)
                {
                    m_SupplierDTL.FK_MVOBType = CmbOpeningBalanceType.SelectedValue.ToString2().ToInt32();
                }
                if (CmbType.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_SupplierDTL.FK_MVCustomerType = CmbType.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_SupplierDTL.FK_MVCustomerType = null;
                }
                if (CmbMultiRate.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_SupplierDTL.FK_Multirate = CmbMultiRate.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_SupplierDTL.FK_Multirate = null;
                }
                if (txtCreditLimit.Text != null)
                {
                    m_SupplierDTL.CreditLimit = txtCreditLimit.Text.ToDecimal();
                }
                if (txtDayLimit.Text != null)
                {
                    m_SupplierDTL.DayLimit = txtDayLimit.Text.ToDecimal();
                }
                if (txtDueDays.Text != null)
                {
                    m_SupplierDTL.DueDays = txtDueDays.Text.ToInt32();
                }
                if (txtMinBalance.Text != null)
                {
                    m_SupplierDTL.MinimumBalance = txtMinBalance.Text.ToDecimal();
                }
                if (txtDiscPerc.Text != null)
                {
                    m_SupplierDTL.DiscountPercentage = txtDiscPerc.Text.ToDecimal();
                }
                m_SupplierDTL.Tax1No = txtTax1.Text;
                m_SupplierDTL.Tax2No = txtTax2.Text;
                m_SupplierDTL.Tax3No = txtTax3.Text;
                m_SupplierDTL.FK_StateCode = cmbStateCode.SelectedValue == null ? null : (int?)cmbStateCode.SelectedValue.ToInt32();

                //** Other Details ** Table = TB_ADM_SupplierDTL**///
                m_SupplierDTL.BankName = txtBankName.Text;
                m_SupplierDTL.BankAccountName = txtBankAccountName.Text;
                m_SupplierDTL.BankAccountNo = txtAccountNo.Text;
                m_SupplierDTL.IFSCCode = txtSWIFTCode.Text;
                m_SupplierDTL.UserField1 = txtUserField1.Text;
                m_SupplierDTL.UserField2 = txtUserField2.Text;
                m_SupplierDTL.userField3 = txtUserField3.Text;
                m_SupplierDTL.userfield4 = txtUserField4.Text;
                if (cmbAgent.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_SupplierDTL.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else 
                {
                    m_SupplierDTL.FK_AgentID = null;
                }
                m_SupplierDTL.AgentName = cmbRefAgentName.Text;
                m_SupplierDTL.SupplierGroup = CmbSupplierGroup.Text;
                
                if (NewRecord)
                {
                    db.Suppliers.AddObject(m_Supplier);
                    db.SupplierDTLs.AddObject(m_SupplierDTL);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Supplier, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_SupplierDTL, EntityState.Modified);
                }
                #region Removing Deleted Grid Items
                var a1 = entBillWiseOpeningsOld.Select(x => new { id = x.id });
                var a2 = entBillwiseOpenings.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    BillWiseOpening delItem = entBillWiseOpeningsOld.Where(x => x.id == deletedItem.id).First();
                    db.BillWiseOpenings.DeleteObject(delItem);
                    entBillwiseOpenings.Remove(delItem);
                }
                #endregion
                #region Adding Or Updating DTLs
                foreach (BillWiseOpening _billwiseOpening in entBillwiseOpenings)
                {
                    if (_billwiseOpening.FK_TransactionTypeID != null)
                    {
                        _billwiseOpening.FK_AccountID = Ledger.id;
                        _billwiseOpening.FK_CurrencyHDRID = m_Supplier.FK_CurrencyHDRID;
                        _billwiseOpening.ExRate = m_Supplier.ExRate;
                        if (db.BillWiseOpenings.Where(x => x.id == _billwiseOpening.id).ToList().Count == 0)
                        {
                            db.BillWiseOpenings.AddObject(_billwiseOpening);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(_billwiseOpening, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                aniHelper.UpdateExchangeRate(db, iContextID, CmbCurrency.SelectedValue.ToString2().ToInt32(), txtExRate.Text.ToDecimal());
                PostVoucher();
                db.SaveChanges();
                CurrentSupplier = m_Supplier;
                if (FromOtherForm)
                {
                    this.DialogResult = DialogResult.OK;
                }
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains(" UC_SupplierCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return SupplierView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("IX_TB_ADM_Supplier_Name_Unique"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgSupplier + " (" + txtName.Text + ") "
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
        private bool SupplierView_atAfterSave(object source)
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
        private void SupplierView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vSupplier = m_Suppliers.Select(x => new { id = x.id, Code = x.Code, SupplierName = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vSupplier;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                m_Supplier = db.Suppliers.Where(x => x.id == id).SingleOrDefault();
                if (m_Supplier != null)
                {
                    btnBillWise.Enabled = false;
                    //**Main Details**//
                    txtCode.Text = m_Supplier.Code;
                    txtName.Text = m_Supplier.Name;
                    txtName2.Text = m_Supplier.SupplierName2;
                    Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_Supplier.FK_Account).FirstOrDefault();
                    if (Ledger != null)
                    {
                        txtAccount.Text = Ledger.LedgerName;
                    }
                    CmbCurrency.SelectedValue = m_Supplier.FK_CurrencyHDRID;
                    cmbParentGroup.SelectedValue = m_Supplier.FK_AccountGroupID??0;
                    rbtActive.Checked = m_Supplier.Status == 1 ? true : false;
                    rbtInactive.Checked = m_Supplier.Status == 1 ? false : true;
                    if (db.SupplierDTLs.Where(x => x.FK_SupplierID == m_Supplier.id).Any())
                    {
                        m_SupplierDTL = db.SupplierDTLs.Where(x => x.FK_SupplierID == m_Supplier.id).Single();

                        //**Contact Details Part**//
                        txtContPerson.Text = m_SupplierDTL.ContactPerson;
                        txtAdd1.Text = m_SupplierDTL.Address1;
                        txtAdd2.Text = m_SupplierDTL.Address2;
                        txtAdd3.Text = m_SupplierDTL.Address3;
                        txtCity.Text = m_SupplierDTL.City;
                        txtState.Text = m_SupplierDTL.State;
                        CmbCountry.Text = m_SupplierDTL.Country;
                        txtPostalCode.Text = m_SupplierDTL.PostalCode;
                        txtTelephone.Text = m_SupplierDTL.TelephoneNumber;
                        txtMobile.Text = m_SupplierDTL.MobileNumber;
                        txtEmail.Text = m_SupplierDTL.Email;
                        txtLicenseNo.Text = m_SupplierDTL.LicenseNo;

                        //**Transcation Details**//
                        txtOpeningBalance.Value = m_SupplierDTL.OpeningBalance.Value;
                        CmbOpeningBalanceType.SelectedValue = m_SupplierDTL.FK_MVOBType.ToString2().ToInt32();
                        CmbType.SelectedValue = m_SupplierDTL.FK_MVCustomerType.ToString2().ToInt32();
                        dtOBDate.Value = m_SupplierDTL.OBDate.ToDateTime();
                        CmbMultiRate.SelectedValue = m_SupplierDTL.FK_Multirate.ToString2().ToInt32();
                        txtCreditLimit.Value = m_SupplierDTL.CreditLimit.Value;
                        txtDayLimit.Value = m_SupplierDTL.DayLimit.Value;
                        txtDueDays.Value = m_SupplierDTL.DueDays.Value;
                        txtMinBalance.Value = m_SupplierDTL.MinimumBalance.Value;
                        txtDiscPerc.Value = m_SupplierDTL.DiscountPercentage.Value;
                        txtTax1.Text = m_SupplierDTL.Tax1No;
                        txtTax2.Text = m_SupplierDTL.Tax2No;
                        txtTax3.Text = m_SupplierDTL.Tax3No;
                        if (m_SupplierDTL.FK_StateCode == null)
                            cmbStateCode.SelectedIndex = -1;
                        else
                            cmbStateCode.SelectedValue = m_SupplierDTL.FK_StateCode;
                       

                        //**Other Details Part**//
                        txtBankName.Text = m_SupplierDTL.BankName;
                        txtBankAccountName.Text = m_SupplierDTL.BankAccountName;
                        txtAccountNo.Text = m_SupplierDTL.BankAccountNo;
                        txtSWIFTCode.Text = m_SupplierDTL.IFSCCode;
                        txtUserField1.Text = m_SupplierDTL.UserField1;
                        txtUserField2.Text = m_SupplierDTL.UserField2;
                        txtUserField3.Text = m_SupplierDTL.userField3;
                        txtUserField4.Text = m_SupplierDTL.userfield4;
                        if (m_SupplierDTL.FK_AgentID != null)
                        {
                            cmbAgent.SelectedValue = m_SupplierDTL.FK_AgentID.ToString2().ToInt32();
                        }
                        CmbSupplierGroup.Text = m_SupplierDTL.SupplierGroup;
                        cmbRefAgentName.Text = m_SupplierDTL.AgentName;
                        atImageframe.ImageData = m_SupplierDTL.SupplierImage;
                    }
                    entBillwiseOpenings = db.BillWiseOpenings.Where(X => X.FK_AccountID == Ledger.id).ToList();
                    entBillWiseOpeningsOld = new List<BillWiseOpening>(entBillwiseOpenings);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool SupplierView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vSupplier = new { id = 0, Code = "", SupplierName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vSupplier).id);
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
        private bool SupplierView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SupplierView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                SelectCompanyCurrencyExRate();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableAgentBasedOnSettings();
                txtCode.Focus();
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool SupplierView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (BillWiseOpening _opening in entBillwiseOpenings)
                {
                    db.DeleteObject(_opening);
                }
                if (Ledger != null) { db.DeleteObject(Ledger); }                   //**Delete First Ledger from AccountLedger**
                if (m_SupplierDTL != null) { db.DeleteObject(m_SupplierDTL); }     //**Delete PartyDetails from Table ConatctDTL**
                if (m_Supplier.FK_VoucherHDRID != null)
                {
                    aniHelper.DeleteVoucher(m_Supplier.FK_VoucherHDRID, ref db);
                }
                db.DeleteObject(m_Supplier);                                       //**Delete Party from Table Party**
                db.SaveChanges();
                PopulateSuppliers();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void SupplierView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion
    }
}
