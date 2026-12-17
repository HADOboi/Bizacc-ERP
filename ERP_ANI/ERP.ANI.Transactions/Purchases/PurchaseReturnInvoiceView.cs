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
using System.Reflection;
using System.Data.Entity.Core.Objects.DataClasses;
using atACC.ANI.Transactions.Sales.SubForms;

namespace atACC.ANI.Transactions
{
    public partial class PurchaseReturnInvoiceView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Product> entProducts;
        List<ProductBatch> entProductBatches;
        List<ProductUnit> entProductUnits;
        List<ProductRates> entProductRates;
        List<PurchaseReturnMapping> entPurchaseReturnMappingsOld;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        List<MultiRate> entMultirates;

        List<PurchaseReturnDTL> entPurchaseReturnDTLs;
        List<PurchaseReturnDTL> entOldPurchaseReturnDTLs;
        List<PurchaseReturnAdjustment> entPurchaseReturnAdjustments;
        List<PurchaseReturnAdjustment> entOldPurchaseReturnAdjustments;
        List<PurchaseReturnAnalysisDTL> entPurchaseReturnAnalysisDTLs;
        List<PurchaseReturnAnalysisDTL> entOldPurchaseReturnAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entPurchaseType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        PurchaseReturnHDR entPurchaseReturnHDR;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entPurchaseAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        VoucherHDR entVoucherHdr;
        VoucherHDR entVoucherHdrAgentCommission;
        atLocalSettings localSett;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseReturnAccount, iDefaultPurchaseType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        decimal AgentCommissionValue = 0;
        decimal AgentCommissionValuefromView = 0;
        decimal PrevAgentCommissionPerc = 0;
        int AgentLedgerID;
        bool blnSanctioningRequired = false;
		ENMVMTTransactionType transType;
        int iBillMultirate;
		string sKeyChar = "";
        SerializationHelper _serHelper;
        List<Agent> entAgents;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
        #endregion
        #region SlabCalculations
        private void TaxCalculations(IInventoryDTL purchaseReturnDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
        {
            aniHelper.TaxCalculations(purchaseReturnDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.Purchase, cell, cmbPurchaseType.SelectedValue.ToString2().ToInt32(), blnUpdateAddDiscAmount);
        }
        #endregion
        #region AdditionalDiscount Calculations
        private void CalculateAdditionalDiscountPercentage()
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entPurchaseReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseReturnDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entPurchaseReturnDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal() + entPurchaseReturnDTLs.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entPurchaseReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseReturnDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entPurchaseReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseReturnDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal() + entPurchaseReturnDTLs.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else
            {
                lblGross.Value = entPurchaseReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

                if (lblGross.Value > 0 && txtAddDiscAmount.Value > 0)
                {
                    txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / lblGross.Value), NumberFormat.Substring(1, 1).ToInt32());
                }
                else
                {
                    txtAddDiscPerc.Value = 0m;
                }

            }

        }
        private void SplitAdditionalDiscount(bool blnFromPercentage)
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                //PurchaseReturnDTL.AddnlDiscount = (PurchaseReturnDTL.GrossAmount - (PurchaseReturnDTL.SlabDiscount + PurchaseReturnDTL.SpcialDiscount)) * PurchaseReturnDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // PurchaseReturnDTL.AddnlDiscount = (PurchaseReturnDTL.GrossAmount - PurchaseReturnDTL.SlabDiscount) * PurchaseReturnDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // PurchaseReturnDTL.AddnlDiscount = (PurchaseReturnDTL.GrossAmount - PurchaseReturnDTL.SpcialDiscount) * PurchaseReturnDTL.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);
            }
            CalcNetTotal(blnFromPercentage);
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (entPurchaseReturnDTLs.Count <= 0) { return; }
            lblGross.Value = entPurchaseReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (PurchaseReturnDTL PurchaseReturnDTL in entPurchaseReturnDTLs)
            {
                if (PurchaseReturnDTL.FK_ProductID != null)
                {
                    PurchaseReturnDTL.GrossAmount = (PurchaseReturnDTL.Qty * PurchaseReturnDTL.Rate).ToDecimal();
                    PurchaseReturnDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    PurchaseReturnDTL.AddnlDiscount = PurchaseReturnDTL.GrossAmount * PurchaseReturnDTL.AddnlDiscPerc / 100;
                    PurchaseReturnDTL.AddnlDiscount = Math2.Round(PurchaseReturnDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    TaxCalculations(PurchaseReturnDTL);
                }
            }
            dgDetails.Refresh();

            //Adjust round off error
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = entPurchaseReturnDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                PurchaseReturnDTL pdtl = entPurchaseReturnDTLs.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
                TaxCalculations(pdtl, null, false);
                dgDetails.Refresh();
            }
            else
            {
                txtAddDiscAmount.Value = entPurchaseReturnDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
            }
        }
        #endregion
        #region Constructor
        public PurchaseReturnInvoiceView()
        {
            InitializeComponent();
            dgDetails.sGridID = "F1101D25-D422-4509-972A-2E0E88E533BE";
            db = atContext.CreateContext();
            _serHelper = new SerializationHelper();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_PurchaseReturn;
			transType = ENMVMTTransactionType.PurchaseReturn;
            bindPurchaseDtl.AddingNew += new AddingNewEventHandler(bindPurchaseReturnDTL_AddingNew);
            localSett = new atLocalSettings();
            
        }
        void bindPurchaseReturnDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindPurchaseDtl.Count)
            {
                bindPurchaseDtl.RemoveAt(bindPurchaseDtl.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.PurchaseReturnHDRs.OrderByDescending(x => x.id)
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0){ txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.PurchaseReturnHDRs.Where(x => x.VoucherNo == sVNo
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
                int iTypeID = cmbPurchaseType.SelectedValue == null ? 0 : cmbPurchaseType.SelectedValue.ToInt32();
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                cmbPurchaseType.SelectedValue = iTypeID;
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        public override void ReLoadData(int PurchaseReturnHDRID)
        {
            db = atContext.CreateContext();

            entPurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == PurchaseReturnHDRID).SingleOrDefault();
            if (entPurchaseReturnHDR != null)
            {
                #region Add Inactive Accounts
                #region Supplier
                if (entCashorParty.Where(x => x.id == entPurchaseReturnHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entPurchaseReturnHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region PurchaseReturnAccount
                if (entPurchaseAccounts.Where(x => x.id == entPurchaseReturnHDR.FK_PurchaseAccountID).ToList().Count == 0)
                {
                    AccountLedger _PurchaseAcc = new AccountLedger();
                    _PurchaseAcc = db.AccountLedgers.Where(x => x.id == entPurchaseReturnHDR.FK_PurchaseAccountID).SingleOrDefault();
                    entPurchaseAccounts.Add(_PurchaseAcc);
                    objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entPurchaseReturnHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entPurchaseReturnHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Agent
                if (entPurchaseReturnHDR.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entPurchaseReturnHDR.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entPurchaseReturnHDR.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion
                #endregion

                NewRecord = false;
                txtVoucherNo.Text = entPurchaseReturnHDR.VoucherNo;
                dtVoucherDate.Value = entPurchaseReturnHDR.VoucherDate.Value;
                if (entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID != null && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    List<VoucherDTL> AgentCommissionDTL = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID && x.FK_AccountID != 45).ToList();
                    AgentCommissionValue = AgentCommissionDTL.Select(x => x.HomeCurrencyAmount.ToDecimal()).FirstOrDefault();
                    PrevAgentCommissionPerc = AgentCommissionValue / (entPurchaseReturnHDR.GrandTotal.Value * entPurchaseReturnHDR.ExRate.Value) * 100;
                }

                txtRemarks.Text = entPurchaseReturnHDR.Remarks;
                cmbDepot.SelectedValue = entPurchaseReturnHDR.FK_DepoBranchID;
                txtAdnlRoundoff.Value = entPurchaseReturnHDR.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entPurchaseReturnHDR.FK_CashAccountID;
                cmbPurchaseAccount.SelectedValue = entPurchaseReturnHDR.FK_PurchaseAccountID;
                cmbCurrency.SelectedValue = entPurchaseReturnHDR.FK_CurrencyHdrID;
                cmbPurchaseType.SelectedValue = entPurchaseReturnHDR.FK_PurchaseType;
                dtPartyVoucherDate.Value = entPurchaseReturnHDR.PartyVoucherDate.ToDateTime();
                if (entPurchaseReturnHDR.FK_AgentID != null)
                { cmbAgent.SelectedValue = entPurchaseReturnHDR.FK_AgentID; }
                else { cmbAgent.SelectedIndex = -1; }
                if (!entPurchaseReturnHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entPurchaseReturnHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entPurchaseReturnHDR.ExRate.ToDecimal();
                txtDueDays.Value = entPurchaseReturnHDR.DueDays.ToDecimal();
                txtPartyName.Text = entPurchaseReturnHDR.PartysName;
                txtPartyVno.Text = entPurchaseReturnHDR.PartysVno;
                txtRemarks.Text = entPurchaseReturnHDR.Remarks;
                txtAddDiscAmount.Value = entPurchaseReturnHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entPurchaseReturnHDR.AddnlDiscountPerc.ToDecimal();

                var CurrentDtl = (from pdtl in db.PurchaseReturnDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_PurchaseReturnHDRID == entPurchaseReturnHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                    if (col_OtherUnit.Visible)
                        x.pdtl.OtherUnit = aniHelper.GetQtyinOtherUnit(x.pdtl.FK_ProductID, x.pdtl.Qty, x.pdtl.FreeQty, x.pdtl.FK_UnitID);
                });
                entPurchaseReturnDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldPurchaseReturnDTLs = new List<PurchaseReturnDTL>(entPurchaseReturnDTLs);
                entPurchaseReturnAdjustments = db.PurchaseReturnAdjustments.Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHDR.id).ToList();
                entOldPurchaseReturnAdjustments = new List<PurchaseReturnAdjustment>(entPurchaseReturnAdjustments);
                entPurchaseReturnAnalysisDTLs = db.PurchaseReturnAnalysisDTLs.Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHDR.id).ToList();
                entOldPurchaseReturnAnalysisDTLs = new List<PurchaseReturnAnalysisDTL>(entPurchaseReturnAnalysisDTLs);

                int hdrid = entPurchaseReturnHDR.id;
                //List<ProductRates> _productRates = (from osdtl in db.PurchaseReturnDTLs
                //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
                //                                    where osdtl.FK_PurchaseReturnHDRID == hdrid
                //                                    select prd).ToList();
                bool blnGridAllowNew = true;
                foreach (PurchaseReturnDTL stkdtl in entPurchaseReturnDTLs)
                {
                    if (stkdtl.FK_ProductID != null)
                    {
                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.PurchaseReturn, stkdtl.FK_ProductID, hdrid, stkdtl.id);
                        //if (_productRates.Any(x => x.id == stkdtl.FK_ProductRateID))
                        //{
                        //    ProductRates prate = _productRates.Where(x => x.id == stkdtl.FK_ProductRateID).FirstOrDefault();
                        //    stkdtl.SalesRate = prate.SalesRate;
                        //}
                        #region Filling Mapping DTL
                        entPurchaseReturnMappingsOld = db.PurchaseReturnMappings
                .Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHDR.id).ToList();
                        PurchaseReturnMapping preturnMapp = entPurchaseReturnMappingsOld
                            .Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHDR.id && x.FK_PurchaseReturnDTLID == stkdtl.id).SingleOrDefault();
                        if (preturnMapp != null)
                        {
                            if (preturnMapp.FK_PurchaseInvoiceHDRID != null)
                            {
                                stkdtl.PurchaseHDRID = preturnMapp.FK_PurchaseInvoiceHDRID;
                                stkdtl.PurchaseDTLID = preturnMapp.FK_PurchaseInvoiceDTLID;
                                bindPurchaseDtl.AllowNew = false;
                                blnGridAllowNew = false;
                            }
                        }
                        #endregion
                    }
                }
                bindPurchaseDtl.AllowNew = blnGridAllowNew;
                BindGrid();
                ReloadGridCombos();
                CalcTotalAdjustments();
                CalcNetTotal();
                LoadFullSerialNo();
            }
        }
        #endregion
        #region Private Methods
        
        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                PurchaseReturnDTL invDTL = (PurchaseReturnDTL)dvRow.DataBoundItem;
                if (invDTL != null && invDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, invDTL.FK_ProductID.toInt32());
                }
            }
        }
        private void LoadProducts()
        {
            entProducts = db.Products.Where("1=2").ToList();
        }
        private void initEntities()
        {
            int ibranchtype = (int)ENMVBranchType.Depot;
            entParties = db.Parties
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .ToList()
                .OrderBy(x=>x.Name).ToList();
            entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
											.Where(x => x.FK_BranchType == ibranchtype && x.Status == true).OrderBy(x => x.Name).ToList();
            entCashorParty = aniHelper.GetCashorSuppierEntity(db);
            entPurchaseAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53 && x.id != GlobalFunctions.iPurchaseAccountID).OrderBy(x=>x.LedgerName)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)    
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entAgents = db.Agents
               .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
               .OrderBy(x => x.Name).ToList();
            entAgents.Add(new Agent() { id = 0, Name = "None" });

            entPurchaseReturnHDR = new PurchaseReturnHDR();
            entProductRates = db.ProductRates.Where("1=2").ToList();
            entMultirates = db.MultiRates.OrderBy(x=>x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
			entPurchaseType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entPurchaseReturnDTLs = db.PurchaseReturnDTLs.Where("1=2").ToList();
            entOldPurchaseReturnDTLs = new List<PurchaseReturnDTL>(entPurchaseReturnDTLs);
            entPurchaseReturnAdjustments = db.PurchaseReturnAdjustments.Where("1=2").ToList();
            entOldPurchaseReturnAdjustments = new List<PurchaseReturnAdjustment>(entPurchaseReturnAdjustments);
            entPurchaseReturnAnalysisDTLs = db.PurchaseReturnAnalysisDTLs.Where("1=2").ToList();
            entOldPurchaseReturnAnalysisDTLs = new List<PurchaseReturnAnalysisDTL>(entPurchaseReturnAnalysisDTLs);
            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
            entPurchaseReturnMappingsOld = new List<PurchaseReturnMapping>();
            var entPartyNames = db.PurchaseReturnHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
            txtPartyName.LoadSuggest(entPartyNames, "PartyName");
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
            objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
            objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbPurchaseType, entPurchaseType, "Description", "id");
            objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
        }
        private void CalcRowAmount()
        {
            PurchaseReturnDTL purchaseReturnDTL = new PurchaseReturnDTL();
            purchaseReturnDTL = getCurrent();
            TaxCalculations(purchaseReturnDTL, dgDetails.CurrentCell);
        }
        private void CalculateAgentCommission()
        {
            if (AgentCommissionValuefromView == 0)
            {
                if (!NewRecord && entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID != null)
                {
                    AgentCommissionValue = (lblGrandTotal.Value * txtExRate.Value2) * PrevAgentCommissionPerc / 100;
                }
                else
                {
                    int _Agent = cmbAgent.SelectedValue.ToInt32();
                    Agent _AgentList = db.Agents.Where(x => x.id == _Agent).ToList().SingleOrDefault();
                    Decimal CommissionPerc = _AgentList.CommissionPercentage.ToDecimal();
                    AgentCommissionValue = (lblGrandTotal.Value * txtExRate.Value2) * CommissionPerc / 100;
                }
            }
            else if (AgentCommissionValuefromView != 0)
            {
                AgentCommissionValue = AgentCommissionValuefromView;
            }
        }
        private void Clear()
        {
            try
            {
                entPurchaseReturnHDR = new PurchaseReturnHDR();
                cmbDepot.SelectedIndex = -1;
                cmbAgent.SelectedIndex = -1;
                bindPurchaseDtl.AllowNew = true;
                lblNetTot.Value = 0;
                lblTotQty.Value = 0;
                lblStatus.Visible = false;
                lblGross.Value = 0;
                lblTotQty.Value = 0;
                lblTotDiscount.Value = 0;
                lblTotalTax.Clear();
                txtTotalTax.Value = 0;
                lblNetTot.Value = 0;
                lblGrandTotal.Value = 0;
                lblRoundoff.Value = 0;
                dtVoucherDate.Value = DateTime.Now;
                entVoucherHdr = new VoucherHDR();
                ApplyDefaultSettingstoCombos();
                CalcTotalAdjustments();
                ApplyLoginUserSettings();
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                dtOldMappDTL = new DataTable();
                dtOldMappHDR = new DataTable();
                AgentCommissionValue = AgentCommissionValuefromView = PrevAgentCommissionPerc = 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ApplyLoginUserSettings()
        {
            cmbDepot.Enabled = !GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            cmbPurchaseAccount.Enabled = !GlobalFunctions.blnUsrLockSalesAccount;
            if (GlobalFunctions.blnAddnlDiscount)
            {
                col_AddnlDiscount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                col_AddnlDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                txtAddDiscAmount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                txtAddDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                lblAddDiscCap1.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                lblAddDiscCap2.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
            }
            if (GlobalFunctions.blnSpecialDiscount)
            {
                col_SpcialDiscount.Visible = !GlobalFunctions.blnUsrHideSpecialDiscount;
                col_SpcialDiscountPerc.Visible = !GlobalFunctions.blnUsrHideSpecialDiscount;
            }
            if (GlobalFunctions.blnSlabDiscount)
            {
                col_SlabDiscount.Visible = !GlobalFunctions.blnUsrHideSlabDiscount;
                col_SlabDiscPerc.Visible = !GlobalFunctions.blnUsrHideSlabDiscount;
            }
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
            if (!GlobalFunctions.blnRateEdit)
            {
                col_Rate.ReadOnly = col_InclusiveRate.ReadOnly = true;
            }
            else
            {
                if (GlobalFunctions.blnUsrLockRateEdit)
                {
                    col_Rate.ReadOnly = col_InclusiveRate.ReadOnly = true;
                }
                else
                {
                    col_Rate.ReadOnly = col_InclusiveRate.ReadOnly = false;
                }
            }
        }
        private void GetSeqNo(string svno)
        {
            int iPurchaseTypeID = cmbPurchaseType.SelectedValue == null ? 0 : cmbPurchaseType.SelectedValue.ToString().ToInt32();
            int iDepoID = cmbDepot.SelectedValue == null ? 0 : cmbDepot.SelectedValue.ToString().ToInt32();
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.PurchaseReturn, iPurchaseTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entPurchaseReturnDTLs.Count > 0)
            {
                lblGross.Value = entPurchaseReturnDTLs.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entPurchaseReturnDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                if (GlobalFunctions.blnMultiQtyColumnInTransactions)
                {
                    List<int?> unitIDs = entPurchaseReturnDTLs.Select(x => x.FK_UnitID).ToList();
                    List<ProductUnit> productUnits = db.ProductUnits.Where(x => unitIDs.Contains(x.id)).ToList();
                    decimal baseQty = (from dtl in entPurchaseReturnDTLs
                                       join pu in productUnits on dtl.FK_UnitID equals pu.id
                                       select (pu.Name == GlobalFunctions.strMultiUnitName ||
                                        pu.Name == GlobalFunctions.strMultiUnitName2) ? (dtl.Qty ?? 0) : (dtl.Qty ?? 0) / 16
                                       ).Sum();

                    lblTotQty.Value = aniHelper.GetMultiQty(baseQty).ToDecimal();
                }
                if (blnUpdateAddDiscAmount)
                {
                    txtAddDiscAmount.Value = entPurchaseReturnDTLs.Sum(X => X.AddnlDiscount).ToDecimal();
                }
                lblTotDiscount.Value = (entPurchaseReturnDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entPurchaseReturnDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entPurchaseReturnDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entPurchaseReturnDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entPurchaseReturnDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entPurchaseReturnDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entPurchaseReturnDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entPurchaseReturnDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entPurchaseReturnDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entPurchaseReturnDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entPurchaseReturnDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entPurchaseReturnDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;

                lblNetTot.Value = entPurchaseReturnDTLs.Sum(x => x.NetAmount).ToDecimal();
                CalcGrandTotal();
            }
        }
        private void CalcGrandTotal()
        {
            lblGrandTotal.Value = lblNetTot.Value + txtAdjustment.Value;
            if (GlobalFunctions.strRoundoffPurchases != "")
            {
                decimal dcBeforeRoundOff = lblGrandTotal.Value;
                lblGrandTotal.Value = Math2.Round(lblGrandTotal.Value, GlobalFunctions.strRoundoffPurchases.ToInt32());
                lblRoundoff.Value = dcBeforeRoundOff - lblGrandTotal.Value;
            }
            lblGrandTotal.Value = lblGrandTotal.Value + txtAdnlRoundoff.Value;
            txtLocalCurrency.Value = lblGrandTotal.Value * txtExRate.Value2;
            RecalculateAnalysis();
        }
        private void SelectProductDetails()
        {
            PurchaseReturnDTL purchaseReturnDTL = (PurchaseReturnDTL)dgDetails.CurrentRow.DataBoundItem;
            if (purchaseReturnDTL != null)
            {
                purchaseReturnDTL.Rate = aniHelper.SelectRateFromProduct(purchaseReturnDTL, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32())) / txtExRate.Value2;
                purchaseReturnDTL.SalesRate = aniHelper.SelectRateFromProduct(purchaseReturnDTL, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32())) / txtExRate.Value2;
                purchaseReturnDTL.InclusiveRate = purchaseReturnDTL.Rate;

                if (purchaseReturnDTL.Qty == null)
                {
                    purchaseReturnDTL.Qty = 1;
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
            PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
            if (PurchaseReturnDTL != null)
            {
                txtSalesRate.Text = getSalesRate(PurchaseReturnDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                PurchaseReturnDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
            if (PurchaseReturnDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(PurchaseReturnDTL.Rate.ToDecimal(), PurchaseReturnDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                PurchaseReturnDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
            if (PurchaseReturnDTL != null)
            {
                int iDepoID = cmbDepot.SelectedValue == null ? 0 : cmbDepot.SelectedValue.ToInt32();
                prdToolTip.RefreshDetails(PurchaseReturnDTL.FK_ProductID.toInt32(), PurchaseReturnDTL.FK_BatchID, PurchaseReturnDTL.FK_UnitID, PurchaseReturnDTL.FK_RateID,
                    PurchaseReturnDTL.UserType1, PurchaseReturnDTL.UserType2, PurchaseReturnDTL.UserType3, PurchaseReturnDTL.UserType4, NumberFormat,ENMVMTTransactionType.Purchase,iDepoID);
            }
        }
        private ProductRates AddToProductRates(PurchaseReturnDTL PurchaseReturnDTL)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ProductRates prate = new ProductRates();
                prate.ContextID = iContextID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.FK_ProductID = PurchaseReturnDTL.FK_ProductID;
                prate.FK_BatchID = PurchaseReturnDTL.FK_BatchID;
                prate.FK_RateID = PurchaseReturnDTL.FK_RateID;
                prate.FK_UnitID = PurchaseReturnDTL.FK_UnitID;
                prate.UserType1 = PurchaseReturnDTL.UserType1;
                prate.UserType2 = PurchaseReturnDTL.UserType2;
                prate.UserType3 = PurchaseReturnDTL.UserType3;
                prate.UserType4 = PurchaseReturnDTL.UserType4;
                prate.PurchaseRate = PurchaseReturnDTL.Rate * txtExRate.Value2;
                prate.SalesRate = PurchaseReturnDTL.SalesRate.ToString().ToDecimal();
                prate.MRPRate = 0;
                db2.ProductRates.AddObject(prate);
                db2.SaveChanges();
                return prate;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void UpdateProductRates(PurchaseReturnDTL PurchaseReturnDTL)
        {
            try
            {

                //ProductRates prate = db.ProductRates.Where(x => x.id == PurchaseReturnDTL.FK_ProductRateID).Single();
                //prate.ContextID = iContextID;
                //prate.LocationID = GlobalFunctions.LoginLocationID;
                //prate.LoginUserID = GlobalFunctions.LoginUserID;
                //prate.FK_ProductID = PurchaseReturnDTL.FK_ProductID;
                //prate.FK_BatchID = PurchaseReturnDTL.FK_BatchID;
                //prate.FK_RateID = PurchaseReturnDTL.FK_RateID;
                //prate.FK_UnitID = PurchaseReturnDTL.FK_UnitID;
                //prate.UserType1 = PurchaseReturnDTL.UserType1;
                //prate.UserType2 = PurchaseReturnDTL.UserType2;
                //prate.UserType3 = PurchaseReturnDTL.UserType3;
                //prate.UserType4 = PurchaseReturnDTL.UserType4;
                //prate.PurchaseRate = PurchaseReturnDTL.Rate * txtExRate.Value2;
                //prate.SalesRate = PurchaseReturnDTL.SalesRate.ToString().ToDecimal();
                //prate.MRPRate = 0;
                //db.ObjectStateManager.ChangeObjectState(prate, System.Data.EntityState.Modified);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            txtAddDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDiscAmount.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscCap1.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscCap2.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDiscAmount.Format = NumberFormat;
            txtAddDiscPerc.Format = NumberFormat;
            txtSalesRate.Format = NumberFormat;
            txtprofitperc.Format = NumberFormat;
            txtDueDays.Format = NumberFormat;
            txtExRate.Format = ANICommon.ExRateFormat;

            txtAdjustment.Format = NumberFormat;
            lblTotDiscount.Format = NumberFormat;
            lblTotalTax.Format = NumberFormat;
            txtTotalTax.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblNetTot.Format = NumberFormat;
            txtAdnlRoundoff.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseReturn);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInPurchase;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInPurchase;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameInPurchase;
            lblSuppliersName.Visible = GlobalFunctions.blnPartyNameInPurchase;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;
            btnNewSupplier.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Supplier).MenuVisible.Value;

            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            cmbDepot.Visible = GlobalFunctions.blnSubDepo;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;

            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;
            lblAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;
            cmbAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;

            txtLocalCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            atlblTot.Visible = !GlobalFunctions.blnMultiCurrency;

            if (GlobalFunctions.blnManpowerSupplyManagement)
                Text = Text.Replace("Purchase", "Acquisition");
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            //iDefaultBank = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().value;
            //iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().value;
            //iDefaultSalesMan = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesMan).Single().value;
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultPurchaseReturnAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseReturn).Single().Value.toInt32();
            iDefaultPurchaseType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseType).Single().Value.toInt32();
        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbPurchaseAccount.SelectedValue = iDefaultPurchaseReturnAccount;
            cmbDepot.SelectedValue = iDefaultDepo;
            cmbPurchaseType.SelectedValue = iDefaultPurchaseType;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entPurchaseReturnAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entPurchaseReturnAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (PurchaseReturnDTL dtl in entPurchaseReturnDTLs)
            {
                if (dtl.FK_ProductID != null)
                {
                    dtl.Rate = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Rate;
                    dtl.InclusiveRate = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.InclusiveRate;
                    dtl.Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Amount;
                    dtl.TaxableAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.TaxableAmount;
                    dtl.SlabDiscount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.SlabDiscount;
                    dtl.SpcialDiscount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.SpcialDiscount;
                    dtl.AddnlDiscount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.AddnlDiscount;
                    dtl.ExciseAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.ExciseAmount;
                    dtl.Tax1Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Tax1Amount;
                    dtl.Tax2Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Tax2Amount;
                    dtl.Tax3Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Tax3Amount;
                    dtl.AddnlTaxAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.AddnlTaxAmount;
                    dtl.VATAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.VATAmount;
                    dtl.CGSTAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.CGSTAmount;
                    dtl.SGSTAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.SGSTAmount;
                    dtl.IGSTAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.IGSTAmount;
                    dtl.NetAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.NetAmount;
                }
            }
            foreach (PurchaseReturnAdjustment adj in entPurchaseReturnAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();

            CalcNetTotal();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entPurchaseReturnAnalysisDTLs.Count == 0)
            {
                entPurchaseReturnAnalysisDTLs.Add(new PurchaseReturnAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (PurchaseReturnAnalysisDTL dtl in entPurchaseReturnAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage / 100).ToDecimal();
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
            int hdrid = entPurchaseReturnHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.PurchaseReturn, entPurchaseReturnHDR.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.PurchaseReturn);
            #region Deleting PurchaseReturn Mapping
            entPurchaseReturnMappingsOld = db.PurchaseReturnMappings
             .Where(x => x.FK_PurchaseReturnHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (PurchaseReturnMapping mapp in entPurchaseReturnMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion

            //List<ProductRates> _productRates = (from osdtl in db.PurchaseReturnDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_PurchaseReturnHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (PurchaseReturnDTL PurchaseReturnDTL in entPurchaseReturnDTLs)
            {
				if(PurchaseReturnDTL.FK_ProductID != null)
				{
					db.PurchaseReturnDTLs.DeleteObject(PurchaseReturnDTL);
					aniHelper.DeleteInventory(ref db, transType, entPurchaseReturnHDR, PurchaseReturnDTL);
				}
            }
            foreach (PurchaseReturnAdjustment purchaseAdj in entPurchaseReturnAdjustments)
            {
                db.PurchaseReturnAdjustments.DeleteObject(purchaseAdj);
            }
            foreach (PurchaseReturnAnalysisDTL purchaseAnalysis in entPurchaseReturnAnalysisDTLs)
            {
                db.PurchaseReturnAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
            db.PurchaseReturnHDRs.DeleteObject(entPurchaseReturnHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entPurchaseReturnHDR.Cancelled = true;
            entPurchaseReturnHDR.RecordStatus = false;

            int hdrid = entPurchaseReturnHDR.id;
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.PurchaseReturn);
			foreach(PurchaseReturnDTL PurchaseReturnDTL in entPurchaseReturnDTLs)
			{
				if(PurchaseReturnDTL.FK_ProductID != null)
				{
					aniHelper.DeleteInventory(ref db, transType, entPurchaseReturnHDR, PurchaseReturnDTL);
				}
			}
            aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
            #region Deleting PurchaseReturn Mapping
            entPurchaseReturnMappingsOld = db.PurchaseReturnMappings
             .Where(x => x.FK_PurchaseReturnHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (PurchaseReturnMapping mapp in entPurchaseReturnMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            db.ObjectStateManager.ChangeObjectState(entPurchaseReturnHDR, System.Data.EntityState.Modified);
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
                FillProductDetailsFromID(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ProductID.Name].Value == null) { return; }
                _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProductDetailsFromID(_productID);
            }
        }
        private void FillPartyorSupplierDetails()
        {
          //  if (onLoad) { return; } need to consider later
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            Party party = db.Parties.Where(x => x.FK_Account == iPartyAccountID).SingleOrDefault();
            if (party == null)
            {
                Supplier supplier = db.Suppliers.Where(x => x.FK_Account == iPartyAccountID).SingleOrDefault();
                if (supplier != null)
                {
                    if (NewRecord)
                    {
                        cmbCurrency.SelectedValue = supplier.FK_CurrencyHDRID;
                    }
                    SupplierDTL supplierDtl = db.SupplierDTLs.Where(x => x.FK_SupplierID == supplier.id).SingleOrDefault();
                    if (supplierDtl != null)
                    {
                        if (supplierDtl.DiscountPercentage != 0 && GlobalFunctions.blnAddnlDiscount)
                        {
                            txtAddDiscPerc.Value = supplierDtl.DiscountPercentage.ToDecimal();
                            SplitAdditionalDiscount(true);
                        }
                        if (supplierDtl.FK_Multirate != null)
                        {
                            iBillMultirate = supplierDtl.FK_Multirate.toInt32();
                            fillMultiRate();
                        }
                        else
                        {
                            iBillMultirate = 0;
                            fillMultiRate();
                        }
                        if (NewRecord)
                        {
                            if (GlobalFunctions.blnShowAgentInPurchaseInvoice && supplierDtl.FK_AgentID != null)
                            {
                                cmbAgent.SelectedValue = supplierDtl.FK_AgentID;
                            }
                            else
                            {
                                cmbAgent.SelectedValue = 0;
                            }
                        }
                        txtDueDays.Value = supplierDtl.DueDays.ToInt32();
                    }
                }
                else
                {
                    if (NewRecord)
                    {
                        cmbAgent.SelectedValue = 0;
                    }
                }

            }
            else
            {
                if (NewRecord)
                {
                    cmbCurrency.SelectedValue = party.FK_CurrencyHDRID;
                }
                PartyDTL partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == party.id).SingleOrDefault();
                if (partyDtl != null)
                {
                    if (partyDtl.DiscountPercentage != 0 && GlobalFunctions.blnAddnlDiscount)
                    {
                        txtAddDiscPerc.Value = partyDtl.DiscountPercentage.ToDecimal();
                        SplitAdditionalDiscount(true);
                    }
                    if (partyDtl.FK_Multirate != null)
                    {
                        iBillMultirate = partyDtl.FK_Multirate.toInt32();
                        fillMultiRate();
                    }
                    else
                    {
                        iBillMultirate = 0;
                        fillMultiRate();
                    }
                    if (NewRecord)
                    {
                        if (GlobalFunctions.blnShowAgentInPurchaseInvoice && partyDtl.FK_AgentID != null)
                        {
                            cmbAgent.SelectedValue = partyDtl.FK_AgentID;
                        }
                        else
                        {
                            cmbAgent.SelectedValue = 0;
                        }
                    }
                }
                else
                {
                    if (NewRecord)
                    {
                        cmbAgent.SelectedValue = 0;
                    }
                }
            }
        }
        private void fillMultiRate()
        {
            if (iBillMultirate == 0) { return; }
            if (entPurchaseReturnDTLs.Count > 0)
            {
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToChangeTheMultiRateOfAllItems, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (PurchaseReturnDTL salesDtl in entPurchaseReturnDTLs)
            {
                salesDtl.FK_RateID = iBillMultirate;
                salesDtl.Rate = aniHelper.SelectRateFromProduct(salesDtl, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
            }
            SplitAdditionalDiscount(false);
        }
		private bool IsNewComboItemAllowed(DataGridViewColumn col)
		{
			return col.Name != col_MultiRate.Name && col.Name != col_Unit.Name;
		}
        private void ShowStockMonitor()
        {
            try
            {
                IInventoryDTL _sales = (IInventoryDTL)getCurrent();
                if (_sales == null) { return; }
                int iProductID = _sales.FK_ProductID.toInt32();
                StockMonitorView _stockMonitor = new StockMonitorView(iProductID);
                _stockMonitor.ShowDialog();
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);
            }
        }
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (!bindPurchaseDtl.AllowNew) { return; } 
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
        private PurchaseReturnDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    PurchaseReturnDTL PurchaseReturnDTL = (PurchaseReturnDTL)dgDetails.CurrentRow.DataBoundItem;
                    return PurchaseReturnDTL;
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
                bindPurchaseDtl.DataSource = null;
                bindPurchaseDtl.DataSource = entPurchaseReturnDTLs;
                dgDetails.DataSource = bindPurchaseDtl;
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
                col_FreeQty.Visible = GlobalFunctions.blnFreeReceipts;
                entPurchaseReturnDTLs = db.PurchaseReturnDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscount;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscount;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscount;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTax;
                col_ExciseAmount.Visible = GlobalFunctions.blnExiseDuty;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

                col_VATAmount.Visible = GlobalFunctions.blnVAT;
                col_VATPerc.Visible = GlobalFunctions.blnVAT;
                col_Tax1Amount.Visible = GlobalFunctions.blnTax1;
                col_Tax1Perc.Visible = GlobalFunctions.blnTax1;
                col_Tax2Amount.Visible = GlobalFunctions.blnTax2;
                col_Tax2Perc.Visible = GlobalFunctions.blnTax2;
                col_Tax3Amount.Visible = GlobalFunctions.blnTax3;
                col_Tax3Perc.Visible = GlobalFunctions.blnTax3;
                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInPurchase;

                colDisc2.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;
                colDisc2Percentage.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;

                col_Tax1Amount.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %";
                col_Tax3Perc.HeaderText = GlobalFunctions.Tax3Caption + " %";
                cmbPurchaseType.Visible = GlobalFunctions.blnShowPurchaseType;
                lblPurchaseTypeCap.Visible = GlobalFunctions.blnShowPurchaseType;

                if (GlobalFunctions.blnGST)
                {
                    col_SGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SGSTColumnInPurchaseInvoice);
                    col_SGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SGSTColumnInPurchaseInvoice);
                    col_IGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.IGSTColumnInPurchaseInvoice);
                    col_IGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.IGSTColumnInPurchaseInvoice);
                    col_CGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.CGSTColumnInPurchaseInvoice);
                    col_CGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.CGSTColumnInPurchaseInvoice);
                }
                else
                {
                    col_SGSTAmount.Visible = false;
                    col_SGSTPerc.Visible = false;
                    col_IGSTAmount.Visible = false;
                    col_IGSTPerc.Visible = false;
                    col_CGSTAmount.Visible = false;
                    col_CGSTPerc.Visible = false;
                }

                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                col_OtherUnit.Visible = GlobalFunctions.blnOtherUnitColumnInTransactions;
                col_MultiQty.Visible = GlobalFunctions.blnMultiQtyColumnInTransactions;
                if (col_MultiQty.Visible) dgDetails.Columns[col_Qty.Index].ReadOnly = true;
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
                col_FreeQty.DefaultCellStyle.Format = sQtyFormat;
                col_Rate.DefaultCellStyle.Format = NumberFormat;
                col_AddnlDiscount.DefaultCellStyle.Format = NumberFormat;
                col_AddnlTaxAmount.DefaultCellStyle.Format = NumberFormat;
                col_CGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_ExciseAmount.DefaultCellStyle.Format = NumberFormat;
                col_IGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_InclusiveRate.DefaultCellStyle.Format = NumberFormat;
                col_NetAmount.DefaultCellStyle.Format = NumberFormat;
                col_SGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscount.DefaultCellStyle.Format = NumberFormat;
                col_SpcialDiscount.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Amount.DefaultCellStyle.Format = NumberFormat;
                col_Tax2Amount.DefaultCellStyle.Format = NumberFormat;
                col_Tax3Amount.DefaultCellStyle.Format = NumberFormat;
                col_TaxableAmount.DefaultCellStyle.Format = NumberFormat;
                col_VATAmount.DefaultCellStyle.Format = NumberFormat;
                col_SpcialDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscPerc.DefaultCellStyle.Format = NumberFormat;

                colDisc2.DefaultCellStyle.Format = NumberFormat;
                colDisc2Percentage.DefaultCellStyle.Format = NumberFormat;

                lblNetTot.Format = NumberFormat;
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;

                col_CGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_IGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_SGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_ExcisePerc.DefaultCellStyle.Format = NumberFormat;
                col_VATPerc.DefaultCellStyle.Format = NumberFormat;
                col_AddnlDiscPerc.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax2Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax3Perc.DefaultCellStyle.Format = NumberFormat;
                col_MultiQty.DefaultCellStyle.Format = "N2";
            }
            catch (Exception)
            {

                throw;
            }

        }
        private void ShowNewBatch(string BatchName)
        {
            PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
            if (PurchaseReturnDTL != null)
            {
                int iProductID = PurchaseReturnDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, PurchaseReturnDTL.FK_ProductID.toInt32(), BatchName);
                if (frmBatch.ShowDialog() == DialogResult.OK)
                {
                    iBatchID = frmBatch.BatchID;
                    ProductBatch pbatch = db.ProductBatches.Where(x => x.id == iBatchID).SingleOrDefault();
                    entProductBatches.Add(pbatch);
                    dgDetails.CurrentCell.Value = iBatchID;
                }
            }
        }
        private void EditBatch(int BatchID)
        {
            PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
            if (PurchaseReturnDTL != null)
            {
                int iProductID = PurchaseReturnDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, PurchaseReturnDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
        private void FillProductDetailsFromID(int _ProductID)
        {
            PurchaseReturnDTL objPurchaseReturnDTL = getCurrent();
            if (objPurchaseReturnDTL != null)
            {
                if (iBillMultirate != 0)
                {
                    objPurchaseReturnDTL.FK_RateID = iBillMultirate;
                }
                aniHelper.FillProductDetailsFromID(_ProductID, objPurchaseReturnDTL, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
				objPurchaseReturnDTL.Rate /= txtExRate.Value2;
				objPurchaseReturnDTL.InclusiveRate /= txtExRate.Value2;
				objPurchaseReturnDTL.SalesRate /= txtExRate.Value2;
                objPurchaseReturnDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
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
                return MoveForward(cell);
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
                PurchaseReturnDTL purchaseDtl = getCurrent();
                if (purchaseDtl == null) { return false; }
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                purchaseDtl.ProductCode = p.Code;
                purchaseDtl.ProductName = p.Name;
                //  purchaseDtl.FK_ProductRateID = prate.id;
                purchaseDtl.FK_ProductID = prate.FK_ProductID;
                purchaseDtl.FK_BatchID = prate.FK_BatchID;
                purchaseDtl.FK_RateID = prate.FK_RateID;
                purchaseDtl.FK_UnitID = prate.FK_UnitID;
                purchaseDtl.UserType1 = prate.UserType1;
                purchaseDtl.UserType2 = prate.UserType2;
                purchaseDtl.UserType3 = prate.UserType3;
                purchaseDtl.UserType4 = prate.UserType4;
                purchaseDtl.Qty = 1;
                purchaseDtl.Rate = prate.PurchaseRate;
                purchaseDtl.InclusiveRate = purchaseDtl.Rate;
                purchaseDtl.SalesRate = prate.SalesRate;
                purchaseDtl.iBarcode = iBarcodeID;

                LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);

				purchaseDtl.Rate /= txtExRate.Value2;
				purchaseDtl.InclusiveRate /= txtExRate.Value2;
				purchaseDtl.SalesRate /= txtExRate.Value2;

				purchaseDtl.AddnlDiscPerc = txtAddDiscPerc.Value;

                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProductDetailsFromID(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                FillProductDetailsFromID(prateUnit.FK_ProductID.toInt32());
                //dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillProductDetailsFromID(prateBatch.FK_ProductID.toInt32());
                dgDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db, sBarcodeID, out iWeProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iWeProductID;
                FillProductDetailsFromID(iWeProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iWeProductID);
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.PurchaseReturn, out serialString, out iSerialProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iSerialProductID.ToInt32();
                FillProductDetailsFromID(iSerialProductID.ToInt32());
                LoadGridCombosRowWise(dgDetails.CurrentRow, iSerialProductID.ToInt32());
                IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
                if (_invDtl != null)
                {
                    _invDtl.SerialNumbers = serialString;
                }
                CalcRowAmount();
                CalcNetTotal();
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
                this.Text = MessageKeys.MsgPurchaseReturn;
                entAdjustmentAccounts = db.AccountLedgers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.LedgerName).ToList();
                entAddorLess = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AddorLess).ToList();
                LoadProducts();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                LoadSettings();
                LoadDefaultSettings();
                GetSeqNo("");
                
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
				dtPartyVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtPartyVoucherDate.MaxDate = DateTime.Now.ToEnd();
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
                cmbParty.Focus();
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
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entPurchaseReturnDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepot.SelectedValue == null) { errProvider.SetError(cmbDepot, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepot, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbPurchaseType.SelectedValue == null) { errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected); cmbPurchaseType.Focus(); return false; }
                if (cmbPurchaseAccount.SelectedValue == null) { errProvider.SetError(cmbPurchaseAccount, MessageKeys.MsgPurchaseAccountMustBeSelected); cmbPurchaseAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                bool isRefernceFound = false;
                if (!NewRecord && !ANICommon.ValidateReferences(sqlHelper, ENMVMTTransactionType.PurchaseReturn, entPurchaseReturnHDR.id, out isRefernceFound))
                    return false;
                if (!NewRecord && isRefernceFound && entPurchaseReturnHDR.FK_CashAccountID != cmbParty.SelectedValue.ToInt32())
                {
                    atMessageBox.Show("Reference exists, Party cannot be changed"); return false;
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    PurchaseReturnDTL PurchaseReturnDTL = (PurchaseReturnDTL)drow.DataBoundItem;
                    if (PurchaseReturnDTL != null && PurchaseReturnDTL.FK_ProductID != null)
                    {
                        if (PurchaseReturnDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (PurchaseReturnDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (PurchaseReturnDTL.Qty == null)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((PurchaseReturnDTL.Qty.ToDecimal() + PurchaseReturnDTL.FreeQty.ToDecimal()) == 0)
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
                if (cmbAgent.Text != string.Empty && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    CalculateAgentCommission();
                }
                else
                {
                    AgentCommissionValue = 0;
                }
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entPurchaseReturnHDR.Sanctioned = true;
                    PostVoucher();
                    entPurchaseReturnHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    if (AgentCommissionValue != 0)
                    {
                        entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
                    }
                }
                else
                {
                    entPurchaseReturnHDR.Sanctioned = false;
                    if (entPurchaseReturnHDR.FK_VoucherHdrID != null && entPurchaseReturnHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_VoucherHdrID, ref db);
                        entPurchaseReturnHDR.FK_VoucherHdrID = null;
                    }
                    if (entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID != null && entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
                        entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID = null;
                    }
                    if (entPurchaseReturnHDR.FK_PaymentVoucherHDRID != null && entPurchaseReturnHDR.FK_PaymentVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_PaymentVoucherHDRID, ref db);
                        entPurchaseReturnHDR.FK_PaymentVoucherHDRID = null;
                    }
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                entPurchaseReturnHDR.ContextID = iContextID;
                entPurchaseReturnHDR.LocationID = GlobalFunctions.LoginLocationID;
                entPurchaseReturnHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entPurchaseReturnHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entPurchaseReturnHDR.VoucherNo = txtVoucherNo.Text;
                entPurchaseReturnHDR.VoucherDate = dtVoucherDate.Value;
                entPurchaseReturnHDR.Remarks = txtRemarks.Text;
                entPurchaseReturnHDR.FK_DepoBranchID = cmbDepot.SelectedValue.ToString2().ToInt32();
                entPurchaseReturnHDR.GrandTotal = lblGrandTotal.Value;
                entPurchaseReturnHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                entPurchaseReturnHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entPurchaseReturnHDR.RecordStatus = false;
                entPurchaseReturnHDR.FK_PurchaseType = cmbPurchaseType.SelectedValue.ToString2().ToInt32();
                entPurchaseReturnHDR.FK_PurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
                entPurchaseReturnHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entPurchaseReturnHDR.ExRate = txtExRate.Value2;
                entPurchaseReturnHDR.DueDays = txtDueDays.Value;
                entPurchaseReturnHDR.PartysName = txtPartyName.Text;
                entPurchaseReturnHDR.PartysVno = txtPartyVno.Text;
                entPurchaseReturnHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entPurchaseReturnHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entPurchaseReturnHDR.PartyVoucherDate = dtPartyVoucherDate.Value;
                if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
                {
                    entPurchaseReturnHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entPurchaseReturnHDR.FK_AgentID = null;
                }
                if (NewRecord)
                {
                    db.PurchaseReturnHDRs.AddObject(entPurchaseReturnHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPurchaseReturnHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldPurchaseReturnDTLs.Select(x => new { id = x.id });
                var a2 = entPurchaseReturnDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    PurchaseReturnDTL delItem = entOldPurchaseReturnDTLs.Where(x => x.id == deletedItem.id).First();
                    //int? productRateID = delItem.FK_ProductRateID;
                    //ProductRates rates = db.ProductRates.Where(x => x.id == productRateID).Single();
                    //db.ProductRates.DeleteObject(rates);
                    db.PurchaseReturnDTLs.DeleteObject(delItem);
                    entPurchaseReturnDTLs.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entPurchaseReturnHDR, delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldPurchaseReturnAdjustments.Select(x => new { id = x.id });
                var ad2 = entPurchaseReturnAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    PurchaseReturnAdjustment addelItem = entOldPurchaseReturnAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.PurchaseReturnAdjustments.DeleteObject(addelItem);
                    entPurchaseReturnAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldPurchaseReturnAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entPurchaseReturnAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    PurchaseReturnAnalysisDTL andelItem = entOldPurchaseReturnAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.PurchaseReturnAnalysisDTLs.DeleteObject(andelItem);
                    entPurchaseReturnAnalysisDTLs.Remove(andelItem);
                }
                #endregion
				#region Adding or Updating PurchaseReturnDTLs
				foreach(PurchaseReturnDTL PurchaseReturnDTL in bindPurchaseDtl.List)
				{
					if(PurchaseReturnDTL.FK_ProductID != null)
					{
						PurchaseReturnDTL.FK_PurchaseReturnHDRID = entPurchaseReturnHDR.id;
						PurchaseReturnDTL.ContextID = iContextID;
						PurchaseReturnDTL.LocationID = GlobalFunctions.LoginLocationID;
						PurchaseReturnDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (PurchaseReturnDTL.FK_RateID == 0)
                        {
                            PurchaseReturnDTL.FK_RateID = null;
                        }
                        if (PurchaseReturnDTL.FK_BatchID == 0)
                        {
                            PurchaseReturnDTL.FK_BatchID = null;
                        }
						if(db.PurchaseReturnDTLs.Where(x => x.id == PurchaseReturnDTL.id).ToList().Count == 0)
						{
							db.PurchaseReturnDTLs.AddObject(PurchaseReturnDTL);
							aniHelper.SaveInventory(ref db, transType, entPurchaseReturnHDR, PurchaseReturnDTL);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(PurchaseReturnDTL, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entPurchaseReturnHDR, PurchaseReturnDTL);
						}
					}
				}
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entPurchaseReturnDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entPurchaseReturnHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.PurchaseReturn);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (PurchaseReturnAdjustment adjustmentDtl in entPurchaseReturnAdjustments)
                {
                    adjustmentDtl.FK_PurchaseReturnHDRID = entPurchaseReturnHDR.id;
                    adjustmentDtl.ContextID = iContextID;
                    adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                    adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.PurchaseReturnAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                    {
                        db.PurchaseReturnAdjustments.AddObject(adjustmentDtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (PurchaseReturnAnalysisDTL anlysisdtl in entPurchaseReturnAnalysisDTLs)
                {
                    anlysisdtl.FK_PurchaseReturnHDRID = entPurchaseReturnHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.PurchaseReturnAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.PurchaseReturnAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.PurchaseReturn, entPurchaseReturnHDR.id);
                }
                #endregion

                db.SaveChanges();
                #region Adding or Updating PurchaseReturn Mapping
                db = atContext.CreateContext();
                entPurchaseReturnMappingsOld = db.PurchaseReturnMappings
                 .Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHDR.id).ToList();
                // Deleting Old Mappings
                foreach (PurchaseReturnMapping mapp in entPurchaseReturnMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (PurchaseReturnDTL PurchaseReturnDTL in bindPurchaseDtl.List)
                {
                    if (PurchaseReturnDTL.FK_ProductID != null && PurchaseReturnDTL.PurchaseHDRID != null)
                    {
                        PurchaseReturnMapping NewMapp = new PurchaseReturnMapping();
                        NewMapp.FK_PurchaseInvoiceHDRID = PurchaseReturnDTL.PurchaseHDRID;
                        NewMapp.FK_PurchaseInvoiceDTLID = PurchaseReturnDTL.PurchaseDTLID;
                        NewMapp.FK_PurchaseReturnHDRID = entPurchaseReturnHDR.id;
                        NewMapp.FK_PurchaseReturnDTLID = PurchaseReturnDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.PurchaseReturnMappings.AddObject(NewMapp);
                    }
                }
                db.SaveChanges();
                #endregion

                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
                    aniHelper.RevertPreviousQty(ref db, iContextID, entPurchaseReturnHDR.id, ENMVMTTransactionType.PurchaseReturn);
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entPurchaseReturnHDR.id, deletedItem.id, ENMVMTTransactionType.PurchaseReturn);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.PurchaseReturn, entPurchaseReturnHDR.id);
                int i = 1;
                foreach (PurchaseReturnDTL purchaseReturnDtl in bindPurchaseDtl.List)
                {
                    if (purchaseReturnDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)purchaseReturnDtl;
						aniHelper.CreateNewBarcode(i, ref db, entPurchaseReturnHDR, inventoryDtl, ENMVMTTransactionType.PurchaseReturn);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("PRETURN"); }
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
					if(updEx.InnerException.Message.Contains("UCPReturn_VoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbPurchaseType.SelectedValue.ToInt32();
                            PurchaseReturnHDR _Purchase = db.PurchaseReturnHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_PurchaseType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_Purchase != null)
                            {
                                atMessageBox.Show(MessageKeys.MsgVoucherNumberAlreadyExistsInAnotherType);
                                return false;
                            }
                        }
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
                e.MVTransactionType = (int)ENMVMTTransactionType.PurchaseReturn;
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
                PurchaseSearch entPurchaseSearch = new PurchaseSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entPurchaseSearch).Id);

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

		private bool PurchaseInvoiceView_atPrint(object source)
		{
			if(cmbPurchaseType.SelectedValue == null)
			{
				errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected);
				return false;
			}
			if(entPurchaseReturnHDR.id == 0)
			{
				atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
			}
			PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
			printInvoice.PrintOut("Purchase Return", entPurchaseReturnHDR.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);

			return true;
		}

		private void PurchaseReturnInvoiceView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
			ApplyLoginUserSettings();
		}
		private bool PurchaseReturnInvoiceView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entPurchaseReturnHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.PurchaseReturn, dtVoucherDate.Value, entPurchaseReturnHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            blnBlockGrid = false;
            blnBlockExceptRate = false;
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entPurchaseReturnHDR.id, ENMVMTTransactionType.PurchaseReturn);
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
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
            //Create New Batch if Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
            {
                if (dgDetails.LastKey == Keys.Enter)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        if (GlobalFunctions.GetANISettings("CreateNewBarchOnOpeningStock"))
                        {
                            ShowNewBatch(cb.Text);
                        }
                    }
                }

            }

        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
			sKeyChar = e.KeyChar.ToString();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name
                 || dgDetails.CurrentCell.OwningColumn.Name == colDisc2.Name
                || dgDetails.CurrentCell.OwningColumn.Name == colDisc2Percentage.Name
                || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name
                )
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
                if (!e.Handled && dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
                {
                    PurchaseReturnDTL purDTL = getCurrent();
                    if (purDTL != null)
                    {
                        if (db.ProductUnits.Any(x => x.id == purDTL.FK_UnitID && x.Name == GlobalFunctions.strMultiUnitName))
                            GlobalFunctions.AllowMultiQty(sender, e);
                    }
                }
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
                int iDepoID = cmbDepot.SelectedValue == null ? 0 : cmbDepot.SelectedValue.ToInt32();
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.PurchaseReturn, ENMVMTTransactionType.Purchase, null, iDepoID);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.selectedProductID == 0)
                    {
                        atACC.ANI.Masters.ProductView prd = new Masters.ProductView(frm.selectedProductCode, frm.selectedProductName);
                        if (prd.ShowDialog() == DialogResult.OK)
                        {
                            _SelectedProduct = prd.SelectedProductID;
                        }
                        else
                        {
                            _SelectedProduct = 0;
                        }
                    }
                    else
                    {
                        _SelectedProduct = frm.selectedProductID;
                    }
                    if (_SelectedProduct == 0) { textbox.Text = ""; return; }
                    FillProductDetailsFromID(_SelectedProduct);
                    LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                    #region Popup Selection
                    if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                    {
                        IInventoryDTL _invDtl = (IInventoryDTL)dgDetails.CurrentRow.DataBoundItem;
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
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Product.Name];
                        SelectProductDetails();
                        ANICommon.ShowSerialNumbers(getCurrent(), entPurchaseReturnHDR.id, ENMVMTTransactionType.PurchaseReturn);
                        CalcRowAmount();
                        CalcNetTotal();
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
                        if (GlobalFunctions.blnMultiQtyColumnInTransactions)
                        {
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_MultiQty.Name];
                            return;
                        }
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Qty.Name];
                    }
                    #endregion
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

                PurchaseReturnDTL pdtl = getCurrent();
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
                PurchaseReturnDTL pdtl = getCurrent();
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                PurchaseReturnDTL dtl = getCurrent();
                if (dtl != null)
                {
                    decimal? dcMultiQty = dtl.MultiQty;
                    dtl.Qty = aniHelper.CalcMultiQty(db, dtl.FK_ProductID, dtl.FK_UnitID, ref dcMultiQty);
                    dtl.MultiQty = dcMultiQty;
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
            if (col_OtherUnit.Visible &&
                (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_FreeQty.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_Unit.Name
                ))
            {
                PurchaseReturnDTL prDTL = getCurrent();
                if (prDTL != null)
                {
                    prDTL.OtherUnit = aniHelper.GetQtyinOtherUnit(prDTL.FK_ProductID, prDTL.Qty, prDTL.FreeQty, prDTL.FK_UnitID);
                }
            }
            CalcRowAmount();
            CalcNetTotal();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
            if (PurchaseReturnDTL != null)
            {
                txtSalesRate.Text = PurchaseReturnDTL.SalesRate.ToString(NumberFormat);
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
            string sCurrentColName = dgDetails.CurrentCell.OwningColumn.Name;
            if (sCurrentColName == col_Qty.Name ||
                sCurrentColName == col_Rate.Name ||
                sCurrentColName == col_InclusiveRate.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() > GlobalFunctions.dcQtyRateLimit)
                {
                    Console.Beep(600, 1000);
                    atMessageBox.Show("Limit exceed for the column " + dgDetails.CurrentCell.OwningColumn.HeaderText);
                    e.Cancel = true;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == colDisc2.Name || dgDetails.CurrentCell.OwningColumn.Name == colDisc2Percentage.Name || dgDetails.CurrentCell.OwningColumn.Name == col_SpcialDiscount.Name || dgDetails.CurrentCell.OwningColumn.Name == col_SpcialDiscountPerc.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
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
            CalcNetTotal();
        }
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
                {
                    if (dgDetails.CurrentCell.Value != null)
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.EditBatchOnPurchaseInvoice))
                        {
                            int batchid = dgDetails.CurrentCell.Value.ToString().ToInt32();
                            EditBatch(batchid);
                            e.Handled = true;
                        }
                    }
                }
            }
            else if (e.Shift && e.KeyCode == Keys.Enter)
            {
                if (dgDetails.CurrentRow != null)
                {
                    entPurchaseReturnDTLs.Insert(dgDetails.CurrentRow.Index, new PurchaseReturnDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //PurchaseReturnDTL pdtl = (PurchaseReturnDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
                if (GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                {
                    GetSeqNo(txtVoucherNo.Text);
                }
                else
                {
                    GetSeqNo("");
                }
			}
		}
		private void btnNewSupplier_Click(object sender, EventArgs e)
		{
			atACC.ADM.Masters.SupplierView frm = new ADM.Masters.SupplierView(true);
			frm.EditButton.Enabled = false;
			frm.NewButton.Enabled = false;
			frm.DeleteButton.Enabled = false;
			frm.SearchButton.Enabled = false;
			if(frm.ShowDialog() == DialogResult.OK)
			{
				if(frm.CurrentSupplier != null)
				{
					AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == frm.CurrentSupplier.FK_Account).SingleOrDefault();
					if(accountLedger != null)
					{
						entCashorParty.Add(accountLedger);
					}
					objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
					cmbParty.SelectedValue = frm.CurrentSupplier.FK_Account;
				}
			}
		}

		private void cmbParty_SelectedIndexChanged(object sender, EventArgs e)
		{
			FillPartyorSupplierDetails();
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
				PurchaseReturnDTL PurchaseReturnDTL = getCurrent();
				if(PurchaseReturnDTL != null)
				{
					PurchaseReturnDTL.SalesRate = txtSalesRate.Text.ToDecimal();
					CalcProfitPercentage();
				}
			}
        }
        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.SelectedValue == null) { return; }
                int iCurrencyID = cmbCurrency.SelectedValue.ToString2().ToInt32();

                CurrencyClass entCurrency = entCurrencys.Where(x => x.id == iCurrencyID).Single();
                Company company = db.Companies.Single();
                int _sourcecurrencyId = company.FK_Currency.toInt32();
                int _destinationCurrencyID = entCurrency.id;
                if (_sourcecurrencyId == _destinationCurrencyID)
                {
                    txtExRate.Enabled = false;
                }
                else
                {
                    txtExRate.Enabled = true;
                }
                txtExRate.Value2 = aniHelper.getExchangeRate(_sourcecurrencyId, _destinationCurrencyID).ToDecimal();
                ApplyExRate();
            }
            catch (Exception) { }

        }
        private void btnAdditional_Click(object sender, EventArgs e)
        {
            frmPurchaseReturnAdditional frm = new frmPurchaseReturnAdditional(entPurchaseReturnHDR);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            PurchaseReturnAdjustmentView frm = new PurchaseReturnAdjustmentView(entPurchaseReturnAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
                CalcGrandTotal();
            }
        }
        private void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
			if(NewRecord) 
            {
                if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                {
                    GetSeqNo("");
                }
                else
                {
                    GetSeqNo(txtVoucherNo.Text);
                }
            }
            foreach (PurchaseReturnDTL dtl in entPurchaseReturnDTLs)
            {
                if (dtl.FK_ProductID != null)
                    TaxCalculations(dtl);
            }
            CalcNetTotal();
        }
        private void cmbCurrency_Enter(object sender, EventArgs e)
        {

        }
        private void txtExRate_TextChanged(object sender, EventArgs e)
        {


        }
        private void txtExRate_Leave(object sender, EventArgs e)
        {

        }
        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                frmPurchaseReturnAnalysis frm = new frmPurchaseReturnAnalysis(entPurchaseReturnAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
        private void txtExRate_Validating(object sender, CancelEventArgs e)
        {

        }
        private void txtExRate_Enter(object sender, EventArgs e)
        {
            previousExRate = txtExRate.Value2;
        }
        private void btnNewAgent_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.AgentView frm = new ADM.Masters.AgentView(true);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentAget != null)
                {
                    entAgents.Add(frm.CurrentAget);
                    objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    cmbAgent.SelectedValue = frm.CurrentAget.id;
                }
            }
        }
        private void PurchaseInvoiceView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.F6:
                        if (cmbPurchaseType.SelectedValue == null)
                        {
                            errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected);
                            return;
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.SetPrintFormat("Purchase Return", cmbPurchaseType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.F2:
                        if (btnNewSupplier.Visible)
                            btnNewSupplier_Click(sender, e);
						break;
					case Keys.F3:
                        SelectSlabView slabView = new SelectSlabView();
                        if (slabView.ShowDialog() == DialogResult.OK)
                        {
                            int iSlabTypeID = slabView.SelectedSlabTypeID;
                            int? iSlabID = slabView.SelectedSlabID;
                            if (atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                foreach (IInventoryDTL invDtl in entPurchaseReturnDTLs)
                                {
                                    aniHelper.ApplySlabID(iSlabTypeID, iSlabID, invDtl);
                                }

                            }
                            else
                            {
                                IInventoryDTL invDtl = getCurrent();
                                if (invDtl != null)
                                {
                                    aniHelper.ApplySlabID(iSlabTypeID, iSlabID, invDtl);
                                }
                            }
                            SplitAdditionalDiscount(false);
                        }
                        break;
                    case Keys.F12:
                        ShowStockMonitor();
                        break;
                    case Keys.F7:
                        if (!GlobalFunctions.blnMultiRate) { return; }
                        MultirateView frmMultirate = new MultirateView();
                        if (frmMultirate.ShowDialog() == DialogResult.OK)
                        {
                            iBillMultirate = frmMultirate.iMultiRateID;
                            fillMultiRate();
                        }
                        break;
                    case Keys.F10:
                           ANICommon.ShowSerialNumbers(getCurrent(), entPurchaseReturnHDR.id, ENMVMTTransactionType.PurchaseReturn);
                           CalcRowAmount();
                           CalcNetTotal();
                        break;
                    case Keys.A:
                        btnNewAgent_Click(sender, e);
                        break;
                }
                return;
            }
            else if (e.Shift)
            {
                if (e.KeyCode == Keys.A)
                {
                    if (cmbAgent.Text != string.Empty && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInPurchaseInvoice)
                    {
                        AgentCommissionView frm = new AgentCommissionView(cmbAgent.SelectedValue.ToInt32(), (lblGrandTotal.Value * txtExRate.Value2), NumberFormat, AgentCommissionValue, 0);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            AgentCommissionValuefromView = frm.CommissionValue;
                        }
                        else
                        {
                            AgentCommissionValuefromView = 0;
                        }
                    }
                }
            }
            switch (e.KeyCode)
            {
                case Keys.F3:
                    if (btnAdditional.Enabled && btnAdditional.Visible) { btnAdditional_Click(sender, e); }
                    break;
                case Keys.F5:
                    if (btnAnalysis.Enabled && btnAnalysis.Visible && dgDetails.CurrentCell.OwningColumn.Name != col_Batch.Name)
                    { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F6:
                    if (btnAdjustment.Enabled && btnAdjustment.Visible) { btnAdjustment_Click(sender, e); }
                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
               
            }
        }
        private void txtAddDiscAmount_KeyUp(object sender, KeyEventArgs e)
        {
			if(e.IsNumericKey())
			{
				CalculateAdditionalDiscountPercentage();
				SplitAdditionalDiscount(false);
			}
        }
        private void txtAddDiscPerc_KeyUp(object sender, KeyEventArgs e)
        {
			if(e.IsNumericKey())
			{
				SplitAdditionalDiscount(true);
			}
        }
        private void txtExRate_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyExRate();
        }
        private void txtAdnlRoundoff_KeyUp(object sender, KeyEventArgs e)
        {
			if(e.IsNumericKey())
			{
				CalcGrandTotal();
			}
        }
        private void btnAgainstPI_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim()=="")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }

            PurchaseReturnMappingView frm = new PurchaseReturnMappingView(entPurchaseReturnHDR,NumberFormat,cmbParty.SelectedValue.ToString().ToInt32(), dtOldMappHDR, dtOldMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromPI(frm.dtMappDTL,frm.dtMappHDR);
                dtOldMappHDR = frm.dtMappHDR;
                dtOldMappDTL = frm.dtMappDTL;
            }
        }
        #endregion
        #region CallingFrom PI
        private void FillFromPI(DataTable dtDTL,DataTable dtHdr)
        {
            int iPdtlID,iProductID,ipurchaseHdrID;

            List<DataRow> purchaseList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = purchaseList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount=dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount==1)
            {
                ipurchaseHdrID=purchaseList[0]["hdrid"].ToString().ToInt32();
                PurchaseHDR hdr = db.PurchaseHDRs.Where(x => x.id == ipurchaseHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entPurchaseReturnHDR.DocThru = hdr.DocThru;
                entPurchaseReturnHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepot.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entPurchaseReturnHDR.Mode = hdr.Mode;
                entPurchaseReturnHDR.Note1 = hdr.Note1;
                entPurchaseReturnHDR.Note2 = hdr.Note2;
                entPurchaseReturnHDR.Note3 = hdr.Note3;
                entPurchaseReturnHDR.Note4 = hdr.Note4;
                entPurchaseReturnHDR.Note5 = hdr.Note5;

                entPurchaseReturnHDR.Transport = hdr.Transport;
                entPurchaseReturnHDR.Cases = hdr.Cases;
                entPurchaseReturnHDR.Notes = hdr.Notes;

                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entPurchaseReturnHDR.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<PurchaseAdjustment> entPurchaseAdjustments = db.PurchaseAdjustments.Where(x => x.FK_PurchaseHDRID == ipurchaseHdrID).ToList();
                entPurchaseReturnAdjustments.Clear();
                foreach (PurchaseAdjustment adj in entPurchaseAdjustments)
                {
                    PurchaseReturnAdjustment returnAdj=new PurchaseReturnAdjustment();
                    CopyData(adj, returnAdj);
                    returnAdj.FK_PurchaseReturnHDRID = entPurchaseReturnHDR.id;
                    entPurchaseReturnAdjustments.Add(returnAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<PurchaseAnalysisDTL> entPurchaseAnalysis = db.PurchaseAnalysisDTLs.Where(x => x.FK_PurchaseHDRID == ipurchaseHdrID).ToList();
                entPurchaseReturnAnalysisDTLs.Clear();
                foreach (PurchaseAnalysisDTL analysis in entPurchaseAnalysis)
                {
                    PurchaseReturnAnalysisDTL returnAnalysis = new PurchaseReturnAnalysisDTL();
                    CopyData(analysis,returnAnalysis);
                    returnAnalysis.FK_PurchaseReturnHDRID = entPurchaseReturnHDR.id;
                    entPurchaseReturnAnalysisDTLs.Add(returnAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entPurchaseReturnDTLs.Clear();
            foreach (DataRow drow in purchaseList)
            {
                if (drow["CurrentReturnQty"].ToString().ToDecimal() == 0 && drow["CurrentReturnFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID=drow["dtlid"].ToString().ToInt32();
                PurchaseDTL purdtl = db.PurchaseDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID=purdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                PurchaseReturnDTL preturnDtl=new PurchaseReturnDTL();
                preturnDtl.FK_ProductID = purdtl.FK_ProductID;
                preturnDtl.PurchaseHDRID = purdtl.FK_PurchaseHDRID;
                preturnDtl.PurchaseDTLID = purdtl.id;
                preturnDtl.ProductCode = p.Code;
                preturnDtl.ProductName = p.Name;
                preturnDtl.ItemNote = purdtl.ItemNote;
                preturnDtl.FK_BatchID = purdtl.FK_BatchID;
                preturnDtl.FK_UnitID = purdtl.FK_UnitID;
                preturnDtl.FK_RateID = purdtl.FK_RateID;
                preturnDtl.UserType1 = purdtl.UserType1;
                preturnDtl.UserType2 = purdtl.UserType2;
                preturnDtl.UserType3 = purdtl.UserType3;
                preturnDtl.UserType4 = purdtl.UserType4;
                preturnDtl.Rate = purdtl.Rate;
                preturnDtl.Qty = drow["CurrentReturnQty"].ToString().ToDecimal();
                if(GlobalFunctions.blnFreeReceipts)
                    preturnDtl.FreeQty = drow["CurrentReturnFreeQty"].ToString().ToDecimal();
                preturnDtl.Amount = purdtl.Amount;
                preturnDtl.SlabDiscountPerc = purdtl.SlabDiscountPerc;
                preturnDtl.SlabDiscount = purdtl.SlabDiscount;
                preturnDtl.AddnlDiscount = purdtl.AddnlDiscount;
                preturnDtl.TaxableAmount = purdtl.TaxableAmount;
                preturnDtl.CGSTPerc = purdtl.CGSTPerc;
                preturnDtl.CGSTAmount = purdtl.CGSTAmount;
                preturnDtl.SGSTPerc = purdtl.SGSTPerc;
                preturnDtl.SGSTAmount = purdtl.SGSTAmount;
                preturnDtl.IGSTPerc = purdtl.IGSTPerc;
                preturnDtl.IGSTAmount = purdtl.IGSTAmount;
                preturnDtl.VATPerc = purdtl.VATPerc;
                preturnDtl.VATAmount = purdtl.VATAmount;
                preturnDtl.ExcisePerc = purdtl.ExcisePerc;
                preturnDtl.ExciseAmount = purdtl.ExciseAmount;
                preturnDtl.Tax1Perc = purdtl.Tax1Perc;
                preturnDtl.Tax1Amount = purdtl.Tax1Amount;
                preturnDtl.Tax2Perc = purdtl.Tax2Perc;
                preturnDtl.Tax2Amount = purdtl.Tax2Amount;
                preturnDtl.Tax3Perc = purdtl.Tax3Perc;
                preturnDtl.Tax3Amount = purdtl.Tax3Amount;
                preturnDtl.AddnlTaxPerc = purdtl.AddnlTaxPerc;
                preturnDtl.AddnlTaxAmount = purdtl.AddnlTaxAmount;
                preturnDtl.InclusiveRate = purdtl.InclusiveRate;
                preturnDtl.NetAmount = purdtl.NetAmount;
             //   preturnDtl.FK_ProductRateID = purdtl.FK_ProductRateID;
                preturnDtl.DiscountPerc = purdtl.DiscountPerc;
                preturnDtl.SpcialDiscount = purdtl.SpcialDiscount;
                preturnDtl.AddnlDiscPerc = purdtl.AddnlDiscPerc;
                preturnDtl.FK_TAX1SlabID = purdtl.FK_TAX1SlabID;
                preturnDtl.FK_TAX2SlabID = purdtl.FK_TAX2SlabID;
                preturnDtl.FK_TAX3SlabID = purdtl.FK_TAX3SlabID;
                preturnDtl.FK_AddnlTaxSlabID = purdtl.FK_AddnlTaxSlabID;
                preturnDtl.FK_VATSlabID = purdtl.FK_VATSlabID;
                preturnDtl.FK_DiscountSlabID = purdtl.FK_DiscountSlabID;
                preturnDtl.FK_ExciseSlabID = purdtl.FK_ExciseSlabID;
                preturnDtl.FK_GSTSlabID = purdtl.FK_GSTSlabID;
                preturnDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.Purchase, preturnDtl.FK_ProductID, preturnDtl.PurchaseHDRID, preturnDtl.PurchaseDTLID);
                entPurchaseReturnDTLs.Add(preturnDtl);
            }
            BindGrid();
            #endregion
            ReloadGridCombos();
			//this.fnDisableCRUD();
			//EditButton.Enabled = false;
			//SaveButton.Enabled = true;
			//btnAdditional.Enabled = true;
			//btnAdjustment.Enabled = true;
			//btnAnalysis.Enabled = true;
			//btnAgainstPI.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        private bool isValidDataType(string dataType)
        {
            bool isValid = false;
            switch (dataType)
            {
                case "System.Nullable`1[System.Double]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Decimal]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int16]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int32]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int64]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Boolean]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.DateTime]":
                    isValid = true;
                    break;
                case "System.Boolean":
                    isValid = true;
                    break;
                case "System.Int16":
                    isValid = true;
                    break;
                case "System.Int32":
                    isValid = true;
                    break;
                case "System.Int64":
                    isValid = true;
                    break;
                case "System.String":
                    isValid = true;
                    break;
                case "System.Decimal":
                    isValid = true;
                    break;
                case "System.Double":
                    isValid = true;
                    break;
            }
            return isValid;
        }
        private void CopyData(Object Pdtl, Object PreturnDtl)
        {
            Type sourceType = Pdtl.GetType();
            Type targetType = PreturnDtl.GetType();
            PropertyInfo[] srcProps = sourceType.GetProperties();
            foreach (PropertyInfo srcProp in srcProps)
            {
                PropertyInfo targetProperty = targetType.GetProperty(srcProp.Name);
                if (!isValidDataType(srcProp.PropertyType.ToString()))
                {
                    continue;
                }
                if (srcProp.Name == "id")
                {
                    continue;
                }
                if (!srcProp.CanRead)
                {
                    continue;
                }
               
                if (targetProperty == null)
                {
                    continue;
                }
                if (!targetProperty.CanWrite)
                {
                    continue;
                }
                if (targetProperty.GetSetMethod(true) != null && targetProperty.GetSetMethod(true).IsPrivate)
                {
                    continue;
                }
                if ((targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) != 0)
                {
                    continue;
                }
                if (!targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                {
                    continue;
                }
                // Passed all tests, lets set the value
                try
                {
                    
                    targetProperty.SetValue(PreturnDtl, srcProp.GetValue(Pdtl, null), null);
                }
                catch (Exception) { }
            }

        }

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entPurchaseReturnHDR != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entPurchaseReturnHDR.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
            }
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            if (blnBlockExceptRate && e.ColumnIndex != col_Rate.Index && e.ColumnIndex != col_InclusiveRate.Index
              && e.ColumnIndex != col_ItemNote.Index && e.ColumnIndex != col_UserType1.Index && e.ColumnIndex != col_UserType2.Index
              && e.ColumnIndex != col_UserType3.Index && e.ColumnIndex != col_UserType4.Index && e.ColumnIndex != col_Unit.Index
              && e.ColumnIndex != col_Qty.Index && e.ColumnIndex != col_FreeQty.Index)
            {
                e.Cancel = true;
            }
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }



        
        #endregion

        #region AccountPosting
        private void PostVoucher()
        {
            bool blnNewRecord;
            List<SlabAccountSetting> entSlabAccountSettings=new List<SlabAccountSetting>();
            entSlabAccountSettings=db.SlabAccountSettings.ToList();
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entPurchaseReturnHDR.FK_VoucherHdrID != null && entPurchaseReturnHDR.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entPurchaseReturnHDR.FK_VoucherHdrID).SingleOrDefault();
                    blnNewRecord = false;
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
            }
            List<VoucherDTL> entVoucherDtls=new List<VoucherDTL>();
            int CashorPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            int iPurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
            int iTax1AccountID=aniHelper.getAccountIDofTax1Purchase(entSlabAccountSettings);
            int iTax2AccountID=aniHelper.getAccountIDofTax2Purchase(entSlabAccountSettings);
            int iTax3AccountID=aniHelper.getAccountIDofTax3Purchase(entSlabAccountSettings);
            int iAddnlTaxAccountID=aniHelper.getAccountIDofAdditionalTaxPurchase(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATPurchase(entSlabAccountSettings);
            int iCGSTAccountID=aniHelper.getAccountIDofCGSTPurchase(entSlabAccountSettings);
            int iSGSTAccountID=aniHelper.getAccountIDofSGSTPurchase(entSlabAccountSettings);
            int iIGSTAccountID=aniHelper.getAccountIDofIGSTPurchase(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountPurchase(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExcisePurchase(entSlabAccountSettings);
            int iRoundoffPurchaseID = aniHelper.getAccountIDofRoundoffPurchase(entSlabAccountSettings);
            
            AccountLedger entPurchaseAccount = db.AccountLedgers.Where(x => x.id == iPurchaseAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAdnlRoundoff.Value;
            decimal dcmGrandTotal=lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(),lblGrandTotal.Value, txtVoucherNo.Text, "PR");
            // Credit Bill Amount to Supplier or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entPurchaseAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate), dcmGrandTotal, "", txtRemarks.Text);
            //Debit Gross Amount to Purchase Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iPurchaseAccountID, cmbParty.Text, dcExRate, (lblGross.Value * dcExRate) * (-1), lblGross.Value * (-1), "", txtRemarks.Text);
            //Tax1 Posting
            if (lblTotalTax.lblTax1 !=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax1 * dcExRate) * (-1), lblTotalTax.lblTax1 * (-1), "", txtRemarks.Text);
            // Tax2 Posting
            if (lblTotalTax.lblTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax2 * dcExRate) * (-1), lblTotalTax.lblTax2 * (-1), "", txtRemarks.Text);
            // Tax3 Posting
            if (lblTotalTax.lblTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax3 * dcExRate) * (-1), lblTotalTax.lblTax3 * (-1), "", txtRemarks.Text);
            //Excise Duty
            if (lblTotalTax.lblExciseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblExciseDuty * dcExRate) * (-1), lblTotalTax.lblExciseDuty * (-1), "", txtRemarks.Text);
            // Credit Total Discount 
            if (lblTotDiscount.Value != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, cmbParty.Text, dcExRate, (lblTotDiscount.Value * dcExRate), lblTotDiscount.Value, "", txtRemarks.Text);
            // Round off Posting
            if(dcTotalRoundoff!=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffPurchaseID, cmbParty.Text, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff, "", txtRemarks.Text);
            //Debit Vat
            if (lblTotalTax.lblVAT != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblVAT * dcExRate) * (-1), lblTotalTax.lblVAT * (-1), "", txtRemarks.Text);
            //Debit CGST
            if (lblTotalTax.lblCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblCGST * dcExRate) * (-1), lblTotalTax.lblCGST * (-1), "", txtRemarks.Text);
            //Debit SGST
            if (lblTotalTax.lblSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblSGST * dcExRate) * (-1), lblTotalTax.lblSGST * (-1), "", txtRemarks.Text);
            //Debit IGST
            if (lblTotalTax.lblIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblIGST * dcExRate) * (-1), lblTotalTax.lblIGST * (-1), "", txtRemarks.Text);
            //AddnlTax
            if (lblTotalTax.lblAddnlTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblAddnlTax * dcExRate) * (-1), lblTotalTax.lblAddnlTax * (-1), "", txtRemarks.Text);
            
            // Purchase Adjustment
            foreach (PurchaseReturnAdjustment adjustment in entPurchaseReturnAdjustments)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) * (-1), adjustment.Value.ToDecimal() * (-1), "", txtRemarks.Text);
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(), "", txtRemarks.Text);
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entPurchaseReturnAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db,entAnalysisDTL);

            #region Agent Commission
            if (entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID != null && entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                aniHelper.DeleteVoucher(entPurchaseReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
            }
            if (cmbAgent.Text != null && cmbAgent.SelectedValue.ToInt32() != 0)
            {
                atACCContextEntities db1 = atContext.CreateContext();
                int AgentID = cmbAgent.SelectedValue.ToInt32();
                AgentLedgerID = db1.Agents.Where(x => x.id == AgentID).Select(x => x.FK_Account).SingleOrDefault();
            }

            int CommissionExpenceAccID = (int)ENAccountLedgers.ProvisionforAgentCommission_45;

            if (AgentCommissionValue != 0 && cmbAgent.SelectedValue != null && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                entVoucherHdrAgentCommission = new VoucherHDR();
                List<VoucherDTL> entVoucherDtlAgentCommission = new List<VoucherDTL>();
                if (entVoucherHdrAgentCommission.id == 0)
                {
                    entVoucherHdrAgentCommission.id = -2;
                }
                aniHelper.DecorateVoucherHdr(entVoucherHdrAgentCommission, iContextID, "", dtVoucherDate.Value
                   , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "PR-AG-COM");

                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, AgentLedgerID, "Agent Commission", dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", txtRemarks.Text);
                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, CommissionExpenceAccID, cmbAgent.Text, dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", txtRemarks.Text);

                if (entVoucherDtlAgentCommission.Count > 0)
                {
                    aniHelper.PostVoucher(true, entVoucherHdrAgentCommission, entVoucherDtlAgentCommission, ref db, false, entAnalysisDTL);
                }
            }
            #endregion
        }
        //private int? getCashOrPartyAccount()
        //{
        //    CashOrParty cashorParty = (CashOrParty)cmbParty.SelectedItem;
        //    if (cashorParty.IsCash)
        //    {
        //        return cmbParty.SelectedValue.ToString2().ToInt32();
        //    }
        //    else
        //    {
        //        int AccountId=aniHelper.getAccountIDFromSupplier(cmbParty.SelectedValue.ToString2().ToInt32()).toInt32();
        //        if(AccountId==0)
        //        {
        //            AccountId=aniHelper.getAccountIDFromParty(cmbParty.SelectedValue.ToString2().ToInt32()).toInt32();
        //        }
        //        return AccountId;
        //    }
        //}
        #endregion
        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entPurchaseReturnHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            btnAdditional.Enabled = true;
            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;
            blnBlockGrid = true;
        }
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (!frmAdm.blnSuccess)
                {
                    return;
                }
            }
            else
            {
                return;
            }
            PurchaseSettings sett = new PurchaseSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
                GlobalFunctions.fnLoadANILocalSettings();
            }
        } 
        #endregion

        private bool PurchaseReturnInvoiceView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingPurchase)
            {
                PurchaseInvoiceView_atPrint(source);
            }
            initEntities();
            return true;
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
