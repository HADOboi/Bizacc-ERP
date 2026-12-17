using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Masters;
using atACC.CRM.Transactions.User_Controls;
using atACC.ADM.Masters;
using atACC.CRM.Transactions.Lead.Sub_Forms;
using atACC.Common.SubForms;

namespace atACC.CRM.Transactions
{
    public partial class frmNewDeal : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        DealHDR entDealHDR;
        DealAdditionalHDR entDealAdditionalHDR;
        DealDTL entDealDTL;
        List<DealHDR> entDealHDRs;
        List<DealDTL> entDealDTLs;
        List<DealDTL> entOldDealDTLs;
        List<DealProductOrService> entDealProductOrServiceList;
        DealProductOrService entDealProductOrService;
        CommonLibClasses objLib;
        bool onLoad = true;
        string NumberFormat;
        #endregion

        #region Constructor
        public frmNewDeal()
        {
            InitializeComponent();
            ToolStripMenuItem mnuSendEmail = new ToolStripMenuItem();
            mnuSendEmail.BackColor = Color.White;
            mnuSendEmail.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendEmail.Text = MessageKeys.MsgSendEmail;
            mnuSendEmail.Image = Properties.Resources.Mail;
            mnuSendEmail.Click += new EventHandler(mnuSendEmail_Click);
            ShareMenu.Items.Add(mnuSendEmail);

            ToolStripMenuItem mnuSendSMS = new ToolStripMenuItem();
            mnuSendSMS.BackColor = Color.White;
            mnuSendSMS.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendSMS.Text = MessageKeys.MsgSendSMS;
            mnuSendSMS.Image = Properties.Resources.SMS;
            mnuSendSMS.Click += new EventHandler(mnuSendSMS_Click);
            ShareMenu.Items.Add(mnuSendSMS);
        }
        #endregion

        #region Share Methods
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            SendEmail();
        }
        void mnuSendSMS_Click(object sender, EventArgs e)
        {
            SendSMS();
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (txtOwner.Text == "")
                {
                    errProvider.SetError(txtOwner, MessageKeys.MsgCustomerNameMustBeEntered);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (txtEmail.Text == "")
                {
                    errProvider.SetError(txtOwner, MessageKeys.MsgReceiverEmailIdNotSet);
                    return;
                }
                if (entDealHDR != null && entDealHDR.id != null && entDealHDR.id != 0)
                {
                    string sTo = "";
                    if (txtEmail.Text.Trim() != string.Empty)
                    {
                        sTo = txtEmail.Text;
                    }
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show(MessageKeys.MsgEmailAddressOfGuestMustBeSet);
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sExportPath = Application.StartupPath + "\\Temp\\NewDeal_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.Deal;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@DealName@", txtDealName.Text)
                    .Replace("@DealOwner@", txtOwner.Text)
                    .Replace("@CompanyName@", txtCompany.Text)
                    .Replace("@DealSource@", cmbDealSource.Text)
                    .Replace("@DealMode@", cmbDealMode.Text)
                    .Replace("@DealStatus@", cmbStatus.Text)
                    .Replace("@DealRegisteredBy@", cmbRegisteredBy.Text)
                    .Replace("@Agent@", cmbAgent.Text)
                    .Replace("@ReferenceParty@", txtParty.Text)
                    .Replace("@Remarks@", entDealAdditionalHDR.Remarks);

                    _mailHelper.sSubject = MessageKeys.MsgDeal + ", " + MessageKeys.MsgVoucherNumber + " : " + txtVoucherNo.Text;
                    _mailHelper.sBody = sBody;
                    if (GlobalFunctions.blnConfirmationForEmail)
                    {
                        EmailConfirmationView emailConfirm = new EmailConfirmationView(_mailHelper.sSubject, _mailHelper.sBody);
                        if (emailConfirm.ShowDialog() == DialogResult.OK)
                        {
                            _mailHelper.sSubject = emailConfirm.sSubject;
                            _mailHelper.sBody = emailConfirm.sBody;
                        }
                        this.Cursor = Cursors.WaitCursor;
                    }
                    if (entDealHDR.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                        printInvoice.PrintOut("CRM New Deal", entDealHDR.id, 0, true, sExportPath);
                        if (File.Exists(sExportPath))
                        {
                            _mailHelper.entAttachments.Add(new Attachment(sExportPath));
                        }
                    }
                    _mailHelper.SendEmail();
                    if (File.Exists(sExportPath))
                    {
                        File.Delete(sExportPath);
                    }
                    atMessageBox.Show(MessageKeys.MsgMailSendSuccessfully);
                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private bool SendSMS()
        {
            if (txtOwner.Text == "")
            {
                errProvider.SetError(txtOwner, MessageKeys.MsgCustomerNameMustBeEntered);
                return false;
            }
            if (txtMobileNumber.Text == "")
            {
                errProvider.SetError(txtMobileNumber, MessageKeys.MsgMobileNumberMustBeEntered);
                return false;
            }
            if (entDealHDR == null || entDealHDR.id == null || entDealHDR.id == 0) 
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                if (txtOwner.Text.Trim() == "") { return false; }
                if (txtMobileNumber.Text.Trim() == "") { return false; }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.Deal;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@DealName@", txtDealName.Text);
                sMessage = sMessage.Replace("@DealOwner@", txtOwner.Text);
                sMessage = sMessage.Replace("@CompanyName@", txtCompany.Text);
                sMessage = sMessage.Replace("@DealSource@", cmbDealSource.Text);
                sMessage = sMessage.Replace("@DealMode@", cmbDealMode.Text);
                sMessage = sMessage.Replace("@DealStatus@", cmbStatus.Text);
                sMessage = sMessage.Replace("@DealRegisteredBy@", cmbRegisteredBy.Text);
                sMessage = sMessage.Replace("@Agent@", cmbAgent.Text);
                sMessage = sMessage.Replace("@ReferenceParty@", txtParty.Text);
                sMessage = sMessage.Replace("@Remarks@", entDealAdditionalHDR.Remarks);
                string sResult = SMSHelper.SendSMSBash(txtMobileNumber.Text.Trim(), sMessage);
                MessageBox.Show("SMS : " + sResult);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion

        #region Private Methods
        private void PopulateDealSource()
        {
            try
            {
                cmbDealSource.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbDealSource.ValueMember = "id";
                cmbDealSource.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource)
                    .OrderBy(x => GlobalFunctions.LanguageCulture == "ar-QA" ? x.ArabicCaption : x.EnglishCaption).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCountryCode()
        {
            try
            {
                #region Mobile Country
                cmbMobCCode.DisplayMember = "Code";
                cmbMobCCode.ValueMember = "Fk_CurrencyHDRID";
                cmbMobCCode.DataSource = dbCRM.MobileCountryCodes.OrderBy(x => x.Country).ToList();
                #endregion

                #region Social Media Number
                cmbSMCCode.DisplayMember = "Code";
                cmbSMCCode.ValueMember = "Fk_CurrencyHDRID";
                cmbSMCCode.DataSource = dbCRM.MobileCountryCodes.OrderBy(x => x.Country).ToList();
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDealMode()
        {
            try
            {
                cmbDealMode.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbDealMode.ValueMember = "id";
                cmbDealMode.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode)
                    .OrderBy(x => GlobalFunctions.LanguageCulture == "ar-QA" ? x.ArabicCaption : x.EnglishCaption).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateIndustryType()
        {
            try
            {
                cmbIndustryType.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbIndustryType.ValueMember = "id";
                cmbIndustryType.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.IndustryType)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulatePurposeOfDeal()
        {
            try
            {
                cmbPurposeOfDeal.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbPurposeOfDeal.ValueMember = "id";
                cmbPurposeOfDeal.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.PurposeOfLead)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDealStage()
        {
            try
            {
                var entStages = (from stg in dbCRM.CRMMasterValues
                                 join stgo in dbCRM.StageDisplayOrders on stg.id equals stgo.FK_Stage
                                 where stg.id == stgo.FK_Stage 
                                 && stg.FK_MasterTypeID == (int)ENCRMMasterType.DealStage
                                 select new { stg.id, stg.Name, stg.EnglishCaption, stg.ArabicCaption, stgo.DisplayOrder}).ToList();

                cmbStage.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStage.ValueMember = "id";
                cmbStage.DataSource = entStages.OrderBy(x => x.DisplayOrder).ToList();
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
                List<Agent> entAgents = dbCRM.Agents.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                Agent entAgent = new Agent();
                entAgent.id = 0;
                entAgent.Name = MessageKeys.MsgNone;
                entAgents.Add(entAgent);
                objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateStatus()
        {
            try
            {
                cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.DealStatus)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateRegisteredBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbRegisteredBy, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateReportTo()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                Employee entEmployee = new Employee();
                entEmployee.id = 0;
                entEmployee.Name = MessageKeys.MsgNone;
                entEmployees.Add(entEmployee);
                objLib.fnFillCombo(ref cmbReportTo, entEmployees.OrderBy(x => x.id).ToList(), "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {

                #region Salutation
                cmbSalutation.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbSalutation.ValueMember = "id";
                cmbSalutation.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.Salutation)
                    .OrderBy(x => x.id).ToList();
                #endregion

                #region Country Mobile Code
                PopulateCountryCode();
                #endregion

                #region Country
                cmbCountry.DisplayMember = "Description";
                cmbCountry.ValueMember = "id";
                cmbCountry.DataSource = dbCRM.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                #endregion

                #region Lead Source
                PopulateDealSource();
                #endregion

                #region Lead Mode
                PopulateDealMode();
                #endregion

                #region Industry Type
                PopulateIndustryType();
                #endregion

                #region Purpose Of Lead
                PopulatePurposeOfDeal();
                #endregion

                #region Status
                PopulateStatus();
                #endregion

                #region Stage
                PopulateDealStage();
                #endregion

                #region Registered By & Report To
                PopulateRegisteredBy();
                PopulateReportTo();
                #endregion
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void LoadSettings()
        {
            try
            {
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
                cmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                txtQuotedAmount.Format = txtDiscount.Format = txtExpectedRevenue.Format = NumberFormat;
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
                 txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMNewDeal, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entDealHDR = new DealHDR();
            entDealAdditionalHDR = new DealAdditionalHDR();
            entDealProductOrServiceList = new List<DealProductOrService>();
            entDealDTLs = new List<DealDTL>();
            entOldDealDTLs = new List<DealDTL>();
            radNone.Checked = radNewCustomer.Checked = true;
            ratDeal.Rating = 0; 
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            lblProductOrService.Visible = false; lblProductOrService.Text = "";
            lblHandledOrClosedBy.Name = ""; lblHandledOrClosedBy.Tag = null;
            lblHandledOrClosedBy.Visible = false;
            dtOpenDate.Value = dtClosingDate.Value = DateTime.Now;
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtClosingDate.Enabled = false; 
            txtLeadVoucherNo.Tag = null;
        }
        private void FillLeadDetails(int _LeadHDRID)
        {
            try
            {
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == _LeadHDRID).SingleOrDefault();
                LeadAdditionalHDR entLeadAddHDR = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == _LeadHDRID).SingleOrDefault();
                List<LeadDTL> entLeadDTLs = dbCRM.LeadDTLs.Where(x => x.FK_LeadHDRID == _LeadHDRID).ToList();
                txtDealName.Text = entLeadHDR.LeadName;
                cmbSalutation.SelectedValue = entLeadHDR.FK_Salutation;
                txtOwner.Text = entLeadHDR.LeadOwner;
                txtCompany.Text = entLeadAddHDR.CompanyName;
                txtAddress1.Text = entLeadAddHDR.Address1;
                txtAddress2.Text = entLeadAddHDR.Address2;
                txtAddress3.Text = entLeadAddHDR.Address3;
                txtCity.Text = entLeadAddHDR.City;
                txtState.Text = entLeadAddHDR.State;
                cmbCountry.Text = entLeadAddHDR.Country;
                txtPostalCode.Text = entLeadAddHDR.PostalCode;
                txtPhoneNumber.Text = entLeadAddHDR.Phone;
                if (entLeadAddHDR.MobileCountryCode != null)
                    cmbMobCCode.Text = entLeadAddHDR.MobileCountryCode;
                txtMobileNumber.Text = entLeadAddHDR.MobileNumber;
                if (entLeadAddHDR.SocialMediaCountryCode != null)
                    cmbSMCCode.Text = entLeadAddHDR.SocialMediaCountryCode;
                txtSocialMediaNo.Text = entLeadAddHDR.SocialMediaNumber;
                txtEmail.Text = entLeadAddHDR.Email;
                txtWebSiteLink.Text = entLeadAddHDR.WebsiteLink;
                if (entLeadHDR.FK_LeadMode != null)
                    cmbDealMode.SelectedValue = entLeadHDR.FK_LeadMode;
                if (entLeadHDR.FK_LeadSource != null)
                    cmbDealSource.SelectedValue = entLeadHDR.FK_LeadSource;
                if (entLeadHDR.FK_IndustryType != null)
                    cmbIndustryType.SelectedValue = entLeadHDR.FK_IndustryType;
                if (entLeadHDR.FK_PurposeOfLead != null)
                    cmbPurposeOfDeal.SelectedValue = entLeadHDR.FK_PurposeOfLead;
                if (entLeadHDR.FK_Agent == null && entLeadHDR.FK_ReferenceParty == null)
                {
                    radNone.Checked = true;
                }
                else
                {
                    if (entLeadHDR.FK_Agent != null)
                    {
                        radAgent.Checked = true;
                        cmbAgent.SelectedValue = entLeadHDR.FK_Agent.ToString().ToInt32();
                    }
                    else
                    {
                        cmbAgent.SelectedIndex = -1;
                    }
                    if (entLeadHDR.FK_ReferenceParty != null)
                    {
                        radParty.Checked = true;
                        Party pty = dbCRM.Parties.Where(x => x.id == entLeadHDR.FK_ReferenceParty).SingleOrDefault();
                        txtParty.Text = pty.Name;
                        txtParty.Tag = pty.id;
                    }
                    else
                    {
                        txtParty.Text = string.Empty;
                        txtParty.Tag = null;
                    }
                }
                ratDeal.Rating = entLeadHDR.RatingOfLead.ToInt32();
                entDealAdditionalHDR.Remarks = entLeadAddHDR.Remarks;
                entDealAdditionalHDR.Note1 = entLeadAddHDR.Note1;
                entDealAdditionalHDR.Note2 = entLeadAddHDR.Note2;
                entDealAdditionalHDR.Note3 = entLeadAddHDR.Note3;
                entDealAdditionalHDR.Note4 = entLeadAddHDR.Note4;
                entDealAdditionalHDR.Note5 = entLeadAddHDR.Note5;
                entDealAdditionalHDR.Attachment1 = entLeadAddHDR.Attachment1;
                entDealAdditionalHDR.Attachment2 = entLeadAddHDR.Attachment2;
                entDealAdditionalHDR.Attachment3 = entLeadAddHDR.Attachment3;

                if (entLeadDTLs.Count > 0)
                {
                    #region Adding to LeadProductOrService
                    entDealProductOrServiceList = new List<DealProductOrService>();
                    foreach (LeadDTL leaddtl in entLeadDTLs)
                    {
                        entDealProductOrService = new DealProductOrService();
                        entDealProductOrService.Id = leaddtl.id;
                        entDealProductOrService.ProductOrService = leaddtl.ProductOrService.ToInt32();
                        entDealProductOrService.SlNo = leaddtl.SlNo;
                        entDealProductOrService.ProductID = leaddtl.FK_ProductID;
                        entDealProductOrService.ServiceID = leaddtl.FK_ServiceID;
                        if (entDealProductOrService.ProductOrService == 1)
                        {
                            Product prod = dbCRM.Products.Where(x => x.id == leaddtl.FK_ProductID).SingleOrDefault();
                            entDealProductOrService.Code = prod.Code;
                            entDealProductOrService.Name = prod.Name;
                        }
                        else
                        {
                            Service serv = dbCRM.Services.Where(x => x.id == leaddtl.FK_ServiceID).SingleOrDefault();
                            entDealProductOrService.Code = serv.ServiceCode;
                            entDealProductOrService.Name = serv.ServiceName;
                        }
                        entDealProductOrService.Qty = leaddtl.Qty;
                        entDealProductOrService.ItemNote = leaddtl.ItemNote;
                        entDealProductOrServiceList.Add(entDealProductOrService);
                    }
                    #endregion

                    #region Adding to DealDTLs
                    entDealDTLs = new List<DealDTL>();
                    foreach (DealProductOrService entDealProductOrService in entDealProductOrServiceList)
                    {
                        entDealDTL = new DealDTL();
                        entDealDTL.ModifiedDate = DateTime.Now;
                        entDealDTL.ContextID = iContextID;
                        entDealDTL.SlNo = entDealProductOrService.SlNo;
                        entDealDTL.FK_DealHDRID = entDealHDR.id;
                        entDealDTL.ProductOrService = Convert.ToByte(entDealProductOrService.ProductOrService);
                        if (entDealProductOrService.ProductID != null)
                            entDealDTL.FK_ProductID = entDealProductOrService.ProductID;
                        else
                            entDealDTL.FK_ProductID = null;
                        if (entDealProductOrService.ServiceID != null)
                            entDealDTL.FK_ServiceID = entDealProductOrService.ServiceID;
                        else
                            entDealDTL.FK_ServiceID = null;
                        entDealDTL.Qty = entDealProductOrService.Qty;
                        entDealDTL.ItemNote = entDealProductOrService.ItemNote;
                        entDealDTLs.Add(entDealDTL);
                    }
                    #endregion
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FillPartyDetails(int _PartyID)
        {
            PartyDTL pdtl = dbCRM.PartyDTLs.Where(x => x.FK_PartyID == _PartyID).SingleOrDefault();
            CRMPartyDTL cpdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == _PartyID).SingleOrDefault();
            if (pdtl != null)
            {
                txtAddress1.Text = pdtl.Address1;
                txtAddress2.Text = pdtl.Address2;
                txtAddress3.Text = pdtl.Address3;
                txtCity.Text = pdtl.City;
                txtState.Text = pdtl.State;
                cmbCountry.Text = pdtl.Country;
                txtPostalCode.Text = pdtl.PostalCode;
                txtPhoneNumber.Text = pdtl.TelephoneNumber;
                txtMobileNumber.Text = pdtl.MobileNumber;
                txtEmail.Text = pdtl.Email;
            }
            if (cpdtl != null)
            {
                txtCompany.Text = cpdtl.CompanyName;
                txtSocialMediaNo.Text = cpdtl.SocialMediaNumber;
                txtWebSiteLink.Text = cpdtl.WebsiteLink;
            }
        }
        private void CreateParty()
        {
            Party entParty = new Party();
            PartyDTL entPartyDTL = new PartyDTL();
            CRMPartyDTL entCRMPartyDTL = new CRMPartyDTL();
            ANIHelper3 objHelper = new ANIHelper3();

            entParty.Code = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0, "");
            entParty.Name = entDealHDR.DealOwner;
            AccountLedger entLedger = objHelper.CreateAccount(ref dbCRM, (int)EnContextID.ANI_Party, entParty.Code, entParty.Name, (int)ENAccountGroups.Debtors, GlobalFunctions.CompanyCurrencyID, 1, entParty.Name);
            entParty.FK_Account = entLedger.id;
            entParty.Status = 1;
            entParty.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
            entParty.ExRate = 1;
            entParty.FK_AccountGroupID = (int)ENAccountGroups.Debtors;
            entPartyDTL.PartyGroup = "Debtors";

            entCRMPartyDTL.CompanyName = txtCompany.Text;
            entPartyDTL.Address1 = txtAddress1.Text;
            entPartyDTL.Address2 = txtAddress2.Text;
            entPartyDTL.Address3 = txtAddress3.Text;
            entPartyDTL.City = txtCity.Text;
            entPartyDTL.State = txtState.Text;
            entPartyDTL.Country = cmbCountry.Text;
            entPartyDTL.ShippingCountry = cmbCountry.Text;
            entPartyDTL.PostalCode = txtPostalCode.Text;
            entPartyDTL.TelephoneNumber = txtPhoneNumber.Text;
            entPartyDTL.MobileNumber = cmbMobCCode.Text + txtMobileNumber.Text;
            entCRMPartyDTL.SocialMediaNumber = cmbSMCCode.Text + txtSocialMediaNo.Text;
            entPartyDTL.Email = txtEmail.Text;
            entCRMPartyDTL.WebsiteLink = txtWebSiteLink.Text;
            entPartyDTL.FK_MVOBType = (int)ENMVMTDebitOrCredit.Debit;
            entPartyDTL.OBDate = DateTime.Now;
            entPartyDTL.CreditLimit = 0;
            entPartyDTL.DayLimit = 0;
            entPartyDTL.DueDays = 0;
            entPartyDTL.MinimumBalance = 0;
            entPartyDTL.DiscountPercentage = 0;

            if (entDealHDR.FK_Agent != null)
                entPartyDTL.FK_AgentID = entDealHDR.FK_Agent;
            else
                entPartyDTL.FK_AgentID = null;
            if (entDealHDR.FK_LeadMode != null)
                entCRMPartyDTL.FK_LeadMode = entDealHDR.FK_LeadMode;
            else
                entCRMPartyDTL.FK_LeadMode = null;
            if (entDealHDR.FK_LeadSource != null)
                entCRMPartyDTL.FK_LeadSource = entDealHDR.FK_LeadSource;
            else
                entCRMPartyDTL.FK_LeadSource = null;
            if (entDealHDR.FK_IndustryType != null)
                entCRMPartyDTL.FK_IndustryType = entDealHDR.FK_IndustryType;
            else
                entCRMPartyDTL.FK_IndustryType = null;

            entCRMPartyDTL.FK_DealHDRID = entDealHDR.id;
            entPartyDTL.FK_PartyID = entParty.id;
            entCRMPartyDTL.FK_PartyID = entParty.id;
            dbCRM.Parties.AddObject(entParty);
            dbCRM.PartyDTLs.AddObject(entPartyDTL);
            dbCRM.CRMPartyDTLs.AddObject(entCRMPartyDTL);
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.DealHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
                txtVoucherNo.Items.Clear();
                txtVoucherNo.DataSource = _Vouchers;
                if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                txtVoucherNo.Text = sTempVno;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            dbCRM = atContext3.CreateContext();
            int _id = dbCRM.DealHDRs
                .Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        #endregion

        #region Form Events
        private void radExisting_CheckedChanged(object sender, EventArgs e)
        {
            if (radNewCustomer.Checked)
            {
                txtOwner.Visible = true;
                txtExistingCustomer.Visible = false; 
                txtExistingCustomer.Clear();
                txtExistingCustomer.Tag = null;
                txtExistingCustomer.Visible = false;
                txtOwner.Visible = true;
            }
            else if (radExisting.Checked)
            {
                txtOwner.Visible = false;
                txtExistingCustomer.Visible = true;
                txtOwner.Visible = false;
                txtExistingCustomer.Visible = true;
            }
        }
        private void txtExistingCustomer_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtExistingCustomer.Text != string.Empty)
                {
                    txtOwner.Text = txtExistingCustomer.Text;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radNewCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (radNewCustomer.Checked)
            {
                txtOwner.Visible = true;
                txtExistingCustomer.Visible = false;
                txtOwner.BringToFront();
                txtExistingCustomer.Text = "";
                txtExistingCustomer.Tag = null;
            }
            else if (radExisting.Checked) 
            {
                txtOwner.Visible = false;
                txtExistingCustomer.Visible = true;
                txtExistingCustomer.BringToFront();
            }
        }
        private void txtExistingCustomer_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(txtExistingCustomer.Text + e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtExistingCustomer.Text = frm.SelectedPartyName;
                    txtExistingCustomer.Tag = frm.SelectedPartyID;
                    txtExistingCustomer.SelectAll();
                    FillPartyDetails(frm.SelectedPartyID);
                    e.Handled = true;
                }
                else
                {
                    txtExistingCustomer.Text = "";
                    e.Handled = true;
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
                cmbMobCCode.SelectedValue = cmbCountry.SelectedValue;
                cmbSMCCode.SelectedValue = cmbCountry.SelectedValue;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void txtLeadVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchLeadView frm = new SearchLeadView(txtLeadVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVLeadStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtLeadVoucherNo.Tag = frm.SelectedLeadID;
                    txtLeadVoucherNo.Text = frm.SelectedVoucherNo;
                    txtLeadVoucherNo.SelectAll();
                    e.Handled = true;
                    if (txtLeadVoucherNo.Text != string.Empty)
                    {
                        FillLeadDetails(frm.SelectedLeadID);
                    }
                }
                else
                {
                    txtLeadVoucherNo.Text = "";
                    txtLeadVoucherNo.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(txtParty.Text + e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty.Text = frm.SelectedPartyName;
                    txtParty.Tag = frm.SelectedPartyID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
            {
                dtClosingDate.Visible = true;
            }
            else
            {
                dtClosingDate.Visible = false;
            }
        }
        private void radNone_CheckedChanged(object sender, EventArgs e)
        {
            if (radAgent.Checked)
            {
                cmbAgent.Enabled = lblAgent.Enabled = true;
                txtParty.Tag = null;
                txtParty.Text = string.Empty;
                txtParty.Enabled = lblParty.Enabled = false;
                btnNewParty.Enabled = false; btnNewAgent.Enabled = true;
                PopulateAgent();
            }
            else if (radParty.Checked)
            {
                cmbAgent.Enabled = lblAgent.Enabled = false;
                cmbAgent.SelectedIndex = -1;
                txtParty.Enabled = lblParty.Enabled = true;
                btnNewAgent.Enabled = false; btnNewParty.Enabled = true;
            }
            else
            {
                cmbAgent.Enabled = lblAgent.Enabled = false;
                txtParty.Enabled = lblParty.Enabled = false;
                cmbAgent.SelectedIndex = -1;
                txtParty.Tag = null;
                txtParty.Text = string.Empty;
                btnNewAgent.Enabled = btnNewParty.Enabled = false;
            }
        }
        private void radAgent_CheckedChanged(object sender, EventArgs e)
        {
            if (radAgent.Checked)
            {
                cmbAgent.Enabled = lblAgent.Enabled = true;
                txtParty.Tag = null;
                txtParty.Text = string.Empty;
                txtParty.Enabled = lblParty.Enabled = false;
                btnNewParty.Enabled = false; btnNewAgent.Enabled = true;
                PopulateAgent();
            }
            else if (radParty.Checked)
            {
                cmbAgent.Enabled = lblAgent.Enabled = false;
                cmbAgent.SelectedIndex = -1;
                txtParty.Enabled = lblParty.Enabled = true;
                btnNewAgent.Enabled = false; btnNewParty.Enabled = true;
            }
            else
            {
                cmbAgent.Enabled = lblAgent.Enabled = false;
                txtParty.Enabled = lblParty.Enabled = false;
                cmbAgent.SelectedIndex = -1;
                txtParty.Tag = null;
                txtParty.Text = string.Empty;
                btnNewAgent.Enabled = btnNewParty.Enabled = false;
            }
        }
        private void radParty_CheckedChanged(object sender, EventArgs e)
        {
            if (radAgent.Checked)
            {
                cmbAgent.Enabled = lblAgent.Enabled = true;
                txtParty.Tag = null;
                txtParty.Text = string.Empty;
                txtParty.Enabled = lblParty.Enabled = false;
                btnNewParty.Enabled = false; btnNewAgent.Enabled = true;
                PopulateAgent();
            }
            else if (radParty.Checked)
            {
                cmbAgent.Enabled = lblAgent.Enabled = false;
                cmbAgent.SelectedIndex = -1;
                txtParty.Enabled = lblParty.Enabled = true;
                btnNewAgent.Enabled = false; btnNewParty.Enabled = true;
            }
            else
            {
                cmbAgent.Enabled = lblAgent.Enabled = false;
                txtParty.Enabled = lblParty.Enabled = false;
                cmbAgent.SelectedIndex = -1;
                txtParty.Tag = null;
                txtParty.Text = string.Empty;
                btnNewAgent.Enabled = btnNewParty.Enabled = false;
            }
        }
        private void btnNewDealSource_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.LeadSource;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgDealSource;
                mvView.ShowDialog();
                PopulateDealSource();
                cmbDealSource.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewDealMode_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.LeadMode;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgDealMode;
                mvView.ShowDialog();
                PopulateDealMode();
                cmbDealMode.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewIndustryType_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.IndustryType;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgIndustryType;
                mvView.ShowDialog();
                PopulateIndustryType();
                cmbIndustryType.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewPurposeofDeal_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.PurposeOfLead;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgPurposeOfDeal;
                mvView.ShowDialog();
                PopulateIndustryType();
                cmbIndustryType.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewStage_Click(object sender, EventArgs e)
        {
            try
            {
                StageView frm = new StageView(true);
                frm.Text = MessageKeys.MsgStage;
                frm.ShowDialog();
                PopulateDealStage();
                cmbStage.SelectedValue = frm.CurrentID; 
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewAgent_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    int _contextid = (int)EnContextID.ANI_AgentView;
                    if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
                    {
                        atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                        return;
                    }
                    else
                    {
                        AgentView frm = new AgentView(true);
                        frm.EditButton.Enabled = false;
                        frm.NewButton.Enabled = false;
                        frm.DeleteButton.Enabled = false;
                        frm.SearchButton.Enabled = false;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            if (frm.CurrentAget != null)
                            {
                                PopulateAgent();
                                cmbAgent.SelectedValue = frm.CurrentAget.id;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewParty_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    int _contextid = (int)EnContextID.ANI_Party;
                    if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
                    {
                        atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                        return;
                    }
                    else
                    {
                        atACC.CRM.Masters.PartyView frm = new atACC.CRM.Masters.PartyView(true);
                        frm.EditButton.Enabled = false;
                        frm.NewButton.Enabled = false;
                        frm.DeleteButton.Enabled = false;
                        frm.SearchButton.Enabled = false;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            if (frm.CurrentParty != null)
                            {
                                txtParty.Text = frm.CurrentParty.Name;
                                txtParty.Tag = frm.CurrentParty.id;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewStatus_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.DealStatus;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgDealStatus;
                mvView.ShowDialog();
                PopulateStatus();
                cmbIndustryType.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewRegisteredBy_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateRegisteredBy();
                        cmbRegisteredBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnNewReportTo_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateReportTo();
                        cmbReportTo.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnMiscellaneous_Click(object sender, EventArgs e)
        {
            frmDealMiscellaneous frm = new frmDealMiscellaneous(ref entDealAdditionalHDR);
            frm.ShowDialog();
        }
        private void btnAddProductOrService_Click(object sender, EventArgs e)
        {
            frmDealProductOrService frm = new frmDealProductOrService(ref entDealProductOrServiceList);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (entDealProductOrServiceList.Count == 1)
                {
                    lblProductOrService.Visible = true;
                    DealProductOrService entProductOrService = entDealProductOrServiceList.Where(x => x.SlNo == 1).SingleOrDefault();
                    if (entProductOrService.ProductOrService == 1)
                        lblProductOrService.Text = MessageKeys.MsgProduct + " : " + entProductOrService.Name;
                    else if (entProductOrService.ProductOrService == 2)
                        lblProductOrService.Text = MessageKeys.MsgService + " : " + entProductOrService.Name;
                }
                else
                {
                    lblProductOrService.Visible = false;
                    lblProductOrService.Text = "";
                }
                #region Adding to DealDTLs
                entDealDTLs = new List<DealDTL>();
                foreach (DealProductOrService entDealProductOrService in entDealProductOrServiceList.Where(x => x.ProductID != null || x.ServiceID != null).ToList())
                {
                    entDealDTL = new DealDTL();
                    entDealDTL.ModifiedDate = DateTime.Now;
                    entDealDTL.ContextID = iContextID;
                    entDealDTL.SlNo = entDealProductOrService.SlNo;
                    entDealDTL.FK_DealHDRID = entDealHDR.id;
                    entDealDTL.ProductOrService = Convert.ToByte(entDealProductOrService.ProductOrService);
                    if (entDealProductOrService.ProductID != null)
                        entDealDTL.FK_ProductID = entDealProductOrService.ProductID;
                    else
                        entDealDTL.FK_ProductID = null;
                    if (entDealProductOrService.ServiceID != null)
                        entDealDTL.FK_ServiceID = entDealProductOrService.ServiceID;
                    else
                        entDealDTL.FK_ServiceID = null;
                    entDealDTL.Qty = entDealProductOrService.Qty;
                    entDealDTL.ItemNote = entDealProductOrService.ItemNote;
                    entDealDTLs.Add(entDealDTL);
                }
                #endregion
            }
        }
        #endregion

        #region Framework Events
        private void frmNewDeal_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = true;
                SettingsButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmNewDeal_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtLeadVoucherNo.Focus(); 
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmNewDeal_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtLeadVoucherNo.Focus(); 
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmNewDeal_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtDealName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealName, MessageKeys.MsgNameMustBeEntered);
                    txtDealName.Focus();
                    return false;
                }
                if (txtOwner.Text.Trim() == string.Empty && radNewCustomer.Checked)
                {
                    errProvider.SetError(txtOwner, MessageKeys.MsgCustomerNameMustBeEntered);
                    txtOwner.Focus();
                    return false;
                }
                if (txtExistingCustomer.Text.Trim() == string.Empty && radExisting.Checked)  
                {
                    errProvider.SetError(txtExistingCustomer, MessageKeys.MsgPartyMustBeSelected);
                    txtExistingCustomer.Focus();
                    return false;
                }
                if (txtMobileNumber.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtMobileNumber, MessageKeys.MsgMobileNumberMustBeEntered);
                    txtCompany.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobileNumber.Text))
                {
                    errProvider.SetError(txtMobileNumber, MessageKeys.MsgInvalidMobileNumber);
                    txtMobileNumber.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    txtEmail.Focus();
                    return false;
                }
                if (cmbDealMode.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDealMode, MessageKeys.MsgDealModeMustBeChosen);
                    cmbDealMode.Focus();
                    return false;
                }
                if (cmbDealSource.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDealSource, MessageKeys.MsgDealSourceMustBeChosen);
                    cmbDealSource.Focus();
                    return false;
                }
                if (cmbStage.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbStage, MessageKeys.MsgStageMustBeChosen);
                    cmbStage.Focus();
                    return false;
                }
                if (cmbRegisteredBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
                    return false;
                }
                if (dtOpenDate.Value < dtVoucherDate.Value) 
                {
                    errProvider.SetError(dtOpenDate, MessageKeys.MsgVocherDateShouldBeLessThanPeriodFromDate);
                    dtOpenDate.Focus();
                    return false;
                }
                if (radAgent.Checked == true && cmbAgent.Text == string.Empty)
                {
                    errProvider.SetError(cmbAgent, MessageKeys.MsgAgent + " " + MessageKeys.MsgMustbeSelected);
                    cmbAgent.Focus();
                    return false;
                }
                if (radParty.Checked == true && txtParty.Text == string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                    txtParty.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool frmNewDeal_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entDealHDR = new DealHDR();
                    entDealHDR.CreatedDate = DateTime.Now;
                    entDealAdditionalHDR.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_DealHDR
                entDealHDR.ModifiedDate = DateTime.Now;
                entDealHDR.ContextID = (int)EnContextID.CRM_frmNewDeal;
                entDealHDR.LocationID = GlobalFunctions.LoginLocationID;
                entDealHDR.LoginUserID = GlobalFunctions.LoginUserID;
                if (txtLeadVoucherNo.Tag.ToInt32() != 0 && txtLeadVoucherNo.Tag != null)
                {
                    entDealHDR.FK_LeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                }
                else
                {
                    entDealHDR.FK_LeadHDRID = null;
                }
                
                entDealHDR.VoucherNo = txtVoucherNo.Text;
                entDealHDR.VoucherDate = dtVoucherDate.Value;
                entDealHDR.FK_Salutation = cmbSalutation.SelectedValue.ToInt32();
                entDealHDR.DealName = txtDealName.Text;
                entDealHDR.DealOwner = txtOwner.Text;
                if (txtExistingCustomer.Tag != null && txtExistingCustomer.Tag.ToInt32() != 0)
                {
                    entDealHDR.FK_PartyID = txtExistingCustomer.Tag.ToInt32();
                }
                else
                {
                    entDealHDR.FK_PartyID = null;
                }
                if (cmbDealSource.SelectedValue.ToInt32() != null && cmbDealSource.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_LeadSource = cmbDealSource.SelectedValue.ToInt32();
                if (cmbDealMode.SelectedValue.ToInt32() != null && cmbDealMode.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_LeadMode = cmbDealMode.SelectedValue.ToInt32();
                if (cmbIndustryType.SelectedValue.ToInt32() != null && cmbIndustryType.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_IndustryType = cmbIndustryType.SelectedValue.ToInt32();
                if (cmbPurposeOfDeal.SelectedValue.ToInt32() != null && cmbPurposeOfDeal.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_PurposeOfLead = cmbPurposeOfDeal.SelectedValue.ToInt32();
                if (cmbStage.SelectedValue.ToInt32() != null && cmbStage.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_Stage = cmbStage.SelectedValue.ToInt32();
                if (cmbAgent.SelectedValue.ToInt32() != null && cmbAgent.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_Agent = cmbAgent.SelectedValue.ToInt32();
                    else
                    entDealHDR.FK_Agent = null;
                if (txtParty.Tag != null && txtParty.Tag.ToInt32() != 0)
                    entDealHDR.FK_ReferenceParty = txtParty.Tag.ToInt32();
                    else
                    entDealHDR.FK_ReferenceParty = null;
                if (cmbStatus.SelectedValue.ToInt32() != null && cmbStatus.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_DealStatus = cmbStatus.SelectedValue.ToInt32();
                if (cmbRegisteredBy.SelectedValue.ToInt32() != null && cmbRegisteredBy.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                if (cmbReportTo.SelectedValue.ToInt32() != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                    entDealHDR.FK_ReportTo = cmbReportTo.SelectedValue.ToInt32();
                entDealHDR.QuotedAmount = txtQuotedAmount.Value;
                entDealHDR.ExpectedRevenue = txtExpectedRevenue.Value;
                entDealHDR.Discount = txtDiscount.Value;
                entDealHDR.OpenDate = dtOpenDate.Value;
                if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
                {
                    entDealHDR.ClosingDate = dtClosingDate.Value;
                }
                else
                {
                    entDealHDR.ClosingDate = null;
                }
                entDealHDR.RatingOfDeal = Convert.ToByte(ratDeal.Rating);
                entDealHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entDealHDR.Cancelled = false;
                if (NewRecord)
                {
                    if (cmbReportTo.SelectedValue != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                        entDealHDR.FK_HandledOrClosedBy = cmbReportTo.SelectedValue.ToInt32();
                    else
                        entDealHDR.FK_HandledOrClosedBy = cmbRegisteredBy.SelectedValue.ToInt32();
                }
                else
                {
                    entDealHDR.FK_HandledOrClosedBy = lblHandledOrClosedBy.Tag.ToInt32();
                }
                #endregion

                #region Save Data into TB_CRM_DealAdditionalHDR
                entDealAdditionalHDR.FK_DealHDRID = entDealHDR.id;
                entDealAdditionalHDR.ModifiedDate = DateTime.Now;
                entDealAdditionalHDR.ContextID = iContextID;
                entDealAdditionalHDR.CompanyName = txtCompany.Text;
                entDealAdditionalHDR.Address1 = txtAddress1.Text;
                entDealAdditionalHDR.Address2 = txtAddress2.Text;
                entDealAdditionalHDR.Address3 = txtAddress3.Text;
                entDealAdditionalHDR.City = txtCity.Text;
                entDealAdditionalHDR.State = txtState.Text;
                entDealAdditionalHDR.Country = cmbCountry.Text;
                entDealAdditionalHDR.PostalCode = txtPostalCode.Text;
                entDealAdditionalHDR.Phone = txtPhoneNumber.Text;
                entDealAdditionalHDR.MobileCountryCode = cmbMobCCode.Text.Trim();
                entDealAdditionalHDR.MobileNumber = txtMobileNumber.Text;
                entDealAdditionalHDR.SocialMediaCountryCode = cmbSMCCode.Text.Trim();
                entDealAdditionalHDR.SocialMediaNumber = txtSocialMediaNo.Text;
                entDealAdditionalHDR.Email = txtEmail.Text;
                entDealAdditionalHDR.WebsiteLink = txtWebSiteLink.Text;

                #endregion

                #region Removing Deleted LeadDTL
                var p1 = entOldDealDTLs.Select(x => new { id = x.id });
                var p2 = entDealDTLs.Select(y => new { id = y.id });
                var deleted = p1.Except(p2);
                foreach (var deletedItem in deleted)
                {
                    DealDTL del = entOldDealDTLs.Where(x => x.id == deletedItem.id).First();
                    dbCRM.DealDTLs.DeleteObject(del);
                }
                #endregion

                #region Adding or Updating Product/ServiceDetail
                foreach (DealDTL entDealDTL in entDealDTLs)
                {
                    if (entDealDTL.id == 0)
                    {
                        entDealDTL.CreatedDate = DateTime.Now;
                        dbCRM.DealDTLs.AddObject(entDealDTL);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entDealDTL, System.Data.EntityState.Modified);
                    }
                }
                #endregion

                #region Update Lead Status
                if (txtLeadVoucherNo.Tag != null && txtLeadVoucherNo.Tag.ToInt32() != 0 && NewRecord)
                {
                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entDealHDR.FK_LeadHDRID).SingleOrDefault();
                    entLeadHDR.FK_LeadStatus = (int)atACC.CRM.ORM.ENMVLeadStatus.Close;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                }
                #endregion

                #region Create Party
                if (entDealHDR.FK_PartyID == null && cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
                {
                    CRMPartyDTL pty = dbCRM.CRMPartyDTLs.Where(x => x.FK_DealHDRID == entDealHDR.id).SingleOrDefault();
                    if (pty == null)
                    {
                        CreateParty();
                    }
                }
                #endregion

                if (NewRecord)
                {
                    dbCRM.DealHDRs.AddObject(entDealHDR);
                    dbCRM.DealAdditionalHDRs.AddObject(entDealAdditionalHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealAdditionalHDR, EntityState.Modified);
                }
                dbCRM.SaveChanges();
                CRMGlobalProperties.RefreshDashboard = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_DealVoucherNo"))
                    {
                        return frmNewDeal_atSaveClick(source, e);
                    }
                }
                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmNewDeal_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginDeal)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginDeal)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginDeal)
                {
                    SendSMS();
                }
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
        private void frmNewDeal_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entDealHDRs = dbCRM.DealHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entDealHDRs.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Name = x.DealName,
                    Customer = x.DealOwner
                }).OrderByDescending(x => x.id);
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
            dbCRM = atContext3.CreateContext();
            entDealHDR = dbCRM.DealHDRs.Where(x => x.id == ID).SingleOrDefault();
            entDealAdditionalHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == ID).SingleOrDefault();
            if (entDealHDR != null)
            {
                #region DealHDR
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entDealHDR.FK_LeadHDRID).SingleOrDefault();
                if (entLeadHDR != null)
                {
                    txtLeadVoucherNo.Text = entLeadHDR.VoucherNo;
                    txtLeadVoucherNo.Tag = entLeadHDR.id;
                }
                txtVoucherNo.Text = entDealHDR.VoucherNo;
                dtVoucherDate.Value = entDealHDR.VoucherDate;
                cmbSalutation.SelectedValue = entDealHDR.FK_Salutation.ToInt32();
                txtDealName.Text = entDealHDR.DealName;
                txtOwner.Text = entDealHDR.DealOwner;
                if (entDealHDR.FK_PartyID != null)
                {
                    radExisting.Checked = true;
                    Party pty = dbCRM.Parties.Where(x => x.id == entDealHDR.FK_PartyID).SingleOrDefault();
                    txtExistingCustomer.Text = pty.Name;
                    txtExistingCustomer.Tag = pty.id;
                }
                else
                {
                    radNewCustomer.Checked = true;
                    txtExistingCustomer.Text = string.Empty;
                    txtExistingCustomer.Tag = null;
                }
                if (entDealHDR.FK_LeadSource != null)
                {
                    cmbDealSource.SelectedValue = entDealHDR.FK_LeadSource.ToString().ToInt32();
                }
                else
                {
                    cmbDealSource.SelectedValue = 0;
                }
                if (entDealHDR.FK_LeadMode != null)
                {
                    cmbDealMode.SelectedValue = entDealHDR.FK_LeadMode.ToString().ToInt32();
                }
                else
                {
                    cmbDealMode.SelectedValue = 0;
                }
                if (entDealHDR.FK_IndustryType != null)
                {
                    cmbIndustryType.SelectedValue = entDealHDR.FK_IndustryType.ToString().ToInt32();
                }
                else
                {
                    cmbIndustryType.SelectedValue = 0;
                }
                if (entDealHDR.FK_PurposeOfLead != null)
                {
                    cmbPurposeOfDeal.SelectedValue = entDealHDR.FK_PurposeOfLead.ToString().ToInt32();
                }
                else
                {
                    cmbPurposeOfDeal.SelectedValue = 0;
                }
                if (entDealHDR.FK_Agent == null && entDealHDR.FK_ReferenceParty == null)
                {
                    radNone.Checked = true;
                }
                else
                {
                    if (entDealHDR.FK_Agent != null)
                    {
                        radAgent.Checked = true;
                        cmbAgent.SelectedValue = entDealHDR.FK_Agent.ToString().ToInt32();
                    }
                    else
                    {
                        cmbAgent.SelectedIndex = -1;
                    }
                    if (entDealHDR.FK_ReferenceParty != null)
                    {
                        radParty.Checked = true;
                        Party pty = dbCRM.Parties.Where(x => x.id == entDealHDR.FK_ReferenceParty).SingleOrDefault();
                        txtParty.Text = pty.Name;
                        txtParty.Tag = pty.id;
                    }
                    else
                    {
                        txtParty.Text = string.Empty;
                        txtParty.Tag = null;
                    }
                }
                txtQuotedAmount.Value = entDealHDR.QuotedAmount.ToDecimal();
                txtDiscount.Value = entDealHDR.Discount.ToDecimal();
                txtExpectedRevenue.Value = entDealHDR.ExpectedRevenue.ToDecimal();
                dtOpenDate.Value = entDealHDR.OpenDate.ToDateTime();
                if (entDealHDR.ClosingDate != null)
                {
                    dtClosingDate.Value = entDealHDR.ClosingDate.ToDateTime();
                }
                else
                {
                    dtClosingDate.Value = DateTime.Now;
                }
                if (entDealHDR.FK_Stage != null) 
                {
                    cmbStage.SelectedValue = entDealHDR.FK_Stage.ToInt32();
                }
                else
                {
                    cmbStage.SelectedValue = 0;
                }
                if (entDealHDR.RatingOfDeal != null)
                {
                    ratDeal.Rating = entDealHDR.RatingOfDeal.ToInt32();
                }
                else
                {
                    ratDeal.Rating = 0;
                }
                cmbStatus.SelectedValue = entDealHDR.FK_DealStatus.ToString().ToInt32();
                cmbRegisteredBy.SelectedValue = entDealHDR.FK_RegisteredBy.ToString().ToInt32();
                if (entDealHDR.FK_ReportTo != null)
                {
                    cmbReportTo.SelectedValue = entDealHDR.FK_ReportTo.ToString().ToInt32();
                }
                else
                {
                    cmbReportTo.SelectedIndex = -1;
                }
                if (entDealHDR.FK_HandledOrClosedBy != null)
                {
                    string empname = dbCRM.Employees.Where(x => x.id == entDealHDR.FK_HandledOrClosedBy).SingleOrDefault().Name;
                    lblHandledOrClosedBy.Visible = true;
                    lblHandledOrClosedBy.Tag = entDealHDR.FK_HandledOrClosedBy;
                    if (entDealHDR.FK_DealStatus == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
                        lblHandledOrClosedBy.Text = MessageKeys.MsgClosedBy + " " + empname;
                    else
                        lblHandledOrClosedBy.Text = MessageKeys.MsgHandledBy + " " + empname;
                }
                else
                {
                    lblHandledOrClosedBy.Name = "";
                    lblHandledOrClosedBy.Tag = null;
                    lblHandledOrClosedBy.Visible = false;
                }
                #endregion

                #region DealAdditionalHDR
                txtCompany.Text = entDealAdditionalHDR.CompanyName;
                txtAddress1.Text = entDealAdditionalHDR.Address1;
                txtAddress2.Text = entDealAdditionalHDR.Address2;
                txtAddress3.Text = entDealAdditionalHDR.Address3;
                txtCity.Text = entDealAdditionalHDR.City;
                txtState.Text = entDealAdditionalHDR.State;
                cmbCountry.Text = entDealAdditionalHDR.Country;
                txtPostalCode.Text = entDealAdditionalHDR.PostalCode;
                txtPhoneNumber.Text = entDealAdditionalHDR.Phone;
                if (entDealAdditionalHDR.MobileCountryCode != null)
                    cmbMobCCode.Text = entDealAdditionalHDR.MobileCountryCode;
                txtMobileNumber.Text = entDealAdditionalHDR.MobileNumber;
                if (entDealAdditionalHDR.SocialMediaCountryCode != null)
                    cmbSMCCode.Text = entDealAdditionalHDR.SocialMediaCountryCode;
                txtSocialMediaNo.Text = entDealAdditionalHDR.SocialMediaNumber;
                txtEmail.Text = entDealAdditionalHDR.Email;
                txtWebSiteLink.Text = entDealAdditionalHDR.WebsiteLink;
                #endregion

                #region DealDTL
                entDealDTLs = new List<DealDTL>(); entOldDealDTLs = new List<DealDTL>();
                entDealProductOrServiceList = new List<DealProductOrService>();
                entDealDTLs = dbCRM.DealDTLs.Where(x => x.FK_DealHDRID == entDealHDR.id).ToList();
                entOldDealDTLs = new List<DealDTL>(entDealDTLs);
                if (entDealDTLs.Count > 0)
                {
                    foreach (DealDTL Dealdtl in entDealDTLs)
                    {
                        entDealProductOrService = new DealProductOrService();
                        entDealProductOrService.Id = Dealdtl.id;
                        entDealProductOrService.DealHDRID = Dealdtl.FK_DealHDRID;
                        entDealProductOrService.ProductOrService = Dealdtl.ProductOrService.ToInt32();
                        entDealProductOrService.SlNo = Dealdtl.SlNo;
                        entDealProductOrService.ProductID = Dealdtl.FK_ProductID;
                        entDealProductOrService.ServiceID = Dealdtl.FK_ServiceID;
                        if (entDealProductOrService.ProductOrService == 1)
                        {
                            Product prod = dbCRM.Products.Where(x => x.id == Dealdtl.FK_ProductID).SingleOrDefault();
                            entDealProductOrService.Code = prod.Code;
                            entDealProductOrService.Name = prod.Name;
                        }
                        else
                        {
                            Service serv = dbCRM.Services.Where(x => x.id == Dealdtl.FK_ServiceID).SingleOrDefault();
                            entDealProductOrService.Code = serv.ServiceCode;
                            entDealProductOrService.Name = serv.ServiceName;
                        }
                        entDealProductOrService.Qty = Dealdtl.Qty;
                        entDealProductOrService.ItemNote = Dealdtl.ItemNote;
                        entDealProductOrServiceList.Add(entDealProductOrService);
                    }
                }
                if (entDealProductOrServiceList.Count == 1)
                {
                    lblProductOrService.Visible = true;
                    DealProductOrService entProductOrService = entDealProductOrServiceList.Where(x => x.SlNo == 1).SingleOrDefault();
                    if (entProductOrService.ProductOrService == 1)
                        lblProductOrService.Text = MessageKeys.MsgProduct + " : " + entProductOrService.Name;
                    else
                        lblProductOrService.Text = MessageKeys.MsgService + " : " + entProductOrService.Name;
                }
                else
                {
                    lblProductOrService.Visible = false;
                    lblProductOrService.Text = "";
                }
                #endregion
            }
        }
        private bool frmNewDeal_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mDeal = new { id = 0, VoucherNo = "", Name = "", Customer = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mDeal).id);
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
        private bool frmNewDeal_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entDealHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void frmNewDeal_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                if (radAgent.Checked)
                {
                    cmbAgent.Enabled = lblAgent.Enabled = true;
                    txtParty.Tag = null;
                    txtParty.Text = string.Empty;
                    txtParty.Enabled = lblParty.Enabled = false;
                    btnNewParty.Enabled = false; btnNewAgent.Enabled = true;
                }
                else if (radParty.Checked)
                {
                    cmbAgent.Enabled = lblAgent.Enabled = false;
                    cmbAgent.SelectedIndex = -1;
                    txtParty.Enabled = lblParty.Enabled = true;
                    btnNewAgent.Enabled = false; btnNewParty.Enabled = true;
                }
                else
                {
                    cmbAgent.Enabled = lblAgent.Enabled = false;
                    txtParty.Enabled = lblParty.Enabled = false;
                    cmbAgent.SelectedIndex = -1;
                    txtParty.Tag = null;
                    txtParty.Text = string.Empty;
                    btnNewAgent.Enabled = btnNewParty.Enabled = false;
                }
                txtLeadVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmNewDeal_atPrint(object source)
        {
            try
            {
                if (entDealHDR.id == 0) 
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM New Deal", entDealHDR.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmNewDeal_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entDealHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entDealHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                    dbCRM.SaveChanges();
                }
                else
                {
                    foreach (DealDTL entDealDTL in entDealDTLs)
                    {
                        dbCRM.DealDTLs.DeleteObject(entDealDTL);
                    }
                    dbCRM.DeleteObject(entDealAdditionalHDR);
                    dbCRM.DeleteObject(entDealHDR);
                    dbCRM.SaveChanges();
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
        private void frmNewDeal_atAfterDelete(object source)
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
