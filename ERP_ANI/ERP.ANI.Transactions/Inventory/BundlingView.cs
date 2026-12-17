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
    public partial class BundlingView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        atLocalSettings localSett;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        BundlingHDR entBundlingHDR;
        BundlingHDR entOldBundlingHDR;
        List<BundlingDTL> entBundlingDTLs;
        List<BundlingDTL> entOldBundlingDTLs;
        //List<BundlingAnalysisDTL> entBundlingAnalysisDTLs;
        //List<BundlingAnalysisDTL> entOldBundlingAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        int iCurrencyID, iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseAccount;
        string NumberFormat;
        string sQtyFormat;
        bool blnSanctioningRequired = false;
        ENMVMTTransactionType transType, transTypeOldHdr, transTypeOldDtl;
        string sKeyChar = "";
        private bool blnBlockGrid = false;
        #endregion
        #region Constructor
        public BundlingView()
        {
            InitializeComponent();
            dgDetails.sGridID = "085B8513-BD38-40FF-88A9-3FBAF1325871";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            iContextID = (int)EnContextID.ANI_BundlingView;
            transType = ENMVMTTransactionType.Bundling;
            bindBundlingDTL.AddingNew += new AddingNewEventHandler(bindBundlingDTL_AddingNew);
            localSett = new atLocalSettings();

        }

        void bindBundlingDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindBundlingDTL.Count)
            {
                bindBundlingDTL.RemoveAt(bindBundlingDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.BundlingHDRs.OrderByDescending(x => x.id)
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
            db = atContext.CreateContext();
            int _id = db.BundlingHDRs.Where(x => x.VoucherNo == sVNo).Select(x => x.id).FirstOrDefault();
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
        override public void ReLoadData(int BundlingHDRID)
        {
            db = atContext.CreateContext();

            entBundlingHDR = db.BundlingHDRs.Where(x => x.id == BundlingHDRID).SingleOrDefault();
            entBundlingHDR.CopyTo(entOldBundlingHDR, true);

            if (entOldBundlingHDR.UnBundling.toBool())
            {
                transTypeOldHdr = ENMVMTTransactionType.UnBundlingHDR;
                transTypeOldDtl = ENMVMTTransactionType.UnBundlingDTL;
            }
            else
            {
                transTypeOldHdr = ENMVMTTransactionType.BundlingHDR;
                transTypeOldDtl = ENMVMTTransactionType.BundlingDTL;
            }

            if (entBundlingHDR != null)
            {
                NewRecord = false;
                txtVoucherNo.Text = entBundlingHDR.VoucherNo;
                dtVoucherDate.Value = entBundlingHDR.VoucherDate.Value;
                txtRemarks.Text = entBundlingHDR.Remarks;
                CmbDepo.SelectedValue = entBundlingHDR.FK_DepoBranchID;
                rdoUnBundle.Checked = entBundlingHDR.UnBundling.toBool();
                rdoBundle.Checked = !rdoUnBundle.Checked;
                if (!entBundlingHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entBundlingHDR.Cancelled.toBool())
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
                Product p = db.Products.Where(x => x.id == entBundlingHDR.FK_ProductID).SingleOrDefault();
                if (p != null)
                {
                    entBundlingHDR.ProductName = p.Name;
                    entBundlingHDR.ProductCode = p.Code;
                }
                BindBundleGrid();
                foreach (DataGridViewRow dvRow in dgBundle.Rows)
                {
                    BundlingHDR objHDR = (BundlingHDR)dvRow.DataBoundItem;
                    if (objHDR != null && objHDR.FK_ProductID != null)
                    {
                        LoadGridCombosRowWise(dvRow, objHDR.FK_ProductID.toInt32());
                    }
                }

                var CurrentDtl = (from pdtl in db.BundlingDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_BundlingHDRID == entBundlingHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                });
                entBundlingDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                entOldBundlingDTLs = new List<BundlingDTL>(entBundlingDTLs);
                //entBundlingAnalysisDTLs = db.BundlingAnalysisDTLs.Where(x => x.FK_BundlingHDRID == entBundlingHDR.id).ToList();
                //entOldBundlingAnalysisDTLs = new List<BundlingAnalysisDTL>(entBundlingAnalysisDTLs);

                int hdrid = entBundlingHDR.id;

                BindGrid();
                foreach (DataGridViewRow dvRow in dgDetails.Rows)
                {
                    BundlingDTL objDTL = (BundlingDTL)dvRow.DataBoundItem;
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
        private void UpdateComponentsQty(decimal dcBundleOldQty, decimal dcBundleNewQty)
        {
            foreach (var dtl in entBundlingDTLs)
            {
                dtl.Qty *= dcBundleNewQty / dcBundleOldQty ;
                dtl.Amount = dtl.Rate * dtl.Qty;
            }
            BindGrid();
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                BundlingDTL objDTL = (BundlingDTL)dvRow.DataBoundItem;
                if (objDTL != null && objDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                }
            }
            CalcCost();
            CalcGrand();
        }
        private void CalcCost()
        {
            BundlingHDR bundlHdr = (BundlingHDR)dgBundle.Rows[0].DataBoundItem;
            if (bundlHdr != null)
            {
                if ((bundlHdr.Qty ?? 0) == 0)
                {
                    bundlHdr.Cost = 0;
                }
                else
                {
                    bundlHdr.Cost = (entBundlingDTLs.Sum(x => x.Amount) / bundlHdr.Qty).ToDecimal();
                }

            }
        }
        private void FillBundleProduct(int _ProductID)
        {
            BundlingHDR bundleHdr = getCurrentBundle();
            if (bundleHdr != null)
            {
                Product p = db.Products.Where(x => x.id == _ProductID).Single();
                if (p != null)
                {
                    bundleHdr.ProductCode = p.Code;
                    bundleHdr.ProductName = p.Name;
                    bundleHdr.FK_ProductID = p.id;
                    SelectBundleProductRate();
                }
            }
            if (dgBundle.CurrentRow != null)
            {
                dgBundle.CurrentRow.Cells[col_Bund_SlNo.Name].Value = dgBundle.CurrentRow.Cells[col_Bund_SlNo.Name].RowIndex + 1;
            }
        }
        private void SelectBundleProductRate()
        {
            BundlingHDR bundleHdr = getCurrentBundle();
            if (bundleHdr != null)
            {
                int? _productid = bundleHdr.FK_ProductID;
                int? _batchid = bundleHdr.FK_BatchID;
                int? _rateid = bundleHdr.FK_RateID;
                int? _unitid = bundleHdr.FK_UnitID;
                string _usertype1 = bundleHdr.UserType1;
                string _usertype2 = bundleHdr.UserType2;
                string _usertype3 = bundleHdr.UserType3;
                string _usertype4 = bundleHdr.UserType4;

                List<ProductRates> selectedRates = aniHelper.SelectRateFromProduct(_productid, _batchid, _rateid, _unitid);
                if(selectedRates.Count > 0)
                {
                    ProductRates prates = selectedRates.First();
                    if(prates != null)
                    {
                        bundleHdr.Rate = prates.SalesRate;
                    }
                    else
                    {
                        bundleHdr.Rate = 0;
                    }
                }
                else
                {
                    bundleHdr.Rate = 0;
                }
                if(bundleHdr.Qty == null)
                {
                    bundleHdr.Qty = 1;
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
            //Depo
            int ibranchtype = (int)ENMVBranchType.Depot;
            List<Branch> entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref CmbDepo, entdepoBranches, "Name", "id");

            //Multirate
            List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
        }
        private void CalcBundleAmount()
        {
            BundlingHDR bundleHdr = getCurrentBundle();
            if(bundleHdr != null)
            {
                bundleHdr.Amount = (bundleHdr.Rate ?? 0) * (bundleHdr.Qty ?? 0);
                bundleHdr.GrossAmount = bundleHdr.Amount;
                CalcCost();
            }
        }
        private void CalcRowAmount()
        {
            BundlingDTL bundlingDTL = getCurrent();
            if (bundlingDTL == null) { return; }
            bundlingDTL.Amount = bundlingDTL.Rate * bundlingDTL.Qty;
            CalcCost();
        }
        private void Clear()
        {
            try
            {
                entBundlingHDR = new BundlingHDR();
                entOldBundlingHDR = new BundlingHDR();
                entBundlingDTLs = db.BundlingDTLs.Where("1=2").ToList();
                entOldBundlingDTLs = new List<BundlingDTL>(entBundlingDTLs);
                //entBundlingAnalysisDTLs = db.BundlingAnalysisDTLs.Where("1=2").ToList();
                //entOldBundlingAnalysisDTLs = new List<BundlingAnalysisDTL>(entBundlingAnalysisDTLs);
                entUserType1 = new List<UserType1>();
                entUserType2 = new List<UserType2>();
                entUserType3 = new List<UserType3>();
                entUserType4 = new List<UserType4>();
                CmbDepo.SelectedIndex = -1;
                lblStatus.Visible = false;
                dtVoucherDate.Value = DateTime.Now;
                rdoBundle.Checked = true;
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
            int iPurchaseTypeID = 0;
            int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)transType, iPurchaseTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);

        }
        private void CalcGrand()
        {
            if (entBundlingDTLs.Count > 0)
            {
                lblTotQty.Value = entBundlingDTLs.Sum(x => x.Qty + x.FreeQty.ToDecimal()).ToDecimal();
                lblGrandTotal.Value = entBundlingDTLs.Sum(x => x.Amount).ToDecimal();
                RecalculateAnalysis();
            }
        }
        private void SelectProductDetails()
        {
            BundlingDTL bundlingDTL = (BundlingDTL)dgDetails.CurrentRow.DataBoundItem;
            if (bundlingDTL != null)
            {
                bundlingDTL.Rate = aniHelper.SelectRateFromProduct(bundlingDTL, db, ENMVMTTransactionType.Purchase, null);
                bundlingDTL.InclusiveRate = bundlingDTL.Rate;
                if(bundlingDTL.Qty == null)
                {
                    bundlingDTL.Qty = 1;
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
            BundlingDTL BundlingDTL = getCurrent();
            if (BundlingDTL != null)
            {
                txtSalesRate.Text = getSalesRate(BundlingDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                BundlingDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            BundlingDTL BundlingDTL = getCurrent();
            if (BundlingDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(BundlingDTL.Rate.ToDecimal(), BundlingDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                BundlingDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            BundlingDTL BundlingDTL = getCurrent();
            if (BundlingDTL != null)
            {
                prdToolTip.RefreshDetails(BundlingDTL.FK_ProductID.toInt32(), BundlingDTL.FK_BatchID, BundlingDTL.FK_UnitID, BundlingDTL.FK_RateID,
                    BundlingDTL.UserType1, BundlingDTL.UserType2, BundlingDTL.UserType3, BundlingDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            txtSalesRate.Format = NumberFormat;
            txtprofitperc.Format = NumberFormat;
            blnSanctioningRequired = false;// GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInBundling);
                                           //btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            CmbDepo.Visible = GlobalFunctions.blnSubDepo;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();

            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultPurchaseAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseAccount).Single().Value.toInt32();

        }
        private void ApplyDefaultSettingstoCombos()
        {
            CmbDepo.SelectedValue = iDefaultDepo;
        }
        private void RecalculateAnalysis()
        {
            //if (lblGrandTotal.Value <= 0) { return; }
            //foreach (BundlingAnalysisDTL dtl in entBundlingAnalysisDTLs)
            //{
            //    dtl.Value = (lblGrandTotal.Value * dtl.Percentage/ 100).ToDecimal();
            //}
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
            int hdrid = entBundlingHDR.id;
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.BundlingHDR);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.BundlingDTL);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.UnBundlingHDR);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.UnBundlingDTL);
            foreach (BundlingDTL bundlingDTL in entBundlingDTLs)
            {
                if (bundlingDTL.FK_ProductID != null)
                {
                    db.BundlingDTLs.DeleteObject(bundlingDTL);

                    aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, bundlingDTL);
                }
            }
            aniHelper.DeleteInventory(ref db, transTypeOldHdr, entBundlingHDR, entBundlingHDR);
            //foreach (BundlingAnalysisDTL purchaseAnalysis in entBundlingAnalysisDTLs)
            //{
            //    db.BundlingAnalysisDTLs.DeleteObject(purchaseAnalysis);
            //}
            aniHelper.DeleteVoucher(entBundlingHDR.FK_VoucherHdrID, ref db);            
            db.BundlingHDRs.DeleteObject(entBundlingHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entBundlingHDR.Cancelled = true;
            int hdrid = entBundlingHDR.id;
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.BundlingHDR);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.BundlingDTL);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.UnBundlingHDR);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.UnBundlingDTL);
            foreach (BundlingDTL bundlingDTL in entBundlingDTLs)
            {
                if (bundlingDTL.FK_ProductID != null)
                {
                    aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, bundlingDTL);
                }
            }

            aniHelper.DeleteInventory(ref db, transTypeOldHdr, entBundlingHDR, entBundlingHDR);
            db.ObjectStateManager.ChangeObjectState(entBundlingHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void LoadGridCombosRowWise(DataGridViewRow _CurrentRow, int _ProductID)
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
                FillProduct(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ProductID.Name].Value == null) { return; }
                _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProduct(_productID);
            }
        }
        private bool IsNewComboItemAllowed(DataGridViewColumn col)
        {
            return col.Name != col_MultiRate.Name && col.Name != col_Unit.Name
                && col.Name != col_Bund_MultiRate.Name && col.Name != col_Bund_Unit.Name;
        }
        private void FillLastProductsInBundle()
        {
            entBundlingDTLs = new List<BundlingDTL>();
            BindGrid();
            if (dgBundle.Rows.Count > 0)
            {
                BundlingHDR currBundle = (BundlingHDR)dgBundle.Rows[0].DataBoundItem;
                if (currBundle != null)
                {
                    BundlingHDR lastBundleHdr = db.BundlingHDRs
                        .Where(x => x.FK_ProductID == currBundle.FK_ProductID).OrderByDescending(x => x.id).FirstOrDefault();
                    if (lastBundleHdr != null)
                    {
                        currBundle.Qty = lastBundleHdr.Qty;
                        BindBundleGrid();
                        foreach (DataGridViewRow dvRow in dgBundle.Rows)
                        {
                            BundlingHDR objHDR = (BundlingHDR)dvRow.DataBoundItem;
                            if (objHDR != null && objHDR.FK_ProductID != null)
                            {
                                LoadGridCombosRowWise(dvRow, objHDR.FK_ProductID.toInt32());
                            }
                        }

                        List<BundlingDTL> lastBundleDtls = db.BundlingDTLs
                            .Where(x => x.FK_BundlingHDRID == lastBundleHdr.id).OrderBy(x => x.SlNo).ToList();
                        foreach (BundlingDTL dtl in lastBundleDtls)
                        {
                            BundlingDTL newDtl = new BundlingDTL();
                            dtl.CopyTo(newDtl);
                            entBundlingDTLs.Add(newDtl);
                        }
                        var CurrentDtl = (from pdtl in entBundlingDTLs
                                          join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                          select new { pdtl, prd }).ToList();
                        CurrentDtl.ForEach(x =>
                        {
                            x.pdtl.ProductCode = x.prd.Code;
                            x.pdtl.ProductName = x.prd.Name;
                        });
                        BindGrid();
                        foreach (DataGridViewRow dvRow in dgDetails.Rows)
                        {
                            BundlingDTL objDTL = (BundlingDTL)dvRow.DataBoundItem;
                            if (objDTL != null && objDTL.FK_ProductID != null)
                            {
                                LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                            }
                        }
                        CalcCost();
                    }
                }
            }
        }
        #endregion
        #region Bundle Grid Methods
        private void BindBundleGrid()
        {
            try
            {
                dgBundle.AutoGenerateColumns = false;
                bindBundlingHDR.DataSource = null;
                bindBundlingHDR.DataSource = entBundlingHDR;
                dgBundle.DataSource = bindBundlingHDR;
            }
            catch (Exception)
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
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name)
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
            if (dgBundle.CurrentCell is DataGridViewComboBoxCell)
            {
                DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgBundle.CurrentCell;
                if (cb.Value != null)
                {
                    SelectBundleProductRate();
                }
            }
            CalcBundleAmount();
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name && entBundlingDTLs.Count > 0)
            {
                decimal dcOldQty = (dgBundle.CurrentCell.Tag ?? 0).ToString2().ToDecimal();
                decimal dcNewQty = (dgBundle.CurrentCell.Value ?? 0).ToString2().ToDecimal();
                if (dcOldQty != 0 && dcOldQty != dcNewQty)
                {
                    if (atMessageBox.Show(MessageKeys.MsgBundleQtyChangedDoYouWantToUpdateComponentQty, MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        UpdateComponentsQty(dcOldQty , dcNewQty);
                    }
                }
            }
        }
        private void dgBundle_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name || dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name || dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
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

                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = IsNewComboItemAllowed(dgBundle.CurrentCell.OwningColumn)
                            ? ComboBoxStyle.DropDown
                            : ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cbBundle_Validated);
                        cb.Validated += new EventHandler(cbBundle_Validated);

                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                else if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress -= new KeyPressEventHandler(textboxBundle_KeyPress);
                        textbox.KeyPress += new KeyPressEventHandler(textboxBundle_KeyPress);
                        textbox.KeyUp -= new KeyEventHandler(textboxBundle_KeyUp);
                        textbox.KeyUp += new KeyEventHandler(textboxBundle_KeyUp);
                        textbox.KeyDown -= new KeyEventHandler(textboxBundle_KeyDown);
                        textbox.KeyDown += new KeyEventHandler(textboxBundle_KeyDown);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void dgBundle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        void cbBundle_Validated(object sender, EventArgs e)
        {
            try
            {

                if (dgBundle.CurrentRow == null) { return; }
                BundlingHDR bHdr = (BundlingHDR)dgBundle.CurrentRow.DataBoundItem;
                if (bHdr == null) { return; }

                if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_UserType1.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType1(cb.Text);
                        }
                        dgBundle.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_UserType2.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType2(cb.Text);
                        }
                        dgBundle.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_UserType3.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType3(cb.Text);
                        }
                        dgBundle.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_UserType4.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType4(cb.Text);
                        }
                        dgBundle.CurrentCell.Value = cb.Text;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        void textboxBundle_KeyDown(object sender, KeyEventArgs e)
        {
            sKeyChar = string.Empty;
            if (e.KeyCode == Keys.Return)
            {
                if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name)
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
                if (textbox.Text.Trim() != "")
                {
                    if (FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodePurchase)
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
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Qty.Name || dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Rate.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Code.Name)
            {
                dgBundle.NotifyCurrentCellDirty(true);
            }
            if (dgBundle.CurrentCell.OwningColumn.Name == col_Bund_Product.Name)
            {
                if (e.KeyChar.IsNotValidSearchChar()) { return; }
                if (e.Handled) { return; }

                e.Handled = true;
                dgDetails.NotifyCurrentCellDirty(true);

                int _SelectedProduct;
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Sales, transType, null, CmbDepo.SelectedValue.ToInt32());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _SelectedProduct = frm.selectedProductID;
                    FillBundleProduct(_SelectedProduct);
                    LoadGridCombosRowWise(dgBundle.CurrentRow, _SelectedProduct);
                    #region Popup Selection
                    if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                    {
                        IInventoryDTL2 _invDtl = (IInventoryDTL2)dgBundle.CurrentRow.DataBoundItem;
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
                            dgBundle.CurrentCell = dgBundle.CurrentRow.Cells[col_Bund_UserType1.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType2)
                        {
                            dgBundle.CurrentCell = dgBundle.CurrentRow.Cells[col_Bund_UserType2.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType3)
                        {
                            dgBundle.CurrentCell = dgBundle.CurrentRow.Cells[col_Bund_UserType3.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType4)
                        {
                            dgBundle.CurrentCell = dgBundle.CurrentRow.Cells[col_Bund_UserType4.Name];
                            return;
                        }
                        //if (GlobalFunctions.blnItemNote)
                        //{
                        //    dgBundle.CurrentCell = dgBundle.CurrentRow.Cells[col_Bund_ItemNote.Name];
                        //    return;
                        //}
                        dgBundle.CurrentCell = dgBundle.CurrentRow.Cells[col_Bund_Qty.Name];
                        SelectBundleProductRate();
                        CalcRowAmount();
                        CalcGrand();
                    }
                    dgBundle.MoveForward();
                    #endregion
                    if (chkFillLastProducts.Checked)
                    {
                        FillLastProductsInBundle();
                    }

                }
                else
                {
                    textbox.Text = "";
                }
            }
        }
        void textboxBundle_KeyUp(object sender, KeyEventArgs e)
        {

            

        }
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (!bindBundlingDTL.AllowNew) { return; }
            dgDetails.CurrentRow.Cells[col_slno.Name].Value = dgDetails.CurrentRow.Cells[col_slno.Name].RowIndex + 1;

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
        private BundlingHDR getCurrentBundle()
        {
            try
            {

                if (dgBundle.CurrentRow != null)
                {
                    BundlingHDR bundlingHDR = (BundlingHDR)dgBundle.CurrentRow.DataBoundItem;
                    return bundlingHDR;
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
        private BundlingDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    BundlingDTL BundlingDTL = (BundlingDTL)dgDetails.CurrentRow.DataBoundItem;
                    return BundlingDTL;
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
                bindBundlingDTL.DataSource = null;
                bindBundlingDTL.DataSource = entBundlingDTLs;
                dgDetails.DataSource = bindBundlingDTL;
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
                //col_Bund_ItemNote.Visible = GlobalFunctions.blnItemNote;
                //col_ItemNote.Visible = GlobalFunctions.blnItemNote;
                entBundlingDTLs = db.BundlingDTLs.Where("1=2").ToList();
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                col_Bund_Barcode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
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

                col_Bund_Barcode.DefaultCellStyle = col_BCode.DefaultCellStyle;
                col_Bund_Amount.DefaultCellStyle = col_Amount.DefaultCellStyle;
                col_Bund_Qty.DefaultCellStyle = col_Qty.DefaultCellStyle;
                col_Bund_Rate.DefaultCellStyle = col_Rate.DefaultCellStyle;
                col_Bund_Cost.DefaultCellStyle = col_Rate.DefaultCellStyle;

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void FillProduct(int _ProductID)
        {
            BundlingDTL pdtl = getCurrent();
            Product p = db.Products.Where(x => x.id == _ProductID).Single();
            pdtl.ProductCode = p.Code;
            pdtl.ProductName = p.Name;
            pdtl.FK_ProductID = _ProductID;
            SelectProductDetails();
            dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);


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
                return MoveForward(cell);
            }
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                BundlingDTL salesDtl = getCurrent();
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
                FillProduct(_productID);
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
                FillProduct(prateUnit.FK_ProductID.toInt32());
                //dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillProduct(prateBatch.FK_ProductID.toInt32());
                dgDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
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
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                ApplyLoginUserSettings();
                PopulateCombos();
                LoadDefaultSettings();
                GetSeqNo("");
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
                dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                btnSetBundleComp.Visible = GlobalFunctions.blnAutoBundleCreation;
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
                GetSeqNo("");
                ApplyDefaultSettingstoCombos();
                dgBundle.CurrentCell = null;
                dgDetails.CurrentCell = null;
                CmbDepo.Focus();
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
                if (txtVoucherNo.Text == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entBundlingDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (CmbDepo.SelectedValue == null) { errProvider.SetError(CmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (rdoUnBundle.Checked && dgBundle.Rows.Count > 0)
                {
                    try
                    {
                        BundlingHDR bundlingHDR = (BundlingHDR)bindBundlingHDR.DataSource;
                        decimal? dcmOldQty = 0;
                        if (!NewRecord)
                        {
                            using (atACCContextEntities db2 = atContext.CreateContext())
                            {
                                var OldDTL = db2.BundlingHDRs.Where(x => x.id == bundlingHDR.id).SingleOrDefault();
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
                        aniHelper.ValidateNegetiveStock(bundlingHDR, NewRecord, CmbDepo.SelectedValue.ToInt32(), dcmOldQty);
                        foreach (DataGridViewRow drow in dgBundle.Rows)
                        {
                            if (bundlingHDR.Qty == null)
                            {
                                drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                                dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                                return false;
                            }
                            if ((bundlingHDR.Qty.ToDecimal() + bundlingHDR.FreeQty.ToDecimal()) == 0)
                            {
                                drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                                dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                                return false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message != "")
                        {
                            dgBundle.Rows[0].ErrorText = ex.Message;
                            return false;
                        }
                    }
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    BundlingDTL BundlingDTL = (BundlingDTL)drow.DataBoundItem;
                    if (BundlingDTL != null && BundlingDTL.FK_ProductID != null)
                    {
                        if (BundlingDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (BundlingDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (BundlingDTL.Qty == null)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((BundlingDTL.Qty.ToDecimal() + BundlingDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if (rdoBundle.Checked)
                        {
                            try
                            {
                                decimal? dcmOldQty = 0;
                                if (!NewRecord)
                                {
                                    using (atACCContextEntities db2 = atContext.CreateContext())
                                    {
                                        var OldDTL = db2.BundlingDTLs.Where(x => x.id == BundlingDTL.id).SingleOrDefault();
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
                                aniHelper.ValidateNegetiveStock(BundlingDTL, NewRecord, CmbDepo.SelectedValue.ToInt32(), dcmOldQty);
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
                ENMVMTTransactionType transTypeHdr, transTypeDtl;
                transTypeHdr = rdoUnBundle.Checked ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
                transTypeDtl = rdoUnBundle.Checked ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;

                #region Saving Bundling  Hdr Entity
                if (dgBundle.Rows.Count > 0) { entBundlingHDR = (BundlingHDR)bindBundlingHDR.DataSource; }
                entBundlingHDR.ContextID = iContextID;
                entBundlingHDR.LocationID = GlobalFunctions.LoginLocationID;
                entBundlingHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entBundlingHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entBundlingHDR.VoucherNo = txtVoucherNo.Text;
                entBundlingHDR.VoucherDate = dtVoucherDate.Value;
                entBundlingHDR.Remarks = txtRemarks.Text;
                entBundlingHDR.FK_DepoBranchID = CmbDepo.SelectedValue.ToString2().ToInt32();
                entBundlingHDR.UnBundling = rdoUnBundle.Checked;
                entBundlingHDR.GrandTotal = lblGrandTotal.Value;
                entBundlingHDR.Sanctioned = !blnSanctioningRequired;
                if (NewRecord)
                {
                    db.BundlingHDRs.AddObject(entBundlingHDR);
                    aniHelper.SaveInventory(ref db, transTypeHdr, entBundlingHDR, entBundlingHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entBundlingHDR, System.Data.EntityState.Modified);
                    aniHelper.DeleteInventory(ref db, transTypeOldHdr, entBundlingHDR, entBundlingHDR);
                    aniHelper.SaveInventory(ref db, transTypeHdr, entBundlingHDR, entBundlingHDR);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldBundlingDTLs.Select(x => new { id = x.id });
                var a2 = entBundlingDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    BundlingDTL delItem = entOldBundlingDTLs.Where(x => x.id == deletedItem.id).First();

                    db.BundlingDTLs.DeleteObject(delItem);
                    entBundlingDTLs.Remove(delItem);
                    aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, delItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                //var an1 = entOldBundlingAnalysisDTLs.Select(x => new { id = x.id });
                //var an2 = entBundlingAnalysisDTLs.Select(y => new { id = y.id });
                //var andeletedItems = an1.Except(an2);
                //foreach (var andeletedItem in andeletedItems)
                //{
                //    BundlingAnalysisDTL andelItem = entOldBundlingAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                //    db.BundlingAnalysisDTLs.DeleteObject(andelItem);
                //    entBundlingAnalysisDTLs.Remove(andelItem);
                //}
                #endregion
                #region Adding or Updating BundlingDTLs
                foreach (BundlingDTL bundlingDTL in bindBundlingDTL.List)
                {
                    if (bundlingDTL.FK_ProductID != null)
                    {
                        bundlingDTL.FK_BundlingHDRID = entBundlingHDR.id;
                        bundlingDTL.ContextID = iContextID;
                        bundlingDTL.LocationID = GlobalFunctions.LoginLocationID;
                        bundlingDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (bundlingDTL.FK_RateID == 0)
                        {
                            bundlingDTL.FK_RateID = null;
                        }
                        if (bundlingDTL.FK_BatchID == 0)
                        {
                            bundlingDTL.FK_BatchID = null;
                        }
                        if (db.BundlingDTLs.Where(x => x.id == bundlingDTL.id).ToList().Count == 0)
                        {
                            db.BundlingDTLs.AddObject(bundlingDTL);
                            aniHelper.SaveInventory(ref db, transTypeDtl, entBundlingHDR, bundlingDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(bundlingDTL, System.Data.EntityState.Modified);
                            aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, bundlingDTL);
                            aniHelper.SaveInventory(ref db, transTypeDtl, entBundlingHDR, bundlingDTL);
                        }
                    }
                }
                #endregion
                #region Adding or Updating of Analysis
                //foreach (BundlingAnalysisDTL anlysisdtl in entBundlingAnalysisDTLs)
                //{
                //    anlysisdtl.FK_BundlingHDRID = entBundlingHDR.id;
                //    anlysisdtl.ContextID = iContextID;
                //    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                //    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                //    if (db.BundlingAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                //    {
                //        db.BundlingAnalysisDTLs.AddObject(anlysisdtl);
                //    }
                //    else
                //    {
                //        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                //    }
                //}
                #endregion
                #region Updating SalesRate and Cost
                if (chkUpdateSalesRate.Checked || chkUpdateCost.Checked)
                {
                    ProductRates productRate = aniHelper.GetDefaultRate(db, entBundlingHDR.FK_ProductID.ToInt32());
                    if (productRate != null)
                    {
                        if (chkUpdateCost.Checked) { productRate.PurchaseRate = entBundlingHDR.Cost; }
                        if (chkUpdateSalesRate.Checked) { productRate.SalesRate = entBundlingHDR.Rate; }
                        db.ObjectStateManager.ChangeObjectState(productRate, System.Data.EntityState.Modified);

                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.Bundling, entBundlingHDR.id);
                }
                #endregion
                db.SaveChanges();
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {


                    //if Unbundle status changed on edit , delete all barcode transactions, else delete only deleted dtls
                    if (transTypeHdr != transTypeOldHdr)
                    {
                        if (!entOldBundlingHDR.UnBundling.toBool())
                        {
                            aniHelper.DeleteBarcodeTrans(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.BundlingHDR);
                            aniHelper.DeleteBarcodeTrans(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.BundlingDTL);
                        }
                        else
                        {
                            aniHelper.DeleteBarcodeTrans(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.UnBundlingHDR);
                            aniHelper.DeleteBarcodeTrans(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.UnBundlingDTL);
                        }
                    }
                    else
                    {
                        if (!entOldBundlingHDR.UnBundling.toBool())
                        {
                            aniHelper.RevertPreviousQty(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.BundlingHDR);
                            aniHelper.RevertPreviousQty(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.BundlingDTL);
                        }
                        else
                        {
                            aniHelper.RevertPreviousQty(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.UnBundlingHDR);
                            aniHelper.RevertPreviousQty(ref db, iContextID, entBundlingHDR.id, ENMVMTTransactionType.UnBundlingDTL);
                        }
                        foreach (var deletedItem in deletedItems)
                        {
                            if (!entOldBundlingHDR.UnBundling.toBool())
                            {
                                aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entBundlingHDR.id, deletedItem.id, ENMVMTTransactionType.BundlingDTL);
                            }
                            else
                            {
                                aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entBundlingHDR.id, deletedItem.id, ENMVMTTransactionType.UnBundlingDTL);
                            }
                        }
                    }
                }

                int i = 1;

                foreach (BundlingDTL bundlingDtl in bindBundlingDTL.List)
                {
                    if (bundlingDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)bundlingDtl;
                        aniHelper.CreateNewBarcode(i, ref db, entBundlingHDR, inventoryDtl, transTypeDtl);
                    }
                    i++;
                }
                aniHelper.CreateNewBarcode(i, ref db, entBundlingHDR, entBundlingHDR, transTypeHdr);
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
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_TB_ANI_BundlingHDR_VoucherNo"))
                    {
                        return PurchaseInvoiceView_atSaveClick(source, e);
                    }
                }

                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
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
                e.MVTransactionType = (int)transType;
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
                OpeningStockSearch entBundlingSearch = new OpeningStockSearch(); // Same Field as Opening Stock
                ReLoadData(e.GetSelectedEntity().Cast(entBundlingSearch).Id);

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
        private bool BundlingView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entBundlingHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show(MessageKeys.MsgYouCannotEditTransactionsOfOtherBranch);
                return false;
            }
            if (aniHelper.IsEditLocked(transType, dtVoucherDate.Value, entBundlingHDR.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                return false;
            }
            if (db.SalesBundlingMappings.Any(x => x.FK_BundlingHDRID == entBundlingHDR.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouCannotEditTransactionGeneratedFromSalesInvoice);
                return false;
            }
            if (db.POSBundlingMappings.Any(x => x.FK_BundlingHDRID == entBundlingHDR.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouCannotEditTransactionGeneratedFromPOS);
                return false;
            }
            blnBlockGrid = false;

            return true;
        }
        private void BundlingView_Shown(object sender, EventArgs e)
        {
            dgBundle.CurrentCell = null;
        }
        private void BundlingView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        private bool PurchaseInvoiceView_atPrint(object source)
        {

            if (entBundlingHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Bundling", entBundlingHDR.id, 0, GlobalFunctions.blnPrintPreview);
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
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Sales, transType, null, CmbDepo.SelectedValue.ToInt32());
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
                            //if (GlobalFunctions.blnItemNote)
                            //{
                            //    dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_ItemNote.Name];
                            //    return;
                            //}
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Qty.Name];
                            SelectProductDetails();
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

                BundlingDTL pdtl = getCurrent();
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
                BundlingDTL pdtl = getCurrent();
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
            if (dgDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                if (cb.Value != null)
                {
                    SelectProductDetails();

                    //  dgDetails.Invalidate();
                }
            }
            CalcRowAmount();
            CalcGrand();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            BundlingDTL BundlingDTL = getCurrent();
            if (BundlingDTL != null)
            {
                txtSalesRate.Text = BundlingDTL.SalesRate.ToString(NumberFormat);
                CalcProfitPercentage();
            }
            else
            {
                //txtSalesRate.Text = "0.00";
                //txtprofitperc.Text = "0.00";
            }
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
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
        private void CmbDepo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (NewRecord)
            {
                GetSeqNo("");
            }
        }
        private void txtprofitperc_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.IsNumericKey())
            {
                CalcSalesRate();
            }
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.IsNumericKey())
            {
                BundlingDTL BundlingDTL = getCurrent();
                if (BundlingDTL != null)
                {
                    BundlingDTL.SalesRate = txtSalesRate.Text.ToDecimal();
                    CalcProfitPercentage();
                }
            }
        }

        private void dgBundle_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            dgBundle.CurrentCell.Tag = dgBundle.CurrentCell.Value;
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }

        private void btnSetBundleComp_Click(object sender, EventArgs e)
        {
            BundleComponentsView view = new BundleComponentsView();
            view.StartPosition = FormStartPosition.Manual;
            view.Left = this.Parent.Parent.Parent.Left + this.Parent.Parent.Left + this.Parent.Left + this.Left;
            view.Top = this.Parent.Parent.Parent.Top + this.Parent.Parent.Top + this.Parent.Top + this.Top;
            this.Hide();
            view.ShowDialog();
            this.Show();
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                //frmBundlingAnalysis frm = new frmBundlingAnalysis(entBundlingAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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

                case Keys.F3:
                    chkFillLastProducts.Checked = !chkFillLastProducts.Checked;
                    if (chkFillLastProducts.Checked) { FillLastProductsInBundle(); }
                    break;
                case Keys.F5:
                    if (btnAnalysis.Enabled == true) { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
            }
        }
        #endregion
        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entBundlingHDR.Cancelled.toBool())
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
            if (sett.ShowDialog() == DialogResult.OK)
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
