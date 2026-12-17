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
using atACC.Common.SubForms;
using System.Data.SqlClient;
namespace atACC.ADM.Masters
{
    public partial class BatchView : SearchFormBase2
    {
        #region Constructor
        public BatchView()
        {
            InitializeComponent();
            iContextID = 1222;
            _anihelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        ProductBatch m_ProductBatch;
        List<ProductBatch> m_ProductBatches;
        ProductRates m_ProductRate;
        atACCContextEntities db;
        ToolTip tooltip;
        string m_NumberFormat;
        ANIHelper _anihelper;
        #endregion

        #region Populate Events
        private bool isDuplicateBarcode()
        {
            DataSet dsResult = new DataSet();
            SqlHelper _sqlHelper = new SqlHelper();
            _sqlHelper.SPName = "spisDuplicateBarcodeBatch";
            SqlParameter _paramBarcode = new SqlParameter("Barcode", SqlDbType.VarChar);
            _paramBarcode.Value = txtBarcode.Text;
            SqlParameter _paramCurrentProdutID = new SqlParameter("CurrentProductID", SqlDbType.VarChar);
            _paramCurrentProdutID.Value = m_ProductBatch == null ? 0 : m_ProductBatch.FK_ProductID;
            SqlParameter _paramCurrentBatchID = new SqlParameter("CurrentBatchID", SqlDbType.VarChar);
            _paramCurrentBatchID.Value = m_ProductBatch == null ? 0 : m_ProductBatch.id;
            _sqlHelper.SqlParameters = new List<SqlParameter>();
            _sqlHelper.SqlParameters.Add(_paramBarcode);
            _sqlHelper.SqlParameters.Add(_paramCurrentProdutID);
            _sqlHelper.SqlParameters.Add(_paramCurrentBatchID);

            dsResult = _sqlHelper.ExecuteProcedure();
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                atMessageBox.Show(MessageKeys.MsgBarcode + " " + txtBarcode.Text + " "+MessageKeys.MsgHasAlreadyUsedIn + " " + dsResult.Tables[0].Rows[0]["trtype"].ToString() + " " + MessageKeys.MsgForAnotherProduct);
                return true;
            }
            return false;
        }
        private void PopulateProductBatch()
        {
            try
            {
                m_ProductBatches = db.ProductBatches.ToList();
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
                tooltip.SetToolTip(txtProductName, MessageKeys.MsgEnterProductName);
                tooltip.SetToolTip(txtBatchCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtBatchName, MessageKeys.MsgEnterBatchName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(dtManufacturingDate, MessageKeys.MsgChooseManufacturingDate);
                tooltip.SetToolTip(dtExpiryDate, MessageKeys.MsgChooseExpiryDate);
                tooltip.SetToolTip(txtPurchaseRate, MessageKeys.MsgEnterPurchaseRate);
                tooltip.SetToolTip(txtSalesRate, MessageKeys.MsgEnterSalesRate);
                tooltip.SetToolTip(txtMRP, MessageKeys.MsgEnterMaximumRetailPrice);
                tooltip.SetToolTip(txtMinimumSalesRate, MessageKeys.MsgEnterMinimumSalesRate);
                tooltip.SetToolTip(txtBarcode, MessageKeys.MsgEnterBarcode);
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
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtPurchaseRate.Format = m_NumberFormat;
                txtSalesRate.Format = m_NumberFormat;
                txtMRP.Format = m_NumberFormat;
                txtMinimumSalesRate.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CheckProductID(int _BatchID)
        {
            try
            {
                Inventory entInventory = db.Inventories.Where(x => x.FK_BatchID == _BatchID).FirstOrDefault();
                if (entInventory != null)
                {
                    txtProductName.Enabled = false;
                }
                else
                {
                    txtProductName.Enabled = true;
                }
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                //ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;

					ProductRates defRate = _anihelper.GetDefaultRate(db, frm.selectedProductID);
					if(defRate != null)
					{
						txtPurchaseRate.Value = defRate.PurchaseRate.ToDecimal();
						txtSalesRate.Value = defRate.SalesRate.ToDecimal();
						txtMinimumSalesRate.Value = defRate.MinimumSalesRate.ToDecimal();
						txtMRP.Value = defRate.MRPRate.ToDecimal();					
					}
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSalesRate_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSalesRate.isValueChanged && txtMRP.Value < txtSalesRate.Value)
                {
                    txtMRP.Value = txtSalesRate.Value;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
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
        private void BatchView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                _anihelper = new ANIHelper();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                txtBarcode.Text= _anihelper.GetMaxBatchBarcode();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
                return;
            }
        }
        private void BatchView_atAfterInitialise()
        {
            try
            {
                txtProductName.Focus();
                LoadSettings();
                ShowToolTip();
                PopulateProductBatch();
                dtManufacturingDate.MinDate = new DateTime(2000, 01, 01);
                dtExpiryDate.MaxDate = new DateTime(2999, 12, 31);
                dtManufacturingDate.Value = DateTime.Now.ToBegin();
                dtExpiryDate.Value = DateTime.Now.ToEnd();
                txtBarcode.Text = _anihelper.GetMaxBatchBarcode();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void BatchView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                //m_ProductBatch = new ProductBatch();
                //m_ProductRate = new ProductRates();
                txtProductName.Focus();
                PopulateProductBatch();
                txtBarcode.Text = _anihelper.GetMaxBatchBarcode();
                dtManufacturingDate.MinDate = new DateTime(2000, 01, 01);
                dtExpiryDate.MaxDate = new DateTime(2999, 12, 31);
                dtManufacturingDate.Enabled = dtExpiryDate.Enabled = true;
                dtManufacturingDate.Checked = dtExpiryDate.Checked = true;
                dtManufacturingDate.Value = DateTime.Now.ToBegin();
                dtExpiryDate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool BatchView_atValidate(object source)
        {
            try
            {
                if (txtProductName.Text.Trim() == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); txtProductName.Focus(); return false; 
                }
                if (dtExpiryDate.Value.Date < dtManufacturingDate.Value.Date)
                { 
                    errProvider.SetError(dtExpiryDate, MessageKeys.MsgExpiryDateShouldBeGreaterThanManufacturingDate); dtExpiryDate.Focus(); return false; 
                }
                //if (txtBatchCode.Text.Trim() == string.Empty)
                //{
                //    errProvider.SetError(txtBatchCode, MessageKeys.MsgCodeMustBeEntered); return false;
                //}
                //if (txtBatchCode.Text.Trim() == txtBarcode.Text.Trim())
                //{
                //    errProvider.SetError(txtBarcode, MessageKeys.MsgBarcodeAndProductCodeMustNotBeTheSame); txtBatchCode.Focus(); return false;
                //}
                if (isDuplicateBarcode()) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool BatchView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_ProductBatch = new ProductBatch();
                    m_ProductRate = new ProductRates();
                }
                
                //** Main Details ** Table = TB_ADM_ProducBatch **//
                m_ProductBatch.ContextID = iContextID;
                m_ProductBatch.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductBatch.LoginUserID = GlobalFunctions.LoginUserID;
                m_ProductBatch.BatchCode = txtBatchCode.Text;
                m_ProductBatch.BatchName = txtBatchName.Text;
                m_ProductBatch.FK_ProductID = txtProductName.Tag.ToString2().ToInt32();
                m_ProductBatch.Description = txtDescription.Text;
                m_ProductBatch.ManufDate = dtManufacturingDate.Checked ? (DateTime?) dtManufacturingDate.Value : null;
                m_ProductBatch.ExpiryDate = dtExpiryDate.Checked ? (DateTime?) dtExpiryDate.Value : null;

                //** Rate Details ** Table = TB_ADM_ProductRates **//
                m_ProductRate.ContextID = iContextID;
                m_ProductRate.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductRate.LoginUserID = GlobalFunctions.LoginUserID;
                m_ProductRate.FK_ProductID = m_ProductBatch.FK_ProductID;
                m_ProductRate.FK_BatchID = m_ProductBatch.id;
                m_ProductRate.PurchaseRate = txtPurchaseRate.Value;
                m_ProductRate.SalesRate = txtSalesRate.Value;
                m_ProductRate.MRPRate = txtMRP.Value;
                m_ProductRate.MinimumSalesRate = txtMinimumSalesRate.Value;
                m_ProductRate.BatchBarcode = txtBarcode.Text;
                m_ProductRate.isDefault = true;
                if(NewRecord)
                {
                    db.ProductBatches.AddObject(m_ProductBatch);
                    db.ProductRates.AddObject(m_ProductRate);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ProductBatch, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_ProductRate, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_BatchCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgBatch + " (" + txtBatchCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtBatchCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_BatchName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgBatch + " (" + txtBatchName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtBatchName.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("CHK_DuplicateBatchBarcode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAlreadyExist);
                        txtBatchName.Focus();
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
        private bool BatchView_atAfterSave(object source)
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
        private void BatchView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vProductBatch = m_ProductBatches.Select(x => new { id = x.id, ProductName = x.Product.Name, Code = x.BatchCode, BatchName = x.BatchName }).OrderByDescending(x => x.id);
                e.SearchEntityList = vProductBatch;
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
            try
            {
                db = atContext.CreateContext();
                m_ProductBatch = db.ProductBatches.Where(x => x.id == ID).SingleOrDefault();
                dtManufacturingDate.MinDate = new DateTime(2000, 01, 01);
                dtExpiryDate.MaxDate = new DateTime(2999, 12, 31);
                if (m_ProductBatch != null)
                {
                    var ProductName = db.Products.ToList().Where(x => x.id == m_ProductBatch.FK_ProductID).First();
                    txtProductName.Text = ProductName.Name;
                    txtProductName.Tag = m_ProductBatch.FK_ProductID;
                    txtBatchCode.Text = m_ProductBatch.BatchCode;
                    txtBatchName.Text = m_ProductBatch.BatchName;
                    txtDescription.Text = m_ProductBatch.Description;

                    if (m_ProductBatch.ManufDate == null)
                        dtManufacturingDate.Checked = false;
                    else
                        dtManufacturingDate.Value = m_ProductBatch.ManufDate.Value;

                    if (m_ProductBatch.ExpiryDate == null)
                        dtExpiryDate.Checked = false;
                    else
                        dtExpiryDate.Value = m_ProductBatch.ExpiryDate.Value;                    

                    m_ProductRate = db.ProductRates.Where(x => x.FK_BatchID == m_ProductBatch.id && x.FK_UnitID == null && x.FK_RateID == null
                    && x.UserType1 == null && x.UserType2 == null && x.UserType3 == null && x.UserType4 == null && x.isDefault==true).SingleOrDefault();
					if(m_ProductRate != null)
					{
						txtPurchaseRate.Value = m_ProductRate.PurchaseRate.Value;
						txtSalesRate.Value = m_ProductRate.SalesRate.Value;
						txtMRP.Value = m_ProductRate.MRPRate.Value;
						txtMinimumSalesRate.Value = m_ProductRate.MinimumSalesRate.Value;
						txtBarcode.Text = m_ProductRate.BatchBarcode;
					}
					else
					{
						txtPurchaseRate.Value = 0;
						txtSalesRate.Value = 0;
						txtMRP.Value = 0;
						txtMinimumSalesRate.Value = 0;
						txtBarcode.Text = string.Empty;
					}
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool BatchView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProductBatch = new { id = 0, ProductName = "", Code = "", BatchName = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vProductBatch).id);
                    dtManufacturingDate.Enabled = dtExpiryDate.Enabled = false;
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
        private void BatchView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtProductName.Focus();
                CheckProductID(m_ProductBatch.id);
                dtManufacturingDate.Enabled = dtExpiryDate.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool BatchView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
				if(m_ProductRate != null) db.DeleteObject(m_ProductRate);
                db.DeleteObject(m_ProductBatch);
                db.SaveChanges();
                PopulateProductBatch();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void BatchView_atAfterDelete(object source)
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
