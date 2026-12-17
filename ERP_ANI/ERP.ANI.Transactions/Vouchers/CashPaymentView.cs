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
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    public partial class CashPaymentView : SearchFormBase2
    {
        #region Private Variable
        public atACCContextEntities db;
        List<AccountLedger> entCashAccounts;
        List<AccountLedger> entAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entPaymentTypes;
        CashHDR entCashHdr;
        List<CashDTL> entCashDTLs;
        List<CashDTL> entOldCashDTLs;
        List<CashAllocationDTL> entCashAllocationDTLs;
        List<CashAllocationDTL> entOldCashAllocationDTLs;
        List<Slab> entGSTSlabs,entVATSlabs,entTAX1Slabs,entTAX2Slabs,entTAX3Slabs;
        List<Employee> entCashiers;
        CommonLibClasses objLib;
        int iCurrencyID, iDefaultCash, iDefaultPaymentType, iDefaultCashier;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        decimal previousExRate;
        string NumberFormat;
        bool onLoad = false;
        DataGridViewComboBoxEditingControl cb;
        List<CashAnalysisDTL> entCashAnalysisDTLs;
        List<CashAnalysisDTL> entOldCashAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        List<AccountGroup> entAccountGroups;
        bool blnSanctioningRequired = false;
        VoucherHDR entVoucherHdr;
        ToolTip tooltip;
        #endregion

        #region Constructor
        public CashPaymentView()
        {
            InitializeComponent();
            dgDetails.sGridID = "6A3643F4-4983-480C-B07A-2E9B7A18E609";
            iContextID = (int)EnContextID.ANI_CashPaymentView;
            db = atContext.CreateContext();
           
        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.CashHDRs.Where(x => x.FK_MVMode == (int)ENMVMTVoucherMode.Payment).OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0){ txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entCashHdr.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.CashHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                && x.FK_MVMode == (int)ENMVMTVoucherMode.Payment).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        public override void ReLoadData(int cashHDRID)
        {
            db = atContext.CreateContext();
            onLoad = true;
            entCashHdr = db.CashHDRs.Where(x => x.id == cashHDRID).SingleOrDefault();
            if (entCashHdr != null)
            {
                #region Add Inactive Accounts
                #region CashAccount
                if (entCashAccounts.Where(x => x.id == entCashHdr.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _CashAcc = new AccountLedger();
                    _CashAcc = db.AccountLedgers.Where(x => x.id == entCashHdr.FK_CashAccountID).SingleOrDefault();
                    entCashAccounts.Add(_CashAcc);
                    objLib.fnFillCombo(ref cmbCashAccount, entCashAccounts, "LedgerName", "id");
                }
                #endregion

                #region Cashier
                if (entCashiers.Where(x => x.id == entCashHdr.FK_CashierID).ToList().Count == 0)
                {
                    Employee _Cashier = new Employee();
                    _Cashier = db.Employees.Where(x => x.id == entCashHdr.FK_CashierID).SingleOrDefault();
                    entCashiers.Add(_Cashier);
                    objLib.fnFillCombo(ref cmbCashier, entCashiers, "LedgerName", "id");
                }
                #endregion
                #endregion

                txtVoucherNo.Text = entCashHdr.VoucherNo;
                dtVoucherDate.Value = entCashHdr.VoucherDate.Value;
                cmbCashAccount.SelectedValue = entCashHdr.FK_CashAccountID;
                cmbCurrency.SelectedValue = entCashHdr.FK_CurrencyHDRID;
                txtExRate.Value2 = entCashHdr.ExRate.ToDecimal();
                cmbCashier.SelectedValue = entCashHdr.FK_CashierID;
                cmbPaymentType.SelectedValue = entCashHdr.FK_MVReceiptType;
                txtComments.Text = entCashHdr.Comments;
                cmbAccountGroup.SelectedValue = entCashHdr.FK_AccountGroupID ?? 0;
                chkAdvance.Checked = entCashHdr.IsAdvance ?? false;
                if (!entCashHdr.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entCashHdr.Cancelled.toBool())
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
                entCashDTLs = db.CashDTLs.Where(x => x.FK_CashHDRID == entCashHdr.id).ToList();
                entCashDTLs.ForEach(x =>
                {
                    if (!entAccounts.Where(y => y.id == x.FK_AccountID).Any())
                    {
                        AccountLedger al = db.AccountLedgers.Where(z => z.id == x.FK_AccountID).SingleOrDefault();
                        if (al != null)
                        {
                            entAccounts.Add(al);
                            col_Account.DataSource = entAccounts;
                            col_Account.DisplayMember = "LedgerName";
                            col_Account.ValueMember = "id";
                        }
                    }
                }
                );
                entOldCashDTLs = new List<CashDTL>(entCashDTLs);
                var allocationDtl = (from cashalloc in db.CashAllocationDTLs
                                     join cashdtl in db.CashDTLs on cashalloc.FK_CashDTLID equals cashdtl.id
                                     join acc in db.AccountLedgers on cashdtl.FK_AccountID equals acc.id
                                     where cashdtl.FK_CashHDRID == entCashHdr.id
                                     select new { cashalloc, acc }).ToList();
                allocationDtl.ForEach(x =>
                {
                    x.cashalloc.FK_AccountID = x.acc.id;
                    x.cashalloc.AccountName = x.acc.LedgerName;
                });
                entCashAllocationDTLs = allocationDtl.Select(x => x.cashalloc).ToList();
                entOldCashAllocationDTLs = new List<CashAllocationDTL>(entCashAllocationDTLs);
                entCashAnalysisDTLs = db.CashAnalysisDTLs.Where(x => x.FK_CashHDRID == entCashHdr.id).ToList();
                entOldCashAnalysisDTLs = new List<CashAnalysisDTL>(entCashAnalysisDTLs);
                BindGrid();
                CalcGrandAmount();
                LoadFullSerialNo();
                onLoad = false;
            }
        }
        #endregion

        #region Private Methods
        private void ApplyLoginUserSettings()
        {
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
        }
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            bindCashDTL.DataSource = null;
            dgDetails.DataSource = null;
            bindCashDTL.DataSource = entCashDTLs;
            dgDetails.DataSource = bindCashDTL;
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbCashAccount, entCashAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbPaymentType, entPaymentTypes, "Name", "id");
            objLib.fnFillCombo(ref cmbCashier, entCashiers,"Name", "id");
            objLib.fnFillCombo(ref cmbAccountGroup, entAccountGroups, "GroupName", "id");
            col_Account.DisplayMember = "LedgerName"; col_Account.ValueMember = "id"; col_Account.DataSource = entAccounts;
            col_GSTSlab.DisplayMember = "Name"; col_GSTSlab.ValueMember = "id"; col_GSTSlab.DataSource = entGSTSlabs;
            col_VATSlab.DisplayMember = "Name"; col_VATSlab.ValueMember = "id"; col_VATSlab.DataSource = entVATSlabs;
            col_TAX1Slab.DisplayMember = "Name"; col_TAX1Slab.ValueMember = "id"; col_TAX1Slab.DataSource = entTAX1Slabs;
            col_TAX2Slab.DisplayMember = "Name"; col_TAX2Slab.ValueMember = "id"; col_TAX2Slab.DataSource = entTAX2Slabs;
            col_Tax3Slab.DisplayMember = "Name"; col_Tax3Slab.ValueMember = "id"; col_Tax3Slab.DataSource = entTAX3Slabs;
        }
        private void PopulateEntities()
        {
            entCashAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27 && x.Status == 1)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn==true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .OrderBy(x=>x.LedgerName).ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
			entPaymentTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPaymentType);
            List<int> iExcludeAccounts = aniHelper.GetAccountLedgers((int)ENAccountGroups.CashinHand).Select(x => x.id).ToList();
            entAccounts = db.AccountLedgers.Where(x => !(iExcludeAccounts.Contains(x.id)))
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn==true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.Status == 1 && (x.Visible ?? true)).OrderBy(x => x.LedgerName).ToList();
            entAccountGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Debtors).Union(aniHelper.GetAccountGroups((int)ENAccountGroups.Creditors)).ToList();
            entAccountGroups.Insert(0, new AccountGroup() { id = 0, GroupName = MessageKeys.MsgNone });
            if (GlobalFunctions.blnArabicAccountNameAndGroupName && GlobalFunctions.blnSelectAccountUsingDescriptionInTransactions)
            {
                foreach (AccountLedger al in entAccounts)
                {
                    if (al.LedgerName2 != null && al.LedgerName2 != "")
                    {
                        al.LedgerName = al.LedgerName2;
                    }
                }
            }
            if (GlobalFunctions.blnShowSalesmanAndServicemansInCashier)
            {
                entCashiers = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan
                            || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).Where(x => (GlobalFunctions.blnFilterBranchInMasters == false
                            || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entCashiers = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier)
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                    .OrderBy(x => x.Name).ToList();
            }
            entGSTSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).OrderBy(x=>x.Name).ToList();
            entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
            entTAX1Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).OrderBy(x => x.Name).ToList();
            entTAX2Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).OrderBy(x => x.Name).ToList();
            entTAX3Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).OrderBy(x => x.Name).ToList();
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entCashDTLs = new List<CashDTL>();
            entCashAllocationDTLs = new List<CashAllocationDTL>();
            entOldCashDTLs = new List<CashDTL>(entCashDTLs);
            entOldCashAllocationDTLs = new List<CashAllocationDTL>(entCashAllocationDTLs);
            entCashAnalysisDTLs = new List<CashAnalysisDTL>();
            entOldCashAnalysisDTLs = new List<CashAnalysisDTL>(entCashAnalysisDTLs);
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.CashReceipt).Single().NoofDecimals.ToString2();
            lblTotalTax.Format = NumberFormat;
            txtTotalTax.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblGrandTotal.Format = NumberFormat;
			txtExRate.Format = ANICommon.ExRateFormat;
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultPaymentType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.PaymentType).Single().Value.toInt32();
            iDefaultCashier = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCashier).Single().Value.toInt32();
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInCashVoucher);
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lblGrandTotal.Format = NumberFormat;
            lblAccountGroup.Visible = cmbAccountGroup.Visible = btnGroupAllocation.Visible
                = GlobalFunctions.blnGroupWiseAllocationInReceiptAndPayment;
        }
        private void Clear()
        {
            ApplyLoginUserSettings();
            cmbCashAccount.SelectedValue = iDefaultCash;
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbPaymentType.SelectedValue = iDefaultPaymentType;
            cmbCashier.SelectedValue = iDefaultCashier;
            cmbAccountGroup.SelectedValue = 0;
            entCashDTLs = new List<CashDTL>();
            entCashAllocationDTLs = new List<CashAllocationDTL>();
            entOldCashDTLs = new List<CashDTL>(entCashDTLs);
            entOldCashAllocationDTLs = new List<CashAllocationDTL>(entCashAllocationDTLs);
            entCashAnalysisDTLs = new List<CashAnalysisDTL>();
            entOldCashAnalysisDTLs = new List<CashAnalysisDTL>(entCashAnalysisDTLs);
            lblStatus.Visible = false;
            BindGrid();
            entCashHdr = new CashHDR();
            //SaveButton.Visible = EditButton.Visible = true;
        }
        private void GetSeqNo(string svno)
        {
            int iVoucherTypeID = cmbPaymentType.SelectedValue == null ? 0 : cmbPaymentType.SelectedValue.ToString().ToInt32();
            int iDepoID = 0;
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CashPayment, iVoucherTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }

        private void InitGridColumns()
        {
            col_TAX1Slab.Visible = GlobalFunctions.blnTAX1inReceiptAndPayment;
            col_TAX2Slab.Visible = GlobalFunctions.blnTAX2inReceiptAndPayment;
            col_Tax3Slab.Visible = GlobalFunctions.blnTAX3inReceiptAndPayment;
            col_VATSlab.Visible = GlobalFunctions.blnVATinReceiptAndPayment;
            col_GSTSlab.Visible = GlobalFunctions.blnGSTinReceiptAndPayment;
            col_Discount.Visible = GlobalFunctions.blnDiscountinReceiptAndPayment;
            col_OldBalance.Visible = GlobalFunctions.blnPartyInfoToolTip;
            col_InclusiveAmount.Visible = GlobalFunctions.blnInclusiveAmountinReceiptAndPayment;
            col_AllocationButton.Visible = GlobalFunctions.blnBillWiseAllocationinReceiptAndPayment;
            col_Amount.DefaultCellStyle.Format = NumberFormat;
            col_OldBalance.DefaultCellStyle.Format = NumberFormat;
            col_InclusiveAmount.DefaultCellStyle.Format = NumberFormat;
            col_NetAmount.DefaultCellStyle.Format = NumberFormat;
            col_Discount.DefaultCellStyle.Format = NumberFormat;
            col_TAX1Slab.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
            col_TAX1Slab.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
            col_TAX1Slab.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
            cmbPaymentType.Visible = GlobalFunctions.blnShowPaymentType;
            lblPaymentType.Visible = GlobalFunctions.blnShowPaymentType;
        }
        private void CalcRowAmount()
        {
            CashDTL cashDTL = getCurrent();
            if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
            {
                CalculateInclusiveAmount(cashDTL);
            }
            TaxCalculations(cashDTL);
        }
        private void CalcGrandAmount()
        {
            lblTotalTax.lblTax1 = entCashDTLs.Sum(x => x.TAX1Amount).ToDecimal();
            lblTotalTax.lblTax2 = entCashDTLs.Sum(x => x.TAX2Amount).ToDecimal();
            lblTotalTax.lblTax3 = entCashDTLs.Sum(x => x.TAX3Amount).ToDecimal();
            lblTotalTax.lblVAT = entCashDTLs.Sum(x => x.VATAmount).ToDecimal();
            lblTotalTax.lblCGST = entCashDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            lblTotalTax.lblSGST = entCashDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            lblTotalTax.lblIGST = entCashDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            txtTotalTax.Value = lblTotalTax.TotalTax;
            lblGross.Value = entCashDTLs.Sum(x => x.Amount).ToDecimal();
            lblGrandTotal.Value = entCashDTLs.Sum(x => x.NetAmount).ToDecimal();
            RecalculateAnalysis();
        }
        private void initRowDTL(CashDTL cashDTL)
        {
            cashDTL.TAX1Percentage = 0;
            cashDTL.TAX2Percentage = 0;
            cashDTL.TAX3Percentage = 0;
            cashDTL.VATPercentage = 0;
            cashDTL.SGSTPercentage = 0;
            cashDTL.IGSTPercentage = 0;
            cashDTL.CGSTPercentage = 0;
            cashDTL.NetAmount = 0;
            cashDTL.TAX1Amount = 0;
            cashDTL.TAX2Amount = 0;
            cashDTL.TAX3Amount = 0;
            cashDTL.VATAmount = 0;
            cashDTL.CGSTAmount = 0;
            cashDTL.SGSTAmount = 0;
            cashDTL.IGSTAmount = 0;
            

        }
        private void CalculateInclusiveAmount(CashDTL cashDTL)
        {
            if (cashDTL == null) { return; }
            if (cashDTL.FK_AccountID == null) { return; }
            Slab Tax1Slab, Tax2Slab, Tax3Slab, VATSlab, GSTSlab;
            decimal dcTotalTaxPercentage = 0;
            Tax1Slab = entTAX1Slabs.Where(x => x.id == cashDTL.FK_TAX1SlabID).SingleOrDefault();
            Tax2Slab = entTAX2Slabs.Where(x => x.id == cashDTL.FK_TAX2SlabID).SingleOrDefault();
            Tax3Slab = entTAX3Slabs.Where(x => x.id == cashDTL.FK_TAX3SlabID).SingleOrDefault();
            VATSlab = entVATSlabs.Where(x => x.id == cashDTL.FK_VATSlabID).SingleOrDefault();
            GSTSlab = entGSTSlabs.Where(x => x.id == cashDTL.FK_GSTSlabID).SingleOrDefault();
            if (Tax1Slab != null && Tax1Slab.isInclusive.toInt32()==1)
            {
                dcTotalTaxPercentage = dcTotalTaxPercentage + Tax1Slab.Value.ToDecimal();
            }
            if (Tax2Slab != null && Tax2Slab.isInclusive.toInt32() == 1)
            {
                dcTotalTaxPercentage = dcTotalTaxPercentage + Tax2Slab.Value.ToDecimal();
            }
            if (Tax3Slab != null && Tax3Slab.isInclusive.toInt32() == 1)
            {
                dcTotalTaxPercentage = dcTotalTaxPercentage + Tax3Slab.Value.ToDecimal();
            }
            if (VATSlab != null && VATSlab.isInclusive.toInt32() == 1)
            {
                dcTotalTaxPercentage = dcTotalTaxPercentage + VATSlab.Value.ToDecimal();
            }
            if (GSTSlab != null && GSTSlab.isInclusive.toInt32() == 1)
            {
                dcTotalTaxPercentage = dcTotalTaxPercentage + GSTSlab.Value.ToDecimal();
            }
            if (dcTotalTaxPercentage > 0)
            {
                cashDTL.Amount = (cashDTL.InclusiveAmount * 100) / (100 + dcTotalTaxPercentage);
            }
        }
        private void TaxCalculations(CashDTL cashDTL)
        {
            decimal dcTaxableAmount;
            if (cashDTL == null) { return; }
            if (cmbPaymentType.SelectedValue == null) { return; }
            initRowDTL(cashDTL);
            if (cashDTL.FK_AccountID == null) { return; }
            Slab Tax1Slab, Tax2Slab, Tax3Slab, VATSlab, GSTSlab;
            dcTaxableAmount = (cashDTL.Amount - cashDTL.Discount.ToDecimal()).ToDecimal();
            Tax1Slab = entTAX1Slabs.Where(x => x.id == cashDTL.FK_TAX1SlabID).SingleOrDefault();
            Tax2Slab = entTAX2Slabs.Where(x => x.id == cashDTL.FK_TAX2SlabID).SingleOrDefault();
            Tax3Slab = entTAX3Slabs.Where(x => x.id == cashDTL.FK_TAX3SlabID).SingleOrDefault();
            VATSlab = entVATSlabs.Where(x => x.id == cashDTL.FK_VATSlabID).SingleOrDefault();
            GSTSlab = entGSTSlabs.Where(x => x.id == cashDTL.FK_GSTSlabID).SingleOrDefault();
            cashDTL.NetAmount = dcTaxableAmount;
            if (Tax1Slab != null)
            {
                cashDTL.TAX1Percentage = Tax1Slab.Value;
                cashDTL.TAX1Amount = dcTaxableAmount * cashDTL.TAX1Percentage / 100;
                cashDTL.NetAmount = cashDTL.NetAmount + cashDTL.TAX1Amount;
            }
            if (Tax2Slab != null)
            {
                cashDTL.TAX2Percentage = Tax2Slab.Value;
                cashDTL.TAX2Amount = dcTaxableAmount * cashDTL.TAX2Percentage / 100;
                cashDTL.NetAmount = cashDTL.NetAmount + cashDTL.TAX2Amount;
            }
            if (Tax3Slab != null)
            {
                cashDTL.TAX3Percentage = Tax2Slab.Value;
                cashDTL.TAX3Amount = dcTaxableAmount * cashDTL.TAX3Percentage / 100;
                cashDTL.NetAmount = cashDTL.NetAmount + cashDTL.TAX3Amount;
            }
            if (VATSlab != null)
            {
                cashDTL.VATPercentage = VATSlab.Value;
                cashDTL.VATAmount = (dcTaxableAmount * cashDTL.VATPercentage / 100).ToRoundNo();
                cashDTL.NetAmount = cashDTL.NetAmount + cashDTL.VATAmount;
            }
            if (GSTSlab != null)
            {
                if (cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTIntraStateB2B || cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTIntraStateB2BUnreg)
                {
                    cashDTL.CGSTPercentage = GSTSlab.Value / 2;
                    cashDTL.SGSTPercentage = GSTSlab.Value / 2;

                    cashDTL.CGSTAmount = dcTaxableAmount * cashDTL.SGSTPercentage / 100;
                    cashDTL.SGSTAmount = dcTaxableAmount * cashDTL.SGSTPercentage / 100;
                    cashDTL.NetAmount = cashDTL.NetAmount + cashDTL.CGSTAmount + cashDTL.SGSTAmount;
                }
                else if (cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTInterStateB2B || cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTInterStateB2BUnreg)
                {
                    cashDTL.IGSTPercentage = GSTSlab.Value;
                    cashDTL.IGSTAmount = dcTaxableAmount * cashDTL.IGSTPercentage / 100;
                    cashDTL.NetAmount = cashDTL.NetAmount + cashDTL.IGSTAmount;
                }
            }
            

        }
        private void UpdateAccountBalanceColumn()
        {
            foreach (CashDTL cashdtl in entCashDTLs)
            {
                cashdtl.OldBalance = aniHelper.getAccountBalance(cashdtl.FK_AccountID.toInt32(), dtVoucherDate.Value, entCashHdr.FK_VoucherHdrID ?? 0);
            }
            dgDetails.Refresh();
        }
        private void NewCashier()
        {
            atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView();
            frm.CurrentEmployeeType = (int)ENMVEmployeeType.Cashier;
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            frm.Text = MessageKeys.MsgCashier;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentEmployee != null)
                {
                    entCashiers.Add(frm.CurrentEmployee);
                    objLib.fnFillCombo(ref cmbCashier, entCashiers, "Name", "id");
                    cmbCashier.SelectedValue = frm.CurrentEmployee.id;
                }
            }
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (CashDTL dtl in entCashDTLs)
            {
                if (dtl.FK_AccountID != null)
                {
                    dtl.Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Amount;
                    dtl.OldBalance = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.OldBalance;
                    dtl.Discount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Discount;
                    dtl.InclusiveAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.InclusiveAmount;
                    dtl.TAX1Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.TAX1Amount;
                    dtl.TAX2Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.TAX2Amount;
                    dtl.TAX3Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.TAX3Amount;
                    dtl.CGSTAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.CGSTAmount;
                    dtl.SGSTAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.SGSTAmount;
                    dtl.IGSTAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.IGSTAmount;
                    dtl.VATAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.VATAmount;
                    dtl.NetAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.NetAmount;
                }
            }
            foreach (CashAllocationDTL dtl in entCashAllocationDTLs)
            {
                if (dtl.FK_TransactionID != null)
                {
                    dtl.Amount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Amount;
                    dtl.ReturnAmount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.ReturnAmount;
                    dtl.Discount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Discount;
                    dtl.CreditNote = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.CreditNote;
                    dtl.Paid = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Paid;
                    dtl.PreDiscount = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.PreDiscount;
                    dtl.Balance = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Balance;
                    dtl.Payment = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Payment;
                }
            }
            CalcGrandAmount();
            previousExRate = txtExRate.Value2;
        }
        private void DeleteInvoice()
        {
            int hdrid = entCashHdr.id;
            foreach (CashDTL cashDTL in entCashDTLs)
            {
                if (cashDTL.FK_AccountID != null)
                    db.CashDTLs.DeleteObject(cashDTL);
            }
            foreach (CashAllocationDTL cashAlloc in entCashAllocationDTLs)
            {
                db.CashAllocationDTLs.DeleteObject(cashAlloc);
            }
            foreach (CashAnalysisDTL cashAnalysis in entCashAnalysisDTLs)
            {
                db.CashAnalysisDTLs.DeleteObject(cashAnalysis);
            }
            aniHelper.DeleteVoucher(entCashHdr.FK_VoucherHdrID, ref db);
            db.CashHDRs.DeleteObject(entCashHdr);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entCashHdr.Cancelled = true;
            entCashHdr.RecordStatus = false;
            aniHelper.DeleteVoucher(entCashHdr.FK_VoucherHdrID, ref db);
            db.ObjectStateManager.ChangeObjectState(entCashHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void GenerateAllocations(CashDTL cashDtl)
        {
            DataTable dtAllocations;
            SqlParameter paramCashDtlid = new SqlParameter("BankOrCashDTLID", cashDtl.id);
            SqlParameter paramAccountID = new SqlParameter("FK_AccountID", cashDtl.FK_AccountID);
            SqlParameter paramType = new SqlParameter("Type", 1);
            SqlParameter paramBranch = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            SqlParameter paramExRate = new SqlParameter("ExRate", txtExRate.Value2);
            SqlParameter paramAsOnDate = new SqlParameter("AsOnDate", (chkAdvance.Checked ? DateTime.Now : dtVoucherDate.Value).ToEnd());
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(paramCashDtlid);
            sqlParameters.Add(paramAccountID);
            sqlParameters.Add(paramType);
            sqlParameters.Add(paramBranch);
            sqlParameters.Add(paramExRate);
            sqlParameters.Add(paramAsOnDate);
            dtAllocations = new DataTable();
            dtAllocations = sqlHelper.ExecuteProcedure("Sp_GetAllPendingBillsForPayment", sqlParameters).Tables[0];
            bool blnNewRow = false;
			int iSlNo = 0;
            if(NewRecord)
            {
                DateTime dtDate = dtVoucherDate.Value.ToEnd();
                entCashAllocationDTLs.RemoveAll(x => x.VoucherDate > dtDate);
            }
            foreach (DataRow drow in dtAllocations.Rows)
            {
                int iTransactionID = drow["FK_TransactionID"].ToString().ToInt32();
				int iTransactionType = (int)aniHelper.GetTransactionTypeFromChar(drow["TransactionChar"].ToString().Trim());
                CashAllocationDTL allocDtl = entCashAllocationDTLs
					.Where(x => x.FK_TransactionID == iTransactionID && x.FK_CashDTLID == cashDtl.id 
						&& x.FK_MVTransactionTypeID == iTransactionType)
					.ToList().SingleOrDefault();
				if(allocDtl != null)
                {
                    blnNewRow = false;
                }
                else
                {
                    blnNewRow = true;
                    allocDtl = new CashAllocationDTL();
                }
				allocDtl.SlNo = ++iSlNo;
                allocDtl.FK_CashDTLID = cashDtl.id;
                allocDtl.TransactionChar = drow["TransactionChar"].ToString();
                allocDtl.VoucherNo = drow["VoucherNo"].ToString();
                allocDtl.VoucherDate = drow["VoucherDate"].ToString().toDateTime();
                allocDtl.Amount = drow["Amount"].ToString().ToDecimal();
				allocDtl.ReturnAmount = drow["ReturnAmount"].ToString().ToDecimal();
                allocDtl.CreditNote = drow["CreditNote"].ToString().ToDecimal();
                allocDtl.Paid = drow["Paid"].ToString().ToDecimal();
                allocDtl.PreDiscount = drow["PreDiscount"].ToString().ToDecimal();
                allocDtl.Balance = drow["Balance"].ToString().ToDecimal();
                allocDtl.PartyVNo = drow["PartyVNo"].ToString();
                allocDtl.Selected = Convert.ToBoolean(drow["Selected"]);
                if (blnNewRow)
                {
					allocDtl.FK_MVTransactionTypeID = (int)aniHelper.GetTransactionTypeFromChar(allocDtl.TransactionChar.Trim());
                    
                    allocDtl.FK_TransactionID = drow["FK_TransactionID"].ToString().ToInt32();
                    allocDtl.Discount = drow["Discount"].ToString().ToDecimal();
                    allocDtl.Payment = drow["Payment"].ToString().ToDecimal();
                    entCashAllocationDTLs.Add(allocDtl);
                }

            }
        }
        private void ShowAllocations()
        {
            CashDTL cashDtl = getCurrent();
            if (cashDtl == null) { return; }
            if (cashDtl.FK_AccountID == null) { return; }
            GenerateAllocations(cashDtl);
            if (!entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDtl.id).Any())
            {
                atMessageBox.Show(MessageKeys.MsgThereisNoPendingBills);
                return;
            }
			entCashAllocationDTLs.OrderBy(x => x.SlNo).ToList();
            entCashAllocationDTLs.Where(x => x.FK_AccountID == null).ToList().ForEach(x =>
            {
                x.FK_AccountID = cashDtl.FK_AccountID;
                x.AccountName = aniHelper.getLedNameFromAccountID(cashDtl.FK_AccountID.ToInt32());
            });
            CashAllocationDTLView frm = new CashAllocationDTLView(true,ref entCashAllocationDTLs, cashDtl, NumberFormat, false);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                {
                    cashDtl.InclusiveAmount = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDtl.id).Sum(x => x.Payment);
                }
                decimal dcmPayment = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDtl.id).Sum(x => x.Payment).ToDecimal();
                decimal dcmDiscount = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDtl.id).Sum(x => x.Discount).ToDecimal();
                cashDtl.Amount = dcmPayment + dcmDiscount;
                cashDtl.Discount = dcmDiscount;
                
            }
            CalcRowAmount();
            CalcGrandAmount();
        }
        private void ShowAllocationsGroupWise()
        {
            if (cmbAccountGroup.SelectedValue.ToInt32() == 0) { return; }
            int iNewDtlId = Int32.MinValue;
            foreach (AccountLedger item in aniHelper.GetAccountLedgers(cmbAccountGroup.SelectedValue.ToInt32()).OrderBy(x => x.LedgerName))
            {
                CashDTL cashDTL = entCashDTLs.FirstOrDefault(x => x.FK_AccountID == item.id);
                if (cashDTL == null)
                {
                    cashDTL = new CashDTL()
                    {
                        id = iNewDtlId++,
                        FK_AccountID = item.id,
                    };
                }
                GenerateAllocations(cashDTL);
                entCashAllocationDTLs.Where(x => x.FK_AccountID == null).ToList().ForEach(x =>
                {
                    x.FK_AccountID = item.id;
                    x.AccountName = item.LedgerName;
                });
            }

            if (!entCashAllocationDTLs.Any())
            {
                atMessageBox.Show(MessageKeys.MsgThereisNoPendingBills);
                return;
            }
            entCashAllocationDTLs = entCashAllocationDTLs.OrderBy(x => x.AccountName).ThenBy(x => x.SlNo).ToList();
            CashAllocationDTLView frm = new CashAllocationDTLView(true, ref entCashAllocationDTLs, null, NumberFormat, true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                foreach (CashAllocationDTL alldtl in entCashAllocationDTLs.Where(x => (x.Payment ?? 0) + (x.Discount ?? 0) == 0).ToList())
                {
                    entCashAllocationDTLs.Remove(alldtl);
                }
                var dtls = from ad in entCashAllocationDTLs
                           group ad by ad.FK_AccountID into grp
                           select grp;
                foreach (var item in dtls)
                {
                    bool blnNewDtl = false;
                    CashDTL cashDTL = entCashDTLs.Where(x => x.FK_AccountID == item.Key).FirstOrDefault();
                    if (cashDTL == null)
                    {
                        blnNewDtl = true;
                        int iDtlId = item.Select(x => x.FK_CashDTLID).FirstOrDefault().ToInt32(); //DtlId is same for an account
                        cashDTL = new CashDTL()
                        {
                            id = iDtlId,
                            FK_AccountID = item.Key
                        };

                        cashDTL.OldBalance = aniHelper.getAccountBalance(cashDTL.FK_AccountID.toInt32(), dtVoucherDate.Value, entCashHdr.FK_VoucherHdrID ?? 0);
                        initRowDTL(cashDTL);
                    }
                    if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                    {
                        cashDTL.InclusiveAmount = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDTL.id).Sum(x => x.Payment);
                    }
                    decimal dcmPayment = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDTL.id).Sum(x => x.Payment).ToDecimal();
                    decimal dcmDiscount = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDTL.id).Sum(x => x.Discount).ToDecimal();
                    cashDTL.Amount = dcmPayment + dcmDiscount;
                    cashDTL.Discount = dcmDiscount;
                    if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                    {
                        CalculateInclusiveAmount(cashDTL);
                    }
                    TaxCalculations(cashDTL);
                    if (blnNewDtl)
                        entCashDTLs.Add(cashDTL);

                }
            }
            BindGrid();
            CalcGrandAmount();
            LoadFullSerialNo();
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entCashAnalysisDTLs.Count == 0)
            {
                entCashAnalysisDTLs.Add(new CashAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (CashAnalysisDTL dtl in entCashAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage / 100).ToDecimal();
            }
        }
        #endregion

        #region Form Events
        private void CashReceiptView_atNewClick(object source)
        {            
            GetSeqNo("");
            PopulateEntities();
            PopulateCombos();
			Clear();
			cmbCashAccount.Focus();
        }
        private void CashVoucherView_atInitialise()
        {
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            objLib = new CommonLibClasses();
            LoadSettings();
            InitGridColumns();
            PopulateEntities();
            PopulateCombos();
            GetSeqNo("");
			dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            ShareButton.Visible = false;
            tooltip = new ToolTip();
            tooltip.SetToolTip(btnNewCashier ,MessageKeys.MsgNewCashier + " [F7]");
            tooltip.SetToolTip(btnAnalysis,MessageKeys.MsgAnalysis + " [F5]");
        }
        private void CashVoucherView_atAfterInitialise()
        {
            Clear();
            GetSeqNo("");
        }
        private bool CashReceiptView_atValidate(object source)
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                errProvider.RightToLeft = true;
            }
            if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
            if (entCashDTLs.Where(x => x.FK_AccountID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
            if (cmbCashAccount.SelectedValue == null) { errProvider.SetError(cmbCashAccount, MessageKeys.MsgCashAccountShouldBeSelected); return false; }
            if (cmbCashier.SelectedValue == null) { errProvider.SetError(cmbCashier, MessageKeys.MsgCashierMustBeSelected); return false; }
            if (cmbPaymentType.SelectedValue == null) { errProvider.SetError(cmbPaymentType, MessageKeys.MsgReceiptTypeMustBeSelected); return false; }
            if (GlobalFunctions.blnMultiCurrency)
            {
                if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
            }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                CashDTL cashDTL = (CashDTL)drow.DataBoundItem;
				if(cashDTL != null && cashDTL.FK_AccountID != null)
                {
                    if (cashDTL.Amount == 0)
                    {
                        drow.ErrorText = MessageKeys.MsgAmountMustBeGreaterThanZero;
                        dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
                        return false;
                    }
                    if (cashDTL.Amount == null)
                    {
                        drow.ErrorText = MessageKeys.MsgAmountMustBeEntered;
                        dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
                        return false;
                    }
                }
            }
            return true;
        }
        private bool CashPaymentView_atPrint(object source)
        {
            if (cmbPaymentType.SelectedValue == null)
            {
                errProvider.SetError(cmbPaymentType, MessageKeys.MsgReceiptTypeMustBeSelected);
                return false;
            }
            if (entCashHdr.id == 0)
            {
                atMessageBox.Show("Save Voucher Before Print!");
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Cash Payment", entCashHdr.id, cmbPaymentType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool CashReceiptView_atSaveClick(object source, SaveClickEventArgs e)
        {
			try
			{
				if(NewRecord)
				{
					db = atContext.CreateContext();
					GetSeqNo(txtVoucherNo.Text);
				}
				#region Voucher Posting
				if(!blnSanctioningRequired)
				{
					entCashHdr.Sanctioned = true;
					PostVoucher();
					entCashHdr.FK_VoucherHdrID = entVoucherHdr.id;
				}
				else
				{
					entCashHdr.Sanctioned = false;
				}
				#endregion
				#region Saving CashHDR
				entCashHdr.LocationID = GlobalFunctions.LoginLocationID;
				entCashHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entCashHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
				entCashHdr.VoucherNo = txtVoucherNo.Text;
				entCashHdr.VoucherDate = dtVoucherDate.Value;
				entCashHdr.FK_MVReceiptType = cmbPaymentType.SelectedValue.ToString().ToInt32();
				entCashHdr.FK_CashAccountID = (Int32)cmbCashAccount.SelectedValue;
                entCashHdr.IsAdvance = chkAdvance.Checked;
                entCashHdr.RecordStatus = false;
				if(cmbCurrency.SelectedValue != null)
				{
					entCashHdr.FK_CurrencyHDRID = (Int32)cmbCurrency.SelectedValue;
					entCashHdr.ExRate = txtExRate.Value2;
				}
                entCashHdr.FK_AccountGroupID = cmbAccountGroup.SelectedValue.ToInt32() == 0
                    ? null
                    : (int?)cmbAccountGroup.SelectedValue;
                entCashHdr.FK_CashierID = cmbCashier.SelectedValue.ToString().ToInt32();
				entCashHdr.Comments = txtComments.Text;
				entCashHdr.GrandTotal = lblGrandTotal.Value;
				entCashHdr.FK_MVMode = (int)ENMVMTVoucherMode.Payment;
				if(NewRecord)
				{
					db.CashHDRs.AddObject(entCashHdr);
				}
				else
				{
					db.ObjectStateManager.ChangeObjectState(entCashHdr, System.Data.EntityState.Modified);
				}
				#endregion
				#region Removing Deleted CashDTLs Items
				var a1 = entOldCashDTLs.Select(x => new { id = x.id });
				var a2 = entCashDTLs.Select(y => new { id = y.id });
				var deletedItems = a1.Except(a2);
				foreach(var deletedItem in deletedItems)
				{
					CashDTL delItem = entOldCashDTLs.Where(x => x.id == deletedItem.id).First();
					db.CashDTLs.DeleteObject(delItem);
					entCashDTLs.Remove(delItem);
				}
				#endregion
				#region Removing Deleted CashAllocationDTLs Items
				var cAl1 = entOldCashAllocationDTLs.Select(x => new { id = x.id });
				var cAl2 = entCashAllocationDTLs.Select(y => new { id = y.id });
				var deletedAllocation = cAl1.Except(cAl2);
				foreach(var deletedItem in deletedAllocation)
				{
					CashAllocationDTL delItem = entOldCashAllocationDTLs.Where(x => x.id == deletedItem.id).First();
					db.CashAllocationDTLs.DeleteObject(delItem);
					entCashAllocationDTLs.Remove(delItem);
				}
				#endregion
				#region Removing Grid Items of Analysis
				var an1 = entOldCashAnalysisDTLs.Select(x => new { id = x.id });
				var an2 = entCashAnalysisDTLs.Select(y => new { id = y.id });
				var andeletedItems = an1.Except(an2);
				foreach(var andeletedItem in andeletedItems)
				{
					CashAnalysisDTL andelItem = entOldCashAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
					db.CashAnalysisDTLs.DeleteObject(andelItem);
					entCashAnalysisDTLs.Remove(andelItem);
				}
				#endregion
				#region Adding or Updating CashDTLs
				foreach(CashDTL cashDTL in bindCashDTL.List)
				{
					if(cashDTL.FK_AccountID != null)
					{
						cashDTL.FK_CashHDRID = entCashHdr.id;
						cashDTL.ContextID = iContextID;
						cashDTL.LocationID = GlobalFunctions.LoginLocationID;
						cashDTL.LoginUserID = GlobalFunctions.LoginUserID;
						if(db.CashDTLs.Where(x => x.id == cashDTL.id).ToList().Count == 0)
						{
							db.CashDTLs.AddObject(cashDTL);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(cashDTL, System.Data.EntityState.Modified);
						}
					}
				}
				#endregion
				#region Adding or Updating CashAllocationDTLs
				foreach(CashAllocationDTL cashAllocationDTL in entCashAllocationDTLs)
				{
					if(cashAllocationDTL.VoucherNo != null)
					{
						cashAllocationDTL.ContextID = iContextID;
						cashAllocationDTL.LocationID = GlobalFunctions.LoginLocationID;
						cashAllocationDTL.LoginUserID = GlobalFunctions.LoginUserID;
						if(db.CashAllocationDTLs.Where(x => x.id == cashAllocationDTL.id).ToList().Count == 0)
						{
							db.CashAllocationDTLs.AddObject(cashAllocationDTL);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(cashAllocationDTL, System.Data.EntityState.Modified);
						}
					}
				}
				#endregion
				#region Adding or Updating of Analysis
				foreach(CashAnalysisDTL anlysisdtl in entCashAnalysisDTLs)
				{
					anlysisdtl.FK_CashHDRID = entCashHdr.id;
					anlysisdtl.ContextID = iContextID;
					anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
					anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
					if(db.CashAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
					{
						db.CashAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.CashPayment, entCashHdr.id);
                }
                #endregion
                db.SaveChanges();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataSync) { GlobalFunctions.AddToDataSync(entCashHdr.id, "CP"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("CP"); }
                return true;
			}
			catch(UpdateException updEx)
			{
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_CashVoucherNo"))
					{
                        atMessageBox.Show(MessageKeys.MsgVoucherNumberAlreadyExistsInCashReceipt);
                        txtVoucherNo.Focus();
                        return false;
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
        private void CashReceiptView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.CashPayment;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool CashReceiptView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                Clear();
                VoucherSearch entVoucherSearch = new VoucherSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entVoucherSearch).Id);

            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.AfterSearch);
            }
            return true;
        }
        private bool CashReceiptView_atDelete(object source, DeleteClickEventArgs e)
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
                this.CashReceiptView_atNewClick(source);
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private void CashPaymentView_atAfterDelete(object source)
        {
            NewClick();
        }
        #endregion

        #region GridMethods
        private CashDTL getCurrent()
        {
            try
            {
                if (dgDetails.CurrentRow != null)
                {
                    CashDTL cashDTL = (CashDTL)dgDetails.CurrentRow.DataBoundItem;
                    return cashDTL;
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
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (!bindCashDTL.AllowNew) { return; } 
            dgDetails.CurrentRow.Cells[col_SlNo.Name].Value = dgDetails.CurrentRow.Cells[col_SlNo.Name].RowIndex + 1;
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                row.Cells[col_SlNo.Name].Value = i;
                i = i + 1;
            }

        }
        #endregion

        #region Grid Events
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            CashDTL cashdtl = getCurrent();
            if (cashdtl == null) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Account.Name)
            {
                cashdtl.OldBalance = aniHelper.getAccountBalance(cashdtl.FK_AccountID.toInt32(), dtVoucherDate.Value, entCashHdr.FK_VoucherHdrID ?? 0);
                entCashAllocationDTLs.RemoveAll(x => x.FK_CashDTLID == cashdtl.id);
                cashdtl.Discount = 0; cashdtl.Amount = 0;
                initRowDTL(cashdtl);
                CalcRowAmount();
                CalcGrandAmount();
            }
            if (cashdtl.id == 0)
            {
                cashdtl.id = entCashDTLs.Count + 99999999;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_InclusiveAmount.Name)
            {
                cashdtl.Amount = cashdtl.InclusiveAmount;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                cashdtl.InclusiveAmount = cashdtl.Amount;
            }
            CalcRowAmount();
            CalcGrandAmount();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                cashdtl.InclusiveAmount = cashdtl.NetAmount - cashdtl.Discount;
            }
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
            CalcGrandAmount();
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
        }
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                cb = (DataGridViewComboBoxEditingControl)e.Control;
                if (cb != null)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDown;
                    cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                }
            }
            else if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                }
            }
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_AllocationButton.Name)
            {
                ShowAllocations();
            }
        }
        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            CashDTL cashDtl = getCurrent();
            if (cashDtl != null)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
                {
                    decimal dcAmount = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDtl.id).Sum(x => x.Payment).ToDecimal();
                    if (dcAmount != 0)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Discount.Name)
                {
                    decimal dcDiscount = entCashAllocationDTLs.Where(x => x.FK_CashDTLID == cashDtl.id).Sum(x => x.Discount).ToDecimal();
                    if (dcDiscount != 0)
                    {
                        e.Cancel = true;
                    }
                }
            }
        }
        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //if (onLoad) { return; }
            //if (e.RowIndex == -1) { return; }
            //dgDetails.EndEdit();
            //CashDTL cashdtl = getCurrent();
            //if (cashdtl == null) { return; }
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Account.Name)
            //{
            //    cashdtl.OldBalance = aniHelper.getAccountBalance(cashdtl.FK_AccountID.toInt32());
            //    entCashAllocationDTLs.RemoveAll(x => x.FK_CashDTLID == cashdtl.id);
            //    cashdtl.Discount = 0; cashdtl.Amount = 0;
            //    initRowDTL(cashdtl);
            //    CalcRowAmount();
            //    CalcGrandAmount();
            //}
            //if (cashdtl.id == 0)
            //{
            //    cashdtl.id = entCashDTLs.Count + 99999999;
            //}
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_InclusiveAmount.Name)
            //{
            //    cashdtl.Amount = cashdtl.InclusiveAmount;
            //}
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            //{
            //    cashdtl.InclusiveAmount = cashdtl.Amount;
            //}
            //CalcRowAmount();
            //CalcGrandAmount();
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            //{
            //    cashdtl.InclusiveAmount = cashdtl.NetAmount - cashdtl.Discount;
            //}
        }
        #endregion

        #region Control Events
        private void btnNewCashier_Click(object sender, EventArgs e)
        {
            NewCashier();
        }
        private void cmbCashier_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
        private void txtExRate_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyExRate();
        }
        private void txtExRate_Enter(object sender, EventArgs e)
        {
            previousExRate = txtExRate.Value2;
        }
        private void btnGroupAllocation_Click(object sender, EventArgs e)
        {
            ShowAllocationsGroupWise();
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

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (NewRecord)
                UpdateAccountBalanceColumn();
        }

        private void CashReceiptView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.F5:
                        break;
                }
                return;
            }


            switch (e.KeyCode)
            {
                case Keys.F3:
                    ShowAllocations();
                    break;
                case Keys.F5:
                    if (btnAnalysis.Enabled == true) { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F6:

                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
                case Keys.F4:

                    break;
                case Keys.F10:

                    break;
                case Keys.F12:

                    break;
                case Keys.F7:
                    btnNewCashier_Click(sender, e);
                    break;
            }
        }
        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                frmCashAnalysis frm = new frmCashAnalysis(entCashAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
        private void cmbReceiptType_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (CashDTL cashDTL in entCashDTLs)
            {
                if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                {
                    CalculateInclusiveAmount(cashDTL);
                }
                TaxCalculations(cashDTL);
            }
            CalcGrandAmount();
        }
        #endregion

        #region Voucher Posting
        private void PostVoucher()
        {
            bool blnNewRecord;
            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
            entSlabAccountSettings = db.SlabAccountSettings.ToList();
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entCashHdr.FK_VoucherHdrID != null && entCashHdr.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entCashHdr.FK_VoucherHdrID).SingleOrDefault();
                    blnNewRecord = false;
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
            }
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int iTax1AccountID = aniHelper.getAccountIDofTax1Payment(entSlabAccountSettings);
            int iTax2AccountID = aniHelper.getAccountIDofTax2Payment(entSlabAccountSettings);
            int iTax3AccountID = aniHelper.getAccountIDofTax3Payment(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATPayment(entSlabAccountSettings);
            int iCGSTAccountID = aniHelper.getAccountIDofCGSTPayment(entSlabAccountSettings);
            int iSGSTAccountID = aniHelper.getAccountIDofSGSTPayment(entSlabAccountSettings);
            int iIGSTAccountID = aniHelper.getAccountIDofIGSTPayment(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountPayment(entSlabAccountSettings);
            int iCashAccountID=cmbCashAccount.SelectedValue.ToString2().ToInt32();
            decimal dcmGrandTotal = lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(), lblGrandTotal.Value, txtVoucherNo.Text, "CP");
            foreach (CashDTL dtl in entCashDTLs)
            {
                if (dtl.FK_AccountID != null)
                {
                    string sNarration = entAccounts.Where(x => x.id == dtl.FK_AccountID).SingleOrDefault().LedgerName;
                    // Credit Amount to Cash Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCashAccountID, sNarration, dcExRate, (dtl.NetAmount.ToDecimal() * dcExRate) * (-1), dtl.NetAmount.ToDecimal() * (-1), txtComments.Text, dtl.Remarks,dtl.Narration);

                    //Debit Gross Amount to Grid Account (Party Account)
                    aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, dtl.FK_AccountID.toInt32(), cmbCashAccount.Text, dcExRate, ((dtl.Amount.ToDecimal() - dtl.Discount.ToDecimal()) * dcExRate), (dtl.Amount.ToDecimal() - dtl.Discount.ToDecimal()), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit Discount to Grid Account (Party Account)
                    if (dtl.Discount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID.toInt32(), aniHelper.getLedNameFromAccountID(iDiscountAccountID), dcExRate, (dtl.Discount.ToDecimal() * dcExRate), dtl.Discount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);

                    //Debit Tax1 Posting
                    if (dtl.TAX1Amount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbCashAccount.Text, dcExRate, (dtl.TAX1Amount.ToDecimal() * dcExRate), dtl.TAX1Amount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    // Tax2 Posting
                    if (dtl.TAX2Amount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbCashAccount.Text, dcExRate, (dtl.TAX2Amount.ToDecimal() * dcExRate), dtl.TAX2Amount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    // Tax3 Posting
                    if (dtl.TAX3Amount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, cmbCashAccount.Text, dcExRate, (dtl.TAX3Amount.ToDecimal() * dcExRate), dtl.TAX3Amount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    if (dtl.Discount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, cmbCashAccount.Text, dcExRate, (dtl.Discount.ToDecimal() * dcExRate) * (-1), dtl.Discount.ToDecimal() * (-1), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit Vat
                    if (dtl.VATAmount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, cmbCashAccount.Text, dcExRate, (dtl.VATAmount.ToDecimal() * dcExRate), dtl.VATAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit CGST
                    if (dtl.CGSTAmount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, cmbCashAccount.Text, dcExRate, (dtl.CGSTAmount.ToDecimal() * dcExRate), dtl.CGSTAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit SGST
                    if (dtl.SGSTAmount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, cmbCashAccount.Text, dcExRate, (dtl.SGSTAmount.ToDecimal() * dcExRate), dtl.SGSTAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit IGST
                    if (dtl.IGSTAmount.Value != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, cmbCashAccount.Text, dcExRate, (dtl.IGSTAmount.ToDecimal() * dcExRate), dtl.IGSTAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                }
                
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entCashAnalysisDTLs.Select(x => new AnalysisDTL
            { 
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue=x.FK_MVAnalysisValue,
                Percentage=x.Percentage,
                Value=x.Value
                    
            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);

        }
       
        #endregion

        private void CashPaymentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }

        private bool CashPaymentView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entCashHdr.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.CashPayment, dtVoucherDate.Value, entCashHdr.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                return false;
            }
            return true;
        }

        private bool CashPaymentView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingCashPayment)
            {
                PrintClick();
            }
            NewClick();
            return true;
        }

        #region Pending Works
        // Voucher Posting -Completed,Rounding Issue
        //Forex Posting -Need to Done
        // Grid Navigation --
        // Inclusive Rate --Done
        #endregion


















    }
}
