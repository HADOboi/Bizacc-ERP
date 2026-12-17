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
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using System.Data.Objects;
//using System.Data.Entity.Validation;
//using System.Data.Entity.Infrastructure;
using atACCFramework;
using atACC.Production.Classes;
//using atACC.ANI.Transactions.SubForms;
using atACC.ProductionORM;
//using atACC.ANI.Transactions;
using atACC.Production.SubForms;
using System.CodeDom;

namespace atACC.Production.Masters
{
    public partial class BillofMaterialsView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities2 db;
        CommonLibClasses objLib;
        ANIHelper2 aniHelper;
        atLocalSettings localSett;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        BillofMaterialHDR entBillofMaterialHDR;
        BillofMaterialHDR entOldBillofMaterialHDR;
        List<BillofMaterialProductDTL> entBillofMaterialProductDTLs;
        List<BillofMaterialProductDTL> entOldBillofMaterialProductDTLs;
        List<BillofMaterialComponentDTL> entBillofMaterialComponentDTLs;
        List<BillofMaterialComponentDTL> entOldBillofMaterialComponentDTLs;

        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        int iCurrencyID, iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseAccount;
        string NumberFormat;
        string sQtyFormat;
        string sKeyChar = "";
        private bool blnBlockGrid = false;
        Color columnIncactiveColor = Color.WhiteSmoke;
        bool blnExpression = false;
        #endregion

        #region Constructor
        public BillofMaterialsView() 
        {
            InitializeComponent();
            dgProductDetails.sGridID = "1DBB306D-7334-44B7-971E-0E836D68DD9B";
            dgComponentDetails.sGridID = "331AD518-6E5F-4BA3-A802-C88BE56225ED";
            db = atContext2.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper2();
            localSett = new atLocalSettings();
            iContextID = (int)EnContextID.PRD_BillofMaterialsView;
            bindBillofMaterialComponentDTL.AddingNew += new AddingNewEventHandler(bindBillofMaterialComponentDTL_AddingNew);
            bindBillofMaterialProductDTL.AddingNew += BindBillofMaterialProductDTL_AddingNew;
        }
        private void BindBillofMaterialProductDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgProductDetails.Rows.Count == bindBillofMaterialProductDTL.Count)
            {
                bindBillofMaterialProductDTL.RemoveAt(bindBillofMaterialProductDTL.Count - 1);
            }
        }
        void bindBillofMaterialComponentDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgComponentDetails.Rows.Count == bindBillofMaterialComponentDTL.Count)
            {
                bindBillofMaterialComponentDTL.RemoveAt(bindBillofMaterialComponentDTL.Count - 1);
            }

        }
        #endregion

        #region Public Methods
        override public void ReLoadData(int BillofMaterialHDRID)
        {
            db = atContext2.CreateContext();

            entBillofMaterialHDR = db.BillofMaterialHDRs.Where(x => x.id == BillofMaterialHDRID).SingleOrDefault();
            if(entBillofMaterialHDR != null)
            {
                NewRecord = false;
                txtName.Text = entBillofMaterialHDR.Name;
                txtRemarks.Text = entBillofMaterialHDR.Remarks;
                rbtActive.Checked = entBillofMaterialHDR.Status.toBool();
                rbtInactive.Checked = !rbtActive.Checked;

                //ProductDTLs               
                var CurrentProductDtl = (from pdtl in db.BillofMaterialProductDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_BillofMaterialHDRID == entBillofMaterialHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentProductDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.Rate = aniHelper.SelectRateFromProduct(x.pdtl, db, ENMVMTTransactionType.Sales, null);
                    x.pdtl.Amount = (x.pdtl.Rate ?? 0) * (x.pdtl.Qty ?? 0);
                });
                entBillofMaterialProductDTLs = CurrentProductDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                entOldBillofMaterialProductDTLs = new List<BillofMaterialProductDTL>(entBillofMaterialProductDTLs);
                BindProductGrid();
                foreach (DataGridViewRow dvRow in dgProductDetails.Rows)
                {
                    BillofMaterialProductDTL dtl = (BillofMaterialProductDTL)dvRow.DataBoundItem;
                    if (dtl != null && dtl.FK_ProductID != null)
                    {
                        if (blnExpression)
                        {
                            dtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_BillofMaterialProductDTLID == dtl.id).ToList();
                        }
                        LoadGridCombosRowWise(dgProductDetails, dvRow, dtl.FK_ProductID.toInt32());                        
                    }
                }
                LoadProductGridFullSerialNo();


                //ComponentDTLs
                var CurrentDtl = (from pdtl in db.BillofMaterialComponentDTLs                                  
                                  where pdtl.FK_BillofMaterialHDRID == entBillofMaterialHDR.id
                                  select new { pdtl}).ToList();
                CurrentDtl.ForEach(x =>
                {
                    if (x.pdtl.FK_MVType == (int)ENMVBOMComponentType.Product)
                    {
                        Product prd = db.Products.Where(y => y.id == x.pdtl.FK_ProductID).SingleOrDefault();
                        if (prd != null)
                        {
                            x.pdtl.ProductCode = prd.Code;
                            x.pdtl.ProductName = prd.Name;
                            x.pdtl.Rate = aniHelper.SelectRateFromProduct(x.pdtl, db, ENMVMTTransactionType.Purchase, null);
                            x.pdtl.Amount = x.pdtl.Rate * (x.pdtl.Qty + (x.pdtl.AddnlQty ?? 0));
                        }
                    }
                    else
                    {
                        ProductionResource res = db.ProductionResources.Where(y => y.id == x.pdtl.FK_ResourceID).SingleOrDefault();
                        if(res != null)
                        {
                            x.pdtl.ProductCode = res.Code;
                            x.pdtl.ProductName = res.Name;
                            x.pdtl.Rate = res.Rate;
                            x.pdtl.FK_UnitID = res.id;
                            x.pdtl.Amount = x.pdtl.Rate * (x.pdtl.Qty + (x.pdtl.AddnlQty ?? 0));
                        }
                    }
                });
                entBillofMaterialComponentDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                entOldBillofMaterialComponentDTLs = new List<BillofMaterialComponentDTL>(entBillofMaterialComponentDTLs);               
                BindComponentGrid();
                foreach (DataGridViewRow dvRow in dgComponentDetails.Rows)
                {
                    BillofMaterialComponentDTL objDTL = (BillofMaterialComponentDTL)dvRow.DataBoundItem;
                    if (objDTL != null && (objDTL.FK_ProductID != null || objDTL.FK_ResourceID != null))
                    {
                        if (blnExpression)
                        {
                            objDTL.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_BillofMaterialComponentDTLID == objDTL.id).ToList();
                        }
                        if (objDTL.FK_MVType == (int)ENMVBOMComponentType.Product)
                            LoadGridCombosRowWise(dgComponentDetails, dvRow, objDTL.FK_ProductID.toInt32());
                        else
                            LoadResourceUnits(dvRow, col_Unit, objDTL.FK_UnitID.ToInt32());
                    }
                }
                CalcCost();
                CalcGrand();
                LoadFullSerialNo();
            }
            
        }
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            pnlProduct.Enabled = true;
            dgProductDetails.Enabled = true;
            dgComponentDetails.Enabled = true;
            blnBlockGrid = true;
        }
        public override void onSettingsClick()
        {
            base.onSettingsClick();
        }
        #endregion

        #region Private Methods
        private bool ValidatePreviousRowData(DataGridView dg, int iRowIndex, int iColIndex)
        {
            if (dg.Name == dgProductDetails.Name)
            {
                return iRowIndex > 0 &&
                        dgProductDetails.Rows[iRowIndex].Cells[iColIndex].Value == null &&
                        dgProductDetails.Rows[iRowIndex - 1].Cells[iColIndex].Value != null &&
                        dgProductDetails.Rows[iRowIndex - 1].Cells[col_Bund_ProductID.Index].Value != null;
            }
            else
            {
                return iRowIndex > 0 &&
                        dgComponentDetails.Rows[iRowIndex].Cells[iColIndex].Value == null &&
                        dgComponentDetails.Rows[iRowIndex - 1].Cells[iColIndex].Value != null &&
                        (dgComponentDetails.Rows[iRowIndex - 1].Cells[col_ProductID.Index].Value != null ||
                        dgComponentDetails.Rows[iRowIndex - 1].Cells[col_ResourceID.Index].Value != null);
            }
        }
        private void UpdateComponentsQty(decimal dcMainOldQty, decimal dcMainNewQty)
        {
            foreach (var dtl in entBillofMaterialProductDTLs)
            {
                if (dtl.FK_MVType == (int)ENMVBOMProductType.ByProduct)
                {
                    dtl.Qty *= dcMainNewQty / dcMainOldQty;
                    dtl.Amount = dtl.Rate * dtl.Qty;
                }
            }
            dgProductDetails.Refresh();
            foreach (DataGridViewRow dvRow in dgProductDetails.Rows)
            {
                BillofMaterialProductDTL objDTL = (BillofMaterialProductDTL)dvRow.DataBoundItem;
                if (objDTL != null && objDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dgProductDetails, dvRow, objDTL.FK_ProductID.toInt32());
                }
            }


            foreach (var dtl in entBillofMaterialComponentDTLs)
            {
                dtl.Qty *= dcMainNewQty / dcMainOldQty ;
                dtl.Amount = dtl.Rate * dtl.Qty;
            }
            BindComponentGrid();
            foreach (DataGridViewRow dvRow in dgComponentDetails.Rows)
            {
                BillofMaterialComponentDTL objDTL = (BillofMaterialComponentDTL)dvRow.DataBoundItem;
                if (objDTL != null && (objDTL.FK_ProductID != null || objDTL.FK_ResourceID != null))
                {
                    if (objDTL.FK_MVType == (int)ENMVBOMComponentType.Product)
                        LoadGridCombosRowWise(dgComponentDetails, dvRow, objDTL.FK_ProductID.toInt32());
                    else
                        LoadResourceUnits(dgComponentDetails.CurrentRow, col_Unit, objDTL.FK_UnitID.ToInt32());
                }
            }
            CalcCost();
            CalcGrand();
        }
        private void CalcCost()
        {
            decimal dcTotalCost = entBillofMaterialComponentDTLs.Sum(x => x.Amount).ToDecimal();
            foreach (DataGridViewRow dr in dgProductDetails.Rows)
            {
                BillofMaterialProductDTL x = (BillofMaterialProductDTL)dr.DataBoundItem;
                if (x != null)
                {
                    if ((x.Qty ?? 0) == 0)
                        x.Cost = 0;
                    else
                        x.Cost = dcTotalCost * ((x.CostPerc ?? 0) / 100) / (x.Qty ?? 0);

                    if (x.Cost == 0)
                        x.ProfitPerc = 0;
                    else
                        x.ProfitPerc = ((x.Rate ?? 0) - x.Cost) * 100 / x.Cost;
                }
            }
        }
        private void FillMainProduct(int _ProductID)
        {
            BillofMaterialProductDTL productDtl = getCurrentProductDtl();
            if (productDtl != null)
            {
                Product p = db.Products.Where(x => x.id == _ProductID).Single();
                if (p != null)
                {
                    productDtl.ProductCode = p.Code;
                    productDtl.ProductName = p.Name;
                    productDtl.FK_ProductID = p.id;
                    SelectMainProductRate(productDtl);
                }
            }
            if (dgProductDetails.CurrentRow != null)
            {
                dgProductDetails.CurrentRow.Cells[col_Bund_SlNo.Name].Value = dgProductDetails.CurrentRow.Cells[col_Bund_SlNo.Name].RowIndex + 1;
            }
        }
        private void SelectMainProductRate(BillofMaterialProductDTL productDtl)
        {           
            if (productDtl != null && productDtl.FK_ProductID != null)
            {
                productDtl.Rate = aniHelper.SelectRateFromProduct(productDtl, db, ENMVMTTransactionType.Sales, null);
                if (productDtl.Qty == null)
                {
                    productDtl.Qty = 1;
                }

            }
        }
        private void initEntities()
        {            
            if (col_UserType1.Visible)
                GlobalFunctions.LoadProductUserTypes(1);
            if (col_UserType2.Visible)
                GlobalFunctions.LoadProductUserTypes(2);
            if (col_UserType3.Visible)
                GlobalFunctions.LoadProductUserTypes(3);
            if (col_UserType4.Visible)
                GlobalFunctions.LoadProductUserTypes(4);
        }
        private void PopulateCombos()
        {
            //ProductType
            List<MasterValue> entProductTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BOMProductType).ToList();
            objLib.fnFillCombo(ref col_Bund_Type,  entProductTypes, "Name", "id");

            //ComponentType
            List<MasterValue> entComponentTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BOMComponentType).ToList();
            objLib.fnFillCombo(ref col_Type, entComponentTypes, "Name", "id");

            //Depo
            int ibranchtype = (int)ENMVBranchType.Depot;
            List<Branch> entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref col_Bund_DepoBranchID, entdepoBranches, "Name", "id");
            objLib.fnFillCombo(ref col_DepoBranchID, new List<Branch>(entdepoBranches), "Name", "id");

            //Stage
            List<ProductionStage> entStages = db.ProductionStages.ToList();
            objLib.fnFillCombo(ref col_Stage, entStages, "Name", "id");

            //Machine
            List<ProductionMachine> entMachines = db.ProductionMachines.ToList();
            objLib.fnFillCombo(ref col_Machine, entMachines, "Name", "id");

            //Multirate
            List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
        }
        private void CalcProductAmount()
        {
            BillofMaterialProductDTL productDtl = getCurrentProductDtl();
            if(productDtl != null)
            {
                productDtl.Amount = (productDtl.Rate ?? 0) * (productDtl.Qty ?? 0);                
                CalcCost();
            }
        }
        private void CalcRowAmount()
        {
            BillofMaterialComponentDTL dtl = getCurrent();
            if (dtl == null) { return; }
            dtl.Amount = dtl.Rate * (dtl.Qty + (dtl.AddnlQty ?? 0));
            CalcCost();
            dgProductDetails.Refresh();
        }
        private void ClearProductDetails()
        {
            entBillofMaterialProductDTLs = new List<BillofMaterialProductDTL>();
            entBillofMaterialProductDTLs.Add(new BillofMaterialProductDTL()
            {
                SlNo = 1,
                FK_MVType = (int)ENMVBOMProductType.Main,
                CostPerc = 100
            });
            if (iDefaultDepo > 0) entBillofMaterialProductDTLs[0].FK_DepoBranchID = iDefaultDepo;
            entOldBillofMaterialProductDTLs = new List<BillofMaterialProductDTL>(entBillofMaterialProductDTLs);
        }
        private void ClearComponentDetails()
        {
            entBillofMaterialComponentDTLs = new List<BillofMaterialComponentDTL>();
            entBillofMaterialComponentDTLs.Add(new BillofMaterialComponentDTL()
            {
                SlNo = 1,
                FK_MVType = (int)ENMVBOMComponentType.Product                
            });
            if (iDefaultDepo > 0) entBillofMaterialComponentDTLs[0].FK_DepoBranchID = iDefaultDepo;
            entOldBillofMaterialComponentDTLs = new List<BillofMaterialComponentDTL>(entBillofMaterialComponentDTLs);
        }
        private void Clear()
        {
            try
            {
                entBillofMaterialHDR = new BillofMaterialHDR();
                entOldBillofMaterialHDR = new BillofMaterialHDR();
                ClearProductDetails();
                ClearComponentDetails();

                entUserType1 = new List<UserType1>();
                entUserType2 = new List<UserType2>();
                entUserType3 = new List<UserType3>();
                entUserType4 = new List<UserType4>();
                
                lblStatus.Visible = false;
                rbtActive.Checked = true;
                SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                txtName.Focus();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ApplyLoginUserSettings()
        {
            col_Bund_DepoBranchID.ReadOnly = GlobalFunctions.blnUsrLockDepot;
            col_DepoBranchID.ReadOnly = GlobalFunctions.blnUsrLockDepot;
        }        
        private void CalcGrand()
        {
            if (entBillofMaterialComponentDTLs.Count > 0)
            {
                lblTotQty.Value = entBillofMaterialComponentDTLs.Sum(x => x.Qty + x.AddnlQty.ToDecimal()).ToDecimal();
                lblGrandTotal.Value = entBillofMaterialComponentDTLs.Sum(x => x.Amount).ToDecimal();
            }
            if (entBillofMaterialProductDTLs.Count > 0) 
            {
                lblProductsTotQty.Value = entBillofMaterialProductDTLs.Sum(x => x.Qty).ToDecimal();
            }
        }
        private void SelectProductDetails(BillofMaterialComponentDTL dtl)
        {
            if (dtl != null && dtl.FK_ProductID != null)
            {
                dtl.Rate = aniHelper.SelectRateFromProduct(dtl, db, ENMVMTTransactionType.Purchase, null);                
                if(dtl.Qty == null)
                {
                    dtl.Qty = 1;
                }
            }
        }                
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            BillofMaterialComponentDTL BillofMaterialComponentDTL = getCurrent();
            if (BillofMaterialComponentDTL != null)
            {
                prdToolTip.RefreshDetails(BillofMaterialComponentDTL.FK_ProductID.toInt32(), BillofMaterialComponentDTL.FK_BatchID, BillofMaterialComponentDTL.FK_UnitID, BillofMaterialComponentDTL.FK_RateID,
                    BillofMaterialComponentDTL.UserType1, BillofMaterialComponentDTL.UserType2, BillofMaterialComponentDTL.UserType3, BillofMaterialComponentDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales);
            }
        }
        private void RefreshProductGridProductInfo()
        {
            prdToolTip.initFields();
            BillofMaterialProductDTL billofMaterialProductDTL = getCurrentProductDtl();
            if (billofMaterialProductDTL != null)
            {
                prdToolTip.RefreshDetails(billofMaterialProductDTL.FK_ProductID.toInt32(), billofMaterialProductDTL.FK_BatchID, billofMaterialProductDTL.FK_UnitID, billofMaterialProductDTL.FK_RateID,
                    billofMaterialProductDTL.UserType1, billofMaterialProductDTL.UserType2, billofMaterialProductDTL.UserType3, billofMaterialProductDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + db.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            blnExpression = db.ExpressionDTLs.Any();
        }
        private void LoadDefaultSettings()
        {
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
        }                
        private void AddToUserType1(string sUserType)
        {
            DataGridViewComboBoxCell _UserType1Cell = (dgComponentDetails.CurrentRow.Cells[col_UserType1.Index] as DataGridViewComboBoxCell);
            entUserType1 = (List<UserType1>)_UserType1Cell.DataSource;
            if (!entUserType1.Any(x => x.Name == sUserType))
            {
                UserType1 ut1 = new UserType1();
                ut1.Name = sUserType;
                entUserType1.Add(ut1);
            }
        }
        private void AddToUserType2(string sUserType)
        {
            DataGridViewComboBoxCell _UserType2Cell = (dgComponentDetails.CurrentRow.Cells[col_UserType2.Index] as DataGridViewComboBoxCell);
            entUserType2 = (List<UserType2>)_UserType2Cell.DataSource;
            if (!entUserType2.Any(x => x.Name == sUserType))
            {
                UserType2 ut2 = new UserType2();
                ut2.Name = sUserType;
                entUserType2.Add(ut2);
            }
        }
        private void AddToUserType3(string sUserType)
        {
            DataGridViewComboBoxCell _UserType3Cell = (dgComponentDetails.CurrentRow.Cells[col_UserType3.Index] as DataGridViewComboBoxCell);
            entUserType3 = (List<UserType3>)_UserType3Cell.DataSource;
            if (!entUserType3.Any(x => x.Name == sUserType))
            {
                UserType3 ut3 = new UserType3();
                ut3.Name = sUserType;
                entUserType3.Add(ut3);
            }
        }
        private void AddToUserType4(string sUserType)
        {
            DataGridViewComboBoxCell _UserType4Cell = (dgComponentDetails.CurrentRow.Cells[col_UserType4.Index] as DataGridViewComboBoxCell);
            entUserType4 = (List<UserType4>)_UserType4Cell.DataSource;
            if (!entUserType4.Any(x => x.Name == sUserType))
            {
                UserType4 ut4 = new UserType4();
                ut4.Name = sUserType;
                entUserType4.Add(ut4);
            }
        }
        private void LoadBatches(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ProductID)
        {
            List<ProductBatch> entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == _ProductID).ToList();
            ProductBatch pbatch = new ProductBatch();
            pbatch.BatchCode = "";
            pbatch.id = 0;
            pbatch.BatchName = GlobalFunctions.strDefaultCaption;
            pbatch.FK_ProductID = _ProductID;
            entProductBatches.Add(pbatch);
            DataGridViewComboBoxCell _Batchcell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _Batchcell.DataSource = entProductBatches; _Batchcell.DisplayMember = "BatchName"; _Batchcell.ValueMember = "id";
        }
        private void LoadUnits(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ProductID)
        {
            List<ProductUnit> entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID).ToList();
            DataGridViewComboBoxCell _UnitCell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
        }
        private void LoadResourceUnits(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ResourceID)
        {
            List<ProductionResource> entResouceUnits = db.ProductionResources.Where(x => x.id == _ResourceID).ToList();
            DataGridViewComboBoxCell _UnitCell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _UnitCell.DataSource = entResouceUnits; _UnitCell.DisplayMember = "Unit"; _UnitCell.ValueMember = "id";
        }
        private void LoadUserType1(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ProductID)
        {
            if (!dgComponentDetails.Columns[col_UserType1.Name].Visible) return;

            entUserType1 = GlobalFunctions.GetProductUserType1(_ProductID);
            DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
        }
        private void LoadUserType2(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ProductID)
        {
            if (!dgComponentDetails.Columns[col_UserType2.Name].Visible) return;

            entUserType2 = GlobalFunctions.GetProductUserType2(_ProductID);
            DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
        }
        private void LoadUserType3(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ProductID)
        {
            if (!dgComponentDetails.Columns[col_UserType3.Name].Visible) return;

            entUserType3 = GlobalFunctions.GetProductUserType3(_ProductID);
            DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";

        }
        private void LoadUserType4(DataGridViewRow _CurrentRow, DataGridViewColumn column, int _ProductID)
        {
            if (!dgComponentDetails.Columns[col_UserType4.Name].Visible) return;

            entUserType4 = GlobalFunctions.GetProductUserType4(_ProductID);
            DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[column.Index] as DataGridViewComboBoxCell);
            _UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
        }                
        private void LoadGridCombosRowWise(DataGridView currentGrid, DataGridViewRow _CurrentRow, int _ProductID)
        {
            bool isProductGrid = currentGrid.Name == dgProductDetails.Name;
            if (isProductGrid)
            {
                LoadBatches(_CurrentRow, col_Bund_Batch, _ProductID);
                LoadUnits(_CurrentRow, col_Bund_Unit, _ProductID);
                LoadUserType1(_CurrentRow, col_Bund_UserType1, _ProductID);
                LoadUserType2(_CurrentRow, col_Bund_UserType2, _ProductID);
                LoadUserType3(_CurrentRow, col_Bund_UserType3, _ProductID);
                LoadUserType4(_CurrentRow, col_Bund_UserType4, _ProductID);
            }
            else
            {
                LoadBatches(_CurrentRow, col_Batch, _ProductID);
                LoadUnits(_CurrentRow, col_Unit, _ProductID);
                LoadUserType1(_CurrentRow, col_UserType1, _ProductID);
                LoadUserType2(_CurrentRow, col_UserType2, _ProductID);
                LoadUserType3(_CurrentRow, col_UserType3, _ProductID);
                LoadUserType4(_CurrentRow, col_UserType4, _ProductID);
            }
        }        
        private bool IsNewComboItemAllowed(DataGridViewColumn col)
        {
            return col.Name != col_MultiRate.Name && col.Name != col_Unit.Name
                && col.Name != col_Bund_MultiRate.Name && col.Name != col_Bund_Unit.Name
                && col.Name != col_Bund_Type.Name && col.Name != col_Bund_DepoBranchID.Name
                && col.Name != col_Type.Name && col.Name != col_DepoBranchID.Name
                && col.Name != col_Stage.Name && col.Name != col_Machine.Name;
        }
        private void DeleteExpressionValues(BillofMaterialProductDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_BillofMaterialProductDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        private void DeleteExpressionValues(BillofMaterialComponentDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_BillofMaterialComponentDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        #endregion

        #region Product Grid Methods
        private void BindProductGrid()
        {
            try
            {
                dgProductDetails.AutoGenerateColumns = false;
                bindBillofMaterialProductDTL.DataSource = null;
                bindBillofMaterialProductDTL.DataSource = entBillofMaterialProductDTLs;
                dgProductDetails.DataSource = bindBillofMaterialProductDTL;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private DataGridViewCell MoveForwardProduct(DataGridViewCell _currentCell)
        {
            try
            {
                int row_index = _currentCell.OwningRow.Index;
                int col_index = _currentCell.OwningColumn.Index;
                DataGridViewCell cell = dgProductDetails.Rows[row_index].Cells[col_index + 1];
                if (cell.Visible && cell.ReadOnly == false)
                {
                    return cell;
                }
                else
                {
                    return MoveForwardProduct(cell);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadProductGridCurrentSerialNo()
        {
            if (dgProductDetails.CurrentRow == null) { return; }
            if (!bindBillofMaterialProductDTL.AllowNew) { return; }
            dgProductDetails.CurrentRow.Cells[col_Bund_SlNo.Name].Value = dgProductDetails.CurrentRow.Cells[col_Bund_SlNo.Name].RowIndex + 1;

        }
        private void LoadProductGridFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgProductDetails.Rows)
            {
                row.Cells[col_Bund_SlNo.Name].Value = i;
                i = i + 1;
            }
        }
        private BillofMaterialProductDTL getCurrentProductDtl()
        {
            try
            {
                if (dgProductDetails.CurrentRow != null)
                {
                    BillofMaterialProductDTL dtl = (BillofMaterialProductDTL)dgProductDetails.CurrentRow.DataBoundItem;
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
        #endregion

        #region Product Grid Events
        private void dgProductDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadProductGridCurrentSerialNo();
        }
        private void dgProductDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadProductGridFullSerialNo();
            CalcGrand();
        }
        private void dgProductDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            if (dgProductDetails.CurrentRow != null)
                RefreshProductGridProductInfo();

            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Code.Name)
            {
                dgProductDetails.BeginEdit(true);
            }
            if (e.ColumnIndex == col_Bund_DepoBranchID.Index && ValidatePreviousRowData(dgProductDetails, e.RowIndex, e.ColumnIndex))
            {
                dgProductDetails.NotifyCurrentCellDirty(true);
                BillofMaterialProductDTL dtl = getCurrentProductDtl();
                if (dtl != null && dtl.FK_MVType == null)
                {
                    dtl.FK_MVType = (int)ENMVBOMProductType.ByProduct;
                    dtl.CostPerc = 0;
                }
                dgProductDetails.BeginEdit(false);
            }
        }
        private void dgProductDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            dgProductDetails.CurrentCell.Tag = dgProductDetails.CurrentCell.Value;
        }
        private void dgProductDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Expression.Name)
            {
                e.Handled = true;
                BillofMaterialProductDTL dTL = getCurrentProductDtl();
                if (dTL.FK_UnitID != null)
                {
                    if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                    dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                    ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                    CalcProductAmount();
                }
            }
        }
        private void dgProductDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            BillofMaterialProductDTL dtl = getCurrentProductDtl();
            if (dtl != null && dtl.FK_MVType == null)
            {
                dtl.FK_MVType = (int)ENMVBOMProductType.ByProduct;
                dtl.CostPerc = 0;
            }

            if (dgProductDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType1.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType2.Name
                   || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType3.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType4.Name)
                {
                    if (GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_UserType
                        )
                    {
                        DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgProductDetails.CurrentCell;
                        if (cb.Value != null)
                        {
                            SelectMainProductRate(getCurrentProductDtl());
                        }
                    }

                }
                else if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Unit.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Batch.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_MultiRate.Name)
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgProductDetails.CurrentCell;
                    if (cb.Value != null)
                    {
                        SelectMainProductRate(getCurrentProductDtl());
                    }
                }
            }
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_ProfitPerc.Name)
            {
                dtl.Rate = (dtl.Cost ?? 0) * dtl.ProfitPerc / 100;
            }
            CalcProductAmount();
            //if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name && entBillofMaterialComponentDTLs.Count > 0)
            //{
            //    decimal dcOldQty = (dgProductDetails.CurrentCell.Tag ?? 0).ToString2().ToDecimal();
            //    decimal dcNewQty = (dgProductDetails.CurrentCell.Value ?? 0).ToString2().ToDecimal();
            //    if (dcOldQty != 0 && dcOldQty != dcNewQty)
            //    {
            //        UpdateComponentsQty(dcOldQty, dcNewQty);
            //    }
            //}
        }
        private void dgProductDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    e.Cancel = true;
                }
            }
        }
        private void dgProductDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void dgProductDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = IsNewComboItemAllowed(dgProductDetails.CurrentCell.OwningColumn)
                            ? ComboBoxStyle.DropDown
                            : ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cbProduct_Validated);
                        cb.Validated += new EventHandler(cbProduct_Validated);
                        cb.Enter -= cbProduct_Enter;
                        cb.Enter += cbProduct_Enter;
                        cb.KeyDown -= cbProduct_KeyDown;
                        cb.KeyDown += cbProduct_KeyDown;
                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                else if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textboxProduct_KeyPress);
                        textbox.KeyUp -= new KeyEventHandler(textboxProduct_KeyUp);
                        textbox.KeyUp += new KeyEventHandler(textboxProduct_KeyUp);
                        textbox.KeyDown -= new KeyEventHandler(textboxProduct_KeyDown);
                        textbox.KeyDown += new KeyEventHandler(textboxProduct_KeyDown);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void cbProduct_Enter(object sender, EventArgs e)
        {
            int iRowIndex = dgProductDetails.CurrentCell.RowIndex;
            int iColIndex = dgProductDetails.CurrentCell.ColumnIndex;
            if (iColIndex == col_Bund_DepoBranchID.Index && ValidatePreviousRowData(dgProductDetails, iRowIndex, iColIndex))
            {
                cb.SelectedValue = dgProductDetails.Rows[iRowIndex - 1].Cells[iColIndex].Value.ToInt32();
            }
        }
        private void cbProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dgProductDetails.MoveForward();               
            }
        }
        void cbProduct_Validated(object sender, EventArgs e)
        {
            try
            {

                if (dgProductDetails.CurrentRow == null) { return; }
                BillofMaterialProductDTL bHdr = (BillofMaterialProductDTL)dgProductDetails.CurrentRow.DataBoundItem;
                if (bHdr == null) { return; }

                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType1.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType1(cb.Text);
                        }
                        dgProductDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType2.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType2(cb.Text);
                        }
                        dgProductDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType3.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType3(cb.Text);
                        }
                        dgProductDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_UserType4.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType4(cb.Text);
                        }
                        dgProductDetails.CurrentCell.Value = cb.Text;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        void textboxProduct_KeyDown(object sender, KeyEventArgs e)
        {
            sKeyChar = string.Empty;
            if (e.KeyCode == Keys.Return)
            {
                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Code.Name)
                {
                    int index = dgProductDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() != "")
                    {
                        if (textbox.Text.Trim() != "" && textbox.Text.Trim() != dgProductDetails.CurrentCell.Tag.ToString2())
                        {
                            if (FillProductGridBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodePurchase)
                            {
                                dgProductDetails.CurrentCell = dgProductDetails.Rows[index + 1].Cells[col_Bund_Code.Name];
                                e.Handled = true;
                                return;
                            }
                        }
                    }
                    dgProductDetails.CurrentCell = dgProductDetails.Rows[index].Cells[col_Code.Index + 1];
                }
                
            }


        }
        void textboxProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name ||
                dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_ProfitPerc.Name || dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_CostPerc.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Code.Name)
            {
                dgProductDetails.NotifyCurrentCellDirty(true);
            }
        }
        void textboxProduct_KeyUp(object sender, KeyEventArgs e)
        {
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Product.Name)
            {
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
                if (e.KeyCode == Keys.Back) { return; }
                if (sKeyChar == string.Empty) { return; }

                e.Handled = true;

                dgProductDetails.CurrentRow.ErrorText = "";
                BillofMaterialProductDTL dtl = getCurrentProductDtl();
                if (dtl.FK_DepoBranchID == null)
                {
                    if (GlobalFunctions.blnUsrLockDepot && iDefaultDepo > 0)
                    {
                        dtl.FK_DepoBranchID = iDefaultDepo;
                    }
                    else
                    {
                        dgProductDetails.CurrentRow.ErrorText = "Depo must be selected";
                        return;
                    }
                }
                
                int _SelectedProduct;                
                ItemSearchView frm = new ItemSearchView(sKeyChar, ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null, dtl.FK_DepoBranchID.ToInt32());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _SelectedProduct = frm.selectedProductID;
                    FillMainProduct(_SelectedProduct);
                    LoadGridCombosRowWise(dgProductDetails, dgProductDetails.CurrentRow, _SelectedProduct);
                    #region Popup Selection
                    if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                    {
                        atACC.ProductionORM.IInventoryDTL2 _invDtl = (atACC.ProductionORM.IInventoryDTL2)dgProductDetails.CurrentRow.DataBoundItem;
                        if (GlobalFunctions.blnBatch && frm.SelectedBatchID != 0) // Batch Popup
                        {
                            _invDtl.FK_BatchID = frm.SelectedBatchID;
                        }
                        if (GlobalFunctions.blnUnit && frm.SelectedUnitID != 0) // Unit Popup
                        {
                            _invDtl.FK_UnitID = frm.SelectedUnitID;
                        }
                        if (GlobalFunctions.blnMultiRate && frm.SelectedMultiRateID != 0) // MultiRate Popup
                        {
                            _invDtl.FK_RateID = frm.SelectedMultiRateID;
                        }
                        if (GlobalFunctions.blnUserType1)
                        {
                            dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Bund_UserType1.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType2)
                        {
                            dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Bund_UserType2.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType3)
                        {
                            dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Bund_UserType3.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType4)
                        {
                            dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Bund_UserType4.Name];
                            return;
                        }
                        if (GlobalFunctions.blnItemNote)
                        {
                            dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Bund_ItemNote.Name];
                            return;
                        }
                        if (blnExpression && _invDtl.FK_UnitID != null)
                        {
                            BillofMaterialProductDTL dTL = _invDtl as BillofMaterialProductDTL;
                            if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                            dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                            ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                        }
                        dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Bund_Qty.Name];
                        SelectMainProductRate(getCurrentProductDtl());
                        CalcRowAmount();
                        CalcGrand();
                    }
                    dgProductDetails.MoveForward();
                    #endregion
                }
                else
                {
                    textbox.Text = "";
                }
            }

        }
        #endregion

        #region GridMethods
        
        private void LoadCurrentSerialNo()
        {
            if (dgComponentDetails.CurrentRow == null) { return; }
            if (!bindBillofMaterialComponentDTL.AllowNew) { return; }
            dgComponentDetails.CurrentRow.Cells[col_slno.Name].Value = dgComponentDetails.CurrentRow.Cells[col_slno.Name].RowIndex + 1;

        }        
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgComponentDetails.Rows)
            {
                row.Cells[col_slno.Name].Value = i;
                i = i + 1;
            }

        }                
        private BillofMaterialComponentDTL getCurrent()
        {
            try
            {

                if (dgComponentDetails.CurrentRow != null)
                {
                    BillofMaterialComponentDTL BillofMaterialComponentDTL = (BillofMaterialComponentDTL)dgComponentDetails.CurrentRow.DataBoundItem;
                    return BillofMaterialComponentDTL;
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
        private void BindComponentGrid()
        {
            try
            {
                dgComponentDetails.AutoGenerateColumns = false;
                dgComponentDetails.EndEdit();
                bindBillofMaterialComponentDTL.DataSource = null;
                bindBillofMaterialComponentDTL.DataSource = entBillofMaterialComponentDTLs;
                dgComponentDetails.DataSource = bindBillofMaterialComponentDTL;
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
                col_Bund_UserType1.HeaderText = col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
                col_Bund_UserType2.HeaderText = col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
                col_Bund_UserType3.HeaderText = col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
                col_Bund_UserType4.HeaderText = col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
                col_Bund_Batch.Visible = col_Batch.Visible = GlobalFunctions.blnBatch;
                col_Bund_Unit.Visible = col_Unit.Visible = GlobalFunctions.blnUnit;
                col_Bund_MultiRate.Visible = col_MultiRate.Visible = GlobalFunctions.blnMultiRate;
                col_Bund_UserType1.Visible = col_UserType1.Visible = GlobalFunctions.blnUserType1;
                col_Bund_UserType2.Visible = col_UserType2.Visible = GlobalFunctions.blnUserType2;
                col_Bund_UserType3.Visible = col_UserType3.Visible = GlobalFunctions.blnUserType3;
                col_Bund_UserType4.Visible = col_UserType4.Visible = GlobalFunctions.blnUserType4;
                col_Bund_ItemNote.Visible = GlobalFunctions.blnItemNote;
                col_ItemNote.Visible = GlobalFunctions.blnItemNote;
                entBillofMaterialComponentDTLs = db.BillofMaterialComponentDTLs.Where("1=2").ToList();
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                col_Bund_Barcode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                col_Stage.Visible = db.ProductionStages.Any();
                col_Machine.Visible = db.ProductionMachines.Any();
                col_Bund_Expression.Visible = blnExpression;
                col_Expression.Visible = blnExpression;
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
                col_Amount.DefaultCellStyle.Format = NumberFormat;
                col_Qty.DefaultCellStyle.Format = sQtyFormat;
                col_Rate.DefaultCellStyle.Format = NumberFormat;
                col_AddnlQty.DefaultCellStyle.Format = sQtyFormat;
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;

                col_Bund_Barcode.DefaultCellStyle = col_BCode.DefaultCellStyle;
                col_Bund_Amount.DefaultCellStyle = col_Amount.DefaultCellStyle;
                col_Bund_Qty.DefaultCellStyle = col_Qty.DefaultCellStyle;
                col_Bund_Rate.DefaultCellStyle = col_Rate.DefaultCellStyle;
                col_Bund_Cost.DefaultCellStyle = col_Rate.DefaultCellStyle;
                col_Bund_CostPerc.DefaultCellStyle.Format = col_Rate.DefaultCellStyle.Format;
                col_Bund_ProfitPerc.DefaultCellStyle = col_Rate.DefaultCellStyle;

                //col_Bund_SlNo.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_Bund_Type.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_Bund_Cost.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_Bund_ProfitPerc.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_Bund_Rate.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_Rate.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_Amount.DefaultCellStyle.BackColor = columnIncactiveColor;
                //col_slno.DefaultCellStyle.BackColor = columnIncactiveColor;
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void FillProduct(int _ProductID)
        {
            BillofMaterialComponentDTL pdtl = getCurrent();
            Product p = db.Products.Where(x => x.id == _ProductID).Single();
            pdtl.ProductCode = p.Code;
            pdtl.ProductName = p.Name;
            pdtl.FK_ProductID = _ProductID;
            SelectProductDetails(pdtl);
            dgComponentDetails.CurrentCell = MoveForward(dgComponentDetails.CurrentCell);


        }
        private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgComponentDetails.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;
            }
            else
            {
                return MoveForward(cell);
            }
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                BillofMaterialComponentDTL dtl = getCurrent();
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                dtl.ProductCode = p.Code;
                dtl.ProductName = p.Name;
                //  purchaseDtl.FK_ProductRateID = prate.id;
                dtl.FK_ProductID = prate.FK_ProductID;
                dtl.FK_BatchID = prate.FK_BatchID;
                dtl.FK_RateID = prate.FK_RateID;
                dtl.FK_UnitID = prate.FK_UnitID;
                dtl.UserType1 = prate.UserType1;
                dtl.UserType2 = prate.UserType2;
                dtl.UserType3 = prate.UserType3;
                dtl.UserType4 = prate.UserType4;
                dtl.Qty = 1;
                dtl.Rate = prate.PurchaseRate;
                dtl.iBarcode = iBarcodeID;
                LoadGridCombosRowWise(dgComponentDetails, dgComponentDetails.CurrentRow, _SelectedProduct);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                dgComponentDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgComponentDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProduct(_productID);
                LoadGridCombosRowWise(dgComponentDetails, dgComponentDetails.CurrentRow, _productID);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgComponentDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgComponentDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                FillProduct(prateUnit.FK_ProductID.toInt32());
                //dgComponentDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgComponentDetails, dgComponentDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgComponentDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillProduct(prateBatch.FK_ProductID.toInt32());
                dgComponentDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                dgComponentDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.PurchaseRate;
                LoadGridCombosRowWise(dgComponentDetails, dgComponentDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool FillProductGridBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                BillofMaterialProductDTL dtl = getCurrentProductDtl();
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                dtl.ProductCode = p.Code;
                dtl.ProductName = p.Name;
                //  purchaseDtl.FK_ProductRateID = prate.id;
                dtl.FK_ProductID = prate.FK_ProductID;
                dtl.FK_BatchID = prate.FK_BatchID;
                dtl.FK_RateID = prate.FK_RateID;
                dtl.FK_UnitID = prate.FK_UnitID;
                dtl.UserType1 = prate.UserType1;
                dtl.UserType2 = prate.UserType2;
                dtl.UserType3 = prate.UserType3;
                dtl.UserType4 = prate.UserType4;
                dtl.Qty = 1;
                dtl.Rate = prate.PurchaseRate;
                dtl.iBarcode = iBarcodeID;
                LoadGridCombosRowWise(dgProductDetails, dgProductDetails.CurrentRow, _SelectedProduct);
                CalcProductAmount();                
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                dgProductDetails.CurrentRow.Cells[col_Bund_ProductID.Name].Value = product.id;
                int _productID = dgProductDetails.CurrentRow.Cells[col_Bund_ProductID.Name].Value.ToString().ToInt32();
                FillMainProduct(_productID);
                LoadGridCombosRowWise(dgProductDetails, dgProductDetails.CurrentRow, _productID);
                CalcProductAmount();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgProductDetails.CurrentRow.Cells[col_Bund_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgProductDetails.CurrentRow.Cells[col_Bund_Unit.Name].Value = prateUnit.FK_UnitID;
                FillMainProduct(prateUnit.FK_ProductID.toInt32());
                //dgProductDetails.CurrentRow.Cells[col_Bund_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgProductDetails, dgProductDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcProductAmount();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgProductDetails.CurrentRow.Cells[col_Bund_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillMainProduct(prateBatch.FK_ProductID.toInt32());
                dgProductDetails.CurrentRow.Cells[col_Bund_Batch.Name].Value = prateBatch.FK_BatchID;
                dgProductDetails.CurrentRow.Cells[col_Bund_Rate.Name].Value = prateBatch.PurchaseRate;
                LoadGridCombosRowWise(dgProductDetails, dgProductDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcProductAmount();
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Form Events
        private void BillofMaterialView_atInitialise()
        {
            try
            {
                LoadSettings();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                ApplyLoginUserSettings();
                PopulateCombos();
                LoadDefaultSettings();
                
                ShareButton.Visible = false;
                SettingsButton.Visible = false;                
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Initialise);
            }
        }
        private void BillofMaterialView_atNewClick(object source)
        {
            try
            {
                Clear();
                BindProductGrid();
                BindComponentGrid();
                dgProductDetails.CurrentCell = null;
                dgComponentDetails.CurrentCell = null;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.New);

            }
        }
        private void BillofMaterialView_atAfterInitialise()
        {
            NewClick();
        }
        private bool BillofMaterialView_atValidate(object source)
        {
            try
            {
                if(txtName.Text.Trim() == string.Empty) { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus();return false; }
                if (entBillofMaterialProductDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtName, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgProductDetails.Focus(); return false; }
                if (entBillofMaterialComponentDTLs.Where(x => x.FK_ProductID != null || x.FK_ResourceID != null).ToList().Count <= 0) { errProvider.SetError(txtName, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgComponentDetails.Focus(); return false; }
                if(entBillofMaterialProductDTLs.Sum(x=> x.CostPerc) != 100) { errProvider.SetError(txtName, "Total cost percentage must be equal to 100"); dgProductDetails.Focus();return false; }

                foreach (DataGridViewRow drow in dgProductDetails.Rows)
                {
                    BillofMaterialProductDTL dtl = (BillofMaterialProductDTL)drow.DataBoundItem;
                    if (dtl != null && dtl.FK_ProductID != null)
                    {
                        if ((dtl.Qty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgProductDetails.CurrentCell = drow.Cells[col_Bund_Qty.Name];
                            return false;
                        }
                    }
                }

                foreach (DataGridViewRow drow in dgComponentDetails.Rows)
                {
                    BillofMaterialComponentDTL dtl = (BillofMaterialComponentDTL)drow.DataBoundItem;
                    if (dtl != null && (dtl.FK_ProductID != null || dtl.FK_ResourceID != null))
                    {                        
                        if ((dtl.Qty.ToDecimal() + dtl.AddnlQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgComponentDetails.CurrentCell = drow.Cells[col_Qty.Name];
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
        private bool BillofMaterialView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext2.CreateContext();
                }
                
                #region Saving BillofMaterial  Hdr Entity                
                entBillofMaterialHDR.ContextID = iContextID;
                entBillofMaterialHDR.LocationID = GlobalFunctions.LoginLocationID;
                entBillofMaterialHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entBillofMaterialHDR.Name = txtName.Text;
                entBillofMaterialHDR.Remarks = txtRemarks.Text;
                entBillofMaterialHDR.Status = rbtActive.Checked;

                if (NewRecord)
                {
                    db.BillofMaterialHDRs.AddObject(entBillofMaterialHDR);                    
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entBillofMaterialHDR, System.Data.EntityState.Modified);                    
                }
                #endregion

                #region Removing Deleted Product Grid Items
                var a1 = entOldBillofMaterialProductDTLs.Select(x => new { id = x.id });
                var a2 = entBillofMaterialProductDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    BillofMaterialProductDTL delItem = entOldBillofMaterialProductDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.BillofMaterialProductDTLs.DeleteObject(delItem);
                    entBillofMaterialProductDTLs.Remove(delItem);
                }
                #endregion

                #region Adding or Updating BillofMaterialProductDTLs
                int iRowNo = 0;
                foreach (BillofMaterialProductDTL dtl in bindBillofMaterialProductDTL.List)
                {
                    if (dtl.FK_ProductID != null)
                    {
                        iRowNo--;
                        dtl.FK_BillofMaterialHDRID = entBillofMaterialHDR.id;
                        dtl.ContextID = iContextID;
                        dtl.LocationID = GlobalFunctions.LoginLocationID;
                        dtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (dtl.FK_RateID == 0)
                        {
                            dtl.FK_RateID = null;
                        }
                        if (dtl.FK_BatchID == 0)
                        {
                            dtl.FK_BatchID = null;
                        }
                        if (dtl.FK_UnitID == 0)
                        {
                            dtl.FK_UnitID = null;
                        }
                        if (db.BillofMaterialProductDTLs.Where(x => x.id == dtl.id).ToList().Count == 0)
                        {
                            dtl.id = iRowNo;
                            db.BillofMaterialProductDTLs.AddObject(dtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(dtl, System.Data.EntityState.Modified);
                        }

                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (dtl.ExpressionValues != null)
                            {
                                foreach (var item in dtl.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_BillofMaterialProductDTLID = dtl.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(dtl);
                            foreach (var item in newValues)
                            {
                                db.ExpressionValueDTLs.AddObject(item);
                            }
                        }
                    }
                }
                #endregion

                #region Removing Deleted Grid Items
                var b1 = entOldBillofMaterialComponentDTLs.Select(x => new { id = x.id });
                var b2 = entBillofMaterialComponentDTLs.Select(y => new { id = y.id });
                var deletedCompItems = b1.Except(b2);
                foreach (var deletedItem in deletedCompItems)
                {
                    BillofMaterialComponentDTL delItem = entOldBillofMaterialComponentDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.BillofMaterialComponentDTLs.DeleteObject(delItem);
                    entBillofMaterialComponentDTLs.Remove(delItem);
                }
                #endregion

                #region Adding or Updating BillofMaterialComponentDTLs
                foreach (BillofMaterialComponentDTL dtl in bindBillofMaterialComponentDTL.List)
                {
                    if (dtl.FK_ProductID != null || dtl.FK_ResourceID != null)
                    {
                        iRowNo--;
                        dtl.FK_BillofMaterialHDRID = entBillofMaterialHDR.id;
                        dtl.ContextID = iContextID;
                        dtl.LocationID = GlobalFunctions.LoginLocationID;
                        dtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (dtl.FK_RateID == 0 || dtl.FK_MVType == (int)ENMVBOMComponentType.Resource)
                        {
                            dtl.FK_RateID = null;
                        }
                        if (dtl.FK_BatchID == 0 || dtl.FK_MVType == (int)ENMVBOMComponentType.Resource)
                        {
                            dtl.FK_BatchID = null;
                        }
                        if (dtl.FK_UnitID == 0 || dtl.FK_MVType == (int)ENMVBOMComponentType.Resource)
                        {
                            dtl.FK_UnitID = null;
                        }
                        if (db.BillofMaterialComponentDTLs.Where(x => x.id == dtl.id).ToList().Count == 0)
                        {
                            dtl.id = iRowNo;
                            db.BillofMaterialComponentDTLs.AddObject(dtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(dtl, System.Data.EntityState.Modified);
                        }

                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (dtl.ExpressionValues != null)
                            {
                                foreach (var item in dtl.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_BillofMaterialComponentDTLID = dtl.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(dtl);
                            foreach (var item in newValues)
                            {
                                db.ExpressionValueDTLs.AddObject(item);
                            }
                        }
                    }
                }
                #endregion


                db.SaveChanges();
                

                initEntities();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            //catch (DbEntityValidationException ex)
            //{
            //    foreach (DbEntityValidationResult item in ex.EntityValidationErrors)
            //    {
            //        // Get entry
            //        DbEntityEntry entry = item.Entry;
            //        string entityTypeName = entry.Entity.GetType().Name;
            //        // Display or log error messages
            //        foreach (DbValidationError subItem in item.ValidationErrors)
            //        {
            //            string message = string.Format("Error '{0}' occurred in {1} at {2}",
            //                     subItem.ErrorMessage, entityTypeName, subItem.PropertyName);
            //            ExceptionManager.Publish(ex);
            //            atMessageBox.Show(message);
            //        }
            //    }
            //    return false;
            //}
            catch (UpdateException updEx)
            {
                db.DetachAllEntities2();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_TB_ANI_BillofMaterialHDR_Name"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + "Bill of Materials" + " (" + txtName.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }

                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities2();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private void BillofMaterialView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = db.BillofMaterialHDRs.Select(x => new { x.id, Name = x.Name }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool BillofMaterialView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                Clear();                
                var vBOM = new { id = 0, Name = string.Empty };
                ReLoadData(e.GetSelectedEntity().Cast(vBOM).id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.AfterSearch);
            }
            return true;
        }
        private bool BillofMaterialView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {                

                int hdrid = entBillofMaterialHDR.id;

                foreach (BillofMaterialProductDTL dtl in entBillofMaterialProductDTLs)
                {
                    if (dtl.FK_ProductID != null)
                    {
                        if (blnExpression)
                        {
                            DeleteExpressionValues(dtl);
                        }
                        db.BillofMaterialProductDTLs.DeleteObject(dtl);
                    }
                }
                foreach (BillofMaterialComponentDTL dtl in entBillofMaterialComponentDTLs)
                {
                    if (dtl.FK_ProductID != null || dtl.FK_ResourceID != null)
                    {
                        if (blnExpression)
                        {
                            DeleteExpressionValues(dtl);
                        }
                        db.BillofMaterialComponentDTLs.DeleteObject(dtl);
                    }
                }
                db.BillofMaterialHDRs.DeleteObject(entBillofMaterialHDR);
                db.SaveChanges();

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
        private void BillofMaterialView_atAfterDelete(object source)
        {
            NewClick();
        }
        private bool BillofMaterialView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entBillofMaterialHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show(MessageKeys.MsgYouCannotEditTransactionsOfOtherBranch);
                return false;
            }
            
            
            blnBlockGrid = false;

            return true;
        }
        private void BillofMaterialView_Shown(object sender, EventArgs e)
        {
            dgProductDetails.CurrentCell = null;
            dgComponentDetails.CurrentCell = null;
        }
        private void BillofMaterialView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        private bool BillofMaterialView_atPrint(object source)
        {

            if (entBillofMaterialHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("BillofMaterial", entBillofMaterialHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private void BillofMaterialView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {

            }
            switch (e.KeyCode)
            {
                case Keys.F9:
                    dgComponentDetails.Focus();
                    break;
            }
        }
        #endregion

        #region Grid Events
        private void dgComponentDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = IsNewComboItemAllowed(dgComponentDetails.CurrentCell.OwningColumn)
                            ? ComboBoxStyle.DropDown
                            : ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cb_Validated);
                        cb.Validated += new EventHandler(cb_Validated);
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
                        cb.KeyDown -= new KeyEventHandler(cb_KeyDown);
                        cb.KeyDown += new KeyEventHandler(cb_KeyDown);
                        cb.Enter -= cb_Enter;
                        cb.Enter += cb_Enter;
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

        private void cb_Enter(object sender, EventArgs e)
        {
            int iRowIndex = dgComponentDetails.CurrentCell.RowIndex;
            int iColIndex = dgComponentDetails.CurrentCell.ColumnIndex;
            if ((iColIndex == col_DepoBranchID.Index || iColIndex == col_Stage.Index ||
                    iColIndex == col_Machine.Index || iColIndex == col_Type.Index) &&
                    ValidatePreviousRowData(dgComponentDetails, iRowIndex, iColIndex))
            {
                cb.SelectedValue = dgComponentDetails.Rows[iRowIndex - 1].Cells[iColIndex].Value.ToInt32();                
            }
        }

        void textbox_KeyDown(object sender, KeyEventArgs e)
        {
            sKeyChar = string.Empty;
            if (e.KeyCode == Keys.Return)
            {
                if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                {
                    int index = dgComponentDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() != "")
                    {
                        if (textbox.Text.Trim() != "" && textbox.Text.Trim() != dgComponentDetails.CurrentCell.Tag.ToString2())
                        {
                            BillofMaterialComponentDTL dtl = getCurrent();
                            if (dtl != null && dtl.FK_MVType == (int)ENMVBOMComponentType.Resource)
                            {
                                ProductionResource resource = db.ProductionResources.Where(x => x.Code == textbox.Text.Trim()).FirstOrDefault();
                                if(resource != null)
                                {
                                    dtl.FK_ResourceID = resource.id;
                                    dtl.ProductCode = resource.Code;
                                    dtl.ProductName = resource.Name;
                                    dtl.FK_UnitID = resource.id; //Unit id is resource id
                                    dtl.Rate = resource.Rate;
                                    LoadResourceUnits(dgComponentDetails.CurrentRow, col_Unit, dtl.FK_UnitID.ToInt32());
                                }
                            }
                            else
                            {
                                if (FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodePurchase)
                                {
                                    dgComponentDetails.CurrentCell = dgComponentDetails.Rows[index + 1].Cells[col_Code.Name];
                                    e.Handled = true;
                                    return;
                                }
                            }
                            
                        }
                    }
                    dgComponentDetails.CurrentCell = dgComponentDetails.Rows[index].Cells[col_Code.Index + 1];
                }                
            }
            
        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {

            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
                if (e.KeyCode == Keys.Back) { return; }
                if (sKeyChar == string.Empty) { return; }

                e.Handled = true;

                dgComponentDetails.CurrentRow.ErrorText = "";
                BillofMaterialComponentDTL dtl = getCurrent();
                if (dtl.FK_MVType == null)
                {
                    dgComponentDetails.CurrentRow.ErrorText = "Type must be selected";
                    return;
                }
                if (dtl.FK_MVType == (int) ENMVBOMComponentType.Product && dtl.FK_DepoBranchID == null)
                {
                    if (GlobalFunctions.blnUsrLockDepot && iDefaultDepo > 0)
                    {
                        dtl.FK_DepoBranchID = iDefaultDepo;
                    }
                    else
                    {
                        dgComponentDetails.CurrentRow.ErrorText = "Depo must be selected";
                        return;
                    }
                }
                
                int _SelectedProduct;
                if (dtl.FK_MVType == (int)ENMVBOMComponentType.Product)
                {
                    ItemSearchView frm = new ItemSearchView(sKeyChar, ENMVMTTransactionType.Purchase, ENMVMTTransactionType.Purchase, null, dtl.FK_DepoBranchID.ToInt32());
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        _SelectedProduct = frm.selectedProductID;
                        int SelectedProductRateID;
                        SelectedProductRateID = frm.SelectedProductRateID;
                        if (SelectedProductRateID != 0)
                        {
                            FillBarcodeDetails(SelectedProductRateID.ToString());
                            int index = dgComponentDetails.SelectedCells[0].OwningRow.Index;
                            dgComponentDetails.CurrentCell = dgComponentDetails.Rows[index + 1].Cells[col_Code.Name];
                        }
                        else
                        {
                            FillProduct(_SelectedProduct);
                            LoadGridCombosRowWise(dgComponentDetails, dgComponentDetails.CurrentRow, _SelectedProduct);
                            #region Popup Selection
                            if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                            {
                                atACC.ProductionORM.IInventoryDTL2 _invDtl = (atACC.ProductionORM.IInventoryDTL2)dgComponentDetails.CurrentRow.DataBoundItem;
                                if (GlobalFunctions.blnBatch && frm.SelectedBatchID != 0) // Batch Popup
                                {
                                    _invDtl.FK_BatchID = frm.SelectedBatchID;
                                }
                                else
                                {
                                    _invDtl.FK_BatchID = null;
                                }
                                if (GlobalFunctions.blnUnit && frm.SelectedUnitID != 0) // Unit Popup
                                {
                                    _invDtl.FK_UnitID = frm.SelectedUnitID;
                                }
                                else
                                {
                                    _invDtl.FK_UnitID = null;
                                }
                                if (GlobalFunctions.blnMultiRate && frm.SelectedMultiRateID != 0) // MultiRate Popup
                                {
                                    _invDtl.FK_RateID = frm.SelectedMultiRateID;
                                }
                                else
                                {
                                    _invDtl.FK_RateID = null;
                                }
                                if (GlobalFunctions.blnUserType1)
                                {
                                    dgComponentDetails.CurrentCell = dgComponentDetails.CurrentRow.Cells[col_UserType1.Name];
                                    return;
                                }
                                if (GlobalFunctions.blnUserType2)
                                {
                                    dgComponentDetails.CurrentCell = dgComponentDetails.CurrentRow.Cells[col_UserType2.Name];
                                    return;
                                }
                                if (GlobalFunctions.blnUserType3)
                                {
                                    dgComponentDetails.CurrentCell = dgComponentDetails.CurrentRow.Cells[col_UserType3.Name];
                                    return;
                                }
                                if (GlobalFunctions.blnUserType4)
                                {
                                    dgComponentDetails.CurrentCell = dgComponentDetails.CurrentRow.Cells[col_UserType4.Name];
                                    return;
                                }
                                if (GlobalFunctions.blnItemNote)
                                {
                                    dgComponentDetails.CurrentCell = dgComponentDetails.CurrentRow.Cells[col_ItemNote.Name];
                                    return;
                                }
                                if (blnExpression && _invDtl.FK_UnitID != null)
                                {
                                    BillofMaterialComponentDTL dTL = _invDtl as BillofMaterialComponentDTL;
                                    if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                                    dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                                    ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                                }
                                dgComponentDetails.CurrentCell = dgComponentDetails.CurrentRow.Cells[col_Qty.Name];
                                SelectProductDetails(getCurrent());
                                CalcRowAmount();
                                CalcGrand();
                            }
                            #endregion
                        }
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
                else
                {
                    ResourceSearchView frm = new ResourceSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        dtl.FK_ResourceID = frm.selectedResouceID;
                        dtl.ProductCode = frm.selectedResourceCode;
                        dtl.ProductName = frm.selectedResourceName;
                        dtl.FK_UnitID = frm.selectedResouceID; //Unit id is resource id
                        dtl.Rate = frm.selectedResourceRate;
                        LoadResourceUnits(dgComponentDetails.CurrentRow, col_Unit, dtl.FK_UnitID.ToInt32());
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
            }

        }
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dgComponentDetails.MoveForward();
            }
        }
        void cb_Validating(object sender, CancelEventArgs e)
        {
            // Create New Product If Not Exist
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (dgComponentDetails.LastKey == Keys.Enter)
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
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgComponentDetails.NotifyCurrentCellDirty(true);
            }
        }
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {

                BillofMaterialComponentDTL pdtl = getCurrent();
                if (pdtl == null) { return; }
                if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType1.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType1(cb.Text);
                        }
                        dgComponentDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType2.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType2(cb.Text);
                        }
                        dgComponentDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType3.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType3(cb.Text);
                        }
                        dgComponentDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType4.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType4(cb.Text);
                        }
                        dgComponentDetails.CurrentCell.Value = cb.Text;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        private void dgComponentDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        private void dgComponentDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgComponentDetails.CurrentCell.Value == null) { return; }
                BillofMaterialComponentDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    if (pdtl.Amount == 0) { }
                    if (pdtl.Qty == 0 && pdtl.Rate == 0)
                    {
                        pdtl.Amount = 0;
                    }
                    else if (pdtl.Qty == 0)
                    {
                        pdtl.Qty = pdtl.Amount / pdtl.Rate;
                    }
                    else if (pdtl.Rate == 0)
                    {
                        pdtl.Rate = pdtl.Amount / pdtl.Qty;
                    }
                }

            }
            if (dgComponentDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType1.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType2.Name
                   || dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType3.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_UserType4.Name)
                {
                    if (GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_UserType
                        )
                    {
                        DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgComponentDetails.CurrentCell;
                        if (cb.Value != null)
                        {
                            SelectProductDetails(getCurrent());
                        }
                    }

                }
                else if(dgComponentDetails.CurrentCell.OwningColumn.Name == col_Unit.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_Batch.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_MultiRate.Name)
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgComponentDetails.CurrentCell;
                    if (cb.Value != null)
                    {
                        SelectProductDetails(getCurrent());
                    }
                }
            }
            CalcRowAmount();
            CalcGrand();
        }
        private void dgComponentDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            if (dgComponentDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgComponentDetails.BeginEdit(true);
            }
            if ((e.ColumnIndex == col_DepoBranchID.Index || e.ColumnIndex == col_Stage.Index ||
                    e.ColumnIndex == col_Machine.Index || e.ColumnIndex == col_Type.Index) &&
                    ValidatePreviousRowData(dgComponentDetails, e.RowIndex, e.ColumnIndex))
            {
                dgComponentDetails.NotifyCurrentCellDirty(true);
                dgComponentDetails.BeginEdit(false);
            }
        }
        private void dgComponentDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Rate.Name || dgComponentDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    e.Cancel = true;
                }

            }

        }
        private void dgComponentDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
            CalcGrand();
        }
        private void dgComponentDetails_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F2 && dgComponentDetails.CurrentCell.OwningColumn.Name == col_Expression.Name)
            {
                e.Handled = true;
                BillofMaterialComponentDTL dTL = getCurrent();
                if (dTL.FK_UnitID != null)
                {
                    if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                    dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                    ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                    CalcRowAmount();
                    CalcGrand();
                }
            }
        }
        private void dgComponentDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
        }
        private void dgComponentDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            dgComponentDetails.CurrentCell.Tag = dgComponentDetails.CurrentCell.Value;
        }

        #endregion

        #region Control Events

        private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                dgProductDetails.Focus();
                if(dgProductDetails.Rows.Count > 0)
                    dgProductDetails.CurrentCell = dgProductDetails.Rows[0].Cells[col_Bund_DepoBranchID.Index];
            }
        }

        #endregion
    }
}
