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
    public partial class frmSupportEntry : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        SupportHDR entSupportHDR;
        SupportAdditionalHDR entSupportAdditionalHDR;
        List<SupportHDR> entSupportHDRs;
        CommonLibClasses objLib;
        bool onLoad = true;
        string NumberFormat;
        #endregion

        #region Constructor
        public frmSupportEntry()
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
                if (txtParty.Text == "") 
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (txtEmail.Text == "")
                {
                    errProvider.SetError(txtEmail, MessageKeys.MsgReceiverEmailIdNotSet); 
                    return;
                }
                if (entSupportHDR != null && entSupportHDR.id != null && entSupportHDR.id != 0)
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
                    string sExportPath = Application.StartupPath + "\\Temp\\CRMSupportEntry_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper(); 
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.Deal;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                            .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                            .Replace("@PartyName@", txtParty.Text) 
                            .Replace("@CompanyName@", txtCompany.Text)
                            .Replace("@ReportedPerson@", txtReportedPerson.Text)
                            .Replace("@TypeOfSupport@", cmbTypeOfSupport.Text)
                            .Replace("@Complaint@", cmbComplaint.Text)
                            .Replace("@Remarks@", txtRemarks.Text)
                            .Replace("@Product@", txtProduct.Text)
                            .Replace("@RegisteredBy@", cmbRegisteredBy.Text)
                            .Replace("@SupportMode@", cmbSupportMode.Text)
                            .Replace("@SupportStage@", cmbStage.Text)
                            .Replace("@SupportStatus@", cmbStatus.Text)
                            .Replace("@SupportResponse@", cmbResponse.Text)
                            .Replace("@RegisteredDate@", dtRegisteredDate.Value.ToShortDateString())
                            .Replace("@ExpectingClosingDate@", dtExpectingClosingDate.Value.ToShortDateString())
                            .Replace("@ClosingDate@", dtClosingDate.Value.ToShortDateString())
                            .Replace("@TokenNumber@", txtTokenNumber.Text)
                            .Replace("@DaysToTaken@", txtNumberOfDaysToTaken.Text);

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
                    if (entSupportHDR.id != 0) 
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                        printInvoice.PrintOut("CRM Support Entry", entSupportHDR.id, 0, true, sExportPath);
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
            if (txtParty.Text == "") 
            {
                errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                return false;
            }
            if (txtMobileNumber.Text == "") 
            {
                errProvider.SetError(txtMobileNumber, MessageKeys.MsgMobileNumberMustBeEntered);
                return false;
            }
            if (entSupportHDR == null || entSupportHDR.id == null || entSupportHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                if (txtParty.Text.Trim() == "") { return false; }
                if (txtMobileNumber.Text.Trim() == "") { return false; }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.Deal;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text)
                            .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                            .Replace("@PartyName@", txtParty.Text) 
                            .Replace("@CompanyName@", txtCompany.Text)
                            .Replace("@ReportedPerson@", txtReportedPerson.Text)
                            .Replace("@TypeOfSupport@", cmbTypeOfSupport.Text)
                            .Replace("@Complaint@", cmbComplaint.Text)
                            .Replace("@Remarks@", txtRemarks.Text)
                            .Replace("@Product@", txtProduct.Text)
                            .Replace("@RegisteredBy@", cmbRegisteredBy.Text)
                            .Replace("@SupportMode@", cmbSupportMode.Text)
                            .Replace("@SupportStage@", cmbStage.Text)
                            .Replace("@SupportStatus@", cmbStatus.Text)
                            .Replace("@SupportResponse@", cmbResponse.Text)
                            .Replace("@RegisteredDate@", dtRegisteredDate.Value.ToShortDateString())
                            .Replace("@ExpectingClosingDate@", dtExpectingClosingDate.Value.ToShortDateString())
                            .Replace("@ClosingDate@", dtClosingDate.Value.ToShortDateString())
                            .Replace("@TokenNumber@", txtTokenNumber.Text)
                            .Replace("@DaysToTaken@", txtNumberOfDaysToTaken.Text);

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
        private void PopulateTypeOfSupport() 
        {
            try
            {
                cmbTypeOfSupport.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbTypeOfSupport.ValueMember = "id";
                cmbTypeOfSupport.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.TypeOfSupport)
                    .OrderBy(x => GlobalFunctions.LanguageCulture == "ar-QA" ? x.ArabicCaption : x.EnglishCaption).ToList();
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
        private void PopulateSupportMode()
        {
            try
            {
                cmbSupportMode.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbSupportMode.ValueMember = "id";
                cmbSupportMode.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportMode)
                    .OrderBy(x => GlobalFunctions.LanguageCulture == "ar-QA" ? x.ArabicCaption : x.EnglishCaption).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupportStage()
        {
            try
            {
                var entStages = (from stg in dbCRM.CRMMasterValues
                                 join stgo in dbCRM.SupportStageDisplayOrders on stg.id equals stgo.FK_SupportStage
                                 where stg.id == stgo.FK_SupportStage
                                 && stg.FK_MasterTypeID == (int)ENCRMMasterType.SupportStage
                                 select new { stg.id, stg.Name, stg.EnglishCaption, stg.ArabicCaption, stgo.DisplayOrder }).ToList();

                cmbStage.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStage.ValueMember = "id";
                cmbStage.DataSource = entStages.OrderBy(x => x.DisplayOrder).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupportStatus()
        {
            try
            {
                cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStatus)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupportResponse()
        {
            try
            {
                cmbResponse.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbResponse.ValueMember = "id";
                cmbResponse.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportResponse)
                    .OrderBy(x => GlobalFunctions.LanguageCulture == "ar-QA" ? x.ArabicCaption : x.EnglishCaption).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupportPotential()
        {
            try
            {
                cmbPotential.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbPotential.ValueMember = "id";
                cmbPotential.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportPotential)
                    .OrderBy(x => GlobalFunctions.LanguageCulture == "ar-QA" ? x.ArabicCaption : x.EnglishCaption).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SuggestReportedPerson(int _PartyID)
        {
            PartyDTL pdtl = dbCRM.PartyDTLs.Where(x => x.FK_PartyID == _PartyID).SingleOrDefault();
            CRMPartyDTL cpdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == _PartyID).SingleOrDefault();
            AutoCompleteStringCollection ReportedPersons = new AutoCompleteStringCollection();
            ReportedPersons.Add(pdtl.ContactPerson);
            if (cpdtl != null)
            {
                ReportedPersons.Add(cpdtl.ContactPerson1);
                ReportedPersons.Add(cpdtl.ContactPerson2);
                ReportedPersons.Add(cpdtl.ContactPerson3);
                ReportedPersons.Add(cpdtl.ContactPerson4);
                ReportedPersons.Add(cpdtl.ContactPerson5);
            }
            txtReportedPerson.AutoCompleteCustomSource = ReportedPersons;
            txtReportedPerson.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtReportedPerson.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }
        public void PopulateCombos()
        {
            try
            {
                PopulateTypeOfSupport();
                PopulateRegisteredBy();
                PopulateReportTo();
                PopulateSupportMode();
                PopulateSupportStage();
                PopulateSupportStatus();
                PopulateSupportResponse();
                PopulateSupportPotential();

                var Complaints = dbCRM.SupportHDRs.ToList();
                cmbComplaint.DataSource = Complaints
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .GroupBy(x => x.Complaint).Select(y => y.FirstOrDefault()).Where(x => x.Complaint != "").OrderBy(x => x.Complaint).ToList();
                cmbComplaint.DisplayMember = "Complaint";
                cmbComplaint.ValueMember = "id";
                cmbComplaint.SelectedIndex = -1;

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
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMSupportEntry, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetTokenNo()
        {
            try
            {
                txtTokenNumber.Value = CRMGlobalMethods.GetTokenNumber(dtVoucherDate.Value,dtVoucherDate.Value.ToBegin());
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entSupportHDR = new SupportHDR();
            entSupportAdditionalHDR = new SupportAdditionalHDR();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            lblHandledOrClosedBy.Name = ""; lblHandledOrClosedBy.Tag = null;
            lblHandledOrClosedBy.Visible = false;
            dtRegisteredDate.Value = dtClosingDate.Value = dtExpectingClosingDate.Value = DateTime.Now;
            dtRegisteredDate.SetCustomFormat();
            dtExpectingClosingDate.SetCustomFormat();
            dtRegisteredDate.DisbaleShortDateTimeFormat = true;
            dtExpectingClosingDate.DisbaleShortDateTimeFormat = true;
            dtVoucherDate.Value = dtRegisteredDate.Value = dtExpectingClosingDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtClosingDate.Enabled = false;
            txtParty.Tag = null; txtParty.Text = string.Empty;
            txtCompany.Text = txtMobileNumber.Text = txtEmail.Text = string.Empty;
            txtCompany.Enabled = txtMobileNumber.Enabled = txtEmail.Enabled = false;
        }
        private void FillPartyDetails(int _PartyID)
        {
            try
            {
                PartyDTL ptdtl = dbCRM.PartyDTLs.Where(x => x.FK_PartyID == _PartyID).SingleOrDefault();
                CRMPartyDTL cpdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == _PartyID).SingleOrDefault();
                if(cpdtl != null)
                    txtCompany.Text = cpdtl.CompanyName;
                txtMobileNumber.Text = ptdtl.MobileNumber;
                txtEmail.Text = ptdtl.Email;
            }
            catch (Exception)
            {
                throw;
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
                List<UpDownData> _Vouchers = dbCRM.SupportHDRs.OrderByDescending(x => x.id)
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
            int _id = dbCRM.SupportHDRs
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
        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            GetTokenNo();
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
                    FillPartyDetails(frm.SelectedPartyID);
                    SuggestReportedPerson(frm.SelectedPartyID);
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
        private void txtProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ProductSearchView frm = new ProductSearchView(txtProduct.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProduct.Text = frm.selectedProductName;
                    txtProduct.Tag = frm.selectedProductID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtProduct.Text = ""; txtProduct.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVSupportStatus.Close)
            {
                lblDaysToTaken.Visible = txtNumberOfDaysToTaken.Visible = lblClosingDate.Visible = dtClosingDate.Visible = true;
                txtNumberOfDaysToTaken.Value = (dtClosingDate.Value.ToEnd() - dtRegisteredDate.Value.ToBegin()).Days;
            }
            else
            {
                lblDaysToTaken.Visible = txtNumberOfDaysToTaken.Visible = lblClosingDate.Visible = dtClosingDate.Visible = false;
                txtNumberOfDaysToTaken.Value = (dtExpectingClosingDate.Value.ToEnd() - dtRegisteredDate.Value.ToBegin()).Days;
            }
        }
        private void btnNewCreateTypeOfSupport_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.TypeOfSupport;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgDealStatus;
                mvView.ShowDialog();
                PopulateTypeOfSupport();
                cmbTypeOfSupport.SelectedValue = mvView.CurrentID;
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
        private void btnNewSupportMode_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.SupportMode;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgSupportMode;
                mvView.ShowDialog();
                PopulateSupportMode();
                cmbSupportMode.SelectedValue = mvView.CurrentID;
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
                try
                {
                    SupportStageView frm = new SupportStageView(true);
                    frm.Text = MessageKeys.MsgStage;
                    frm.ShowDialog();
                    PopulateSupportStage();
                    cmbStage.SelectedValue = frm.CurrentID;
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
                int MasterType = (int)ENCRMMasterType.SupportStatus;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgSupportStatus;
                mvView.ShowDialog();
                PopulateSupportStatus();
                cmbStatus.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewResonse_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.SupportResponse;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgSupportResponse;
                mvView.ShowDialog();
                PopulateSupportResponse();
                cmbResponse.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewPotential_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.SupportPotential;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgSupportPotential;
                mvView.ShowDialog();
                PopulateSupportPotential();
                cmbPotential.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnMiscellaneous_Click(object sender, EventArgs e)
        {
            frmSupportMiscellaneous frm = new frmSupportMiscellaneous(ref entSupportAdditionalHDR);
            frm.ShowDialog();
        }
        private void btnCheckHistory_Click(object sender, EventArgs e)
        {
            errProvider.Clear();
            if (txtParty.Text.Trim() == string.Empty)
            {
                errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                txtParty.Focus();
                return;
            }
            frmCheckHistory frm = new frmCheckHistory(txtParty.Tag.ToInt32(), txtParty.Text);
            frm.ShowDialog();
        }
        #endregion

        #region Framework Events
        private void frmSupportEntry_atInitialise()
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
        private void frmSupportEntry_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                GetTokenNo();
                FnClearAll();
                txtParty.Focus();
                txtNumberOfDaysToTaken.ReadOnly = txtTokenNumber.ReadOnly = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmSupportEntry_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                GetTokenNo();
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmSupportEntry_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                    txtParty.Focus();
                    return false;
                }
                if (cmbTypeOfSupport.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbTypeOfSupport, MessageKeys.MsgTypeOfSupportMustBeChosen);
                    cmbTypeOfSupport.Focus();
                    return false;
                }
                if (cmbRegisteredBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
                    return false;
                }
                if (cmbSupportMode.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbSupportMode, MessageKeys.MsgSupportModeMustBeChosen);
                    cmbSupportMode.Focus();
                    return false;
                }
                if (cmbStage.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbStage, MessageKeys.MsgSupportStageMustBeChosen);
                    cmbStage.Focus();
                    return false;
                }
                if (cmbStatus.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbStatus, MessageKeys.MsgSupportStatusMustBeChosen);
                    cmbStatus.Focus();
                    return false;
                }
                if (cmbResponse.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbResponse, MessageKeys.MsgSupportResponseMustBeChosen);
                    cmbResponse.Focus();
                    return false;
                }
                if (cmbPotential.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbPotential, MessageKeys.MsgSupportPotentialMustBeChosen);
                    cmbPotential.Focus();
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
        private bool frmSupportEntry_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    GetTokenNo();
                    entSupportHDR = new SupportHDR();
                    entSupportAdditionalHDR = new SupportAdditionalHDR();
                    entSupportHDR.CreatedDate = DateTime.Now;
                }

                #region Save Data into TB_CRM_SupportHDR
                entSupportHDR.ModifiedDate = DateTime.Now;
                entSupportHDR.ContextID = (int)EnContextID.CRM_frmSupportEntry;
                entSupportHDR.LocationID = GlobalFunctions.LoginLocationID;
                entSupportHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entSupportHDR.VoucherNo = txtVoucherNo.Text;
                entSupportHDR.VoucherDate = dtVoucherDate.Value;
                entSupportHDR.FK_PartyID = txtParty.Tag.ToInt32();
                entSupportHDR.ReportedPerson = txtReportedPerson.Text;
                entSupportHDR.FK_TypeOfSupport = cmbTypeOfSupport.SelectedValue.ToInt32();
                entSupportHDR.Complaint = cmbComplaint.Text;
                if (txtProduct.Tag != null && txtProduct.Tag.ToInt32() != 0)
                    entSupportHDR.FK_ProductID = txtProduct.Tag.ToInt32();
                else
                    entSupportHDR.FK_ProductID = null;
                entSupportHDR.Remarks = txtRemarks.Text; 
                entSupportHDR.FK_RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                if (cmbReportTo.SelectedValue.ToInt32() != 0)
                    entSupportHDR.FK_ReportTo = cmbReportTo.SelectedValue.ToInt32();
                else
                    entSupportHDR.FK_ReportTo = null;
                entSupportHDR.FK_SupportMode = cmbSupportMode.SelectedValue.ToInt32();
                entSupportHDR.FK_SupportStage = cmbStage.SelectedValue.ToInt32();
                entSupportHDR.FK_Status = cmbStatus.SelectedValue.ToInt32();
                entSupportHDR.FK_Response = cmbResponse.SelectedValue.ToInt32();
                entSupportHDR.FK_Potential = cmbPotential.SelectedValue.ToInt32();
                entSupportHDR.RegisteredDate = dtRegisteredDate.Value;
                entSupportHDR.ExpectedClosingDate = dtExpectingClosingDate.Value;
                if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVSupportStatus.Close)
                    entSupportHDR.ClosingDate = dtClosingDate.Value;
                else
                    entSupportHDR.ClosingDate = null;
                entSupportHDR.DaysToTaken = txtNumberOfDaysToTaken.Value.ToInt32();
                entSupportHDR.TokenNumber = txtTokenNumber.Value.ToInt32();
                if (NewRecord)
                {
                    if (cmbReportTo.SelectedValue != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                        entSupportHDR.FK_HandledOrClosedBy = cmbReportTo.SelectedValue.ToInt32();
                    else
                        entSupportHDR.FK_HandledOrClosedBy = cmbRegisteredBy.SelectedValue.ToInt32();
                }
                else
                {
                    entSupportHDR.FK_HandledOrClosedBy = lblHandledOrClosedBy.Tag.ToInt32();
                }
                entSupportHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSupportHDR.Cancelled = false;
                #endregion

                #region Save Data into TB_CRM_SupportAdditionalHDR
                entSupportAdditionalHDR.FK_SupportHDR = entSupportHDR.id;
                #endregion

                if (NewRecord)
                {
                    dbCRM.SupportHDRs.AddObject(entSupportHDR);
                    dbCRM.SupportAdditionalHDRs.AddObject(entSupportAdditionalHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportAdditionalHDR, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_SupportVoucherNo"))
                    {
                        return frmSupportEntry_atSaveClick(source, e);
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
        private bool frmSupportEntry_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginSupport)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginSupport)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginSupport)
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
        private void frmSupportEntry_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entSupportHDRs = dbCRM.SupportHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entSupportHDRs.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Party = x.TB_ADM_Party.Name,
                    TokenNumber = x.TokenNumber.ToString()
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
            entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == ID).SingleOrDefault();
            entSupportAdditionalHDR = dbCRM.SupportAdditionalHDRs.Where(x => x.FK_SupportHDR == ID).SingleOrDefault();
            if (entSupportHDR != null)
            {
                txtVoucherNo.Text = entSupportHDR.VoucherNo;
                dtVoucherDate.Value = entSupportHDR.VoucherDate;
                txtParty.Text = entSupportHDR.TB_ADM_Party.Name;
                txtParty.Tag = entSupportHDR.TB_ADM_Party.id;
                txtReportedPerson.Text = entSupportHDR.ReportedPerson;
                cmbTypeOfSupport.SelectedValue = entSupportHDR.FK_TypeOfSupport;
                cmbComplaint.Text = entSupportHDR.Complaint;
                if (entSupportHDR.FK_ProductID != null)
                {
                    txtProduct.Text = entSupportHDR.TB_ADM_Product.Name;
                    txtProduct.Tag = entSupportHDR.TB_ADM_Product.id;
                }
                else
                {
                    txtProduct.Text = string.Empty;
                    txtProduct.Tag = null;
                }
                txtRemarks.Text = entSupportHDR.Remarks;
                cmbRegisteredBy.SelectedValue = entSupportHDR.FK_RegisteredBy;
                if (entSupportHDR.FK_ReportTo != null)
                    cmbReportTo.SelectedValue = entSupportHDR.FK_ReportTo;
                else
                    cmbReportTo.SelectedValue = 0;
                if (entSupportHDR.FK_HandledOrClosedBy != null)
                {
                    string empname = dbCRM.Employees.Where(x => x.id == entSupportHDR.FK_HandledOrClosedBy).SingleOrDefault().Name;
                    lblHandledOrClosedBy.Visible = true;
                    lblHandledOrClosedBy.Tag = entSupportHDR.FK_HandledOrClosedBy;
                    if (entSupportHDR.FK_Status == (int)atACC.CRM.ORM.ENMVSupportStatus.Close)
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
                cmbSupportMode.SelectedValue = entSupportHDR.FK_SupportMode;
                cmbStage.SelectedValue = entSupportHDR.FK_SupportStage;
                cmbStatus.SelectedValue = entSupportHDR.FK_Status;
                cmbResponse.SelectedValue = entSupportHDR.FK_Response;
                cmbPotential.SelectedValue = entSupportHDR.FK_Potential;
                dtRegisteredDate.Value = entSupportHDR.RegisteredDate.ToDateTime();
                dtExpectingClosingDate.Value = entSupportHDR.ExpectedClosingDate.ToDateTime();
                if (entSupportHDR.ClosingDate != null)
                {
                    dtClosingDate.Value = entSupportHDR.ClosingDate.ToDateTime();
                }
                txtNumberOfDaysToTaken.Value = entSupportHDR.DaysToTaken.ToInt32();
                txtTokenNumber.Value = entSupportHDR.TokenNumber.ToInt32();
                FillPartyDetails(txtParty.Tag.ToInt32());
            }
        }
        private bool frmSupportEntry_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mLead = new { id = 0, VoucherNo = "", Party = "", TokenNumber  = ""};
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
        private bool frmSupportEntry_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckSupportIsClosed(entSupportHDR.id))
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
        private void frmSupportEntry_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtCompany.Enabled = txtMobileNumber.Enabled = txtEmail.Enabled = false;
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmSupportEntry_atPrint(object source)
        {
            try
            {
                if (entSupportHDR.id == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM Support Entry", entSupportHDR.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmSupportEntry_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckSupportIsClosed(entSupportHDR.id))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entSupportHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
                    dbCRM.SaveChanges();
                }
                else
                {
                    dbCRM.DeleteObject(entSupportAdditionalHDR);
                    dbCRM.DeleteObject(entSupportHDR);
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
        private void frmSupportEntry_atAfterDelete(object source)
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
