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
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
namespace atACC.ADM.Masters
{
    public partial class PeriodRangeView : SearchFormBase2
    {
        #region Constructor
        public PeriodRangeView(bool _blnFromOtherWindow)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            blnFromOtherWindow = _blnFromOtherWindow;
        }
        public PeriodRangeView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        PeriodRange entPeriodRange;
        List<PeriodRange> entPeriodRanges;
        atACCContextEntities db;
        bool blnFromOtherWindow;
        ToolTip tooltip;
        #endregion

        #region Public Properties
        public PeriodRange SelectedPeriod { get; set; }
        #endregion

        #region Populate Events
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(dtStartDate, MessageKeys.MsgChooseStartingDate);
                tooltip.SetToolTip(dtEndDate, MessageKeys.MsgChooseEndingDate);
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
        private void PeriodRangeView_atInitialise()
        {
            try
            {
                entPeriodRange = new PeriodRange();
                entPeriodRanges = db.PeriodRanges.ToList();
                PrintButton.Visible = false;
                SettingsButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                ShowToolTip();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void PeriodRangeView_atNewClick(object source)
        {
            try
            {
                entPeriodRange = new PeriodRange();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool PeriodRangeView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") 
                { 
                    errProvider.SetError(txtName, MessageKeys.MsgPeriodNameMustBeEntered);
                    return false; 
                }
                if (dtEndDate.Value.Date < dtStartDate.Value.Date)
                {
                    errProvider.SetError(dtEndDate, MessageKeys.MsgEndDateCanotBeLessThanStartDate);
                    return false;
                }
                if (db.PeriodRanges.Where(x => x.Name.ToUpper() == txtName.Text.ToUpper()
                    && x.id != entPeriodRange.id).Any())
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameCanotBeDuplicate);
                    return false;
                }
                int StartDateCount = db.PeriodRanges.Where(x => EntityFunctions.TruncateTime(x.StartDate) == EntityFunctions.TruncateTime(dtStartDate.Value) &&
                     EntityFunctions.TruncateTime(x.EndDate) == EntityFunctions.TruncateTime(dtEndDate.Value) && x.id != entPeriodRange.id).ToList().Count;
                if ((StartDateCount) > 0)
                {
                    errProvider.SetError(dtStartDate, MessageKeys.MsgInvalidPeriod);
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
        private bool PeriodRangeView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entPeriodRange = new PeriodRange();
                }
                entPeriodRange.Name = txtName.Text;
                entPeriodRange.StartDate = dtStartDate.Value.ToBegin();
                entPeriodRange.EndDate = dtEndDate.Value.ToEnd();
                if (NewRecord)
                {
                    db.PeriodRanges.AddObject(entPeriodRange);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPeriodRange, EntityState.Modified);
                }
                db.SaveChanges();
                txtName.Focus();
                if (blnFromOtherWindow)
                {
                    SelectedPeriod = entPeriodRange;
                    this.DialogResult = DialogResult.OK;
                }
                entPeriodRanges = db.PeriodRanges.ToList();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_PeriodRangeName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgPeriodRange + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool PeriodRangeView_atAfterSave(object source)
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
        private void PeriodRangeView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                try
                {
                    var vRange = entPeriodRanges.Select(x => new { id = x.id, Name = x.Name });
                    e.SearchEntityList = vRange;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Publish(ex);
                    atMessageBox.Show(ex, ENOperation.BeforeSearch);
                    return;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool PeriodRangeView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vRange = new { id = 0, Name=""};
                    int iPeriodID = e.GetSelectedEntity().Cast(vRange).id;
                    db = atContext.CreateContext();
                    entPeriodRange = db.PeriodRanges.Where(x => x.id == iPeriodID).SingleOrDefault();
                    if (entPeriodRange != null)
                    {
                        txtName.Text = entPeriodRange.Name;
                        dtStartDate.Value = entPeriodRange.StartDate.ToDateTime();
                        dtEndDate.Value = entPeriodRange.EndDate.ToDateTime();
                    }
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
        private void PeriodRangeView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
                return;
            }
        }
        private bool PeriodRangeView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {

                db.DeleteObject(entPeriodRange);
                db.SaveChanges();
                entPeriodRanges = db.PeriodRanges.ToList();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void PeriodRangeView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion
    }
}
