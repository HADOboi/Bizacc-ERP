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
using System.Globalization;
using atACC.CommonExtensions;
using atACC.CommonMessages;
namespace atACC.ADM.Masters
{
    public partial class FinancialPeriodView : SearchFormBase2
    {
        #region Constructor
        ToolTip tooltip;
        public FinancialPeriodView()
        {
            InitializeComponent();
            iContextID =10;// Dummy
        }
        #endregion

        #region Private Variables
        FinanPeriod m_FinanPeriod;
        List<FinanPeriod> m_finanPeriods;
        List<FinanPeriodDTL> entFinanPeriodDTLs;
        List<FinanPeriodDTL> entFinanPeriodDTLsOld;
        List<MasterValue> entMVFinancialPeriodStatuses;
        atACCContextEntities db;
        Boolean OnLoading = true;
        #endregion
        
        #region Private Methods
        private void initFromDateAndToDate()
        {
            try
            {
                var FirstDay = new DateTime(DateTime.Now.Year, 1, 1);
                var LastDay = new DateTime(DateTime.Now.Year, 12, 31);
                dtFrom.Value = FirstDay;
                dtTo.Value = LastDay;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateStatus()
        {
            //CmbStatus.DataSource = m_MVFinancialPeriodStatuses;
            //CmbStatus.DisplayMember = "Name";
            //CmbStatus.ValueMember = "id";
        }
        private void PopulateStatusCombo()
        {
            try
            {
                Col_Status.DataSource = entMVFinancialPeriodStatuses;
                Col_Status.DisplayMember = "Name";
                Col_Status.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateFinanPeriods()
        {
            try
            {
                m_finanPeriods = db.FinanPeriods.OrderBy(x=>x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GenerateMonths()
        {
            try 
            {
                if (OnLoading == false)
                {
                    entFinanPeriodDTLs = new List<FinanPeriodDTL>();
                    for (DateTime date = dtFrom.Value; date.Date <= dtTo.Value; date = date.AddMonths(1))
                    {
                        CultureInfo finCulture = new CultureInfo("en-US");
                        string sMonthName = finCulture.DateTimeFormat.GetMonthName(date.Month);
                        FinanPeriodDTL mdtl = new FinanPeriodDTL();
                        mdtl.MonthName = sMonthName + "-" + date.Year.ToString();
                        mdtl.Status = 2;
                        mdtl.FK_FinanPeriodID = m_FinanPeriod.id;
                        entFinanPeriodDTLs.Add(mdtl);
                    }
                    BindFinanDTLGrid();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindFinanDTLGrid()
        {
            try
            {
                atMonthGridView.AutoGenerateColumns = false;
                bindFiscalPeriodDTL.DataSource = null;
                atMonthGridView.DataSource = null;
                bindFiscalPeriodDTL.DataSource = entFinanPeriodDTLs;
                atMonthGridView.DataSource = bindFiscalPeriodDTL;
                bindFiscalPeriodDTL.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Populate Events
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterFinancialPeriod);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(dtFrom, MessageKeys.MsgChooseStartingDate);
                tooltip.SetToolTip(dtTo, MessageKeys.MsgChooseEndingDate);
                Col_Status.ToolTipText = MessageKeys.MsgChooseStatus;
                Col_Name.ToolTipText = MessageKeys.MsgChooseMonthName;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Control Events
        private void dtFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GenerateMonths();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dtTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GenerateMonths();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dtFrom_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    dtTo.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dtTo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    radOpen.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbStatus_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                atMonthGridView.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void atMonthGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            try
            {
                e.Cancel = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnGeneralte_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateMonths();
                atMonthGridView.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void atMonthGridView_KeyDown(object sender, KeyEventArgs e)
        {
            if(atMonthGridView.CurrentCell == atMonthGridView.Rows[atMonthGridView.Rows.Count -1].Cells[1] && e.Shift == false && e.KeyCode== Keys.Return)
            {
                e.Handled = true;
                SaveClick();
            }
        }
        private void VisibleButtonBasedOnPrivillage()
        {
            LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (loginUser == null)
            {
                if (db.FinanPeriods.ToList().Count <= 0)
                {
                    SaveButton.Visible = true;
                    DeleteButton.Visible = true;
                }
                else
                {
                    SaveButton.Visible = false;
                    DeleteButton.Visible = false;
                }
            }
            else if (loginUser.FK_RoleID == (int)ENUserRole.Administrators
                || loginUser.FK_RoleID == (int)ENUserRole.BuiltinAdmin
                || loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
            {
                SaveButton.Visible = true;
                EditButton.Visible = true;
                DeleteButton.Visible = true;
            }
            else
            {
                SaveButton.Visible = false;
                EditButton.Visible = false;
                DeleteButton.Visible = false;
            }
        }
        #endregion

        #region Framework Events
        private void FinancialPeriodView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_FinanPeriod = new FinanPeriod();
                entFinanPeriodDTLs = db.FinanPeriodDTLs.Where(x => x.FK_FinanPeriodID == m_FinanPeriod.id).ToList();
                entFinanPeriodDTLsOld = new List<FinanPeriodDTL>(entFinanPeriodDTLs);
                entMVFinancialPeriodStatuses = db.MasterValues.Where(x => x.FK_MasterTypeID == 3).ToList();
                PopulateStatusCombo();
                PopulateFinanPeriods();
                NewRecord = true;
                ShowToolTip();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                initFromDateAndToDate();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void FinancialPeriodView_atAfterInitialise()
        {
            try
            {
                OnLoading = false;
                txtName.Focus();
                radOpen.Checked = true;
                PopulateStatus();
                VisibleButtonBasedOnPrivillage();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void FinancialPeriodView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_FinanPeriod = new FinanPeriod();
                entFinanPeriodDTLs = new List<FinanPeriodDTL>();
                entFinanPeriodDTLsOld = new List<FinanPeriodDTL>();
                NewRecord = true;
                dtFrom.Text = "";
                dtTo.Text = "";
                bindFiscalPeriodDTL.ResetBindings(false);
                txtName.Focus();
                radOpen.Checked = true;
                initFromDateAndToDate();
                OnLoading = false;
                atMonthGridView.DataSource = null;
                VisibleButtonBasedOnPrivillage();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool FinancialPeriodView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") 
                { 
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    txtName.Focus();
                    return false;
                }
                if (bindFiscalPeriodDTL.Count == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgPleaseClickGenerateMonth,MessageBoxButtons.OK);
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
        private bool FinancialPeriodView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    m_FinanPeriod = new FinanPeriod();
                }
                m_FinanPeriod.ContextID = 38;
                m_FinanPeriod.LocationID = GlobalFunctions.LoginLocationID;
                m_FinanPeriod.LoginUserID = GlobalFunctions.LoginUserID;
                m_FinanPeriod.FromDate = dtFrom.Value.ToBegin();
                m_FinanPeriod.ToDate = dtTo.Value.ToEnd();
                m_FinanPeriod.Status = radOpen.Checked ? 1 : 0;
                m_FinanPeriod.Name = txtName.Text;
                m_FinanPeriod.Description = txtDescription.Text;

                if (NewRecord)
                {
                    db.FinanPeriods.AddObject(m_FinanPeriod);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_FinanPeriod, EntityState.Modified);
                }
                // Copying to New
                List<FinanPeriodDTL> _finanPeriodDTL = new List<FinanPeriodDTL>();
                foreach (FinanPeriodDTL periodDTL in bindFiscalPeriodDTL.List)
                {
                    if (periodDTL.MonthName != null)
                    {
                        FinanPeriodDTL newPeriod = new FinanPeriodDTL();
                        newPeriod.FK_FinanPeriodID = m_FinanPeriod.id;
                        newPeriod.LocationID = GlobalFunctions.LoginLocationID;
                        newPeriod.LoginUserID = GlobalFunctions.LoginUserID;
                        newPeriod.ContextID = iContextID;
                        newPeriod.MonthName = periodDTL.MonthName;
                        newPeriod.Status = periodDTL.Status;
                        _finanPeriodDTL.Add(newPeriod);
                    }
                }
                // Delete Add for DTL Table
                #region Removing All
                foreach (FinanPeriodDTL periodDTL in entFinanPeriodDTLsOld)
                {
                    db.FinanPeriodDTLs.DeleteObject(periodDTL);
                }
                #endregion
                foreach (FinanPeriodDTL periodDTL in _finanPeriodDTL)
                {
                    db.FinanPeriodDTLs.AddObject(periodDTL);
                }
                db.SaveChanges();
                m_finanPeriods = db.FinanPeriods.ToList();

                NewRecord = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_Name"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgFinancialPeriod + " (" + txtName.Text + ") "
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
        private void FinancialPeriodView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mfinPeriod = m_finanPeriods.Select(x => new { id = x.id, Name = x.Name, Description = x.Description }).OrderByDescending(x => x.id);
                e.SearchEntityList = mfinPeriod;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool FinancialPeriodView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    var mfinPeriod = new { id = 0, Name = "", Description = "" };
                    db = atContext.CreateContext();
                    int FinanID = m_finanPeriods.Where(x => x.id == e.GetSelectedEntity().Cast(mfinPeriod).id).Single().id;
                    m_FinanPeriod = db.FinanPeriods.Where(x => x.id == FinanID).SingleOrDefault();
                    if (m_FinanPeriod != null)
                    {
                        NewRecord = false;
                        txtName.Text = m_FinanPeriod.Name;
                        txtDescription.Text = m_FinanPeriod.Description;
                        dtFrom.Value = m_FinanPeriod.FromDate.Value;
                        dtTo.Value = m_FinanPeriod.ToDate.Value;
                        radOpen.Checked = m_FinanPeriod.Status == 1 ? true : false;
                        radClose.Checked = m_FinanPeriod.Status == 1 ? false : true;

                        entFinanPeriodDTLs = db.FinanPeriodDTLs.Where(x => x.FK_FinanPeriodID == m_FinanPeriod.id).ToList();
                        entFinanPeriodDTLsOld = new List<FinanPeriodDTL>(entFinanPeriodDTLs);
                        BindFinanDTLGrid();
                        VisibleButtonBasedOnPrivillage();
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
        private void FinancialPeriodView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                VisibleButtonBasedOnPrivillage();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
                return;
            }
        }
        private bool FinancialPeriodView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (m_FinanPeriod.id == GlobalFunctions.CurrentFiscalPeriodID)
                {
                    atMessageBox.Show(MessageKeys.MsgPermissionRestrictedToDeleteSinceYouAreLoggedInTheSameFiscalPeriod);
                    return false;
                }
                if (db.VoucherHDRs.Where(x => x.FK_FiscalPeriodID == m_FinanPeriod.id).Any())
                {
                    atMessageBox.Show(MessageKeys.MsgTransactionExistYouCannotDeleteThisFinancialPeriod);
                    return false;
                }
                db.DeleteObject(m_FinanPeriod);
                foreach (FinanPeriodDTL m_FinancPerionDTL in entFinanPeriodDTLs)
                {
                    db.FinanPeriodDTLs.DeleteObject(m_FinancPerionDTL);
                }
                db.SaveChanges();
                m_finanPeriods = db.FinanPeriods.ToList();
                entFinanPeriodDTLs.Clear();
                bindFiscalPeriodDTL.ResetBindings(false);
                //PopulateFinanPeriods();
                NewRecord = true;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void FinancialPeriodView_atAfterDelete(object source)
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
