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
namespace atACC.ANI.Transactions
{
    public partial class ExcessView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Product> entProducts;
        List<ProductBatch> entProductBatches;
        List<ProductUnit> entProductUnits;
        List<ProductRates> entProductRates;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        List<MultiRate> entMultirates;

        List<ExcessDTL> entExcessDTLs;
        List<ExcessDTL> entOldExcessDTLs;
        List<ExcessAnalysisDTL> entExcessAnalysisDTLs;
        List<ExcessAnalysisDTL> entOldExcessAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        ExcessHDR entExcessHDR;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        atLocalSettings localSett;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseAccount;
        string NumberFormat, sQtyFormat;
        bool blnSanctioningRequired = false;
		ENMVMTTransactionType transType;
		string sKeyChar = "";
        private bool blnBlockGrid = false;
        #endregion

        #region Constructor
        public ExcessView()
        {
            InitializeComponent();
            dgDetails.sGridID = "1064D7E1-8793-4595-9C38-EDE72A693259";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_ExcessView;
			transType = ENMVMTTransactionType.Excess;
            bindExcessDTL.AddingNew += new AddingNewEventHandler(bindExcessDTL_AddingNew);
            localSett = new atLocalSettings();
        }
        void bindExcessDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindExcessDTL.Count)
            {
                bindExcessDTL.RemoveAt(bindExcessDTL.Count - 1);
            }

        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ExcessHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0){ txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.ExcessHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int ExcessHDRID)
        {
                db = atContext.CreateContext();
                
                entExcessHDR = db.ExcessHDRs.Where(x => x.id == ExcessHDRID).SingleOrDefault();
            if (entExcessHDR != null)
            {
                NewRecord = false;
                txtVoucherNo.Text = entExcessHDR.VoucherNo;
                dtVoucherDate.Value = entExcessHDR.VoucherDate.Value;
                txtRemarks.Text = entExcessHDR.Remarks;
                CmbDepo.SelectedValue = entExcessHDR.FK_DepoBranchID;
                if (!entExcessHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entExcessHDR.Cancelled.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblStatus.Visible = true;
                    //SaveButton.Visible = EditButton.Visible = false;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    //SaveButton.Visible = EditButton.Visible = true;
                }
                txtRemarks.Text = entExcessHDR.Remarks;
                var CurrentDtl = (from pdtl in db.ExcessDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_ExcessHDRID == entExcessHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                });
                entExcessDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldExcessDTLs = new List<ExcessDTL>(entExcessDTLs);
                entExcessAnalysisDTLs = db.ExcessAnalysisDTLs.Where(x => x.FK_ExcessHDRID == entExcessHDR.id).ToList();
                entOldExcessAnalysisDTLs = new List<ExcessAnalysisDTL>(entExcessAnalysisDTLs);

                int hdrid = entExcessHDR.id;
                //List<ProductRates> _productRates = (from osdtl in db.ExcessDTLs
                //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
                //                                    where osdtl.FK_ExcessHDRID == hdrid
                //                                    select prd).ToList();
                //foreach (ExcessDTL stkdtl in entExcessDTLs)
                //{
                //    if (stkdtl.FK_ProductID != null)
                //    {
                //        if (_productRates.Any(x => x.id == stkdtl.FK_ProductRateID))
                //        {
                //            ProductRates prate = _productRates.Where(x => x.id == stkdtl.FK_ProductRateID).FirstOrDefault();
                //            stkdtl.SalesRate = prate.SalesRate;
                //        }
                //    }
                //}
                BindGrid();
                foreach (DataGridViewRow dvRow in dgDetails.Rows)
                {
                    ExcessDTL objDTL = (ExcessDTL)dvRow.DataBoundItem;
                    if (objDTL != null && objDTL.FK_ProductID != null)
                    {
                        LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                        objDTL.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.Excess, objDTL.FK_ProductID, entExcessHDR.id, objDTL.id);
                    }
                }
                CalcGrand();
                LoadFullSerialNo();
            }
        }
        #endregion

        #region Private Methods
        
        private void LoadProducts()
        {
            entProducts = db.Products.Where("1=2").ToList();
        }
        private void initEntities()
        {
            int ibranchtype = (int)ENMVBranchType.Depot;
			entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
											.Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            entExcessHDR = new ExcessHDR();
            entProductRates = db.ProductRates.Where("1=2").ToList();
            entMultirates = db.MultiRates.OrderBy(x=>x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entExcessDTLs = db.ExcessDTLs.Where("1=2").ToList();
            entOldExcessDTLs = new List<ExcessDTL>(entExcessDTLs);
            entExcessAnalysisDTLs = db.ExcessAnalysisDTLs.Where("1=2").ToList();
            entOldExcessAnalysisDTLs = new List<ExcessAnalysisDTL>(entExcessAnalysisDTLs);
            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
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
            objLib.fnFillCombo(ref CmbDepo, entdepoBranches, "Name", "id");
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
        }
        private void CalcRowAmount()
        {
                ExcessDTL ExcessDTL = new ExcessDTL();
                ExcessDTL = getCurrent();
                if (ExcessDTL == null) { return; }
                ExcessDTL.Amount = ExcessDTL.Rate * ExcessDTL.Qty;
        }
        private void Clear()
        {
            try
            {
                entExcessHDR = new ExcessHDR();  
                CmbDepo.SelectedIndex = -1;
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
            CmbDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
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
            int iInventoryTypeID = 0;
            int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Excess, iInventoryTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void CalcGrand()
        {
            if (entExcessDTLs.Count > 0)
            {
                lblTotQty.Value = entExcessDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                lblGrandTotal.Value = entExcessDTLs.Sum(x =>x.Amount).ToDecimal();
                RecalculateAnalysis();
            }
        }
        private void SelectProductDetails()
        {
            ExcessDTL excessDTL = (ExcessDTL)dgDetails.CurrentRow.DataBoundItem;
            if (excessDTL != null)
            {
				excessDTL.Rate = aniHelper.SelectRateFromProduct(excessDTL, db, ENMVMTTransactionType.Purchase,null);
				excessDTL.InclusiveRate = excessDTL.Rate;
				if(excessDTL.Qty == null)
				{
					excessDTL.Qty = 1;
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
            ExcessDTL ExcessDTL = getCurrent();
            if (ExcessDTL != null)
            {
                txtSalesRate.Text = getSalesRate(ExcessDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                ExcessDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            ExcessDTL ExcessDTL = getCurrent();
            if (ExcessDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(ExcessDTL.Rate.ToDecimal(),ExcessDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                ExcessDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            ExcessDTL ExcessDTL = getCurrent();
            if (ExcessDTL != null)
            {
                int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToInt32();
                prdToolTip.RefreshDetails(ExcessDTL.FK_ProductID.toInt32(), ExcessDTL.FK_BatchID, ExcessDTL.FK_UnitID, ExcessDTL.FK_RateID,
                    ExcessDTL.UserType1, ExcessDTL.UserType2, ExcessDTL.UserType3, ExcessDTL.UserType4, NumberFormat,ENMVMTTransactionType.Purchase,iDepoID);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            txtSalesRate.Format = NumberFormat;
            txtprofitperc.Format = NumberFormat;
            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInExcess);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            CmbDepo.Visible = GlobalFunctions.blnSubDepo;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID= company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            //iDefaultBank = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().value;
            //iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().value;
            //iDefaultSalesMan = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesMan).Single().value;
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultPurchaseAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseAccount).Single().Value.toInt32();

        }
        private void ApplyDefaultSettingstoCombos()
        {
            CmbDepo.SelectedValue = iDefaultDepo;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entExcessAnalysisDTLs.Count == 0)
            {
                entExcessAnalysisDTLs.Add(new ExcessAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (ExcessAnalysisDTL dtl in entExcessAnalysisDTLs)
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
            entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == _ProductID).ToList();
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
            entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID).ToList();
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
            int hdrid = entExcessHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Excess, entExcessHDR.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.Excess);
            foreach (ExcessDTL ExcessDTL in entExcessDTLs)
            {
				if(ExcessDTL.FK_ProductID != null)
				{
					db.ExcessDTLs.DeleteObject(ExcessDTL);
					aniHelper.DeleteInventory(ref db, transType, entExcessHDR, ExcessDTL);
				}
            }
            foreach (ExcessAnalysisDTL purchaseAnalysis in entExcessAnalysisDTLs)
            {
                db.ExcessAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            aniHelper.DeleteVoucher(entExcessHDR.FK_VoucherHdrID, ref db);
            
            db.ExcessHDRs.DeleteObject(entExcessHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entExcessHDR.Cancelled = true;
			int hdrid = entExcessHDR.id;
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.Excess);
			foreach(ExcessDTL ExcessDTL in entExcessDTLs)
			{
				if(ExcessDTL.FK_ProductID != null)
					aniHelper.DeleteInventory(ref db, transType, entExcessHDR, ExcessDTL);				
			}
            db.ObjectStateManager.ChangeObjectState(entExcessHDR, System.Data.EntityState.Modified);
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
       
        #endregion

        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindExcessDTL.AllowNew) { return; } 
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
        private ExcessDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    ExcessDTL ExcessDTL = (ExcessDTL)dgDetails.CurrentRow.DataBoundItem;
                    return ExcessDTL;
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
                bindExcessDTL.DataSource = null;
                bindExcessDTL.DataSource = entExcessDTLs;
                dgDetails.DataSource = bindExcessDTL;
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
                entExcessDTLs = db.ExcessDTLs.Where("1=2").ToList();
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                col_Rate.Visible = col_Amount.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
                lblGrandTotal.Visible = atlblTot.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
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
            ExcessDTL pdtl = getCurrent();
            if (pdtl != null)
            {
                aniHelper.FillProductDetailsFromID(_ProductID, pdtl, db, ENMVMTTransactionType.Excess,null);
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
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            int? iSerialProductID;
            string serialString;
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                ExcessDTL salesDtl = getCurrent();
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                //  purchaseDtl.FK_ProductRateID = prate.id;
                salesDtl.FK_ProductID = prate.FK_ProductID;
                salesDtl.FK_BatchID = prate.FK_BatchID;
                salesDtl.FK_RateID = prate.FK_RateID;
                salesDtl.FK_UnitID = prate.FK_UnitID;
                salesDtl.UserType1 = prate.UserType1;
                salesDtl.UserType2 = prate.UserType2;
                salesDtl.UserType3 = prate.UserType3;
                salesDtl.UserType4 = prate.UserType4;
                salesDtl.Qty = 1;
                salesDtl.Rate = prate.PurchaseRate;
                salesDtl.SalesRate = prate.SalesRate;
                salesDtl.iBarcode = iBarcodeID;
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
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.Excess, out serialString, out iSerialProductID))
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
                LoadProducts();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                LoadSettings();
                LoadDefaultSettings();
                GetSeqNo("");
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                ShareButton.Visible = false;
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
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                BindGrid();
                Clear();
                GetSeqNo("");
                CmbDepo.Focus();
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.New);
            }
        }

        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (entExcessHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Excess", entExcessHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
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
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entExcessDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (CmbDepo.SelectedValue == null) { errProvider.SetError(CmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    ExcessDTL ExcessDTL = (ExcessDTL)drow.DataBoundItem;
                    if (ExcessDTL != null && ExcessDTL.FK_ProductID != null)
                    {
                        if (ExcessDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ExcessDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ExcessDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((ExcessDTL.Qty.ToDecimal() + ExcessDTL.FreeQty.ToDecimal()) == 0)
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
                    GetSeqNo(txtVoucherNo.Text);
                }
                #region Voucher Sanctioning
                if (!blnSanctioningRequired)
                {
                    entExcessHDR.Sanctioned = true;
                }
                else
                {
                    entExcessHDR.Sanctioned = false;
                }
                #endregion
                #region Saving Excess  Hdr Entity
                entExcessHDR.ContextID = iContextID;
                entExcessHDR.LocationID = GlobalFunctions.LoginLocationID;
                entExcessHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entExcessHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entExcessHDR.VoucherNo = txtVoucherNo.Text;
                entExcessHDR.VoucherDate = dtVoucherDate.Value;
                entExcessHDR.Remarks = txtRemarks.Text;
                entExcessHDR.FK_DepoBranchID = CmbDepo.SelectedValue.ToString2().ToInt32();
                entExcessHDR.GrandTotal = lblGrandTotal.Value;
                if (NewRecord)
                {
                    db.ExcessHDRs.AddObject(entExcessHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entExcessHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldExcessDTLs.Select(x => new { id = x.id });
                var a2 = entExcessDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ExcessDTL delItem = entOldExcessDTLs.Where(x => x.id == deletedItem.id).First();
                    
                    db.ExcessDTLs.DeleteObject(delItem);
                    entExcessDTLs.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entExcessHDR, delItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldExcessAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entExcessAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ExcessAnalysisDTL andelItem = entOldExcessAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ExcessAnalysisDTLs.DeleteObject(andelItem);
                    entExcessAnalysisDTLs.Remove(andelItem);
                }
                #endregion
				#region Adding or Updating ExcessDTLs
				foreach(ExcessDTL ExcessDTL in bindExcessDTL.List)
				{
					if(ExcessDTL.FK_ProductID != null)
					{
						ExcessDTL.FK_ExcessHDRID = entExcessHDR.id;
						ExcessDTL.ContextID = iContextID;
						ExcessDTL.LocationID = GlobalFunctions.LoginLocationID;
						ExcessDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (ExcessDTL.FK_RateID == 0)
                        {
                            ExcessDTL.FK_RateID = null;
                        }
                        if (ExcessDTL.FK_BatchID == 0)
                        {
                            ExcessDTL.FK_BatchID = null;
                        }
						if(db.ExcessDTLs.Where(x => x.id == ExcessDTL.id).ToList().Count == 0)
						{
							db.ExcessDTLs.AddObject(ExcessDTL);
							aniHelper.SaveInventory(ref db, transType, entExcessHDR, ExcessDTL);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(ExcessDTL, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entExcessHDR, ExcessDTL);

						}
					}
				}
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entExcessDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entExcessHDR.id,
                        TransactionDTLID = x.id,
                        Qty=x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.Excess);
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (ExcessAnalysisDTL anlysisdtl in entExcessAnalysisDTLs)
                {
                    anlysisdtl.FK_ExcessHDRID = entExcessHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ExcessAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ExcessAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.Excess, entExcessHDR.id);
                }
                #endregion
                db.SaveChanges();

				#region Add To Product Rates
				db = atContext.CreateContext();
				if(!NewRecord)
				{
					aniHelper.RevertPreviousQty(ref db, iContextID, entExcessHDR.id, ENMVMTTransactionType.Excess);
					foreach(var deletedItem in deletedItems)
					{
						aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entExcessHDR.id, deletedItem.id, ENMVMTTransactionType.Excess);
					}
				}
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Excess, entExcessHDR.id);
                int i = 1;
				foreach(ExcessDTL excessDtl in bindExcessDTL.List)
				{
					if(excessDtl.FK_ProductID != null)
					{
						IInventoryDTL2 inventoryDtl = (IInventoryDTL2)excessDtl;
						aniHelper.CreateNewBarcode(i, ref db, entExcessHDR, inventoryDtl, ENMVMTTransactionType.Excess);
					}
					i++;
				}
				db.SaveChanges();
				#endregion
                initEntities();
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
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_TB_ANI_ExcessHDR_VoucherNo"))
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
                e.MVTransactionType =(int)ENMVMTTransactionType.Excess;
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
                OpeningStockSearch entExcessSearch = new OpeningStockSearch(); // Same Field as Opening Stock
                ReLoadData(e.GetSelectedEntity().Cast(entExcessSearch).Id);
               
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
        private void PurchaseInvoiceView_atAfterDelete(object source)
        {
            NewClick();
        }
		private bool ExcessView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entExcessHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.Excess, dtVoucherDate.Value, entExcessHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            blnBlockGrid = false;
            return true;
		}

		private void ExcessView_atAfterEditClick(object source, EditClickEventArgs e)
		{
			ApplyLoginUserSettings();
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entExcessHDR.id, ENMVMTTransactionType.Excess);
                            if (GlobalFunctions.blnUsingBarcodePurchase)
                            {                                
                                dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                                return;
                            }
                        }
                    }
                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
                    e.Handled = true;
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
            if (e.KeyCode == Keys.Space)
            {
                //if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                //{
                //    dgDetails.NotifyCurrentCellDirty(true);
                //    BarcodeSearchView frm = new BarcodeSearchView();
                //    if (frm.ShowDialog() == DialogResult.OK)
                //    {
                //        FillBarcodeDetails(frm.BarcodeID);
                //        int index = dgDetails.SelectedCells[0].OwningRow.Index;
                //        dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                //    }
                //    e.Handled = true;
                //}
            }
           
           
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
                int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToInt32();
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Purchase, ENMVMTTransactionType.Excess, null, iDepoID);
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entExcessHDR.id, ENMVMTTransactionType.Excess);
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
                
                ExcessDTL pdtl = getCurrent();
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
                ExcessDTL pdtl = getCurrent();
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
           
            ExcessDTL ExcessDTL = getCurrent();
            if (ExcessDTL != null)
            {
                txtSalesRate.Text = ExcessDTL.SalesRate.ToString(NumberFormat);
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
                    entExcessDTLs.Insert(dgDetails.CurrentRow.Index, new ExcessDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }

        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //ExcessDTL pdtl = (ExcessDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
				ExcessDTL ExcessDTL = getCurrent();
				if(ExcessDTL != null)
				{
					ExcessDTL.SalesRate = txtSalesRate.Text.ToDecimal();
					CalcProfitPercentage();
				}
			}
        }
        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                frmExcessAnalysis frm = new frmExcessAnalysis(entExcessAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
            switch (e.KeyCode)
            {
                
                case Keys.F5:
                    if (btnAnalysis.Enabled == true) { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
                case Keys.F10:
                    if (e.Control)
                    {
                        ANICommon.ShowSerialNumbers(getCurrent(), entExcessHDR.id, ENMVMTTransactionType.Excess);
                        CalcRowAmount();
                        CalcGrand();
                    }
                    break;
            }
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }

        private void CmbDepo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(NewRecord)
            {
                GetSeqNo("");
            }
        }
        #endregion

        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entExcessHDR.Cancelled.toBool())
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
