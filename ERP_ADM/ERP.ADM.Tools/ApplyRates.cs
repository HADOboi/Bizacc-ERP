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
using atACCFramework;
using atACC.Common.SubForms;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Database;
namespace atACC.ADM.Tools
{
    public partial class ApplyRates : DialogBase
    {
	    #region Constructor
        public ApplyRates()
        {
            InitializeComponent();
            MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
            iContextID = 1124;
			db = atContext.CreateContext();
			objLib = new CommonLibClasses();
			aniHelper = new ANIHelper();
        }
	    #endregion

	    #region Private Variables
        List<ProductRates> entProductRates;
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<ApplyProductRate> entApplyProductRates;
		ANIHelper aniHelper;
		bool _onLoad = true;
		string _NumberFormat;
	    #endregion

	    #region Populate Events
        private void PopulateProuctGroup()
        {
            try
            {
                CmbProductGroup.DataSource = db.ProductGroups.ToList();
                CmbProductGroup.DisplayMember = "Name";
                CmbProductGroup.ValueMember = "id";
                CmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateUserTypeCaption()
        {
            try
            {
                Col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
                Col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
                Col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
                Col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
                Col_UserType1.Visible = GlobalFunctions.GetANISettings("UserType1");
                Col_UserType2.Visible = GlobalFunctions.GetANISettings("UserType2");
                Col_UserType4.Visible = GlobalFunctions.GetANISettings("UserType4");
                Col_UserType3.Visible = GlobalFunctions.GetANISettings("UserType3");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateMultiRateName()
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "en-US")
                {
                    List<MultiRate> multiRates = db.MultiRates.ToList();
                    lblPurMultiRate1Perc.Text = multiRates.Where(x => x.id == 1).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate2Perc.Text = multiRates.Where(x => x.id == 2).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate3Perc.Text = multiRates.Where(x => x.id == 3).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate4Perc.Text = multiRates.Where(x => x.id == 4).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate5Perc.Text = multiRates.Where(x => x.id == 5).Select(x => x.RateName).First().ToString2() + " :";
                    lblSMultiRate1Perc.Text = lblPurMultiRate1Perc.Text;
                    lblSMultiRate2Perc.Text = lblPurMultiRate2Perc.Text;
                    lblSMultiRate3Perc.Text = lblPurMultiRate3Perc.Text;
                    lblSMultiRate4Perc.Text = lblPurMultiRate4Perc.Text;
                    lblSMultiRate5Perc.Text = lblPurMultiRate5Perc.Text;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void InitializeEntities()
        {
            try
            {
                if (chkAllProducts.Checked)
                {
                    entProductRates = db.ProductRates.Where(x => x.isDefault.Value).ToList();
                }
                else if (CmbProductGroup.SelectedValue != null)
                {
                    List<Int32> products = aniHelper.GetProducts(CmbProductGroup.SelectedValue.ToInt32()).Select(x => x.id).ToList();

                    entProductRates = (from pr in db.ProductRates.ToList()
                                       join prd in products on pr.FK_ProductID equals prd
                                       where (pr.isDefault==null?false:pr.isDefault.toBool()) 
                                       select pr).ToList();

                }
                else if (txtProductName.Tag != null)
                {
                    int prodID = txtProductName.Tag.ToInt32();
                    entProductRates = db.ProductRates.Where(x => x.isDefault.Value && x.FK_ProductID == prodID).ToList();
                }
                else
                {
                    entProductRates = new List<ProductRates>();
                }
                if (!GlobalFunctions.blnMultiRate)
                {
                    entProductRates = entProductRates.Where(x => x.FK_RateID == null).ToList();
                }
                if (!GlobalFunctions.blnBatch)
                {
                    entProductRates = entProductRates.Where(x => x.FK_BatchID == null).ToList();
                }
                if (!GlobalFunctions.blnUnit)
                {
                    entProductRates = entProductRates.Where(x => x.FK_UnitID == null).ToList();
                }
                entApplyProductRates = new List<ApplyProductRate>();
                foreach (ProductRates productRate in entProductRates.OrderBy(x=> x.FK_ProductID).ToList())
                {
                    ApplyProductRate applyProductRate = new ApplyProductRate();
                    GlobalFunctions.CopyData(productRate, applyProductRate);
                    applyProductRate.id = productRate.id;
                    applyProductRate.NewPurchaseRate = productRate.PurchaseRate;
                    applyProductRate.NewSalesRate = productRate.SalesRate;
                    applyProductRate.NewMRPRate = productRate.MRPRate;
                    applyProductRate.NewMinimumSalesRate = productRate.MinimumSalesRate;
                    entApplyProductRates.Add(applyProductRate);
                }

                var productDtl = (from pr in entApplyProductRates.ToList()
                                  join pro in db.Products on pr.FK_ProductID equals pro.id
                                  select new { pro, pr }).ToList();
                productDtl.ForEach(x =>
                {
                    x.pr.ProductName = x.pro.Name;
                    x.pr.ProductCode = x.pro.Code;

                });

                var productUnitDtl = (from pr in entApplyProductRates.ToList()
                                  join unt in db.ProductUnits on pr.FK_UnitID equals unt.id
                                  where (unt.isBaseUnit ?? 0 ) == 0
                                  select new { pr }).ToList();
                productUnitDtl.ForEach(x =>
                {
                    x.pr.IsNotBaseUnit = true;
                });
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrids()
        {
            try
            {
                List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
                MultiRate defaultMultirate = new MultiRate();
                defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
                defaultMultirate.id = 0;
                entMultirates.Add(defaultMultirate);
                Col_MultiRate.DisplayMember = "RateName";
                Col_MultiRate.ValueMember = "id";
                Col_MultiRate.DataSource = entMultirates;

                Col_Batch.DisplayMember = "BatchName";
                Col_Batch.ValueMember = "id";
                Col_Batch.DataSource = db.ProductBatches.ToList();

                Col_Unit.DisplayMember = "Name";
                Col_Unit.ValueMember = "id";
                Col_Unit.DataSource = db.ProductUnits.ToList();

                dgMain.AutoGenerateColumns = false;
                dgMain.DataSource = null;
                bindApplyRate.DataSource = null;
                bindApplyRate.DataSource = entApplyProductRates;
                dgMain.DataSource = bindApplyRate;
                
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void FillFullSlNos()
		{
            try
            {
                foreach (DataGridViewRow item in dgMain.Rows)
                {
                    item.Cells[Col_Slno.Name].Value = item.Index + 1;
                    ColorCells(item);
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void ColorCells(DataGridViewRow item)
        {
            ApplyProductRate rate = item.DataBoundItem as ApplyProductRate;
            if (rate != null && rate.IsNotBaseUnit)
            {
                item.Cells[Col_NewMinimumSalesRate.Index].ReadOnly = true;
                item.Cells[Col_NewMinimumSalesRate.Index].Style.BackColor = Color.LightYellow;
            }
        }
		private void PopulateGrid()
		{
            try
            {
                Cursor = Cursors.WaitCursor;
                lblLoading.Visible = true;
                db = atContext.CreateContext();
                Clear();
                InitializeEntities();
                fnBindGrids();
                FillFullSlNos();
            }
            catch (Exception)
            {
                
                throw;
            }	
            finally
            {
                Cursor = Cursors.Default;
                lblLoading.Visible = false;
            }
		}
		private bool IsNewRecord(ApplyProductRate applyProductRate)
		{
            try
            {
                return applyProductRate.id == 0;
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
                _NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                
            }
            catch (Exception)
            {
                throw;
            }

		}
		private void ApplyGridStyle()
		{
            try
            {
                GlobalFunctions.ApplyNumericCellStyle(_NumberFormat, Col_PurchaseRate, Col_SalesRate, Col_MRPRate,
                        Col_MinimumSalesRate, Col_NewPurchaseRate, Col_NewSalesRate, Col_NewMRPRate, Col_NewMinimumSalesRate);

                Col_Unit.Visible = GlobalFunctions.blnUnit;
                Col_MultiRate.Visible = GlobalFunctions.blnMultiRate;
                Col_Batch.Visible = GlobalFunctions.blnBatch;
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void Clear()
		{
            try
            {
                foreach (Control item in gbPurchaseRatePercs.Controls)
                {
                    if (item is TextAreaExt)
                    {
                        ((TextAreaExt)item).Clear();
                    }
                }
                foreach (Control item in gbSalesRatePercs.Controls)
                {
                    if (item is TextAreaExt)
                    {
                        ((TextAreaExt)item).Clear();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void CalculateNewPurchaseRate(int? iRateID, decimal dPerc)
		{
            try
            {
                bool blnDefaultRate;
                foreach (ApplyProductRate item in entApplyProductRates)
                {
                    blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
                    if ((item.FK_RateID == iRateID) || blnDefaultRate)
                    {
                        item.NewPurchaseRate = item.PurchaseRate * (1 + dPerc / 100);
                    }
                }
                bindApplyRate.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }	
		}
		private void CalculateNewSalesRate(int? iRateID, decimal dPerc)
        {
            try
            {

                bool blnDefaultRate;
                foreach (ApplyProductRate item in entApplyProductRates)
                {
                    blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
                    if ((item.FK_RateID == iRateID) || blnDefaultRate)
                    {
                        item.NewSalesRate = item.SalesRate * (1 + dPerc / 100);
                    }
                }
                bindApplyRate.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void CalculateNewMinSalesRate(int? iRateID, decimal dPerc)
		{
            try
            {
                bool blnDefaultRate;
                foreach (ApplyProductRate item in entApplyProductRates)
                {
                    blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
                    if ((item.FK_RateID == iRateID) || blnDefaultRate)
                    {
                        item.NewMinimumSalesRate = item.MinimumSalesRate * (1 + dPerc / 100);
                    }
                }
                bindApplyRate.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void CalculateNewMRPRate(int? iRateID, decimal dPerc)
		{
            try
            {
                bool blnDefaultRate;
                foreach (ApplyProductRate item in entApplyProductRates)
                {
                    blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
                    if ((item.FK_RateID == iRateID) || blnDefaultRate)
                    {
                        item.NewMRPRate = item.MRPRate * (1 + dPerc / 100);
                    }
                }
                bindApplyRate.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void SetProductRateObjectFromApplyProductRate(ApplyProductRate applyProductRate, ProductRates productRate)
		{
            try
            {
                productRate.ContextID = iContextID;
                productRate.LocationID = GlobalFunctions.LoginLocationID;
                productRate.LoginUserID = GlobalFunctions.LoginUserID;
                productRate.FK_ProductID = applyProductRate.FK_ProductID;
                productRate.FK_BatchID = (applyProductRate.FK_BatchID == 0 ? null : applyProductRate.FK_BatchID);
                productRate.FK_RateID = (applyProductRate.FK_RateID == 0 ? null : applyProductRate.FK_RateID);
                productRate.FK_UnitID = (applyProductRate.FK_UnitID == 0 ? null : applyProductRate.FK_UnitID);
                productRate.PurchaseRate = applyProductRate.NewPurchaseRate.ToDecimal();
                productRate.SalesRate = applyProductRate.NewSalesRate.ToDecimal();
                productRate.MRPRate = productRate.MRPRate < productRate.SalesRate ? productRate.SalesRate : productRate.MRPRate;
                productRate.MinimumSalesRate = (applyProductRate.FK_UnitID ?? 0) == 0 ? applyProductRate.NewMinimumSalesRate.ToDecimal() : productRate.MinimumSalesRate;
                productRate.UserType1 = applyProductRate.UserType1;
                productRate.UserType2 = applyProductRate.UserType2;
                productRate.UserType3 = applyProductRate.UserType3;
                productRate.UserType4 = applyProductRate.UserType4;
                productRate.isDefault = true;
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadBatches(DataGridViewRow currentRow, int productID)
		{
            try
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
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadUnits(DataGridViewRow currentRow, int productID)
		{
            try
            {
                List<ProductUnit> entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == productID).ToList();
                DataGridViewComboBoxCell _UnitCell = (currentRow.Cells[Col_Unit.Index] as DataGridViewComboBoxCell);
                _UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadUserType1(DataGridViewRow _CurrentRow, int _ProductID)
		{
            try
            {
                List<UserType> entUserType1 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType1).Distinct().Select(x => new UserType { Name = x }).ToList();
                DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[Col_UserType1.Index] as DataGridViewComboBoxCell);
                _UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadUserType2(DataGridViewRow _CurrentRow, int _ProductID)
		{
            try
            {
                List<UserType> entUserType2 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType2).Distinct().Select(x => new UserType { Name = x }).ToList();
                DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[Col_UserType2.Index] as DataGridViewComboBoxCell);
                _UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadUserType3(DataGridViewRow _CurrentRow, int _ProductID)
		{
            try
            {
                List<UserType> entUserType3 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType3 != null).Select(x => x.UserType3).Distinct().Select(x => new UserType { Name = x }).ToList();
                DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[Col_UserType3.Index] as DataGridViewComboBoxCell);
                _UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadUserType4(DataGridViewRow _CurrentRow, int _ProductID)
		{
            try
            {
                List<UserType> entUserType4 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType4 != null).Select(x => x.UserType4).Distinct().Select(x => new UserType { Name = x }).ToList();
                DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[Col_UserType4.Index] as DataGridViewComboBoxCell);
                _UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void LoadGridCombosRowWise(DataGridViewRow currentRow, int productID)
		{
            try
            {
                LoadBatches(currentRow, productID);
                LoadUnits(currentRow, productID);
                LoadUserType1(currentRow, productID);
                LoadUserType2(currentRow, productID);
                LoadUserType3(currentRow, productID);
                LoadUserType4(currentRow, productID);
            }
            catch (Exception)
            {
                throw;
            }		
		}
	    #endregion

	    #region Grid Events
        private void dgMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
		private void dgMain_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
            try
            {
                //Block editing of frozen fields of existing productrates
                if (dgMain.CurrentCell.OwningColumn.Frozen)
                {
                    ApplyProductRate entRate = (ApplyProductRate)dgMain.CurrentRow.DataBoundItem;

                    if (entRate != null && !IsNewRecord(entRate))
                    {
                       dgMain.EndEdit();
                        return;
                    }
                }
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                else if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    DataGridViewTextBoxEditingControl txt = (DataGridViewTextBoxEditingControl)e.Control;
                    txt.KeyUp -= new KeyEventHandler(txt_KeyUp);
                    txt.KeyUp += new KeyEventHandler(txt_KeyUp);
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		void txt_KeyUp(object sender, KeyEventArgs e)
		{
            try
            {
                if (dgMain.CurrentCell.OwningColumn.Name == Col_ProductName.Name)
                {
                    if (e.KeyCode == Keys.Return) { return; }
                    if (e.KeyCode == Keys.Escape) { return; }
                    e.Handled = true;
                  
                    ANI.Transactions.SubForms.ItemSearchView frm = new ANI.Transactions.SubForms.ItemSearchView(((char)e.KeyValue).ToString()
                        , ENMVMTTransactionType.Purchase, ENMVMTTransactionType.Purchase);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        ApplyProductRate appProdRate = (ApplyProductRate)dgMain.CurrentRow.DataBoundItem;
                            if (appProdRate != null)
                        {
                            dgMain.CurrentRow.Cells[Col_Slno.Index].Value = dgMain.CurrentRow.Index + 1;
                            appProdRate.FK_ProductID = frm.selectedProductID;
                            appProdRate.ProductName = frm.selectedProductName;
                            appProdRate.ProductCode = frm.selectedProductCode;
                            appProdRate.FK_UnitID = frm.SelectedUnitID == 0 ? null : (int?)frm.SelectedUnitID;
                            appProdRate.FK_BatchID = frm.SelectedBatchID == 0 ? null : (int?)frm.SelectedBatchID;
                            appProdRate.FK_RateID = frm.SelectedMultiRateID == 0 ? null : (int?)frm.SelectedMultiRateID;
                            //PurchaseDTL purchaseDTL = new PurchaseDTL
                            //{
                            //    FK_ProductID = frm.selectedProductID,
                            //    ProductName = frm.selectedProductName,
                            //    ProductCode = frm.selectedProductCode,
                            //    FK_UnitID = frm.SelectedUnitID,
                            //    FK_BatchID = frm.SelectedBatchID,
                            //    FK_RateID = frm.SelectedMultiRateID,
                            //};
                            //aniHelper.FillProductDetailsFromID(appProdRate.FK_ProductID ?? 0, purchaseDTL, db, ENMVMTTransactionType.Purchase, 0);
                                List<ProductRates> _prates=aniHelper.SelectRateFromProduct(appProdRate.FK_ProductID, appProdRate.FK_BatchID,appProdRate.FK_RateID, appProdRate.FK_UnitID);
                           if (_prates.Count > 0)
                           {
                                ProductRates _prate = _prates.FirstOrDefault();
                               appProdRate.NewPurchaseRate = appProdRate.PurchaseRate = _prate.PurchaseRate;
                               appProdRate.NewSalesRate = appProdRate.SalesRate = _prate.SalesRate;
                               appProdRate.NewMRPRate = appProdRate.MRPRate = _prate.MRPRate;
                               appProdRate.NewMinimumSalesRate = appProdRate.MinimumSalesRate = _prate.MinimumSalesRate;
                           }
                               LoadGridCombosRowWise(dgMain.CurrentRow, frm.selectedProductID);
                               dgMain.CurrentRow.Cells[Col_Batch.Name].Value =0;
                               dgMain.EndEdit();
                           
                        }
                        dgMain.MoveForward();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
	    #endregion

        #region Form Events
        private void txtProductName_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
                ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    PopulateGrid();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbProductGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_onLoad)
                {
                    PopulateGrid();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkAllProducts_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Enabled = !chkAllProducts.Checked;
                CmbProductGroup.Enabled = !chkAllProducts.Checked;
                lblProductName.Enabled = !chkAllProducts.Checked;
                lblProductGroup.Enabled = !chkAllProducts.Checked;
                PopulateGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyDown(object sender, KeyEventArgs e)
        {

        }
        private void txtSPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSPerc.isValueChanged)
                {
                    CalculateNewSalesRate(null, txtSPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti1Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti1Perc.isValueChanged)
                {
                    CalculateNewSalesRate(1, txtSMulti1Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti2Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti2Perc.isValueChanged)
                {
                    CalculateNewSalesRate(2, txtSMulti2Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti3Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti3Perc.isValueChanged)
                {
                    CalculateNewSalesRate(3, txtSMulti3Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti4Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti4Perc.isValueChanged)
                {
                    CalculateNewSalesRate(4, txtSMulti4Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti5Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti5Perc.isValueChanged)
                {
                    CalculateNewSalesRate(5, txtSMulti5Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMinPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMinPerc.isValueChanged)
                {
                    CalculateNewMinSalesRate(null, txtSMinPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti1MinPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti1MinPerc.isValueChanged)
                {
                    CalculateNewMinSalesRate(1, txtSMulti1MinPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti2MinPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti2MinPerc.isValueChanged)
                {
                    CalculateNewMinSalesRate(2, txtSMulti2MinPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti3MinPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti3MinPerc.isValueChanged)
                {
                    CalculateNewMinSalesRate(3, txtSMulti3MinPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti4MinPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti4MinPerc.isValueChanged)
                {
                    CalculateNewMinSalesRate(4, txtSMulti4MinPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti5MinPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti5MinPerc.isValueChanged)
                {
                    CalculateNewMinSalesRate(5, txtSMulti5MinPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMrpPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMrpPerc.isValueChanged)
                {
                    CalculateNewMRPRate(null, txtSMrpPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti1MrpPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti1MrpPerc.isValueChanged)
                {
                    CalculateNewMRPRate(1, txtSMulti1MrpPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti2MrpPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti2MrpPerc.isValueChanged)
                {
                    CalculateNewMRPRate(2, txtSMulti2MrpPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti3MrpPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti3MrpPerc.isValueChanged)
                {
                    CalculateNewMRPRate(3, txtSMulti3MrpPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti4MrpPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti4MrpPerc.isValueChanged)
                {
                    CalculateNewMRPRate(4, txtSMulti4MrpPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSMulti5MrpPerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtSMulti5MrpPerc.isValueChanged)
                {
                    CalculateNewMRPRate(5, txtSMulti5MrpPerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurRatePerc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtPurRatePerc.isValueChanged)
                {
                    CalculateNewPurchaseRate(null, txtPurRatePerc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurMultiRate1Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtPurMultiRate1Perc.isValueChanged)
                {
                    CalculateNewPurchaseRate(1, txtPurMultiRate1Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurMultiRate2Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtPurMultiRate2Perc.isValueChanged)
                {
                    CalculateNewPurchaseRate(2, txtPurMultiRate2Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurMultiRate3Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtPurMultiRate3Perc.isValueChanged)
                {
                    CalculateNewPurchaseRate(3, txtPurMultiRate3Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurMultiRate4Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtPurMultiRate4Perc.isValueChanged)
                {
                    CalculateNewPurchaseRate(4, txtPurMultiRate4Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurMultiRate5Perc_Validated(object sender, EventArgs e)
        {
            try
            {
                if (txtPurMultiRate5Perc.isValueChanged)
                {
                    CalculateNewPurchaseRate(5, txtPurMultiRate5Perc.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Grid Events
        private void dgMain_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgMain.CurrentCell is DataGridViewComboBoxCell)
            {
                if (dgMain.CurrentCell.OwningColumn.Name == Col_UserType1.Name || dgMain.CurrentCell.OwningColumn.Name == Col_UserType2.Name
                   || dgMain.CurrentCell.OwningColumn.Name == Col_UserType3.Name || dgMain.CurrentCell.OwningColumn.Name == Col_UserType4.Name)
                {
                    if (GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_UserType
                        )
                    {
                        DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgMain.CurrentCell;
                        if (cb.Value != null)
                        {
                            
                        }
                    }

                }
                else
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgMain.CurrentCell;
                    if (cb.Value != null)
                    {
                        ApplyProductRate appProdRate = (ApplyProductRate)dgMain.CurrentRow.DataBoundItem;
                        if (appProdRate != null)
                        {
                            int? _ProductID = appProdRate.FK_ProductID;
                            int? _BatchID = appProdRate.FK_BatchID == 0 ? null : appProdRate.FK_BatchID;
                            int? _UnitID = appProdRate.FK_UnitID == 0 ? null : appProdRate.FK_UnitID;
                            int? _RateID = appProdRate.FK_RateID == 0 ? null : appProdRate.FK_RateID;

                            List<ProductRates> _prates = aniHelper.SelectRateFromProduct(_ProductID, _BatchID, _RateID, _UnitID);
                            if (_prates.Count > 0)
                            {
                                ProductRates _prate = _prates.FirstOrDefault();
                                appProdRate.NewPurchaseRate = _prate.PurchaseRate;
                                appProdRate.NewSalesRate = _prate.SalesRate;
                                appProdRate.NewMRPRate = _prate.MRPRate;
                                appProdRate.NewMinimumSalesRate = _prate.MinimumSalesRate;
                            }
                            dgMain.CurrentRow.Cells[Col_Batch.Name].Value = 0;
                            dgMain.EndEdit();

                        }
                        dgMain.MoveForward();
                    }
                }
            }
        }
        #endregion

        #region Framework Events
        private void ApplyRates_atInitialise()
        {
            try
            {
                PopulateUserTypeCaption();
                PopulateProuctGroup();
                LoadSettings();
                ApplyGridStyle();
                _onLoad = false;
                PopulateGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ApplyRates_atValidate(object source)
        {
            try
            {

                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
                //Check for duplicate entries (Only new records need to check,frozen columns of older records cannot edit.)
                ApplyProductRate applyRate;
                foreach (DataGridViewRow dr in dgMain.Rows)
                {
                    dr.ErrorText = "";
                    applyRate = (ApplyProductRate)dr.DataBoundItem;
                    if (applyRate != null)
                    {
                        if (IsNewRecord(applyRate))
                        {
                            if (db.ProductRates.Where(x =>
                                x.FK_ProductID == applyRate.FK_ProductID &&
                                (x.FK_BatchID == null && applyRate.FK_BatchID == null || x.FK_BatchID == applyRate.FK_BatchID) &&
                                (x.FK_RateID == null && applyRate.FK_RateID == null || x.FK_RateID == applyRate.FK_RateID) &&
                                (x.FK_UnitID == null && applyRate.FK_UnitID == null || x.FK_UnitID == applyRate.FK_UnitID) &&
                                (x.UserType1 == null && applyRate.UserType1 == null || x.UserType1 == applyRate.UserType1) &&
                                (x.UserType2 == null && applyRate.UserType2 == null || x.UserType2 == applyRate.UserType2) &&
                                (x.UserType3 == null && applyRate.UserType3 == null || x.UserType3 == applyRate.UserType3) &&
                                (x.UserType4 == null && applyRate.UserType4 == null || x.UserType4 == applyRate.UserType4)
                                ).Count() > 0)
                            {
                                dr.ErrorText = MessageKeys.MsgRateIsAlreadySetForThisConfiguration;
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
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool ApplyRates_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                foreach (ApplyProductRate applyProductRate in entApplyProductRates)
                {
                    ProductRates productRate;
                    //if (!IsNewRecord(applyProductRate))
                    //{
                    //    productRate = entProductRates.Where(x => x.id == applyProductRate.id).SingleOrDefault();
                    //    if (productRate != null)
                    //    {
                    //        SetProductRateObjectFromApplyProductRate(applyProductRate, productRate);
                    //        db.ObjectStateManager.ChangeObjectState(productRate, EntityState.Modified);
                    //    }
                    //}
                    //else
                    {
                        int? _ProductID = applyProductRate.FK_ProductID;
                        int? _BatchID = applyProductRate.FK_BatchID == 0 ? null : applyProductRate.FK_BatchID;
                        int? _UnitID = applyProductRate.FK_UnitID == 0 ? null : applyProductRate.FK_UnitID;
                        int? _RateID = applyProductRate.FK_RateID == 0 ? null : applyProductRate.FK_RateID;

                        productRate = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.isDefault == true
                                     && ((x.FK_BatchID == _BatchID) || (x.FK_BatchID == null && _BatchID == null))
                                     && ((x.FK_UnitID == _UnitID) || (x.FK_UnitID == null && _UnitID == null))
                                     && ((x.FK_RateID == _RateID) || (x.FK_RateID == null && _RateID == null))).SingleOrDefault();
                        if (productRate != null)
                        {
                            SetProductRateObjectFromApplyProductRate(applyProductRate, productRate);
                            db.ObjectStateManager.ChangeObjectState(productRate, EntityState.Modified);
                        }
                        else
                        {
                            productRate = new ProductRates();
                            SetProductRateObjectFromApplyProductRate(applyProductRate, productRate);
                            db.ProductRates.AddObject(productRate);
                        }
                    }
                    ProductUnit productUnit = db.ProductUnits.FirstOrDefault(x => x.id == applyProductRate.FK_UnitID);
                    if (productUnit != null && productUnit.isBaseUnit == 1)
                    {
                        ProductRates defaultRate = productRate = db.ProductRates.Where(x => x.FK_ProductID == applyProductRate.FK_ProductID && x.isDefault == true
                                     && x.FK_BatchID == null
                                     && x.FK_UnitID == null
                                     && x.FK_RateID == null).SingleOrDefault();
                        if(defaultRate != null)
                        {
                            productRate.PurchaseRate = applyProductRate.NewPurchaseRate.ToDecimal();
                            productRate.SalesRate = applyProductRate.NewSalesRate.ToDecimal();
                            productRate.MRPRate = productRate.MRPRate < productRate.SalesRate ? productRate.SalesRate : productRate.MRPRate;
                            productRate.MinimumSalesRate = applyProductRate.NewMinimumSalesRate.ToDecimal();
                            db.ObjectStateManager.ChangeObjectState(defaultRate, EntityState.Modified);
                        }
                    }
                    
                }
                db.SaveChanges();

                GlobalFunctions.UpdatePLU(out string sMessage);

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
	    #endregion
    }
}