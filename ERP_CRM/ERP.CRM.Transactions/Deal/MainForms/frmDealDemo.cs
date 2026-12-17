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
    public partial class frmDealDemo : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        DealDemo entDealDemo;
        DealDemoNotification entDealDemoNotification;
        List<DealDemo> entDealDemos;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmDealDemo()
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
                if (entDealDemo != null && entDealDemo.id != null && entDealDemo.id != 0)
                {
                    string sTo = "";
                    int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                    DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
                    sTo = entDealAddHDR.Email;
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
                    sBody = _Message.DealDemo;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@DealName@", txtDealName.Text)
                    .Replace("@DealOwner@", txtCustomer.Text)
                    .Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString())
                    .Replace("@DemoMode@", cmbDemoMode.Text)
                    .Replace("@AssignedTo@", cmbAssignedTo.Text)
                    .Replace("@DemoFrom@", dtDemoFrom.Value.ToString())
                    .Replace("@DemoTo@", dtDemoTo.Value.ToShortTimeString())
                    .Replace("@DemoCount@", txtDemoCount.Value.ToString())
                    .Replace("@DemoStatus@", cmbStatus.Text)
                    .Replace("@Note1@", txtNote1.Text)
                    .Replace("@Note2@", txtNote2.Text);
                    _mailHelper.sSubject = MessageKeys.MsgDealDemo;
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
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgRecordNotFound);
                return false;
            }
            if (entDealDemo == null || entDealDemo.id == null || entDealDemo.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
                if (txtDealVoucherNo.Text.Trim() == "") { return false; }
                if (entDealAddHDR.MobileNumber == "")
                {
                    atMessageBox.Show(MessageKeys.MsgReceiverMobileNumberNotSet);
                    return false;
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.DealDemo;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@DealName@", txtDealName.Text);
                sMessage = sMessage.Replace("@DealOwner@", txtCustomer.Text);
                sMessage = sMessage.Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString());
                sMessage = sMessage.Replace("@DemoMode@", cmbDemoMode.Text);
                sMessage = sMessage.Replace("@AssignedTo@", cmbAssignedTo.Text);
                sMessage = sMessage.Replace("@DemoFrom@", dtDemoFrom.Value.ToString());
                sMessage = sMessage.Replace("@DemoTo@", dtDemoTo.Value.ToShortTimeString());
                sMessage = sMessage.Replace("@DemoCount@", txtDemoCount.Text);
                sMessage = sMessage.Replace("@DemoStatus@", cmbStatus.Text);
                sMessage = sMessage.Replace("@Note1@", txtNote1.Text);
                sMessage = sMessage.Replace("@Note2@", txtNote2.Text);

                string sResult = SMSHelper.SendSMSBash(entDealAddHDR.MobileNumber, sMessage);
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMDealDemo, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entDealDemo = new DealDemo(); 
            entDealDemoNotification = new DealDemoNotification();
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
                atDealInfo.DealStage = row["DealStage"].ToString();
                atDealInfo.DealRating = row["RatingOfDeal"].ToInt32();
            }
        }
        private void SetDealDemoCount(int _DealHDR)
        {
            try
            {
                List<DealDemo> demoCount = dbCRM.DealDemoes.Where(x => x.FK_DealHDRID == _DealHDR).ToList();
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
                List<UpDownData> _Vouchers = dbCRM.DealDemoes.OrderByDescending(x => x.id)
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
            int _id = dbCRM.DealDemoes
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
        private void frmDealDemo_Load(object sender, EventArgs e)
        {
            txtDealVoucherNo.Focus();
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
                    int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtDealName.Text = entDealHDR.DealName;
                    txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                    txtDealVoucherNo.SelectAll();
                    SetDealDemoCount(frm.SelectedDealID);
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
                }
            }
            catch (Exception)
            {
                throw;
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
        private void txtDealVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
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
        private void frmDealDemo_atInitialise()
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
        private void frmDealDemo_atAfterInitialise()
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
        private void frmDealDemo_atNewClick(object source)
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
        private bool frmDealDemo_atValidate(object source)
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
        private bool frmDealDemo_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entDealDemo = new DealDemo();
                    entDealDemo.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_DealDemo
                entDealDemo.ModifiedDate = DateTime.Now;
                entDealDemo.ContextID = (int)EnContextID.CRM_frmDealDemo;
                entDealDemo.LocationID = GlobalFunctions.LoginLocationID;
                entDealDemo.LoginUserID = GlobalFunctions.LoginUserID;
                entDealDemo.VoucherNo = txtVoucherNo.Text;
                entDealDemo.VoucherDate = dtVoucherDate.Value;
                entDealDemo.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                entDealDemo.FK_DealDemoMode = cmbDemoMode.SelectedValue.ToInt32();
                entDealDemo.FK_AssignedBy = cmbAssignedBy.SelectedValue.ToInt32();
                entDealDemo.FK_AssignedTo = cmbAssignedTo.SelectedValue.ToInt32();
                entDealDemo.DemoFrom = dtDemoFrom.Value;
                entDealDemo.DemoTo = dtDemoTo.Value;
                entDealDemo.FK_Status = cmbStatus.SelectedValue.ToInt32();
                entDealDemo.DemoCount = Convert.ToByte(txtDemoCount.Value);
                entDealDemo.Note1 = txtNote1.Text;
                entDealDemo.Note2 = txtNote2.Text;
                entDealDemo.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entDealDemo.Cancelled = false;
                #endregion

                #region Save Data into TB_CRM_DealDemoNotification
                if (entDealDemo.FK_Status != (int)atACC.CRM.ORM.ENMVActivityStatus.Close)
                {
                    if (entDealDemoNotification == null)
                    {
                        entDealDemoNotification = new DealDemoNotification();
                    }
                    entDealDemoNotification.FK_DealDemoID = entDealDemo.id;
                    if (entDealDemoNotification.id == 0)
                    {
                        dbCRM.DealDemoNotifications.AddObject(entDealDemoNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entDealDemoNotification, EntityState.Modified);
                    }
                }
                else if (entDealDemoNotification != null && entDealDemoNotification.id == 0) 
                {
                    dbCRM.DeleteObject(entDealDemoNotification);
                }
                #endregion

                if (NewRecord)
                {
                    dbCRM.DealDemoes.AddObject(entDealDemo);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealDemo, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_DealDemoVoucherNo"))
                    {
                        return frmDealDemo_atSaveClick(source, e);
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
        private bool frmDealDemo_atAfterSave(object source)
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
        private void frmDealDemo_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entDealDemos = dbCRM.DealDemoes.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entDealDemos.Select(x => new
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
            entDealDemo = dbCRM.DealDemoes.Where(x => x.id == ID).SingleOrDefault();
            if (entDealDemo != null)
            {
                txtVoucherNo.Text = entDealDemo.VoucherNo;
                dtVoucherDate.Value = entDealDemo.VoucherDate;
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entDealDemo.FK_DealHDRID).SingleOrDefault();
                int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtDealVoucherNo.Text = entDealHDR.VoucherNo;
                txtDealVoucherNo.Tag = entDealHDR.id;
                txtDealName.Text = entDealHDR.DealName;
                txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                cmbDemoMode.SelectedValue = entDealDemo.FK_DealDemoMode.toInt32();
                cmbAssignedBy.SelectedValue = entDealDemo.FK_AssignedBy.toInt32();
                cmbAssignedTo.SelectedValue = entDealDemo.FK_AssignedTo.toInt32();
                dtDemoFrom.Value = entDealDemo.DemoFrom.ToDateTime();
                dtDemoTo.Value = entDealDemo.DemoTo.ToDateTime();
                cmbStatus.SelectedValue = entDealDemo.FK_Status.ToInt32();
                txtDemoCount.Text = entDealDemo.DemoCount.ToString();
                txtNote1.Text = entDealDemo.Note1;
                txtNote2.Text = entDealDemo.Note2;
                LoadDealInfo(entDealHDR.id);

                entDealDemoNotification = dbCRM.DealDemoNotifications.Where(x => x.FK_DealDemoID == entDealDemo.id).SingleOrDefault();
            }
        }
        private bool frmDealDemo_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mDealDemo = new { id = 0, VoucherNo = "", DealName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mDealDemo).id);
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
        private bool frmDealDemo_atPrint(object source)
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
        private bool frmDealDemo_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entDealDemo.FK_DealHDRID))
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
        private void frmDealDemo_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmDealDemo_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entDealDemo.FK_DealHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entDealDemo.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entDealDemo, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entDealDemo);
                }
                if (entDealDemoNotification != null)
                {
                    dbCRM.DeleteObject(entDealDemoNotification);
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
        private void frmDealDemo_atAfterDelete(object source)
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
