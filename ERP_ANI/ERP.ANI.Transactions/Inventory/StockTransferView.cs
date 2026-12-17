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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Security.AccessControl;

namespace atACC.ANI.Transactions
{
    public partial class StockTransferView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
		CommonLibClasses objLib;
		ANIHelper aniHelper;
        SqlHelper sqlHelper;
        atLocalSettings localSett;
		ENMVMTTransactionType transType;

        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;

		StockTransferHDR entStockTransferHDR;
        List<StockTransferDTL> entStockTransferDTLs;
        List<StockTransferDTL> entOldStockTransferDTLs;
		List<StockTransferAnalysisDTL> entStockTransferAnalysisDTLs;
		List<StockTransferAnalysisDTL> entOldStockTransferAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        SerializationHelper _serHelper;
        int iCurrencyID, iDefaultDepo;
        string NumberFormat;
        string sQtyFormat;
		string sKeyChar = "";
        private bool blnBlockGrid = false;
        bool blnNewStockRecept;
        StockReceiveHDR entStockReceiveHDR;
        List<StockReceiveDTL> stockReceiveDTLs;
        #endregion

        #region Constructor
        public StockTransferView()
        {
            InitializeComponent();
            dgDetails.sGridID = "98294895-2B7B-4A72-97EB-E2D850146D46";
            db = atContext.CreateContext();
            _serHelper = new SerializationHelper();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_StockTransferView;
			transType = ENMVMTTransactionType.StockTransfer;
            bindStockTransferDTL.AddingNew += new AddingNewEventHandler(bindStockTransferDTL_AddingNew);
            localSett = new atLocalSettings();
            ToolStripMenuItem mnuImport = new ToolStripMenuItem();
            mnuImport.BackColor = Color.White;
            mnuImport.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuImport.Text = "Import";
            mnuImport.Image = Properties.Resources.Import;
            mnuImport.Click += new EventHandler(mnuImport_Click);
            ShareMenu.Items.Add(mnuImport);

            ToolStripMenuItem mnuExport = new ToolStripMenuItem();
            mnuExport.BackColor = Color.White;
            mnuExport.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuExport.Text = "Export";
            mnuExport.Image = Properties.Resources.Export;
            mnuExport.Click += new EventHandler(mnuExport_Click);
            ShareMenu.Items.Add(mnuExport);
        }
        void mnuExport_Click(object sender, EventArgs e)
        {
            ExportTransfer();
        }
        void mnuImport_Click(object sender, EventArgs e)
        {
            ImportTransfer();
        }
        void bindStockTransferDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindStockTransferDTL.Count)
            {
                bindStockTransferDTL.RemoveAt(bindStockTransferDTL.Count - 1);
            }

        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.StockTransferHDRs
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .OrderByDescending(x => x.id)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0){ txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.StockTransferHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int StockTransferHDRID)
        {
                db = atContext.CreateContext();
                
                entStockTransferHDR = db.StockTransferHDRs.Where(x => x.id == StockTransferHDRID).SingleOrDefault();
            if (entStockTransferHDR != null)
            {
                NewRecord = false;
                txtVoucherNo.Text = entStockTransferHDR.VoucherNo;
                dtVoucherDate.Value = entStockTransferHDR.VoucherDate.Value;               
                txtRemarks.Text = entStockTransferHDR.Remarks;
                cmbFromDepo.SelectedValue = entStockTransferHDR.FK_FromDepoID;
				cmbToDepo.SelectedValue = entStockTransferHDR.FK_ToDepoID;
				cmbTransferedBy.SelectedValue = entStockTransferHDR.FK_TransferedBy;
                StockReceiveHDR stockReceiveHDR = db.StockReceiveHDRs.SingleOrDefault(x => x.FK_StockTransferHDRID == entStockTransferHDR.id);
                if (entStockTransferHDR.Cancelled.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblStatus.Visible = true;
                    //SaveButton.Visible = EditButton.Visible = false;
                }
                else if (stockReceiveHDR != null)
                {
                    lblStatus.Text = "Received : " + stockReceiveHDR.VoucherNo;
                    lblStatus.Visible = true;
                }                
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    //SaveButton.Visible = EditButton.Visible = true;
                }

                txtRemarks.Text = entStockTransferHDR.Remarks;
                var CurrentDtl = (from pdtl in db.StockTransferDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_StockTransferHDRID == entStockTransferHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                });
                entStockTransferDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldStockTransferDTLs = new List<StockTransferDTL>(entStockTransferDTLs);
				entStockTransferAnalysisDTLs = db.StockTransferAnalysisDTLs.Where(x => x.FK_StockTransferHDRID == entStockTransferHDR.id).ToList();
				entOldStockTransferAnalysisDTLs = new List<StockTransferAnalysisDTL>(entStockTransferAnalysisDTLs);
                
                BindGrid();
                foreach (DataGridViewRow dvRow in dgDetails.Rows)
                {
                    StockTransferDTL objDTL = (StockTransferDTL)dvRow.DataBoundItem;
                    if (objDTL != null && objDTL.FK_ProductID != null)
                    {
                        LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                        objDTL.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.StockTransfer, objDTL.FK_ProductID, entStockTransferHDR.id, objDTL.id);
                    }
                }
                CalcGrand();
                LoadFullSerialNo();
            }
        }
        #endregion

        #region Private Methods
        private void CreateStockReceipt()
        {
            //HDR
            blnNewStockRecept = false;
            int toDepoBranchID = GlobalFunctions.GetBranchIdFromDepoId(db, cmbToDepo.SelectedValue.ToInt32());
            entStockReceiveHDR = db.StockReceiveHDRs.Where(x => x.FK_StockTransferHDRID == entStockTransferHDR.id).FirstOrDefault();
            if(entStockReceiveHDR == null)
            {
                blnNewStockRecept = true;
                entStockReceiveHDR = new StockReceiveHDR();
                
            }
            entStockReceiveHDR.ContextID = iContextID;
            entStockReceiveHDR.LocationID = toDepoBranchID;
            entStockReceiveHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entStockReceiveHDR.VoucherNo = txtVoucherNo.Text;
            entStockReceiveHDR.VoucherDate = dtVoucherDate.Value;
            entStockReceiveHDR.Remarks = txtRemarks.Text;
            entStockReceiveHDR.FK_FromDepoID = cmbFromDepo.SelectedValue.ToString2().ToInt32();
            entStockReceiveHDR.FK_ToDepoID = cmbToDepo.SelectedValue.ToString2().ToInt32();
            entStockReceiveHDR.FK_DepoBranchID = entStockReceiveHDR.FK_ToDepoID;   // For Inventory Update
            entStockReceiveHDR.FK_ReceivedBy = cmbTransferedBy.SelectedValue.ToString2().ToInt32();
            entStockReceiveHDR.GrandTotal = lblGrandTotal.Value;
            entStockReceiveHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entStockReceiveHDR.FK_StockTransferHDRID = entStockTransferHDR.id;
            entStockReceiveHDR.RecordStatus = false;

            if (blnNewStockRecept)
            {
                db.StockReceiveHDRs.AddObject(entStockReceiveHDR);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entStockReceiveHDR, System.Data.EntityState.Modified);
            }

            //DTL
            #region Removing Deleted Grid Items

            foreach (var deletedItem in db.StockReceiveDTLs.Where(x=> x.FK_StockReceiveHDRID == entStockReceiveHDR.id).ToList())
            {
                db.StockReceiveDTLs.DeleteObject(deletedItem);
                aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.StockReceive, entStockReceiveHDR, deletedItem);
            }
            #endregion
            #region Adding or Updating StockReceiveDTLs
            stockReceiveDTLs = new List<StockReceiveDTL>();
            foreach (StockTransferDTL stockTransferDTL in bindStockTransferDTL.List)
            {
                if (stockTransferDTL.FK_ProductID != null)
                {
                    StockReceiveDTL stockReceiveDTL = new StockReceiveDTL();
                    stockTransferDTL.CopyTo(stockReceiveDTL);
                    stockReceiveDTL.FK_StockReceiveHDRID = entStockReceiveHDR.id;
                    stockReceiveDTL.LocationID = entStockReceiveHDR.LocationID;
                    db.StockReceiveDTLs.AddObject(stockReceiveDTL);
                    aniHelper.SaveInventory(ref db, ENMVMTTransactionType.StockReceive, entStockReceiveHDR, stockReceiveDTL);
                    stockReceiveDTLs.Add(stockReceiveDTL);
                }
            }
            #endregion

            #region Removing Grid Items of Analysis

            foreach (var andeletedItem in db.StockReceiveAnalysisDTLs.Where(x=> x.FK_StockReceiveHDRID == entStockReceiveHDR.id))
            {
                db.StockReceiveAnalysisDTLs.DeleteObject(andeletedItem);                
            }
            #endregion
            #region Adding or Updating of Analysis
            foreach (StockTransferAnalysisDTL anlysisdtl in entStockTransferAnalysisDTLs)
            {
                StockReceiveAnalysisDTL stockReceiveAnalysisDTL = new StockReceiveAnalysisDTL();
                anlysisdtl.CopyTo(stockReceiveAnalysisDTL);
                stockReceiveAnalysisDTL.FK_StockReceiveHDRID = entStockReceiveHDR.id;
                stockReceiveAnalysisDTL.LocationID = entStockReceiveHDR.LocationID;
                db.StockReceiveAnalysisDTLs.AddObject(stockReceiveAnalysisDTL);
            }
            #endregion

            #region Serial Number Validation
            if (GlobalFunctions.blnSerialNumberTracking)
            {
                //List<GridData> _griddata = entStockTransferDTLs.Select(x => new GridData
                //{
                //    FK_ProductID = x.FK_ProductID,
                //    SlNo = x.SlNo,
                //    ProductName = x.ProductName,
                //    SerialNumbers = x.SerialNumbers,
                //    TransactionID = entStockReceiveHDR.id,
                //    TransactionDTLID = x.id,
                //    Qty = x.Qty,
                //    FQty = x.FreeQty
                //}
                //).ToList();
                //SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.StockReceive);
            }
            #endregion
            
            #region Edit Unlock
            if (!blnNewStockRecept)
            {
                aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.StockReceive, entStockReceiveHDR.id);
            }
            #endregion
            
        }
        private void AddToProductRateStockeReceive()
        {
            #region Add To Product Rates
            db = atContext.CreateContext();
            if (!blnNewStockRecept)
            {
                aniHelper.DeleteBarcodeTrans(ref db, iContextID, entStockReceiveHDR.id, ENMVMTTransactionType.StockReceive);
            }
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.StockReceive, entStockReceiveHDR.id);
            int i = 1;
            foreach (StockReceiveDTL StockReceiveDtl in stockReceiveDTLs)
            {
                if (StockReceiveDtl.FK_ProductID != null)
                {
                    IInventoryDTL2 inventoryDtl = (IInventoryDTL2)StockReceiveDtl;
                    aniHelper.CreateNewBarcode(i, ref db, entStockReceiveHDR, inventoryDtl, ENMVMTTransactionType.StockReceive);
                }
                i++;
            }
            db.SaveChanges();

            #endregion
        }
        private void DeleteStockReceipt()
        {
            StockReceiveHDR entStockReceiveHDR = db.StockReceiveHDRs.Where(x => x.FK_StockTransferHDRID == entStockTransferHDR.id).FirstOrDefault();
            if (entStockReceiveHDR != null)
            {
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.StockReceive, entStockReceiveHDR.id);
                aniHelper.DeleteBarcodeTrans(ref db, iContextID, entStockReceiveHDR.id, ENMVMTTransactionType.StockReceive);
                foreach (StockReceiveDTL StockReceiveDTL in db.StockReceiveDTLs.Where(x => x.FK_StockReceiveHDRID == entStockReceiveHDR.id).ToList())
                {
                    if (StockReceiveDTL.FK_ProductID != null)
                    {
                        db.StockReceiveDTLs.DeleteObject(StockReceiveDTL);
                        aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.StockReceive, entStockReceiveHDR, StockReceiveDTL);
                    }
                }
                foreach (StockReceiveAnalysisDTL purchaseAnalysis in db.StockReceiveAnalysisDTLs.Where(x => x.FK_StockReceiveHDRID == entStockReceiveHDR.id).ToList())
                {
                    db.StockReceiveAnalysisDTLs.DeleteObject(purchaseAnalysis);
                }
                db.StockReceiveHDRs.DeleteObject(entStockReceiveHDR);

            }
            

        }
        private void FillFromPI(int HdrID)
        {
            int iPdtlID, iProductID;
            PurchaseHDR hdr = null;
            if (HdrID != 0)
            {
                hdr = db.PurchaseHDRs.Where(x => x.id == HdrID).SingleOrDefault();
                cmbFromDepo.SelectedValue = hdr.FK_DepoBranchID;
            }
            #region Copying DTL Data
            entStockTransferDTLs.Clear();
            List<PurchaseDTL> entPurchaseDTL = db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == HdrID).OrderBy(x => x.SlNo).ToList();
            foreach (PurchaseDTL piDtl in entPurchaseDTL)
            {

                iPdtlID = piDtl.id;
                iProductID = piDtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                StockTransferDTL stDtl = new StockTransferDTL();
                stDtl.FK_ProductID = piDtl.FK_ProductID;
                stDtl.ProductCode = p.Code;
                stDtl.ProductName = p.Name;
                stDtl.ItemNote = piDtl.ItemNote;
                stDtl.FK_BatchID = piDtl.FK_BatchID;
                stDtl.FK_UnitID = piDtl.FK_UnitID;
                stDtl.FK_RateID = piDtl.FK_RateID;
                stDtl.UserType1 = piDtl.UserType1;
                stDtl.UserType2 = piDtl.UserType2;
                stDtl.UserType3 = piDtl.UserType3;
                stDtl.UserType4 = piDtl.UserType4;
                stDtl.Rate = piDtl.Rate * hdr.ExRate;
                stDtl.InclusiveRate = piDtl.InclusiveRate * hdr.ExRate;
                stDtl.Qty = piDtl.Qty;
                stDtl.Amount = stDtl.Qty * stDtl.Rate ;
                
                stDtl.TaxableAmount = stDtl.Amount;
                
                
                stDtl.NetAmount = stDtl.Amount;
                
                stDtl.FreeQty = piDtl.FreeQty;
                
                stDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.MaterialReceipt, stDtl.FK_ProductID, HdrID, piDtl.id);
                entStockTransferDTLs.Add(stDtl);
            }
            BindGrid();
            #endregion
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                StockTransferDTL objDTL = (StockTransferDTL)dvRow.DataBoundItem;
                if (objDTL != null && objDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                }
            }

            LoadFullSerialNo();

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
			//FromDepo and ToDepo
            int ibranchtype = (int)ENMVBranchType.Depot;
            List<Branch> entFromDepot = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                        .Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref cmbFromDepo, entFromDepot, "Name", "id");

			List<Branch> entdepoBranches;
			entdepoBranches = db.Branches.Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
			objLib.fnFillCombo(ref cmbToDepo, entdepoBranches, "Name", "id");

			//Employee
			List<Employee> entSalesMans = db.Employees
				.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
			objLib.fnFillCombo(ref cmbTransferedBy, entSalesMans, "Name", "id");

			//Multirate
			List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
			MultiRate defaultMultirate = new MultiRate() { RateName = GlobalFunctions.strDefaultCaption, id = 0 };
			entMultirates.Add(defaultMultirate);
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";

            if (GlobalFunctions.blnUserType1)
                GlobalFunctions.LoadProductUserTypes(1);
            if (GlobalFunctions.blnUserType2)
                GlobalFunctions.LoadProductUserTypes(2);
            if (GlobalFunctions.blnUserType3)
                GlobalFunctions.LoadProductUserTypes(3);
            if (GlobalFunctions.blnUserType4)
                GlobalFunctions.LoadProductUserTypes(4);
        }
        private void CalcRowAmount()
        {
                StockTransferDTL StockTransferDTL = new StockTransferDTL();
                StockTransferDTL = getCurrent();
                if (StockTransferDTL == null) { return; }
                StockTransferDTL.Amount = StockTransferDTL.Rate * StockTransferDTL.Qty;
        }
        private void Clear()
        {
            try
            {
				entStockTransferHDR = new StockTransferHDR();
				entStockTransferDTLs = new List<StockTransferDTL>();
				entOldStockTransferDTLs = new List<StockTransferDTL>(entStockTransferDTLs);
				entStockTransferAnalysisDTLs = new List<StockTransferAnalysisDTL>();
				entOldStockTransferAnalysisDTLs = new List<StockTransferAnalysisDTL>(entStockTransferAnalysisDTLs);
				entUserType1 = new List<UserType1>();
				entUserType2 = new List<UserType2>();
				entUserType3 = new List<UserType3>();
				entUserType4 = new List<UserType4>();

				cmbFromDepo.SelectedIndex = -1;
				cmbToDepo.SelectedIndex = -1;
				cmbTransferedBy.SelectedIndex = -1;
				txtRemarks.Text = "";
				lblStatus.Visible = false;
				dtVoucherDate.Value = DateTime.Now;

				ApplyDefaultSettingstoCombos();
				ApplyLoginUserSettings();
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ApplyLoginUserSettings()
        {
			cmbFromDepo.Enabled  = !GlobalFunctions.blnUsrLockDepot;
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
        private void GetSeqNo(string svno)
        {
            int iPurchaseTypeID = 0;
            int iDepoID = cmbFromDepo.SelectedValue == null ? 0 : cmbFromDepo.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.StockTransfer, iPurchaseTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void CalcGrand()
        {
            if (entStockTransferDTLs.Count > 0)
            {
                lblTotQty.Value = entStockTransferDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                lblGrandTotal.Value = entStockTransferDTLs.Sum(x =>x.Amount).ToDecimal();
                RecalculateAnalysis();
            }
        }
        private void SelectProductDetails()
        {
            StockTransferDTL stockTransferDTL = (StockTransferDTL)dgDetails.CurrentRow.DataBoundItem;
            if (stockTransferDTL != null)
            {
				stockTransferDTL.Rate = aniHelper.SelectRateFromProduct(stockTransferDTL, db, ENMVMTTransactionType.Purchase,null);
				stockTransferDTL.InclusiveRate = stockTransferDTL.Rate;
				if(stockTransferDTL.Qty == null)
				{
					stockTransferDTL.Qty = 1;
				}
            }
        }
        private decimal getProfitPercentage(decimal dblPurchaseRate, decimal dblSalesRate)
        {
            if (dblPurchaseRate != 0 && dblSalesRate != 0)
            {
                return ((dblSalesRate - dblPurchaseRate) * 100) / dblPurchaseRate;
            }
            else
            {
                return 0;
            }
        }
        private decimal getSalesRate(decimal dblPurchaseRate, decimal dblProfitPercentage)
        {
            return dblPurchaseRate + (dblPurchaseRate * dblProfitPercentage / 100);
        }
        private void CalcSalesRate()
        {
            StockTransferDTL StockTransferDTL = getCurrent();
            if (StockTransferDTL != null)
            {
                txtSalesRate.Text = getSalesRate(StockTransferDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                StockTransferDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            StockTransferDTL StockTransferDTL = getCurrent();
            if (StockTransferDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(StockTransferDTL.Rate.ToDecimal(),StockTransferDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                StockTransferDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            StockTransferDTL StockTransferDTL = getCurrent();
            if (StockTransferDTL != null)
            {
                
                prdToolTip.RefreshDetails(StockTransferDTL.FK_ProductID.toInt32(), StockTransferDTL.FK_BatchID, StockTransferDTL.FK_UnitID, StockTransferDTL.FK_RateID,
                    StockTransferDTL.UserType1, StockTransferDTL.UserType2, StockTransferDTL.UserType3, StockTransferDTL.UserType4, NumberFormat,ENMVMTTransactionType.Sales);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            txtSalesRate.Format = NumberFormat;
            txtprofitperc.Format = NumberFormat;
            
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
			lblFromDepot.Visible = lblToDepot.Visible = GlobalFunctions.blnSubDepo;
			cmbFromDepo.Visible = cmbToDepo.Visible = GlobalFunctions.blnSubDepo;
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID= company.FK_Currency.toInt32();
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();

        }
        private void ApplyDefaultSettingstoCombos()
        {
			cmbFromDepo.SelectedValue = iDefaultDepo;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entStockTransferAnalysisDTLs.Count == 0)
            {
                entStockTransferAnalysisDTLs.Add(new StockTransferAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (StockTransferAnalysisDTL dtl in entStockTransferAnalysisDTLs)
			{
			    dtl.Value = (lblGrandTotal.Value * dtl.Percentage/ 100).ToDecimal();
			}
        }
        private void AddToUserType1(string sUserType)
        {
            DataGridViewComboBoxCell _UserType1Cell = (dgDetails.CurrentRow.Cells[col_UserType1.Index] as DataGridViewComboBoxCell);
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
            DataGridViewComboBoxCell _UserType2Cell = (dgDetails.CurrentRow.Cells[col_UserType2.Index] as DataGridViewComboBoxCell);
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
            DataGridViewComboBoxCell _UserType3Cell = (dgDetails.CurrentRow.Cells[col_UserType3.Index] as DataGridViewComboBoxCell);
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
            DataGridViewComboBoxCell _UserType4Cell = (dgDetails.CurrentRow.Cells[col_UserType4.Index] as DataGridViewComboBoxCell);
            entUserType4 = (List<UserType4>)_UserType4Cell.DataSource;
            if (!entUserType4.Any(x => x.Name == sUserType))
            {
                UserType4 ut4 = new UserType4();
                ut4.Name = sUserType;
                entUserType4.Add(ut4);
            }
        }            
        private void LoadBatches(DataGridViewRow _CurrentRow, int _ProductID)
        {
			List<ProductBatch> entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == _ProductID).ToList();
            ProductBatch pbatch = new ProductBatch();
            pbatch.BatchCode = "";
            pbatch.id = 0;
            pbatch.BatchName = GlobalFunctions.strDefaultCaption;
            pbatch.FK_ProductID = _ProductID;
            entProductBatches.Add(pbatch);
            DataGridViewComboBoxCell _Batchcell = (_CurrentRow.Cells[col_Batch.Index] as DataGridViewComboBoxCell);
            _Batchcell.DataSource = entProductBatches; _Batchcell.DisplayMember = "BatchName"; _Batchcell.ValueMember = "id";
        }
        private void LoadUnits(DataGridViewRow _CurrentRow, int _ProductID)
        {
			List<ProductUnit> entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID).ToList();
            DataGridViewComboBoxCell _UnitCell = (_CurrentRow.Cells[col_Unit.Index] as DataGridViewComboBoxCell);
            _UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
        }
        private void LoadUserType1(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType1.Name].Visible) return;

            entUserType1 = GlobalFunctions.GetProductUserType1(_ProductID);
            DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[col_UserType1.Index] as DataGridViewComboBoxCell);
            _UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
        }
        private void LoadUserType2(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType2.Name].Visible) return;

            entUserType2 = GlobalFunctions.GetProductUserType2(_ProductID);
            DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[col_UserType2.Index] as DataGridViewComboBoxCell);
            _UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
        }
        private void LoadUserType3(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType3.Name].Visible) return;

            entUserType3 = GlobalFunctions.GetProductUserType3(_ProductID);
            DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[col_UserType3.Index] as DataGridViewComboBoxCell);
            _UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";

        }
        private void LoadUserType4(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType4.Name].Visible) return;

            entUserType4 = GlobalFunctions.GetProductUserType4(_ProductID);
            DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[col_UserType4.Index] as DataGridViewComboBoxCell);
            _UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
        }
        private void DeleteInvoice()
        {
            int hdrid = entStockTransferHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.StockTransfer, entStockTransferHDR.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.StockTransfer);
            foreach (StockTransferDTL StockTransferDTL in entStockTransferDTLs)
            {
				if(StockTransferDTL.FK_ProductID != null)
				{
					db.StockTransferDTLs.DeleteObject(StockTransferDTL);
					aniHelper.DeleteInventory(ref db, transType, entStockTransferHDR, StockTransferDTL);
				}
            }
			foreach (StockTransferAnalysisDTL purchaseAnalysis in entStockTransferAnalysisDTLs)
			{
			    db.StockTransferAnalysisDTLs.DeleteObject(purchaseAnalysis);
			}

            
            db.StockTransferHDRs.DeleteObject(entStockTransferHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entStockTransferHDR.Cancelled = true;
            entStockTransferHDR.RecordStatus = false;

            int hdrid = entStockTransferHDR.id;
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.StockTransfer);
			foreach(StockTransferDTL StockTransferDTL in entStockTransferDTLs)
			{
				if(StockTransferDTL.FK_ProductID != null)
					aniHelper.DeleteInventory(ref db, transType, entStockTransferHDR, StockTransferDTL);				
			}
            db.ObjectStateManager.ChangeObjectState(entStockTransferHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void LoadGridCombosRowWise(DataGridViewRow _CurrentRow,int _ProductID)
        {
            LoadBatches(_CurrentRow, _ProductID);
            LoadUnits(_CurrentRow, _ProductID);
            LoadUserType1(_CurrentRow, _ProductID);
            LoadUserType2(_CurrentRow, _ProductID);
            LoadUserType3(_CurrentRow, _ProductID);
            LoadUserType4(_CurrentRow, _ProductID);
        }
        private void fillProductByCodeInCurrentRow()
        {
            int _productID = 0;
            string sCode = dgDetails.CurrentCell.Value.ToString();
            if (db.Products.Any(x => x.Code == sCode))
            {
                _productID = db.Products.Where(x => x.Code == textbox.Text).First().id;
                fillProduct(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ProductID.Name].Value == null) { return; }
                _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                fillProduct(_productID);
            }
        }
		private bool IsNewComboItemAllowed(DataGridViewColumn col)
		{
			return col.Name != col_MultiRate.Name && col.Name != col_Unit.Name;
		}
        private void AssignStockTransferHDR()
        {
            entStockTransferHDR.ContextID = iContextID;
            entStockTransferHDR.LocationID = GlobalFunctions.LoginLocationID;
            entStockTransferHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entStockTransferHDR.VoucherNo = txtVoucherNo.Text;
            entStockTransferHDR.VoucherDate = dtVoucherDate.Value;
            entStockTransferHDR.Remarks = txtRemarks.Text;
            entStockTransferHDR.FK_FromDepoID = cmbFromDepo.SelectedValue.ToString2().ToInt32();
            entStockTransferHDR.FK_ToDepoID = cmbToDepo.SelectedValue.ToString2().ToInt32();
            entStockTransferHDR.FK_DepoBranchID = entStockTransferHDR.FK_FromDepoID;   // For Inventory Update
            entStockTransferHDR.FK_TransferedBy = cmbTransferedBy.SelectedValue.ToString2().ToInt32();
            entStockTransferHDR.GrandTotal = lblGrandTotal.Value;
            entStockTransferHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entStockTransferHDR.RecordStatus = false;
        }
        public void ExportTransfer()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Stock Transfer files (*.str)|*.str";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entStockTransferDTLs != null && entStockTransferDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    StockTransferSerialize _stockSerialize = new StockTransferSerialize();
                    AssignStockTransferHDR();
                    _stockSerialize.entStockTransferHDR = entStockTransferHDR;
                    _stockSerialize.entStockTransferDTLs = entStockTransferDTLs;
                    _stockSerialize.entStockTransferAnalysisDTLs = entStockTransferAnalysisDTLs;
                    _stockSerialize.VoucherNo = txtVoucherNo.Text;
                    _stockSerialize.VoucherDate = dtVoucherDate.Value;
                    _serHelper.ExportStockTransfer(_stockSerialize, svDlg.FileName);
                }
                atMessageBox.Show("Exported!",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
        public void ImportTransfer()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Stock Transfer files (*.str)|*.str";
            if (opnDlg.ShowDialog() == DialogResult.OK)
            {
                StockTransferSerialize _salesSerialize = new StockTransferSerialize();
                _salesSerialize = _serHelper.ImportStockTransfer(opnDlg.FileName);
                if (_salesSerialize != null)
                {
                    entStockTransferHDR = _salesSerialize.entStockTransferHDR;
                    entStockTransferDTLs = _salesSerialize.entStockTransferDTLs;
                    entStockTransferAnalysisDTLs = _salesSerialize.entStockTransferAnalysisDTLs;
                    entStockTransferHDR.id = 0;
                    foreach (StockTransferDTL dtl in entStockTransferDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_StockTransferHDRID = 0;
                    }
                    foreach (StockTransferAnalysisDTL dtl in entStockTransferAnalysisDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_StockTransferHDRID = 0;
                    }
                    BindGrid();
                    foreach (DataGridViewRow dvRow in dgDetails.Rows)
                    {
                        StockTransferDTL objDTL = (StockTransferDTL)dvRow.DataBoundItem;
                        if (objDTL != null && objDTL.FK_ProductID != null)
                        {
                            LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                            objDTL.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.StockTransfer, objDTL.FK_ProductID, entStockTransferHDR.id, objDTL.id);
                        }
                    }
                    cmbFromDepo.SelectedValue = entStockTransferHDR.FK_FromDepoID;
                    cmbToDepo.SelectedValue = entStockTransferHDR.FK_ToDepoID;
                    txtRemarks.Text = entStockTransferHDR.Remarks;
                    cmbTransferedBy.SelectedValue = entStockTransferHDR.FK_TransferedBy;
                    CalcGrand();
                    LoadFullSerialNo();

                }
            }
        }
        #endregion

        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindStockTransferDTL.AllowNew) { return; }  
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
        private StockTransferDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    StockTransferDTL StockTransferDTL = (StockTransferDTL)dgDetails.CurrentRow.DataBoundItem;
                    return StockTransferDTL;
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
                bindStockTransferDTL.DataSource = null;
                bindStockTransferDTL.DataSource = entStockTransferDTLs;
                dgDetails.DataSource = bindStockTransferDTL;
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
                col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
                col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
                col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
                col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;

                col_Batch.Visible = GlobalFunctions.blnBatch;
                col_Unit.Visible = GlobalFunctions.blnUnit;
                col_MultiRate.Visible = GlobalFunctions.blnMultiRate;
                col_UserType1.Visible = GlobalFunctions.blnUserType1;
                col_UserType2.Visible = GlobalFunctions.blnUserType2;
                col_UserType3.Visible = GlobalFunctions.blnUserType3;
                col_UserType4.Visible = GlobalFunctions.blnUserType4;
                col_ItemNote.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.ItemNote);

                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

                col_Rate.Visible = !GlobalFunctions.blnHideRateAndAmountinStockTransfer && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
                col_Amount.Visible = !GlobalFunctions.blnHideRateAndAmountinStockTransfer && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;                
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
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;

            }
            catch (Exception)
            {

                throw;
            }
        }
       
        private void fillProduct(int _ProductID)
        {
            StockTransferDTL pdtl = getCurrent();
            if (pdtl != null)
            {
                aniHelper.FillProductDetailsFromID(_ProductID, pdtl, db, ENMVMTTransactionType.StockTransfer,null);
                dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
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
               return  MoveForward(cell);
            }
        }
        private bool    FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            int? iSerialProductID;
            string serialString;
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                StockTransferDTL stkTransDtl = getCurrent();
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                stkTransDtl.ProductCode = p.Code;
                stkTransDtl.ProductName = p.Name;
                //  purchaseDtl.FK_ProductRateID = prate.id;
                stkTransDtl.FK_ProductID = prate.FK_ProductID;
                stkTransDtl.FK_BatchID = prate.FK_BatchID;
                stkTransDtl.FK_RateID = prate.FK_RateID;
                stkTransDtl.FK_UnitID = prate.FK_UnitID;
                stkTransDtl.UserType1 = prate.UserType1;
                stkTransDtl.UserType2 = prate.UserType2;
                stkTransDtl.UserType3 = prate.UserType3;
                stkTransDtl.UserType4 = prate.UserType4;
                stkTransDtl.Qty = 1;
                stkTransDtl.Rate = prate.PurchaseRate;
                stkTransDtl.iBarcode = iBarcodeID;
                LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                fillProduct(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                fillProduct(prateUnit.FK_ProductID.toInt32());
                // dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                fillProduct(prateBatch.FK_ProductID.toInt32());
                dgDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db, sBarcodeID, out iWeProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iWeProductID;
                fillProduct(iWeProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iWeProductID);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.StockTransfer, out serialString, out iSerialProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iSerialProductID.ToInt32();
                fillProduct(iSerialProductID.ToInt32());
                LoadGridCombosRowWise(dgDetails.CurrentRow, iSerialProductID.ToInt32());
                IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
                if (_invDtl != null)
                {
                    _invDtl.SerialNumbers = serialString;
                }
                CalcRowAmount();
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
				LoadDefaultSettings();
				initGridColumns();
                initEntities();
                ApplyGridStyles();
				PopulateCombos();
				dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
				SettingsButton.Visible = false;
                ShareButton.Visible = true;
                atlblTot.Visible = lblGrandTotal.Visible = !GlobalFunctions.blnHideRateAndAmountinStockTransfer && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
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
				BindGrid();
				GetSeqNo("");
				cmbFromDepo.Focus();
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
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
				if(txtVoucherNo.Text.Trim() == "")
				{
					errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg());
					txtVoucherNo.Focus();
					return false;
				}

				if(cmbFromDepo.SelectedValue == null)
				{
					errProvider.SetError(cmbFromDepo, MessageKeys.MsgDepoMustbeSelected);
					cmbFromDepo.Focus();
					return false;
				}
				if(cmbToDepo.SelectedValue == null)
				{
					errProvider.SetError(cmbToDepo, MessageKeys.MsgDepoMustbeSelected);
					cmbToDepo.Focus();
					return false;
				}
				if(cmbFromDepo.SelectedValue.ToInt32() == cmbToDepo.SelectedValue.ToInt32())
				{
					errProvider.SetError(cmbToDepo, MessageKeys.MsgFromDepotAndToDepotMustNotBeSame);
					cmbToDepo.Focus();
					return false;
				}
				if(cmbTransferedBy.SelectedValue == null)
				{
					errProvider.SetError(cmbTransferedBy, MessageKeys.MsgEmployeeMustBeChosen);
					cmbTransferedBy.Focus();
					return false;
				}
				if(entStockTransferDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0)
				{
					if(dgDetails.Rows.Count > 0)
					{
						dgDetails.Rows[0].ErrorText = MessageKeys.MsgAtleastOneRowMustBeEntered;
					}
					else
					{
						errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered);
					}
					dgDetails.Focus();
					return false;
				}
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    StockTransferDTL StockTransferDTL = (StockTransferDTL)drow.DataBoundItem;
                    if (StockTransferDTL != null && StockTransferDTL.FK_ProductID != null)
                    {
                        if (StockTransferDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (StockTransferDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (StockTransferDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((StockTransferDTL.Qty.ToDecimal() + StockTransferDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        try
                        {
                            decimal? dcmOldQty = 0;
                            if (!NewRecord)
                            {
                                using (atACCContextEntities db2 = atContext.CreateContext())
                                {
                                    var OldDTL = db2.StockTransferDTLs.Where(x => x.id == StockTransferDTL.id).SingleOrDefault();
                                    if (OldDTL != null)
                                    {
                                        decimal? dcmCF = db2.ProductUnits.Where(x => x.FK_ProductID == OldDTL.FK_ProductID
                                         && x.id == OldDTL.FK_UnitID).Select(X => X.CF).SingleOrDefault();
                                        if (dcmCF == 0) { dcmCF = 1; }
                                        dcmOldQty = ((OldDTL.Qty == null ? 0 : OldDTL.Qty)
                                               + (OldDTL.FreeQty == null ? 0 : OldDTL.FreeQty)) * dcmCF;

                                    }
                                }
                            }
                            aniHelper.ValidateNegetiveStock(StockTransferDTL, NewRecord, cmbFromDepo.SelectedValue.ToInt32(), dcmOldQty);
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message != "")
                            {
                                drow.ErrorText = ex.Message;
                                dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                                return false;
                            }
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
                    GetSeqNo(txtVoucherNo.Text);
                }
               
                #region Saving StockTransfer  Hdr Entity
                AssignStockTransferHDR();
                if (NewRecord)
                {
                    db.StockTransferHDRs.AddObject(entStockTransferHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entStockTransferHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldStockTransferDTLs.Select(x => new { id = x.id });
                var a2 = entStockTransferDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    StockTransferDTL delItem = entOldStockTransferDTLs.Where(x => x.id == deletedItem.id).First();
                    
                    db.StockTransferDTLs.DeleteObject(delItem);
                    entStockTransferDTLs.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entStockTransferHDR, delItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
				var an1 = entOldStockTransferAnalysisDTLs.Select(x => new { id = x.id });
				var an2 = entStockTransferAnalysisDTLs.Select(y => new { id = y.id });
				var andeletedItems = an1.Except(an2);
				foreach (var andeletedItem in andeletedItems)
				{
				    StockTransferAnalysisDTL andelItem = entOldStockTransferAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
				    db.StockTransferAnalysisDTLs.DeleteObject(andelItem);
				    entStockTransferAnalysisDTLs.Remove(andelItem);
				}
                #endregion
				#region Adding or Updating StockTransferDTLs
				foreach(StockTransferDTL StockTransferDTL in bindStockTransferDTL.List)
				{
					if(StockTransferDTL.FK_ProductID != null)
					{
						StockTransferDTL.FK_StockTransferHDRID = entStockTransferHDR.id;
						StockTransferDTL.ContextID = iContextID;
						StockTransferDTL.LocationID = GlobalFunctions.LoginLocationID;
						StockTransferDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (StockTransferDTL.FK_RateID == 0)
                        {
                            StockTransferDTL.FK_RateID = null;
                        }
                        if (StockTransferDTL.FK_BatchID == 0)
                        {
                            StockTransferDTL.FK_BatchID = null;
                        }
						if(db.StockTransferDTLs.Where(x => x.id == StockTransferDTL.id).ToList().Count == 0)
						{
							db.StockTransferDTLs.AddObject(StockTransferDTL);
							aniHelper.SaveInventory(ref db, transType, entStockTransferHDR, StockTransferDTL);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(StockTransferDTL, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entStockTransferHDR, StockTransferDTL);
						}
					}
				}
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entStockTransferDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entStockTransferHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.StockTransfer);
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (StockTransferAnalysisDTL anlysisdtl in entStockTransferAnalysisDTLs)
				{
				    anlysisdtl.FK_StockTransferHDRID = entStockTransferHDR.id;
				    anlysisdtl.ContextID = iContextID;
				    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
				    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
				    if (db.StockTransferAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
				    {
				        db.StockTransferAnalysisDTLs.AddObject(anlysisdtl);
				    }
				    else
				    {
				        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
				    }
				}
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.StockTransfer, entStockTransferHDR.id);
                }
                #endregion
                if (GlobalFunctions.blnCreateStockReceiptAfterStockTransfer)
                    CreateStockReceipt();
                db.SaveChanges();
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
					aniHelper.RevertPreviousQty(ref db, iContextID, entStockTransferHDR.id, ENMVMTTransactionType.StockTransfer);
                    foreach (var deletedItem in deletedItems)
                    {
						aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entStockTransferHDR.id, deletedItem.id, ENMVMTTransactionType.StockTransfer);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.StockTransfer, entStockTransferHDR.id);
                int i = 1;
                foreach (StockTransferDTL StockTransferDtl in bindStockTransferDTL.List)
                {
                    if (StockTransferDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)StockTransferDtl;
						aniHelper.CreateNewBarcode(i, ref db, entStockTransferHDR, inventoryDtl, ENMVMTTransactionType.StockTransfer);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                if (GlobalFunctions.blnCreateStockReceiptAfterStockTransfer)
                    AddToProductRateStockeReceive();
                initEntities();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("STOCKTRANSFER"); }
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
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_TB_ANI_StockTransferHDR_VoucherNo"))
					{
						return PurchaseInvoiceView_atSaveClick(source, e);
					}
				}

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
				e.MVTransactionType = (int)ENMVMTTransactionType.StockTransfer;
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
                OpeningStockSearch entStockTransferSearch = new OpeningStockSearch(); // Same Field as Opening Stock
                ReLoadData(e.GetSelectedEntity().Cast(entStockTransferSearch).Id);
               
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
                if (GlobalFunctions.blnCreateStockReceiptAfterStockTransfer)
                {
                    DeleteStockReceipt();
                    if (GlobalFunctions.blnVoucherCancelling)
                        CancelInvoice();
                    else
                        DeleteInvoice();
                }
                else
                {
                    int iStockTransferID = entStockTransferHDR.id;
                    var entRef = (from tr in db.StockTransferHDRs
                                  join rc in db.StockReceiveHDRs on tr.id equals rc.FK_StockTransferHDRID
                                  where tr.id == iStockTransferID
                                  select rc).ToList();

                    if (GlobalFunctions.blnVoucherCancelling)
                    {
                        if (entRef != null && entRef.Count > 0)
                        {
                            MessageBox.Show("Can't cancel stock transfer when stock is received! Voucher No: " + entRef.FirstOrDefault().VoucherNo);
                            return false;
                        }
                        CancelInvoice();
                    }
                    else
                    {
                        if (entRef != null && entRef.Count > 0)
                        {
                            MessageBox.Show("Can't delete stock transfer when stock is received! Voucher No: " + entRef.FirstOrDefault().VoucherNo);
                            return false;
                        }
                        DeleteInvoice();
                    }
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
        private void PurchaseInvoiceView_atAfterDelete(object source)
        {
            NewClick();
        }
		private bool StockTransferView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entStockTransferHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.StockTransfer, dtVoucherDate.Value, entStockTransferHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            if (!GlobalFunctions.blnCreateStockReceiptAfterStockTransfer)
            {
                int iStockTransferID = entStockTransferHDR.id;
                var entRef = (from tr in db.StockTransferHDRs
                              join rc in db.StockReceiveHDRs on tr.id equals rc.FK_StockTransferHDRID
                              where tr.id == iStockTransferID
                              select rc).ToList();
                if (entRef != null && entRef.Count > 0)
                {
                    atMessageBox.Show("Can't edit stock transfer when stock is received! Voucher No: " + entRef.FirstOrDefault().VoucherNo);
                    return false;
                }
            }
            blnBlockGrid = false;
            return true;
		}

		private void StockTransferView_atAfterEditClick(object source, EditClickEventArgs e)
		{
			ApplyLoginUserSettings();
		}
		private bool PurchaseInvoiceView_atPrint(object source)
		{
			if(entStockTransferHDR.id == 0)
			{
				atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
			}
			PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
			printInvoice.PrintOut("Stock Transfer", entStockTransferHDR.id, 0, GlobalFunctions.blnPrintPreview);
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
						cb.DropDownStyle = IsNewComboItemAllowed(dgDetails.CurrentCell.OwningColumn)
							? ComboBoxStyle.DropDown
							: ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cb_Validated);
                        cb.Validated += new EventHandler(cb_Validated);
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
                        cb.KeyDown -= new KeyEventHandler(cb_KeyDown);
                        cb.KeyDown += new KeyEventHandler(cb_KeyDown);
						cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress -= new KeyPressEventHandler(textbox_KeyPress);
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
                        if (textbox.Text.Trim() != "" && textbox.Text.Trim() != dgDetails.CurrentCell.Tag.ToString2())
                        {
                            FillBarcodeDetails(textbox.Text);
                            ANICommon.ShowSerialNumbers(getCurrent(), entStockTransferHDR.id, ENMVMTTransactionType.StockTransfer);
                            if (GlobalFunctions.blnUsingBarcodePurchase)
                            {
                                if (GlobalFunctions.blnItemNoteBarcodeReadingInStockTransfer)
                                {
                                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_ItemNote.Name];
                                    grpitemnote.Visible = true;
                                    if (dgDetails.Rows[index].Cells[col_ItemNote.Name].Value != null)
                                    {
                                        txtitemNote.Text = dgDetails.Rows[index].Cells[col_ItemNote.Name].Value.ToString();
                                    }
                                    else
                                    {
                                        txtitemNote.Text = "";
                                    }
                                    txtitemNote.Focus();
                                    return;
                                }
                                else
                                {
                                    dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                                    return;
                                }
                            }
                        }
                    }
                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
                    e.Handled = true;
                }
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_ItemNote.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (GlobalFunctions.blnItemNoteBarcodeReadingInStockTransfer)
                    {
                        dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_ItemNote.Name];
                        e.Handled = true;
                    }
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
                        if (col_Batch.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Batch.Index];
                        }
                        else if (col_Unit.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Unit.Index];
                        }
                        else if (col_MultiRate.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_MultiRate.Index];
                        }
                        else
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Qty.Index];
                        }
                    }
                }
            }
            //if (e.KeyCode == Keys.Space)
            //{
            //    if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            //    {
            //        dgDetails.NotifyCurrentCellDirty(true);
            //        BarcodeSearchView frm = new BarcodeSearchView();
            //        if (frm.ShowDialog() == DialogResult.OK)
            //        {
            //            FillBarcodeDetails(frm.BarcodeID);
            //            int index = dgDetails.SelectedCells[0].OwningRow.Index;
            //            dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
            //        }
            //        e.Handled = true;
            //    }
            //}
           
           
        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {

            
           
        }     
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            
           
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (e.KeyChar.IsNotValidSearchChar()) { return; }
                if (e.Handled) { return; }

                e.Handled = true;
                dgDetails.NotifyCurrentCellDirty(true);

                int _SelectedProduct;
                int iDepoID = cmbFromDepo.SelectedValue == null ? 0 : cmbFromDepo.SelectedValue.ToInt32();
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Sales, ENMVMTTransactionType.StockTransfer, null, iDepoID);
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
                        fillProduct(_SelectedProduct);
                        LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                        #region Popup Selection
                        if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                        {
                            IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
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
                                dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType1.Name];
                                return;
                            }
                            if (GlobalFunctions.blnUserType2)
                            {
                                dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType2.Name];
                                return;
                            }
                            if (GlobalFunctions.blnUserType3)
                            {
                                dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType3.Name];
                                return;
                            }
                            if (GlobalFunctions.blnUserType4)
                            {
                                dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType4.Name];
                                return;
                            }
                            if (GlobalFunctions.blnItemNote)
                            {
                                dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_ItemNote.Name];
                                return;
                            }
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Qty.Name];
                            SelectProductDetails();
                            ANICommon.ShowSerialNumbers(getCurrent(), entStockTransferHDR.id, ENMVMTTransactionType.StockTransfer);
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
        }
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {
                
                StockTransferDTL pdtl = getCurrent();
                if (pdtl == null) { return; }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType1.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                          AddToUserType1(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType2.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType2(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType3.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType3(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType4.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType4(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                StockTransferDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    if (pdtl.Amount == 0) { }
                    if (pdtl.Qty == 0 && pdtl.Rate==0)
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
            if (dgDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType1.Name || dgDetails.CurrentCell.OwningColumn.Name == col_UserType2.Name
                   || dgDetails.CurrentCell.OwningColumn.Name == col_UserType3.Name || dgDetails.CurrentCell.OwningColumn.Name == col_UserType4.Name)
                {
                    if (GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_UserType
                        )
                    {
                        DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                        if (cb.Value != null)
                        {
                            SelectProductDetails();
                        }
                    }

                }
                else
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                    if (cb.Value != null)
                    {
                        SelectProductDetails();
                    }
                }
            }
            CalcRowAmount();
            CalcGrand();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
           
            StockTransferDTL StockTransferDTL = getCurrent();
            if (StockTransferDTL != null)
            {
                txtSalesRate.Text = StockTransferDTL.SalesRate.ToString(NumberFormat);
                CalcProfitPercentage();
            }
            else
            {
                //txtSalesRate.Text = "0.00";
                //txtprofitperc.Text = "0.00";
            }
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                depotWiseStockControl.ShowDepoWiseStock(getCurrent(), sQtyFormat, sqlHelper);
            }

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
        }
        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                depotWiseStockControl.Visible = false;
            }
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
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
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift && e.KeyCode == Keys.Enter)
            {
                if (dgDetails.CurrentRow != null)
                {
                    entStockTransferDTLs.Insert(dgDetails.CurrentRow.Index, new StockTransferDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }

        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //StockTransferDTL pdtl = (StockTransferDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
            //if (pdtl != null)
            //{
            //    try
            //    {
            //        int _CurrentProductID = pdtl.FK_ProductID.toInt32();
            //        LoadBatches(dgDetails.Rows[e.RowIndex], _CurrentProductID);
            //        LoadUnits(dgDetails.Rows[e.RowIndex], _CurrentProductID);
            //        LoadUserType1(dgDetails.Rows[e.RowIndex], _CurrentProductID);
            //        LoadUserType2(dgDetails.Rows[e.RowIndex], _CurrentProductID);
            //        LoadUserType3(dgDetails.Rows[e.RowIndex], _CurrentProductID);
            //        LoadUserType4(dgDetails.Rows[e.RowIndex], _CurrentProductID);
            //    }
            //    catch (Exception) { }
            //}
            LoadCurrentSerialNo();
        }
        #endregion

        #region Control Events
		private void CmbDepo_SelectedIndexChanged(object sender, EventArgs e)
		{
			if(NewRecord)
			{
				GetSeqNo("");
			}
		}
        private void txtprofitperc_KeyUp(object sender, KeyEventArgs e)
        {
			if(e.IsNumericKey())
			{
				CalcSalesRate();
			}
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
			if(e.IsNumericKey())
			{
				StockTransferDTL StockTransferDTL = getCurrent();
				if(StockTransferDTL != null)
				{
					StockTransferDTL.SalesRate = txtSalesRate.Text.ToDecimal();
					CalcProfitPercentage();
				}
			}
        }
        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
				frmStockTransferAnalysis frm = new frmStockTransferAnalysis(entStockTransferAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
        private void PurchaseInvoiceView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
              
            }
            switch (e.KeyCode)
            {

				case Keys.F3:
					if(btnAdditional.Enabled == true) { btnAdditional_Click(sender, e); }
					break;
				case Keys.F5:
                    if (btnAnalysis.Enabled == true) { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
                case Keys.F10:
                    if (e.Control)
                    {
                        ANICommon.ShowSerialNumbers(getCurrent(), entStockTransferHDR.id, ENMVMTTransactionType.StockTransfer);
                        CalcRowAmount();
                        CalcGrand();
                    }
                    break;
            }
        }
        #endregion

        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entStockTransferHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;
            blnBlockGrid = true;
        }
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            PurchaseSettings sett = new PurchaseSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
                GlobalFunctions.fnLoadANILocalSettings();
            }
        }
        #endregion

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }

            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }

        private void txtitemNote_Leave(object sender, EventArgs e)
        {
            int index = dgDetails.SelectedCells[0].OwningRow.Index;
          
            grpitemnote.Visible = false;

        }

        private void txtitemNote_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                int index = dgDetails.SelectedCells[0].OwningRow.Index;
                dgDetails.Rows[index].Cells[col_ItemNote.Name].Value = txtitemNote.Text;
                dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                grpitemnote.Visible = false;
                e.Handled = true;
            }
        }

        private void btnFromPI_Click(object sender, EventArgs e)
        {
            errProvider.Clear();
            if(cmbFromDepo.SelectedValue == null)
            {
                errProvider.SetError(cmbFromDepo, MessageKeys.MsgChooseFromDate);
                return;
            }
            int DepotID = cmbFromDepo.SelectedValue.ToInt32();
            PIListView frm = new PIListView(NumberFormat, DepotID, cmbFromDepo.Text);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.iSelectedID == 0) { return; }
                FillFromPI(frm.iSelectedID);
            }
        }

        private void btnAdditional_Click(object sender, EventArgs e)
		{
			frmStockTransferAdditional frm = new frmStockTransferAdditional(entStockTransferHDR);
			if(frm.ShowDialog() == DialogResult.OK)
			{

			}
		}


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
    }
}
