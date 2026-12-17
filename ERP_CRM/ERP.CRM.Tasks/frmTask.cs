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
    public partial class frmTask : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        Task entTask;
        TaskNotification entTaskNotification;
        List<Task> entTasks;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmTask()
        {
            InitializeComponent();
        }
        #endregion

        #region Populate Methods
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
        private void PopulateAssignedTo()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbAssignedTo, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulatePriority()
        {
            try
            {
                cmbPriority.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbPriority.ValueMember = "id";
                cmbPriority.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.Priority)
                    .OrderBy(x => x.id).ToList();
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
                PopulateRegisteredBy();
                PopulateAssignedTo();
                PopulatePriority();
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMTask, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            dtFromdDate.SetCustomFormat();
            dtToDate.SetCustomFormat();
            entTask = new Task();
            entTaskNotification = new TaskNotification();
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtFromdDate.Value = dtToDate.Value = DateTime.Now;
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
                List<UpDownData> _Vouchers = dbCRM.Tasks.OrderByDescending(x => x.id)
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
            int _id = dbCRM.Tasks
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
        private void btnAssignedTo_Click(object sender, EventArgs e)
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
        private void btnNewPriority_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.Priority;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgPriority;
                mvView.ShowDialog();
                PopulatePriority();
                cmbPriority.SelectedValue = mvView.CurrentID;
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
        private void cmbStatus_KeyDown(object sender, KeyEventArgs e)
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
        private void frmTask_atInitialise()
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
        private void frmTask_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtTaskName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmTask_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtTaskName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmTask_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtTaskName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtTaskName, MessageKeys.MsgNameMustBeEntered);
                    txtTaskName.Focus();
                    return false;
                }
                if (txtSubject.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSubject, MessageKeys.MsgSubjectMustBeEntered);
                    txtSubject.Focus();
                    return false;
                }
                if (cmbRegisteredBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
                    return false;
                }
                if (cmbAssignedTo.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbAssignedTo, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbAssignedTo.Focus();
                    return false;
                }
                if (txtDescription.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDescription, MessageKeys.MsgDescription + " " + MessageKeys.MsgMustBeEntered);
                    txtDescription.Focus();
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
        private bool frmTask_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entTask = new Task();
                    entTask.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_Task
                entTask.ModifiedDate = DateTime.Now;
                entTask.ContextID = (int)EnContextID.CRM_frmTask;
                entTask.LocationID = GlobalFunctions.LoginLocationID;
                entTask.LoginUserID = GlobalFunctions.LoginUserID;
                entTask.VoucherNo = txtVoucherNo.Text;
                entTask.VoucherDate = dtVoucherDate.Value;
                entTask.Name = txtTaskName.Text;
                entTask.Subject = txtSubject.Text;
                entTask.Customer = txtCustomer.Text;
                if (txtParty.Text.Trim() != "")
                {
                    entTask.FK_PartyID = txtParty.Tag.ToInt32();
                }
                else
                {
                    entTask.FK_PartyID = null;
                }
                entTask.FromDate = dtFromdDate.Value;
                entTask.ToDate = dtToDate.Value;
                entTask.Participants = txtParticipants.Text;
                entTask.Description = txtDescription.Text;
                entTask.FK_RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                entTask.FK_AssignedTo = cmbAssignedTo.SelectedValue.ToInt32(); 
                entTask.FK_Status = cmbStatus.SelectedValue.ToInt32();
                entTask.FK_Priority = cmbPriority.SelectedValue.ToInt32();
                entTask.Participants = txtParticipants.Text;
                entTask.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entTask.Cancelled = false;
                if (NewRecord)
                {
                    dbCRM.Tasks.AddObject(entTask);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entTask, EntityState.Modified);
                }
                #endregion

                #region Save Data into TB_CRM_TaskNotification
                if (entTask.FK_Status != (int)atACC.CRM.ORM.ENMVTaskStatus.Close)
                {
                    if (entTaskNotification == null)
                    {
                        entTaskNotification = new TaskNotification();
                    }
                    entTaskNotification.FK_TaskID = entTask.id;
                    if (entTaskNotification.id == 0)
                    {
                        dbCRM.TaskNotifications.AddObject(entTaskNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entTaskNotification, EntityState.Modified);
                    }
                }
                else if (entTaskNotification != null && entTaskNotification.id != 0)
                {
                    dbCRM.DeleteObject(entTaskNotification);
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
                    if (updEx.InnerException.Message.Contains("UC_TaskVoucherNo"))
                    {
                        return frmTask_atSaveClick(source, e);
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
        private bool frmTask_atAfterSave(object source)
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
        private void frmTask_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entTasks = dbCRM.Tasks.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entTasks.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Name = x.Name,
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
            entTask = dbCRM.Tasks.Where(x => x.id == ID).SingleOrDefault();
            if (entTask != null)
            {
                txtVoucherNo.Text = entTask.VoucherNo;
                dtVoucherDate.Value = entTask.VoucherDate;
                txtTaskName.Text = entTask.Name;
                txtSubject.Text = entTask.Subject;
                txtCustomer.Text = entTask.Customer;
                if (entTask.FK_PartyID != null)
                {
                    txtParty.Text = entTask.TB_ADM_Party.Name;
                    txtParty.Tag = entTask.TB_ADM_Party.id;
                }
                else
                {
                    txtParty.Text = "";
                    txtParty.Tag = null;
                }
                dtFromdDate.Value = entTask.FromDate.ToDateTime();
                dtToDate.Value = entTask.ToDate.ToDateTime();
                txtParticipants.Text = entTask.Participants;
                txtDescription.Text = entTask.Description;
                cmbStatus.SelectedValue = entTask.FK_Status;
                cmbPriority.SelectedValue = entTask.FK_Priority;
                cmbRegisteredBy.SelectedValue = entTask.FK_RegisteredBy;
                cmbAssignedTo.SelectedValue = entTask.FK_AssignedTo;
                entTaskNotification = dbCRM.TaskNotifications.Where(x => x.FK_TaskID == entTask.id).SingleOrDefault();
            }
        }
        private bool frmTask_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mTaskMeeting = new { id = 0, VoucherNo = "", Name = "", Subject = "" };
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
        private void frmTask_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtTaskName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmTask_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entTask.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entTask, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entTask);
                }
                if (entTaskNotification != null)
                {
                    dbCRM.DeleteObject(entTaskNotification);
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
        private void frmTask_atAfterDelete(object source)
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
