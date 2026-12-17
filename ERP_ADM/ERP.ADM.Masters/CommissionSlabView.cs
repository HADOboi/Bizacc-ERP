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

namespace atACC.ADM.Masters
{
    public partial class CommissionSlabView: SearchFormBase2
    {
        #region Constructor
        public CommissionSlabView()
        {
            InitializeComponent();
            iContextID = 1343;
        }
        #endregion

        #region Private Variable
        CommissionSlabHDR entComSlabHDR;
        List<CommissionSlabHDR> entComSlabHDRs;
        List<CommissionSlabDTL> entComSlabDTLs;
        List<CommissionSlabDTL> entComSlabDTLsOLD;
        atACCContextEntities db;
        ANIHelper aniHelper;
        #endregion

        #region Populate Events
        private void PopulateCommissionSlabs()
        {
            try
            {
                entComSlabHDRs = db.CommissionSlabHDRs.ToList();
                entComSlabDTLs = new List<CommissionSlabDTL>();
                entComSlabDTLsOLD = new List<CommissionSlabDTL>();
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
                dgCommissionSlabDet.AutoGenerateColumns = false;
                dgCommissionSlabDet.DataSource = null;
                dgCommissionSlabDet.DataSource = null;
                bindCommissionSlabDet.DataSource = entComSlabDTLs;
                dgCommissionSlabDet.DataSource = bindCommissionSlabDet;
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
                string NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                ColRangeFrom.DefaultCellStyle.Format = NumberFormat;
                ColRangeTo.DefaultCellStyle.Format = NumberFormat;
                ColValue.DefaultCellStyle.Format = NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            entComSlabHDR = db.CommissionSlabHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (entComSlabHDR != null)
            {
                txtCode.Text = entComSlabHDR.Code;
                txtName.Text = entComSlabHDR.Name;
                txtDescription.Text = entComSlabHDR.Description;
                entComSlabDTLs = db.CommissionSlabDTLs.Where(x => x.FK_CommissionSlabHDRID == ID).ToList();
                entComSlabDTLsOLD = new List<CommissionSlabDTL>(entComSlabDTLs);
                fnBindGrid();
            }
        }
        #endregion

        #region Form Events
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgCommissionSlabDet.CurrentCell.OwningColumn.Name == ColRangeFrom.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
            if (dgCommissionSlabDet.CurrentCell.OwningColumn.Name == ColRangeTo.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
            if (dgCommissionSlabDet.CurrentCell.OwningColumn.Name == ColValue.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
        private void dgCommissionSlabDet_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                }
            }
        }
        #endregion

        #region Framework Events
        private void CommissionSlabView_atInitialise()
        {
            try 
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                entComSlabHDR = new CommissionSlabHDR();
                entComSlabDTLs = new List<CommissionSlabDTL>();
                entComSlabDTLsOLD = new List<CommissionSlabDTL>();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                MinimizeButton.Visible = false;
                MaximizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void CommissionSlabView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                PopulateCommissionSlabs();
                fnBindGrid();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void CommissionSlabView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                entComSlabHDR = new CommissionSlabHDR();
                entComSlabDTLs = new List<CommissionSlabDTL>();
                entComSlabDTLsOLD = new List<CommissionSlabDTL>();
                txtCode.Focus();
                PopulateCommissionSlabs();
                fnBindGrid();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool CommissionSlabView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (db.CommissionSlabHDRs.Where(x => x.Code.ToUpper() == txtCode.Text.ToUpper()
                   && x.id != entComSlabHDR.id).Any())
                {
                    errProvider.SetError(txtCode, MessageKeys.MsgCodeAlreadyExist);
                    return false;
                }
                if (db.CommissionSlabHDRs.Where(x => x.Name.ToUpper() == txtName.Text.ToUpper()
                    && x.id != entComSlabHDR.id).Any())
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameCanotBeDuplicate);
                    return false;
                }
                if (entComSlabDTLs.Where(x => x.Value != null).ToList().Count <= 0) 
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneRowMustBeEntered);
                    dgCommissionSlabDet.Focus(); 
                    return false; 
                }
                foreach (DataGridViewRow drow in dgCommissionSlabDet.Rows)
                {
                    drow.ErrorText = "";
                    CommissionSlabDTL commissionSlabDTL = (CommissionSlabDTL)drow.DataBoundItem;
                    if (commissionSlabDTL != null && commissionSlabDTL.Value != null)
                    {
                        if (commissionSlabDTL.EndDate <= commissionSlabDTL.StartDate)
                        {
                            drow.ErrorText = MessageKeys.MsgToDateShouldBeGreaterThanFromDate;
                            dgCommissionSlabDet.CurrentCell = drow.Cells[ColRangeTo.Name];
                            return false;
                        }
                        if (commissionSlabDTL.Value <= 0)
                        {
                            drow.ErrorText = MessageKeys.MsgValueMustBeGreaterThanZero;
                            dgCommissionSlabDet.CurrentCell = drow.Cells[ColValue.Name];
                            return false;
                        }
                        if (commissionSlabDTL.RangeFrom <= 0)
                        {
                            drow.ErrorText = MessageKeys.MsgRangeFromValueMustBeGreaterThanZero;
                            dgCommissionSlabDet.CurrentCell = drow.Cells[ColRangeFrom.Name];
                            return false;
                        }
                        if (commissionSlabDTL.RangeTo <= 0)
                        {
                            drow.ErrorText = MessageKeys.MsgRangeToValueMustBeGreaterThanZero;
                            dgCommissionSlabDet.CurrentCell = drow.Cells[ColRangeTo.Name];
                            return false;
                        }
                        if (commissionSlabDTL.RangeTo <= commissionSlabDTL.RangeFrom)
                        {
                            drow.ErrorText = MessageKeys.MsgRangeToValueShouldBeGreaterThanRangeFromValue;
                            dgCommissionSlabDet.CurrentCell = drow.Cells[ColRangeTo.Name];
                            return false;
                        }

                        int iStartValueCount = entComSlabDTLs.Where(x => x.Value != null && x.Value != 0
                        && ((x.StartDate.ToDateTime().ToBegin() >= commissionSlabDTL.StartDate.ToDateTime().ToBegin()
                            && x.StartDate.ToDateTime().ToBegin() <= commissionSlabDTL.EndDate.ToDateTime().ToBegin())
                            || (x.EndDate.ToDateTime().ToBegin() >= commissionSlabDTL.StartDate.ToDateTime().ToBegin()
                            && x.EndDate.ToDateTime().ToBegin() <= commissionSlabDTL.EndDate.ToDateTime().ToBegin()))
                        && (x.RangeFrom >= commissionSlabDTL.RangeFrom
                        && x.RangeFrom <= commissionSlabDTL.RangeTo)
                           ).ToList().Count;

                        int iEndValueCount = entComSlabDTLs.Where(x => x.Value != null && x.Value != 0
                        && ((x.StartDate.ToDateTime().ToBegin() >= commissionSlabDTL.StartDate.ToDateTime().ToBegin()
                            && x.StartDate.ToDateTime().ToBegin() <= commissionSlabDTL.EndDate.ToDateTime().ToBegin())
                            || (x.EndDate.ToDateTime().ToBegin() >= commissionSlabDTL.StartDate.ToDateTime().ToBegin()
                            && x.EndDate.ToDateTime().ToBegin() <= commissionSlabDTL.EndDate.ToDateTime().ToBegin()))
                        && (x.RangeTo >= commissionSlabDTL.RangeFrom
                        && x.RangeTo <= commissionSlabDTL.RangeTo)
                            ).ToList().Count;

                        if (iStartValueCount > 1)
                        {
                            drow.ErrorText = MessageKeys.MsgRangeAlreadyExist;
                            return false;
                        }
                        if (iEndValueCount > 1)
                        {
                            drow.ErrorText = MessageKeys.MsgRangeAlreadyExist;
                            return false;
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
        private bool CommissionSlabView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entComSlabHDR = new CommissionSlabHDR();
                }
                entComSlabHDR.ContextID = iContextID;
                entComSlabHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entComSlabHDR.LocationID = GlobalFunctions.LoginLocationID;
                entComSlabHDR.Code = txtCode.Text;
                entComSlabHDR.Name = txtName.Text;
                entComSlabHDR.Description = txtDescription.Text;
                if (NewRecord)
                {
                    db.CommissionSlabHDRs.AddObject(entComSlabHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entComSlabHDR, System.Data.EntityState.Modified);
                }

                #region Removing Deleted Grid Items
                var a1 = entComSlabDTLsOLD.Select(x => new { id = x.id });
                var a2 = entComSlabDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    CommissionSlabDTL delItem = entComSlabDTLsOLD.Where(x => x.id == deletedItem.id).First();
                    db.CommissionSlabDTLs.DeleteObject(delItem);
                    entComSlabDTLs.Remove(delItem);
                }
                #endregion

                #region Add or Update DTL
                foreach (CommissionSlabDTL commissionSlabDTL in bindCommissionSlabDet.List)
                {
                    if (commissionSlabDTL.Value != null && commissionSlabDTL.Value != 0)
                    {
                        commissionSlabDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        commissionSlabDTL.LocationID = GlobalFunctions.LoginLocationID;
                        commissionSlabDTL.FK_CommissionSlabHDRID = entComSlabHDR.id;

                        if (db.CommissionSlabDTLs.Where(x => x.id == commissionSlabDTL.id).ToList().Count == 0)
                        {
                            db.CommissionSlabDTLs.AddObject(commissionSlabDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(commissionSlabDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool CommissionSlabView_atAfterSave(object source)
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
        private void CommissionSlabView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var _entComSlabHDR = entComSlabHDRs.Select(x => new { id = x.id, Code = x.Code, Name = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = _entComSlabHDR;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool CommissionSlabView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var _entComSlabHDR = new { id = 0, Code = "", Name = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(_entComSlabHDR).id);
                }
                return true;

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
            return true;
        }
        private void CommissionSlabView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool CommissionSlabView_atDelete(object source, DeleteClickEventArgs e)
        {
            foreach (CommissionSlabDTL commissionSlabDTL in entComSlabDTLs)
            {
                if (commissionSlabDTL.Value != 0)
                {
                    db.CommissionSlabDTLs.DeleteObject(commissionSlabDTL);
                }
            }
            db.DeleteObject(entComSlabHDR);
            db.SaveChanges();
            return true;
        }
        private void CommissionSlabView_atAfterDelete(object source)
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
