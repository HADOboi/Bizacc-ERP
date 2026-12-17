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
using atACC.Common.SubForms;

namespace atACC.ADM.Masters
{
    public partial class PromotionSettingView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        ANIHelper aniHelper;
        List<PromotionProductDTL> entPromotionProductDtls;
        List<PromotionProductDTL> entOldPromotionProductDtls;        
        PromotionHDR entPromotionHdr;

        DataGridViewTextBoxEditingControl textbox;        
        string NumberFormat, sQtyFormat;

        #endregion
        #region Constructor
        public PromotionSettingView()
        {
            InitializeComponent();
            dgDetails.sGridID = "4F92E89D-3ED0-4C49-82B7-27B8ED8F47DD";
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            bindPromotionProductDtl.AddingNew += new AddingNewEventHandler(bindDtl_AddingNew);            
        }
        
        void bindDtl_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindPromotionProductDtl.Count)
            {
                bindPromotionProductDtl.RemoveAt(bindPromotionProductDtl.Count - 1);
            }

        }
        #endregion
        

        #region Public Methods
        
        
        public override void ReLoadData(int iHdrID)
        {
            db = atContext.CreateContext();
            
            entPromotionHdr = db.PromotionHDRs.Where(x => x.id == iHdrID).SingleOrDefault();
            if (entPromotionHdr != null)
            {                
                NewRecord = false;
                txtName.Text = entPromotionHdr.Name;
                dtStartDate.Value = entPromotionHdr.StartDate.Value;
                dtEndDate.Value = entPromotionHdr.EndDate.Value;
                
                var CurrentDtl = (from pdtl in db.PromotionProductDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_PromotionHDRID == entPromotionHdr.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.SalesRate = aniHelper.GetDefaultRate(db, x.prd.id).SalesRate;
                });
                entPromotionProductDtls = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                entOldPromotionProductDtls = new List<PromotionProductDTL>(entPromotionProductDtls);
                
                BindGrid();
                LoadFullSerialNo();
                
            }
        }
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();

            dgDetails.Enabled = true;
        }
        #endregion
        #region Private Methods


        private void initEntities()
        {          
            entPromotionHdr = new PromotionHDR();
            entPromotionProductDtls = new List<PromotionProductDTL>();
            entOldPromotionProductDtls = new List<PromotionProductDTL>(entPromotionProductDtls);
        }
        
        private void Clear()
        {
            try
            {
                entPromotionHdr = new PromotionHDR();                
                bindPromotionProductDtl.AllowNew = true;
                
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            
        }
        
        private void DeleteInvoice()
        {
            
            foreach (PromotionProductDTL purchaseDtl in entPromotionProductDtls)
            {
                if (purchaseDtl.FK_ProductID != null)
                {
                    db.PromotionProductDTLs.DeleteObject(purchaseDtl);                    
                }
            }
            
            db.PromotionHDRs.DeleteObject(entPromotionHdr);
            db.SaveChanges();
        }
        
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (!bindPromotionProductDtl.AllowNew) { return; }
            dgDetails.CurrentRow.Cells[col_slno.Name].Value = dgDetails.CurrentRow.Cells[col_slno.Name].RowIndex + 1;

        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                row.Cells[col_slno.Name].Value = i;
                i = i + 1;
            }

        }
        private PromotionProductDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    PromotionProductDTL purchaseDtl = (PromotionProductDTL)dgDetails.CurrentRow.DataBoundItem;
                    return purchaseDtl;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void BindGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                dgDetails.EndEdit();
                bindPromotionProductDtl.DataSource = null;
                bindPromotionProductDtl.DataSource = entPromotionProductDtls;
                dgDetails.DataSource = bindPromotionProductDtl;
            }
            catch (Exception)
            {

                throw;
            }
        }
        
        private void ApplyGridStyles()
        {
            try
            {                
                col_DiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_DiscountRate.DefaultCellStyle.Format = NumberFormat;
                col_SalesRate.DefaultCellStyle.Format = NumberFormat;
                col_FromQty.DefaultCellStyle.Format = sQtyFormat;
                col_ToQty.DefaultCellStyle.Format = sQtyFormat;
                

            }
            catch (Exception)
            {

                throw;
            }

        }
        
        
        private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgDetails.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;
            }
            else
            {
                return MoveForward(cell);
            }
        }

        #endregion
        #region Form Events
        private void PromotionSettingView_atInitialise()
        {
            try
            {
                initEntities();
                ApplyGridStyles();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Initialise);
            }
        }
        private void PromotionSettingView_atNewClick(object source)
        {
            try
            {
                initEntities();

                ApplyGridStyles();

                BindGrid();
                Clear();

            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.New);
            }
        }
        private void PromotionSettingView_atAfterInitialise()
        {
            NewClick();
        }
        private bool PromotionSettingView_atValidate(object source)
        {
            try
            {
                if(txtName.Text == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);return false; };
                if (entPromotionProductDtls.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtName, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    PromotionProductDTL purchasedtl = (PromotionProductDTL)drow.DataBoundItem;
                    if (purchasedtl != null && purchasedtl.FK_ProductID != null)
                    {
                        
                    }
                }

                
                return true;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool PromotionSettingView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                }

                #region Saving Purchase Invoice  Hdr Entity
                entPromotionHdr.Name = txtName.Text;
                entPromotionHdr.StartDate = dtStartDate.Value.ToBegin();
                entPromotionHdr.EndDate = dtEndDate.Value.ToEnd();
                if (NewRecord)
                {
                    db.PromotionHDRs.AddObject(entPromotionHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPromotionHdr, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldPromotionProductDtls.Select(x => new { id = x.id });
                var a2 = entPromotionProductDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    PromotionProductDTL delItem = entOldPromotionProductDtls.Where(x => x.id == deletedItem.id).First();

                    db.PromotionProductDTLs.DeleteObject(delItem);
                    entPromotionProductDtls.Remove(delItem);                    
                }
                #endregion


                #region Adding or Updating Dtls
                foreach (PromotionProductDTL purchaseDtl in bindPromotionProductDtl.List)
                {
                    if (purchaseDtl.FK_ProductID != null)
                    {
                        purchaseDtl.FK_PromotionHDRID = entPromotionHdr.id;
                        
                        if (db.PromotionProductDTLs.Where(x => x.id == purchaseDtl.id).ToList().Count == 0)
                        {
                            db.PromotionProductDTLs.AddObject(purchaseDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(purchaseDtl, System.Data.EntityState.Modified);
                        }

                    }
                }
                
                #endregion
                
                db.SaveChanges();
                return true;
            }
            
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                
                ExceptionManager.Process(updEx, ENOperation.Save);

                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool PromotionSettingView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                DeleteInvoice();
                NewClick();                
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private void PromotionSettingView_atAfterDelete(object source)
        {
            NewClick();
        }

        #endregion
        #region Grid Events
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {

                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress -= new KeyPressEventHandler(textbox_KeyPress);
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                        
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        


        
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_FromQty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_ToQty.Name
                 || dgDetails.CurrentCell.OwningColumn.Name == col_DiscountPerc.Name
                )
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
                
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.NotifyCurrentCellDirty(true);
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
            {
                if (e.KeyChar.IsNotValidSearchChar()) { return; }
                if (e.Handled) { return; }

                e.Handled = true;
                dgDetails.NotifyCurrentCellDirty(true);

                
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    PromotionProductDTL dtl = getCurrent();
                    if(dtl != null)
                    {
                        Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                        dtl.FK_ProductID = p.id;
                        dtl.ProductCode = p.Code;
                        dtl.ProductName = p.Name;
                        dtl.SalesRate = aniHelper.GetDefaultRate(db, p.id).SalesRate;
                    }                    
                    e.Handled = true;
                    dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
                }
                else
                {
                    textbox.Text = "";
                }
            }
            
        }
        
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
  
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name || dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
            {
                dgDetails.BeginEdit(true);
            }
            
        }
        
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
        }
        
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
        }

        private void PromotionSettingView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                try
                {
                    var vRange = db.PromotionHDRs.Select(x => new { id = x.id, Name = x.Name });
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

        private bool PromotionSettingView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vRange = new { id = 0, Name = "" };
                    int iID = e.GetSelectedEntity().Cast(vRange).id;
                    ReLoadData(iID);
                    AfterOnPopulate();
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

        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            PromotionProductDTL dtl = (PromotionProductDTL)dgDetails.CurrentRow.DataBoundItem;
            if(dtl != null)
            {
                if (e.ColumnIndex == col_DiscountPerc.Index)
                    dtl.DiscountRate = dtl.SalesRate * (100 - dtl.DiscountPerc) / 100;
                else if (e.ColumnIndex == col_DiscountRate.Index && dtl.SalesRate != 0)
                    dtl.DiscountPerc = (dtl.SalesRate - dtl.DiscountRate) * 100 / dtl.SalesRate;
            }
        }

        private void PromotionSettingView_Shown(object sender, EventArgs e)
        {
            dgDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private bool PromotionSettingView_atAfterSave(object source)
        {
            
            initEntities();
            return default(bool);
        }

        
        #endregion

        
       
        


        
    }
}
