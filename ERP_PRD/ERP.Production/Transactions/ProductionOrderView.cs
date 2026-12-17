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

namespace atACC.Production.Transactions
{
    public partial class ProductionOrderView : SearchFormBase2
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
        ProductionOrderHDR entProductionOrderHDR;
        ProductionOrderHDR entOldProductionOrderHDR;
        List<ProductionOrderProductDTL> entProductionOrderProductDTLs;
        List<ProductionOrderProductDTL> entOldProductionOrderProductDTLs;
        List<ProductionOrderComponentDTL> entProductionOrderComponentDTLs;
        List<ProductionOrderComponentDTL> entOldProductionOrderComponentDTLs;
        List<ProductionOrderAnalysisDTL> entProductionOrderAnalysisDTLs;
        List<ProductionOrderAnalysisDTL> entOldProductionOrderAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        int iCurrencyID, iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseAccount;
        string NumberFormat;
        string sQtyFormat;
        string sKeyChar = "";
        private bool blnBlockGrid = false;
        ENMVMTTransactionType transType;
        bool onLoad = false;
        List<BillofMaterialHDR> billofMaterialHDRs;
        List<ProductionStage> entStages;
        List<ProductionMachine> entMachines;
        List<Branch> entdepoBranches;
        bool blnExpression = false;
        #endregion

        #region Constructor
        public ProductionOrderView()
        {
            InitializeComponent();
            dgProductDetails.sGridID = "3C310876-EA50-4F64-A26D-1461014B484E";
            dgComponentDetails.sGridID = "54C130D6-B4C7-44C9-A898-097FF744C299";
            db = atContext2.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper2();
            localSett = new atLocalSettings();
            iContextID = (int)EnContextID.PRD_ProductionOrderView;
            transType = ENMVMTTransactionType.ProductionOrder;
            bindProductionOrderComponentDTL.AddingNew += new AddingNewEventHandler(bindProductionOrderComponentDTL_AddingNew);
            bindProductionOrderProductDTL.AddingNew += BindProductionOrderProductDTL_AddingNew;            
        }
        private void BindProductionOrderProductDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgProductDetails.Rows.Count == bindProductionOrderProductDTL.Count)
            {
                bindProductionOrderProductDTL.RemoveAt(bindProductionOrderProductDTL.Count - 1);
            }
        }
        void bindProductionOrderComponentDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgComponentDetails.Rows.Count == bindProductionOrderComponentDTL.Count)
            {
                bindProductionOrderComponentDTL.RemoveAt(bindProductionOrderComponentDTL.Count - 1);
            }

        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext2.CreateContext();
            List<UpDownData> _Vouchers = db.ProductionOrderHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext2.CreateContext();
            int _id = db.ProductionOrderHDRs
                .Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        override public void ReLoadData(int ProductionOrderHDRID)
        {
            db = atContext2.CreateContext();

            entProductionOrderHDR = db.ProductionOrderHDRs.Where(x => x.id == ProductionOrderHDRID).SingleOrDefault();
            if(entProductionOrderHDR != null)
            {
                

                NewRecord = false;
                onLoad = true;

                #region Add Inactive
                #region BOM
                if (billofMaterialHDRs.Where(x => x.id == entProductionOrderHDR.FK_BillofMaterialHDRID).ToList().Count == 0)
                {
                    BillofMaterialHDR _BOM = new BillofMaterialHDR();
                    _BOM = db.BillofMaterialHDRs.Where(x => x.id == entProductionOrderHDR.FK_BillofMaterialHDRID).SingleOrDefault();
                    billofMaterialHDRs.Add(_BOM); onLoad = true;
                    objLib.fnFillCombo(ref CmbBOM, billofMaterialHDRs, "Name", "id");
                }
                #endregion
                #endregion

                txtVoucherNo.Text = entProductionOrderHDR.VoucherNo;
                dtVoucherDate.Value = entProductionOrderHDR.VoucherDate.Value;
                txtDueDays.Value = entProductionOrderHDR.DueDays.Value;
                txtRemarks.Text = entProductionOrderHDR.Remarks;                
                CmbBOM.SelectedValue = entProductionOrderHDR.FK_BillofMaterialHDRID;
                if (entProductionOrderHDR.Cancelled.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblStatus.Visible = true;
                    EditButton.Visible = SaveButton.Visible = false;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    EditButton.Visible = SaveButton.Visible = true;
                }

                //ProductDTLs               
                var CurrentProductDtl = (from pdtl in db.ProductionOrderProductDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_ProductionOrderHDRID == entProductionOrderHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentProductDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                });
                entProductionOrderProductDTLs = CurrentProductDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                entOldProductionOrderProductDTLs = new List<ProductionOrderProductDTL>(entProductionOrderProductDTLs);
                BindProductGrid();
                foreach (DataGridViewRow dvRow in dgProductDetails.Rows)
                {
                    ProductionOrderProductDTL dtl = (ProductionOrderProductDTL)dvRow.DataBoundItem;
                    if (dtl != null && dtl.FK_ProductID != null)
                    {
                        if (blnExpression)
                        {
                            dtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_ProductionOrderProductDTLID == dtl.id).ToList();
                        }
                        #region Add Inactive
                        #region depot
                        if (dtl.FK_DepoBranchID != null && entdepoBranches.Where(x => x.id == dtl.FK_DepoBranchID).ToList().Count == 0)
                        {
                            Branch _Depot = new Branch();
                            _Depot = db.Branches.Where(x => x.id == dtl.FK_DepoBranchID).SingleOrDefault();
                            entdepoBranches.Add(_Depot);
                            objLib.fnFillCombo(ref col_DepoBranchID, new List<Branch>(entdepoBranches), "Name", "id");
                        }
                        #endregion
                        #endregion
                        LoadGridCombosRowWise(dgProductDetails, dvRow, dtl.FK_ProductID.toInt32());                        
                    }
                }
                LoadProductGridFullSerialNo();


                //ComponentDTLs
                var CurrentDtl = (from pdtl in db.ProductionOrderComponentDTLs                                  
                                  where pdtl.FK_ProductionOrderHDRID == entProductionOrderHDR.id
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
                        }
                    }
                    else
                    {
                        ProductionResource res = db.ProductionResources.Where(y => y.id == x.pdtl.FK_ResourceID).SingleOrDefault();
                        if(res != null)
                        {
                            x.pdtl.ProductCode = res.Code;
                            x.pdtl.ProductName = res.Name;
                            x.pdtl.FK_UnitID = res.id;
                        }
                    }
                });
                entProductionOrderComponentDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                entOldProductionOrderComponentDTLs = new List<ProductionOrderComponentDTL>(entProductionOrderComponentDTLs);               
                BindComponentGrid();
                foreach (DataGridViewRow dvRow in dgComponentDetails.Rows)
                {
                    ProductionOrderComponentDTL objDTL = (ProductionOrderComponentDTL)dvRow.DataBoundItem;
                    if (objDTL != null && (objDTL.FK_ProductID != null || objDTL.FK_ResourceID != null))
                    {
                        if (blnExpression)
                        {
                            objDTL.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_ProductionOrderComponentDTLID == objDTL.id).ToList();
                        }
                        #region Add Inactive
                        #region depot
                        if (objDTL.FK_DepoBranchID != null && entdepoBranches.Where(x => x.id == objDTL.FK_DepoBranchID).ToList().Count == 0)
                        {
                            Branch _Depot = new Branch();
                            _Depot = db.Branches.Where(x => x.id == objDTL.FK_DepoBranchID).SingleOrDefault();
                            entdepoBranches.Add(_Depot);
                            objLib.fnFillCombo(ref col_DepoBranchID, new List<Branch>(entdepoBranches), "Name", "id");
                        }
                        #endregion

                        #region Stage 
                        if (objDTL.FK_StageID != null && entStages.Where(x => x.id == objDTL.FK_StageID).ToList().Count == 0)
                        {
                            ProductionStage _Stage = new ProductionStage();
                            _Stage = db.ProductionStages.Where(x => x.id == objDTL.FK_StageID).SingleOrDefault();
                            entStages.Add(_Stage);
                            objLib.fnFillCombo(ref col_Stage, entStages, "Name", "id");
                        }
                        #endregion

                        #region Machine
                        if (objDTL.FK_MachineID != null && entMachines.Where(x => x.id == objDTL.FK_MachineID).ToList().Count == 0)
                        {
                            ProductionMachine _Machine = new ProductionMachine();
                            _Machine = db.ProductionMachines.Where(x => x.id == objDTL.FK_MachineID).SingleOrDefault();
                            entMachines.Add(_Machine);
                            objLib.fnFillCombo(ref col_Machine, entMachines, "Name", "id");
                        }
                        #endregion
                        #endregion

                        if (objDTL.FK_MVType == (int)ENMVBOMComponentType.Product)
                            LoadGridCombosRowWise(dgComponentDetails, dvRow, objDTL.FK_ProductID.toInt32());
                        else
                            LoadResourceUnits(dvRow, col_Unit, objDTL.FK_UnitID.ToInt32());
                    }
                }
                LoadFullSerialNo();
                CalcCost();
                CalcGrand();

                //Analysis
                entProductionOrderAnalysisDTLs = db.ProductionOrderAnalysisDTLs.Where(x => x.FK_ProductionOrderHDRID == entProductionOrderHDR.id).ToList();
                entOldProductionOrderAnalysisDTLs = new List<ProductionOrderAnalysisDTL>(entProductionOrderAnalysisDTLs);

                onLoad = false;
            }
            
        }
        public void ReloadDataFromBOM(int iBOMId)
        {
            BillofMaterialHDR bomHDR = db.BillofMaterialHDRs.Where(x => x.id == iBOMId).SingleOrDefault();
            if (bomHDR != null)
            {
                txtRemarks.Text = bomHDR.Remarks;

                //ProductDTLs      
                entProductionOrderProductDTLs = new List<ProductionOrderProductDTL>();
                entOldProductionOrderProductDTLs = new List<ProductionOrderProductDTL>();
                var CurrentProductDtl = (from pdtl in db.BillofMaterialProductDTLs
                                         join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                         where pdtl.FK_BillofMaterialHDRID == bomHDR.id
                                         orderby pdtl.SlNo
                                         select new { pdtl, prd }).ToList();
                CurrentProductDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.Rate = aniHelper.SelectRateFromProduct(x.pdtl, db, ENMVMTTransactionType.Sales, null);
                    x.pdtl.Amount = (x.pdtl.Rate ?? 0) * (x.pdtl.Qty ?? 0);

                    ProductionOrderProductDTL orderDTL = new ProductionOrderProductDTL();
                    x.pdtl.CopyTo(orderDTL);
                    if (blnExpression)
                    {
                        orderDTL.ExpressionValues = ANICommon.FillExpression(db, EnContextID.PRD_BillofMaterialsView,false, x.pdtl.id);
                    }
                    entProductionOrderProductDTLs.Add(orderDTL);
                });
                BindProductGrid();
                foreach (DataGridViewRow dvRow in dgProductDetails.Rows)
                {
                    ProductionOrderProductDTL dtl = (ProductionOrderProductDTL)dvRow.DataBoundItem;
                    if (dtl != null && dtl.FK_ProductID != null)
                    {
                        LoadGridCombosRowWise(dgProductDetails, dvRow, dtl.FK_ProductID.toInt32());
                    }
                }
                LoadProductGridFullSerialNo();


                //ComponentDTLs
                entProductionOrderComponentDTLs = new List<ProductionOrderComponentDTL>();
                entOldProductionOrderComponentDTLs = new List<ProductionOrderComponentDTL>();
                var CurrentDtl = (from pdtl in db.BillofMaterialComponentDTLs
                                  where pdtl.FK_BillofMaterialHDRID == bomHDR.id
                                  orderby pdtl.SlNo
                                  select new { pdtl }).ToList();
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

                            ProductionOrderComponentDTL orderDTL = new ProductionOrderComponentDTL();
                            x.pdtl.CopyTo(orderDTL);
                            if (blnExpression)
                            {
                                orderDTL.ExpressionValues = ANICommon.FillExpression(db, EnContextID.PRD_BillofMaterialsView, true, x.pdtl.id);
                            }
                            entProductionOrderComponentDTLs.Add(orderDTL);
                        }
                    }
                    else
                    {
                        ProductionResource res = db.ProductionResources.Where(y => y.id == x.pdtl.FK_ResourceID).SingleOrDefault();
                        if (res != null)
                        {
                            x.pdtl.ProductCode = res.Code;
                            x.pdtl.ProductName = res.Name;
                            x.pdtl.Rate = res.Rate;
                            x.pdtl.FK_UnitID = res.id;
                            x.pdtl.Amount = x.pdtl.Rate * (x.pdtl.Qty + (x.pdtl.AddnlQty ?? 0));

                            ProductionOrderComponentDTL orderDTL = new ProductionOrderComponentDTL();
                            x.pdtl.CopyTo(orderDTL);
                            entProductionOrderComponentDTLs.Add(orderDTL);
                        }
                    }
                });
                BindComponentGrid();
                foreach (DataGridViewRow dvRow in dgComponentDetails.Rows)
                {
                    ProductionOrderComponentDTL objDTL = (ProductionOrderComponentDTL)dvRow.DataBoundItem;
                    if (objDTL != null && (objDTL.FK_ProductID != null || objDTL.FK_ResourceID != null))
                    {
                        if (objDTL.FK_MVType == (int)ENMVBOMComponentType.Product)
                            LoadGridCombosRowWise(dgComponentDetails, dvRow, objDTL.FK_ProductID.toInt32());
                        else
                            LoadResourceUnits(dvRow, col_Unit, objDTL.FK_UnitID.ToInt32());
                    }
                }
                LoadFullSerialNo();

                CalcCost();
                CalcGrand();
            }
        }
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entProductionOrderHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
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
        private void GetSeqNo(string svno)
        {
            int iPurchaseTypeID = 0;
            int iDepoID = 0;
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)transType, iPurchaseTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);

        }
        private void ShowNewBatch(string BatchName)
        {
            ProductionOrderProductDTL dtl = getCurrentProductDtl();
            if (dtl != null)
            {
                int iProductID = dtl.FK_ProductID.toInt32();
                List<ProductBatch> entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == iProductID).ToList();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, dtl.FK_ProductID.toInt32(), BatchName);
                if (frmBatch.ShowDialog() == DialogResult.OK)
                {
                    iBatchID = frmBatch.BatchID;
                    ProductBatch pbatch = db.ProductBatches.Where(x => x.id == iBatchID).SingleOrDefault();
                    entProductBatches.Add(pbatch);
                    DataGridViewComboBoxCell _Batchcell = (dgProductDetails.CurrentCell as DataGridViewComboBoxCell);
                    _Batchcell.DataSource = entProductBatches;
                    dgProductDetails.CurrentCell.Value = iBatchID;
                }
            }
        }
        private void EditBatch(int BatchID)
        {
            ProductionOrderProductDTL dtl = getCurrentProductDtl();
            if (dtl != null)
            {
                int iProductID = dtl.FK_ProductID.toInt32();
                List<ProductBatch> entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == iProductID).ToList();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, dtl.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgProductDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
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
            foreach (var dtl in entProductionOrderProductDTLs)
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
                ProductionOrderProductDTL objDTL = (ProductionOrderProductDTL)dvRow.DataBoundItem;
                if (objDTL != null && objDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dgProductDetails, dvRow, objDTL.FK_ProductID.toInt32());
                }
            }


            foreach (var dtl in entProductionOrderComponentDTLs)
            {
                dtl.Qty *= dcMainNewQty / dcMainOldQty ;
                dtl.Amount = dtl.Rate * dtl.Qty;
            }
            BindComponentGrid();
            foreach (DataGridViewRow dvRow in dgComponentDetails.Rows)
            {
                ProductionOrderComponentDTL objDTL = (ProductionOrderComponentDTL)dvRow.DataBoundItem;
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
            decimal dcTotalCost = entProductionOrderComponentDTLs.Sum(x => x.Amount).ToDecimal();
            foreach (DataGridViewRow dr in dgProductDetails.Rows)
            {
                ProductionOrderProductDTL x = (ProductionOrderProductDTL)dr.DataBoundItem;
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
            ProductionOrderProductDTL productDtl = getCurrentProductDtl();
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
        private void SelectMainProductRate(ProductionOrderProductDTL productDtl)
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
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();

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
            onLoad = true;
            //BOM
            billofMaterialHDRs = db.BillofMaterialHDRs.Where(x=>x.Status == true).OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref CmbBOM, billofMaterialHDRs, "Name", "id");
            CmbBOM.SelectedIndex = -1;

            //ProductType
            List<MasterValue> entProductTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BOMProductType).ToList();
            objLib.fnFillCombo(ref col_Bund_Type,  entProductTypes, "Name", "id");

            //ComponentType
            List<MasterValue> entComponentTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BOMComponentType).ToList();
            objLib.fnFillCombo(ref col_Type, entComponentTypes, "Name", "id");

            //Depo
            int ibranchtype = (int)ENMVBranchType.Depot;
            entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == ibranchtype && x.Status == true).OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref col_Bund_DepoBranchID, entdepoBranches, "Name", "id");
            objLib.fnFillCombo(ref col_DepoBranchID, new List<Branch>(entdepoBranches), "Name", "id");

            //Stage
            entStages = db.ProductionStages.Where(x => x.Status == true).ToList();
            objLib.fnFillCombo(ref col_Stage, entStages, "Name", "id");

            //Machine
            entMachines = db.ProductionMachines.Where(x => x.Status == true).ToList();
            objLib.fnFillCombo(ref col_Machine, entMachines, "Name", "id");

            //Multirate
            List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
            onLoad = false;
        }
        private void CalcProductAmount()
        {
            ProductionOrderProductDTL productDtl = getCurrentProductDtl();
            if(productDtl != null)
            {
                productDtl.Amount = (productDtl.Rate ?? 0) * (productDtl.Qty ?? 0);                
                CalcCost();
            }
        }
        private void CalcRowAmount()
        {
            ProductionOrderComponentDTL dtl = getCurrent();
            if (dtl == null) { return; }
            dtl.Amount = dtl.Rate * (dtl.Qty + (dtl.AddnlQty ?? 0));
            CalcCost();
            dgProductDetails.Refresh();
        }
        private void ClearProductDetails()
        {
            entProductionOrderProductDTLs = new List<ProductionOrderProductDTL>();
            entProductionOrderProductDTLs.Add(new ProductionOrderProductDTL()
            {
                SlNo = 1,
                FK_MVType = (int)ENMVBOMProductType.Main,
                CostPerc = 100
            });
            if (iDefaultDepo > 0) entProductionOrderProductDTLs[0].FK_DepoBranchID = iDefaultDepo;
            entOldProductionOrderProductDTLs = new List<ProductionOrderProductDTL>(entProductionOrderProductDTLs);
        }
        private void ClearComponentDetails()
        {
            entProductionOrderComponentDTLs = new List<ProductionOrderComponentDTL>();
            entProductionOrderComponentDTLs.Add(new ProductionOrderComponentDTL()
            {
                SlNo = 1,
                FK_MVType = (int)ENMVBOMComponentType.Product                
            });
            if (iDefaultDepo > 0) entProductionOrderComponentDTLs[0].FK_DepoBranchID = iDefaultDepo;
            entOldProductionOrderComponentDTLs = new List<ProductionOrderComponentDTL>(entProductionOrderComponentDTLs);
        }
        private void Clear()
        {
            try
            {
                entProductionOrderHDR = new ProductionOrderHDR();
                entOldProductionOrderHDR = new ProductionOrderHDR();
                ClearProductDetails();
                ClearComponentDetails();
                entProductionOrderAnalysisDTLs = entOldProductionOrderAnalysisDTLs = new List<ProductionOrderAnalysisDTL>();
                entUserType1 = new List<UserType1>();
                entUserType2 = new List<UserType2>();
                entUserType3 = new List<UserType3>();
                entUserType4 = new List<UserType4>();
                
                lblStatus.Visible = false;
                SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                dgProductDetails.CurrentCell = null;
                dgComponentDetails.CurrentCell = null;
                
                CmbBOM.Focus();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            foreach (ProductionOrderAnalysisDTL dtl in entProductionOrderAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage / 100).ToDecimal();
            }
        }
        private void ApplyLoginUserSettings()
        {
            col_Bund_DepoBranchID.ReadOnly = GlobalFunctions.blnUsrLockDepot;
            col_DepoBranchID.ReadOnly = GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
            if (!GlobalFunctions.blnRateEdit)
            {
                col_Rate.ReadOnly = true;
            }
            else
            {
                if (GlobalFunctions.blnUsrLockRateEdit)
                {
                    col_Rate.ReadOnly = true;
                }
                else
                {
                    col_Rate.ReadOnly = false;
                }
            }
        }        
        private void CalcGrand()
        {
            if (entProductionOrderComponentDTLs.Count > 0)
            {
                lblTotQty.Value = entProductionOrderComponentDTLs.Sum(x => x.Qty + x.AddnlQty.ToDecimal()).ToDecimal();
                lblGrandTotal.Value = entProductionOrderComponentDTLs.Sum(x => x.Amount).ToDecimal();
            }
            if (entProductionOrderProductDTLs.Count > 0) 
            {
                lblProductsTotQty.Value = entProductionOrderProductDTLs.Sum(x => x.Qty).ToDecimal();
            }
        }
        private void SelectProductDetails(ProductionOrderComponentDTL dtl)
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
            ProductionOrderComponentDTL ProductionOrderComponentDTL = getCurrent();
            if (ProductionOrderComponentDTL != null)
            {
                prdToolTip.RefreshDetails(ProductionOrderComponentDTL.FK_ProductID.toInt32(), ProductionOrderComponentDTL.FK_BatchID, ProductionOrderComponentDTL.FK_UnitID, ProductionOrderComponentDTL.FK_RateID,
                    ProductionOrderComponentDTL.UserType1, ProductionOrderComponentDTL.UserType2, ProductionOrderComponentDTL.UserType3, ProductionOrderComponentDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales);
            }
        }
        private void RefreshProductGridProductInfo()
        {
            prdToolTip.initFields();
            ProductionOrderProductDTL ProductionOrderProductDTL = getCurrentProductDtl();
            if (ProductionOrderProductDTL != null)
            {
                prdToolTip.RefreshDetails(ProductionOrderProductDTL.FK_ProductID.toInt32(), ProductionOrderProductDTL.FK_BatchID, ProductionOrderProductDTL.FK_UnitID, ProductionOrderProductDTL.FK_RateID,
                    ProductionOrderProductDTL.UserType1, ProductionOrderProductDTL.UserType2, ProductionOrderProductDTL.UserType3, ProductionOrderProductDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + db.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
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
        #endregion

        #region Product Grid Methods
        private void BindProductGrid()
        {
            try
            {
                dgProductDetails.AutoGenerateColumns = false;
                bindProductionOrderProductDTL.DataSource = null;
                bindProductionOrderProductDTL.DataSource = entProductionOrderProductDTLs;
                dgProductDetails.DataSource = bindProductionOrderProductDTL;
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
            if (!bindProductionOrderProductDTL.AllowNew) { return; }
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
        private ProductionOrderProductDTL getCurrentProductDtl()
        {
            try
            {
                if (dgProductDetails.CurrentRow != null)
                {
                    ProductionOrderProductDTL dtl = (ProductionOrderProductDTL)dgProductDetails.CurrentRow.DataBoundItem;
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
                ProductionOrderProductDTL dtl = getCurrentProductDtl();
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
                ProductionOrderProductDTL dTL = getCurrentProductDtl();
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
            ProductionOrderProductDTL dtl = getCurrentProductDtl();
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
                dtl.Rate = (dtl.Cost ?? 0) + (dtl.Cost ?? 0) * dtl.ProfitPerc / 100;
            }
            CalcProductAmount();
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name && 
                entProductionOrderComponentDTLs.Count > 0 &&
                dtl.FK_MVType == (int)ENMVBOMProductType.Main)
            {
                decimal dcOldQty = (dgProductDetails.CurrentCell.Tag ?? 0).ToString2().ToDecimal();
                decimal dcNewQty = (dgProductDetails.CurrentCell.Value ?? 0).ToString2().ToDecimal();
                if (dcOldQty != 0 && dcOldQty != dcNewQty)
                {
                    UpdateComponentsQty(dcOldQty, dcNewQty);
                }
            }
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
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dgProductDetails.MoveForward();
            }
        }
        private void cbProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Bund_Batch.Name)
            {
                if (e.KeyCode == Keys.F5)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnPurchaseInvoice))
                        {
                            ShowNewBatch(cb.Text);
                        }
                    }
                    else
                    {
                        if (cb.SelectedValue != null)
                            EditBatch(cb.SelectedValue.ToString().ToInt32());
                    }
                }
            }
        }
        void cbProduct_Validated(object sender, EventArgs e)
        {
            try
            {

                if (dgProductDetails.CurrentRow == null) { return; }
                ProductionOrderProductDTL bHdr = (ProductionOrderProductDTL)dgProductDetails.CurrentRow.DataBoundItem;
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
                ProductionOrderProductDTL dtl = getCurrentProductDtl();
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
                            ProductionOrderProductDTL dTL = _invDtl as ProductionOrderProductDTL;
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
            if (!bindProductionOrderComponentDTL.AllowNew) { return; }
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
        private ProductionOrderComponentDTL getCurrent()
        {
            try
            {

                if (dgComponentDetails.CurrentRow != null)
                {
                    ProductionOrderComponentDTL ProductionOrderComponentDTL = (ProductionOrderComponentDTL)dgComponentDetails.CurrentRow.DataBoundItem;
                    return ProductionOrderComponentDTL;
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
                bindProductionOrderComponentDTL.DataSource = null;
                bindProductionOrderComponentDTL.DataSource = entProductionOrderComponentDTLs;
                dgComponentDetails.DataSource = bindProductionOrderComponentDTL;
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
                entProductionOrderComponentDTLs = db.ProductionOrderComponentDTLs.Where("1=2").ToList();
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                col_Bund_Barcode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                col_Stage.Visible = db.ProductionStages.Any();
                col_Machine.Visible = db.ProductionMachines.Any();
                col_AddnlQty.Visible = GlobalFunctions.blnAdditionalQtyInProduction;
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
                lblProductsTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;
                txtDueDays.Format = NumberFormat;
                col_Bund_Barcode.DefaultCellStyle = col_BCode.DefaultCellStyle;
                col_Bund_Amount.DefaultCellStyle = col_Amount.DefaultCellStyle;
                col_Bund_Qty.DefaultCellStyle = col_Qty.DefaultCellStyle;
                col_Bund_Rate.DefaultCellStyle = col_Rate.DefaultCellStyle;
                col_Bund_Cost.DefaultCellStyle = col_Rate.DefaultCellStyle;
                col_Bund_CostPerc.DefaultCellStyle.Format = col_Rate.DefaultCellStyle.Format;
                col_Bund_ProfitPerc.DefaultCellStyle = col_Rate.DefaultCellStyle;

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void DeleteInvoice()
        {
            foreach (ProductionOrderProductDTL dtl in entProductionOrderProductDTLs)
            {
                if (dtl.FK_ProductID != null)
                {
                    if (blnExpression)
                    {
                        DeleteExpressionValues(dtl);
                    }
                    db.ProductionOrderProductDTLs.DeleteObject(dtl);
                }
            }
            foreach (ProductionOrderComponentDTL dtl in entProductionOrderComponentDTLs)
            {
                if (dtl.FK_ProductID != null || dtl.FK_ResourceID != null)
                {
                    if (blnExpression)
                    {
                        DeleteExpressionValues(dtl);
                    }
                    db.ProductionOrderComponentDTLs.DeleteObject(dtl);
                }
            }
            foreach (ProductionOrderAnalysisDTL productionOrderAnalysis in entProductionOrderAnalysisDTLs)
            {
                db.ProductionOrderAnalysisDTLs.DeleteObject(productionOrderAnalysis);
            }
            db.ProductionOrderHDRs.DeleteObject(entProductionOrderHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entProductionOrderHDR.Cancelled = true;
            db.ObjectStateManager.ChangeObjectState(entProductionOrderHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void FillProduct(int _ProductID)
        {
            ProductionOrderComponentDTL pdtl = getCurrent();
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
                ProductionOrderComponentDTL dtl = getCurrent();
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
                ProductionOrderProductDTL dtl = getCurrentProductDtl();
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
        private void DeleteExpressionValues(ProductionOrderProductDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_ProductionOrderProductDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        private void DeleteExpressionValues(ProductionOrderComponentDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_ProductionOrderComponentDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        #endregion

        #region Form Events
        private void ProductionOrderView_atInitialise()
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
        private void ProductionOrderView_atNewClick(object source)
        {
            try
            {                
                PopulateCombos();
                Clear();
                GetSeqNo("");
                BindProductGrid();
                BindComponentGrid();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.New);

            }
        }
        private void ProductionOrderView_atAfterInitialise()
        {
            NewClick();
        }
        private bool ProductionOrderView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (CmbBOM.SelectedValue == null) { errProvider.SetError(CmbBOM, MessageKeys.MsgBillOfMaterialMustBeSelected); return false; }                
                if (entProductionOrderProductDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(CmbBOM, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgProductDetails.Focus(); return false; }
                if (entProductionOrderComponentDTLs.Where(x => x.FK_ProductID != null || x.FK_ResourceID != null).ToList().Count <= 0) { errProvider.SetError(CmbBOM, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgComponentDetails.Focus(); return false; }
                if(entProductionOrderProductDTLs.Sum(x=> x.CostPerc) != 100) { errProvider.SetError(CmbBOM, MessageKeys.MsgTotalCostPercentageMustBeEqualTo100); dgProductDetails.Focus();return false; }

                foreach (DataGridViewRow drow in dgProductDetails.Rows)
                {
                    ProductionOrderProductDTL dtl = (ProductionOrderProductDTL)drow.DataBoundItem;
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
                    ProductionOrderComponentDTL dtl = (ProductionOrderComponentDTL)drow.DataBoundItem;
                    if (dtl != null && (dtl.FK_ProductID != null || dtl.FK_ResourceID != null))
                    {                        
                        if ((dtl.Qty.ToDecimal() + dtl.AddnlQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgComponentDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }

                        #region Negative Stock
                        if (dtl.FK_MVType == (int)ENMVBOMComponentType.Product && dtl.FK_ProductID != null)
                        {
                            try
                            {
                                decimal? dcmOldQty = 0;
                                if (!NewRecord)
                                {
                                    using (atACCContextEntities2 db2 = atContext2.CreateContext())
                                    {
                                        var OldDTL = db2.ProductionOrderComponentDTLs.Where(x => x.id == dtl.id).SingleOrDefault();
                                        if (OldDTL != null)
                                        {
                                            decimal? dcmCF = aniHelper.GetUnitCF(db2, OldDTL.FK_ProductID, OldDTL.FK_UnitID);
                                            dcmOldQty = ((OldDTL.Qty ?? 0) + (OldDTL.AddnlQty ?? 0)) * dcmCF;

                                        }
                                    }
                                }
                                dtl.FreeQty = dtl.AddnlQty;
                                aniHelper.ValidateNegetiveStock(dtl, NewRecord, dtl.FK_DepoBranchID.ToInt32(), dcmOldQty);
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message != "")
                                {
                                    drow.ErrorText = ex.Message;
                                    dgComponentDetails.CurrentCell = drow.Cells[col_Qty.Name];
                                    return false;
                                }
                            }
                        }
                        #endregion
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
        private bool ProductionOrderView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext2.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }
                
                #region Saving ProductionOrder  Hdr Entity
                entProductionOrderHDR.ContextID = iContextID;
                entProductionOrderHDR.LocationID = GlobalFunctions.LoginLocationID;
                entProductionOrderHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entProductionOrderHDR.VoucherNo = txtVoucherNo.Text;
                entProductionOrderHDR.VoucherDate = dtVoucherDate.Value;
                entProductionOrderHDR.DueDays = txtDueDays.Value;
                entProductionOrderHDR.Remarks = txtRemarks.Text;
                entProductionOrderHDR.FK_BillofMaterialHDRID = CmbBOM.SelectedValue.ToInt32();
                entProductionOrderHDR.Sanctioned = true;
                entProductionOrderHDR.GrandTotal = lblGrandTotal.Value;
                entProductionOrderHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                if (NewRecord)
                {
                    db.ProductionOrderHDRs.AddObject(entProductionOrderHDR);                    
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entProductionOrderHDR, System.Data.EntityState.Modified);                    
                }
                #endregion

                #region Removing Deleted Product Grid Items
                var a1 = entOldProductionOrderProductDTLs.Select(x => new { id = x.id });
                var a2 = entProductionOrderProductDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ProductionOrderProductDTL delItem = entOldProductionOrderProductDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.ProductionOrderProductDTLs.DeleteObject(delItem);
                    entProductionOrderProductDTLs.Remove(delItem);
                }
                #endregion

                #region Adding or Updating ProductionOrderProductDTLs
                int iRowNo = 0;
                foreach (ProductionOrderProductDTL dtl in bindProductionOrderProductDTL.List)
                {
                    if (dtl.FK_ProductID != null)
                    {
                        dtl.FK_ProductionOrderHDRID = entProductionOrderHDR.id;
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
                        if (db.ProductionOrderProductDTLs.Where(x => x.id == dtl.id).ToList().Count == 0)
                        {
                            db.ProductionOrderProductDTLs.AddObject(dtl);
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
                                        FK_ProductionOrderProductDTLID = dtl.id,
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
                var b1 = entOldProductionOrderComponentDTLs.Select(x => new { id = x.id });
                var b2 = entProductionOrderComponentDTLs.Select(y => new { id = y.id });
                var deletedCompItems = b1.Except(b2);
                foreach (var deletedItem in deletedCompItems)
                {
                    ProductionOrderComponentDTL delItem = entOldProductionOrderComponentDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.ProductionOrderComponentDTLs.DeleteObject(delItem);
                    entProductionOrderComponentDTLs.Remove(delItem);
                }
                #endregion

                #region Adding or Updating ProductionOrderComponentDTLs
                foreach (ProductionOrderComponentDTL dtl in bindProductionOrderComponentDTL.List)
                {
                    if (dtl.FK_ProductID != null || dtl.FK_ResourceID != null)
                    {
                        dtl.FK_ProductionOrderHDRID = entProductionOrderHDR.id;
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
                        if (db.ProductionOrderComponentDTLs.Where(x => x.id == dtl.id).ToList().Count == 0)
                        {
                            db.ProductionOrderComponentDTLs.AddObject(dtl);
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
                                        FK_ProductionOrderComponentDTLID = dtl.id,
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

                #region Removing Grid Items of Analysis
                var an1 = entOldProductionOrderAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entProductionOrderAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ProductionOrderAnalysisDTL andelItem = entOldProductionOrderAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ProductionOrderAnalysisDTLs.DeleteObject(andelItem);
                    entProductionOrderAnalysisDTLs.Remove(andelItem);
                }
                #endregion

                #region Adding or Updating of Analysis
                foreach (ProductionOrderAnalysisDTL anlysisdtl in entProductionOrderAnalysisDTLs)
                {
                    anlysisdtl.FK_ProductionOrderHDRID = entProductionOrderHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ProductionOrderAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ProductionOrderAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_ProductionOrderVoucherNo"))
                    {
                        return ProductionOrderView_atSaveClick(source, e);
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
        private void ProductionOrderView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = db.ProductionOrderHDRs.Select(x => new { x.id, x.VoucherNo }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool ProductionOrderView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                Clear();                
                var vPO = new { id = 0, VoucherNo = string.Empty };
                ReLoadData(e.GetSelectedEntity().Cast(vPO).id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.AfterSearch);
            }
            return true;
        }
        private bool ProductionOrderView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    CancelInvoice();
                }
                else
                {
                    DeleteInvoice();
                }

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
        private void ProductionOrderView_atAfterDelete(object source)
        {
            NewClick();
        }
        private bool ProductionOrderView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entProductionOrderHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show(MessageKeys.MsgYouCannotEditTransactionsOfOtherBranch);
                return false;
            }
            blnBlockGrid = false;
            return true;
        }
        private void ProductionOrderView_Shown(object sender, EventArgs e)
        {
            dgProductDetails.CurrentCell = null;
            dgComponentDetails.CurrentCell = null;
        }
        private void ProductionOrderView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        private bool ProductionOrderView_atPrint(object source)
        {

            if (entProductionOrderHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Production Order", entProductionOrderHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private void ProductionOrderView_KeyDown(object sender, KeyEventArgs e)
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
                            ProductionOrderComponentDTL dtl = getCurrent();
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
                ProductionOrderComponentDTL dtl = getCurrent();
                if (dtl.FK_MVType == null)
                {
                    dgComponentDetails.CurrentRow.ErrorText = MessageKeys.MsgTypeMustBeSpecified;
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
                        dgComponentDetails.CurrentRow.ErrorText = MessageKeys.MsgDepoMustbeSelected;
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
                                    ProductionOrderComponentDTL dTL = _invDtl as ProductionOrderComponentDTL;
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

                ProductionOrderComponentDTL pdtl = getCurrent();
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
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Type.Name)
            {
                ProductionOrderComponentDTL pdtl = getCurrent();
                if (pdtl.FK_MVType == (int)ENMVBOMComponentType.Product)
                    pdtl.FK_ResourceID = null;
                else
                    pdtl.FK_ProductID = null;
            }
            if (dgComponentDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgComponentDetails.CurrentCell.Value == null) { return; }
                ProductionOrderComponentDTL pdtl = getCurrent();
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
                ProductionOrderComponentDTL dTL = getCurrent();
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

        private void CmbBOM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (onLoad) return;
            Clear();
            ReloadDataFromBOM(CmbBOM.SelectedValue.ToInt32());            
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                ProductionOrderAnalysisView frm = new ProductionOrderAnalysisView(entProductionOrderAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                }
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
