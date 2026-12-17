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
    public partial class frmLeadTransfer : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        LeadTransfer entLeadTransfer;
        LeadTransferNotification entLeadTransferNotification;
        List<LeadTransfer> entLeadTransfers;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmLeadTransfer()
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
                if (cmbTransferingTo.Text == "")
                {
                    errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entLeadTransfer != null && entLeadTransfer.id != null && entLeadTransfer.id != 0)
                {
                    string sTo = "";
                    int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                    LeadAdditionalHDR entLeadAddHDR = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == iLeadHDRID).SingleOrDefault();
                    int iTransferingTo = cmbTransferingTo.SelectedValue.ToInt32();
                    EmployeeDTL edtl = dbCRM.EmployeeDTLs.Where(x => x.FK_EmployeeID == iTransferingTo).SingleOrDefault();
                    sTo = edtl.Email;
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show(MessageKeys.MsgEmployeeEmailIDNotSet + "(" + cmbTransferingTo.Text + ")");
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.LeadTransfer;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@LeadName@", txtLeadName.Text)
                    .Replace("@LeadOwner@", txtCustomer.Text)
                    .Replace("@CompanyName@", entLeadAddHDR.CompanyName.ToString())
                    .Replace("@FromEmployee@", cmbTransferingFrom.Text)
                    .Replace("@ToEmployee@", cmbTransferingTo.Text)
                    .Replace("@TransferingReason@", txtTransferingReason.Text)
                    .Replace("@Note1@", txtNote1.Text)
                    .Replace("@Note2@", txtNote2.Text);
                    _mailHelper.sSubject = MessageKeys.MsgLeadTransfer;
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
                errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgLeadMustbeSpecified);
                return false;
            }
            if (cmbTransferingTo.Text == "")
            {
                errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                this.Cursor = Cursors.Arrow;
                return false;
            }
            if (entLeadTransfer == null || entLeadTransfer.id == null || entLeadTransfer.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                LeadAdditionalHDR entLeadAddHDR = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == iLeadHDRID).SingleOrDefault();
                int iTransferingTo = cmbTransferingTo.SelectedValue.ToInt32();
                EmployeeDTL edtl = dbCRM.EmployeeDTLs.Where(x => x.FK_EmployeeID == iTransferingTo).SingleOrDefault();
                if (txtLeadVoucherNo.Text.Trim() == "") { return false; }
                if (edtl.Mobile == "") 
                {
                    atMessageBox.Show(MessageKeys.MsgEmployeeMobileNumberNotSet + "(" + cmbTransferingTo.Text + ")");
                    return false; 
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.LeadTransfer;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@LeadName@", txtLeadName.Text);
                sMessage = sMessage.Replace("@LeadOwner@", txtCustomer.Text);
                sMessage = sMessage.Replace("@CompanyName@", entLeadAddHDR.CompanyName.ToString());
                sMessage = sMessage.Replace("@FromEmployee@", cmbTransferingFrom.Text);
                sMessage = sMessage.Replace("@ToEmployee@", cmbTransferingTo.Text);
                sMessage = sMessage.Replace("@TransferingReason@", txtTransferingReason.Text);
                sMessage = sMessage.Replace("@Note1@", txtNote1.Text);
                sMessage = sMessage.Replace("@Note2@", txtNote2.Text);

                string sResult = SMSHelper.SendSMSBash(edtl.Mobile, sMessage);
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
        private void PopulateTransferingFrom()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbTransferingFrom, entEmployees, "Name", "id");
                cmbTransferingFrom.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTransferingTo()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbTransferingTo, entEmployees, "Name", "id");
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
                PopulateTransferingFrom();
                PopulateTransferingTo();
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
                lblTransferingFrom.Enabled = cmbTransferingFrom.Enabled = false;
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMLeadTransfer, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entLeadTransfer = new LeadTransfer();
            entLeadTransferNotification = new LeadTransferNotification();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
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
        private void GetLeadLastEmployee(int _LeadHDRID, int? _RegisterEmployee, int? _ReportToEmployee)
        {
            List<LeadTransfer> entLastTransfers = dbCRM.LeadTransfers.Where(x => x.FK_LeadHDRID == _LeadHDRID).ToList();
            if (entLastTransfers.Count > 0)
            {
                LeadTransfer entLastTransfer = dbCRM.LeadTransfers.Where(x => x.FK_LeadHDRID == _LeadHDRID).LastOrDefault();
                cmbTransferingFrom.SelectedValue = entLastTransfer.FK_ToEmployee;
            }
            else if (_ReportToEmployee != null)
            {
                cmbTransferingFrom.SelectedValue = _ReportToEmployee;
            }
            else
            {
                cmbTransferingFrom.SelectedValue = _RegisterEmployee;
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
                List<UpDownData> _Vouchers = dbCRM.LeadTransfers.OrderByDescending(x => x.id)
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
            int _id = dbCRM.LeadTransfers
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
                    GetLeadLastEmployee(entLeadHDR.id, entLeadHDR.FK_RegisteredBy, entLeadHDR.FK_ReportTo);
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
                    cmbTransferingFrom.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnTransferingTo_Click(object sender, EventArgs e)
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
                        PopulateTransferingTo();
                        cmbTransferingTo.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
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

        #region Framework Events
        private void frmLeadTransfer_atInitialise()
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
        private void frmLeadTransfer_atAfterInitialise()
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
        private void frmLeadTransfer_atNewClick(object source)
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
        private bool frmLeadTransfer_atValidate(object source)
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
                if (cmbTransferingFrom.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbTransferingFrom, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbTransferingFrom.Focus();
                    return false;
                }
                if (cmbTransferingTo.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbTransferingTo.Focus();
                    return false;
                }
                if (cmbTransferingFrom.Text == cmbTransferingTo.Text)
                {
                    errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeShouldBeDifferent);
                    cmbTransferingTo.Focus();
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
        private bool frmLeadTransfer_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entLeadTransfer = new LeadTransfer();
                    entLeadTransfer.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_LeadTransfer
                entLeadTransfer.ModifiedDate = DateTime.Now;
                entLeadTransfer.ContextID = (int)EnContextID.CRM_frmLeadTransfer;
                entLeadTransfer.LocationID = GlobalFunctions.LoginLocationID;
                entLeadTransfer.LoginUserID = GlobalFunctions.LoginUserID;
                entLeadTransfer.VoucherNo = txtVoucherNo.Text;
                entLeadTransfer.VoucherDate = dtVoucherDate.Value;
                entLeadTransfer.FK_LeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                entLeadTransfer.FK_FromEmployee = cmbTransferingFrom.SelectedValue.ToInt32();
                entLeadTransfer.FK_ToEmployee = cmbTransferingTo.SelectedValue.ToInt32();
                entLeadTransfer.TransferingReason = txtTransferingReason.Text;
                entLeadTransfer.Note1 = txtNote1.Text;
                entLeadTransfer.Note2 = txtNote2.Text;
                entLeadTransfer.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entLeadTransfer.Cancelled = false;
                entLeadTransfer.IsActive = true;
                #endregion

                #region Inactive Remaining Transfer
                entLeadTransfers = dbCRM.LeadTransfers.Where(x => x.FK_LeadHDRID == entLeadTransfer.FK_LeadHDRID).ToList();
                if (NewRecord && entLeadTransfers.Count > 0)
                {
                    foreach (LeadTransfer entLeadTransf in entLeadTransfers)
                    {
                        entLeadTransf.IsActive = false;
                        dbCRM.ObjectStateManager.ChangeObjectState(entLeadTransf, EntityState.Modified);
                    }
                }
                #endregion

                #region Save Data into TB_CRM_LeadTransferNotification
                if (entLeadTransferNotification != null)
                {
                    entLeadTransferNotification.FK_LeadTransferID = entLeadTransfer.id;
                    if (NewRecord)
                    {
                        dbCRM.LeadTransferNotifications.AddObject(entLeadTransferNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entLeadTransferNotification, EntityState.Modified);
                    }
                }
                #endregion

                #region Update HandledOrClosedEmployee TB_CRM_LeadHDR
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadTransfer.FK_LeadHDRID).SingleOrDefault();
                entLeadHDR.FK_HandledOrClosedBy = cmbTransferingTo.SelectedValue.ToInt32();
                dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                #endregion

                if (NewRecord)
                {
                    dbCRM.LeadTransfers.AddObject(entLeadTransfer);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadTransfer, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_LeadTransferVoucherNo"))
                    {
                        return frmLeadTransfer_atSaveClick(source, e);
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
        private bool frmLeadTransfer_atAfterSave(object source)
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
        private void frmLeadTransfer_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entLeadTransfers = dbCRM.LeadTransfers.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entLeadTransfers.Select(x => new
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
            entLeadTransfer = dbCRM.LeadTransfers.Where(x => x.id == ID).SingleOrDefault();
            if (entLeadTransfer != null)
            {
                txtVoucherNo.Text = entLeadTransfer.VoucherNo;
                dtVoucherDate.Value = entLeadTransfer.VoucherDate;
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadTransfer.FK_LeadHDRID).SingleOrDefault();
                int iSalutation = entLeadHDR.FK_Salutation;
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtLeadVoucherNo.Text = entLeadHDR.VoucherNo;
                txtLeadVoucherNo.Tag = entLeadHDR.id;
                txtLeadName.Text = entLeadHDR.LeadName;
                txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                cmbTransferingFrom.SelectedValue = entLeadTransfer.FK_FromEmployee;
                cmbTransferingTo.SelectedValue = entLeadTransfer.FK_ToEmployee;
                txtTransferingReason.Text = entLeadTransfer.TransferingReason;
                txtNote1.Text = entLeadTransfer.Note1;
                txtNote2.Text = entLeadTransfer.Note2;
                LoadLeadInfo(entLeadHDR.id);

                entLeadTransferNotification = dbCRM.LeadTransferNotifications.Where(x => x.FK_LeadTransferID == ID).SingleOrDefault();
            }
        }
        private bool frmLeadTransfer_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mLeadTransfer = new { id = 0, VoucherNo = "", LeadName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mLeadTransfer).id);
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
        private bool frmLeadTransfer_atPrint(object source)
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
        private bool frmLeadTransfer_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadTransfer.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadTransfer.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                if (entLeadTransfer.IsActive == false)
                {
                    MessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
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
        private void frmLeadTransfer_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                lblTransferingFrom.Enabled = cmbTransferingFrom.Enabled = false;
                txtLeadVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmLeadTransfer_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadTransfer.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadTransfer.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                if (entLeadTransfer.IsActive == false)
                {
                    MessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entLeadTransfer.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadTransfer, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entLeadTransfer);
                }
                if (entLeadTransferNotification != null)
                {
                    dbCRM.DeleteObject(entLeadTransferNotification);
                }

                #region Activate Prev Last One
                entLeadTransfers = dbCRM.LeadTransfers.Where(x => x.id != entLeadTransfer.id && x.Cancelled == false).ToList();
                if (entLeadTransfers.Count > 0)
                {
                    LeadTransfer _LastTransfer = entLeadTransfers.LastOrDefault();
                    _LastTransfer.IsActive = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(_LastTransfer, EntityState.Modified);

                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadTransfer.FK_LeadHDRID).SingleOrDefault();
                    entLeadHDR.FK_HandledOrClosedBy = _LastTransfer.FK_ToEmployee;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                }
                else
                {
                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadTransfer.FK_LeadHDRID).SingleOrDefault();
                    if (entLeadHDR.FK_ReportTo != null)
                        entLeadHDR.FK_HandledOrClosedBy = entLeadHDR.FK_ReportTo;
                    else
                        entLeadHDR.FK_HandledOrClosedBy = entLeadHDR.FK_RegisteredBy;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                }
                #endregion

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
        private void frmLeadTransfer_atAfterDelete(object source)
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
