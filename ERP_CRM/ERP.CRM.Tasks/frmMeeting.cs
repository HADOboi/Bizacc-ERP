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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACC.Common.SubForms;

namespace atACC.CRM.Tasks
{
    public partial class frmMeeting : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        TaskMeeting entTaskMeeting;
        TaskMeetingNotification entTaskMeetingNotification;
        List<TaskMeeting> entTaskMeetings;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmMeeting()
        {
            InitializeComponent();
        }
        #endregion

        #region Populate Methods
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
        private void PopulateRegisteredBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbRegisteredBy, entEmployees, "Name", "id"); 
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateHandledBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbHandledBy, entEmployees, "Name", "id"); 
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
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.TaskStatus)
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
                PopulateMeetingMode();
                PopulateRegisteredBy();
                PopulateHandledBy();
                PopulateStatus();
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMTaskMeeting, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            dtMeetingFrom.SetCustomFormat();
            dtMeetingTo.SetCustomFormat();
            entTaskMeeting = new TaskMeeting();
            entTaskMeetingNotification = new TaskMeetingNotification();
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtMeetingFrom.Value = dtMeetingTo.Value = DateTime.Now;
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.TaskMeetings.OrderByDescending(x => x.id)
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
            int _id = dbCRM.TaskMeetings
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
        private void btnCreateRegisteredBy_Click(object sender, EventArgs e)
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
        private void btnCreateHandledBy_Click(object sender, EventArgs e)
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
                        PopulateHandledBy();
                        cmbHandledBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnNewStatus_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.TaskStatus;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgTaskStatus;
                mvView.ShowDialog();
                PopulateStatus();
                cmbStatus.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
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
        private void frmMeeting_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = false;
                SettingsButton.Visible = PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmMeeting_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtMeetingName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmMeeting_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtMeetingName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmMeeting_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false; 
                }
                if (txtMeetingName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtMeetingName, MessageKeys.MsgNameMustBeEntered);
                    txtMeetingName.Focus();
                    return false;
                }
                if (txtMeetingSubject.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(txtMeetingSubject, MessageKeys.MsgSubjectMustBeEntered);
                    txtMeetingSubject.Focus();
                    return false;
                }
                if (cmbRegisteredBy.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
                    return false;
                }
                if (cmbHandledBy.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbHandledBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbHandledBy.Focus();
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
        private bool frmMeeting_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entTaskMeeting = new TaskMeeting();
                    entTaskMeeting.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_TaskMeeting
                entTaskMeeting.ModifiedDate = DateTime.Now;
                entTaskMeeting.ContextID = (int)EnContextID.CRM_frmMeeting;
                entTaskMeeting.LocationID = GlobalFunctions.LoginLocationID;
                entTaskMeeting.LoginUserID = GlobalFunctions.LoginUserID;
                entTaskMeeting.VoucherNo = txtVoucherNo.Text;
                entTaskMeeting.VoucherDate = dtVoucherDate.Value;
                entTaskMeeting.MeetingName = txtMeetingName.Text;
                entTaskMeeting.Subject = txtMeetingSubject.Text;
                entTaskMeeting.Customer = txtCustomer.Text;
                if (txtParty.Text.Trim() != "")
                {
                    entTaskMeeting.Fk_PartyID = txtParty.Tag.ToInt32();
                }
                else
                {
                    entTaskMeeting.Fk_PartyID = null;
                }
                entTaskMeeting.MeetingLocation = txtMeetingLocations.Text;
                entTaskMeeting.FromDate = dtMeetingFrom.Value;
                entTaskMeeting.ToDate = dtMeetingTo.Value;
                entTaskMeeting.Fk_MeetingMode = cmbMeetingMode.SelectedValue.ToInt32();
                entTaskMeeting.FK_RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                entTaskMeeting.FK_MeetingHandledBy = cmbHandledBy.SelectedValue.ToInt32();
                entTaskMeeting.FK_Status = cmbStatus.SelectedValue.ToInt32();
                entTaskMeeting.Participants = txtParticipants.Text;
                entTaskMeeting.RelatedTo = txtRelatedTo.Text;
                entTaskMeeting.MeetingPoints = txtMeetingPoints.Text;
                entTaskMeeting.OutComePoints = txtOutcomePoints.Text;
                entTaskMeeting.Remarks = txtRemarks.Text;
                entTaskMeeting.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entTaskMeeting.Cancelled = false; 
                if (NewRecord)
                {
                    dbCRM.TaskMeetings.AddObject(entTaskMeeting);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entTaskMeeting, EntityState.Modified);
                }
                #endregion

                #region Save Data into TB_CRM_TaskMeetingNotification
                if (entTaskMeeting.FK_Status != (int)atACC.CRM.ORM.ENMVTaskStatus.Close)
                {
                    if (entTaskMeetingNotification == null)
                    {
                        entTaskMeetingNotification = new TaskMeetingNotification();
                    }
                    entTaskMeetingNotification.FK_TaskMeetingID = entTaskMeeting.id;
                    if (entTaskMeetingNotification.id  == 0)
                    {
                        dbCRM.TaskMeetingNotifications.AddObject(entTaskMeetingNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entTaskMeetingNotification, EntityState.Modified);
                    }
                }
                else if (entTaskMeetingNotification != null && entTaskMeetingNotification.id != 0)
                {
                    dbCRM.DeleteObject(entTaskMeetingNotification);
                }
                #endregion

                dbCRM.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_TaskMeetingVoucherNo"))
                    {
                        return frmMeeting_atSaveClick(source, e);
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
        private bool frmMeeting_atAfterSave(object source)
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
        private void frmMeeting_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entTaskMeetings = dbCRM.TaskMeetings.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entTaskMeetings.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    MeetingName = x.MeetingName,
                    Subject = x.Subject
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
            entTaskMeeting = dbCRM.TaskMeetings.Where(x => x.id == ID).SingleOrDefault();
            if (entTaskMeeting != null)
            {
                txtVoucherNo.Text = entTaskMeeting.VoucherNo;
                dtVoucherDate.Value = entTaskMeeting.VoucherDate;
                txtMeetingName.Text = entTaskMeeting.MeetingName;
                txtMeetingSubject.Text = entTaskMeeting.Subject;
                txtCustomer.Text = entTaskMeeting.Customer;
                if (entTaskMeeting.Fk_PartyID != null)
                {
                    txtParty.Text = entTaskMeeting.TB_ADM_Party.Name;
                    txtParty.Tag = entTaskMeeting.TB_ADM_Party.id;
                }
                else
                {
                    txtParty.Text = "";
                    txtParty.Tag = null;
                }
                txtMeetingLocations.Text = entTaskMeeting.MeetingLocation;
                dtMeetingFrom.Value = entTaskMeeting.FromDate.ToDateTime();
                dtMeetingTo.Value = entTaskMeeting.ToDate.ToDateTime();
                cmbMeetingMode.SelectedValue = entTaskMeeting.Fk_MeetingMode;
                cmbRegisteredBy.SelectedValue = entTaskMeeting.FK_RegisteredBy;
                cmbHandledBy.SelectedValue = entTaskMeeting.FK_MeetingHandledBy;
                cmbStatus.SelectedValue = entTaskMeeting.FK_Status;
                txtParticipants.Text = entTaskMeeting.Participants;
                txtRelatedTo.Text = entTaskMeeting.RelatedTo;
                txtMeetingPoints.Text = entTaskMeeting.MeetingPoints;
                txtOutcomePoints.Text = entTaskMeeting.OutComePoints;
                txtRemarks.Text = entTaskMeeting.Remarks;
                entTaskMeetingNotification = dbCRM.TaskMeetingNotifications.Where(x => x.FK_TaskMeetingID == entTaskMeeting.id).SingleOrDefault();
            }
        }
        private bool frmMeeting_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mTaskMeeting = new { id = 0, VoucherNo = "", MeetingName = "", Subject = ""};
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mTaskMeeting).id);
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
        private void frmMeeting_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtMeetingName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmMeeting_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entTaskMeeting.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entTaskMeeting, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entTaskMeeting);
                }
                if (entTaskMeetingNotification != null)
                {
                    dbCRM.DeleteObject(entTaskMeetingNotification);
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
        private void frmMeeting_atAfterDelete(object source)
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
