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
namespace atACC.CRM.Tasks
{
    public partial class frmReminder : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        Reminder entReminder;
        ReminderNotification entReminderNotification;
        List<Reminder> entReminders;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmReminder()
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
        private void PopulateReportTo()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.OrderBy(x => x.Name).ToList();
                Employee emp = new Employee();
                emp.id = 0;
                emp.Name = MessageKeys.MsgNone;
                entEmployees.Add(emp);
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
                PopulateRegisteredBy();
                PopulateReportTo();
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
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entReminder = new Reminder();
            entReminderNotification = new ReminderNotification();
            dtReminderDate.Value = dtReminderTime.Value = DateTime.Now;
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
        }
        #endregion

        #region Form Events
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
                        PopulateReportTo();
                        cmbReportTo.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {

        }
        private void radOpen_KeyDown(object sender, KeyEventArgs e)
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
        private void radClose_KeyDown(object sender, KeyEventArgs e)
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
        private void frmReminder_atInitialise()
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
        private void frmReminder_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                FnClearAll();
                cmbRegisteredBy.Focus();
                radActive.Checked = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmReminder_atNewClick(object source)
        {
            PopulateCombos();
            LoadSettings();
            FnClearAll();
            cmbRegisteredBy.Focus();
            radActive.Checked = true;
        }
        private bool frmReminder_atValidate(object source)
        {
            try
            {
                if (txtMessage.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(txtMessage, MessageKeys.MsgMessageMustBeEntered);
                    txtMessage.Focus();
                    return false;
                }
                if (cmbRegisteredBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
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
        private bool frmReminder_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entReminder = new Reminder();
                    entReminder.CreatedDate = DateTime.Now;
                }

                #region Save Data into TB_CRM_Reminder
                entReminder.ModifiedDate = DateTime.Now;
                entReminder.ContextID = (int)EnContextID.CRM_frmReminder;
                entReminder.LocationID = GlobalFunctions.LoginLocationID;
                entReminder.LoginUserID = GlobalFunctions.LoginUserID;
                entReminder.RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                if (cmbReportTo.SelectedValue.ToInt32() != 0)
                {
                    entReminder.ReportTo = cmbReportTo.SelectedValue.ToInt32();
                }
                else
                {
                    entReminder.ReportTo = null;
                }
                DateTime reminderdate = new DateTime(dtReminderDate.Value.Year, dtReminderDate.Value.Month, dtReminderDate.Value.Day, dtReminderTime.Value.Hour, dtReminderTime.Value.Minute, dtReminderTime.Value.Second);
                entReminder.ReminderDateTime = reminderdate;
                entReminder.Message = txtMessage.Text;
                entReminder.Active = radActive.Checked ? true : false;
                entReminder.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entReminder.Cancelled = false;
                if (NewRecord)
                {
                    dbCRM.Reminders.AddObject(entReminder);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entReminder, EntityState.Modified);
                }
                #endregion

                #region Save Data into TB_CRM_ReminderNotification
                if (entReminder.Active == true)
                {
                    if (entReminderNotification == null)
                    {
                        entReminderNotification = new ReminderNotification();
                    }
                    entReminderNotification.FK_ReminderID = entReminder.id;
                    if (entReminderNotification.id == 0)
                    {
                        dbCRM.ReminderNotifications.AddObject(entReminderNotification);
                    }
                    else
                    {
                        dbCRM.ObjectStateManager.ChangeObjectState(entReminderNotification, EntityState.Modified);
                    }
                }
                else if (entReminderNotification != null && entReminderNotification.id != 0)
                {
                    dbCRM.DeleteObject(entReminderNotification);
                }
                #endregion

                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmReminder_atAfterSave(object source)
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
        private void frmReminder_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entReminders = dbCRM.Reminders.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entReminders.Select(x => new
                {
                    id = x.id,
                    Reminder_Date = x.ReminderDateTime.Value.ToShortDateString(),
                    Message = x.Message,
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
            entReminder = dbCRM.Reminders.Where(x => x.id == ID).SingleOrDefault();
            if (entReminder != null)
            {
                cmbRegisteredBy.SelectedValue = entReminder.RegisteredBy;
                if (entReminder.ReportTo != null)
                {
                    cmbReportTo.SelectedValue = entReminder.ReportTo;
                }
                else
                {
                    cmbReportTo.SelectedValue = 0;
                }
                dtReminderDate.Value = dtReminderTime.Value = entReminder.ReminderDateTime.Value;
                txtMessage.Text = entReminder.Message;
                if (entReminder.Active == true)
                    radActive.Checked = true;
                else
                    radInactive.Checked = true;

                entReminderNotification = dbCRM.ReminderNotifications.Where(x => x.FK_ReminderID == entReminder.id).SingleOrDefault();
            }
        }
        private bool frmReminder_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mReminder = new { id = 0, Reminder_Date = "", Message = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mReminder).id);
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
        private void frmReminder_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                cmbRegisteredBy.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmReminder_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entReminder.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entReminder, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entReminder);
                }
                if (entReminderNotification != null)
                {
                    dbCRM.DeleteObject(entReminderNotification);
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
        private void frmReminder_atAfterDelete(object source)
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
