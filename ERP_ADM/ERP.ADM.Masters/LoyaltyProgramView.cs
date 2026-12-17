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
    public partial class LoyaltyProgramView : SearchFormBase2
    {
        #region Constructor
        public LoyaltyProgramView(bool _blnFromOtherWindow)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            blnFromOtherWindow = _blnFromOtherWindow;
            PrintButton.Visible = false;
            SettingsButton.Visible = false;
        }
        public LoyaltyProgramView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        LoyaltyProgramHDR entLoyaltyProgramHDR;
        List<LoyaltyProgramDTL> entLoyaltyProgramDTL;
        List<LoyaltyProgramDTL> entOldLoyaltyProgramDTL;
        List<MasterValue> entCardTypes;
        atACCContextEntities db;
        List<PeriodRange> entPeriodRange;
        bool blnFromOtherWindow = false;
        ToolTip tooltip;
        string sNumberFormat;
        #endregion

        #region Public Properties
        public LoyaltyProgramHDR SelectedLoyaltyProgramHDR { get; set; }
        #endregion

        #region Populate Events
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(cmbCardType, MessageKeys.MsgChoose+" "+MessageKeys.MsgCardType);
                tooltip.SetToolTip(txtPointExpiryDays, MessageKeys.MsgEnterPointExpiryDays);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
             sNumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
             colStartValue.DefaultCellStyle.Format = sNumberFormat;
             colEndValue.DefaultCellStyle.Format = sNumberFormat;
             colPoint.DefaultCellStyle.Format = sNumberFormat;
        }
        #endregion

        #region Private Methods
        private void initEntities()
        {
            try
            {
                entLoyaltyProgramHDR = new LoyaltyProgramHDR();
                entLoyaltyProgramDTL = new List<LoyaltyProgramDTL>();
                entOldLoyaltyProgramDTL = new List<LoyaltyProgramDTL>();
                entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LoyaltyCardTypes).OrderBy(x => x.Name).ToList();
                entPeriodRange = db.PeriodRanges.OrderBy(x => x.StartDate).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                cmbCardType.DisplayMember = "Name";
                cmbCardType.ValueMember = "id";
                cmbCardType.DataSource = entCardTypes;

                colPeriodRange.DisplayMember = "Name";
                colPeriodRange.ValueMember = "id";
                colPeriodRange.DataSource = entPeriodRange;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrid()
        {
            try
            {
                dgProgramDTL.AutoGenerateColumns = false;
                bindProgramDTL.DataSource = null;
                dgProgramDTL.DataSource = null;
                bindProgramDTL.DataSource = entLoyaltyProgramDTL;
                dgProgramDTL.DataSource = bindProgramDTL;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnClearAll()
        {
            try
            {
                cmbCardType.SelectedIndex = -1;
                db = atContext.CreateContext();
                entLoyaltyProgramHDR = new LoyaltyProgramHDR();
                entLoyaltyProgramDTL = new List<LoyaltyProgramDTL>();
                entOldLoyaltyProgramDTL = new List<LoyaltyProgramDTL>();
                fnBindGrid();
                txtName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void LoyaltyProgramView_atInitialise()
        {
            try
            {
                LoadSettings();
                initEntities();
                PopulateCombos();
                fnBindGrid();
                ShowToolTip();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void LoyaltyProgramView_atNewClick(object source)
        {
            try
            {
                LoadSettings();
                fnClearAll();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool LoyaltyProgramView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entLoyaltyProgramHDR = new LoyaltyProgramHDR();
                }
                entLoyaltyProgramHDR.Name = txtName.Text;
                entLoyaltyProgramHDR.FK_MVCardType = cmbCardType.SelectedValue.ToInt32();
                entLoyaltyProgramHDR.FK_MVLoyaltyType = (int)ENMVLoyaltyType.PointBased;
                entLoyaltyProgramHDR.PointExpiryDays = txtPointExpiryDays.Value.ToInt32();
                if (NewRecord)
                {
                    db.LoyaltyProgramHDRs.AddObject(entLoyaltyProgramHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entLoyaltyProgramHDR, EntityState.Modified);
                }
                #region Removing Deleted Grid Items
                var a1 = entOldLoyaltyProgramDTL.Select(x => new { id = x.id });
                var a2 = entLoyaltyProgramDTL.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    LoyaltyProgramDTL delItem = entOldLoyaltyProgramDTL.Where(x => x.id == deletedItem.id).First();
                    db.LoyaltyProgramDTLs.DeleteObject(delItem);
                    entLoyaltyProgramDTL.Remove(delItem);
                }
                #endregion
                #region Adding or Updating LoyaltyProgramDTL
                foreach (LoyaltyProgramDTL loyaltydtl in bindProgramDTL.List)
                {
                    if (loyaltydtl.FK_PeriodRangeID != null)
                    {
                        loyaltydtl.FK_LoyaltyProgramHDRID = entLoyaltyProgramHDR.id;
                        if (db.LoyaltyProgramDTLs.Where(x => x.id == loyaltydtl.id).ToList().Count == 0)
                        {
                            db.LoyaltyProgramDTLs.AddObject(loyaltydtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(loyaltydtl, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                db.SaveChanges();
                if (blnFromOtherWindow)
                {
                    SelectedLoyaltyProgramHDR = entLoyaltyProgramHDR;
                    this.DialogResult = DialogResult.OK;
                }
                fnClearAll();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_LoyaltyProgramName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLoyaltyProgram + " (" + txtName.Text + ") "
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
        private bool LoyaltyProgramView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cmbCardType.SelectedValue == null) { errProvider.SetError(cmbCardType, MessageKeys.MsgCardTypeMustBeSelected); cmbCardType.Focus(); return false; }
                if (entLoyaltyProgramDTL.Where(x => x.FK_PeriodRangeID != null).ToList().Count <= 0) { errProvider.SetError(txtName, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgProgramDTL.Focus(); return false; }
                if (txtPointExpiryDays.Value <= 0) { errProvider.SetError(txtPointExpiryDays, MessageKeys.MsgInvalidPointExpiry); txtPointExpiryDays.Focus(); return false; }
                foreach (DataGridViewRow drowView in dgProgramDTL.Rows)
                {
                    drowView.ErrorText = "";
                    LoyaltyProgramDTL _loyaltyProgramDTL = (LoyaltyProgramDTL)drowView.DataBoundItem;
                    if (_loyaltyProgramDTL != null && _loyaltyProgramDTL.FK_PeriodRangeID != null)
                    {
                        if (_loyaltyProgramDTL.Point == null || _loyaltyProgramDTL.Point.toInt32() == 0)
                        {
                            drowView.ErrorText = MessageKeys.MsgInvalidPoint;
                            return false;
                        }

                        if (!(_loyaltyProgramDTL.StartValue > 0
                            && _loyaltyProgramDTL.EndValue > 0))
                        {
                            drowView.ErrorText = MessageKeys.MsgStartValueAndEndValueMustBeEntered;
                            return false;
                        }
                        if (_loyaltyProgramDTL.StartValue > _loyaltyProgramDTL.EndValue)
                        {
                            drowView.ErrorText = MessageKeys.MsgStartValueCanotBeGreaterThanEndValue;
                            return false;
                        }


                        int iStartValueCount = entLoyaltyProgramDTL.Where(x => x.FK_PeriodRangeID == _loyaltyProgramDTL.FK_PeriodRangeID
                            && (x.StartValue >= _loyaltyProgramDTL.StartValue
                            && x.StartValue <= _loyaltyProgramDTL.EndValue)
                            && x.FK_PeriodRangeID != null
                            ).ToList().Count;
                        int iEndValueCount = entLoyaltyProgramDTL.Where(x => x.FK_PeriodRangeID == _loyaltyProgramDTL.FK_PeriodRangeID
                            && (x.EndValue >= _loyaltyProgramDTL.StartValue
                            && x.EndValue <= _loyaltyProgramDTL.EndValue)
                            && x.FK_PeriodRangeID != null
                            ).ToList().Count;
                        if (iStartValueCount > 1)
                        {
                            drowView.ErrorText = MessageKeys.MsgRangeAlreadyExist;
                            return false;
                        }
                        if (iEndValueCount > 1)
                        {
                            drowView.ErrorText = MessageKeys.MsgRangeAlreadyExist;
                            return false;
                        }
                        int iCardTypeID = cmbCardType.SelectedValue.ToInt32();
                        // Check in Database
                        using (atACCContextEntities db1 = atContext.CreateContext())
                        {
                            var varCheckStart = (from hdr in db1.LoyaltyProgramHDRs
                                                 join dtl in db1.LoyaltyProgramDTLs on hdr.id equals dtl.FK_LoyaltyProgramHDRID
                                                 where dtl.FK_PeriodRangeID == _loyaltyProgramDTL.FK_PeriodRangeID
                                                 && hdr.id != entLoyaltyProgramHDR.id
                                                 && hdr.FK_MVCardType == iCardTypeID
                                        && (dtl.StartValue >= _loyaltyProgramDTL.StartValue
                                        && dtl.StartValue <= _loyaltyProgramDTL.EndValue && dtl.id != _loyaltyProgramDTL.id)
                                                 select dtl).ToList();

                            if (varCheckStart != null && varCheckStart.Count > 0)
                            {
                                drowView.ErrorText = MessageKeys.MsgRangeOrStartValueAlreadyExist;
                                return false;
                            }
                            var varCheckEnd = (from hdr in db1.LoyaltyProgramHDRs
                                               join dtl in db1.LoyaltyProgramDTLs on hdr.id equals dtl.FK_LoyaltyProgramHDRID
                                               where dtl.FK_PeriodRangeID == _loyaltyProgramDTL.FK_PeriodRangeID
                                               && hdr.id != entLoyaltyProgramHDR.id
                                               && hdr.FK_MVCardType == iCardTypeID
                                      && (dtl.EndValue >= _loyaltyProgramDTL.StartValue
                                      && dtl.EndValue <= _loyaltyProgramDTL.EndValue && dtl.id != _loyaltyProgramDTL.id)
                                               select dtl).ToList();
                            if (varCheckEnd != null && varCheckEnd.Count > 0)
                            {
                                drowView.ErrorText = MessageKeys.MsgRangeOrStartValueAlreadyExist;
                                return false;
                            }
                        }
                    }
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
        private bool LoyaltyProgramView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (LoyaltyProgramDTL _loyaltyProgramdtl in entLoyaltyProgramDTL)
                {
                    if (_loyaltyProgramdtl.FK_PeriodRangeID != null)
                    {
                        db.LoyaltyProgramDTLs.DeleteObject(_loyaltyProgramdtl);
                    }
                }
                db.DeleteObject(entLoyaltyProgramHDR);
                db.SaveChanges();
                fnClearAll();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void LoyaltyProgramView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vLoyaltyProgram = db.LoyaltyProgramHDRs.Select(x => new { id = x.id, Name = x.Name }).OrderByDescending(x => x.id).ToList();
                e.SearchEntityList = vLoyaltyProgram;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool LoyaltyProgramView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                     var vLoyaltyProgram = new { id = 0,Name = "" };
                     int iLoyaltyProgramHDRID = e.GetSelectedEntity().Cast(vLoyaltyProgram).id;
                    db = atContext.CreateContext();
                    entLoyaltyProgramHDR = db.LoyaltyProgramHDRs.Where(x => x.id == iLoyaltyProgramHDRID).SingleOrDefault();
                    if (entLoyaltyProgramHDR != null)
                    {
                       txtName.Text=entLoyaltyProgramHDR.Name;
                       cmbCardType.SelectedValue=entLoyaltyProgramHDR.FK_MVCardType.toInt32();
                       txtPointExpiryDays.Value = entLoyaltyProgramHDR.PointExpiryDays.toInt32();
                        entLoyaltyProgramDTL=db.LoyaltyProgramDTLs.Where(x=>x.FK_LoyaltyProgramHDRID==iLoyaltyProgramHDRID).ToList();
                        entOldLoyaltyProgramDTL=new List<LoyaltyProgramDTL>(entLoyaltyProgramDTL);
                        fnBindGrid();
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
        private void dgProgramDTL_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        private void dgProgramDTL_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (e.RowIndex == -1) { return; }
                if (dgProgramDTL.CurrentRow == null) { return; }
                LoyaltyProgramDTL _programDTL = (LoyaltyProgramDTL)dgProgramDTL.CurrentRow.DataBoundItem;
                if (_programDTL != null)
                {
                    
                    if (dgProgramDTL.CurrentCell.OwningColumn.Name == colStartValue.Name)
                    {
                        if (e.FormattedValue == null || e.FormattedValue.ToString()=="") { return; }
                        if (!e.FormattedValue.ToString().isNumeric())
                        {
                            e.Cancel = true;
                            return;
                        }
                        if (e.FormattedValue.ToString().ToDecimal()<0)
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                    if (dgProgramDTL.CurrentCell.OwningColumn.Name == colEndValue.Name)
                    {
                        if (e.FormattedValue == null || e.FormattedValue.ToString() == "") { return; }
                        if (!e.FormattedValue.ToString().isNumeric())
                        {
                            e.Cancel = true;
                            return;
                        }
                        if (e.FormattedValue.ToString().ToDecimal() < 0)
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                  
                }
            }
            catch { }
        }
        private void btnCreateNewPeriod_Click(object sender, EventArgs e)
        {
            PeriodRangeView frm = new PeriodRangeView(true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.SelectedPeriod != null)
                {
                    entPeriodRange.Add(frm.SelectedPeriod);
                }
            }
        }
        private void LoyaltyProgramView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private void LoyaltyProgramView_atAfterDelete(object source)
        {
            try
            {
                txtName.Focus();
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
