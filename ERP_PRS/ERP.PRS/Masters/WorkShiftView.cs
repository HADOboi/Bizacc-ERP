using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace atACC.Payroll
{
    public partial class WorkShiftView : SearchFormBase2
    {
        #region Constructor
        public WorkShiftView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_WorkShiftView);
        }
        #endregion

        #region Private Varibales
        WorkShiftHDR m_ShiftHDR;
        List <WorkShiftHDR> m_ShiftHDRs;
        List<MasterValue> m_ShiftTypes;
        WorkShiftDTL m_ShiftDTL;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateWorkShift()
        {
            try
            {
                m_ShiftHDRs = db.WorkShiftHDRs.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateShiftType()
        {
            try
            {
                m_ShiftTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.WorkShiftType).ToList();
                objLib.fnFillCombo(ref cmbShiftType, m_ShiftTypes, "Description", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(txtShortName, MessageKeys.MsgEnterShortName);
                tooltip.SetToolTip(cmbShiftType, MessageKeys.MsgChooseShiftType);
                tooltip.SetToolTip(dtStartTime, MessageKeys.MsgChooseStartTime);
                tooltip.SetToolTip(dtEndTime, MessageKeys.MsgChooseEndTime);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void dtEndDate_KeyDown(object sender, KeyEventArgs e)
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
        private void WorkShiftView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper();
                m_ShiftHDR = new WorkShiftHDR();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                PopulateWorkShift();
                PopulateShiftType();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void WorkShiftView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateWorkShift();
                dtStartTime.Value = DateTime.Now.ToBegin();
                dtEndTime.Value = DateTime.Now.ToEnd();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void WorkShiftView_atNewClick(object source)
        {
            try
            {
                m_ShiftHDR = new WorkShiftHDR();
                db = atContext.CreateContext();
                txtName.Focus();
                PopulateWorkShift();
                dtStartTime.Value = DateTime.Now.ToBegin();
                dtEndTime.Value = DateTime.Now.ToEnd();
                dtStartTime.Enabled = dtEndTime.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool WorkShiftView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") 
                { 
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    txtName.Focus();
                    return false; 
                }
                if (cmbShiftType.Text.Trim() == "") 
                { 
                    errProvider.SetError(cmbShiftType, MessageKeys.MsgShiftTypeMustBeChosen); 
                    cmbShiftType.Focus(); 
                    return false; 
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool WorkShiftView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_ShiftHDR = new WorkShiftHDR();
                    m_ShiftDTL = new WorkShiftDTL();
                }
                m_ShiftHDR.ContextID = iContextID;
                m_ShiftHDR.LocationID = GlobalFunctions.LoginLocationID;
                m_ShiftHDR.LoginUserID = GlobalFunctions.LoginUserID;
                m_ShiftHDR.ShiftName = txtName.Text;
                m_ShiftHDR.ShortName = txtShortName.Text;

                m_ShiftDTL.FK_ShiftType = cmbShiftType.SelectedValue.ToInt32();
                m_ShiftDTL.StartTime = dtStartTime.Value.TimeOfDay;
                m_ShiftDTL.EndTime = dtEndTime.Value.TimeOfDay;
                m_ShiftDTL.FK_WorkShiftHDRID = m_ShiftHDR.id;

                if (NewRecord)
                {
                    db.WorkShiftHDRs.AddObject(m_ShiftHDR);
                    db.WorkShiftDTLs.AddObject(m_ShiftDTL);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ShiftHDR, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_ShiftDTL, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null && updEx.InnerException.Message.Contains("UC_ShiftName") == true)
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " " + MessageKeys.MsgWorkShift + " (" + txtName.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                    txtName.Focus();
                    return false;
                }
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool WorkShiftView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateWorkShift();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void WorkShiftView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_ShiftHDRs.Select(x => new { x.id, x.ShiftName, x.ShortName }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                m_ShiftHDR = db.WorkShiftHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_ShiftHDR != null)
                {
                    txtName.Text = m_ShiftHDR.ShiftName;
                    txtShortName.Text = m_ShiftHDR.ShortName;

                    m_ShiftDTL = db.WorkShiftDTLs.Where(x => x.FK_WorkShiftHDRID == m_ShiftHDR.id).Single();

                    if (m_ShiftDTL.FK_ShiftType != null)
                    {
                        cmbShiftType.SelectedValue = m_ShiftDTL.FK_ShiftType.ToString2().ToInt32();
                    }
                    TimeSpan _StartTime = m_ShiftDTL.StartTime.Value;
                    TimeSpan _EndTime = m_ShiftDTL.EndTime.Value;
                    dtStartTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, _StartTime.Hours, _StartTime.Minutes, _StartTime.Seconds);
                    dtEndTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, _EndTime.Hours, _EndTime.Minutes, _EndTime.Seconds);
                    dtStartTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, _StartTime.Hours, _StartTime.Minutes, _StartTime.Seconds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool WorkShiftView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vShift = new { id = 0, ShiftName = string.Empty, ShortName = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vShift).id);
                    dtStartTime.Enabled = dtEndTime.Enabled = false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private void WorkShiftView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                dtStartTime.Enabled = dtEndTime.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool WorkShiftView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.WorkShiftDTLs.DeleteObject(m_ShiftDTL);
                db.WorkShiftHDRs.DeleteObject(m_ShiftHDR);
                db.SaveChanges();
                PopulateWorkShift();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void WorkShiftView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
            }
        }
        #endregion
    }
}
