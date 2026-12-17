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
using atACC.CRM.ORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.Masters.Classes;
using atACC.CRM.Masters.Forms;

namespace atACC.CRM.Masters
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
        public PartyView(bool _blnFromOtherForm,int DealHDRID)
        {
            FromOtherForm = _blnFromOtherForm;
            iDealHDRID = DealHDRID;
            InitializeComponent();
            iContextID = 40;
        }
        #endregion

        #region Private Variable
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        ANIHelper3 aniHelper;
        Party entParty;
        List<Party> entParties;
        PartyDTL entPartyDTL;
        CRMPartyDTL entCRMPartyDTL;
        AccountLedger Ledger;
        Agent entAgent;
        List<Agent> entAgents;
        List<AccountGroup> entParentGroups;
        List<MasterValue> entStateCodes;
        CurrencyHDR entShippingCountry;
        List<CurrencyClass> entCurrencys;
        ToolTip tooltip;
        bool onLoad = true;
        string iNumberFormat;
        int iReLoadbCRMranch = 0;
        int iDealHDRID = 0;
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
        public void PopulateCountry()
        {
            try
            {
                entCurrencys = (List<CurrencyClass>)dbCRM.CurrencyHDRs.ToList().Select(x => new CurrencyClass { Id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).OrderBy(x => x.CurrencyName).ToList();
                CmbCurrency.DisplayMember = "CurrencyName";
                CmbCurrency.ValueMember = "Id";
                CmbCurrency.DataSource = entCurrencys;

                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
                CmbCountry.DataSource = dbCRM.CurrencyHDRs.OrderBy(x => x.Description).ToList();

                List<CurrencyHDR> entShippingCountrys = dbCRM.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                entShippingCountry = new CurrencyHDR();
                entShippingCountry.id = 0;
                entShippingCountry.Description = MessageKeys.MsgNone;
                entShippingCountrys.Insert(0, entShippingCountry);
                objLib.fnFillCombo(ref cmbShippingCountry, entShippingCountrys, "Description", "id");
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
                entParentGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Debtors);
                objLib.fnFillCombo(ref cmbParentGroup, entParentGroups, "GroupName", "id");
            }
            catch (Exception)
            {                
                throw;
            }
        }
        private void PopulateSalesType()
        {
            try
            {
                var entSalesTypes = aniHelper.GetMasterValues(dbCRM, ENMasterTypeT4.MTSalesType);
                var entSalesType = new MasterValue();
                entSalesType.id = 0;
                entSalesType.Description = MessageKeys.MsgAll;
                entSalesTypes.Insert(0, entSalesType);
                objLib.fnFillCombo(ref cmbSalesType, entSalesTypes, "Description", "id");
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
                CmbOpeningBalanceType.DataSource = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == 22).ToList();
                CmbOpeningBalanceType.DisplayMember = "Description";
                CmbOpeningBalanceType.ValueMember = "id";

                //**To Fill Customer Type**
                List<MasterValue> entCustomerTypes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == 23).OrderBy(x=>x.Name).ToList();
                MasterValue entCustomerType = new MasterValue();
                entCustomerType.id = 0;
                entCustomerType.Name = MessageKeys.MsgNone;
                entCustomerTypes.Insert(0, entCustomerType);
                objLib.fnFillCombo(ref CmbType, entCustomerTypes, "Name", "id");

                //**To Fill MultiRate**
                List<MultiRate> entMultiRates = dbCRM.MultiRates.OrderBy(x=>x.RateName).ToList();
                MultiRate entMultiRate = new MultiRate();
                entMultiRate.id = 0;
                entMultiRate.RateName = MessageKeys.MsgNone;
                entMultiRates.Insert(0, entMultiRate);
                objLib.fnFillCombo(ref CmbMultiRate, entMultiRates, "RateName", "id");
                
                //**To Fill Salesman**
                List<Employee> entSalesmanes = dbCRM.Employees.Where(x => x.Status == 1 && x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x=>x.Name).ToList();
                Employee entSalesman = new Employee();
                entSalesman.id = 0;
                entSalesman.Name = MessageKeys.MsgNone;
                entSalesmanes.Insert(0, entSalesman);
                objLib.fnFillCombo(ref CmbSalesMan, entSalesmanes, "Name", "id");

                //**To Fill StateCode**
                if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
                {
                    entStateCodes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesIndia)
                        .OrderBy(x => x.Name).ToList();
                }
                else if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.UnitedArabEmirates)
                {
                    entStateCodes = (dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesUAE)).OrderBy(x => x.Name).ToList();
                }
                else
                {
                    entStateCodes = new List<MasterValue>();
                    cmbStateCode.Visible = false;
                    lblStateCode.Visible = false;
                }
                objLib.fnFillCombo(ref cmbStateCode, entStateCodes.OrderBy(x => x.Name).ToList(), "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDealDetails()
        {
            try
            {
                List<CRMMasterValue> entLeadModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode).OrderBy(x => x.id).ToList();
                CRMMasterValue entLeadMode = new CRMMasterValue();
                entLeadMode.id = 0;
                entLeadMode.EnglishCaption = MessageKeys.MsgNone;
                entLeadMode.ArabicCaption = MessageKeys.MsgNone;
                entLeadModes.Add(entLeadMode);
                cmbDealMode.DataSource = entLeadModes.OrderBy(x => x.id).ToList();
                cmbDealMode.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbDealMode.ValueMember = "id";

                List<CRMMasterValue> entLeadSources = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource).OrderBy(x => x.id).ToList();
                CRMMasterValue entLeadSource = new CRMMasterValue();
                entLeadSource.id = 0;
                entLeadSource.EnglishCaption = MessageKeys.MsgNone;
                entLeadSource.ArabicCaption = MessageKeys.MsgNone;
                entLeadSources.Add(entLeadSource);
                cmbDealSource.DataSource = entLeadSources.OrderBy(x => x.id).ToList();
                cmbDealSource.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbDealSource.ValueMember = "id";

                List<CRMMasterValue> entIndustryTypes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.IndustryType).OrderBy(x => x.id).ToList();
                cmbIndustryType.DataSource = entIndustryTypes.OrderBy(x => x.id).ToList();
                cmbIndustryType.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbIndustryType.ValueMember = "id";

                List<CRMMasterValue> entCustomerTypes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.CustomerType).OrderBy(x => x.id).ToList();
                cmbCustomerType.DataSource = entCustomerTypes.OrderBy(x => x.id).ToList();
                cmbCustomerType.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbCustomerType.ValueMember = "id";

                List<CRMMasterValue> entIDTypes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.IDType).OrderBy(x => x.id).ToList();
                cmbIDType.DataSource = entIDTypes.OrderBy(x => x.id).ToList();
                cmbIDType.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbIDType.ValueMember = "id";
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
                entAgents = dbCRM.Agents.ToList();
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
                var PartyGroup = dbCRM.PartyDTLs.ToList();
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
                }
                else
                {
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableSalesTypeBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.blnShowSalesType)
                {
                    lblSalesType.Enabled = cmbSalesType.Enabled = false; 
                }
                else
                {
                    lblSalesType.Enabled = cmbSalesType.Enabled = true;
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
        private void SelectButtonContactDetails()
        {
            try
            {
                tabParty.SelectedTab = tabContactDetails;
                btnContactDetails.BackColor = Color.White;
                btnContactDetails.ForeColor = Color.FromArgb( 61, 77, 125 );
                btnShippingDetails.BackColor = btnTransactionDetails.BackColor = btnDealDetails.BackColor = btnDocument.BackColor= btnContactPerson.BackColor =  btnOtherDetails.BackColor = Color.Transparent;
                btnShippingDetails.ForeColor = btnTransactionDetails.ForeColor = btnDealDetails.ForeColor = btnDocument.ForeColor = btnContactPerson.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnContactDetails.Top;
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
                btnShippingDetails.BackColor = Color.White;
                btnShippingDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnTransactionDetails.BackColor = btnDealDetails.BackColor = btnDocument.BackColor = btnContactPerson.BackColor = btnOtherDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnTransactionDetails.ForeColor = btnDealDetails.ForeColor = btnDocument.ForeColor = btnContactPerson.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnShippingDetails.Top;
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
                btnTransactionDetails.BackColor = Color.White;
                btnTransactionDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnShippingDetails.BackColor = btnDealDetails.BackColor = btnDocument.BackColor = btnContactPerson.BackColor = btnOtherDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnShippingDetails.ForeColor = btnDealDetails.ForeColor = btnDocument.ForeColor = btnContactPerson.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnTransactionDetails.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonDealDetails()
        {
            try
            {
                tabParty.SelectedTab = tabDealDetails;
                btnDealDetails.BackColor = Color.White;
                btnDealDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnShippingDetails.BackColor = btnTransactionDetails.BackColor = btnDocument.BackColor = btnContactPerson.BackColor = btnOtherDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnShippingDetails.ForeColor = btnTransactionDetails.ForeColor = btnDocument.ForeColor = btnContactPerson.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnDealDetails.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonDoumentDetails()
        {
            try
            {
                tabParty.SelectedTab = tabDocument;
                btnDocument.BackColor = Color.White;
                btnDocument.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnShippingDetails.BackColor = btnTransactionDetails.BackColor = btnDealDetails.BackColor = btnContactPerson.BackColor = btnOtherDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnShippingDetails.ForeColor = btnTransactionDetails.ForeColor = btnDealDetails.ForeColor = btnContactPerson.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnDocument.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonContactPersonDetails()
        {
            try
            {
                tabParty.SelectedTab = tabContactPerson;
                btnContactPerson.BackColor = Color.White;
                btnContactPerson.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnShippingDetails.BackColor = btnTransactionDetails.BackColor = btnDealDetails.BackColor = btnDocument.BackColor = btnOtherDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnShippingDetails.ForeColor = btnTransactionDetails.ForeColor = btnDealDetails.ForeColor = btnDocument.ForeColor = btnOtherDetails.ForeColor = Color.White;
                btnSelected.Top = btnContactPerson.Top;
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
                btnOtherDetails.BackColor = Color.White;
                btnOtherDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnContactDetails.BackColor = btnShippingDetails.BackColor = btnTransactionDetails.BackColor = btnDealDetails.BackColor = btnDocument.BackColor = btnContactPerson.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnShippingDetails.ForeColor = btnTransactionDetails.ForeColor = btnDealDetails.ForeColor = btnDocument.ForeColor = btnContactPerson.ForeColor = Color.White;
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
                iNumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtExRate.Format = iNumberFormat;
                txtOpeningBalance.Format = iNumberFormat;
                txtCreditLimit.Format = iNumberFormat;
                txtDayLimit.Format = iNumberFormat;
                txtDueDays.Format = iNumberFormat;
                txtMinBalance.Format = iNumberFormat;
                txtDiscPerc.Format = iNumberFormat;

                lblAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
                txtName2.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadDetailsFromDeal()
        {
            try
            {
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == iDealHDRID).SingleOrDefault();
                DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
                txtName.Text = entDealHDR.DealOwner;
                txtCompanyName.Text = entDealAddHDR.CompanyName;
                txtAdd1.Text = entDealAddHDR.Address1;
                txtAdd2.Text = entDealAddHDR.Address2;
                txtAdd3.Text = entDealAddHDR.Address3;
                txtCity.Text = entDealAddHDR.City;
                txtState.Text = entDealAddHDR.State;
                CmbCountry.Text = entDealAddHDR.Country;
                txtPostalcode.Text = entDealAddHDR.PostalCode;
                txtTelephone.Text = entDealAddHDR.Phone;
                txtMobile.Text = entDealAddHDR.MobileCountryCode.Trim() + entDealAddHDR.MobileNumber;
                txtSocialMediaNumber.Text = entDealAddHDR.SocialMediaCountryCode.Trim() + entDealAddHDR.SocialMediaNumber;
                txtEmail.Text = entDealAddHDR.Email;
                txtWebSiteLink.Text = entDealAddHDR.WebsiteLink;
                if (entDealHDR.FK_Agent != null)
                    cmbAgent.SelectedValue = entDealHDR.FK_Agent;
                if (entDealHDR.FK_LeadMode != null)
                    cmbDealMode.SelectedValue = entDealHDR.FK_LeadMode;
                if (entDealHDR.FK_LeadSource != null)
                    cmbDealSource.SelectedValue = entDealHDR.FK_LeadSource;
                if (entDealHDR.FK_IndustryType != null)
                    cmbIndustryType.SelectedValue = entDealHDR.FK_IndustryType;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetDealDetailsInLoad()
        {
            dbCRM = atContext3.CreateContext();
            DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == iDealHDRID).SingleOrDefault();
            txtDealVoucherNo.Tag = iDealHDRID;
            txtDealVoucherNo.Text = entDealHDR.VoucherNo;
            LoadDetailsFromDeal();
        }
        #endregion

        #region Form Events
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Party party = dbCRM.Parties.Where(x => x.Code == txtCode.Text.Trim())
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
        private void txtDealVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchDealView frm = new SearchDealView(txtDealVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVDealStatus.Close);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDealVoucherNo.Tag = frm.SelectedDealID;
                    txtDealVoucherNo.Text = frm.SelectedVoucherNo;
                    iDealHDRID = frm.SelectedDealID;
                    LoadDetailsFromDeal();
                    txtDealVoucherNo.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtDealVoucherNo.Text = "";
                    txtDealVoucherNo.SelectionStart = txtDealVoucherNo.Text.Length;
                    txtDealVoucherNo.Tag = null;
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
        private void cmbParentGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            if (onLoad)
            {
                 CmbPartyGroup.Text = cmbParentGroup.Text;
            }
        }
        private void btnContactDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonContactDetails();
                txtCompanyName.Focus();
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
        private void btnDealDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonDealDetails();
                cmbDealMode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnDocument_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonDoumentDetails();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnContactPerson_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonContactPersonDetails();
                txtPerson1.Focus();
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
        private void txtWebSiteLink_KeyDown(object sender, KeyEventArgs e)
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
                    txtWebSiteLink.Focus();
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
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonDealDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbDealMode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == true && e.KeyCode == Keys.Enter)
            {
                SelectButtonTransactionDetails();
                e.Handled = true;
                txtTax3.Focus();
            }
        }
        private void txtIDNumber_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonDoumentDetails();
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
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactPersonDetails();
                    e.Handled = true;
                    txtPerson5Phone.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPerson1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonDoumentDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPerson5Mobile_KeyDown(object sender, KeyEventArgs e)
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
        private void CmbPartyGroup_KeyDown(object sender, KeyEventArgs e)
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
                    CRMCompany company = dbCRM.CRMCompanies.Single();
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
        private void PartyView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (tabParty.SelectedTab == tabTransactionDetails && e.Alt && e.KeyCode == Keys.B)
                {
                    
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
                entVoucherHdr = new VoucherHDR();
                blnNewRecord = true;
                if (txtOpeningBalance.Value == 0)
                {
                    return;
                }
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtOBDate.Value
                    , CmbCurrency.SelectedValue.ToString().ToInt32(), txtOpeningBalance.Value, txtCode.Text, "OBP");
                if (CmbOpeningBalanceType.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Debit)
                {
                    // Debit Party Opening Balance
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, entParty.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + entParty.Name, txtExRate.Value, (txtOpeningBalance.Value * txtExRate.Value), txtOpeningBalance.Value, "", "");
                }
                else
                {
                    // Credit Party Opening Balance
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, entParty.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + entParty.Name, txtExRate.Value, (txtOpeningBalance.Value * txtExRate.Value) * (-1), txtOpeningBalance.Value * (-1), "", "");
                }
                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref dbCRM, true, null);
                if(txtOpeningBalance.Value>0)
                     entParty.FK_VoucherHDRID = entVoucherHdr.id;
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
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                entParty = new Party();
                Ledger = new AccountLedger();
                aniHelper = new ANIHelper3();
                PrintButton.Visible = false;
                MinimizeButton.Visible = false;
                MaximizeButton.Visible = false;
                ShareButton.Visible = false;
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
                PopulatePartyGroup();
                PopulateCountry();
                PopulateTransactionDetails();
                PopulateDealDetails();
                PopulateAgent();
                PopulateSalesType();
                SelectButtonContactDetails();
                VisibleMultiCurrencyBasedOnSettings();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                ChangeTaxNumberCaption();
                EnableSalesTypeBasedOnSettings();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbOpeningBalanceType.SelectedValue = (int)ENMVMTDebitOrCredit.Debit;
                GetSeqNo();
                if (GlobalFunctions.CompanyCurrencyID == 62817) //For India Only
                {
                    lblSWIFTCode.Text = MessageKeys.MsgIFSCCode + " :";
                }
                PopulateDebtorsGroup();
                dtRegisteringDate.Value = dtOBDate.Value = DateTime.Now;
                if (iDealHDRID != null && iDealHDRID != 0)
                {
                    GetDealDetailsInLoad();
                    txtDealVoucherNo.Enabled = false;
                }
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
                dbCRM = atContext3.CreateContext();
                entParty = new Party();
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                onLoad = true;
                PopulatePartyGroup();
                PopulateCountry();
                PopulateTransactionDetails();
                PopulateDealDetails();
                PopulateAgent();
                PopulateSalesType();
                PopulateDebtorsGroup();
                SelectButtonContactDetails();
                VisibleMultiCurrencyBasedOnSettings();
                EnableMultiRateBasedOnSettings();
                EnableOpeningBalanceBasedOnSettings();
                EnableSalesTypeBasedOnSettings();
                ChangeTaxNumberCaption();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbOpeningBalanceType.SelectedValue = (int)ENMVMTDebitOrCredit.Debit;
                iReLoadbCRMranch = 0; iDealHDRID = 0;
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
                if (iReLoadbCRMranch != 0 && iReLoadbCRMranch != GlobalFunctions.LoginLocationID)
                {
                    string iBranchName = GlobalFunctions.getBranchNameFromID(iReLoadbCRMranch);
                    atMessageBox.Show(MessageKeys.MsgNotMatchingWithOriginalBranch + " " + iBranchName + " )");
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
                    ANIHelper3 objHelper = new ANIHelper3();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    Ledger = objHelper.CreateAccount(ref dbCRM, (int)EnContextID.ANI_Party, txtCode.Text, txtAccount.Text, cmbParentGroup.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0,txtName2.Text); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                }
                if (!NewRecord)
                {
                    ANIHelper3 objHelper = new ANIHelper3();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    objHelper.UpdateAccount(ref dbCRM, 40, txtAccount.Text, cmbParentGroup.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0, Ledger,txtName2.Text); //**To Update the AccountCreateion**Using Common Solution from atACCCommon.sln**//
                }
                if (NewRecord)
                {
                    entParty = new Party();
                    entPartyDTL = new PartyDTL();
                    entCRMPartyDTL = new CRMPartyDTL();
                }

                #region Main Details, Table = TB_ADM_Party,TB_CRM_PartyDTL
                entParty.ContextID = iContextID;
                entParty.LocationID = GlobalFunctions.LoginLocationID;
                entParty.LoginUserID = GlobalFunctions.LoginUserID;
                entParty.Code = txtCode.Text;
                entParty.Name = txtName.Text;
                entParty.PartyName2 = txtName2.Text;
                entParty.FK_Account = Ledger.id;
                entParty.Status = rbtActive.Checked ? 1 : 0;
                entParty.FK_CurrencyHDRID = CmbCurrency.SelectedValue.ToString().ToInt32();
                entParty.FK_AccountGroupID = cmbParentGroup.SelectedValue.ToString().ToInt32();
                if (txtExRate.Text.ToDecimal() == 0)
                {
                    txtExRate.Text = "1";
                }
                else
                {
                    entParty.ExRate = txtExRate.Text.ToDecimal();
                }
                entPartyDTL.FK_PartyID = entParty.id;
                entCRMPartyDTL.FK_PartyID = entParty.id;
                if (txtDealVoucherNo.Tag != null)
                    entCRMPartyDTL.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                else
                    entCRMPartyDTL.FK_DealHDRID = null;
                #endregion

                #region Contact Details, Table = TB_ADM_PartyDTL,TB_CRM_PartyDTL
                entPartyDTL.ContextID = iContextID;
                entPartyDTL.LocationID = GlobalFunctions.LoginLocationID;
                entPartyDTL.LoginUserID = GlobalFunctions.LoginUserID;
                entPartyDTL.ContactPerson = txtContactPerson.Text;
                entPartyDTL.Address1 = txtAdd1.Text;
                entPartyDTL.Address2 = txtAdd2.Text;
                entPartyDTL.Address3 = txtAdd3.Text;
                entPartyDTL.City = txtCity.Text;
                entPartyDTL.State = txtState.Text;
                entPartyDTL.Country = CmbCountry.Text;
                entPartyDTL.PostalCode = txtPostalcode.Text;
                entPartyDTL.TelephoneNumber = txtTelephone.Text;
                entPartyDTL.MobileNumber = txtMobile.Text;
                entPartyDTL.Email = txtEmail.Text;
                entPartyDTL.PartyImage = atImageframe.ImageData;
                entCRMPartyDTL.CompanyName = txtCompanyName.Text;
                entCRMPartyDTL.SocialMediaNumber = txtSocialMediaNumber.Text;
                entCRMPartyDTL.WebsiteLink = txtWebSiteLink.Text;
                #endregion

                #region Shipping Details, Table = TB_ADentPartyDTL
                entPartyDTL.ShippingContactPerson = txtShippingContactPerson.Text;
                entPartyDTL.ShippingAddress1 = txtShippingAddress1.Text;
                entPartyDTL.ShippingAddress2 = txtShippingAddress2.Text;
                entPartyDTL.ShippingAddress3 = txtShippingAddress3.Text;
                entPartyDTL.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
                if (cmbShippingCountry.Text != MessageKeys.MsgNone)
                {
                    entPartyDTL.ShippingCountry = cmbShippingCountry.Text;
                }
                else
                {
                    entPartyDTL.ShippingCountry = null;
                }
                entPartyDTL.ShippingRemarks = txtShippingRemarks.Text;
                #endregion

                #region Transaction Details, Table = TB_ADM_PartyDTL
                if (txtOpeningBalance.Text != null)
                {
                    entPartyDTL.OpeningBalance = txtOpeningBalance.Text.ToDecimal();
                }
                if (CmbOpeningBalanceType.SelectedValue != null)
                {
                    entPartyDTL.FK_MVOBType = CmbOpeningBalanceType.SelectedValue.ToString2().ToInt32();
                }
                entPartyDTL.OBDate = dtOBDate.Value;
                if (CmbType.SelectedValue.ToString2().ToInt32() != 0)
                {
                    entPartyDTL.FK_MVCustomerType = CmbType.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    entPartyDTL.FK_MVCustomerType = null;
                }
                if (CmbMultiRate.SelectedValue.ToString2().ToInt32() != 0)
                {
                    entPartyDTL.FK_Multirate = CmbMultiRate.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    entPartyDTL.FK_Multirate = null;
                }
                if (txtCreditLimit.Text != null)
                {
                    entPartyDTL.CreditLimit = txtCreditLimit.Text.ToDecimal();
                }
                if (txtDayLimit.Text != null)
                {
                    entPartyDTL.DayLimit = txtDayLimit.Text.ToDecimal();
                }
                if (txtDueDays.Text != null)
                {
                    entPartyDTL.DueDays = txtDueDays.Text.ToInt32();
                }
                if (txtMinBalance.Text != null)
                {
                    entPartyDTL.MinimumBalance = txtMinBalance.Text.ToDecimal();
                }
                if (txtDiscPerc.Text != null)
                {
                    entPartyDTL.DiscountPercentage = txtDiscPerc.Text.ToDecimal();
                }
                if (CmbSalesMan.SelectedValue.ToString2().ToInt32() != 0)
                {
                    entPartyDTL.FK_EmployeeSalesRep = CmbSalesMan.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    entPartyDTL.FK_EmployeeSalesRep = null;
                }
                entPartyDTL.Tax1No = txtTax1.Text;
                entPartyDTL.Tax2No = txtTax2.Text;
                entPartyDTL.Tax3No = txtTax3.Text;
                entPartyDTL.FK_StateCode = cmbStateCode.SelectedValue == null ? null : (int?)cmbStateCode.SelectedValue.ToInt32();
                #endregion

                #region Deal Details, Table = TB_CRM_PartyDTL
                if (cmbDealMode.SelectedValue.ToInt32() != 0)
                    entCRMPartyDTL.FK_LeadMode = cmbDealMode.SelectedValue.ToInt32();
                if (cmbDealSource.SelectedValue.ToInt32() != 0)
                    entCRMPartyDTL.FK_LeadSource = cmbDealSource.SelectedValue.ToInt32();
                if (cmbIndustryType.SelectedValue.ToInt32() != 0)
                    entCRMPartyDTL.FK_IndustryType = cmbIndustryType.SelectedValue.ToInt32();
                if (cmbCustomerType.SelectedValue.ToInt32() != 0)
                    entCRMPartyDTL.FK_CustomerType = cmbCustomerType.SelectedValue.ToInt32();
                if (CmbSalesMan.SelectedValue.ToInt32() != 0)
                    entCRMPartyDTL.FK_AssignedEmployee = CmbSalesMan.SelectedValue.ToInt32();
                if (cmbIDType.SelectedValue.ToInt32() != 0)
                    entCRMPartyDTL.IDType = cmbIDType.SelectedValue.ToInt32();
                entCRMPartyDTL.IDNumber = txtIDNumber.Text;
                entCRMPartyDTL.RegisteredDate = dtRegisteringDate.Value;
                #endregion

                #region Document Details, Table = TB_CRM_PartyDTL
                if(entCRMPartyDTL.Attachment1 != null)
                    entCRMPartyDTL.Attachment1 = atDocument1.ImageData;
                if (entCRMPartyDTL.Attachment2 != null)
                    entCRMPartyDTL.Attachment2 = atDocument2.ImageData;
                if (entCRMPartyDTL.Attachment3 != null)
                    entCRMPartyDTL.Attachment3 = atDocument3.ImageData; 
                #endregion

                #region Contact Person Details, Table = TB_CRM_PartyDTL
                entCRMPartyDTL.ContactPerson1 = txtPerson1.Text;
                entCRMPartyDTL.ContactPerson1Phone = txtPerson1Phone.Text;
                entCRMPartyDTL.ContactPerson2 = txtPerson2.Text;
                entCRMPartyDTL.ContactPerson2Phone = txtPerson2Phone.Text;
                entCRMPartyDTL.ContactPerson3 = txtPerson3.Text;
                entCRMPartyDTL.ContactPerson3Phone = txtPerson3Phone.Text;
                entCRMPartyDTL.ContactPerson4 = txtPerson4.Text;
                entCRMPartyDTL.ContactPerson4Phone = txtPerson4Phone.Text;
                entCRMPartyDTL.ContactPerson5 = txtPerson5.Text;
                entCRMPartyDTL.ContactPerson5Phone = txtPerson5Phone.Text;
                #endregion

                #region Other Details, Table = TB_ADM_PartyDTL
                entPartyDTL.BankName = txtBankName.Text;
                entPartyDTL.BankAccountName = txtBankAccountName.Text;
                entPartyDTL.BankAccountNo = txtAccountNo.Text;
                entPartyDTL.IFSCCode = txtSWIFTCode.Text;
                entPartyDTL.UserField1 = txtUserField1.Text;
                entPartyDTL.UserField2 = txtUserField2.Text;
                entPartyDTL.userField3 = txtUserField3.Text;
                entPartyDTL.userfield4 = txtUserField4.Text;
                if (cmbAgent.SelectedValue.ToString2().ToInt32() != 0)
                {
                    entPartyDTL.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entPartyDTL.FK_AgentID = null;
                }
                if (cmbSalesType.SelectedValue.ToString2().ToInt32() != 0 && cmbSalesType.SelectedValue.ToString2().ToInt32() != null)
                {
                    entPartyDTL.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
                }
                else 
                {
                    entPartyDTL.FK_SalesType = null;
                }
                entPartyDTL.PartyGroup = CmbPartyGroup.Text;
                #endregion

                if (NewRecord)
                {
                    dbCRM.Parties.AddObject(entParty);
                    dbCRM.PartyDTLs.AddObject(entPartyDTL);
                    dbCRM.CRMPartyDTLs.AddObject(entCRMPartyDTL);
                }
                if (!NewRecord)
                {    
                    dbCRM.ObjectStateManager.ChangeObjectState(entParty, EntityState.Modified);
                    dbCRM.ObjectStateManager.ChangeObjectState(entPartyDTL, EntityState.Modified);
                    dbCRM.ObjectStateManager.ChangeObjectState(entCRMPartyDTL, EntityState.Modified);
                }
                aniHelper.UpdateExchangeRate(dbCRM, iContextID, CmbCurrency.SelectedValue.ToString2().ToInt32(), txtExRate.Text.ToDecimal());
                PostVoucher(); 
                dbCRM.SaveChanges();
                CurrentParty = entParty;
                if (GlobalFunctions.blnMobileIntegration)
                {
                    GlobalFunctions.AddToFireBase("CUSTOMERS", entParty.FK_Account.ToString());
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
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("IX_TB_ADMParty_CodeUnique"))
                    {
                        GetSeqNo();
                        return Party_View_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("IX_TB_ADentParty_NameUnique"))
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
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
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
                var vParty = dbCRM.Parties.Select(x => new { id = x.id, Code = x.Code, PartyName = x.Name }).OrderByDescending(x=>x.id); //**Specify the Fields for Searching Option**//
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
                dbCRM = atContext3.CreateContext();
                entParty = dbCRM.Parties.Where(x => x.id == ID).SingleOrDefault();
                if (entParty != null)
                {
                    #region Main Details
                    txtCode.Text = entParty.Code;
                    txtName.Text = entParty.Name;
                    txtName2.Text = entParty.PartyName2;
                    Ledger = dbCRM.AccountLedgers.ToList().Where(x => x.id == entParty.FK_Account).First();
                    txtAccount.Text = Ledger.LedgerName;
                    CmbCurrency.SelectedValue = entParty.FK_CurrencyHDRID;
                    cmbParentGroup.SelectedValue = entParty.FK_AccountGroupID ?? 0;
                    rbtActive.Checked = entParty.Status == 1 ? true : false;
                    rbtInactive.Checked = entParty.Status == 1 ? false : true;
                    entPartyDTL = dbCRM.PartyDTLs.Where(x => x.FK_PartyID == entParty.id).Single();
                    entCRMPartyDTL = dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == entParty.id).SingleOrDefault();
                    if (entCRMPartyDTL != null)
                    {
                        DealHDR entDeal = dbCRM.DealHDRs.Where(x => x.id == entCRMPartyDTL.FK_DealHDRID).SingleOrDefault();
                        txtDealVoucherNo.Text = entDeal.VoucherNo;
                        txtDealVoucherNo.Tag = entDeal.id;
                    }
                    #endregion

                    #region Contact Details
                    if (entCRMPartyDTL != null)
                    {
                        txtCompanyName.Text = entCRMPartyDTL.CompanyName;
                    }
                    else
                    {
                        txtCompanyName.Text = "";
                    }
                    txtContactPerson.Text = entPartyDTL.ContactPerson;
                    txtAdd1.Text = entPartyDTL.Address1;
                    txtAdd2.Text = entPartyDTL.Address2;
                    txtAdd3.Text = entPartyDTL.Address3;
                    txtCity.Text = entPartyDTL.City;
                    txtState.Text = entPartyDTL.State;
                    CmbCountry.Text = entPartyDTL.Country;
                    txtPostalcode.Text = entPartyDTL.PostalCode;
                    txtTelephone.Text = entPartyDTL.TelephoneNumber;
                    txtMobile.Text = entPartyDTL.MobileNumber;
                    if (entCRMPartyDTL != null)
                    {
                        txtSocialMediaNumber.Text = entCRMPartyDTL.SocialMediaNumber;
                    }
                    else
                    {
                        txtSocialMediaNumber.Text = "";
                    }
                    txtEmail.Text = entPartyDTL.Email;
                    if (entCRMPartyDTL != null)
                    {
                        txtWebSiteLink.Text = entCRMPartyDTL.WebsiteLink;
                    }
                    else
                    {
                        txtWebSiteLink.Text = "";
                    }
                    #endregion

                    #region Shipping Details
                    txtShippingContactPerson.Text = entPartyDTL.ShippingContactPerson;
                    txtShippingAddress1.Text = entPartyDTL.ShippingAddress1;
                    txtShippingAddress2.Text = entPartyDTL.ShippingAddress2;
                    txtShippingAddress3.Text = entPartyDTL.ShippingAddress3;
                    txtShippingPhoneNumber.Text = entPartyDTL.ShippingPhoneNumber;
                    cmbShippingCountry.Text = entPartyDTL.ShippingCountry;
                    txtShippingRemarks.Text = entPartyDTL.ShippingRemarks;
                    #endregion

                    #region Transaction Details
                    CmbOpeningBalanceType.SelectedValue = entPartyDTL.FK_MVOBType.ToString2().ToInt32();
                    dtOBDate.Value = entPartyDTL.OBDate.Value;
                    CmbType.SelectedValue = entPartyDTL.FK_MVCustomerType.ToString2().ToInt32();
                    CmbMultiRate.SelectedValue = entPartyDTL.FK_Multirate.ToString2().ToInt32();
                    txtCreditLimit.Value = entPartyDTL.CreditLimit.Value;
                    txtDayLimit.Value = entPartyDTL.DayLimit.Value;
                    txtDueDays.Value = entPartyDTL.DueDays.Value;
                    txtMinBalance.Value = entPartyDTL.MinimumBalance.Value;
                    txtDiscPerc.Value = entPartyDTL.DiscountPercentage.Value;
                    CmbSalesMan.SelectedValue = entPartyDTL.FK_EmployeeSalesRep.ToString2().ToInt32();
                    txtTax1.Text = entPartyDTL.Tax1No;
                    txtTax2.Text = entPartyDTL.Tax2No;
                    txtTax3.Text = entPartyDTL.Tax3No;
                    if (entPartyDTL.FK_StateCode == null)
                        cmbStateCode.SelectedIndex = -1;
                    else
                        cmbStateCode.SelectedValue = entPartyDTL.FK_StateCode;
                    #endregion

                    #region Deal Details
                    if (entCRMPartyDTL != null)
                    {
                        if (entCRMPartyDTL.FK_LeadMode != null)
                            cmbDealMode.SelectedValue = entCRMPartyDTL.FK_LeadMode;
                        else
                            cmbDealMode.SelectedValue = 0;
                        if (entCRMPartyDTL.FK_LeadSource != null)
                            cmbDealSource.SelectedValue = entCRMPartyDTL.FK_LeadSource;
                        else
                            cmbDealSource.SelectedValue = 0;
                        if (entCRMPartyDTL.FK_IndustryType != null)
                            cmbIndustryType.SelectedValue = entCRMPartyDTL.FK_IndustryType;
                        else
                            cmbIndustryType.SelectedValue = (int)atACC.CRM.ORM.ENMVIndustryType.None;
                        if (entCRMPartyDTL.FK_CustomerType != null)
                            cmbCustomerType.SelectedValue = entCRMPartyDTL.FK_CustomerType;
                        else
                            cmbCustomerType.SelectedValue = (int)atACC.CRM.ORM.ENMVCustomerType.None;
                        if (entCRMPartyDTL.IDType != null)
                            cmbIDType.SelectedValue = entCRMPartyDTL.IDType;
                        else
                            cmbIDType.SelectedIndex = -1;
                        txtIDNumber.Text = entCRMPartyDTL.IDNumber;
                        if (entCRMPartyDTL.RegisteredDate != null)
                            dtRegisteringDate.Value = entCRMPartyDTL.RegisteredDate.ToDateTime();
                    }
                    else
                    {
                        cmbDealMode.SelectedValue = 0;
                        cmbDealSource.SelectedValue = 0;
                        cmbIndustryType.SelectedValue = (int)atACC.CRM.ORM.ENMVIndustryType.None;
                        cmbCustomerType.SelectedValue = (int)atACC.CRM.ORM.ENMVCustomerType.None;
                        cmbIDType.SelectedIndex = -1;
                        txtIDNumber.Text = "";
                    }
                    #endregion

                    #region Document
                    if (entCRMPartyDTL != null)
                    {
                        atDocument1.ImageData = entCRMPartyDTL.Attachment1;
                        atDocument2.ImageData = entCRMPartyDTL.Attachment2;
                        atDocument3.ImageData = entCRMPartyDTL.Attachment3;
                    }
                    else
                    {
                        atDocument1.ImageData = null;
                        atDocument2.ImageData = null;
                        atDocument3.ImageData = null;
                    }
                    #endregion

                    #region Contact Person Details
                    if (entCRMPartyDTL != null)
                    {
                        txtPerson1.Text = entCRMPartyDTL.ContactPerson1;
                        txtPerson1Phone.Text = entCRMPartyDTL.ContactPerson1Phone;
                        txtPerson2.Text = entCRMPartyDTL.ContactPerson2;
                        txtPerson2Phone.Text = entCRMPartyDTL.ContactPerson2Phone;
                        txtPerson3.Text = entCRMPartyDTL.ContactPerson3;
                        txtPerson3Phone.Text = entCRMPartyDTL.ContactPerson3Phone;
                        txtPerson4.Text = entCRMPartyDTL.ContactPerson4;
                        txtPerson4Phone.Text = entCRMPartyDTL.ContactPerson4Phone;
                        txtPerson5.Text = entCRMPartyDTL.ContactPerson5;
                        txtPerson5Phone.Text = entCRMPartyDTL.ContactPerson5Phone;
                    }
                    else
                    {
                        txtPerson1.Text = "";
                        txtPerson1Phone.Text = "";
                        txtPerson2.Text = "";
                        txtPerson2Phone.Text = "";
                        txtPerson3.Text = "";
                        txtPerson3Phone.Text = "";
                        txtPerson4.Text = "";
                        txtPerson4Phone.Text = "";
                        txtPerson5.Text = "";
                        txtPerson5Phone.Text = "";
                    }
                    #endregion

                    #region Other Details
                    txtBankName.Text = entPartyDTL.BankName;
                    txtBankAccountName.Text = entPartyDTL.BankAccountName;
                    txtAccountNo.Text = entPartyDTL.BankAccountNo;
                    txtSWIFTCode.Text = entPartyDTL.IFSCCode;
                    txtUserField1.Text = entPartyDTL.UserField1;
                    txtUserField2.Text = entPartyDTL.UserField2;
                    txtUserField3.Text = entPartyDTL.userField3;
                    txtUserField4.Text = entPartyDTL.userfield4;
                    if (entPartyDTL.FK_AgentID != null)
                    {
                        cmbAgent.SelectedValue = entPartyDTL.FK_AgentID.ToString2().ToInt32();
                    }
                    if (entPartyDTL.FK_SalesType != null)
                    {
                        cmbSalesType.SelectedValue = entPartyDTL.FK_SalesType;
                    }
                    else
                    {
                        cmbSalesType.SelectedValue = 0;
                    }
                    CmbPartyGroup.Text = entPartyDTL.PartyGroup;
                    atImageframe.ImageData = entPartyDTL.PartyImage;
                    #endregion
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
                if (iReLoadbCRMranch != 0 && iReLoadbCRMranch != GlobalFunctions.LoginLocationID)
                {
                    atMessageBox.Show(MessageKeys.MsgYouCannotEditTransactionsOfOtherBranch);
                    return false;
                }
                else
                {
                    onLoad = true;
                    return true;
                }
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
                EnableSalesTypeBasedOnSettings();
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
               
                dbCRM.DeleteObject(Ledger);        //**Delete First Ledger from AccountLedger**
                dbCRM.DeleteObject(entPartyDTL);    //**Delete PartyDetails from Table ConatctDTL**
                dbCRM.DeleteObject(entCRMPartyDTL);
                if (entParty.FK_VoucherHDRID != null)
                {
                    CRMGlobalMethods.DeleteVoucher(entParty.FK_VoucherHDRID, ref dbCRM);
                }
                dbCRM.DeleteObject(entParty);       //**Delete Party from Table Party**
                dbCRM.SaveChanges();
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
    }
}
