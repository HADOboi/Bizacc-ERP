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
    public partial class frmSupportTransfer : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        SupportTransfer entSupportTransfer;
        SupportTransferNotification entSupportTransferNotification;
        List<SupportTransfer> entSupportTransfers;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmSupportTransfer()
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
                if (txtSupportVoucherNo.Text == "")
                {
                    errProvider.SetError(txtSupportVoucherNo, MessageKeys.MsgSupportVoucherMustBeSpecified);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (cmbTransferingTo.Text == "")
                {
                    errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entSupportTransfer != null && entSupportTransfer.id != null && entSupportTransfer.id != 0)
                {
                    string sTo = "";
                    int iSupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                    int iPartyID = dbCRM.SupportHDRs.Where(x=>x.id == iSupportHDRID).SingleOrDefault().FK_PartyID.ToInt32();
                    CRMPartyDTL pdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == iPartyID).SingleOrDefault();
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
                    sBody = _Message.SupportTransfer;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                                .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                                .Replace("@SupportVoucherNo@", txtSupportVoucherNo.Text)
                                .Replace("@TokenNumber@", txtTokenNumber.Text)
                                .Replace("@PartyName@", txtParty.Text)
                                .Replace("@CompanyName@", pdtl.CompanyName.ToString())
                                .Replace("@FromEmployee@", cmbTransferingFrom.Text)
                                .Replace("@ToEmployee@", cmbTransferingTo.Text)
                                .Replace("@TransferingReason@", txtTransferingReason.Text)
                                .Replace("@Note1@", txtNote1.Text)
                                .Replace("@Note2@", txtNote2.Text);
                    _mailHelper.sSubject = MessageKeys.MsgSupportTransfer;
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
            if (txtSupportVoucherNo.Text == "")
            {
                errProvider.SetError(txtSupportVoucherNo, MessageKeys.MsgSupportVoucherMustBeSpecified);
                return false;
            }
            if (cmbTransferingTo.Text == "")
            {
                errProvider.SetError(cmbTransferingTo, MessageKeys.MsgEmployeeMustBeChosen);
                this.Cursor = Cursors.Arrow;
                return false;
            }
            if (entSupportTransfer == null || entSupportTransfer.id == null || entSupportTransfer.id != 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iSupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                int iPartyID = dbCRM.SupportHDRs.Where(x => x.id == iSupportHDRID).SingleOrDefault().FK_PartyID.ToInt32();
                CRMPartyDTL pdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == iPartyID).SingleOrDefault();
                int iTransferingTo = cmbTransferingTo.SelectedValue.ToInt32();
                EmployeeDTL edtl = dbCRM.EmployeeDTLs.Where(x => x.FK_EmployeeID == iTransferingTo).SingleOrDefault();
                if (txtSupportVoucherNo.Text.Trim() == "") { return false; }
                if (edtl.Mobile == "")
                {
                    atMessageBox.Show(MessageKeys.MsgEmployeeMobileNumberNotSet + "(" + cmbTransferingTo.Text + ")");
                    return false;
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.SupportTransfer;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text)
                                .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                                .Replace("@SupportVoucherNo@", txtSupportVoucherNo.Text)
                                .Replace("@TokenNumber@", txtTokenNumber.Text)
                                .Replace("@PartyName@", txtParty.Text)
                                .Replace("@CompanyName@", pdtl.CompanyName.ToString())
                                .Replace("@FromEmployee@", cmbTransferingFrom.Text)
                                .Replace("@ToEmployee@", cmbTransferingTo.Text)
                                .Replace("@TransferingReason@", txtTransferingReason.Text)
                                .Replace("@Note1@", txtNote1.Text)
                                .Replace("@Note2@", txtNote2.Text);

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
                 txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMSupportTransfer, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entSupportTransfer = new SupportTransfer();
            entSupportTransferNotification = new SupportTransferNotification();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            txtSupportVoucherNo.Tag = null;
        }
        private void GetSupportLastEmployee(int _SupportHDRID, int? _RegisterEmployee, int? _ReportToEmployee)
        {
            List<SupportTransfer> entLastTransfers = dbCRM.SupportTransfers.Where(x => x.FK_SupportHDRID == _SupportHDRID).ToList();
            if (entLastTransfers.Count > 0)
            {
                SupportTransfer entLastTransfer = dbCRM.SupportTransfers.Where(x => x.FK_SupportHDRID == _SupportHDRID).LastOrDefault();
                cmbTransferingFrom.SelectedValue = entLastTransfer.FK_TransferTo;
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
                List<UpDownData> _Vouchers = dbCRM.SupportTransfers.OrderByDescending(x => x.id)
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
            int _id = dbCRM.SupportTransfers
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
        private void txtSupportVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchSupportView frm = new SearchSupportView(txtSupportVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVSupportStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupportVoucherNo.Tag = frm.SelectedSupportID;
                    txtSupportVoucherNo.Text = frm.SelectedVoucherNo;
                    txtParty.Text = frm.SelectedParty;
                    txtTokenNumber.Value = frm.SelectedTokenNumber;
                    txtSupportVoucherNo.SelectAll();
                    SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == frm.SelectedSupportID).SingleOrDefault();
                    GetSupportLastEmployee(entSupportHDR.id, entSupportHDR.FK_RegisteredBy, entSupportHDR.FK_ReportTo);
                    e.Handled = true;

                }
                else
                {
                    txtSupportVoucherNo.Text = txtParty.Text = txtTokenNumber.Text = "";
                    txtSupportVoucherNo.SelectionStart = txtSupportVoucherNo.Text.Length;
                    txtSupportVoucherNo.Tag = null;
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
        private void frmSupportTransfer_atInitialise()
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
        private void frmSupportTransfer_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtSupportVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmSupportTransfer_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtSupportVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmSupportTransfer_atValidate(object source)
        {
            try
            {
                if (txtSupportVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSupportVoucherNo, MessageKeys.MsgSupportVoucherMustBeSpecified);
                    txtSupportVoucherNo.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgNameMustBeEntered);
                    txtParty.Focus();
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
                    int iSupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                    if (CRMGlobalMethods.CheckSupportIsClosed(iSupportHDRID))
                    {
                        atMessageBox.Show(MessageKeys.MsgSupportAlreadyClosedCannotCreateNewVoucher);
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
        private bool frmSupportTransfer_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entSupportTransfer = new SupportTransfer();
                    entSupportTransferNotification = new SupportTransferNotification();
                    entSupportTransfer.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_SupportTransfer
                entSupportTransfer.ModifiedDate = DateTime.Now;
                entSupportTransfer.ContextID = (int)EnContextID.CRM_frmSupportTransfer;
                entSupportTransfer.LocationID = GlobalFunctions.LoginLocationID;
                entSupportTransfer.LoginUserID = GlobalFunctions.LoginUserID;
                entSupportTransfer.VoucherNo = txtVoucherNo.Text;
                entSupportTransfer.VoucherDate = dtVoucherDate.Value;
                entSupportTransfer.FK_SupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                entSupportTransfer.FK_TransferFrom = cmbTransferingFrom.SelectedValue.ToInt32();
                entSupportTransfer.FK_TransferTo = cmbTransferingTo.SelectedValue.ToInt32();
                entSupportTransfer.TransferingReason = txtTransferingReason.Text;
                entSupportTransfer.Note1 = txtNote1.Text;
                entSupportTransfer.Note2 = txtNote2.Text;
                entSupportTransfer.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSupportTransfer.Cancelled = false;
                entSupportTransfer.IsActive = true;
                #endregion

                #region Inactive Remaining Transfer
                entSupportTransfers = dbCRM.SupportTransfers.Where(x => x.FK_SupportHDRID == entSupportTransfer.FK_SupportHDRID).ToList();
                if (NewRecord && entSupportTransfers.Count > 0)
                {
                    foreach (SupportTransfer entSupportTransf in entSupportTransfers)
                    {
                        entSupportTransf.IsActive = false;
                        dbCRM.ObjectStateManager.ChangeObjectState(entSupportTransf, EntityState.Modified);
                    }
                }
                #endregion

                #region Save Data into TB_CRM_SupportTransferNotification
                if (entSupportTransferNotification != null)
                {
                    entSupportTransferNotification.FK_SupportTransferID = entSupportTransfer.id;
                    if (NewRecord)
                    {
                        dbCRM.SupportTransferNotifications.AddObject(entSupportTransferNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entSupportTransferNotification, EntityState.Modified);
                    }
                }
                #endregion

                #region Update HandledOrClosedEmployee TB_CRM_SupportHDR
                SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == entSupportTransfer.FK_SupportHDRID).SingleOrDefault();
                entSupportHDR.FK_HandledOrClosedBy = cmbTransferingTo.SelectedValue.ToInt32();
                dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
                #endregion

                if (NewRecord)
                {
                    dbCRM.SupportTransfers.AddObject(entSupportTransfer);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportTransfer, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_SupportTransferVoucherNo"))
                    {
                        return frmSupportTransfer_atSaveClick(source, e);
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
        private bool frmSupportTransfer_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginSupportActivity)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginSupportActivity)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginSupportActivity)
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
        private void frmSupportTransfer_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entSupportTransfers = dbCRM.SupportTransfers.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entSupportTransfers.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    SupportVoucher = x.TB_CRM_SupportHDR.VoucherNo,
                    Party = x.TB_CRM_SupportHDR.TB_ADM_Party.Name,
                    TokenNumber = x.TB_CRM_SupportHDR.TokenNumber.ToString(),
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
            entSupportTransfer = dbCRM.SupportTransfers.Where(x => x.id == ID).SingleOrDefault();
            if (entSupportTransfer != null)
            {
                txtVoucherNo.Text = entSupportTransfer.VoucherNo;
                dtVoucherDate.Value = entSupportTransfer.VoucherDate;
                SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == entSupportTransfer.FK_SupportHDRID).SingleOrDefault();
                
                txtSupportVoucherNo.Text = entSupportHDR.VoucherNo;
                txtSupportVoucherNo.Tag = entSupportHDR.id;
                txtParty.Text = entSupportHDR.TB_ADM_Party.Name;
                txtTokenNumber.Value = entSupportHDR.TokenNumber.ToInt32();
                cmbTransferingFrom.SelectedValue = entSupportTransfer.FK_TransferFrom;
                cmbTransferingTo.SelectedValue = entSupportTransfer.FK_TransferTo;
                txtTransferingReason.Text = entSupportTransfer.TransferingReason;
                txtNote1.Text = entSupportTransfer.Note1;
                txtNote2.Text = entSupportTransfer.Note2;

                entSupportTransferNotification = dbCRM.SupportTransferNotifications.Where(x => x.FK_SupportTransferID == ID).SingleOrDefault();
            }
        }
        private bool frmSupportTransfer_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mSupportTransfer = new { id = 0, VoucherNo = "", SupportVoucher = "", Party = "", TokenNumber = ""};
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mSupportTransfer).id);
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
        private bool frmSupportTransfer_atPrint(object source)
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
        private bool frmSupportTransfer_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckSupportIsClosed(entSupportTransfer.FK_SupportHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (entSupportTransfer.IsActive == false)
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
        private void frmSupportTransfer_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                lblTransferingFrom.Enabled = cmbTransferingFrom.Enabled = false;
                txtSupportVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmSupportTransfer_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckSupportIsClosed(entSupportTransfer.FK_SupportHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (entSupportTransfer.IsActive == false)
                {
                    MessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entSupportTransfer.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportTransfer, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entSupportTransfer);
                }
                if (entSupportTransferNotification != null)
                {
                    dbCRM.DeleteObject(entSupportTransferNotification);
                }

                #region Activate Prev Last One
                entSupportTransfers = dbCRM.SupportTransfers.Where(x => x.id != entSupportTransfer.id && x.Cancelled == false).ToList();
                if (entSupportTransfers.Count > 0)
                {
                    SupportTransfer _LastTransfer = entSupportTransfers.LastOrDefault();
                    _LastTransfer.IsActive = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(_LastTransfer, EntityState.Modified);

                    SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == entSupportTransfer.FK_SupportHDRID).SingleOrDefault();
                    entSupportHDR.FK_HandledOrClosedBy = _LastTransfer.FK_TransferTo;
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
                }
                else
                {
                    SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == entSupportTransfer.FK_SupportHDRID).SingleOrDefault();
                    if (entSupportHDR.FK_ReportTo != null)
                        entSupportHDR.FK_HandledOrClosedBy = entSupportHDR.FK_ReportTo;
                    else
                        entSupportHDR.FK_HandledOrClosedBy = entSupportHDR.FK_RegisteredBy;
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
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
        private void frmSupportTransfer_atAfterDelete(object source)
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
