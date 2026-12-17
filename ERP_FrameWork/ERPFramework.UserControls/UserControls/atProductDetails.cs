using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Entity;
using atACC.CommonMessages;
namespace atACCFramework.UserControls
{
    public partial class atProductDetails : UserControl
    {
        #region Private Variable
        atACCContextEntities db;
        Product product;
        ProductGroup productGroup;
        ProductVRL productVRL;
        List<ProductRates> prates;
        List<ProductUnit> productUnits;
        List<MultiRate> multirates;
        List<ProductBatch> productBatches;
        int _productid;
        int? _BatchID,_UnitID,_RateID, _PurchaseDtlID;
        string _usertype1,_usertype2, _usertype3,_usertype4,_NumberFormat, _QtyFormat;
        ToolTip tooltip;
        #endregion

        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        private void PopulateToolTip()
        {
            tooltip = new ToolTip();
            tooltip.SetToolTip(lblbaseunit, MessageKeys.MsgUnit + " " + MessageKeys.MsgName);
            tooltip.SetToolTip(lbladdunit1, MessageKeys.MsgUnit + " " + MessageKeys.MsgName);
            tooltip.SetToolTip(lbladdunit2, MessageKeys.MsgUnit + " " + MessageKeys.MsgName);
            tooltip.SetToolTip(lbladdunit3, MessageKeys.MsgUnit + " " + MessageKeys.MsgName);
            tooltip.SetToolTip(lbladdunit4, MessageKeys.MsgUnit + " " + MessageKeys.MsgName);

            tooltip.SetToolTip(lblbasecf, MessageKeys.MsgUnit + " " + MessageKeys.MsgCF);
            tooltip.SetToolTip(lblunitcf1, MessageKeys.MsgUnit + " " + MessageKeys.MsgCF);
            tooltip.SetToolTip(lblunitcf2, MessageKeys.MsgUnit + " " + MessageKeys.MsgCF);
            tooltip.SetToolTip(lblunitcf3, MessageKeys.MsgUnit + " " + MessageKeys.MsgCF);
            tooltip.SetToolTip(lblunitcf4, MessageKeys.MsgUnit + " " + MessageKeys.MsgCF);

            tooltip.SetToolTip(lblbaserevcf, MessageKeys.MsgUnit + " " + MessageKeys.MsgReverseCF);
            tooltip.SetToolTip(lblunitrevcf1, MessageKeys.MsgUnit + " " + MessageKeys.MsgReverseCF);
            tooltip.SetToolTip(lblunitrevcf2, MessageKeys.MsgUnit + " " + MessageKeys.MsgReverseCF);
            tooltip.SetToolTip(lblunitrevcf3, MessageKeys.MsgUnit + " " + MessageKeys.MsgReverseCF);
            tooltip.SetToolTip(lblunitrevcf4, MessageKeys.MsgUnit + " " + MessageKeys.MsgReverseCF);

            tooltip.SetToolTip(lblbaserate, MessageKeys.MsgUnit + " " + MessageKeys.MsgPurchaseRate);
            tooltip.SetToolTip(lblunitrate1 , MessageKeys.MsgUnit + " " + MessageKeys.MsgPurchaseRate);
            tooltip.SetToolTip(lblunitrate2, MessageKeys.MsgUnit + " " + MessageKeys.MsgPurchaseRate);
            tooltip.SetToolTip(lblunitrate3, MessageKeys.MsgUnit + " " + MessageKeys.MsgPurchaseRate);
            tooltip.SetToolTip(lblunitrate4, MessageKeys.MsgUnit + " " + MessageKeys.MsgPurchaseRate);

            tooltip.SetToolTip(lblBaseUnitSalesRate , MessageKeys.MsgUnit + " " + MessageKeys.MsgSalesRate);
            tooltip.SetToolTip(lblUnit1SalesRate , MessageKeys.MsgUnit + " " + MessageKeys.MsgSalesRate);
            tooltip.SetToolTip(lblUnit2SalesRate, MessageKeys.MsgUnit + " " + MessageKeys.MsgSalesRate);
            tooltip.SetToolTip(lblUnit3SalesRate, MessageKeys.MsgUnit + " " + MessageKeys.MsgSalesRate);
            tooltip.SetToolTip(lblUnit4SalesRate, MessageKeys.MsgUnit + " " + MessageKeys.MsgSalesRate);
        }
      
        #endregion

        public atProductDetails()
        {
            InitializeComponent();
            initFields();
            PopulateToolTip();
           
        }
        public atProductDetails(int productid,int? BatchID,int? UnitID,int? RateID,string usertype1,string usertype2,string usertype3,string usertype4,string NumberFormat)
        {
            db = atContext.CreateContext();
            lblMulRate1Cap.Text = db.MultiRates.Where(x => x.id == 1).Select(x => x.RateName).First().ToString2();
            lblMulRate2Cap.Text = db.MultiRates.Where(x => x.id == 2).Select(x => x.RateName).First().ToString2();
            lblMulRate3Cap.Text = db.MultiRates.Where(x => x.id == 3).Select(x => x.RateName).First().ToString2();
            lblMulRate4Cap.Text = db.MultiRates.Where(x => x.id == 4).Select(x => x.RateName).First().ToString2();
            initFields();
            _productid = productid;
            _BatchID = BatchID;
            _RateID = RateID;
            _UnitID = UnitID;
            _usertype1 = usertype1;
            _usertype2 = usertype2;
            _usertype3 = usertype3;
            _usertype4 = usertype4;
            _NumberFormat = NumberFormat;
            _QtyFormat = "N" + GlobalFunctions2.CompanyNoofDecimalsQty.ToString();
            db = atContext.CreateContext();
            
        }
        public void initFields()
        {
            lblcode.Text = "--";
            lblproductname.Text = "--";
            lbldescription.Text = "--";
            lblgroup.Text = "--";
            lblminimumlimit.Text = "--";
            lblmaxlimit.Text = "--";
            lblreorderlimit.Text = "--";
            lblpurchaserate.Text = "--";
            lblWAC.Text = "--";
            lblsalesrate.Text = "--";
            lblmrp.Text = "--";
            lblbaseunit.Text = "--";
            lbladdunit1.Text = "--";
            lbladdunit2.Text = "--";
            lbladdunit3.Text = "--";
            lbladdunit4.Text = "--";
            lblbasecf.Text = "--";
            lblunitcf1.Text = "--";
            lblunitcf2.Text = "--";
            lblunitcf3.Text = "--";
            lblunitcf4.Text = "--";
            lblbaserevcf.Text = "--";
            lblunitrevcf1.Text = "--";
            lblunitrevcf2.Text = "--";
            lblunitrevcf3.Text = "--";
            lblunitrevcf4.Text = "--";
            lblbaserate.Text = "--";
            lblunitrate1.Text = "--";
            lblunitrate2.Text = "--";
            lblunitrate3.Text = "--";
            lblunitrate4.Text = "--";
            lblBaseUnitSalesRate.Text = "--";
            lblUnit1SalesRate.Text = "--";
            lblUnit2SalesRate.Text = "--";
            lblUnit3SalesRate.Text = "--";
            lblUnit4SalesRate.Text = "--";
            lblmultirate1.Text = "--";
            lblmultirate2.Text = "--";
            lblmultirate3.Text = "--";
            lblmultirate4.Text = "--";
            lblmultirate5.Text = "--";
            lblminimumsalesrate.Text = "--";
            lbllastsalerate.Text = "--";
            lbllastpurchaserate.Text = "--";
            lblmanfdate.Text = "--";
            lblexpirydate.Text = "--";
            lblstock.Text = "--";
        }
        public void RefreshDetails(int productid, int? BatchID, int? UnitID, int? RateID, string usertype1, string usertype2, string usertype3, string usertype4, string NumberFormat,ENMVMTTransactionType _transType,int _idepoid=0, int puchaseDtlID = 0)
        {
            initFields();
            if (productid == 0) { return;}
            db = atContext.CreateContext();
            lblMulRate1Cap.Text = db.MultiRates.Where(x => x.id == 1).Select(x => x.RateName).First().ToString2();
            lblMulRate2Cap.Text = db.MultiRates.Where(x => x.id == 2).Select(x => x.RateName).First().ToString2();
            lblMulRate3Cap.Text = db.MultiRates.Where(x => x.id == 3).Select(x => x.RateName).First().ToString2();
            lblMulRate4Cap.Text = db.MultiRates.Where(x => x.id == 4).Select(x => x.RateName).First().ToString2();
            _productid = productid;
            _BatchID = BatchID;
            _RateID = RateID;
            _usertype1 = usertype1;
            _usertype2 = usertype2;
            _usertype3 = usertype3;
            _usertype4 = usertype4;
            _UnitID = UnitID;
            _NumberFormat = NumberFormat;
            _QtyFormat = "N" + GlobalFunctions2.CompanyNoofDecimalsQty.ToString();
            _PurchaseDtlID = puchaseDtlID;

            if ((_transType == ENMVMTTransactionType.Sales && !GlobalFunctions2.blnShowPurchaseRateWhileSelling) || (GlobalFunctions2.blnUsrHidePurchaseRateWhileSelling))
            {
                lblPrateCap.Visible = false;
                lblpurchaserate.Visible = false;
                lblWACCap.Visible = lblWAC.Visible = false;
                lblLastPRateCaption.Visible = lbllastpurchaserate.Visible = false;
            }
            else
            {
                lblPrateCap.Visible = true;
                lblpurchaserate.Visible = true;
                lblWACCap.Visible = lblWAC.Visible = true;
                lblLastPRateCaption.Visible = lbllastpurchaserate.Visible = true;
            }
            prates = new List<ProductRates>();
            product = new Product();
            productGroup = new ProductGroup();
            productVRL = new ProductVRL();
            productUnits = new List<ProductUnit>();
            multirates = new List<MultiRate>();
            product = db.Products.Where(x => x.id == _productid).Single();
            productGroup = db.ProductGroups.Where(x => x.id == product.FK_ProductGroupID).Single();
            productVRL = db.ProductVRLs.Where(x => x.FK_ProductID == _productid).SingleOrDefault();
            productUnits = db.ProductUnits.Where(x => x.FK_ProductID == _productid).ToList().OrderBy(x => x.id).Take(5).ToList();
            multirates = db.MultiRates.OrderBy(x => x.id).Take(4).ToList();
            productBatches = db.ProductBatches.Where(x => x.FK_ProductID == _productid).ToList();
            List<ProductRates> _prates = new List<ProductRates>();
            SqlHelper sqlHelper = new SqlHelper();
            decimal dcmCurrentBaseStock = 0;
            if (_idepoid != 0)
            {
                dcmCurrentBaseStock= db.Inventories.Where(x => x.FK_ProductID == _productid
                    && x.FK_DepoID==_idepoid
                    ).Sum(x => x.Stock).ToDecimal();
            }
            else
            {
                dcmCurrentBaseStock = db.Inventories.Where(x => x.FK_ProductID == _productid).Sum(x => x.Stock).ToDecimal();
            }
            if (UnitID != null)
            {
                ProductUnit pu = productUnits.Where(x => x.id == UnitID).SingleOrDefault();
                if (pu != null)
                {
                    if(pu.CF > 1)
                        dcmCurrentBaseStock = (dcmCurrentBaseStock / (pu.CF==null?1:pu.CF)).ToDecimal();
                    else
                        dcmCurrentBaseStock = (dcmCurrentBaseStock * (pu.RevCF == null ? 1 : pu.RevCF)).ToDecimal();
                    lblstock.Text = dcmCurrentBaseStock.ToString(_QtyFormat);
                }
            }
            else
            {
                lblstock.Text = dcmCurrentBaseStock.ToString(_QtyFormat);
            }

           fillProductBasicDetails(_NumberFormat,_idepoid);
            fillDefaultRates(_NumberFormat, _productid);
            fillUnitRates(_BatchID, _RateID, _NumberFormat, _productid);
            fillMultiRates(_BatchID, _UnitID, _NumberFormat, _productid, _transType);
            fillBatchDetails(_BatchID, _NumberFormat);
			fillLastRates();
        }
		private void fillLastRates()
		{
            lbllastsalerate.Text = GlobalFunctions2
				.GetLastSalesRate(db, _productid, _BatchID, _RateID, _UnitID, _usertype1, _usertype2, _usertype3, _usertype4)
				.ToString(_NumberFormat);
            if (_PurchaseDtlID > 0)
            {
                lbllastpurchaserate.Text = GlobalFunctions2.GetPurchaseRateFromDTLID(_PurchaseDtlID.Value).ToString(_NumberFormat);
            }
            else
            {
                lbllastpurchaserate.Text = GlobalFunctions2
                    .GetLastPurchaseRate(db, _productid, _BatchID, _RateID, _UnitID, _usertype1, _usertype2, _usertype3, _usertype4)
                    .ToString(_NumberFormat);
            }
			
		}
        private void fillBatchDetails(int? BatchID, string _NumberFormat)
        {
            ProductBatch productBatch = productBatches.Where(x => x.id == BatchID).SingleOrDefault();
            if (productBatch != null)
            {
                if(productBatch.ExpiryDate!=null)
                lblexpirydate.Text = productBatch.ExpiryDate.ToString();
                if (productBatch.ManufDate != null)
                lblmanfdate.Text = productBatch.ManufDate.ToString();
            }
        }
        private void fillProductBasicDetails(string _NumberFormat,int idepoid)
        {
            lblcode.Text = product.Code;
            lblproductname.Text = product.Name;
            lbldescription.Text = product.Description;
            lblgroup.Text = productGroup.Name;
            if (GlobalFunctions2.blnDepoWiseStockLevel)
            {
                DepotStockLevel _depoStockLevel = db.DepotStockLevels.Where(x => x.FK_ProductID == product.id &&
                    x.FK_DepotID == idepoid).FirstOrDefault();
                if (_depoStockLevel != null)
                {
                    lblminimumlimit.Text = _depoStockLevel.MinimumLimit.ToDouble().ToString(_NumberFormat);
                    lblmaxlimit.Text = _depoStockLevel.MaximumLimit.ToDouble().ToString(_NumberFormat);
                    lblreorderlimit.Text = _depoStockLevel.ReorderLimit.ToDouble().ToString(_NumberFormat);
                }
                else
                {
                    if (productVRL != null)
                    {
                        lblminimumlimit.Text = productVRL.MinLimit.ToDouble().ToString(_NumberFormat);
                        lblmaxlimit.Text = productVRL.MaxLimit.ToDouble().ToString(_NumberFormat);
                        lblreorderlimit.Text = productVRL.ReorderLimit.ToDouble().ToString(_NumberFormat);
                    }
                }
            }
            else
            {
                if (productVRL != null)
                {
                    lblminimumlimit.Text = productVRL.MinLimit.ToDouble().ToString(_NumberFormat);
                    lblmaxlimit.Text = productVRL.MaxLimit.ToDouble().ToString(_NumberFormat);
                    lblreorderlimit.Text = productVRL.ReorderLimit.ToDouble().ToString(_NumberFormat);
                }
            }

        }
        private void fillDefaultRates(string _NumberFormat,int __productid)
        {
            ProductRates _prate = db.ProductRates.Where(x => x.FK_ProductID == _productid && x.isDefault == true).ToList()
                .Where(x=>
                 x.FK_BatchID == null && x.FK_RateID == null
                && x.FK_UnitID == null).FirstOrDefault();
            if (_prate != null)
            {
                lblpurchaserate.Text = _prate.PurchaseRate.RoundFormatted(_NumberFormat);
                lblWAC.Text = _prate.WACCost.RoundFormatted(_NumberFormat);
                lblsalesrate.Text = _prate.SalesRate.RoundFormatted(_NumberFormat);
                lblmrp.Text = _prate.MRPRate.RoundFormatted(_NumberFormat);
                lblminimumsalesrate.Text = _prate.MinimumSalesRate.RoundFormatted(_NumberFormat);
            }
        }
        private void fillUnitRates(int? _BatchID, int? _RateID, string _NumberFormat, int _productid)
        {
            ProductRates currentRate = new ProductRates();
            List<ProductRates> _prates = db.ProductRates.Where(x => x.isDefault == true && x.FK_ProductID == _productid).ToList();
            if (_prates.Count > 0 && productUnits.Count > 0)
            {
                int i = 1;

                ProductUnit pbaseUnit = productUnits.Where(x => x.isBaseUnit == 1).SingleOrDefault();
                    if (pbaseUnit!=null)
                    {
                            if (_prates.FilterByUnit(pbaseUnit.id).Count > 0)
                            {
                                currentRate = _prates.FilterByUnit(pbaseUnit.id).First();
                                lblbaserate.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                lblBaseUnitSalesRate.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                            }
                            lblbaseunit.Text = pbaseUnit.Name;
                            lblbasecf.Text = pbaseUnit.CF.ToString();
                            lblbaserevcf.Text = pbaseUnit.RevCF.ToString();
                    }
                    foreach (ProductUnit punit in productUnits.Where(x=>x.isBaseUnit!=1).ToList())
                    {
                        switch (i)
                        {
                            case 1:
                                lbladdunit1.Text = punit.Name;
                                lblunitcf1.Text = punit.CF.ToString();
                                lblunitrevcf1.Text = punit.RevCF.ToString();
                                if (_prates.FilterByUnit(punit.id).Count > 0)
                                {
                                    currentRate = _prates.FilterByUnit(punit.id).First();
                                    lblunitrate1.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                    lblUnit1SalesRate.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                break;
                            case 2:
                                lbladdunit2.Text = punit.Name;
                                lblunitcf2.Text = punit.CF.ToString();
                                lblunitrevcf2.Text = punit.RevCF.ToString();
                                if (_prates.FilterByUnit(punit.id).Count > 0)
                                {
                                    currentRate = _prates.FilterByUnit(punit.id).First();
                                    lblunitrate2.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                    lblUnit2SalesRate.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                break;
                            case 3:
                                lbladdunit3.Text = punit.Name;
                                lblunitcf3.Text = punit.CF.ToString();
                                lblunitrevcf3.Text = punit.RevCF.ToString();
                                if (_prates.FilterByUnit(punit.id).Count > 0)
                                {
                                    currentRate = _prates.FilterByUnit(punit.id).First();
                                    lblunitrate3.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                    lblUnit3SalesRate.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                break;
                            case 4:
                                lbladdunit4.Text = punit.Name;
                                lblunitcf4.Text = punit.CF.ToString();
                                lblunitrevcf4.Text = punit.RevCF.ToString();
                                if (_prates.FilterByUnit(punit.id).Count > 0)
                                {
                                    currentRate = _prates.FilterByUnit(punit.id).First();
                                    lblunitrate4.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                    lblUnit4SalesRate.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                break;
                        }
                        i++;
                  }
                
            }

        }
        private void fillMultiRates(int? _BatchID, int? _UnitID, string _NumberFormat, int _productid, ENMVMTTransactionType _transType)
        {
            List<ProductRates> _prates = new List<ProductRates>();
            _prates = db.ProductRates.Where(x => x.FK_ProductID == _productid
                && x.isDefault == true).ToList().Where(x => x.FK_RateID != null).ToList(); 
            ProductRates currentRate=new ProductRates();
            if (_prates.Count > 0)
            {
                int i = 1;
                foreach (MultiRate mrate in multirates)
                {
                    switch (i)
                    {
                        case 1:
                            if (_prates.FilterByMultiRate(mrate.id).Count > 0)
                            {
                                currentRate=_prates.FilterByMultiRate(mrate.id).First();
                                if (_transType == ENMVMTTransactionType.Sales)
                                {
                                    lblmultirate1.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                else 
                                {
                                    lblmultirate1.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                }
                            }
                            break;
                        case 2:
                            if (_prates.FilterByMultiRate(mrate.id).Count > 0)
                            {
                                currentRate = _prates.FilterByMultiRate(mrate.id).First();
                                if (_transType == ENMVMTTransactionType.Sales)
                                {
                                    lblmultirate2.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                else
                                {
                                    lblmultirate2.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                }
                            }
                            break;
                        case 3:
                            if (_prates.FilterByMultiRate(mrate.id).Count > 0)
                            {
                                currentRate = _prates.FilterByMultiRate(mrate.id).First();
                                if (_transType == ENMVMTTransactionType.Sales)
                                {
                                    lblmultirate3.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                else
                                {
                                    lblmultirate3.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                }
                            }
                            break;
                        case 4:
                            if (_prates.FilterByMultiRate(mrate.id).Count > 0)
                            {
                                currentRate = _prates.FilterByMultiRate(mrate.id).First();
                                if (_transType == ENMVMTTransactionType.Sales)
                                {
                                    lblmultirate4.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                else 
                                {
                                    lblmultirate4.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                }
                            }
                            break;
                        case 5:
                            if (_prates.FilterByMultiRate(mrate.id).Count > 0)
                            {
                                currentRate = _prates.FilterByMultiRate(mrate.id).First();
                                if (_transType == ENMVMTTransactionType.Sales)
                                {
                                    lblmultirate5.Text = currentRate.SalesRate.ToDouble().ToString(_NumberFormat);
                                }
                                else
                                {
                                    lblmultirate5.Text = currentRate.PurchaseRate.ToDouble().ToString(_NumberFormat);
                                }
                            }
                            break;
                    }
                    i++;
                }
            }
                
       }

        private void atProductDetails_Load(object sender, EventArgs e)
        {

        }

        private void atLabel56_Click(object sender, EventArgs e)
        {

        }
    }
}
