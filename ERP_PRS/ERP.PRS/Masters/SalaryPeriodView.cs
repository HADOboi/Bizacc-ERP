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
    public partial class SalaryPeriodView : SearchFormBase2
    {
        #region Constructor
        public SalaryPeriodView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_SalaryPeriodView);
        }
        #endregion

        #region Private Varibales
        SalaryPeriod m_SalaryPeriod;
        List<SalaryPeriod> m_SalaryPeriods;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        ToolTip tooltip;
        #endregion

        #region Public Properties
        public SalaryPeriod NewSalaryPeriod { get; set; }
        #endregion

        #region Populate Events
        private void PopulateSalaryPeriod()
        {
            try
            {
                m_SalaryPeriods = db.SalaryPeriods.ToList();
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
                tooltip.SetToolTip(dtYear, MessageKeys.MsgChooseYear);
                tooltip.SetToolTip(dtStartDate, MessageKeys.MsgStartingDate);
                tooltip.SetToolTip(dtEndDate, MessageKeys.MsgEndingDate);
                tooltip.SetToolTip(txtWorkingDays, MessageKeys.MsgEnterWorkingDays);
                tooltip.SetToolTip(txtRemarks, MessageKeys.MsgEnterRemarks);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                string m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtWorkingDays.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void dtYear_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                int _Year = dtYear.Value.Year;
                int _SelMnthStart = dtStartDate.Value.Month;
                int _SelDayStart = dtStartDate.Value.Day;
                int _SelMnthEnd = dtEndDate.Value.Month;
                int _SelDayEnd = dtEndDate.Value.Day;

                dtStartDate.MinDate = dtEndDate.MinDate = DateTimePicker.MinimumDateTime;
                dtEndDate.MaxDate = dtStartDate.MaxDate = new DateTime(dtYear.Value.Year, 12, 31).ToEnd();
                dtStartDate.MinDate = dtEndDate.MinDate = new DateTime(dtYear.Value.Year, 1, 1).ToBegin();

                dtStartDate.Value = new DateTime(_Year, _SelMnthStart, _SelDayStart);
                dtEndDate.Value = new DateTime(_Year, _SelMnthEnd, _SelDayEnd);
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
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void SalaryPeriodView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper();
                m_SalaryPeriod = new SalaryPeriod();
                PopulateSalaryPeriod();
                ShareButton.Visible = SettingsButton.Visible = MinimizeButton.Visible = MaximizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void SalaryPeriodView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateSalaryPeriod();
                LoadSettings();
                dtYear.Format = DateTimePickerFormat.Custom;
                dtYear.CustomFormat = "yyyy";
                dtYear.ShowUpDown = true;
                dtStartDate.Value = DateTime.Now.ToBegin();
                dtEndDate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SalaryPeriodView_atNewClick(object source)
        {
            try
            {
                txtName.Focus();
                PopulateSalaryPeriod();
                dtYear.Value = DateTime.Now;
                dtStartDate.Value = DateTime.Now.ToBegin();
                dtEndDate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool SalaryPeriodView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (dtStartDate.Value > dtEndDate.Value)
                {
                    errProvider.SetError(dtEndDate, MessageKeys.MsgEndDateCanotBeLessThanStartDate);
                    return false;
                }
                if(txtWorkingDays.Text.Trim() == "") 
                {
                    errProvider.SetError(txtWorkingDays,MessageKeys.MsgWorkingDaysMustBeEntered);
                    txtWorkingDays.Focus();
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
        private bool SalaryPeriodView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_SalaryPeriod = new SalaryPeriod();
                }
                m_SalaryPeriod.PeriodName = txtName.Text;
                m_SalaryPeriod.PeriodYear = dtYear.Value.Year;
                m_SalaryPeriod.BeginDate = dtStartDate.Value;
                m_SalaryPeriod.EndDate = dtEndDate.Value;
                m_SalaryPeriod.EmployerWorkDays = txtWorkingDays.Value;
                m_SalaryPeriod.Remarks = txtRemarks.Text;

                if (NewRecord)
                {
                    db.SalaryPeriods.AddObject(m_SalaryPeriod);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_SalaryPeriod, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_SalaryPeriod, EntityState.Modified);
                }
                db.SaveChanges();
                if (FromOtherForm)
                {
                    NewSalaryPeriod = m_SalaryPeriod;
                    this.Close();
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null && updEx.InnerException.Message.Contains("UC_PeriodName") == true)
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " " + MessageKeys.MsgPeriod + " (" + txtName.Text + ") "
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
        private bool SalaryPeriodView_atAfterSave(object source)
        {
            try
            {                
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void SalaryPeriodView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_SalaryPeriods.Select(x => new { x.id, x.PeriodName }).OrderByDescending(x => x.id);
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
                m_SalaryPeriod = db.SalaryPeriods.Where(x => x.id == id).SingleOrDefault();
                if (m_SalaryPeriod != null)
                {
                    int Year = m_SalaryPeriod.PeriodYear.Value;
                    txtName.Text = m_SalaryPeriod.PeriodName;
                    dtYear.Value = new DateTime(Year, DateTime.Now.Month, DateTime.Now.Day);
                    dtStartDate.Value = m_SalaryPeriod.BeginDate.Value;
                    dtEndDate.Value = m_SalaryPeriod.EndDate.Value;
                    txtWorkingDays.Value = m_SalaryPeriod.EmployerWorkDays.Value;
                    txtRemarks.Text = m_SalaryPeriod.Remarks;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool SalaryPeriodView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vSalaryPeriod = new { id = 0, PeriodName = string.Empty};
                    ReLoadData(e.GetSelectedEntity().Cast(vSalaryPeriod).id);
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
        private void SalaryPeriodView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool SalaryPeriodView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.SalaryPeriods.DeleteObject(m_SalaryPeriod);
                db.SaveChanges();
                PopulateSalaryPeriod();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void SalaryPeriodView_atAfterDelete(object source)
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
