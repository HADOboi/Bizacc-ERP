using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ProductionORM;
using atACC.CommonExtensions;
using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
namespace atACC.Production.SubForms
{
    public partial class ItemSearchView : FormBase
    {
        #region Private Variables
        List<ProductSearchClass> entCurrent;
        atACCContextEntities2 db;
        ENMVMTTransactionType _transTypeforBarchSelection;
        ENMVMTTransactionType _transType;
		List<Product> _products;
        DataTable dtSearchResult;
        int iDefaultMultiRateID = 0;
        SqlHelper2 sqlHelper;
        int _iDepoID;
        string NumberFormat;
        string QtyFormat;
        #endregion
        #region public Properties
        public int selectedProductID;
        public int SelectedProductRateID;
		public string selectedProductName;
		public string selectedProductCode;
        public int SelectedBatchID;
        public int SelectedUnitID;
        public int SelectedMultiRateID;
        string sFormatString = "";
        #endregion
        #region private Methods
        private void SaveSettings()
        {
            Properties.Settings.Default.SRCH_CODE = hdrCode.Width;
            Properties.Settings.Default.SRCH_NAME = hdrName.Width;
            if (hdrPrate.Width != 0)
            {
                Properties.Settings.Default.SRCH_PRATE = hdrPrate.Width == 0 ? 2 : hdrPrate.Width;
            }
            Properties.Settings.Default.SRCH_SRATE = hdrSrate.Width;
            if (hdrDescription.Width != 0)
            {
                Properties.Settings.Default.SRCH_DESC = hdrDescription.Width;
            }
            if (hdrPriceCode.Width != 0)
            {
                Properties.Settings.Default.SRCH_PRICECODE = hdrPriceCode.Width;
            }
            Properties.Settings.Default.SRCH_INTERBARCODE = hdrInterBarcode.Width;
            Properties.Settings.Default.SRCH_STOCK = hdrStock.Width;
            if (hdrUserField1.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD1 = hdrUserField1.Width; }
            if (hdrUserField2.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD2 = hdrUserField2.Width; }
            if (hdrUserField3.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD3 = hdrUserField3.Width; }
            if (hdrUserField4.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD4 = hdrUserField4.Width; }
            if (hdrUserField5.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD5 = hdrUserField5.Width; }
            if (hdrUserField6.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD6 = hdrUserField6.Width; }
            if (hdrUserField7.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD7 = hdrUserField7.Width; }
            if (hdrUserField8.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD8 = hdrUserField8.Width; }
            if (hdrUserField9.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD9 = hdrUserField9.Width; }
            if (hdrUserField10.Width != 0) { Properties.Settings.Default.SRCH_USERFIELD10 = hdrUserField10.Width; }
            if (hdrwaccost.Width != 0) { Properties.Settings.Default.SRCH_WACCOST = hdrwaccost.Width; }
            Properties.Settings.Default.Save();
        }
        #endregion
        #region Constructor
        public ItemSearchView(string CurrentProduct, ENMVMTTransactionType transTypeforBatchSelection,ENMVMTTransactionType transType, List<Product> products = null,int iDepoID=0,int _iDefaultMultiRateID=0)
        {
            InitializeComponent();
            iDefaultMultiRateID = _iDefaultMultiRateID;
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            QtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
                //GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            grppurchase.Visible = GlobalFunctions.blnAdditionalUnitAndRateInProductSearch;
            grpsales.Visible = GlobalFunctions.blnAdditionalUnitAndRateInProductSearch;
            grppurchase.Visible = GlobalFunctions.blnShowPurchaseRateWhileSelling  && GlobalFunctions.blnAdditionalUnitAndRateInProductSearch && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
            lblLastPurchaseRate.Visible = GlobalFunctions.blnShowPurchaseRateWhileSelling && GlobalFunctions.blnAdditionalUnitAndRateInProductSearch && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
            lbllastpratecap.Visible = GlobalFunctions.blnShowPurchaseRateWhileSelling && GlobalFunctions.blnAdditionalUnitAndRateInProductSearch && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
            lblLastSalesRate.Visible = lblLastSalesRateCap.Visible = btnSeperator0.Visible = GlobalFunctions.blnAdditionalUnitAndRateInProductSearch;
            if (!GlobalFunctions.blnAdditionalUnitAndRateInProductSearch)
            {
                lstItemSearch.Width = lstItemSearch.Width + grppurchase.Width;
            }

            db = atContext2.CreateContext();
            _transTypeforBarchSelection = transTypeforBatchSelection;
            _transType = transType;
			_products = products;
            _iDepoID = iDepoID;
            if (CurrentProduct != "\b")
            {
                txtItem.Text = CurrentProduct;
            }
            sFormatString=  GlobalFunctions.getFormatString(GlobalFunctions.CompanyNoofDecimals);
            SelectEnd();
            hdrSrate.Width = Properties.Settings.Default.SRCH_SRATE;
            hdrCode.Width = Properties.Settings.Default.SRCH_CODE;
            hdrName.Width = Properties.Settings.Default.SRCH_NAME;
            hdrStock.Width = Properties.Settings.Default.SRCH_STOCK;
            if (_transType == ENMVMTTransactionType.Sales)
            {
                if (GlobalFunctions.blnShowPurchaseRateWhileSelling && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling)
                {
                    hdrPrate.Width = Properties.Settings.Default.SRCH_PRATE;
                }
                else
                {
                    hdrPrate.Width = 0;
                }
            }
            if (!GlobalFunctions.blnDescriptionInItemSearch)
            {
                hdrDescription.Width = 0;
            }
            else
            {
                hdrDescription.Width = Properties.Settings.Default.SRCH_DESC;
            }
            if (!GlobalFunctions.blnPriceCodeInItemSearch)
            {
                hdrPriceCode.Width = 0;
            }
            else
            {
                hdrPriceCode.Width = Properties.Settings.Default.SRCH_PRICECODE;
            }
            hdrUserField1.Width=GlobalFunctions.blnUserField1InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD1 : 0;
            hdrUserField2.Width = GlobalFunctions.blnUserField2InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD2 : 0;
            hdrUserField3.Width = GlobalFunctions.blnUserField3InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD3 : 0;
            hdrUserField4.Width = GlobalFunctions.blnUserField4InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD4 : 0;
            hdrUserField5.Width = GlobalFunctions.blnUserField5InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD5 : 0;
            hdrUserField6.Width = GlobalFunctions.blnUserField6InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD6 : 0;
            hdrUserField7.Width = GlobalFunctions.blnUserField7InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD7 : 0;
            hdrUserField8.Width = GlobalFunctions.blnUserField8InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD8 : 0;
            hdrUserField9.Width = GlobalFunctions.blnUserField9InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD9 : 0;
            hdrUserField10.Width = GlobalFunctions.blnUserField10InItemSearch == true ? Properties.Settings.Default.SRCH_USERFIELD10 : 0;
            if (GlobalFunctions.blnEnableWac && GlobalFunctions.blnWacInItemSearch)
            {
                hdrwaccost.Width = Properties.Settings.Default.SRCH_WACCOST;
            }
            else
            {
                hdrwaccost.Width = 0;
            }
            
            if (GlobalFunctions.blnProductImageInItemSearch)
            {
                this.Height = 500;
                lstItemSearch.Height = 420;
                lblProductName.Visible = true;
                picProduct.Visible = true;
            }
            else
            {
                this.Height = 500;
                //lstItemSearch.Height = 500;
                lblProductName.Visible = false;
                picProduct.Visible = false;
            }
            if (CurrentProduct == "")
            {
                SearchListView();
            }
            ShowStockLimit();
            ShowSalesPurchaseDetails();
        }
        #endregion
        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length ;
            
            
        }
        private void SearchListView()
        {
            dtSearchResult = new DataTable();
            sqlHelper = new SqlHelper2();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text.Replace("'","")));
            SqlParameter paramDescr = new SqlParameter("DescriptionSearch", SqlDbType.Bit);
            SqlParameter paramPriceCode = new SqlParameter("PriceCodeInItemSearch", SqlDbType.Bit);
            SqlParameter paramDepoID = new SqlParameter("DepoID", SqlDbType.Int);
            SqlParameter paramLoginBranchID = new SqlParameter("LocationID", SqlDbType.Int);
            if(GlobalFunctions.blnDescriptionBasedSearching)
            {
                paramDescr.Value = 1;
            }
            else
            {
                paramDescr.Value = 0;
            }
            if (GlobalFunctions.blnPriceCodeInItemSearch)
            {
                paramPriceCode.Value = 1;
            }
            else
            {
                paramPriceCode.Value = 0;
            }
            paramDepoID.Value = _iDepoID;
            //if (GlobalFunctions.blnDepoWiseStockLevel)
            //{
                
            //}
            //else
            //{
            //    paramDepoID.Value = 0;
            //}
            if (GlobalFunctions.blnFilterBranchInMasters)
            {
                paramLoginBranchID.Value = GlobalFunctions.LoginLocationID;
            }
            else
            {
                paramLoginBranchID.Value = 0;
            }

            sqlHelper.SqlParameters.Add(paramDescr);
            sqlHelper.SqlParameters.Add(paramPriceCode);
            sqlHelper.SqlParameters.Add(paramDepoID);
            sqlHelper.SqlParameters.Add(paramLoginBranchID);
            sqlHelper.SPName = "Sp_SearchProduct";
            dtSearchResult= sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new ProductSearchClass 
                {
                    Id=x["id"].ToString().ToInt32(),
                    Code = x["code"].ToString(),
                    Name = x["name"].ToString(),
                    Stock = x["Stock"].ToString().ToDecimal().ToString(QtyFormat),
                    PurchaseRate = x["PurchaseRate"].ToString().ToDecimal().ToString(NumberFormat),
                    SalesRate = x["SalesRate"].ToString().ToDecimal().ToString(NumberFormat),
                    Description = x["Description"].ToString(),
                    PriceCode=x["PriceCode"].ToString(),
                    InterBarcode = x["InterBarcode"].ToString(),
                    UserField1 = x["UserField1"].ToString(),
                    UserField2 = x["UserField2"].ToString(),
                    UserField3 = x["UserField3"].ToString(),
                    UserField4 = x["UserField4"].ToString(),
                    UserField5 = x["UserField5"].ToString(),
                    UserField6 = x["UserField6"].ToString(),
                    UserField7 = x["UserField7"].ToString(),
                    UserField8 = x["UserField8"].ToString(),
                    UserField9 = x["UserField9"].ToString(),
                    UserField10 = x["UserField10"].ToString(),
                    WacCost = x["WacCost"].ToString().ToDecimal().ToString(NumberFormat)
                }).ToList();
            hdrUserField1.Text = GlobalFunctions.UserField1Caption;
            hdrUserField2.Text = GlobalFunctions.UserField2Caption;
            hdrUserField3.Text = GlobalFunctions.UserField3Caption;
            hdrUserField4.Text = GlobalFunctions.UserField4Caption;
            hdrUserField5.Text = GlobalFunctions.UserField5Caption;
            hdrUserField6.Text = GlobalFunctions.UserField6Caption;
            hdrUserField7.Text = GlobalFunctions.UserField7Caption;
            hdrUserField8.Text = GlobalFunctions.UserField8Caption;
            hdrUserField9.Text = GlobalFunctions.UserField9Caption;
            hdrUserField10.Text = GlobalFunctions.UserField10Caption;
            BindListView();
        }      
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (ProductSearchClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if(lstItemSearch.Items.Count>0)
            lstItemSearch.Items[0].Selected = true;

        }
        private void ShowSalesPurchaseDetails()
        {
            if (!GlobalFunctions.blnAdditionalUnitAndRateInProductSearch) { return; }
            if (lstItemSearch.Items.Count <= 0) { return; }
            int iSelectedItem;
            if (lstItemSearch.SelectedItems.Count <= 0)
            {
                iSelectedItem = lstItemSearch.Items[0].Text.ToInt32();
            }
            else
            {
                iSelectedItem = lstItemSearch.SelectedItems[0].Text.ToInt32();
            }

            string  sql = @"select p.id,isnull(pu.Name,'') as Unit,isnull(pr.PurchaseRate,0) as PurchaseRate
                ,isnull(pr.SalesRate,0) as SalesRate
                ,isnull(pu.CF,1) as CF,isnull(pu.RevCF,1) AS RevCF from TB_ADM_Product p
                left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id
                left join TB_ADM_ProductRates pr on pr.FK_ProductID=p.id and pr.FK_UnitID=pu.id and pr.FK_BatchID is null
                and pr.FK_RateID is null and pr.isDefault=1 
                where p.id=" + iSelectedItem + @"  order by pu.id asc ";
            DataTable dtUnitRates = new DataTable();
            dtUnitRates = sqlHelper.FillData(sql);
            List<UnitRateClass> UnitPurchaseRates = dtUnitRates.AsEnumerable()
                .Select(x =>
                new UnitRateClass
                {
                    Unit=x["Unit"].ToString(),
                    Rate = x["PurchaseRate"].ToString().ToDecimal().ToString(NumberFormat)
                }
                ).ToList();
            List<UnitRateClass> UnitSalesRates = dtUnitRates.AsEnumerable()
                .Select(x =>
                new UnitRateClass
                {
                    Unit = x["Unit"].ToString(),
                    Rate = x["SalesRate"].ToString().ToDecimal().ToString(NumberFormat)
                }
                ).ToList();
            PurchaseView(UnitPurchaseRates);
            SalesView(UnitSalesRates);
            fillLastRates(iSelectedItem);
        }
        private void fillLastRates(int iproductid)
        {
            ANIHelper2 _anihelper = new ANIHelper2();
            atACCContextEntities2 db = atContext2.CreateContext();
            int? iBaseUnitID =db.ProductUnits.Where(x => x.FK_ProductID == iproductid && x.isBaseUnit == 1).Select(x => x.id).SingleOrDefault();
            lblLastPurchaseRate.Text = _anihelper
                .GetLastPurchaseRate(db, iproductid, null, null, iBaseUnitID, "", "", "", "")
                .ToString(NumberFormat);
            lblLastSalesRate.Text = _anihelper
                .GetLastSalesRate(db, iproductid, null, null, iBaseUnitID, "", "", "", "")
                .ToString(NumberFormat);

        }
        private void PurchaseView(List<UnitRateClass> entCurrent)
        {
            lstpurchase.View = View.Details;
            lstpurchase.Items.Clear();
            foreach (UnitRateClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArraySub(p));
                lstpurchase.Items.Add(listViewItem);
            }
            lstpurchase.FullRowSelect = true;
        }
        private void SalesView(List<UnitRateClass> entCurrent)
        {
            lstsalesrates.View = View.Details;
            lstsalesrates.Items.Clear();
            foreach (UnitRateClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArraySub(p));
                lstsalesrates.Items.Add(listViewItem);
            }
            lstsalesrates.FullRowSelect = true;
        }
        private string[] ToStringArraySub(UnitRateClass prd)
        {
            string[] sColumns = new string[] { "Unit", "Rate"};
            return prd.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(prd, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
        private string[] ToStringArray(ProductSearchClass prd)
        {
            string[] sColumns = new string[] { "Id", "Code", "Name", "Stock", "PurchaseRate", "SalesRate", "Description", "PriceCode", "InterBarcode", "UserField1", "UserField2", "UserField3", "UserField4", "UserField5", "UserField6", "UserField7", "UserField8", "UserField9", "UserField10", "WacCost" };
            return prd.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(prd, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
        private void ShowProductImage()
        {
            try
            {
                if (lstItemSearch.SelectedItems.Count <= 0) { return; }
                int iSelectedItem = lstItemSearch.SelectedItems[0].Text.ToInt32();
                Product _product = db.Products.Where(x => x.id == iSelectedItem).FirstOrDefault();
                if (_product != null)
                {
                    lblProductName.Text = _product.Name;
                }
                
                ProductVRL _pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == iSelectedItem).FirstOrDefault();
                if (_pvrl != null && _pvrl.ProductImage != null)
                {
                    picProduct.BackgroundImage = ANIHelper2.byteArrayToImage(_pvrl.ProductImage);
                }
                else
                {
                    picProduct.BackgroundImage = null;
                }
            }
            catch { }
        }
        private void ShowStockLimit()
        {
            if (lstItemSearch.Items.Count <= 0) { return; }
            int iSelectedItem;decimal dcmStock;
            if (lstItemSearch.SelectedItems.Count <= 0)
            {
                iSelectedItem = lstItemSearch.Items[0].Text.ToInt32();
                dcmStock = lstItemSearch.Items[0].SubItems[3].Text.ToDecimal();
            }
            else
            {
                iSelectedItem = lstItemSearch.SelectedItems[0].Text.ToInt32();
                dcmStock = lstItemSearch.SelectedItems[0].SubItems[3].Text.ToDecimal();
            }
            
             Product _product = db.Products.Where(x => x.id == iSelectedItem).FirstOrDefault();
             if (_product != null)
             {
                 if (GlobalFunctions.blnDepoWiseStockLevel)
                 {
                     DepotStockLevel _depoStockLevel = db.DepotStockLevels.Where(x => x.FK_ProductID == _product.id &&
                         x.FK_DepotID == _iDepoID).FirstOrDefault();
                     if (_depoStockLevel != null)
                     {
                         RefreshLimit(dcmStock, (decimal)_depoStockLevel.MinimumLimit, (decimal)_depoStockLevel.ReorderLimit, (decimal)_depoStockLevel.MaximumLimit);
                     }
                     else
                     {
                         var _vrl = db.ProductVRLs.Where(x => x.id == iSelectedItem)
                             .Select(x => new
                             {
                                 x.MinLimit,
                                 x.ReorderLimit,
                                 x.MaxLimit
                             })
                            .FirstOrDefault();
                         if (_vrl != null)
                         {
                             RefreshLimit(dcmStock, _vrl.MinLimit.ToDecimal(), _vrl.ReorderLimit.ToDecimal(), _vrl.MaxLimit.ToDecimal());
                         }
                     }
                 }
                 else
                 {
                     var _vrl = db.ProductVRLs.Where(x => x.id == iSelectedItem)
                         .Select(x => new
                         {
                             x.MinLimit,
                             x.ReorderLimit,
                             x.MaxLimit
                         })
                        .FirstOrDefault();
                     if (_vrl != null)
                     {
                         RefreshLimit(dcmStock, _vrl.MinLimit.ToDecimal(), _vrl.ReorderLimit.ToDecimal(), _vrl.MaxLimit.ToDecimal());
                     }
                 }
             }
        }
        private void RefreshLimit(decimal dcmStock,decimal dcmMinLimit, decimal dcmReOrderLimit, decimal dcmMaxLimit)
        {
            if (dcmStock < dcmMinLimit)
            {
                lblStockLimit.Text = "Minimum Limit";
                lblStockLimit.BackColor = Color.Red;
                lblStockLimit.ForeColor = Color.White;
            }
            else if (dcmStock < dcmReOrderLimit)
            {
                lblStockLimit.Text = "Reorder Limit";
                lblStockLimit.BackColor = Color.Navy;
                lblStockLimit.ForeColor = Color.White;
            }
            else if (dcmStock > dcmMaxLimit)
            {
                lblStockLimit.Text = "Maximum Limit";
                lblStockLimit.BackColor = Color.SeaGreen;
                lblStockLimit.ForeColor = Color.White;
            }
        }
        #endregion
        #region private events
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
            if (GlobalFunctions.blnProductImageInItemSearch)
            {
                ShowProductImage();

            }
            ShowStockLimit();
            ShowSalesPurchaseDetails();


        }
        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0) 
            {
                if (e.KeyCode == Keys.Return)
                {
                    if ((_transType == ENMVMTTransactionType.Purchase && GlobalFunctions.blnCreateNewProductFromPurchases)
                       || (_transType == ENMVMTTransactionType.Sales && GlobalFunctions.blnCreateNewProductFromSales)
                       )
                    {

                        selectedProductID = 0;
                        selectedProductCode = "";
                        selectedProductName = txtItem.Text;
                        this.DialogResult = DialogResult.OK;
                        e.Handled = true;

                    }
                }
                return; 
            }
            if (lstItemSearch.SelectedItems.Count <= 0) { return; }
            switch (e.KeyCode)
            {
                case Keys.Down:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index < lstItemSearch.Items.Count - 1)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index + 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    if (GlobalFunctions.blnProductImageInItemSearch)
                    {
                        ShowProductImage();
                    }
                    ShowStockLimit();
                    ShowSalesPurchaseDetails();
                    break;
                case Keys.Up:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index > 0)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index - 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    if (GlobalFunctions.blnProductImageInItemSearch)
                    {
                        ShowProductImage();
                    }
                    ShowStockLimit();
                    ShowSalesPurchaseDetails();
                    break;
                case Keys.Return:
                   selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
				   selectedProductCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
				   selectedProductName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                   if (_transTypeforBarchSelection == ENMVMTTransactionType.Sales && GlobalFunctions.blnBatchSelection)
                   {
                       SelectedProductRateID = 0;
                       List<ProductRates> entProductRates = db.ProductRates.Where(x => x.FK_ProductID == selectedProductID && x.Balance > 0).ToList();
                       if (entProductRates.Count > 0)
                       {
                           if (entProductRates.Count == 1)
                           {
                               SelectedProductRateID = entProductRates.SingleOrDefault().id;
                           }
                           else
                           {
                               SelectBatchView frm = new SelectBatchView(selectedProductID, entProductRates, this);
                               if (frm.ShowDialog() == DialogResult.OK)
                               {
                                   SelectedProductRateID = frm.selectedProductRateID;
                               }
                           }
                       }
                   }
                   else
                   {
                       if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                       {
                           if (GlobalFunctions.blnBatch)
                           {
                               if (!ANICommon.SelectBatch(selectedProductID, selectedProductName, _transTypeforBarchSelection, this))
                               {
                                   return;
                               }
                           }
                           else if (GlobalFunctions.blnUnit)
                           {
                               if (!ANICommon.SelectUnit(selectedProductID, selectedProductName, _transType, this, iDefaultMultiRateID))
                               {
                                   return;
                               }
                           }
                           else
                           {
                               if (!ANICommon.SelectMultiRate(selectedProductID, iDefaultMultiRateID, selectedProductName, this))
                               {
                                   return;
                               }
                           }
                           SelectedBatchID = ANICommon.SelectedBatchID;
                           SelectedUnitID = ANICommon.SelectedUnitID;
                           SelectedMultiRateID = ANICommon.SelectedMultiRateID;
                       }
                   }
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;            
                    break;
            }
        }
        
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
			selectedProductCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
			selectedProductName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            if (_transTypeforBarchSelection == ENMVMTTransactionType.Sales && GlobalFunctions.blnBatchSelection)
            {
                SelectedProductRateID = 0;
                List<ProductRates> entProductRates = db.ProductRates.Where(x => x.FK_ProductID == selectedProductID && x.Balance > 0).ToList();
                if (entProductRates.Count > 0)
                {
                    if (entProductRates.Count == 1)
                    {
                        SelectedProductRateID = entProductRates.SingleOrDefault().id;
                    }
                    else
                    {
                        SelectBatchView frm = new SelectBatchView(selectedProductID, entProductRates, this);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            SelectedProductRateID = frm.selectedProductRateID;
                        }
                    }
                }
            }
            else
            {
                if ( GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                {
                    if (GlobalFunctions.blnBatch)
                    {
                        if (!ANICommon.SelectBatch(selectedProductID, selectedProductName, _transTypeforBarchSelection, this))
                        {
                            return;
                        }
                    }
                    else if (GlobalFunctions.blnUnit)
                    {
                        if (!ANICommon.SelectUnit(selectedProductID, selectedProductName, _transType, this, iDefaultMultiRateID))
                        {
                            return;
                        }
                    }
                    else
                    {
                        if (!ANICommon.SelectMultiRate(selectedProductID, iDefaultMultiRateID, selectedProductName, this))
                        {
                            return;
                        }
                    }
                    SelectedBatchID = ANICommon.SelectedBatchID;
                    SelectedUnitID = ANICommon.SelectedUnitID;
                    SelectedMultiRateID = ANICommon.SelectedMultiRateID;
                }
            }
            this.DialogResult = DialogResult.OK;
        }
        private void ItemSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        #endregion

        private void txtItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
            }
        }

        private void lstItemSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                txtItem_KeyDown(sender, e);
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

        private void lstItemSearch_MouseClick(object sender, MouseEventArgs e)
        {
            ShowSalesPurchaseDetails();
        }

        private void lstItemSearch_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item.Selected)
            {
                //lstItemSearch.BackColor = Color.DarkGray;
                //lstItemSearch.ForeColor = Color.White;
                int ListViewPosition = lstItemSearch.Location.Y;
                int itemposition = e.Item.Position.Y;
                btnSelectedItem.Location = new Point(btnSelectedItem.Location.X, itemposition + ListViewPosition);
            }
            else if (!e.Item.Selected)
            {
                //lstItemSearch.BackColor = Color.White;
                //lstItemSearch.ForeColor = Color.Black;
            }
        }

        private void ItemSearchView_FormClosing(object sender, FormClosingEventArgs e)
        {

            SaveSettings();

        }

        private void ItemSearchView_Load(object sender, EventArgs e)
        {

        }
    }
}
