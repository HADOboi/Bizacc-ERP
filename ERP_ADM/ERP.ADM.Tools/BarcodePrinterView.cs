using atACC.ANI.Transactions;
using atACC.Common;
using atACC.Common.SubForms;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Objects;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using TextBox = System.Windows.Forms.TextBox;

namespace atACC.ADM.Tools
{
    public partial class BarcodePrinterView : FormBase
    {
		DataGridViewTextBoxEditingControl txt;
		#region Constructor
        public BarcodePrinterView()
        {
            InitializeComponent();
			db = atContext.CreateContext();
			objLib = new CommonLibClasses();
			aniHelper = new ANIHelper();
			barcodeHelper = new BarcodeHelper();
			bindBarcodePrinter.AddingNew += new AddingNewEventHandler(bindBarcodePrinter_AddingNew);
        }

		void bindBarcodePrinter_AddingNew(object sender, AddingNewEventArgs e)
		{
			if(dgMain.Rows.Count == bindBarcodePrinter.Count)
			{
				bindBarcodePrinter.RemoveAt(bindBarcodePrinter.Count - 1);
			}
		}
		#endregion

        #region Private Variables
        int _TransactionID = 0;
        List<InventoryDTL2> entInventoryDTLs;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        BarcodeHelper barcodeHelper;
        string _QtyFormat; 
		string _AmountFormat;
        string sKeyChar = "";
		bool _IsTextilesBarcode;
        #endregion

        #region Private Methods
        private void PopulateUserTypeCaption()
        {
            Col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
            Col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
            Col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
            Col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
        }
        private void fnBindGrids()
        {
			List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
			MultiRate defaultMultirate = new MultiRate();
			defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
			defaultMultirate.id = 0;
			entMultirates.Add(defaultMultirate);
			bindRates.DataSource = null;
			bindRates.DataSource = entMultirates;
			Col_MultiRate.DisplayMember = "RateName";
			Col_MultiRate.ValueMember = "id";
			Col_MultiRate.DataSource = bindRates;

			bindBatches.DataSource = null;
			bindBatches.DataSource = db.ProductBatches.ToList();
			Col_Batch.DisplayMember = "BatchName";
			Col_Batch.ValueMember = "id";
			Col_Batch.DataSource = bindBatches;

			bindUnits.DataSource = null;
			bindUnits.DataSource = db.ProductUnits.ToList();
			Col_Unit.DisplayMember = "Name";
			Col_Unit.ValueMember = "id";
			Col_Unit.DataSource = bindUnits;

			bindBarcodePrinter.DataSource = null;
			bindBarcodePrinter.DataSource = entInventoryDTLs;
            dgMain.AutoGenerateColumns = false;
            dgMain.DataSource = null;
            dgMain.DataSource=bindBarcodePrinter;
			dgMain.AllowUserToAddRows = true;
        }
		private void LoadSettings()
		{
			_QtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            _AmountFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
        }
		private void ApplyGridStyle()
		{
			GlobalFunctions.ApplyNumericCellStyle(_QtyFormat, Col_Qty);
            GlobalFunctions.ApplyNumericCellStyle(_QtyFormat, Col_SalesQty);
            GlobalFunctions.ApplyNumericCellStyle(_AmountFormat, Col_SalesRate);
            GlobalFunctions.ApplyNumericCellStyle(_AmountFormat, Col_SalesAmount);

            Col_Unit.Visible = GlobalFunctions.blnUnit;
			Col_MultiRate.Visible = GlobalFunctions.blnMultiRate;
			Col_Batch.Visible = GlobalFunctions.blnBatch;
			Col_UserType1.Visible = GlobalFunctions.GetANISettings("UserType1");
			Col_UserType2.Visible = GlobalFunctions.GetANISettings("UserType2");
			Col_UserType4.Visible = GlobalFunctions.GetANISettings("UserType4");
			Col_UserType3.Visible = GlobalFunctions.GetANISettings("UserType3");
			Col_ManufDate.Visible = GlobalFunctions.blnShowManufAndExpiryDateInBarcodePrinter;
			Col_ExpiryDate.Visible = GlobalFunctions.blnShowManufAndExpiryDateInBarcodePrinter;
		}
		private void Clear()
		{
			txtVoucherNo.Text = "";
			_TransactionID = 0;
			cmbTransaction.SelectedValue = (int)ENMVBarcodeTransactions.PurchaseInvoice;
			entInventoryDTLs = new List<InventoryDTL2>();
			fnBindGrids();
		}
		private void PopulateTransactions()
		{
			List<MasterValue> entBarcodeTransactions;
			entBarcodeTransactions = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BarcodeTransactions).ToList();
			cmbTransaction.DisplayMember = "Name";
			cmbTransaction.ValueMember = "id";
			cmbTransaction.DataSource = entBarcodeTransactions;
		}
		private void FillProductDetails(Product p)
		{
			InventoryDTL2 inventoryDtl = (InventoryDTL2)dgMain.CurrentRow.DataBoundItem;
			if (inventoryDtl != null)
			{
				inventoryDtl.SlNo = dgMain.CurrentRow.Index + 1;
				inventoryDtl.ProductName = p.Name;
				inventoryDtl.FK_ProductID = p.id;
				inventoryDtl.ProductCode = p.Code;
				inventoryDtl.Qty = 1;
				inventoryDtl.ManufDate = DateTime.Now.Date;
				inventoryDtl.ExpiryDate = DateTime.Now.Date;
                ANICommon.ShowSerialNumbers(getCurrent(), 0, ENMVMTTransactionType.Sales);
            }
		}
		private void LoadTransaction()
			{
			errorProvider.Clear();
			if(cmbTransaction.SelectedValue != null)
			{
				entInventoryDTLs = new List<InventoryDTL2>();
				if(cmbTransaction.SelectedValue.ToInt32() == (int)ENMVBarcodeTransactions.PurchaseInvoice)
				{
					_TransactionID = db.PurchaseHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text).Select(x => x.id).SingleOrDefault();
					if(_TransactionID != 0)
					{
						List<PurchaseDTL> purchaseDtls = db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == _TransactionID).OrderBy(x => x.SlNo).ToList();
						foreach(PurchaseDTL dtl in purchaseDtls)
						{
							InventoryDTL2 invDtl = new InventoryDTL2();
							GlobalFunctions.CopyData(dtl, invDtl);
							invDtl.id = dtl.id;
							invDtl.Qty = dtl.StickerQty;
							entInventoryDTLs.Add(invDtl);
						}				
					}
				}
				else if(cmbTransaction.SelectedValue.ToInt32() == (int)ENMVBarcodeTransactions.MaterialReceipt)
				{
					_TransactionID = db.MaterialReceiptHDRs.Where(x => 
															x.VoucherNo == txtVoucherNo.Text).Select(x => 
															x.id).SingleOrDefault();
					if(_TransactionID != 0)
					{
						List<MaterialReceiptDTL> materialReceiptDtls = db.MaterialReceiptDTLs.Where(x =>
															x.FK_MaterialReceiptHdrID == _TransactionID).OrderBy(x => x.SlNo).ToList();
						foreach(MaterialReceiptDTL dtl in materialReceiptDtls)
						{
							InventoryDTL2 invDtl = new InventoryDTL2();
							GlobalFunctions.CopyData(dtl, invDtl);
							invDtl.id = dtl.id;
							invDtl.Qty = dtl.StickerQty;
							entInventoryDTLs.Add(invDtl);
						}						
					}
				}
				else if(cmbTransaction.SelectedValue.ToInt32() == (int)ENMVBarcodeTransactions.OpeningStock)
				{
					_TransactionID = db.OpeningStockHDRs.Where(x =>
															x.VoucherNo == txtVoucherNo.Text).Select(x =>
															x.id).SingleOrDefault();
					if(_TransactionID != 0)
					{
						List<OpeningStockDTL> openingStockDtls = db.OpeningStockDTLs.Where(x =>
															x.FK_OpeningStockHDRID == _TransactionID).OrderBy(x => x.SlNo).ToList();
						foreach(OpeningStockDTL dtl in openingStockDtls)
						{
							InventoryDTL2 invDtl = new InventoryDTL2();
							GlobalFunctions.CopyData(dtl, invDtl);
							invDtl.id = dtl.id;
							entInventoryDTLs.Add(invDtl);
						}
					}
				}
				if(entInventoryDTLs.Count == 0)
				{
					errorProvider.SetError(txtVoucherNo, MessageKeys.MsgRecordNotFound);
				}
				else
				{
					var tmpDtl = (from dtl in entInventoryDTLs
								  join p in db.Products on dtl.FK_ProductID equals p.id
								  select new { dtl, p }).ToList();
					tmpDtl.ForEach(x =>
					{
						x.dtl.ProductCode = x.p.Code;
						x.dtl.ProductName = x.p.Name;
					});					
				}
				fnBindGrids();
				foreach(DataGridViewRow drow in dgMain.Rows)
				{
					if(drow.Cells[col_ProductID.Name].Value != null)
					{
						LoadGridCombosRowWise(drow, drow.Cells[col_ProductID.Name].Value.ToInt32());
					}
				}
			}
		}
		public void TaxCalculations(IInventoryDTL2 invtDTL)
		{
			List<Slab> Slabs;
			Slab Tax1Slab = null, Tax2Slab = null, Tax3Slab = null, GSTSlab = null, VATSlab = null, AddnlTaxSlab = null, DiscountSlab = null, ExciseDutySlab = null;
			int iProductID, iTransactionType;
			if (invtDTL != null)
			{
				if (invtDTL.FK_ProductID == null) { return; }

				iProductID = invtDTL.FK_ProductID.toInt32();
				iTransactionType = (int)ENMVMTTransactionType.Sales;
				Slabs = (from slab in db.Slabs
						 join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
						 where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
						 && prdSlab.FK_ProductID == iProductID
						 && prdSlab.FK_MasterValueTransactionType == iTransactionType
						 select slab).ToList();
				if (GlobalFunctions.blnTax1) { Tax1Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).FirstOrDefault(); }
				if (GlobalFunctions.blnTax2) { Tax2Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).FirstOrDefault(); }
				if (GlobalFunctions.blnTax3) { Tax3Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).FirstOrDefault(); }
				if (GlobalFunctions.blnGST) { GSTSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault(); }
				if (GlobalFunctions.blnVAT) { VATSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault(); }
				if (GlobalFunctions.blnAddnlTax) { AddnlTaxSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).FirstOrDefault(); }
				if (GlobalFunctions.blnSlabDiscount) { DiscountSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).FirstOrDefault(); }
				if (GlobalFunctions.blnExiseDuty) { ExciseDutySlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).FirstOrDefault(); }
				decimal dcTotalInclusiveTaxPerc = getTotalInclusiveTaxPercentage(Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab, AddnlTaxSlab, DiscountSlab, ExciseDutySlab);
				invtDTL.InclusiveRate = (invtDTL.Rate * (100 + dcTotalInclusiveTaxPerc)) / 100;// Inclusive  Rate
			}
		}
		public decimal getTotalInclusiveTaxPercentage(params Slab[] slabs)
		{
			decimal totalPerc = 0;
			foreach (Slab slab in slabs)
			{
				if (GlobalFunctions.blnInclusiveRateInSales && slab != null && slab.isInclusive.toInt32() != 1 && slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount)
				{
					totalPerc += slab.Value.ToDecimal();
				}
				else if(!GlobalFunctions.blnInclusiveRateInSales && slab != null && slab.isInclusive.toInt32() == 1 && slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount)
				{
					totalPerc += slab.Value.ToDecimal();
				}
			}
			return totalPerc;
		}
        private InventoryDTL2 getCurrent()
        {
            try
            {

                if (dgMain.CurrentRow != null)
                {
                    InventoryDTL2 dtl = (InventoryDTL2)dgMain.CurrentRow.DataBoundItem;
                    return dtl;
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
        private void LoadBatches(DataGridViewRow currentRow, int productID)
		{
			List<ProductBatch> entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == productID).ToList();
			ProductBatch pbatch = new ProductBatch();
			pbatch.BatchCode = "";
			pbatch.id = 0;
			pbatch.BatchName = GlobalFunctions.strDefaultCaption;
			pbatch.FK_ProductID = productID;
			entProductBatches.Add(pbatch);
			DataGridViewComboBoxCell _Batchcell = (currentRow.Cells[Col_Batch.Index] as DataGridViewComboBoxCell);
			_Batchcell.DataSource = entProductBatches; _Batchcell.DisplayMember = "BatchName"; _Batchcell.ValueMember = "id";
		}
		private void LoadUnits(DataGridViewRow currentRow, int productID)
		{
			List<ProductUnit> entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == productID).ToList();
			DataGridViewComboBoxCell _UnitCell = (currentRow.Cells[Col_Unit.Index] as DataGridViewComboBoxCell);
			_UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
		}
		private void LoadUserType1(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType1 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType1).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[Col_UserType1.Index] as DataGridViewComboBoxCell);
			_UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
		}
		private void LoadUserType2(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType2 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType2).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[Col_UserType2.Index] as DataGridViewComboBoxCell);
			_UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
		}
		private void LoadUserType3(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType3 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType3 != null).Select(x => x.UserType3).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[Col_UserType3.Index] as DataGridViewComboBoxCell);
			_UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";

		}
		private void LoadUserType4(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType4 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType4 != null).Select(x => x.UserType4).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[Col_UserType4.Index] as DataGridViewComboBoxCell);
			_UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
		}
		private void LoadGridCombosRowWise(DataGridViewRow currentRow, int productID)
		{
			LoadBatches(currentRow, productID);
			LoadUnits(currentRow, productID);
			LoadUserType1(currentRow, productID);
			LoadUserType2(currentRow, productID);
			LoadUserType3(currentRow, productID);
			LoadUserType4(currentRow, productID);			
		}
		private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
		{
			int row_index = _currentCell.OwningRow.Index;
			int col_index = _currentCell.OwningColumn.Index;
			DataGridViewCell cell = dgMain.Rows[row_index].Cells[col_index + 1];
			if(cell.Visible && cell.ReadOnly == false)
			{
				return cell;
			}
			else
			{
				return MoveForward(cell);
			}
		}
		#endregion

		#region Grid Events
        private void dgMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
		private void dgMain_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			if(e.Control is DataGridViewComboBoxEditingControl)
			{
				DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
				if(cb != null)
				{
					cb.DropDownStyle = ComboBoxStyle.DropDownList;
					cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
					cb.SelectedIndex = -1;
					cb.Focus();
				}

			}
			else if(e.Control is DataGridViewTextBoxEditingControl)
			{
				txt = (DataGridViewTextBoxEditingControl)e.Control;
				if(txt != null)
				{
					txt.KeyDown -= new KeyEventHandler(txt_KeyDown);
					txt.KeyDown += new KeyEventHandler(txt_KeyDown);
					txt.KeyPress -= new KeyPressEventHandler(txt_KeyPress);
					txt.KeyPress += new KeyPressEventHandler(txt_KeyPress);
					txt.KeyUp -= new KeyEventHandler(txt_KeyUp);
					txt.KeyUp += new KeyEventHandler(txt_KeyUp);
				}
			}
		}

		void txt_KeyUp(object sender, KeyEventArgs e)
		{
			if(dgMain.CurrentCell.OwningColumn.Name == Col_ProductName.Name)
			{
				if(e.KeyCode == Keys.Return) { return; }
				if(e.KeyCode == Keys.Escape) { return; }
				e.Handled = true;
				//ItemSearchView frm = new ItemSearchView(sKeyChar);
                atACC.ANI.Transactions.SubForms.ItemSearchView frm = new atACC.ANI.Transactions.SubForms.ItemSearchView(sKeyChar, ENMVMTTransactionType.Purchase, ENMVMTTransactionType.Sales, null);
                if (frm.ShowDialog() == DialogResult.OK)
				{
					InventoryDTL2 inventoryDtl = (InventoryDTL2)dgMain.CurrentRow.DataBoundItem;
					if(inventoryDtl != null)
					{
						dgMain.CurrentCell = MoveForward(dgMain.CurrentCell);
						LoadGridCombosRowWise(dgMain.CurrentRow, frm.selectedProductID);
						inventoryDtl.SlNo = dgMain.CurrentRow.Index + 1;
						inventoryDtl.ProductName = frm.selectedProductName;
						inventoryDtl.FK_ProductID = frm.selectedProductID;
						inventoryDtl.ProductCode = frm.selectedProductCode;
						inventoryDtl.Qty = 1;
						inventoryDtl.ManufDate = DateTime.Now.Date;
						inventoryDtl.ExpiryDate = DateTime.Now.Date;

                        if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                        {
                            if (GlobalFunctions.blnBatch && frm.SelectedBatchID != 0) // Batch Popup
                            {
                                inventoryDtl.FK_BatchID = frm.SelectedBatchID;
                            }
                            else
                            {
                                inventoryDtl.FK_BatchID = null;
                            }
                            if (GlobalFunctions.blnUnit && frm.SelectedUnitID != 0) // Unit Popup
                            {
                                inventoryDtl.FK_UnitID = frm.SelectedUnitID;
                            }
                            else
                            {
                                inventoryDtl.FK_UnitID = null;
                            }
                            if (GlobalFunctions.blnMultiRate) // MultiRate Popup
                            {
                                inventoryDtl.FK_RateID = frm.SelectedMultiRateID;
                            }
                            else
                            {
                                inventoryDtl.FK_RateID = null;
                            }
                            ANICommon.ShowSerialNumbers(getCurrent(), 0, ENMVMTTransactionType.Sales);
                            dgMain.CurrentCell = dgMain.Rows[dgMain.CurrentCell.RowIndex].Cells[Col_Qty.ReadOnly ? Col_SalesQty.Index : Col_Qty.Index];
                        }
                    }
					
				}
			}
		}

		void txt_KeyPress(object sender, KeyPressEventArgs e)
		{
			sKeyChar = e.KeyChar.ToString();
			if(dgMain.CurrentCell.OwningColumn.Name == Col_Qty.Name )
			{
				if(Char.IsDigit(e.KeyChar)) return;
				if(Char.IsControl(e.KeyChar)) return;
				if((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
				if((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
				if((e.KeyChar == '-') && ((sender as TextBox).Text.Contains('-') == false)) return;
				if((e.KeyChar == '-') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
				e.Handled = true;
			}
		}

		void txt_KeyDown(object sender, KeyEventArgs e)
		{
			sKeyChar = string.Empty;
			if (e.KeyCode == Keys.Return)
			{
				int index = dgMain.SelectedCells[0].OwningRow.Index;
				if (txt.Text.Trim() != "")
				{
					InventoryDTL2 inventoryDtl = (InventoryDTL2)dgMain.CurrentRow.DataBoundItem;
					if (inventoryDtl != null)
					{
						//Code Based Barcode
						if (db.Products.Where(x => x.Code == txt.Text).Any())
						{
							Product p = db.Products.Where(x => x.Code == txt.Text).SingleOrDefault();
							if (p != null)
							{
								dgMain.CurrentCell = MoveForward(dgMain.CurrentCell);
								LoadGridCombosRowWise(dgMain.CurrentRow, p.id);
								FillProductDetails(p);

                                //Unit
                                List<ProductUnit> _entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == p.id).OrderBy(x => x.Name).ToList();
                                if (_entProductUnits.Count > 0)
                                {
                                    int? iDefaultUnit;
                                    ProductVRL _productvrl = db.ProductVRLs.Where(x => x.FK_ProductID == p.id).SingleOrDefault();
                                    if (_productvrl != null)
                                    {
                                        iDefaultUnit = _productvrl.FK_DefaultSalesUnit;  
                                    }
                                    else
                                    {
                                        iDefaultUnit = null;
                                    }
                                    UnitSelectionView unit = new UnitSelectionView(_entProductUnits, iDefaultUnit, p.id, p.Name, ENMVMTTransactionType.Sales);

                                    if (unit.ShowDialog() == DialogResult.OK)
                                    {
                                        inventoryDtl.FK_UnitID = unit.SelectedUnitID;
                                    }
                                    
                                }

                            }
						}
						//Unit Based Barcode
						else if (db.ProductRates.Where(x => x.UnitBarcode == txt.Text && x.isDefault == true).Any())
                        {
							ProductRates productRate = db.ProductRates.Where(x => x.UnitBarcode == txt.Text && x.isDefault == true).FirstOrDefault();
							if(productRate != null)
                            {
								Product p = db.Products.Where(x => x.id == productRate.FK_ProductID).SingleOrDefault();
								if (p != null)
								{
									dgMain.CurrentCell = MoveForward(dgMain.CurrentCell);
									LoadGridCombosRowWise(dgMain.CurrentRow, p.id);
									FillProductDetails(p);
									inventoryDtl.FK_UnitID = productRate.FK_UnitID;
								}
							}
						}
						//Batch Based Barcode
						else if (db.ProductRates.Where(x => x.BatchBarcode == txt.Text && x.isDefault == true).Any())
						{
							ProductRates productRate = db.ProductRates.Where(x => x.BatchBarcode == txt.Text && x.isDefault == true).FirstOrDefault();
							if (productRate != null)
							{
								Product p = db.Products.Where(x => x.id == productRate.FK_ProductID).SingleOrDefault();
								if (p != null)
								{
									dgMain.CurrentCell = MoveForward(dgMain.CurrentCell);
									LoadGridCombosRowWise(dgMain.CurrentRow, p.id);
									FillProductDetails(p);
									inventoryDtl.FK_BatchID = productRate.FK_BatchID;
								}
							}
						}
						if (_IsTextilesBarcode)
						{
							inventoryDtl.SalesRate = aniHelper.SelectRateFromProduct(inventoryDtl, db, ENMVMTTransactionType.Sales, null);
                            dgMain.CurrentCell = dgMain[Col_SalesQty.Index, dgMain.CurrentRow.Index];
							dgMain.Refresh();
                        }

                    }
				}
				else
				{
                    dgMain.CurrentCell = MoveForward(dgMain.CurrentCell);
                }
			}
		}

		#endregion

		#region Form Events
		private void BarcodePrinter_Load(object sender, EventArgs e)
		{
			PopulateUserTypeCaption();
			PopulateTransactions();
			LoadSettings();
			ApplyGridStyle();
			Clear();
		}
		private void BarcodePrinterView_Shown(object sender, EventArgs e)
		{
			
		}
		#endregion

		#region Control Events
		private void tsNew_Click(object sender, EventArgs e)
		{
			Clear();
		}
		private void tsBarcode_Click(object sender, EventArgs e)
		{
			try
			{
				
                entInventoryDTLs.ForEach(x =>
                {
                    if (GlobalFunctions.blnInclusiveRateInSales)
                    {
                        x.Rate = aniHelper.SelectRateFromProduct(x, db, ENMVMTTransactionType.Sales,null);
						TaxCalculations(x);
					}
                    else
                    {
                        x.Rate = aniHelper.SelectRateFromProduct(x, db, ENMVMTTransactionType.Sales,null);
                        TaxCalculations(x);
                    }
					if(_IsTextilesBarcode && x.ProductCode.Length == 4)
					{
						decimal dcCF = aniHelper.GetUnitCF(db, x.FK_ProductID, x.FK_UnitID);

						x.TextilesBarcode = (x.ProductCode + "00000").Substring(0, 7) + (x.SalesQty * dcCF).ToString("000.00").Replace(".","") + (x.SalesAmount).ToString("00000.000").Replace(".", "");

                    }
                });
                barcodeHelper.PrintBarcode(ref db, entInventoryDTLs, _TransactionID, (ENMVBarcodeTransactions)cmbTransaction.SelectedValue.ToInt32());
			}
			catch(Exception ex)
			{
				atMessageBox.Show(ex.Message);
			}
		}
		private void tsClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}
		private void txtVoucherNo_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.KeyCode == Keys.Enter)
			{
				LoadTransaction();
			}
		}
		

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion

        private void dgMain_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
			if(e.ColumnIndex == col_Code.Index)
            {
				dgMain.BeginEdit(false);
            }
        }

        private void cmbTransaction_SelectedValueChanged(object sender, EventArgs e)
        {
			_IsTextilesBarcode = cmbTransaction.SelectedValue.ToInt32() == (int)ENMVBarcodeTransactions.TextilesBarcode;

            Col_SalesRate.Visible = Col_SalesQty.Visible = Col_SalesAmount.Visible = Col_Qty.ReadOnly = _IsTextilesBarcode;
			Col_Qty.Visible = !_IsTextilesBarcode;
        }

        private void dgMain_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
			IInventoryDTL2 dTL2 = dgMain.CurrentRow.DataBoundItem as IInventoryDTL2;
			if(dTL2 != null )
			{
				if (dgMain.CurrentCell.ColumnIndex == Col_SalesQty.Index || dgMain.CurrentCell.ColumnIndex == Col_SalesRate.Index)
					dTL2.SalesAmount = dTL2.SalesQty * dTL2.SalesRate;
				else if (dgMain.CurrentCell.ColumnIndex == Col_SalesAmount.Index)
					dTL2.SalesRate = dTL2.SalesAmount / (dTL2.SalesQty == 0 ? 1 : dTL2.SalesQty);

            }
        }
    }
}
