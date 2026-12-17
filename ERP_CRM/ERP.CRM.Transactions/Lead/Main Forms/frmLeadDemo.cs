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
    public partial class frmLeadDemo : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        LeadDemo entLeadDemo;
        LeadDemoNotification entLeadDemoNotification;
        List<LeadDemo> entLeadDemos;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmLeadDemo()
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
                if (entLeadDemo != null && entLeadDemo.id != null && entLeadDemo.id != 0)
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
                    sBody = _Message.LeadDemo;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@LeadName@", txtLeadName.Text)
                    .Replace("@LeadOwner@", txtCustomer.Text)
                    .Replace("@CompanyName@", entLeadAddHDR.CompanyName.ToString())
                    .Replace("@DemoMode@", cmbDemoMode.Text)
                    .Replace("@AssignedTo@", cmbAssignedTo.Text)
                    .Replace("@DemoFrom@", dtDemoFrom.Value.ToString())
                    .Replace("@DemoTo@", dtDemoTo.Value.ToShortTimeString())
                    .Replace("@DemoCount@", txtDemoCount.Value.ToString())
                    .Replace("@DemoStatus@", cmbStatus.Text)
                    .Replace("@Note1@", txtNote1.Text)
                    .Replace("@Note2@", txtNote2.Text);
                    _mailHelper.sSubject = MessageKeys.MsgLeadDemo;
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
            if (entLeadDemo == null || entLeadDemo.id == null || entLeadDemo.id == 0)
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
                string sMessage = _Message.LeadDemo;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@LeadName@", txtLeadName.Text);
                sMessage = sMessage.Replace("@LeadOwner@", txtCustomer.Text);
                sMessage = sMessage.Replace("@CompanyName@", entLeadAddHDR.CompanyName.ToString());
                sMessage = sMessage.Replace("@DemoMode@", cmbDemoMode.Text);
                sMessage = sMessage.Replace("@AssignedTo@", cmbAssignedTo.Text);
                sMessage = sMessage.Replace("@DemoFrom@", dtDemoFrom.Value.ToString());
                sMessage = sMessage.Replace("@DemoTo@", dtDemoTo.Value.ToShortTimeString());
                sMessage = sMessage.Replace("@DemoCount@", txtDemoCount.Text);
                sMessage = sMessage.Replace("@DemoStatus@", cmbStatus.Text);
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
        private void PopulateDemoMode()
        {
            try
            {
                cmbDemoMode.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbDemoMode.ValueMember = "id";
                cmbDemoMode.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.DemoMode)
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
                #region Demo Mode
                PopulateDemoMode();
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
                txtDemoCount.Value = 1;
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMLeadDemo, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entLeadDemo = new LeadDemo();
            entLeadDemoNotification = new LeadDemoNotification();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtDemoFrom.SetCustomFormat();
            dtDemoTo.SetCustomFormat();
            dtDemoFrom.DisbaleShortDateTimeFormat = true;
            dtDemoTo.DisbaleShortDateTimeFormat = true;
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtDemoFrom.Value = DateTime.Now;
            dtDemoFrom.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtDemoTo.Value = DateTime.Now;
            dtDemoTo.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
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
        private void SetLeadDemoCount(int _LeadHDR)
        {
            try
            {
                List<LeadDemo> demoCount = dbCRM.LeadDemoes.Where(x => x.FK_LeadHDRID == _LeadHDR).ToList();
                if (demoCount.Count > 0)
                {
                    txtDemoCount.Value = demoCount.Count + 1;
                }
                else
                {
                    txtDemoCount.Value = 1;
                }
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
                List<UpDownData> _Vouchers = dbCRM.LeadDemoes.OrderByDescending(x => x.id)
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
            int _id = dbCRM.LeadDemoes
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
        private void frmLeadDemo_Load(object sender, EventArgs e)
        {
            txtLeadVoucherNo.Focus(); 
        }
        private void btnDemoCountPlus_Click(object sender, EventArgs e)
        {
            int x = txtDemoCount.Value.ToInt32();
            x += 1;
            txtDemoCount.Text = x.ToString();
        }
        private void btnDemoCountMinus_Click(object sender, EventArgs e)
        {
            if (txtDemoCount.Value > 1)
            {
                int x = txtDemoCount.Value.ToInt32();
                x -= 1;
                txtDemoCount.Text = x.ToString();
            }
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
                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x=>x.id == frm.SelectedLeadID).SingleOrDefault();
                    int iSalutation = entLeadHDR.FK_Salutation;
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtLeadName.Text = entLeadHDR.LeadName;
                    txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                    txtLeadVoucherNo.SelectAll();
                    SetLeadDemoCount(frm.SelectedLeadID);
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
        private void btnCreateNewDemoMode_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.DemoMode;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgDemoMode;
                mvView.ShowDialog();
                PopulateDemoMode();
                cmbDemoMode.SelectedValue = mvView.CurrentID;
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
        private void txtDemoCount_KeyDown(object sender, KeyEventArgs e)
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
        private void frmLeadDemo_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = true;
                SettingsButton.Visible = PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmLeadDemo_atAfterInitialise()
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
        private void frmLeadDemo_atNewClick(object source)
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
        private bool frmLeadDemo_atValidate(object source)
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
                if (dtDemoFrom.Value > dtDemoTo.Value)
                {
                    errProvider.SetError(dtDemoTo, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    cmbDemoMode.Focus();
                    return false;
                }
                if (dtDemoFrom.Value < dtVoucherDate.Value)
                {
                    errProvider.SetError(dtDemoFrom, MessageKeys.MsgVocherDateShouldBeLessThanDemoFromDate);
                    dtDemoFrom.Focus();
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
        private bool frmLeadDemo_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entLeadDemo = new LeadDemo();
                    entLeadDemo.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_LeadDemo
                entLeadDemo.ModifiedDate = DateTime.Now;
                entLeadDemo.ContextID = (int)EnContextID.CRM_frmLeadDemo;
                entLeadDemo.LocationID = GlobalFunctions.LoginLocationID;
                entLeadDemo.LoginUserID = GlobalFunctions.LoginUserID;
                entLeadDemo.VoucherNo = txtVoucherNo.Text;
                entLeadDemo.VoucherDate = dtVoucherDate.Value;
                entLeadDemo.FK_LeadHDRID = txtLeadVoucherNo.Tag.ToInt32();   
                entLeadDemo.FK_LeadDemoMode = cmbDemoMode.SelectedValue.ToInt32();
                entLeadDemo.FK_AssignedBy = cmbAssignedBy.SelectedValue.ToInt32();
                entLeadDemo.FK_AssignedTo = cmbAssignedTo.SelectedValue.ToInt32();
                entLeadDemo.DemoFrom = dtDemoFrom.Value;
                entLeadDemo.DemoTo = dtDemoTo.Value;
                entLeadDemo.FK_Status = cmbStatus.SelectedValue.ToInt32();
                entLeadDemo.DemoCount = Convert.ToByte(txtDemoCount.Value);
                entLeadDemo.Note1 = txtNote1.Text;
                entLeadDemo.Note2 = txtNote2.Text;
                entLeadDemo.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entLeadDemo.Cancelled = false;
                #endregion

                #region Save Data into TB_CRM_LeadDemoNotification
                if (entLeadDemo.FK_Status != (int)atACC.CRM.ORM.ENMVActivityStatus.Close)
                {
                    if (entLeadDemoNotification == null)
                    {
                        entLeadDemoNotification = new LeadDemoNotification();
                    }
                    entLeadDemoNotification.FK_LeadDemoID = entLeadDemo.id;
                    if (entLeadDemoNotification.id == 0)
                    {
                        dbCRM.LeadDemoNotifications.AddObject(entLeadDemoNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entLeadDemoNotification, EntityState.Modified);
                    }
                }
                else if (entLeadDemoNotification != null && entLeadDemoNotification.id != 0)
                {
                    dbCRM.DeleteObject(entLeadDemoNotification);
                }
                #endregion

                if (NewRecord)
                {
                    dbCRM.LeadDemoes.AddObject(entLeadDemo);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadDemo, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_LeadDemoVoucherNo"))
                    {
                        return frmLeadDemo_atSaveClick(source, e);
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
        private bool frmLeadDemo_atAfterSave(object source)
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
        private void frmLeadDemo_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entLeadDemos = dbCRM.LeadDemoes.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entLeadDemos.Select(x => new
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
            entLeadDemo = dbCRM.LeadDemoes.Where(x => x.id == ID).SingleOrDefault();
            if (entLeadDemo != null)
            {
                txtVoucherNo.Text = entLeadDemo.VoucherNo;
                dtVoucherDate.Value = entLeadDemo.VoucherDate;
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadDemo.FK_LeadHDRID).SingleOrDefault();
                int iSalutation = entLeadHDR.FK_Salutation;
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtLeadVoucherNo.Text = entLeadHDR.VoucherNo;
                txtLeadVoucherNo.Tag = entLeadHDR.id;
                txtLeadName.Text = entLeadHDR.LeadName;
                txtCustomer.Text = Saluation + entLeadHDR.LeadOwner; 
                cmbDemoMode.SelectedValue = entLeadDemo.FK_LeadDemoMode.toInt32();
                cmbAssignedBy.SelectedValue = entLeadDemo.FK_AssignedBy.toInt32();
                cmbAssignedTo.SelectedValue = entLeadDemo.FK_AssignedTo.toInt32();
                dtDemoFrom.Value = entLeadDemo.DemoFrom.ToDateTime();
                dtDemoTo.Value = entLeadDemo.DemoTo.ToDateTime();
                cmbStatus.SelectedValue = entLeadDemo.FK_Status.ToInt32();
                txtDemoCount.Text = entLeadDemo.DemoCount.ToString();
                txtNote1.Text = entLeadDemo.Note1;
                txtNote2.Text = entLeadDemo.Note2;
                LoadLeadInfo(entLeadHDR.id);

                entLeadDemoNotification = dbCRM.LeadDemoNotifications.Where(x => x.FK_LeadDemoID == entLeadDemo.id).SingleOrDefault();
            }
        }
        private bool frmLeadDemo_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mLeadDemo = new { id = 0, VoucherNo = "", LeadName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mLeadDemo).id);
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
        private bool frmLeadDemo_atPrint(object source)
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
        private bool frmLeadDemo_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadDemo.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadDemo.FK_LeadHDRID))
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
        private void frmLeadDemo_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool frmLeadDemo_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadDemo.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadDemo.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entLeadDemo.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadDemo, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entLeadDemo);
                }
                if (entLeadDemoNotification != null)
                {
                    dbCRM.DeleteObject(entLeadDemoNotification);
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
        private void frmLeadDemo_atAfterDelete(object source)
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
