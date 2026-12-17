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
using System.Data.Objects;
using System.Diagnostics;
namespace atACC.ADM.Masters
{
    public partial class PartyView : SearchFormBase2
    {
        #region Constructor
        public PartyView()
        {
            InitializeComponent();
            iContextID = 40;
        }
        public PartyView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 40;
        }
        #endregion

        #region Private Variable
        Party m_Party;
        List<Party> m_Parties;
        PartyDTL m_PartyDTL;
        AccountLedger Ledger;
        MasterValue m_CustomerType;
        MultiRate m_MultiRate;
        Employee m_Salesman;
        CurrencyHDR m_ShippingCountry;
        List<CurrencyClass> entCurrencys;
        ANIHelper aniHelper;
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<BillWiseOpening> entBillwiseOpenings;
        List<BillWiseOpening> entBillWiseOpeningsOld;
        private List<PartyDocumentDTL> entPartyDocumentDtls;
        private List<PartyDocumentDTL> entPartyDocumentDtlsOld;
        private PartyDocumentDTL entPartyDocumentDTL;
        ToolTip tooltip;
        string m_NumberFormat;
        List<AccountGroup> m_ParentGroups;
		List<MasterValue> entStateCodes;
        List<Agent> entAgents;
        Agent entAgent;
        bool onLoad = true;
        #endregion

        #region Public Properties
        public Party CurrentParty { get; set; }
        #endregion
       
        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0,txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateParties()
        {
            try
            {
                m_Parties = db.Parties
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
                entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { Id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).OrderBy(x => x.CurrencyName).ToList();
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
        public void PopulateDebtorsGroup()
        {
            try
            {
                m_ParentGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Debtors);
                objLib.fnFillCombo(ref cmbParentGroup, m_ParentGroups, "GroupName", "id");
            }
            catch (Exception)
            {                
                throw;
            }
        }
        private void PopulateShippingCountry()
        {
            try
            {
                List<CurrencyHDR> m_ShippingCountrys = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                m_ShippingCountry = new CurrencyHDR();
                m_ShippingCountry.id = 0;
                m_ShippingCountry.Description = MessageKeys.MsgNone;
                m_ShippingCountrys.Insert(0, m_ShippingCountry);
                objLib.fnFillCombo(ref cmbShippingCountry, m_ShippingCountrys, "Description", "id");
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
                CmbOpeningBalanceType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == 22).ToList();
                CmbOpeningBalanceType.DisplayMember = "Description";
                CmbOpeningBalanceType.ValueMember = "id";

                //**To Fill Customer Type**
                List<MasterValue> m_CustomerTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == 23).OrderBy(x=>x.Name).ToList();
                m_CustomerType = new MasterValue();
                m_CustomerType.id = 0;
                m_CustomerType.Name = MessageKeys.MsgNone;
                m_CustomerTypes.Insert(0,m_CustomerType);
                objLib.fnFillCombo(ref CmbType, m_CustomerTypes, "Name", "id");

                //**To Fill MultiRate**
                List<MultiRate> m_MultiRates = db.MultiRates.OrderBy(x=>x.RateName).ToList();
                m_MultiRate = new MultiRate();
                m_MultiRate.id = 0;
                m_MultiRate.RateName = MessageKeys.MsgNone;
                m_MultiRates.Insert(0, m_MultiRate);
                objLib.fnFillCombo(ref CmbMultiRate, m_MultiRates, "RateName", "id");
                
                //**To Fill Salesman**
                List<Employee> m_Salesmanes = db.Employees.Where(x => x.Status == 1 && x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x=>x.Name).ToList();
                m_Salesman = new Employee();
                m_Salesman.id = 0;
                m_Salesman.Name = MessageKeys.MsgNone;
                m_Salesmanes.Insert(0, m_Salesman);
                objLib.fnFillCombo(ref CmbSalesMan, m_Salesmanes, "Name", "id");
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
        private void PopulatePartyGroup()
        {
            try
            {
                var PartyGroup = db.PartyDTLs.ToList();
                CmbPartyGroup.DataSource = PartyGroup
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .GroupBy(x => x.PartyGroup).Select(y => y.FirstOrDefault()).Where(x => x.PartyGroup != "").OrderBy(x => x.PartyGroup).ToList();

                CmbPartyGroup.DisplayMember = "PartyGroup";
                CmbPartyGroup.ValueMember = "id";
                CmbPartyGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {

                throw;
            }
        }
		private void PopulateStateCodes()
		{
			if(GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
			{
				entStateCodes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesIndia)
					.OrderBy(x => x.Name).ToList();
			}
			else if(GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.UnitedArabEmirates)
			{
				entStateCodes = (db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesUAE)).OrderBy(x => x.Name).ToList();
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
        private  void VisibleCommBasedOnSettings()
        {
            lblCommAmt.Visible = txtCommission.Visible = GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice;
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
        private void EnableSalesmanBasedOnSettings()
        {
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.SalesBySalesMan))
            {
                lblSalesman.Enabled = false;
                CmbSalesMan.Enabled = false;
            }
        }
        private void EnableAgentBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.blnShowAgentInSales)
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
                        lblTax1No.Text = ": " + MessageKeys.MsgGSTNumber;
                    }
                    else
                    {
                        lblTax1No.Text = MessageKeys.MsgGSTNumber + " :";
                    }
                }
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        lblTax2No.Text = ": " + MessageKeys.MsgVATNumber;
                    }
                    else
                    {
                        lblTax2No.Text = MessageKeys.MsgVATNumber + " :";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButton(Button btn)
        {
            foreach (Control item in pnlOptionalBar.Controls)
            {
                if(item is Button)
                {
                    if(item.Name == btn.Name)
                    {
                        item.BackColor = Color.White;
                        item.ForeColor = Color.FromArgb(61, 77, 125);
                    }
                    else
                    {
                        item.BackColor = Color.Transparent;
                        item.ForeColor = Color.White;
                    }
                }
            }
            btnSelected.Top = btn.Top;
        }
        private void SelectButtonContactDetails()
        {
            try
            {
                tabParty.SelectedTab = tabContactDetails;
                SelectButton(btnContactDetails);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonShippingDetails()
        {
            try
            {
                tabParty.SelectedTab = tabShippingDetails;
                SelectButton(btnShippingDetails);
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
                tabParty.SelectedTab = tabTransactionDetails;
                SelectButton(btnTransactionDetails);                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonMeasurements()
        {
            try
            {
                tabParty.SelectedTab = tabMeasurements;
                SelectButton(btnMeasurements);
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
                tabParty.SelectedTab = tabOtherDetails;
                SelectButton(btnOtherDetails);                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonDocument()
        {
            try
            {
                tabParty.SelectedTab = tabDocuments;
                SelectButton(btnDocuments);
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
                tooltip.SetToolTip(txtContactPerson, MessageKeys.MsgEnterContactPerson);
                tooltip.SetToolTip(txtAdd1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtAdd2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtAdd3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPostalcode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(txtShippingContactPerson, MessageKeys.MsgEnter + " " + MessageKeys.MsgShippingContactPerson);
                tooltip.SetToolTip(txtShippingAddress1, MessageKeys.MsgEnterShippingAddress1);
                tooltip.SetToolTip(txtShippingAddress2, MessageKeys.MsgEnterShippingAddress2);
                tooltip.SetToolTip(txtShippingAddress3, MessageKeys.MsgEnterShippingAddress3);
                tooltip.SetToolTip(txtShippingPhoneNumber, MessageKeys.MsgEnter + " " + MessageKeys.MsgPhoneNumber);
                tooltip.SetToolTip(cmbShippingCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtShippingRemarks, MessageKeys.MsgEnterRemarks);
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
                tooltip.SetToolTip(CmbSalesMan, MessageKeys.MsgChoose + " " + MessageKeys.MsgSalesman);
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
                tooltip.SetToolTip(CmbPartyGroup, MessageKeys.MsgEnter + " " + MessageKeys.MsgPartyGroup + " " + MessageKeys.MsgName);
                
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
                txtCommission.Format = m_NumberFormat;
                lblAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
                txtName2.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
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
                    Party party = db.Parties.Where(x => x.Code == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (party != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(party.id);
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
                txtContactPerson.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnShippingDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonShippingDetails();
                txtShippingContactPerson.Focus();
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
        private void btnMeasurements_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonMeasurements();
                txtLength.Focus();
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
            catch (Exception ex)
            {
                atMessageBox.Show(ex);
                ExceptionManager.Publish(ex);
            }
        }
        private void rbtActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                }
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
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                }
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
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonShippingDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtShippingContactPerson_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    e.Handled = true;
                    txtEmail.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtShippingRemarks_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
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
                    SelectButtonShippingDetails();
                    e.Handled = true;
                    txtShippingRemarks.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbCustomerType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (txtOpeningBalance.Enabled == false && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonShippingDetails();
                    e.Handled = true;
                    txtShippingRemarks.Focus();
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
                if (e.Shift == false && e.KeyCode == Keys.Enter && !cmbStateCode.Visible)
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
                if (e.Shift == false && e.KeyCode == Keys.Enter)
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
        private void CmbPartyGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    if (GlobalFunctions.blnTailoringMeasurementsInParty)
                    {
                        tabParty.SelectedTab = tabMeasurements;
                        txtLength.Focus();
                    }
                    else
                    {
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtKnee_KeyDown(object sender, KeyEventArgs e)
        {
            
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
        private void txtNote4_KeyDown(object sender, KeyEventArgs e)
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

        #region Shortcut
        private void PartyView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (tabParty.SelectedTab == tabTransactionDetails && e.Alt && e.KeyCode == Keys.B)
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

        #region Account Posting
        private void PostVoucher()
        {
            try
            {
                VoucherHDR entVoucherHdr;
                bool blnNewRecord;
                if (m_Party.FK_VoucherHDRID != null && m_Party.FK_VoucherHDRID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.FirstOrDefault(x => x.id == m_Party.FK_VoucherHDRID);
                    blnNewRecord = false;
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
                if (txtOpeningBalance.Value == 0)
                {
                    aniHelper.DeleteVoucher(m_Party.FK_VoucherHDRID, ref db);
                    return;
                }
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtOBDate.Value
                    , CmbCurrency.SelectedValue.ToString().ToInt32(), txtOpeningBalance.Value, txtCode.Text, "OBP");
                if (CmbOpeningBalanceType.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Debit)
                {
                    // Debit Party Opening Balance
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, m_Party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + m_Party.Name, txtExRate.Value, (txtOpeningBalance.Value * txtExRate.Value), txtOpeningBalance.Value,"","");
                }
                else
                {
                    // Credit Party Opening Balance
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, m_Party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + m_Party.Name, txtExRate.Value, (txtOpeningBalance.Value * txtExRate.Value) * (-1), txtOpeningBalance.Value * (-1),"","");
                }
                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, true,null);
                m_Party.FK_VoucherHDRID = entVoucherHdr.id;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void Party_View_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_Party = new Party();
                Ledger = new AccountLedger();
                aniHelper = new ANIHelper();
                PrintButton.Visible = false;
                entBillwiseOpenings = new List<BillWiseOpening>();
                entBillWiseOpeningsOld = new List<BillWiseOpening>();
                entPartyDocumentDtls = new List<PartyDocumentDTL>();
                entPartyDocumentDtlsOld = new List<PartyDocumentDTL>();
                MinimizeButton.Visible = false;
                MaximizeButton.Visible = false;
                ShareButton.Visible = false;

                if(!GlobalFunctions.blnTailoringMeasurementsInParty)
                {
                    btnMeasurements.Visible = false;
                    tabParty.TabPages.Remove(tabMeasurements);
                }
                if (GlobalFunctions.blnGenerateQRCodeWhilePrintingSalesInvoice)
                {
                    lblAddress1.Text = "Building No";
                    lblAddress2.Text = "Street Name";
                    lblState.Text = "District";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void Party_View_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                ShowToolTip();
                LoadSettings();
                PopulateParties();
                PopulatePartyGroup();
                PopulateCountry();
                PopulateShippingCountry();
                PopulateTransactionDetails();
				PopulateStateCodes();
                PopulateAgent();
                SelectButtonContactDetails();
                VisibleMultiCurrencyBasedOnSettings();
                VisibleCommBasedOnSettings();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableSalesmanBasedOnSettings();
                ChangeTaxNumberCaption();
                EnableAgentBasedOnSettings();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbOpeningBalanceType.SelectedValue = (int)ENMVMTDebitOrCredit.Debit;
                GetSeqNo();
                if (GlobalFunctions.CompanyCurrencyID == 62817) //For India Only
                {
                    lblSWIFTCode.Text = MessageKeys.MsgIFSCCode + " :";
                }
                PopulateDebtorsGroup();
                dtOBDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void Party_View_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_Party = new Party();
                entBillwiseOpenings = new List<BillWiseOpening>();
                entBillWiseOpeningsOld = new List<BillWiseOpening>();
                entPartyDocumentDtls = new List<PartyDocumentDTL>();
                entPartyDocumentDtlsOld = new List<PartyDocumentDTL>();
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                onLoad = true;
                PopulateParties();
                PopulatePartyGroup();
                PopulateCountry();
                PopulateShippingCountry();
                PopulateTransactionDetails();
                PopulateAgent();
                PopulateStateCodes();
                PopulateDebtorsGroup();
                SelectButtonContactDetails();
                VisibleMultiCurrencyBasedOnSettings();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableSalesmanBasedOnSettings();
                ChangeTaxNumberCaption();
                EnableAgentBasedOnSettings();
                FnBindDocGrid();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbOpeningBalanceType.SelectedValue = (int)ENMVMTDebitOrCredit.Debit;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool Party_View_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (CmbCurrency.Text.Trim() == "") { errProvider.SetError(CmbCurrency, MessageKeys.MsgChooseCurrency); CmbCurrency.Focus(); return false; }
                if (txtExRate.Text.Trim() == "") { errProvider.SetError(txtExRate, MessageKeys.MsgEnterExchangeRate); txtExRate.Focus(); return false; }
                if (cmbParentGroup.Text.Trim() == "") { errProvider.SetError(cmbParentGroup, MessageKeys.MsgAccountGroup + MessageKeys.MsgMustbeSelected); cmbParentGroup.Focus(); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPostalcode.Text))
                {
                    SelectButtonContactDetails();
                    errProvider.SetError(txtPostalcode, MessageKeys.MsgInvalidPincode.GetMsg());
                    txtPostalcode.Focus();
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
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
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
        private bool Party_View_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.ANI_Party, txtCode.Text, txtAccount.Text, cmbParentGroup.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0,txtName2.Text); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                }
                if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    objHelper.UpdateAccount(ref db, 40, txtAccount.Text, cmbParentGroup.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0, Ledger,txtName2.Text); //**To Update the AccountCreateion**Using Common Solution from atACCCommon.sln**//
                }
                if (NewRecord)
                {
                    m_Party = new Party();
                    m_PartyDTL = new PartyDTL();
                }
                //** Main Details ** Table = TB_ADM_Party//
                m_Party.ContextID = iContextID;
                m_Party.LocationID = GlobalFunctions.LoginLocationID;
                m_Party.LoginUserID = GlobalFunctions.LoginUserID;
                m_Party.Code = txtCode.Text;
                m_Party.Name = txtName.Text;
                m_Party.PartyName2 = txtName2.Text;
                m_Party.FK_Account = Ledger.id;
                m_Party.Status = rbtActive.Checked ? 1 : 0;
                m_Party.FK_CurrencyHDRID = CmbCurrency.SelectedValue.ToString().ToInt32();
                m_Party.FK_AccountGroupID = cmbParentGroup.SelectedValue.ToString().ToInt32();
                if (txtExRate.Text.ToDecimal() == 0)
                {
                    txtExRate.Text = "1";
                }
                else
                {
                    m_Party.ExRate = txtExRate.Text.ToDecimal();
                }

                //** Contact Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ContextID = iContextID;
                m_PartyDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_PartyDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_PartyDTL.ContactPerson = txtContactPerson.Text;
                m_PartyDTL.Address1 = txtAdd1.Text;
                m_PartyDTL.Address2 = txtAdd2.Text;
                m_PartyDTL.Address3 = txtAdd3.Text;
                m_PartyDTL.City = txtCity.Text;
                m_PartyDTL.State = txtState.Text;
                m_PartyDTL.Country = CmbCountry.Text;
                m_PartyDTL.PostalCode = txtPostalcode.Text;
                m_PartyDTL.TelephoneNumber = txtTelephone.Text;
                m_PartyDTL.MobileNumber = txtMobile.Text;
                m_PartyDTL.Email = txtEmail.Text;
                m_PartyDTL.PartyImage = atImageframe.ImageData;

                m_PartyDTL.ArabicAddress1 = txtAraAdd1.Text;
                m_PartyDTL.ArabicAddress2 = txtAraAdd2.Text;
                m_PartyDTL.ArabicAddress3 = txtAraAdd3.Text;
                m_PartyDTL.ArabicCity = txtAraCity.Text;
                m_PartyDTL.ArabicState = txtAraState.Text;
                m_PartyDTL.ArabicCountry = txtAraCountry.Text;
                m_PartyDTL.ArabicPostalCode = txtAraPostalcode.Text;
                m_PartyDTL.ArabicTelephoneNumber = txtAraTelephone.Text;
                m_PartyDTL.ArabicMobileNumber = txtAraMobile.Text;


                //** Shipping Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ShippingContactPerson = txtShippingContactPerson.Text;
                m_PartyDTL.ShippingAddress1 = txtShippingAddress1.Text;
                m_PartyDTL.ShippingAddress2 = txtShippingAddress2.Text;
                m_PartyDTL.ShippingAddress3 = txtShippingAddress3.Text;
                m_PartyDTL.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
                if (cmbShippingCountry.Text != MessageKeys.MsgNone)
                {
                    m_PartyDTL.ShippingCountry = cmbShippingCountry.Text;
                }
                else
                {
                    m_PartyDTL.ShippingCountry = null;
                }
                m_PartyDTL.ShippingRemarks = txtShippingRemarks.Text;

                //** Transaction Details ** Table = TB_ADM_PartyDTL**//
                if (txtOpeningBalance.Text != null)
                {
                    m_PartyDTL.OpeningBalance = txtOpeningBalance.Text.ToDecimal();
                }
                if (CmbOpeningBalanceType.SelectedValue != null)
                {
                    m_PartyDTL.FK_MVOBType = CmbOpeningBalanceType.SelectedValue.ToString2().ToInt32();
                }
                m_PartyDTL.OBDate = dtOBDate.Value;
                if (CmbType.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_PartyDTL.FK_MVCustomerType = CmbType.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_PartyDTL.FK_MVCustomerType = null;
                }
                if (CmbMultiRate.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_PartyDTL.FK_Multirate = CmbMultiRate.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_PartyDTL.FK_Multirate = null;
                }
                if (txtCreditLimit.Text != null)
                {
                    m_PartyDTL.CreditLimit = txtCreditLimit.Text.ToDecimal();
                }
                if (txtDayLimit.Text != null)
                {
                    m_PartyDTL.DayLimit = txtDayLimit.Text.ToDecimal();
                }
                if (txtDueDays.Text != null)
                {
                    m_PartyDTL.DueDays = txtDueDays.Text.ToInt32();
                }
                if (txtMinBalance.Text != null)
                {
                    m_PartyDTL.MinimumBalance = txtMinBalance.Text.ToDecimal();
                }
                if (txtDiscPerc.Text != null)
                {
                    m_PartyDTL.DiscountPercentage = txtDiscPerc.Text.ToDecimal();
                }
                m_PartyDTL.Commission = txtCommission.Text.ToDecimal();
                if (CmbSalesMan.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_PartyDTL.FK_EmployeeSalesRep = CmbSalesMan.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_PartyDTL.FK_EmployeeSalesRep = null;
                }
                m_PartyDTL.Tax1No = txtTax1.Text;
                m_PartyDTL.Tax2No = txtTax2.Text;
                m_PartyDTL.Tax3No = txtTax3.Text;
                m_PartyDTL.FK_StateCode = cmbStateCode.SelectedValue == null ? null : (int?)cmbStateCode.SelectedValue.ToInt32();

                //** Other Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.BankName = txtBankName.Text;
                m_PartyDTL.BankAccountName = txtBankAccountName.Text;
                m_PartyDTL.BankAccountNo = txtAccountNo.Text;
                m_PartyDTL.IFSCCode = txtSWIFTCode.Text;
                m_PartyDTL.UserField1 = txtUserField1.Text;
                m_PartyDTL.UserField2 = txtUserField2.Text;
                m_PartyDTL.userField3 = txtUserField3.Text;
                m_PartyDTL.userfield4 = txtUserField4.Text;
                if (cmbAgent.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_PartyDTL.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    m_PartyDTL.FK_AgentID = null;
                }
                m_PartyDTL.PartyGroup = CmbPartyGroup.Text;
                m_PartyDTL.FK_PartyID = m_Party.id;

                //Measurements
                m_PartyDTL.Length = txtLength.Text;
                m_PartyDTL.Shoulder = txtShoulder.Text;
                m_PartyDTL.Sleeve = txtSleeve.Text;
                m_PartyDTL.Body = txtBody.Text;
                m_PartyDTL.Stomach = txtStomach.Text;
                m_PartyDTL.Bottom = txtBottom.Text;
                m_PartyDTL.Chest = txtChest.Text;
                m_PartyDTL.Neck = txtNeck.Text;
                m_PartyDTL.SleeveBottom = txtSleeveBottom.Text;
                m_PartyDTL.Armour = txtArmour.Text;
                m_PartyDTL.Knee = txtKnee.Text;
                m_PartyDTL.Note1 = txtNote1.Text;
                m_PartyDTL.Note2 = txtNote2.Text;
                m_PartyDTL.Note3 = txtNote3.Text;
                m_PartyDTL.Note4 = txtNote4.Text;

                if (NewRecord)
                {
                    db.Parties.AddObject(m_Party);
                    db.PartyDTLs.AddObject(m_PartyDTL);
                }
                if (!NewRecord)
                {    
                    db.ObjectStateManager.ChangeObjectState(m_Party, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_PartyDTL, EntityState.Modified);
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
                        _billwiseOpening.FK_CurrencyHDRID = m_Party.FK_CurrencyHDRID;
                        _billwiseOpening.ExRate = m_Party.ExRate;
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

                #region Documents Details

                #region Removing Deleted Education Details
                var deletedDocItems = entPartyDocumentDtlsOld.Where(a => !entPartyDocumentDtls.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedDocItems)
                {
                    PartyDocumentDTL delItem = entPartyDocumentDtlsOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.PartyDocumentDTLs.DeleteObject(delItem);
                }
                #endregion

                foreach (PartyDocumentDTL documentDTL in bindDocuments.List)
                {
                    if (!string.IsNullOrEmpty(documentDTL.DocumentNo) && !string.IsNullOrEmpty(documentDTL.DocumentName) && documentDTL.IssueDate != null && documentDTL.ExpiryDate != null)
                    {
                        documentDTL.ContextID = iContextID;
                        documentDTL.LocationID = GlobalFunctions.LoginLocationID;
                        documentDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        documentDTL.FK_PartyID = m_Party.id;
                        if (!db.PartyDocumentDTLs.Any(x => x.id == documentDTL.id))
                        {
                            db.PartyDocumentDTLs.AddObject(documentDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(documentDTL, EntityState.Modified);
                        }
                    }
                }
                #endregion
                aniHelper.UpdateExchangeRate(db, iContextID, CmbCurrency.SelectedValue.ToString2().ToInt32(), txtExRate.Text.ToDecimal());
                PostVoucher();
                db.SaveChanges();
                CurrentParty = m_Party;
                if (GlobalFunctions.blnMobileIntegration)
                {
                    GlobalFunctions.AddToFireBase("CUSTOMERS", m_Party.FK_Account.ToString());
                }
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
                    if (updEx.InnerException.Message.Contains("IX_TB_ADMParty_CodeUnique"))
                    {
                        return Party_View_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("IX_TB_ADM_Party_NameUnique"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgParty + " (" + txtName.Text + ") "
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
                if(!NewRecord) NewClick();
                return false;
            }
        }
        private bool PartyView_atAfterSave(object source)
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
        private void Party_View_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vParty = m_Parties.Select(x => new { id = x.id, Code = x.Code, PartyName = x.Name }).OrderByDescending(x=>x.id); //**Specify the Fields for Searching Option**//
                e.SearchEntityList = vParty;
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
            try
            {
                db = atContext.CreateContext();
                m_Party = db.Parties.Where(x => x.id == ID).SingleOrDefault();
                if (m_Party != null)
                {
                    btnBillWise.Enabled = false;
                    //**Main Details**//
                    txtCode.Text = m_Party.Code;
                    txtName.Text = m_Party.Name;
                    txtName2.Text = m_Party.PartyName2;
                    Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_Party.FK_Account).First();
                    txtAccount.Text = Ledger.LedgerName;
                    CmbCurrency.SelectedValue = m_Party.FK_CurrencyHDRID;
                    cmbParentGroup.SelectedValue = m_Party.FK_AccountGroupID ?? 0;
                    rbtActive.Checked = m_Party.Status == 1 ? true : false;
                    rbtInactive.Checked = m_Party.Status == 1 ? false : true;
                    m_PartyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == m_Party.id).Single();

                    //**Contact Details Part**//
                    txtContactPerson.Text = m_PartyDTL.ContactPerson;
                    txtAdd1.Text = m_PartyDTL.Address1;
                    txtAdd2.Text = m_PartyDTL.Address2;
                    txtAdd3.Text = m_PartyDTL.Address3;
                    txtCity.Text = m_PartyDTL.City;
                    txtState.Text = m_PartyDTL.State;
                    CmbCountry.Text = m_PartyDTL.Country;
                    txtPostalcode.Text = m_PartyDTL.PostalCode;
                    txtTelephone.Text = m_PartyDTL.TelephoneNumber;
                    txtMobile.Text = m_PartyDTL.MobileNumber;
                    txtEmail.Text = m_PartyDTL.Email;

                    txtAraAdd1.Text = m_PartyDTL.ArabicAddress1;
                    txtAraAdd2.Text = m_PartyDTL.ArabicAddress2;
                    txtAraAdd3.Text = m_PartyDTL.ArabicAddress3;
                    txtAraCity.Text = m_PartyDTL.ArabicCity;
                    txtAraState.Text = m_PartyDTL.ArabicState;
                    txtAraCountry.Text = m_PartyDTL.ArabicCountry;
                    txtAraPostalcode.Text = m_PartyDTL.ArabicPostalCode;
                    txtAraTelephone.Text = m_PartyDTL.ArabicTelephoneNumber;
                    txtAraMobile.Text = m_PartyDTL.ArabicMobileNumber;

                    //**Shipping Details Part**//
                    txtShippingContactPerson.Text = m_PartyDTL.ShippingContactPerson;
                    txtShippingAddress1.Text = m_PartyDTL.ShippingAddress1;
                    txtShippingAddress2.Text = m_PartyDTL.ShippingAddress2;
                    txtShippingAddress3.Text = m_PartyDTL.ShippingAddress3;
                    txtShippingPhoneNumber.Text = m_PartyDTL.ShippingPhoneNumber.ToString();
                    cmbShippingCountry.Text = m_PartyDTL.ShippingCountry;
                    txtShippingRemarks.Text = m_PartyDTL.ShippingRemarks;

                    //**Transaction Details Part**//
                    txtOpeningBalance.Value = m_PartyDTL.OpeningBalance.Value;
                    CmbOpeningBalanceType.SelectedValue = m_PartyDTL.FK_MVOBType.ToString2().ToInt32();
                    dtOBDate.Value = m_PartyDTL.OBDate.Value;
                    CmbType.SelectedValue = m_PartyDTL.FK_MVCustomerType.ToString2().ToInt32();
                    CmbMultiRate.SelectedValue = m_PartyDTL.FK_Multirate.ToString2().ToInt32();
                    txtCreditLimit.Value = m_PartyDTL.CreditLimit.Value;
                    txtDayLimit.Value = m_PartyDTL.DayLimit.Value;
                    txtDueDays.Value = m_PartyDTL.DueDays.Value;
                    txtMinBalance.Value = m_PartyDTL.MinimumBalance.Value;
                    txtDiscPerc.Value = m_PartyDTL.DiscountPercentage.Value;
                    txtCommission.Value = m_PartyDTL.Commission ?? 0;
                    CmbSalesMan.SelectedValue = m_PartyDTL.FK_EmployeeSalesRep.ToString2().ToInt32();
                    txtTax1.Text = m_PartyDTL.Tax1No;
                    txtTax2.Text = m_PartyDTL.Tax2No;
                    txtTax3.Text = m_PartyDTL.Tax3No;
                    if (m_PartyDTL.FK_StateCode == null)
                        cmbStateCode.SelectedIndex = -1;
                    else
                        cmbStateCode.SelectedValue = m_PartyDTL.FK_StateCode;

                    //**Other Details Part**//
                    txtBankName.Text = m_PartyDTL.BankName;
                    txtBankAccountName.Text = m_PartyDTL.BankAccountName;
                    txtAccountNo.Text = m_PartyDTL.BankAccountNo;
                    txtSWIFTCode.Text = m_PartyDTL.IFSCCode;
                    txtUserField1.Text = m_PartyDTL.UserField1;
                    txtUserField2.Text = m_PartyDTL.UserField2;
                    txtUserField3.Text = m_PartyDTL.userField3;
                    txtUserField4.Text = m_PartyDTL.userfield4;
                    if (m_PartyDTL.FK_AgentID != null)
                    {
                        cmbAgent.SelectedValue = m_PartyDTL.FK_AgentID.ToString2().ToInt32();
                    }
                    CmbPartyGroup.Text = m_PartyDTL.PartyGroup;
                    atImageframe.ImageData = m_PartyDTL.PartyImage;
                    //Measurements
                    txtLength.Text = m_PartyDTL.Length;
                    txtShoulder.Text = m_PartyDTL.Shoulder;
                    txtSleeve.Text = m_PartyDTL.Sleeve;
                    txtBody.Text = m_PartyDTL.Body;
                    txtStomach.Text = m_PartyDTL.Stomach;
                    txtBottom.Text = m_PartyDTL.Bottom;
                    txtChest.Text = m_PartyDTL.Chest;
                    txtNeck.Text = m_PartyDTL.Neck;
                    txtSleeveBottom.Text = m_PartyDTL.SleeveBottom;
                    txtArmour.Text = m_PartyDTL.Armour;
                    txtKnee.Text = m_PartyDTL.Knee;
                    txtNote1.Text = m_PartyDTL.Note1;
                    txtNote2.Text = m_PartyDTL.Note2;
                    txtNote3.Text = m_PartyDTL.Note3;
                    txtNote4.Text = m_PartyDTL.Note4;

                    entBillwiseOpenings = db.BillWiseOpenings.Where(X => X.FK_AccountID == Ledger.id).ToList();
                    entBillWiseOpeningsOld = new List<BillWiseOpening>(entBillwiseOpenings);

                    entPartyDocumentDtls = db.PartyDocumentDTLs.Where(x => x.FK_PartyID == m_Party.id).ToList();
                    entPartyDocumentDtlsOld = new List<PartyDocumentDTL>(entPartyDocumentDtls);
                    FnBindDocGrid();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Party_View_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                //SelectCompanyCurrencyExRate();
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vParty = new { id = 0, Code = "", PartyName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vParty).id);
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
        private bool PartyView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void PartyView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                SelectCompanyCurrencyExRate();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableSalesmanBasedOnSettings();
                EnableAgentBasedOnSettings();
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool Party_View_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (BillWiseOpening _opening in entBillwiseOpenings)
                {
                    db.DeleteObject(_opening);
                }
                foreach (PartyDocumentDTL empDocDTL in entPartyDocumentDtls)
                {
                    db.DeleteObject(empDocDTL);
                }
                db.DeleteObject(Ledger);        //**Delete First Ledger from AccountLedger**
                db.DeleteObject(m_PartyDTL);    //**Delete PartyDetails from Table ConatctDTL**
                if (m_Party.FK_VoucherHDRID != null)
                {
                    aniHelper.DeleteVoucher(m_Party.FK_VoucherHDRID, ref db);
                }

                db.DeleteObject(m_Party);       //**Delete Party from Table Party**
                db.SaveChanges();
                PopulateParties();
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
        private void PartyView_atAfterDelete(object source)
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

        private void pnlTransactionDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDocuments_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonDocument();
                txtDocumentName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void txtDocRemarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtDocIssueDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtDocExpiryDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtDocDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDocAdd_Click(object sender, EventArgs e)
        {
            if (entPartyDocumentDtls == null)
            {
                entPartyDocumentDtls = new List<PartyDocumentDTL>();
            }
            if (txtDocumentNo.Text.Trim() == string.Empty) { errProvider.SetError(txtDocumentNo, MessageKeys.MsgDocumentNumberMustBeEntered); txtDocumentNo.Focus(); return; }
            if (txtDocumentName.Text.Trim() == string.Empty) { errProvider.SetError(txtDocumentName, MessageKeys.MsgDocumentNameMustBeEntered); txtDocumentName.Focus(); return; }
            if (dtDocIssueDate.Text.Trim() == string.Empty) { errProvider.SetError(dtDocIssueDate, MessageKeys.MsgDocumentIssueDateMustBeEntered); dtDocIssueDate.Focus(); return; }
            if (dtDocExpiryDate.Text.Trim() == string.Empty) { errProvider.SetError(dtDocExpiryDate, MessageKeys.MsgDocumentExpiryDateMustBeEntered); dtDocExpiryDate.Focus(); return; }

            bool blnNewDoc = false;
            if (entPartyDocumentDTL == null)
            {
                entPartyDocumentDTL = new PartyDocumentDTL();
                blnNewDoc = true;
            }
            entPartyDocumentDTL.DocumentNo = txtDocumentNo.Text;
            entPartyDocumentDTL.DocumentName = txtDocumentName.Text;
            entPartyDocumentDTL.Description = txtDocDescription.Text;
            entPartyDocumentDTL.IssueDate = dtDocIssueDate.Value.ToBegin();
            entPartyDocumentDTL.ExpiryDate = dtDocExpiryDate.Value.ToBegin();
            entPartyDocumentDTL.Remarks = txtDocRemarks.Text;
            entPartyDocumentDTL.Attachment = afDocAttach.ImageData;
            if (blnNewDoc)
            {
                entPartyDocumentDtls.Add(entPartyDocumentDTL);
            }
            FnBindDocGrid();
            FnClearDocuments();
        }
        private void FnClearDocuments()
        {
            try
            {
                txtDocumentNo.Text = string.Empty;
                txtDocumentName.Text = string.Empty;
                txtDocDescription.Text = string.Empty;
                dtDocIssueDate.Value = DateTime.Now; dtDocIssueDate.SetShortFormat();
                dtDocExpiryDate.Value = DateTime.Now; dtDocExpiryDate.SetShortFormat();
                txtDocRemarks.Text = string.Empty;
                afDocAttach.ImageData = null;
                entPartyDocumentDTL = null;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnBindDocGrid()
        {
            try
            {
                gvDocuments.AutoGenerateColumns = false;
                gvDocuments.DataSource = null;
                bindDocuments.DataSource = null;
                bindDocuments.DataSource = entPartyDocumentDtls;
                gvDocuments.DataSource = bindDocuments;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void gvDocuments_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (gvDocuments.SelectedRows.Count > 0)
            {
                entPartyDocumentDTL = (PartyDocumentDTL)gvDocuments.SelectedRows[0].DataBoundItem;
                if (entPartyDocumentDTL != null)
                {
                    txtDocumentName.Text = entPartyDocumentDTL.DocumentName;
                    txtDocumentNo.Text = entPartyDocumentDTL.DocumentNo;
                    txtDocDescription.Text = entPartyDocumentDTL.Description;
                    dtDocIssueDate.Value = entPartyDocumentDTL.IssueDate.Value;
                    dtDocExpiryDate.Value = entPartyDocumentDTL.ExpiryDate.Value;
                    txtDocRemarks.Text = entPartyDocumentDTL.Remarks;
                    afDocAttach.ImageData = entPartyDocumentDTL.Attachment;
                }
            }
        }
    }
}
