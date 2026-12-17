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

namespace atACC.CRM.Transactions
{
    public partial class frmLeadMeeting : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        LeadMeeting entLeadMeeting;
        LeadMeetingNotification entLeadMeetingNotification;
        List<LeadMeeting> entLeadMeetings;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmLeadMeeting()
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
                if (txtLeadVoucherNo.Text == "")
                {
                    errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgLeadMustbeSpecified);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entLeadMeeting != null && entLeadMeeting.id != null && entLeadMeeting.id != 0) 
                {
                    string sTo = "";
                    int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                    LeadAdditionalHDR entLeadAddHDR = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == iLeadHDRID).SingleOrDefault();
                    sTo = entLeadAddHDR.Email;
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show(MessageKeys.MsgReceiverEmailIdNotSet);
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.LeadMeeting;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@LeadName@", txtLeadName.Text)
                    .Replace("@LeadOwner@", txtCustomer.Text)
                    .Replace("@CompanyName@", entLeadAddHDR.CompanyName.ToString())
                    .Replace("@MeetingSubject@", txtMeetingSubject.Text)
                    .Replace("@MeetingMode@", cmbMeetingMode.Text)
                    .Replace("@AssignedTo@", cmbAssignedTo.Text)
                    .Replace("@MeetingFrom@", dtMeetingFrom.Value.ToString())
                    .Replace("@MeetingTo@", dtMeetingTo.Value.ToShortTimeString())
                    .Replace("@MeetingStatus@", cmbStatus.Text)
                    .Replace("@Note1@", txtNote1.Text)
                    .Replace("@Note2@", txtNote2.Text);
                    _mailHelper.sSubject = MessageKeys.MsgLeadMeeting;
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
                    _mailHelper.SendEmail();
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
            if (txtLeadVoucherNo.Text == "")
            {
                errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgRecordNotFound);
                return false;
            }
            if (entLeadMeeting == null || entLeadMeeting.id == null || entLeadMeeting.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                LeadAdditionalHDR entLeadAddHDR = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == iLeadHDRID).SingleOrDefault();
                if (txtLeadVoucherNo.Text.Trim() == "") { return false; }
                if (entLeadAddHDR.MobileNumber == "") 
                {
                    atMessageBox.Show(MessageKeys.MsgReceiverMobileNumberNotSet);
                    return false; 
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.LeadMeeting;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@LeadName@", txtLeadName.Text);
                sMessage = sMessage.Replace("@LeadOwner@", txtCustomer.Text);
                sMessage = sMessage.Replace("@CompanyName@", entLeadAddHDR.CompanyName.ToString());
                sMessage = sMessage.Replace("@MeetingSubject@", txtMeetingSubject.Text);

                sMessage = sMessage.Replace("@MeetingMode@", cmbMeetingMode.Text);
                sMessage = sMessage.Replace("@AssignedTo@", cmbAssignedTo.Text);
                sMessage = sMessage.Replace("@MeetingFrom@", dtMeetingFrom.Value.ToString());
                sMessage = sMessage.Replace("@MeetingTo@", dtMeetingTo.Value.ToShortTimeString());
                sMessage = sMessage.Replace("@MeetingStatus@", cmbStatus.Text);
                sMessage = sMessage.Replace("@Note1@", txtNote1.Text);
                sMessage = sMessage.Replace("@Note2@", txtNote2.Text);

                string sResult = SMSHelper.SendSMSBash(entLeadAddHDR.MobileNumber, sMessage);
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
        private void PopulateMeetingMode()
        {
            try
            {
                cmbMeetingMode.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbMeetingMode.ValueMember = "id";
                cmbMeetingMode.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.MeetingMode)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAssignedBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbAssignedBy, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAssignedTo()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbAssignedTo, entEmployees, "Name", "id");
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
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.ActivityStatus)
                    .OrderBy(x => x.id).ToList();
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
                #region Meeting Mode
                PopulateMeetingMode();
                #endregion

                #region Assigned By and To
                PopulateAssignedBy();
                PopulateAssignedTo();
                #endregion

                #region Status
                PopulateStatus();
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMLeadMeeting, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entLeadMeeting = new LeadMeeting();
            entLeadMeetingNotification = new LeadMeetingNotification();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtMeetingFrom.SetCustomFormat();
            dtMeetingTo.SetCustomFormat();
            dtMeetingFrom.DisbaleShortDateTimeFormat = true;
            dtMeetingTo.DisbaleShortDateTimeFormat = true;
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtMeetingFrom.Value = DateTime.Now;
            dtMeetingFrom.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtMeetingTo.Value = DateTime.Now;
            dtMeetingTo.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            atLeadInfo.Visible = false; atLeadInfo.LeadRating = 0;
            txtLeadVoucherNo.Tag = null;
        }
        private void LoadLeadInfo(int LeadHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("LeadHDRID", LeadHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetLeadDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atLeadInfo.LeadName = row["LeadName"].ToString();
                atLeadInfo.MobileNo = row["MobileNumber"].ToString();
                atLeadInfo.LeadSource = row["LeadSource"].ToString();
                atLeadInfo.LeadMode = row["LeadMode"].ToString();
                atLeadInfo.LeadStatus = row["LeadStatus"].ToString();
                atLeadInfo.LeadRating = row["RatingOfLead"].ToInt32();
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
                List<UpDownData> _Vouchers = dbCRM.LeadMeetings.OrderByDescending(x => x.id)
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
            int _id = dbCRM.LeadMeetings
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
                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == frm.SelectedLeadID).SingleOrDefault();
                    int iSalutation = entLeadHDR.FK_Salutation;
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtLeadName.Text = entLeadHDR.LeadName;
                    txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                    txtLeadVoucherNo.SelectAll();
                    e.Handled = true;
                    if (txtLeadVoucherNo.Text != string.Empty)
                    {
                        LoadLeadInfo(frm.SelectedLeadID);
                        atLeadInfo.Visible = true;
                    }
                    else
                    {
                        atLeadInfo.Visible = false;
                    }
                }
                else
                {
                    txtLeadName.Text = txtLeadName.Text = txtCustomer.Text = "";
                    txtLeadName.SelectionStart = txtLeadName.Text.Length;
                    txtLeadName.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLeadVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtLeadVoucherNo.Text != string.Empty)
            {
                atLeadInfo.Visible = true;
            }
        }
        private void txtLeadVoucherNo_Leave(object sender, EventArgs e)
        {
            atLeadInfo.Visible = false;
        }
        private void txtLeadVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtLeadVoucherNo.Text != string.Empty)
            {
                atLeadInfo.Visible = true;
            }
        }
        private void txtLeadVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atLeadInfo.Visible = false;
        }
        private void btnNewStatus_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.ActivityStatus;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgActivityStatus;
                mvView.ShowDialog();
                PopulateStatus();
                cmbStatus.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateMeetingMode_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.MeetingMode;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgMeetingMode;
                mvView.ShowDialog();
                PopulateMeetingMode();
                cmbMeetingMode.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateAssignedBy_Click(object sender, EventArgs e)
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
                        PopulateAssignedBy();
                        cmbAssignedBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnCreateAssignedTo_Click(object sender, EventArgs e)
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
                        PopulateAssignedTo();
                        cmbAssignedTo.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void txtNote2_KeyDown(object sender, KeyEventArgs e)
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
        private void frmLeadMeeting_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = true;
                SettingsButton.Visible = false; 
                PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmLeadMeeting_atAfterInitialise()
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
        private void frmLeadMeeting_atNewClick(object source)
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
        private bool frmLeadMeeting_atValidate(object source)
        {
            try
            {
                if (txtLeadVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgLeadMustbeSpecified);
                    txtLeadVoucherNo.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtLeadName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtLeadName, MessageKeys.MsgNameMustBeEntered);
                    txtLeadName.Focus();
                    return false;
                }
                if (cmbAssignedBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAssignedBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbAssignedBy.Focus();
                    return false;
                }
                if (cmbAssignedTo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAssignedTo, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbAssignedTo.Focus();
                    return false;
                }
                if (dtMeetingFrom.Value > dtMeetingTo.Value)
                {
                    errProvider.SetError(dtMeetingTo, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    cmbMeetingMode.Focus();
                    return false;
                }
                if (dtMeetingFrom.Value < dtVoucherDate.Value)
                {
                    errProvider.SetError(dtMeetingFrom, MessageKeys.MsgVoucherDateShouldBeLessThanMeetingFromDate);
                    dtMeetingFrom.Focus();
                    return false;
                }
                if (cmbStatus.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbStatus, MessageKeys.MsgStatusMustBeChosen);
                    cmbStatus.Focus();
                    return false;
                }
                if (NewRecord)
                {
                    int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                    if (CRMGlobalMethods.CheckLeadIsClosed(iLeadHDRID))
                    {
                        atMessageBox.Show(MessageKeys.MsgLeadAlreadyClosedCannotCreateNewVoucher);
                        return false;
                    }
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
        private bool frmLeadMeeting_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entLeadMeeting = new LeadMeeting();
                    entLeadMeeting.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_LeadMeeting
                entLeadMeeting.ModifiedDate = DateTime.Now;
                entLeadMeeting.ContextID = (int)EnContextID.CRM_frmLeadMeeting;
                entLeadMeeting.LocationID = GlobalFunctions.LoginLocationID;
                entLeadMeeting.LoginUserID = GlobalFunctions.LoginUserID;
                entLeadMeeting.VoucherNo = txtVoucherNo.Text;
                entLeadMeeting.VoucherDate = dtVoucherDate.Value;
                entLeadMeeting.FK_LeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                entLeadMeeting.MeetingSubject = txtMeetingSubject.Text;
                entLeadMeeting.FK_LeadMeetingMode = cmbMeetingMode.SelectedValue.ToInt32();
                entLeadMeeting.FK_AssignedBy = cmbAssignedBy.SelectedValue.ToInt32();
                entLeadMeeting.FK_AssignedTo = cmbAssignedTo.SelectedValue.ToInt32();
                entLeadMeeting.MeetingFrom = dtMeetingFrom.Value;
                entLeadMeeting.MeetingTo = dtMeetingTo.Value;
                entLeadMeeting.FK_Status = cmbStatus.SelectedValue.ToInt32();
                entLeadMeeting.Note1 = txtNote1.Text;
                entLeadMeeting.Note2 = txtNote2.Text;
                entLeadMeeting.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entLeadMeeting.Cancelled = false;
                #endregion

                #region Save Data into TB_CRM_LeadMeetingNotification
                if (entLeadMeeting.FK_Status != (int)atACC.CRM.ORM.ENMVActivityStatus.Close)
                {
                    if (entLeadMeetingNotification == null)
                    {
                        entLeadMeetingNotification = new LeadMeetingNotification();
                    }
                    entLeadMeetingNotification.FK_LeadMeetingID = entLeadMeeting.id;
                    if (entLeadMeetingNotification.id == 0)
                    {
                        dbCRM.LeadMeetingNotifications.AddObject(entLeadMeetingNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entLeadMeetingNotification, EntityState.Modified);
                    }
                }
                else if (entLeadMeetingNotification != null && entLeadMeetingNotification.id != 0)
                {
                    dbCRM.DeleteObject(entLeadMeetingNotification);
                }
                #endregion

                if (NewRecord)
                {
                    dbCRM.LeadMeetings.AddObject(entLeadMeeting);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadMeeting, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_TaskMeetingVoucherNo"))
                    {
                        return frmLeadMeeting_atSaveClick(source, e);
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
        private bool frmLeadMeeting_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginLeadActivity)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginLeadActivity)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginLeadActivity)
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
        private void frmLeadMeeting_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entLeadMeetings = dbCRM.LeadMeetings.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList(); 
                e.SearchEntityList = entLeadMeetings.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    LeadName = x.TB_CRM_LeadHDR.LeadName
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
            entLeadMeeting = dbCRM.LeadMeetings.Where(x => x.id == ID).SingleOrDefault();
            if (entLeadMeeting != null)
            {
                txtVoucherNo.Text = entLeadMeeting.VoucherNo;
                dtVoucherDate.Value = entLeadMeeting.VoucherDate;
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadMeeting.FK_LeadHDRID).SingleOrDefault();
                int iSalutation = entLeadHDR.FK_Salutation;
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtLeadVoucherNo.Text = entLeadHDR.VoucherNo;
                txtLeadVoucherNo.Tag = entLeadHDR.id;
                txtLeadName.Text = entLeadHDR.LeadName;
                txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                txtMeetingSubject.Text = entLeadMeeting.MeetingSubject;
                cmbMeetingMode.SelectedValue = entLeadMeeting.FK_LeadMeetingMode.toInt32();
                cmbAssignedBy.SelectedValue = entLeadMeeting.FK_AssignedBy.toInt32();
                cmbAssignedTo.SelectedValue = entLeadMeeting.FK_AssignedTo.toInt32();
                dtMeetingFrom.Value = entLeadMeeting.MeetingFrom.ToDateTime();
                dtMeetingTo.Value = entLeadMeeting.MeetingTo.ToDateTime();
                cmbStatus.SelectedValue = entLeadMeeting.FK_Status.ToInt32();
                txtNote1.Text = entLeadMeeting.Note1;
                txtNote2.Text = entLeadMeeting.Note2;
                LoadLeadInfo(entLeadHDR.id);

                entLeadMeetingNotification = dbCRM.LeadMeetingNotifications.Where(x => x.FK_LeadMeetingID == entLeadMeeting.id).SingleOrDefault();
            }
        }
        private bool frmLeadMeeting_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mLeadMeeting = new { id = 0, VoucherNo = "", LeadName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mLeadMeeting).id);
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
        private bool frmLeadMeeting_atPrint(object source)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmLeadMeeting_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadMeeting.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadMeeting.FK_LeadHDRID))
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
        private void frmLeadMeeting_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtLeadVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmLeadMeeting_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadMeeting.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadMeeting.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entLeadMeeting.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadMeeting, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entLeadMeeting);
                }
                if (entLeadMeetingNotification != null)
                {
                    dbCRM.DeleteObject(entLeadMeetingNotification);
                }
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void frmLeadMeeting_atAfterDelete(object source)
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
