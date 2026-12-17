using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;

namespace atACC.ANI.Transactions
{
    public partial class BundleComponentsView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        ANIHelper aniHelper;
		BundleComponentHDR entBundleComponentHDR;
		BundleComponentHDR entOldBundleComponentHDR;
        List<BundleComponentDTL> entBundleComponentDTLs;
        List<BundleComponentDTL> entOldBundleComponentDTLs;

        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;        

        string NumberFormat;
        string sQtyFormat;
		string sKeyChar = "";
        private bool blnBlockGrid = false;
        #endregion
        #region Constructor
        public BundleComponentsView()
        {
            InitializeComponent();
            //dgDetails.sGridID = "085B8513-BD38-40FF-88A9-3FBAF1325871";
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            iContextID = (int)EnContextID.ANI_BundlingView;			
            bindBundleComponentDTL.AddingNew += new AddingNewEventHandler(bindBundleComponentDTL_AddingNew);
            PrintButton.Visible = false;
        }

        void bindBundleComponentDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindBundleComponentDTL.Count)
            {
                bindBundleComponentDTL.RemoveAt(bindBundleComponentDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
		
		
        override public void ReLoadData(int BundleComponentHDRID)
        {
                db = atContext.CreateContext();
                
                entBundleComponentHDR = db.BundleComponentHDRs.Where(x => x.id == BundleComponentHDRID).SingleOrDefault();
				entBundleComponentHDR.CopyTo(entOldBundleComponentHDR,true);
				
				
				
            if (entBundleComponentHDR != null)
            {
                NewRecord = false;
                chkFixedRate.Checked = entBundleComponentHDR.FixedRate ?? false;

                Product p = db.Products.Where(x => x.id == entBundleComponentHDR.FK_ProductID).SingleOrDefault();
				if(p != null)
				{
					entBundleComponentHDR.ProductName = p.Name;
					entBundleComponentHDR.ProductCode = p.Code;
				}
				BindBundleGrid();
                foreach (DataGridViewRow dvRow in dgBundle.Rows)
                {
                    BundleComponentHDR objHDR = (BundleComponentHDR)dvRow.DataBoundItem;
                    if (objHDR != null && objHDR.FK_ProductID != null)
                    {
                        LoadGridCombosRowWise(dvRow, objHDR.FK_ProductID.toInt32());
                    }
                }

                var CurrentDtl = (from pdtl in db.BundleComponentDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_BundleComponentHDRID == entBundleComponentHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.Amount = x.pdtl.Rate * x.pdtl.Qty;
                });
                entBundleComponentDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldBundleComponentDTLs = new List<BundleComponentDTL>(entBundleComponentDTLs);

                BindGrid();
                foreach (DataGridViewRow dvRow in dgDetails.Rows)
                {
                    BundleComponentDTL objDTL = (BundleComponentDTL)dvRow.DataBoundItem;
                    if (objDTL != null && objDTL.FK_ProductID != null)
                    {
                        LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                    }
                }
                CalcGrand();
                LoadFullSerialNo();
            }
        }
        #endregion
        #region Private Methods
		
		private void FillBundleProduct(int _ProductID)
		{			
			BundleComponentHDR bundleHdr = getCurrentBundle();
			if(bundleHdr != null)
			{
				Product p = db.Products.Where(x => x.id == _ProductID).Single();
				if(p != null)
				{
					bundleHdr.ProductCode = p.Code;
					bundleHdr.ProductName = p.Name;
					bundleHdr.FK_ProductID = p.id;
					SelectBundleProductRate();
				}
			}
			if(dgBundle.CurrentRow != null)
			{
				dgBundle.CurrentRow.Cells[col_Bund_SlNo.Name].Value = dgBundle.CurrentRow.Cells[col_Bund_SlNo.Name].RowIndex + 1;
			}
		}
		private void SelectBundleProductRate()
		{
			BundleComponentHDR bundleHdr = getCurrentBundle();
			if(bundleHdr != null)
			{				
				if(bundleHdr.Qty == null)
				{
					bundleHdr.Qty = 1;
				}
			}
		}
        
        
		
        
        private void Clear()
        {
            try
            {
				entBundleComponentHDR = new BundleComponentHDR();
				entOldBundleComponentHDR = new BundleComponentHDR();
				entBundleComponentDTLs = db.BundleComponentDTLs.Where("1=2").ToList();
				entOldBundleComponentDTLs = new List<BundleComponentDTL>(entBundleComponentDTLs);              
                lblStatus.Visible = false;
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        

        private void CalcGrand()
        {
            if (entBundleComponentDTLs.Count > 0)
            {
                lblTotQty.Value = entBundleComponentDTLs.Sum(x => x.Qty).ToDecimal();
                lblTotCost.Value = entBundleComponentDTLs.Sum(x => x.Amount).ToDecimal();
            }
        }
        private void SelectProductDetails()
        {
            BundleComponentDTL BundleComponentDTL = (BundleComponentDTL)dgDetails.CurrentRow.DataBoundItem;
            if (BundleComponentDTL != null)
            {
				if(BundleComponentDTL.Qty == null)
				{
					BundleComponentDTL.Qty = 1;
				}
                if (BundleComponentDTL.Rate == null)
                {
                    BundleComponentDTL.Rate = aniHelper.GetDefaultRate(db, BundleComponentDTL.FK_ProductID ?? 0).PurchaseRate;
                }
            }
        }
        
        
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            BundleComponentDTL BundleComponentDTL = getCurrent();
            if (BundleComponentDTL != null)
            {
                prdToolTip.RefreshDetails(BundleComponentDTL.FK_ProductID.toInt32(), null, BundleComponentDTL.FK_UnitID, null,
                    null, null, null, null, NumberFormat,ENMVMTTransactionType.Sales);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            
        }
             
        
        private void LoadUnits(DataGridViewRow _CurrentRow, int _ProductID)
        {
			List<ProductUnit> entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID).ToList();
            DataGridViewComboBoxCell _UnitCell = (_CurrentRow.Cells[col_Unit.Index] as DataGridViewComboBoxCell);
            _UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
        }
        

        private void DeleteInvoice()
        {
            int hdrid = entBundleComponentHDR.id;
            foreach (BundleComponentDTL BundleComponentDTL in entBundleComponentDTLs)
            {
				if(BundleComponentDTL.FK_ProductID != null)
				{
					db.BundleComponentDTLs.DeleteObject(BundleComponentDTL);
				}
            }

            db.BundleComponentHDRs.DeleteObject(entBundleComponentHDR);
            db.SaveChanges();
        }
        
        private void LoadGridCombosRowWise(DataGridViewRow _CurrentRow,int _ProductID)
        {
            LoadUnits(_CurrentRow, _ProductID);
        }
		
        #endregion
		#region Bundle Grid Methods
		private void BindBundleGrid()
		{
			try
			{
				dgBundle.AutoGenerateColumns = false;
				bindBundleComponentHDR.DataSource = null;
				bindBundleComponentHDR.DataSource = entBundleComponentHDR;
				dgBundle.DataSource = bindBundleComponentHDR;
			}
			catch(Exception)
			{

				throw;
			}
		}
		#endregion
		#region Bundle Grid Events
		private void dgBundle_Leave(object sender, EventArgs e)
		{
			dgBundle.CurrentCell = null;
		}
		private void dgBundle_KeyDown(object sender, KeyEventArgs e)
		{
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    dgDetails.Focus();
                    dgDetails.CurrentCell = dgDetails.Rows[dgDetails.CurrentCell.RowIndex].Cells[col_Code.Index];
                }
            }
        }
		private void dgBundle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if(dgBundle.CurrentCell is DataGridViewComboBoxCell)
			{
				DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgBundle.CurrentCell;
				if(cb.Value != null)
				{
					SelectBundleProductRate();
				}
			}
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Product.Name)
            {
                if (NewRecord)
                {
                    BundleComponentHDR bundlingHDR = getCurrentBundle();
                    if (bundlingHDR != null)
                    {
                        BundleComponentHDR bundleComponentHDR = db.BundleComponentHDRs
                                                                .Where(x => x.FK_ProductID == bundlingHDR.FK_ProductID)
                                                                .SingleOrDefault();
                        if(bundleComponentHDR != null)
                        {
                            ReLoadData(bundleComponentHDR.id);
                            onPopulate();
                            AfterOnPopulate();
                        }
                    }
                }
            }
		}
		private void dgBundle_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
		{
			if(e.RowIndex == -1) { return; }
			if(dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
			{
				if(e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
				{
					//    e.Cancel = true;
				}
			}
			if(dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
			{
				if(e.FormattedValue.ToString().ToDecimal() < 0)
				{
					e.Cancel = true;
				}

			}
		}
		private void dgBundle_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{

		}
		private void dgBundle_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			try
			{

				if(e.Control is DataGridViewComboBoxEditingControl)
				{
					cb = (DataGridViewComboBoxEditingControl)e.Control;
					if(cb != null)
					{
                        cb.DropDownStyle = ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
						cb.SelectedIndex = -1;
						cb.Focus();
					}

				}
				else if(e.Control is DataGridViewTextBoxEditingControl)
				{
					textbox = (DataGridViewTextBoxEditingControl)e.Control;
					if(textbox != null)
					{
						textbox.KeyPress += new KeyPressEventHandler(textboxBundle_KeyPress);
						textbox.KeyUp -= new KeyEventHandler(textboxBundle_KeyUp);
						textbox.KeyUp += new KeyEventHandler(textboxBundle_KeyUp);
						textbox.KeyDown -= new KeyEventHandler(textboxBundle_KeyDown);
						textbox.KeyDown += new KeyEventHandler(textboxBundle_KeyDown);
					}
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex);
			}
		}


		void textboxBundle_KeyDown(object sender, KeyEventArgs e)
		{
			sKeyChar = string.Empty;
			if(e.KeyCode == Keys.Return)
			{
                if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        dgDetails.Focus();
                        dgDetails.CurrentCell = dgDetails.Rows[dgDetails.CurrentCell.RowIndex].Cells[col_Code.Index];
                        e.Handled = true;
                        return;
                    }
                }
                int index = dgBundle.SelectedCells[0].OwningRow.Index;
				if(textbox.Text.Trim() != "")
				{
					if(FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodePurchase)
					{
						dgBundle.CurrentCell = dgBundle.Rows[index + 1].Cells[col_Bund_Code.Name];
						e.Handled = true;
						return;
					}
					else
					{
						textbox.Text = "";
					}
				}
				//dgBundle.CurrentCell = dgBundle.Rows[index].Cells[col_Bund_Code.Index + 1];
				dgBundle.MoveForward();
			}


		}
		void textboxBundle_KeyPress(object sender, KeyPressEventArgs e)
		{
			sKeyChar = e.KeyChar.ToString();
			if(dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
			{
				if(Char.IsDigit(e.KeyChar)) return;
				if(Char.IsControl(e.KeyChar)) return;
				if((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
				if((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
				e.Handled = true;
			}
			if(dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Code.Name)
			{
				dgBundle.NotifyCurrentCellDirty(true);
			}
		}
		void textboxBundle_KeyUp(object sender, KeyEventArgs e)
		{

			if(dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Product.Name)
			{
				if(e.KeyCode == Keys.Return) { return; }
				if(e.KeyCode == Keys.Escape) { return; }
				if(e.KeyCode == Keys.Back) { return; }
				if(sKeyChar == string.Empty) { return; }

				e.Handled = true;
				int _SelectedProduct;
                bool blnPopupSelection = GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate;
                GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate = false;
                ItemSearchView frm = new ItemSearchView(sKeyChar, ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales);
				if(frm.ShowDialog() == DialogResult.OK)
				{                    
                    _SelectedProduct = frm.selectedProductID;
					FillBundleProduct(_SelectedProduct);
					LoadGridCombosRowWise(dgBundle.CurrentRow, _SelectedProduct);
                    dgBundle.MoveForward();

                }
				else
				{
					textbox.Text = "";
				}
                GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate = blnPopupSelection;
            }

		}		
		#endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindBundleComponentDTL.AllowNew) { return; } 
                dgDetails.CurrentRow.Cells[col_slno.Name].Value = dgDetails.CurrentRow.Cells[col_slno.Name].RowIndex+1;
               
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
		private BundleComponentHDR getCurrentBundle()
		{
			try
			{

				if(dgBundle.CurrentRow != null)
				{
					BundleComponentHDR BundleComponentHDR = (BundleComponentHDR)dgBundle.CurrentRow.DataBoundItem;
					return BundleComponentHDR;
				}
				else
				{
					return null;
				}
			}
			catch(IndexOutOfRangeException)
			{
				return null;
			}
			catch(Exception ex)
			{

				throw ex;
			}
		}
        private BundleComponentDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    BundleComponentDTL BundleComponentDTL = (BundleComponentDTL)dgDetails.CurrentRow.DataBoundItem;
                    return BundleComponentDTL;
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
                bindBundleComponentDTL.DataSource = null;
                bindBundleComponentDTL.DataSource = entBundleComponentDTLs;
                dgDetails.DataSource = bindBundleComponentDTL;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void initGridColumns()
        {
            try
            {
				col_Bund_Unit.Visible = col_Unit.Visible = GlobalFunctions.blnUnit;

                entBundleComponentDTLs = db.BundleComponentDTLs.Where("1=2").ToList();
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
                col_BCode.DefaultCellStyle.Format = GlobalFunctions.getANIVariable("BarcodeFormat");
                col_Qty.DefaultCellStyle.Format = sQtyFormat;
                lblTotQty.Format = sQtyFormat;

				col_Bund_Barcode.DefaultCellStyle = col_BCode.DefaultCellStyle;
				col_Bund_Qty.DefaultCellStyle = col_Qty.DefaultCellStyle;

                col_Rate.DefaultCellStyle.Format = NumberFormat;
                col_Amount.DefaultCellStyle.Format = NumberFormat;
            }
            catch (Exception)
            {

                throw;
            }
        }
       
        private void FillProduct(int _ProductID)
        {
            BundleComponentDTL pdtl = getCurrent();
            Product p=db.Products.Where(x => x.id == _ProductID).Single();
            pdtl.ProductCode = p.Code;
            pdtl.ProductName = p.Name;
            pdtl.FK_ProductID = _ProductID;
            SelectProductDetails();
            dgDetails.CurrentCell= MoveForward(dgDetails.CurrentCell);
            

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
               return  MoveForward(cell);
            }
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                BundleComponentDTL salesDtl = getCurrent();
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                salesDtl.FK_ProductID = prate.FK_ProductID;
                salesDtl.FK_UnitID = prate.FK_UnitID;
                salesDtl.Qty = 1;
                LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                CalcGrand();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProduct(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                FillProduct(prateUnit.FK_ProductID.toInt32());
                //dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillProduct(prateBatch.FK_ProductID.toInt32());
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcGrand();
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion		
		#region Form Events
		private void PurchaseInvoiceView_atInitialise()
        {
            try
            {
				LoadSettings();
                initGridColumns();
                ApplyGridStyles();            
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.Initialise);
            }
        }
        private void PurchaseInvoiceView_atNewClick(object source)
        {
            try
            {
				Clear();
				BindBundleGrid();
                BindGrid();

				dgBundle.CurrentCell = null;
				dgDetails.CurrentCell = null;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.New);

            }
        }
        private void PurchaseInvoiceView_atAfterInitialise()
        {
            NewClick();
        }
        private bool PurchaseInvoiceView_atValidate(object source)
        {
            try
            {                
                if (entBundleComponentDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(dgDetails, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                                
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    BundleComponentDTL BundleComponentDTL = (BundleComponentDTL)drow.DataBoundItem;
                    if (BundleComponentDTL != null && BundleComponentDTL.FK_ProductID != null)
                    {
                        if (BundleComponentDTL.Qty == null)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((BundleComponentDTL.Qty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }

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
        private bool PurchaseInvoiceView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
				if (NewRecord)
                {
                    db = atContext.CreateContext();
                }

                #region Saving BundleComponents  Hdr Entity
				if(dgBundle.Rows.Count > 0) { entBundleComponentHDR = (BundleComponentHDR)bindBundleComponentHDR.DataSource; }
                entBundleComponentHDR.ContextID = iContextID;
                entBundleComponentHDR.LocationID = GlobalFunctions.LoginLocationID;
                entBundleComponentHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entBundleComponentHDR.FixedRate = chkFixedRate.Checked;
                if (NewRecord)
                {
                    db.BundleComponentHDRs.AddObject(entBundleComponentHDR);					
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entBundleComponentHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldBundleComponentDTLs.Select(x => new { id = x.id });
                var a2 = entBundleComponentDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    BundleComponentDTL delItem = entOldBundleComponentDTLs.Where(x => x.id == deletedItem.id).First();
                    
                    db.BundleComponentDTLs.DeleteObject(delItem);
                    entBundleComponentDTLs.Remove(delItem);					
                }
                #endregion
                
				#region Adding or Updating BundleComponentDTLs
				foreach(BundleComponentDTL BundleComponentDTL in bindBundleComponentDTL.List)
				{
					if(BundleComponentDTL.FK_ProductID != null)
					{
						BundleComponentDTL.FK_BundleComponentHDRID = entBundleComponentHDR.id;
						BundleComponentDTL.ContextID = iContextID;
						BundleComponentDTL.LocationID = GlobalFunctions.LoginLocationID;
						BundleComponentDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        
						if(db.BundleComponentDTLs.Where(x => x.id == BundleComponentDTL.id).ToList().Count == 0)
						{
							db.BundleComponentDTLs.AddObject(BundleComponentDTL);							
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(BundleComponentDTL, System.Data.EntityState.Modified);

						}
					}
				}
				#endregion
                
				
                
                db.SaveChanges();
                
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (DbEntityValidationException ex)
            {
                foreach (DbEntityValidationResult item in ex.EntityValidationErrors)
                {
                    // Get entry
                    DbEntityEntry entry = item.Entry;
                    string entityTypeName = entry.Entity.GetType().Name;
                    // Display or log error messages
                    foreach (DbValidationError subItem in item.ValidationErrors)
                    {
                        string message = string.Format("Error '{0}' occurred in {1} at {2}",
                                 subItem.ErrorMessage, entityTypeName, subItem.PropertyName);
                        ExceptionManager.Publish(ex);
                        atMessageBox.Show(message);
                    }
                }
                return false;
            }
			catch(UpdateException updEx)
			{
				db.DetachAllEntities();				
				ExceptionManager.Process(updEx, ENOperation.Save);
				return false;
			}
			catch(Exception ex)
			{
				db.DetachAllEntities();
				ExceptionManager.Process(ex, ENOperation.Save);
				return false;
			}
        }
        private void PurchaseInvoiceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.BundleComponents;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool PurchaseInvoiceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                Clear();
                BundleComponentSearch entBundleComponentsSearch = new BundleComponentSearch(); 
                ReLoadData(e.GetSelectedEntity().Cast(entBundleComponentsSearch).Id);
               
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.AfterSearch);
            }
            return true;
        }
        private bool PurchaseInvoiceView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                DeleteInvoice();
                NewClick();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private void PurchaseInvoiceView_atAfterDelete(object source)
        {
            NewClick();
        }
		private bool BundleComponentsView_atEditClick(object source, EditClickEventArgs e)
		{
            
            blnBlockGrid = false;
            
            return true;
		}
		private void BundleComponentsView_Shown(object sender, EventArgs e)
		{
			dgBundle.CurrentCell = null;
            dgBundle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
		private void BundleComponentsView_atAfterEditClick(object source, EditClickEventArgs e)
		{
		}
		private bool PurchaseInvoiceView_atPrint(object source)
		{
			return true;
		}
        #endregion
        #region Grid Events
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
              
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
						cb.DropDownStyle = ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
						cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                        textbox.KeyUp -= new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyUp += new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyDown -= new KeyEventHandler(textbox_KeyDown);
                        textbox.KeyDown += new KeyEventHandler(textbox_KeyDown);

                    }
                }
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);
            }
        }
        void textbox_KeyDown(object sender, KeyEventArgs e)
        {
			sKeyChar = string.Empty;
            if (e.KeyCode == Keys.Return)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() != "")
                    {
                        if (FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodePurchase)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                            e.Handled = true;
                            return;
                        }
                        else
                        {
                            // textbox.Text = "";
                        }
                    }
                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
                }
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() == "")
                    {
                        e.Handled = true;
                    }
                    else
                    {

                        if (col_Unit.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Unit.Index];
                        }
                        else
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Qty.Index];
                        }
                    }
                }
            }
            
        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
				if(e.KeyCode == Keys.Back) { return; }
				if(sKeyChar == string.Empty) { return; }

                e.Handled = true;
                int _SelectedProduct;
                bool blnPopupSelection = GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate;
                GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate = false;
                ItemSearchView frm = new ItemSearchView(sKeyChar, ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _SelectedProduct = frm.selectedProductID;
                    int SelectedProductRateID;
                    SelectedProductRateID = frm.SelectedProductRateID;
                    if (SelectedProductRateID != 0)
                    {
                        FillBarcodeDetails(SelectedProductRateID.ToString());
                        int index = dgDetails.SelectedCells[0].OwningRow.Index;
                        dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                    }
                    else
                    {
                        FillProduct(_SelectedProduct);
                        LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);                        
                    }
                }
                else
                {
                    textbox.Text = "";
                }
                GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate = blnPopupSelection;
            }
           
        }     

        void cb_Validating(object sender, CancelEventArgs e)
        {
            // Create New Product If Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (dgDetails.LastKey == Keys.Enter)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        NewProductView frm = new NewProductView(0, iContextID);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {

                        }
                    }
                }
            }
           

        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
			sKeyChar = e.KeyChar.ToString();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.NotifyCurrentCellDirty(true);
            }
        }

        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
            
            if (dgDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                if (cb.Value != null)
                {
                    SelectProductDetails();
                }
            }
            BundleComponentDTL bundleComponentDTL = (BundleComponentDTL)dgDetails.CurrentRow.DataBoundItem;
            if (bundleComponentDTL != null)
            {
                if (e.ColumnIndex == col_Unit.Index)
                {
                    bundleComponentDTL.Rate = aniHelper.GetDefaultRate(db, bundleComponentDTL.FK_ProductID ?? 0).PurchaseRate * aniHelper.GetUnitCF(db, bundleComponentDTL.FK_ProductID, bundleComponentDTL.FK_UnitID);
                }
            }
            if (bundleComponentDTL != null)
                bundleComponentDTL.Amount = bundleComponentDTL.Qty * bundleComponentDTL.Rate;
            CalcGrand();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
           
            BundleComponentDTL BundleComponentDTL = getCurrent();
            
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
            }
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    e.Cancel = true;
                }

            }
            
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
            CalcGrand();
        }

        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
        }
		private void dgDetails_Leave(object sender, EventArgs e)
		{
			dgDetails.CurrentCell = null;
		}
        #endregion
        #region Control Events
		

        private void dgBundle_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
				//frmBundleComponentsAnalysis frm = new frmBundleComponentsAnalysis(entBundleComponentsAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
				//if (frm.ShowDialog() == DialogResult.OK)
				//{

				//}
            }
            catch (ArgumentOutOfRangeException)
            {

            }
            catch (IndexOutOfRangeException)
            {

            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);

            }
        }
        private void PurchaseInvoiceView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
              
            }
            switch (e.KeyCode)
            {				
                case Keys.F9:
                    dgDetails.Focus();
                    break;
            }
        }
        private void BundleComponentsView_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = false;
        }
        #endregion
        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();

            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;
            blnBlockGrid = true;
        }
        public override void onSettingsClick()
        {
            
        }





































        #endregion

        #region Pending Works
        // Product Rates Stock Update
        // Product Rates Unit Update
        // Product Rate Fetching
        // Addnl Discount Splitting
        //------------
        // LoadProduct
        //cellvalue changed event content move to cell end edit
        //





        #endregion

        private void chkFixedRate_CheckedChanged(object sender, EventArgs e)
        {
            col_Rate.Visible = col_Amount.Visible = chkFixedRate.Checked;
        }

        private void BundleComponentsView_Load(object sender, EventArgs e)
        {
            
        }
    }
}
