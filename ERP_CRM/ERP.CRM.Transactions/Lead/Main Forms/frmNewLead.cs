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
    public partial class frmNewLead : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        LeadHDR entLeadHDR;
        LeadAdditionalHDR entLeadAdditionalHDR;
        LeadDTL entLeadDTL;
        List<LeadHDR> entLeadHDRs;
        List<LeadDTL> entLeadDTLs;
        List<LeadDTL> entOldLeadDTLs;
        List<LeadProductOrService> entLeadProductOrServiceList;
        LeadProductOrService entLeadProductOrService;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmNewLead()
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
                if (entLeadHDR != null && entLeadHDR.id != null && entLeadHDR.id != 0)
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
                    string sExportPath = Application.StartupPath + "\\Temp\\NewLead_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.Lead;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@LeadName@", txtName.Text)
                    .Replace("@LeadOwner@", txtOwner.Text)
                    .Replace("@CompanyName@", txtCompany.Text)
                    .Replace("@LeadSource@", cmbLeadSource.Text)
                    .Replace("@LeadMode@", cmbLeadMode.Text)
                    .Replace("@LeadStatus@", cmbStatus.Text)
                    .Replace("@LeadRegisteredBy@", cmbRegisteredBy.Text)
                    .Replace("@Agent@", cmbAgent.Text)
                    .Replace("@ReferenceParty@", txtParty.Text)
                    .Replace("@Remarks@", txtRemarks.Text);

                    _mailHelper.sSubject = MessageKeys.MsgLead + ", " + MessageKeys.MsgVoucherNumber + " : " + txtVoucherNo.Text;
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
                    if (entLeadHDR.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                        printInvoice.PrintOut("CRM New Lead", entLeadHDR.id, 0, true, sExportPath);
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
                errProvider.SetError(txtOwner, MessageKeys.MsgMobileNumberMustBeEntered);
                return false;
            }
            if (entLeadHDR == null || entLeadHDR.id == null || entLeadHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                if (txtOwner.Text.Trim() == "") { return false; } 
                if (txtMobileNumber.Text.Trim() == "") { return false; } 
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.Lead;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@LeadName@", txtName.Text);
                sMessage = sMessage.Replace("@LeadOwner@", txtOwner.Text);
                sMessage = sMessage.Replace("@CompanyName@", txtCompany.Text);
                sMessage = sMessage.Replace("@LeadSource@", cmbLeadSource.Text);
                sMessage = sMessage.Replace("@LeadMode@", cmbLeadMode.Text);
                sMessage = sMessage.Replace("@LeadStatus@", cmbStatus.Text);
                sMessage = sMessage.Replace("@LeadRegisteredBy@", cmbRegisteredBy.Text);
                sMessage = sMessage.Replace("@Agent@", cmbAgent.Text);
                sMessage = sMessage.Replace("@ReferenceParty@", txtParty.Text);
                sMessage = sMessage.Replace("@Remarks@", txtRemarks.Text);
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
        private void PopulateLeadSource()
        {
            try
            {
                cmbLeadSource.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbLeadSource.ValueMember = "id";
                cmbLeadSource.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource)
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
        private void PopulateLeadMode()
        {
            try
            {
                cmbLeadMode.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbLeadMode.ValueMember = "id";
                cmbLeadMode.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode)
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
        private void PopulatePurposeOfLead()
        {
            try
            {
                cmbPurposeOfLead.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbPurposeOfLead.ValueMember = "id";
                cmbPurposeOfLead.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.PurposeOfLead)
                    .OrderBy(x => x.id).ToList();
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
                objLib.fnFillCombo(ref cmbAgent,entAgents,"Name","id");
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
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadStatus)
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
                objLib.fnFillCombo(ref cmbReportTo, entEmployees.OrderBy(x=>x.id).ToList(), "Name", "id");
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

                PopulateCountryCode();

                #region Country
                cmbCountry.DisplayMember = "Description";
                cmbCountry.ValueMember = "id";
                cmbCountry.DataSource = dbCRM.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                #endregion

                #region Lead Source
                PopulateLeadSource();
                #endregion

                #region Lead Mode
                PopulateLeadMode();
                #endregion

                #region Industry Type
                PopulateIndustryType();
                #endregion

                #region Purpose Of Lead
                PopulatePurposeOfLead();
                #endregion

                #region Status
                PopulateStatus();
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
               txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMNewLead, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entLeadHDR = new LeadHDR();
            entLeadAdditionalHDR = new LeadAdditionalHDR();
            entLeadProductOrServiceList = new List<LeadProductOrService>();
            entLeadDTLs = new List<LeadDTL>();
            entOldLeadDTLs = new List<LeadDTL>();
            radNone.Checked = true;
            ratLead.Rating = 0;
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            lblProductOrService.Visible = false; lblProductOrService.Text = "";
            lblHandledOrClosedBy.Name = ""; lblHandledOrClosedBy.Tag = null;
            lblHandledOrClosedBy.Visible = false;
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            radNewCustomer.Checked = true;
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
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.LeadHDRs.OrderByDescending(x => x.id)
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
            int _id = dbCRM.LeadHDRs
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
        private void frmNewLead_Load(object sender, EventArgs e)
        {
            txtName.Focus();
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
        private void radExisting_CheckedChanged(object sender, EventArgs e)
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
        private void radNone_CheckedChanged(object sender, EventArgs e)
        {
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
        private void btnNewLeadSource_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.LeadSource;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgLeadSource;
                mvView.ShowDialog();
                PopulateLeadSource();
                cmbLeadSource.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewLeadMode_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.LeadMode;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgLeadMode;
                mvView.ShowDialog();
                PopulateLeadMode();
                cmbLeadMode.SelectedValue = mvView.CurrentID;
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
        private void btnNewPurposeofLead_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.PurposeOfLead;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgPurposeOfLead;
                mvView.ShowDialog();
                PopulatePurposeOfLead();
                cmbIndustryType.SelectedValue = mvView.CurrentID;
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
                int MasterType = (int)ENCRMMasterType.LeadStatus;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgLeadStatus;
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
            frmLeadMiscellaneous frm = new frmLeadMiscellaneous(ref entLeadAdditionalHDR);
            frm.ShowDialog();
        }
        private void btnAddProductOrService_Click(object sender, EventArgs e)
        {
            frmLeadProductOrService frm = new frmLeadProductOrService(ref entLeadProductOrServiceList);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (entLeadProductOrServiceList.Count == 1)
                {
                    lblProductOrService.Visible = true;
                    LeadProductOrService entProductOrService = entLeadProductOrServiceList.Where(x => x.SlNo == 1).SingleOrDefault();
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
                #region Adding to LeadDTLs
                entLeadDTLs = new List<LeadDTL>();
                foreach (LeadProductOrService entLeadProductOrService in entLeadProductOrServiceList.Where(x=>x.ProductID != null || x.ServiceID != null).ToList())
                {
                    entLeadDTL = new LeadDTL();
                    entLeadDTL.ModifiedDate = DateTime.Now;
                    entLeadDTL.ContextID = iContextID;
                    entLeadDTL.SlNo = entLeadProductOrService.SlNo;
                    entLeadDTL.FK_LeadHDRID = entLeadHDR.id;
                    entLeadDTL.ProductOrService = Convert.ToByte(entLeadProductOrService.ProductOrService);
                    if (entLeadProductOrService.ProductID != null)
                        entLeadDTL.FK_ProductID = entLeadProductOrService.ProductID;
                    else
                        entLeadDTL.FK_ProductID = null;
                    if (entLeadProductOrService.ServiceID != null)
                        entLeadDTL.FK_ServiceID = entLeadProductOrService.ServiceID;
                    else
                        entLeadDTL.FK_ServiceID = null;
                    entLeadDTL.Qty = entLeadProductOrService.Qty;
                    entLeadDTL.ItemNote = entLeadProductOrService.ItemNote;
                    entLeadDTLs.Add(entLeadDTL);
                }
                #endregion
            }

        }
        #endregion

        #region Framework events
        private void frmNewLead_atInitialise()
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
        private void frmNewLead_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmNewLead_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmNewLead_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    txtName.Focus();
                    return false;
                }
                if (txtOwner.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtOwner, MessageKeys.MsgCustomerNameMustBeEntered);
                    txtOwner.Focus();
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
                if (cmbRegisteredBy.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
                    return false;
                }
                if (cmbLeadMode.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbLeadMode, MessageKeys.MsgLeadModeMustBeChosen);
                    cmbLeadMode.Focus();
                    return false;
                }
                if (cmbLeadSource.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbLeadSource, MessageKeys.MsgLeadSourceMustBeChosen);
                    cmbLeadSource.Focus();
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
        private bool frmNewLead_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entLeadHDR = new LeadHDR();
                    entLeadHDR.CreatedDate = DateTime.Now;
                    entLeadAdditionalHDR.CreatedDate = DateTime.Now;
                }

                #region Save Data into TB_CRM_LeadHDR
                entLeadHDR.ModifiedDate = DateTime.Now;
                entLeadHDR.ContextID = (int)EnContextID.CRM_frmNewLead;
                entLeadHDR.LocationID = GlobalFunctions.LoginLocationID;
                entLeadHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entLeadHDR.VoucherNo = txtVoucherNo.Text;
                entLeadHDR.VoucherDate = dtVoucherDate.Value;
                entLeadHDR.FK_Salutation = cmbSalutation.SelectedValue.ToInt32();
                entLeadHDR.LeadName = txtName.Text;
                entLeadHDR.LeadOwner = txtOwner.Text;
                if (txtExistingCustomer.Tag != null && txtExistingCustomer.Tag.ToInt32() != 0)
                {
                    entLeadHDR.FK_PartyID = txtExistingCustomer.Tag.ToInt32();
                }
                else
                {
                    entLeadHDR.FK_PartyID = null;
                }
                if (cmbLeadSource.SelectedValue.ToInt32() != null && cmbLeadSource.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_LeadSource = cmbLeadSource.SelectedValue.ToInt32();
                if (cmbLeadMode.SelectedValue.ToInt32() != null && cmbLeadMode.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_LeadMode = cmbLeadMode.SelectedValue.ToInt32();
                if (cmbIndustryType.SelectedValue.ToInt32() != null && cmbIndustryType.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_IndustryType = cmbIndustryType.SelectedValue.ToInt32();
                if (cmbPurposeOfLead.SelectedValue.ToInt32() != null && cmbPurposeOfLead.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_PurposeOfLead = cmbPurposeOfLead.SelectedValue.ToInt32();
                if (cmbAgent.SelectedValue.ToInt32() != null && cmbAgent.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_Agent = cmbAgent.SelectedValue.ToInt32();
                if (txtParty.Tag != null && txtParty.Tag.ToInt32() != 0)
                    entLeadHDR.FK_ReferenceParty = txtParty.Tag.ToInt32();
                if (cmbStatus.SelectedValue.ToInt32() != null && cmbStatus.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_LeadStatus = cmbStatus.SelectedValue.ToInt32();
                if (cmbRegisteredBy.SelectedValue.ToInt32() != null && cmbRegisteredBy.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                if (cmbReportTo.SelectedValue.ToInt32() != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                    entLeadHDR.FK_ReportTo = cmbReportTo.SelectedValue.ToInt32();
                entLeadHDR.RatingOfLead = Convert.ToByte(ratLead.Rating);
                entLeadHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entLeadHDR.Cancelled = false;
                if (NewRecord)
                {
                    if (cmbReportTo.SelectedValue != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                        entLeadHDR.FK_HandledOrClosedBy = cmbReportTo.SelectedValue.ToInt32();
                    else
                        entLeadHDR.FK_HandledOrClosedBy = cmbRegisteredBy.SelectedValue.ToInt32();
                }
                else
                {
                    entLeadHDR.FK_HandledOrClosedBy = lblHandledOrClosedBy.Tag.ToInt32();
                }
                #endregion

                #region Save Data into TB_CRM_LeadAdditionalHDR
                entLeadAdditionalHDR.FK_LeadHDRID = entLeadHDR.id;
                entLeadAdditionalHDR.ModifiedDate = DateTime.Now;
                entLeadAdditionalHDR.ContextID = iContextID;
                entLeadAdditionalHDR.CompanyName = txtCompany.Text;
                entLeadAdditionalHDR.Address1 = txtAddress1.Text;
                entLeadAdditionalHDR.Address2 = txtAddress2.Text;
                entLeadAdditionalHDR.Address3 = txtAddress3.Text;
                entLeadAdditionalHDR.City = txtCity.Text;
                entLeadAdditionalHDR.State = txtState.Text;
                entLeadAdditionalHDR.Country = cmbCountry.Text;
                entLeadAdditionalHDR.PostalCode = txtPostalCode.Text;
                entLeadAdditionalHDR.Phone = txtPhoneNumber.Text;
                entLeadAdditionalHDR.MobileCountryCode = cmbMobCCode.Text.Trim();
                entLeadAdditionalHDR.MobileNumber = txtMobileNumber.Text;
                entLeadAdditionalHDR.SocialMediaCountryCode = cmbSMCCode.Text.Trim();
                entLeadAdditionalHDR.SocialMediaNumber = txtSocialMediaNo.Text;
                entLeadAdditionalHDR.Email = txtEmail.Text;
                entLeadAdditionalHDR.WebsiteLink = txtWebSiteLink.Text;
                entLeadAdditionalHDR.Remarks = txtRemarks.Text;
                #endregion

                #region Removing Deleted LeadDTL
                var p1 = entOldLeadDTLs.Select(x => new { id = x.id });
                var p2 = entLeadDTLs.Select(y => new { id = y.id });
                var deleted = p1.Except(p2);
                foreach (var deletedItem in deleted)
                {
                    LeadDTL del = entOldLeadDTLs.Where(x => x.id == deletedItem.id).First();
                    dbCRM.LeadDTLs.DeleteObject(del);
                }
                #endregion
                
                #region Adding or Updating Product/ServiceDetail
                foreach (LeadDTL entLeadDTL in entLeadDTLs)
                {
                    if (entLeadDTL.id == 0)
                    {
                        entLeadDTL.CreatedDate = DateTime.Now;
                        dbCRM.LeadDTLs.AddObject(entLeadDTL);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entLeadDTL, System.Data.EntityState.Modified);
                    }
                }
                #endregion

                if (NewRecord)
                {
                    dbCRM.LeadHDRs.AddObject(entLeadHDR);
                    dbCRM.LeadAdditionalHDRs.AddObject(entLeadAdditionalHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadAdditionalHDR, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_LeadVoucherNo"))
                    {
                        return frmNewLead_atSaveClick(source, e);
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
        private bool frmNewLead_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginLead)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginLead)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginLead)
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
        private void frmNewLead_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entLeadHDRs = dbCRM.LeadHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entLeadHDRs.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Name =  x.LeadName,
                    Customer = x.LeadOwner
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
            entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == ID).SingleOrDefault();
            entLeadAdditionalHDR = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == ID).SingleOrDefault();
            if(entLeadHDR != null)
            {
                #region LeadHDR
                txtVoucherNo.Text = entLeadHDR.VoucherNo;
                dtVoucherDate.Value = entLeadHDR.VoucherDate;
                cmbSalutation.SelectedValue = entLeadHDR.FK_Salutation.ToInt32();
                txtName.Text = entLeadHDR.LeadName;
                txtOwner.Text = entLeadHDR.LeadOwner;
                if (entLeadHDR.FK_PartyID != null)
                {
                    radExisting.Checked = true;
                    Party pty = dbCRM.Parties.Where(x => x.id == entLeadHDR.FK_PartyID).SingleOrDefault();
                    txtExistingCustomer.Text = pty.Name;
                    txtExistingCustomer.Tag = pty.id;
                }
                else
                {
                    radNewCustomer.Checked = true;
                    txtExistingCustomer.Text = string.Empty;
                    txtExistingCustomer.Tag = null;
                }
                if (entLeadHDR.FK_LeadSource != null)
                {
                    cmbLeadSource.SelectedValue = entLeadHDR.FK_LeadSource.ToString().ToInt32();
                }
                else 
                {
                    cmbLeadSource.SelectedValue = 0;
                }
                if (entLeadHDR.FK_LeadMode != null)
                {
                    cmbLeadMode.SelectedValue = entLeadHDR.FK_LeadMode.ToString().ToInt32();
                }
                else
                {
                    cmbLeadMode.SelectedValue = 0;
                }
                if (entLeadHDR.FK_IndustryType != null)
                {
                    cmbIndustryType.SelectedValue = entLeadHDR.FK_IndustryType.ToString().ToInt32();
                }
                else
                {
                    cmbIndustryType.SelectedValue = 0;
                }
                if (entLeadHDR.FK_PurposeOfLead != null)
                {
                    cmbPurposeOfLead.SelectedValue = entLeadHDR.FK_PurposeOfLead.ToString().ToInt32();
                }
                else
                {
                    cmbPurposeOfLead.SelectedValue = 0;
                }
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
                if (entLeadHDR.RatingOfLead != null)
                {
                    ratLead.Rating = entLeadHDR.RatingOfLead.ToInt32();
                }
                else
                {
                    ratLead.Rating = 0;
                }
                cmbStatus.SelectedValue = entLeadHDR.FK_LeadStatus.ToString().ToInt32();
                cmbRegisteredBy.SelectedValue = entLeadHDR.FK_RegisteredBy.ToString().ToInt32();
                if (entLeadHDR.FK_ReportTo != null)
                {
                    cmbReportTo.SelectedValue = entLeadHDR.FK_ReportTo.ToString().ToInt32();
                }
                else
                {
                    cmbReportTo.SelectedIndex = -1;
                }
                if (entLeadHDR.FK_HandledOrClosedBy != null)
                {
                    string empname = dbCRM.Employees.Where(x => x.id == entLeadHDR.FK_HandledOrClosedBy).SingleOrDefault().Name;
                    lblHandledOrClosedBy.Visible = true;
                    lblHandledOrClosedBy.Tag = entLeadHDR.FK_HandledOrClosedBy;
                    if (entLeadHDR.FK_LeadStatus == (int)atACC.CRM.ORM.ENMVLeadStatus.Close)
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

                #region LeadAdditionalHDR
                txtCompany.Text = entLeadAdditionalHDR.CompanyName;
                txtAddress1.Text = entLeadAdditionalHDR.Address1;
                txtAddress2.Text = entLeadAdditionalHDR.Address2;
                txtAddress3.Text = entLeadAdditionalHDR.Address3;
                txtCity.Text = entLeadAdditionalHDR.City;
                txtState.Text = entLeadAdditionalHDR.State;
                cmbCountry.Text = entLeadAdditionalHDR.Country;
                txtPostalCode.Text = entLeadAdditionalHDR.PostalCode;
                txtPhoneNumber.Text = entLeadAdditionalHDR.Phone;
                if (entLeadAdditionalHDR.MobileCountryCode != null)
                    cmbMobCCode.Text = entLeadAdditionalHDR.MobileCountryCode;
                txtMobileNumber.Text = entLeadAdditionalHDR.MobileNumber;
                if (entLeadAdditionalHDR.SocialMediaCountryCode != null)
                    cmbSMCCode.Text = entLeadAdditionalHDR.SocialMediaCountryCode;
                txtSocialMediaNo.Text = entLeadAdditionalHDR.SocialMediaNumber;
                txtEmail.Text = entLeadAdditionalHDR.Email;
                txtWebSiteLink.Text = entLeadAdditionalHDR.WebsiteLink;
                txtRemarks.Text = entLeadAdditionalHDR.Remarks;
                #endregion

                #region LeadDTL
                entLeadDTLs = new List<LeadDTL>(); entOldLeadDTLs = new List<LeadDTL>();
                entLeadProductOrServiceList = new List<LeadProductOrService>();
                entLeadDTLs = dbCRM.LeadDTLs.Where(x => x.FK_LeadHDRID == entLeadHDR.id).ToList();
                entOldLeadDTLs = new List<LeadDTL>(entLeadDTLs);
                if (entLeadDTLs.Count > 0)
                {
                    foreach (LeadDTL leaddtl in entLeadDTLs)
                    {
                        entLeadProductOrService = new LeadProductOrService();
                        entLeadProductOrService.Id = leaddtl.id;
                        entLeadProductOrService.LeadHDRID = leaddtl.FK_LeadHDRID;
                        entLeadProductOrService.ProductOrService = leaddtl.ProductOrService.ToInt32();
                        entLeadProductOrService.SlNo = leaddtl.SlNo;
                        entLeadProductOrService.ProductID = leaddtl.FK_ProductID;
                        entLeadProductOrService.ServiceID = leaddtl.FK_ServiceID;
                        if (entLeadProductOrService.ProductOrService == 1)
                        {
                            Product prod = dbCRM.Products.Where(x => x.id == leaddtl.FK_ProductID).SingleOrDefault();
                            entLeadProductOrService.Code = prod.Code;
                            entLeadProductOrService.Name = prod.Name;
                        }
                        else
                        {
                            Service serv = dbCRM.Services.Where(x => x.id == leaddtl.FK_ServiceID).SingleOrDefault();
                            entLeadProductOrService.Code = serv.ServiceCode;
                            entLeadProductOrService.Name = serv.ServiceName;
                        }
                        entLeadProductOrService.Qty = leaddtl.Qty;
                        entLeadProductOrService.ItemNote = leaddtl.ItemNote;
                        entLeadProductOrServiceList.Add(entLeadProductOrService);
                    }
                }
                if (entLeadProductOrServiceList.Count == 1)
                {
                    lblProductOrService.Visible = true;
                    LeadProductOrService entProductOrService = entLeadProductOrServiceList.Where(x => x.SlNo == 1).SingleOrDefault();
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
        private bool frmNewLead_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mLead = new { id = 0, VoucherNo = "", Name = "", Customer = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mLead).id);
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
        private bool frmNewLead_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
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
        private void frmNewLead_atAfterEditClick(object source, EditClickEventArgs e)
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
                txtName.Focus();                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmNewLead_atPrint(object source)
        {
            try
            {
                if (entLeadHDR.id == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM New Lead", entLeadHDR.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmNewLead_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entLeadHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                    dbCRM.SaveChanges();
                }
                else
                {
                    foreach (LeadDTL entLeadDTL in entLeadDTLs)
                    {
                        dbCRM.LeadDTLs.DeleteObject(entLeadDTL);
                    }
                    dbCRM.DeleteObject(entLeadAdditionalHDR);
                    dbCRM.DeleteObject(entLeadHDR);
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
        private void frmNewLead_atAfterDelete(object source)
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
