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
    public partial class ExpressionView: SearchFormBase2
    {
        #region Constructor
        public ExpressionView()
        {
            InitializeComponent();
            iContextID = 1579;
        }
        #endregion

        #region Private Variable
        ExpressionHDR entExpressionHDR;
        List<ExpressionHDR> entExpressionHDRs;
        List<ExpressionDTL> entExpressionDTLs;
        List<ExpressionDTL> entExpressionDTLsOLD;
        atACCContextEntities db;
        ANIHelper aniHelper;
        #endregion

        #region Populate Events
        private void PopulateExpressions()
        {
            try
            {
                entExpressionHDRs = db.ExpressionHDRs.ToList();
                entExpressionDTLs = new List<ExpressionDTL>();
                entExpressionDTLsOLD = new List<ExpressionDTL>();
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
                dgExpressionDet.AutoGenerateColumns = false;
                dgExpressionDet.DataSource = null;
                dgExpressionDet.DataSource = null;
                bindExpressionDet.DataSource = entExpressionDTLs;
                dgExpressionDet.DataSource = bindExpressionDet;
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
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            entExpressionHDR = db.ExpressionHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (entExpressionHDR != null)
            {
                txtUnit.Text = entExpressionHDR.Unit;
                txtName.Text = entExpressionHDR.Name;
                txtExpression.Text = entExpressionHDR.Expression;
                entExpressionDTLs = db.ExpressionDTLs.Where(x => x.FK_ExpressionHDRID == ID).OrderBy(x=> x.SlNo).ToList();
                entExpressionDTLsOLD = new List<ExpressionDTL>(entExpressionDTLs);
                fnBindGrid();
            }
        }
        #endregion

        #region Form Events
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (dgExpressionDet.CurrentCell.OwningColumn.Name == ColRangeFrom.Name)
            //{
            //    GlobalFunctions.AllowNumericCharOnly(sender, e);
            //}
            //if (dgExpressionDet.CurrentCell.OwningColumn.Name == ColRangeTo.Name)
            //{
            //    GlobalFunctions.AllowNumericCharOnly(sender, e);
            //}
            //if (dgExpressionDet.CurrentCell.OwningColumn.Name == ColValue.Name)
            //{
            //    GlobalFunctions.AllowNumericCharOnly(sender, e);
            //}
        }
        private void dgExpressionDet_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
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
        private void ExpressionView_atInitialise()
        {
            try 
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                entExpressionHDR = new ExpressionHDR();
                entExpressionDTLs = new List<ExpressionDTL>();
                entExpressionDTLsOLD = new List<ExpressionDTL>();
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
        private void ExpressionView_atAfterInitialise()
        {
            try
            {
                txtUnit.Focus();
                PopulateExpressions();
                fnBindGrid();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void ExpressionView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                entExpressionHDR = new ExpressionHDR();
                entExpressionDTLs = new List<ExpressionDTL>();
                entExpressionDTLsOLD = new List<ExpressionDTL>();
                txtUnit.Focus();
                PopulateExpressions();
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
        private bool ExpressionView_atValidate(object source)
        {
            try
            {
                if (txtUnit.Text.Trim() == "") { errProvider.SetError(txtUnit, MessageKeys.MsgCodeMustBeEntered); txtUnit.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (db.ExpressionHDRs.Where(x => x.Unit.ToUpper() == txtUnit.Text.ToUpper()
                   && x.id != entExpressionHDR.id).Any())
                {
                    errProvider.SetError(txtUnit, "Unit already used.");
                    return false;
                }
                
                if (entExpressionDTLs.Where(x => x.Name != null).ToList().Count <= 0) 
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneRowMustBeEntered);
                    dgExpressionDet.Focus(); 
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
        private bool ExpressionView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entExpressionHDR = new ExpressionHDR();
                }
                
                entExpressionHDR.Unit = txtUnit.Text;
                entExpressionHDR.Name = txtName.Text;
                entExpressionHDR.Expression = txtExpression.Text;
                if (NewRecord)
                {
                    db.ExpressionHDRs.AddObject(entExpressionHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entExpressionHDR, System.Data.EntityState.Modified);
                }

                #region Removing Deleted Grid Items
                var a1 = entExpressionDTLsOLD.Select(x => new { id = x.id });
                var a2 = entExpressionDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ExpressionDTL delItem = entExpressionDTLsOLD.Where(x => x.id == deletedItem.id).First();
                    db.ExpressionDTLs.DeleteObject(delItem);
                    entExpressionDTLs.Remove(delItem);
                }
                #endregion

                #region Add or Update DTL
                int iSlNo = 1;
                foreach (ExpressionDTL expressionDTL in bindExpressionDet.List)
                {
                    if (expressionDTL.Name != null)
                    {
                        expressionDTL.FK_ExpressionHDRID = entExpressionHDR.id;
                        expressionDTL.SlNo = iSlNo++;
                        if (db.ExpressionDTLs.Where(x => x.id == expressionDTL.id).ToList().Count == 0)
                        {
                            db.ExpressionDTLs.AddObject(expressionDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(expressionDTL, System.Data.EntityState.Modified);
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
        private bool ExpressionView_atAfterSave(object source)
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
        private void ExpressionView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var _entExpressionHDR = entExpressionHDRs.Select(x => new { id = x.id, Name = x.Name, Unit = x.Unit }).OrderByDescending(x => x.id);
                e.SearchEntityList = _entExpressionHDR;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool ExpressionView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var _entExpressionHDR = new { id = 0, Name = "", Unit = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(_entExpressionHDR).id);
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
        private void ExpressionView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtUnit.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ExpressionView_atDelete(object source, DeleteClickEventArgs e)
        {
            foreach (ExpressionDTL ExpressionDTL in entExpressionDTLs)
            {
                db.ExpressionDTLs.DeleteObject(ExpressionDTL);
            }
            db.DeleteObject(entExpressionHDR);
            db.SaveChanges();
            return true;
        }
        private void ExpressionView_atAfterDelete(object source)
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
