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
using atACC.CRM.Masters.Forms;


namespace atACC.CRM.Transactions
{
    public partial class frmDealTransfer : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        DealTransfer entDealTransfer;
        DealTransferNotification entDealTransferNotification;
        List<DealTransfer> entDealTransfers;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmDealTransfer()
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
                if (txtDealVoucherNo.Text == "")
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (cmbTransferingTo.Text == "")
                {
                    errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entDealTransfer != null && entDealTransfer.id != null && entDealTransfer.id != 0)
                {
                    string sTo = "";
                    int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                    DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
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
                    sBody = _Message.DealTransfer;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@DealName@", txtDealName.Text)
                    .Replace("@DealOwner@", txtCustomer.Text)
                    .Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString())
                    .Replace("@FromEmployee@", cmbTransferingFrom.Text)
                    .Replace("@ToEmployee@", cmbTransferingTo.Text)
                    .Replace("@TransferingReason@", txtTransferingReason.Text)
                    .Replace("@Note1@", txtNote1.Text)
                    .Replace("@Note2@", txtNote2.Text);
                    _mailHelper.sSubject = MessageKeys.MsgDealTransfer;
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
            if (txtDealVoucherNo.Text == "")
            {
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                return false;
            }
            if (cmbTransferingTo.Text == "")
            {
                errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                this.Cursor = Cursors.Arrow;
                return false;
            }
            if (entDealTransfer == null || entDealTransfer.id == null || entDealTransfer.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
                int iTransferingTo = cmbTransferingTo.SelectedValue.ToInt32();
                EmployeeDTL edtl = dbCRM.EmployeeDTLs.Where(x => x.FK_EmployeeID == iTransferingTo).SingleOrDefault();
                if (txtDealVoucherNo.Text.Trim() == "") { return false; }
                if (edtl.Mobile == "")
                {
                    atMessageBox.Show(MessageKeys.MsgEmployeeMobileNumberNotSet + "(" + cmbTransferingTo.Text + ")");
                    return false;
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.DealTransfer;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@DealName@", txtDealName.Text);
                sMessage = sMessage.Replace("@DealOwner@", txtCustomer.Text);
                sMessage = sMessage.Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString());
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMDealTransfer, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entDealTransfer = new DealTransfer();
            entDealTransferNotification = new DealTransferNotification();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            atDealInfo.Visible = false; atDealInfo.DealRating = 0;
            txtDealVoucherNo.Tag = null;
        }
        private void LoadDealInfo(int DealHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("DealHDRID", DealHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetDealDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atDealInfo.DealName = row["DealName"].ToString();
                atDealInfo.MobileNo = row["MobileNumber"].ToString();
                atDealInfo.DealSource = row["DealSource"].ToString();
                atDealInfo.DealMode = row["DealMode"].ToString();
                atDealInfo.DealStatus = row["DealStatus"].ToString();
                atDealInfo.DealRating = row["RatingOfDeal"].ToInt32();
            }
        }
        private void GetDealLastEmployee(int _DealHDRID, int? _RegisterEmployee, int? _ReportToEmployee)
        {
            List<DealTransfer> entLastTransfers = dbCRM.DealTransfers.Where(x => x.FK_DealHDRID == _DealHDRID).ToList();
            if (entLastTransfers.Count > 0)
            {
                DealTransfer entLastTransfer = dbCRM.DealTransfers.Where(x => x.FK_DealHDRID == _DealHDRID).LastOrDefault();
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
                List<UpDownData> _Vouchers = dbCRM.DealTransfers.OrderByDescending(x => x.id)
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
            int _id = dbCRM.DealTransfers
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
        private void txtDealVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchDealView frm = new SearchDealView(txtDealVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVDealStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDealVoucherNo.Tag = frm.SelectedDealID;
                    txtDealVoucherNo.Text = frm.SelectedVoucherNo;
                    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == frm.SelectedDealID).SingleOrDefault();
                    int iSalutation = entDealHDR.FK_Salutation;
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtDealName.Text = entDealHDR.DealName;
                    txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                    txtDealVoucherNo.SelectAll();
                    GetDealLastEmployee(entDealHDR.id, entDealHDR.FK_RegisteredBy, entDealHDR.FK_ReportTo);
                    e.Handled = true;
                    if (txtDealVoucherNo.Text != string.Empty)
                    {
                        LoadDealInfo(frm.SelectedDealID);
                        atDealInfo.Visible = true;
                    }
                    else
                    {
                        atDealInfo.Visible = false;
                    }
                }
                else
                {
                    txtDealName.Text = txtDealName.Text = txtCustomer.Text = "";
                    txtDealName.SelectionStart = txtDealName.Text.Length;
                    txtDealName.Tag = null;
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
        private void txtDealVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_Leave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        private void txtDealVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_MouseMove(object sender, MouseEventArgs e)
        {
            atDealInfo.Visible = false;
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
        private void frmDealTransfer_atInitialise()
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
        private void frmDealTransfer_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmDealTransfer_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmDealTransfer_atValidate(object source)
        {
            try
            {
                if (txtDealVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    txtDealVoucherNo.Focus();
                    return false;
                }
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
                    int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                    if (CRMGlobalMethods.CheckDealIsClosed(iDealHDRID))
                    {
                        atMessageBox.Show(MessageKeys.MsgDealAlreadyClosedCannotCreateNewVoucher);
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
        private bool frmDealTransfer_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entDealTransfer = new DealTransfer();
                    entDealTransferNotification = new DealTransferNotification();
                    entDealTransfer.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_DealTransfer
                entDealTransfer.ModifiedDate = DateTime.Now;
                entDealTransfer.ContextID = (int)EnContextID.CRM_frmDealTransfer;
                entDealTransfer.LocationID = GlobalFunctions.LoginLocationID;
                entDealTransfer.LoginUserID = GlobalFunctions.LoginUserID;
                entDealTransfer.VoucherNo = txtVoucherNo.Text;
                entDealTransfer.VoucherDate = dtVoucherDate.Value;
                entDealTransfer.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                entDealTransfer.FK_FromEmployee = cmbTransferingFrom.SelectedValue.ToInt32();
                entDealTransfer.FK_ToEmployee = cmbTransferingTo.SelectedValue.ToInt32();
                entDealTransfer.TransferingReason = txtTransferingReason.Text;
                entDealTransfer.Note1 = txtNote1.Text;
                entDealTransfer.Note2 = txtNote2.Text;
                entDealTransfer.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entDealTransfer.Cancelled = false;
                entDealTransfer.IsActive = true;
                #endregion

                #region Inactive Remaining Transfer
                entDealTransfers = dbCRM.DealTransfers.Where(x => x.FK_DealHDRID == entDealTransfer.FK_DealHDRID).ToList();
                if (NewRecord && entDealTransfers.Count > 0)
                {
                    foreach (DealTransfer entDealTransf in entDealTransfers)
                    {
                        entDealTransf.IsActive = false;
                        dbCRM.ObjectStateManager.ChangeObjectState(entDealTransf, EntityState.Modified);
                    }
                }
                #endregion

                #region Save Data into TB_CRM_DealTransferNotification
                if (entDealTransferNotification != null)
                {
                    entDealTransferNotification.FK_DealTransferID = entDealTransfer.id;
                    if (NewRecord)
                    {
                        dbCRM.DealTransferNotifications.AddObject(entDealTransferNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entDealTransferNotification, EntityState.Modified);
                    }
                }
                #endregion

                #region Update HandledOrClosedEmployee TB_CRM_DealHDR
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entDealTransfer.FK_DealHDRID).SingleOrDefault();
                entDealHDR.FK_HandledOrClosedBy = cmbTransferingTo.SelectedValue.ToInt32();
                dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                #endregion

                if (NewRecord)
                {
                    dbCRM.DealTransfers.AddObject(entDealTransfer);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealTransfer, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_DealTransferVoucherNo"))
                    {
                        return frmDealTransfer_atSaveClick(source, e);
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
        private bool frmDealTransfer_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginDealActivity)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginDealActivity)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginDealActivity)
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
        private void frmDealTransfer_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entDealTransfers = dbCRM.DealTransfers.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entDealTransfers.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    DealName = x.TB_CRM_DealHDR.DealName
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
            entDealTransfer = dbCRM.DealTransfers.Where(x => x.id == ID).SingleOrDefault();
            if (entDealTransfer != null)
            {
                txtVoucherNo.Text = entDealTransfer.VoucherNo;
                dtVoucherDate.Value = entDealTransfer.VoucherDate;
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entDealTransfer.FK_DealHDRID).SingleOrDefault();
                int iSalutation = entDealHDR.FK_Salutation;
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtDealVoucherNo.Text = entDealHDR.VoucherNo;
                txtDealVoucherNo.Tag = entDealHDR.id;
                txtDealName.Text = entDealHDR.DealName;
                txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                cmbTransferingFrom.SelectedValue = entDealTransfer.FK_FromEmployee;
                cmbTransferingTo.SelectedValue = entDealTransfer.FK_ToEmployee;
                txtTransferingReason.Text = entDealTransfer.TransferingReason;
                txtNote1.Text = entDealTransfer.Note1;
                txtNote2.Text = entDealTransfer.Note2;
                LoadDealInfo(entDealHDR.id);

                entDealTransferNotification = dbCRM.DealTransferNotifications.Where(x => x.FK_DealTransferID == ID).SingleOrDefault();
            }
        }
        private bool frmDealTransfer_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mDealTransfer = new { id = 0, VoucherNo = "", DealName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mDealTransfer).id);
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
        private bool frmDealTransfer_atPrint(object source)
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
        private bool frmDealTransfer_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entDealTransfer.FK_DealHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (entDealTransfer.IsActive == false)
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
        private void frmDealTransfer_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                lblTransferingFrom.Enabled = cmbTransferingFrom.Enabled = false;
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmDealTransfer_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entDealTransfer.FK_DealHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (entDealTransfer.IsActive == false)
                {
                    MessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entDealTransfer.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealTransfer, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entDealTransfer);
                }
                if (entDealTransferNotification != null)
                {
                    dbCRM.DeleteObject(entDealTransferNotification);
                }

                #region Activate Prev Last One
                entDealTransfers = dbCRM.DealTransfers.Where(x => x.id != entDealTransfer.id && x.Cancelled == false).ToList();
                if (entDealTransfers.Count > 0)
                {
                    DealTransfer _LastTransfer = entDealTransfers.LastOrDefault();
                    _LastTransfer.IsActive = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(_LastTransfer, EntityState.Modified);

                    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entDealTransfer.FK_DealHDRID).SingleOrDefault();
                    entDealHDR.FK_HandledOrClosedBy = _LastTransfer.FK_ToEmployee;
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                }
                else
                {
                    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entDealTransfer.FK_DealHDRID).SingleOrDefault();
                    if (entDealHDR.FK_ReportTo != null)
                        entDealHDR.FK_HandledOrClosedBy = entDealHDR.FK_ReportTo;
                    else
                        entDealHDR.FK_HandledOrClosedBy = entDealHDR.FK_RegisteredBy;
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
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
        private void frmDealTransfer_atAfterDelete(object source)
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
