using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
namespace atACC.ANI.Transactions
{
    public partial class BankPaymentView : SearchFormBase2
    {
        #region Private Variable
        public atACCContextEntities db;
        List<AccountLedger> entBankAccounts;
        List<AccountLedger> entAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entPaymentTypes;
        BankVoucherHDR entBankVoucherHDR;
        List<BankVoucherDTL> entBankVoucherDTLs;
        List<BankVoucherDTL> entOldBankVoucherDTLs;
        List<BankVoucherAllocationDTL> entBankVoucherAllocationDTLs;
        List<BankVoucherAllocationDTL> entOldBankVoucherAllocationDTLs;
        List<Slab> entGSTSlabs, entVATSlabs, entTAX1Slabs, entTAX2Slabs, entTAX3Slabs;
        List<Employee> entCashiers;
        List<AccountGroup> entAccountGroups;
        CommonLibClasses objLib;
        int iCurrencyID, iDefaultBankAccountID = 0, iDefaultPaymentType, iDefaultCashier;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        decimal previousExRate;
        string NumberFormat;
        bool onLoad = false;
        DataGridViewComboBoxEditingControl cb;
        List<BankVoucherAnalysisDTL> entBankVoucherAnalysisDTLs;
        List<BankVoucherAnalysisDTL> entOldBankVoucherAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        List<MasterValue> entInstrumentTypes;
        List<MasterValue> entCardTypes;
        bool blnSanctioningRequired = false;
        VoucherHDR entVoucherHdr;
        List<MasterValue> entInstrumentStatuses;
        ToolTip tooltip;
        #endregion

        #region Constructor
        public BankPaymentView()
        {
            InitializeComponent();
            dgDetails.sGridID = "1C8BC759-8852-4124-A459-73ACA0A75E4B";
            iContextID = (int)EnContextID.ANI_BankPaymentView;
            db = atContext.CreateContext();

        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.BankVoucherHDRs.Where(x => x.FK_MVMode == (int)ENMVMTVoucherMode.Payment).OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entBankVoucherHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.BankVoucherHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int bankVoucherHDRID)
        {
            db = atContext.CreateContext();
            onLoad = true;
            entBankVoucherHDR = db.BankVoucherHDRs.Where(x => x.id == bankVoucherHDRID).SingleOrDefault();
            if (entBankVoucherHDR != null)
            {
                #region Add Inactive Accounts
                #region BankAccount
                if (entBankAccounts.Where(x => x.id == entBankVoucherHDR.FK_BankAccountID).ToList().Count == 0)
                {
                    AccountLedger _BankAcc = new AccountLedger();
                    _BankAcc = db.AccountLedgers.Where(x => x.id == entBankVoucherHDR.FK_BankAccountID).SingleOrDefault();
                    entBankAccounts.Add(_BankAcc);
                    objLib.fnFillCombo(ref cmbBankAccount, entBankAccounts, "LedgerName", "id");
                }
                #endregion

                #region Cashier
                if (entCashiers.Where(x => x.id == entBankVoucherHDR.FK_CashierID).ToList().Count == 0)
                {
                    Employee _Cashier = new Employee();
                    _Cashier = db.Employees.Where(x => x.id == entBankVoucherHDR.FK_CashierID).SingleOrDefault();
                    entCashiers.Add(_Cashier);
                    objLib.fnFillCombo(ref cmbCashier, entCashiers, "LedgerName", "id");
                }
                #endregion
                #endregion

                fnPopulateAllStatus(true);
                txtVoucherNo.Text = entBankVoucherHDR.VoucherNo;
                dtVoucherDate.Value = entBankVoucherHDR.VoucherDate.Value;
                cmbBankAccount.SelectedValue = entBankVoucherHDR.FK_BankAccountID;
                cmbCurrency.SelectedValue = entBankVoucherHDR.FK_CurrencyHDRID;
                txtExRate.Value2 = entBankVoucherHDR.ExRate.ToDecimal();
                cmbCashier.SelectedValue = entBankVoucherHDR.FK_CashierID;
                cmbPaymentType.SelectedValue = entBankVoucherHDR.FK_MVReceiptType;
                txtComments.Text = entBankVoucherHDR.Comments;
                cmbAccountGroup.SelectedValue = entBankVoucherHDR.FK_AccountGroupID ?? 0;
                chkAdvance.Checked = entBankVoucherHDR.IsAdvance ?? false;
                if (!entBankVoucherHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entBankVoucherHDR.Cancelled.toBool())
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
                entBankVoucherDTLs = db.BankVoucherDTLs.Where(x => x.FK_BankVoucherHDRID == entBankVoucherHDR.id).ToList();
                entBankVoucherDTLs.ForEach(x =>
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
                entOldBankVoucherDTLs = new List<BankVoucherDTL>(entBankVoucherDTLs);
                var allocationDtl = (from bankalloc in db.BankVoucherAllocationDTLs
                                                join BankVoucherDTL in db.BankVoucherDTLs on bankalloc.FK_BankVoucherDTLID equals BankVoucherDTL.id
                                                join acc in db.AccountLedgers on BankVoucherDTL.FK_AccountID equals acc.id
                                                where BankVoucherDTL.FK_BankVoucherHDRID == entBankVoucherHDR.id
                                                select new { bankalloc, acc }).ToList();
                allocationDtl.ForEach(x =>
                {
                    x.bankalloc.FK_AccountID = x.acc.id;
                    x.bankalloc.AccountName = x.acc.LedgerName;
                });
                entBankVoucherAllocationDTLs = allocationDtl.Select(x => x.bankalloc).ToList();
                entOldBankVoucherAllocationDTLs = new List<BankVoucherAllocationDTL>(entBankVoucherAllocationDTLs);
                entBankVoucherAnalysisDTLs = db.BankVoucherAnalysisDTLs.Where(x => x.FK_BankVoucherHDRID == entBankVoucherHDR.id).ToList();
                entOldBankVoucherAnalysisDTLs = new List<BankVoucherAnalysisDTL>(entBankVoucherAnalysisDTLs);
                BindGrid();
                CalcGrandAmount();
                LoadFullSerialNo();
            }
            onLoad = false;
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
            bindBankVoucherDTL.DataSource = null;
            dgDetails.DataSource = null;
            bindBankVoucherDTL.DataSource = entBankVoucherDTLs;
            dgDetails.DataSource = bindBankVoucherDTL;
        }
        private void fnPopulateAllStatus(bool blnAll)
        {
            if (!blnAll)
            {
                entInstrumentStatuses = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentStatus
                    && x.id != (int)ENMVInstrumentStatus.Bounced
                    ).ToList();
            }
            else
            {
                entInstrumentStatuses = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentStatus).ToList();
            }
            colInstStatus.DisplayMember = "Name"; colInstStatus.ValueMember = "id"; colInstStatus.DataSource = entInstrumentStatuses;
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbBankAccount, entBankAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbPaymentType, entPaymentTypes, "Name", "id");
            objLib.fnFillCombo(ref cmbCashier, entCashiers, "Name", "id");
            objLib.fnFillCombo(ref cmbAccountGroup, entAccountGroups, "GroupName", "id");
            col_Account.DisplayMember = "LedgerName"; col_Account.ValueMember = "id"; col_Account.DataSource = entAccounts;
            col_GSTSlab.DisplayMember = "Name"; col_GSTSlab.ValueMember = "id"; col_GSTSlab.DataSource = entGSTSlabs;
            col_VATSlab.DisplayMember = "Name"; col_VATSlab.ValueMember = "id"; col_VATSlab.DataSource = entVATSlabs;
            col_TAX1Slab.DisplayMember = "Name"; col_TAX1Slab.ValueMember = "id"; col_TAX1Slab.DataSource = entTAX1Slabs;
            col_TAX2Slab.DisplayMember = "Name"; col_TAX2Slab.ValueMember = "id"; col_TAX2Slab.DataSource = entTAX2Slabs;
            col_Tax3Slab.DisplayMember = "Name"; col_Tax3Slab.ValueMember = "id"; col_Tax3Slab.DataSource = entTAX3Slabs;
            col_InstrumentType.DisplayMember = "Description"; col_InstrumentType.ValueMember = "id"; col_InstrumentType.DataSource = entInstrumentTypes;
            col_CardType.DisplayMember = "Description"; col_CardType.ValueMember = "id"; col_CardType.DataSource = entCardTypes;

        }
        private void PopulateEntities()
        {
            entBankAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 26 && x.Status == 1)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entPaymentTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPaymentType);
            List<int> iExcludeAccounts = aniHelper.GetAccountLedgers((int)ENAccountGroups.Banks).Select(x => x.id).ToList();
            entAccounts = db.AccountLedgers.Where(x => !(iExcludeAccounts.Contains(x.id)))
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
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
            entGSTSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).OrderBy(x => x.Name).ToList();
            entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
            entTAX1Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).OrderBy(x => x.Name).ToList();
            entTAX2Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).OrderBy(x => x.Name).ToList();
            entTAX3Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).OrderBy(x => x.Name).ToList();
            entInstrumentTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType).OrderBy(x => x.Name).ToList();
            entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).OrderBy(x => x.Name).ToList();


            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).OrderBy(x => x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
            entBankVoucherDTLs = new List<BankVoucherDTL>();
            entBankVoucherAllocationDTLs = new List<BankVoucherAllocationDTL>();
            entOldBankVoucherDTLs = new List<BankVoucherDTL>(entBankVoucherDTLs);
            entOldBankVoucherAllocationDTLs = new List<BankVoucherAllocationDTL>(entBankVoucherAllocationDTLs);
            entBankVoucherAnalysisDTLs = new List<BankVoucherAnalysisDTL>();
            entOldBankVoucherAnalysisDTLs = new List<BankVoucherAnalysisDTL>(entBankVoucherAnalysisDTLs);
            fnPopulateAllStatus(false);
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.BankPayment).Single().NoofDecimals.ToString2();
            lblGross.Format = NumberFormat;
            lblTotalTax.Format = NumberFormat;
            txtTotalTax.Format = NumberFormat;
            lblGrandTotal.Format = NumberFormat;
            txtExRate.Format = ANICommon.ExRateFormat;
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            int iDefaultBankID = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            if (db.Banks.Where(x => x.id == iDefaultBankID).Any())
            {
                iDefaultBankAccountID = db.Banks.Where(x => x.id == iDefaultBankID).Single().FK_AccountID.toInt32();
            }
            iDefaultPaymentType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.PaymentType).Single().Value.toInt32();
            iDefaultCashier = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCashier).Single().Value.toInt32();
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInBankVoucher);

            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lblGrandTotal.Format = NumberFormat;

            lblAccountGroup.Visible = cmbAccountGroup.Visible = btnGroupAllocation.Visible 
                = GlobalFunctions.blnGroupWiseAllocationInReceiptAndPayment;
        }

        private void Clear()
        {
            fnPopulateAllStatus(false);
            ApplyLoginUserSettings();
            cmbBankAccount.SelectedValue = iDefaultBankAccountID;
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbPaymentType.SelectedValue = iDefaultPaymentType;
            cmbCashier.SelectedValue = iDefaultCashier;
            cmbAccountGroup.SelectedValue = 0;
            entBankVoucherDTLs = new List<BankVoucherDTL>();
            entBankVoucherAllocationDTLs = new List<BankVoucherAllocationDTL>();
            entOldBankVoucherDTLs = new List<BankVoucherDTL>(entBankVoucherDTLs);
            entOldBankVoucherAllocationDTLs = new List<BankVoucherAllocationDTL>(entBankVoucherAllocationDTLs);
            entBankVoucherAnalysisDTLs = new List<BankVoucherAnalysisDTL>();
            entOldBankVoucherAnalysisDTLs = new List<BankVoucherAnalysisDTL>(entBankVoucherAnalysisDTLs);
            lblStatus.Visible = false;
            BindGrid();
            entBankVoucherHDR = new BankVoucherHDR();
            //SaveButton.Visible = EditButton.Visible = true;
        }

        private void GetSeqNo(string svno)
        {
            int iVoucherTypeID = cmbPaymentType.SelectedValue == null ? 0 : cmbPaymentType.SelectedValue.ToString().ToInt32();
            int iDepoID = 0;
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.BankPayment, iVoucherTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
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

            cmbPaymentType.Visible = GlobalFunctions.blnShowPaymentType;
            lblPaymentType.Visible = GlobalFunctions.blnShowPaymentType;
            col_TAX1Slab.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
            col_TAX1Slab.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
            col_TAX1Slab.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
        }
        private void CalcRowAmount()
        {
            BankVoucherDTL BankVoucherDTL = getCurrent();
            if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
            {
                CalculateInclusiveAmount(BankVoucherDTL);
            }
            TaxCalculations(BankVoucherDTL);
        }
        private void UpdateAccountBalanceColumn()
        {
            foreach (BankVoucherDTL bankVoucherDtl in entBankVoucherDTLs)
            {
                bankVoucherDtl.OldBalance = aniHelper.getAccountBalance(bankVoucherDtl.FK_AccountID.toInt32(), dtVoucherDate.Value, bankVoucherDtl.FK_VoucherHDRID ?? 0);
            }
            dgDetails.Refresh();
        }
        private void SetDefaultInstrumentStatus()
        {
            BankVoucherDTL BankVoucherDTL = getCurrent();
            if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.Cheque && BankVoucherDTL.InstrumentStatus == null)
            {
                BankVoucherDTL.InstrumentStatus = (int)ENMVInstrumentStatus.None;
                BankVoucherDTL.FK_MVCardType = null;
            }
            else if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.DD && BankVoucherDTL.InstrumentStatus == null)
            {
                BankVoucherDTL.InstrumentStatus = (int)ENMVInstrumentStatus.None;
                BankVoucherDTL.FK_MVCardType = null;
            }
            else if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.CreditCard)
            {
                BankVoucherDTL.InstrumentStatus = (int)ENMVInstrumentStatus.Cleared;
            }
            else if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.EWallet)
            {
                BankVoucherDTL.InstrumentStatus = (int)ENMVInstrumentStatus.Cleared;
                BankVoucherDTL.FK_MVCardType = null;
            }
            else if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.OnlineBanking)
            {
                BankVoucherDTL.InstrumentStatus = (int)ENMVInstrumentStatus.Cleared;
                BankVoucherDTL.FK_MVCardType = null;
            }
        }
        private void CalcGrandAmount()
        {
            lblTotalTax.lblTax1 = entBankVoucherDTLs.Sum(x => x.TAX1Amount).ToDecimal();
            lblTotalTax.lblTax2 = entBankVoucherDTLs.Sum(x => x.TAX2Amount).ToDecimal();
            lblTotalTax.lblTax3 = entBankVoucherDTLs.Sum(x => x.TAX3Amount).ToDecimal();
            lblTotalTax.lblVAT = entBankVoucherDTLs.Sum(x => x.VATAmount).ToDecimal();
            lblTotalTax.lblCGST = entBankVoucherDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            lblTotalTax.lblSGST = entBankVoucherDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            lblTotalTax.lblIGST = entBankVoucherDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            txtTotalTax.Value = lblTotalTax.TotalTax;
            lblGross.Value = entBankVoucherDTLs.Sum(x => x.Amount).ToDecimal();
            lblGrandTotal.Value = entBankVoucherDTLs.Sum(x => x.NetAmount).ToDecimal();
            RecalculateAnalysis();
        }
        private void initRowDTL(BankVoucherDTL bankVoucherDTL)
        {
            bankVoucherDTL.TAX1Percentage = 0;
            bankVoucherDTL.TAX2Percentage = 0;
            bankVoucherDTL.TAX3Percentage = 0;
            bankVoucherDTL.VATPercentage = 0;
            bankVoucherDTL.SGSTPercentage = 0;
            bankVoucherDTL.IGSTPercentage = 0;
            bankVoucherDTL.CGSTPercentage = 0;
            bankVoucherDTL.NetAmount = 0;
            bankVoucherDTL.TAX1Amount = 0;
            bankVoucherDTL.TAX2Amount = 0;
            bankVoucherDTL.TAX3Amount = 0;
            bankVoucherDTL.VATAmount = 0;
            bankVoucherDTL.CGSTAmount = 0;
            bankVoucherDTL.SGSTAmount = 0;
            bankVoucherDTL.IGSTAmount = 0;


        }
        private void CalculateInclusiveAmount(BankVoucherDTL bankVoucherDTL)
        {
            if (bankVoucherDTL == null) { return; }
            if (bankVoucherDTL.FK_AccountID == null) { return; }
            Slab Tax1Slab, Tax2Slab, Tax3Slab, VATSlab, GSTSlab;
            decimal dcTotalTaxPercentage = 0;
            Tax1Slab = entTAX1Slabs.Where(x => x.id == bankVoucherDTL.FK_TAX1SlabID).SingleOrDefault();
            Tax2Slab = entTAX2Slabs.Where(x => x.id == bankVoucherDTL.FK_TAX2SlabID).SingleOrDefault();
            Tax3Slab = entTAX3Slabs.Where(x => x.id == bankVoucherDTL.FK_TAX3SlabID).SingleOrDefault();
            VATSlab = entVATSlabs.Where(x => x.id == bankVoucherDTL.FK_VATSlabID).SingleOrDefault();
            GSTSlab = entGSTSlabs.Where(x => x.id == bankVoucherDTL.FK_GSTSlabID).SingleOrDefault();
            if (Tax1Slab != null && Tax1Slab.isInclusive.toInt32() == 1)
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
                bankVoucherDTL.Amount = (bankVoucherDTL.InclusiveAmount * 100) / (100 + dcTotalTaxPercentage);
            }
        }
        private void TaxCalculations(BankVoucherDTL bankVoucherDTL)
        {
            decimal dcTaxableAmount;
            if (bankVoucherDTL == null) { return; }
            if (cmbPaymentType.SelectedValue == null) { return; }
            initRowDTL(bankVoucherDTL);
            if (bankVoucherDTL.FK_AccountID == null) { return; }
            Slab Tax1Slab, Tax2Slab, Tax3Slab, VATSlab, GSTSlab;
            dcTaxableAmount = (bankVoucherDTL.Amount - bankVoucherDTL.Discount.ToDecimal()).ToDecimal();
            Tax1Slab = entTAX1Slabs.Where(x => x.id == bankVoucherDTL.FK_TAX1SlabID).SingleOrDefault();
            Tax2Slab = entTAX2Slabs.Where(x => x.id == bankVoucherDTL.FK_TAX2SlabID).SingleOrDefault();
            Tax3Slab = entTAX3Slabs.Where(x => x.id == bankVoucherDTL.FK_TAX3SlabID).SingleOrDefault();
            VATSlab = entVATSlabs.Where(x => x.id == bankVoucherDTL.FK_VATSlabID).SingleOrDefault();
            GSTSlab = entGSTSlabs.Where(x => x.id == bankVoucherDTL.FK_GSTSlabID).SingleOrDefault();
            bankVoucherDTL.NetAmount = dcTaxableAmount;
            if (Tax1Slab != null)
            {
                bankVoucherDTL.TAX1Percentage = Tax1Slab.Value;
                bankVoucherDTL.TAX1Amount = dcTaxableAmount * bankVoucherDTL.TAX1Percentage / 100;
                bankVoucherDTL.NetAmount = bankVoucherDTL.NetAmount + bankVoucherDTL.TAX1Amount;
            }
            if (Tax2Slab != null)
            {
                bankVoucherDTL.TAX2Percentage = Tax2Slab.Value;
                bankVoucherDTL.TAX2Amount = dcTaxableAmount * bankVoucherDTL.TAX2Percentage / 100;
                bankVoucherDTL.NetAmount = bankVoucherDTL.NetAmount + bankVoucherDTL.TAX2Amount;
            }
            if (Tax3Slab != null)
            {
                bankVoucherDTL.TAX3Percentage = Tax2Slab.Value;
                bankVoucherDTL.TAX3Amount = dcTaxableAmount * bankVoucherDTL.TAX3Percentage / 100;
                bankVoucherDTL.NetAmount = bankVoucherDTL.NetAmount + bankVoucherDTL.TAX3Amount;
            }
            if (VATSlab != null)
            {
                bankVoucherDTL.VATPercentage = VATSlab.Value;
                bankVoucherDTL.VATAmount = (dcTaxableAmount * bankVoucherDTL.VATPercentage / 100).ToRoundNo();
                bankVoucherDTL.NetAmount = bankVoucherDTL.NetAmount + bankVoucherDTL.VATAmount;
            }
            if (GSTSlab != null)
            {
                if (cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTIntraStateB2B || cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTIntraStateB2BUnreg)
                {
                    bankVoucherDTL.CGSTPercentage = GSTSlab.Value / 2;
                    bankVoucherDTL.SGSTPercentage = GSTSlab.Value / 2;

                    bankVoucherDTL.CGSTAmount = dcTaxableAmount * bankVoucherDTL.SGSTPercentage / 100;
                    bankVoucherDTL.SGSTAmount = dcTaxableAmount * bankVoucherDTL.SGSTPercentage / 100;
                    bankVoucherDTL.NetAmount = bankVoucherDTL.NetAmount + bankVoucherDTL.CGSTAmount + bankVoucherDTL.SGSTAmount;
                }
                else if (cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTInterStateB2B || cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTInterStateB2BUnreg)
                {
                    bankVoucherDTL.IGSTPercentage = GSTSlab.Value;
                    bankVoucherDTL.IGSTAmount = dcTaxableAmount * bankVoucherDTL.IGSTPercentage / 100;
                    bankVoucherDTL.NetAmount = bankVoucherDTL.NetAmount + bankVoucherDTL.IGSTAmount;
                }
            }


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
            //frm.lblHeading.Text = MessageKeys.MsgCashier;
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
            foreach (BankVoucherDTL dtl in entBankVoucherDTLs)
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
            foreach (BankVoucherAllocationDTL dtl in entBankVoucherAllocationDTLs)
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
            int hdrid = entBankVoucherHDR.id;
            foreach (BankVoucherDTL BankVoucherDTL in entBankVoucherDTLs)
            {
                if (BankVoucherDTL.FK_AccountID != null)
                {
                    if (BankVoucherDTL.FK_VoucherHDRID != null)
                    {
                        aniHelper.DeleteVoucher(BankVoucherDTL.FK_VoucherHDRID, ref db);
                    }
                    if (BankVoucherDTL.FK_BouncedVoucherHDRID != null)
                    {
                        aniHelper.DeleteVoucher(BankVoucherDTL.FK_BouncedVoucherHDRID, ref db);
                    }
                    db.BankVoucherDTLs.DeleteObject(BankVoucherDTL);
                }
            }
            foreach (BankVoucherAllocationDTL bankAlloc in entBankVoucherAllocationDTLs)
            {
                db.BankVoucherAllocationDTLs.DeleteObject(bankAlloc);
            }
            foreach (BankVoucherAnalysisDTL bankAnalysis in entBankVoucherAnalysisDTLs)
            {
                db.BankVoucherAnalysisDTLs.DeleteObject(bankAnalysis);
            }
            if (entBankVoucherHDR.FK_VoucherHdrID != null)
            {
                aniHelper.DeleteVoucher(entBankVoucherHDR.FK_VoucherHdrID, ref db);
            }
            db.BankVoucherHDRs.DeleteObject(entBankVoucherHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entBankVoucherHDR.Cancelled = true;
            entBankVoucherHDR.RecordStatus = false;
            foreach (BankVoucherDTL BankVoucherDTL in entBankVoucherDTLs)
            {
                if (BankVoucherDTL.FK_VoucherHDRID != null)
                {
                    aniHelper.DeleteVoucher(BankVoucherDTL.FK_VoucherHDRID, ref db);
                }
                if (BankVoucherDTL.FK_BouncedVoucherHDRID != null)
                {
                    aniHelper.DeleteVoucher(BankVoucherDTL.FK_BouncedVoucherHDRID, ref db);
                }
            }
            aniHelper.DeleteVoucher(entBankVoucherHDR.FK_VoucherHdrID, ref db);
            db.ObjectStateManager.ChangeObjectState(entBankVoucherHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void GenerateAllocations(BankVoucherDTL bankVoucherDTL)
        {
            DataTable dtAllocations;
            SqlParameter paramBankVoucherDTLid = new SqlParameter("BankOrCashDTLID", bankVoucherDTL.id);
            SqlParameter paramAccountID = new SqlParameter("FK_AccountID", bankVoucherDTL.FK_AccountID);
            SqlParameter paramType = new SqlParameter("Type", 2);
            SqlParameter paramBranch = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            SqlParameter paramExRate = new SqlParameter("ExRate", txtExRate.Value2);
            SqlParameter paramAsOnDate = new SqlParameter("AsOnDate", (chkAdvance.Checked ? DateTime.Now : dtVoucherDate.Value).ToEnd());
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(paramBankVoucherDTLid);
            sqlParameters.Add(paramAccountID);
            sqlParameters.Add(paramType);
            sqlParameters.Add(paramBranch);
            sqlParameters.Add(paramExRate);
            sqlParameters.Add(paramAsOnDate);
            dtAllocations = new DataTable();
            dtAllocations = sqlHelper.ExecuteProcedure("Sp_GetAllPendingBillsForPayment", sqlParameters).Tables[0];
            bool blnNewRow = false;
            int iSlNo = 0;
            if (NewRecord)
            {
                DateTime dtDate = dtVoucherDate.Value.ToEnd();
                entBankVoucherAllocationDTLs.RemoveAll(x => x.VoucherDate > dtDate);
            }
            foreach (DataRow drow in dtAllocations.Rows)
            {
                int iTransactionID = drow["FK_TransactionID"].ToString().ToInt32();
                int iTransactionType = (int)aniHelper.GetTransactionTypeFromChar(drow["TransactionChar"].ToString().Trim());
                BankVoucherAllocationDTL allocDtl = entBankVoucherAllocationDTLs
                    .Where(x => x.FK_TransactionID == iTransactionID && x.FK_BankVoucherDTLID == bankVoucherDTL.id
                        && x.FK_MVTransactionTypeID == iTransactionType)
                    .ToList().SingleOrDefault();
                if (allocDtl != null)
                {
                    blnNewRow = false;
                }
                else
                {
                    blnNewRow = true;
                    allocDtl = new BankVoucherAllocationDTL();
                }
                allocDtl.SlNo = ++iSlNo;
                allocDtl.FK_BankVoucherDTLID = bankVoucherDTL.id;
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
                    entBankVoucherAllocationDTLs.Add(allocDtl);
                }

            }
        }
        private void ShowAllocations()
        {
            BankVoucherDTL BankVoucherDTL = getCurrent();
            if (BankVoucherDTL == null) { return; }
            if (BankVoucherDTL.FK_AccountID == null) { return; }
            GenerateAllocations(BankVoucherDTL);
            if (!entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == BankVoucherDTL.id).Any())
            {
                atMessageBox.Show(MessageKeys.MsgThereisNoPendingBills);
                return;
            }
            entBankVoucherAllocationDTLs = entBankVoucherAllocationDTLs.OrderBy(x => x.SlNo).ToList();
            entBankVoucherAllocationDTLs.Where(x => x.FK_AccountID == null).ToList().ForEach(x =>
            {
                x.FK_AccountID = BankVoucherDTL.FK_AccountID;
                x.AccountName = aniHelper.getLedNameFromAccountID(BankVoucherDTL.FK_AccountID.ToInt32());
            });
            BankAllocationDTLView frm = new BankAllocationDTLView(true,ref entBankVoucherAllocationDTLs, BankVoucherDTL, NumberFormat, false);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                {
                    BankVoucherDTL.InclusiveAmount = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == BankVoucherDTL.id).Sum(x => x.Payment);
                }
                decimal dcmPayment = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == BankVoucherDTL.id).Sum(x => x.Payment).ToDecimal();
                decimal dcmDiscount = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == BankVoucherDTL.id).Sum(x => x.Discount).ToDecimal();
                BankVoucherDTL.Amount = dcmPayment + dcmDiscount;
                BankVoucherDTL.Discount = dcmDiscount;

            }
            CalcRowAmount();
            CalcGrandAmount();
        }
        private void ShowAllocationsGroupWise()
        {          
            if (cmbAccountGroup.SelectedValue.ToInt32() == 0) { return; }
            int iNewDtlId = Int32.MinValue;
            foreach (AccountLedger item in aniHelper.GetAccountLedgers(cmbAccountGroup.SelectedValue.ToInt32()).OrderBy(x=> x.LedgerName))
            {
                BankVoucherDTL bankVoucherDTL = entBankVoucherDTLs.FirstOrDefault(x => x.FK_AccountID == item.id);
                if(bankVoucherDTL == null)
                {
                    bankVoucherDTL = new BankVoucherDTL()
                    {
                        id = iNewDtlId++,
                        FK_AccountID = item.id,                        
                    };
                }
                GenerateAllocations(bankVoucherDTL);
                entBankVoucherAllocationDTLs.Where(x => x.FK_AccountID == null).ToList().ForEach(x =>
                {
                    x.FK_AccountID = item.id;
                    x.AccountName = item.LedgerName;
                });
            }
            
            if (!entBankVoucherAllocationDTLs.Any())
            {
                atMessageBox.Show(MessageKeys.MsgThereisNoPendingBills);
                return;
            }
            entBankVoucherAllocationDTLs = entBankVoucherAllocationDTLs.OrderBy(x=> x.AccountName).ThenBy(x => x.SlNo).ToList();
            BankAllocationDTLView frm = new BankAllocationDTLView(true, ref entBankVoucherAllocationDTLs, null, NumberFormat,true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                foreach (BankVoucherAllocationDTL alldtl in entBankVoucherAllocationDTLs.Where(x => (x.Payment ?? 0) + (x.Discount ?? 0) == 0).ToList())
                {
                    entBankVoucherAllocationDTLs.Remove(alldtl);
                }
                var dtls = from ad in entBankVoucherAllocationDTLs
                           group ad by ad.FK_AccountID into grp
                           select grp;
                foreach (var item in dtls)
                {
                    bool blnNewDtl = false;
                    BankVoucherDTL bankVoucherDTL = entBankVoucherDTLs.Where(x => x.FK_AccountID == item.Key).FirstOrDefault();
                    if(bankVoucherDTL == null)
                    {
                        blnNewDtl = true;
                        int iDtlId = item.Select(x => x.FK_BankVoucherDTLID).FirstOrDefault().ToInt32(); //DtlId is same for an account
                        bankVoucherDTL = new BankVoucherDTL()
                        {
                            id = iDtlId,
                            FK_AccountID = item.Key                            
                        };

                        bankVoucherDTL.OldBalance = aniHelper.getAccountBalance(bankVoucherDTL.FK_AccountID.toInt32(), dtVoucherDate.Value, bankVoucherDTL.FK_VoucherHDRID ?? 0);
                        initRowDTL(bankVoucherDTL);
                        if (bankVoucherDTL.InstrumentDate == null)
                        {
                            bankVoucherDTL.InstrumentDate = DateTime.Now.Date;
                        }
                        if (bankVoucherDTL.SubmittedDate == null)
                        {
                            bankVoucherDTL.SubmittedDate = DateTime.Now.Date;
                        }
                    }
                    if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                    {
                        bankVoucherDTL.InclusiveAmount = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id).Sum(x => x.Payment);
                    }
                    decimal dcmPayment = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id).Sum(x => x.Payment).ToDecimal();
                    decimal dcmDiscount = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id).Sum(x => x.Discount).ToDecimal();
                    bankVoucherDTL.Amount = dcmPayment + dcmDiscount;
                    bankVoucherDTL.Discount = dcmDiscount;
                    if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                    {
                        CalculateInclusiveAmount(bankVoucherDTL);
                    }
                    TaxCalculations(bankVoucherDTL);
                    if (blnNewDtl)
                        entBankVoucherDTLs.Add(bankVoucherDTL);
                    
                }
            }
            BindGrid();
            CalcGrandAmount();
            LoadFullSerialNo();
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entBankVoucherAnalysisDTLs.Count == 0)
            {
                entBankVoucherAnalysisDTLs.Add(new BankVoucherAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (BankVoucherAnalysisDTL dtl in entBankVoucherAnalysisDTLs)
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
            cmbBankAccount.Focus();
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
            tooltip.SetToolTip(btnNewCashier, MessageKeys.MsgNewCashier + " [F7]");
            tooltip.SetToolTip(btnAnalysis, MessageKeys.MsgAnalysis + " [F5]");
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
            if (entBankVoucherDTLs.Where(x => x.FK_AccountID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
            if (cmbBankAccount.SelectedValue == null) { errProvider.SetError(cmbBankAccount, MessageKeys.MsgCashAccountShouldBeSelected); return false; }
            if (cmbCashier.SelectedValue == null) { errProvider.SetError(cmbCashier, MessageKeys.MsgCashierMustBeSelected); return false; }
            if (cmbPaymentType.SelectedValue == null) { errProvider.SetError(cmbPaymentType, MessageKeys.MsgReceiptTypeMustBeSelected); return false; }
            if (GlobalFunctions.blnMultiCurrency)
            {
                if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
            }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                BankVoucherDTL BankVoucherDTL = (BankVoucherDTL)drow.DataBoundItem;
                if (BankVoucherDTL != null && BankVoucherDTL.FK_AccountID != null)
                {
                    if (BankVoucherDTL.Amount == 0)
                    {
                        drow.ErrorText = MessageKeys.MsgAmountMustBeGreaterThanZero;
                        dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
                        return false;
                    }
                    if (BankVoucherDTL.Amount == null)
                    {
                        drow.ErrorText = MessageKeys.MsgAmountMustBeEntered;
                        dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == null)
                    {
                        drow.ErrorText = MessageKeys.MsgInstrumentType + " " + MessageKeys.MsgMustBeEntered;
                        dgDetails.CurrentCell = drow.Cells[col_InstrumentType.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.Cheque && BankVoucherDTL.InstrumentNo == null)
                    {
                        drow.ErrorText = MessageKeys.MsgInstrumentNumber + MessageKeys.MsgMustBeEntered;
                        dgDetails.CurrentCell = drow.Cells[col_InstrumentNo.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.Cheque && BankVoucherDTL.InstrumentStatus == null)
                    {
                        drow.ErrorText = MessageKeys.MsgInstrumentStatus + MessageKeys.MsgMustbeSelected;
                        dgDetails.CurrentCell = drow.Cells[colInstStatus.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.DD && BankVoucherDTL.InstrumentNo == null)
                    {
                        drow.ErrorText = MessageKeys.MsgInstrumentNumber + MessageKeys.MsgMustBeEntered;
                        dgDetails.CurrentCell = drow.Cells[col_InstrumentNo.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.DD && BankVoucherDTL.InstrumentStatus == null)
                    {
                        drow.ErrorText = MessageKeys.MsgInstrumentStatus + MessageKeys.MsgMustbeSelected;
                        dgDetails.CurrentCell = drow.Cells[colInstStatus.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.CreditCard && BankVoucherDTL.InstrumentNo == null)
                    {
                        drow.ErrorText = MessageKeys.MsgInstrumentNumber + MessageKeys.MsgMustBeEntered;
                        dgDetails.CurrentCell = drow.Cells[col_InstrumentNo.Name];
                        return false;
                    }
                    if (BankVoucherDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.CreditCard && BankVoucherDTL.FK_MVCardType == null)
                    {
                        drow.ErrorText = MessageKeys.MsgCardTypeMustBeSelected;
                        dgDetails.CurrentCell = drow.Cells[col_CardType.Name];
                        return false;
                    }
                    //if (entBankVoucherDTLs.Where(x => x.FK_AccountID == BankVoucherDTL.FK_AccountID).ToList().Count > 1)
                    //{
                    //    drow.ErrorText = "Duplicate Account Not Permitted!";
                    //    dgDetails.CurrentCell = drow.Cells[col_Account.Name];
                    //    return false;
                    //}
                    if (!GlobalFunctions.blnGroupWiseAllocationInReceiptAndPayment &&
                        BankVoucherDTL.InstrumentNo != null && entBankVoucherDTLs.Count(x => x.InstrumentNo == BankVoucherDTL.InstrumentNo && x.FK_MVInstrumentType == BankVoucherDTL.FK_MVInstrumentType) > 1)
                    {
                        drow.ErrorText = "Duplicate Instrument No Not Permitted!";
                        dgDetails.CurrentCell = drow.Cells[col_Account.Name];
                        return false;
                    }
                    int iBankVoucherHdrID = entBankVoucherHDR.id;
                    int iBankAccountID = cmbBankAccount.SelectedValue.ToString().ToInt32();
                    if (!GlobalFunctions.blnGroupWiseAllocationInReceiptAndPayment && 
                        BankVoucherDTL.InstrumentNo != null && db.BankVoucherDTLs.Count(x => x.InstrumentNo == BankVoucherDTL.InstrumentNo && x.FK_MVInstrumentType == BankVoucherDTL.FK_MVInstrumentType && x.FK_BankVoucherHDRID != iBankVoucherHdrID
                       && x.TB_ANI_BankVoucherHDR.FK_BankAccountID == iBankAccountID
                    ) > 0)
                    {
                        var x = (from hdr in db.BankVoucherHDRs
                                 join dtl in db.BankVoucherDTLs
                                 on hdr.id equals dtl.FK_BankVoucherHDRID
                                 where dtl.InstrumentNo == BankVoucherDTL.InstrumentNo
                                 select new { VoucherNo = hdr.VoucherNo, InstrumentNo = dtl.InstrumentNo }).FirstOrDefault();

                        drow.ErrorText = "Instrument No " + x.InstrumentNo + " Already Exist in Another Voucher:" + x.VoucherNo;
                        dgDetails.CurrentCell = drow.Cells[col_Account.Name];
                        return false;
                    }

                }
            }
            return true;
        }
        private bool CashReceiptView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entBankVoucherHDR.Sanctioned = true;
                    PostVoucher();

                }
                else
                {
                    entBankVoucherHDR.Sanctioned = false;
                }
                #endregion
                #region Saving BankVoucherHDR
                entBankVoucherHDR.LocationID = GlobalFunctions.LoginLocationID;
                entBankVoucherHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entBankVoucherHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entBankVoucherHDR.VoucherNo = txtVoucherNo.Text;
                entBankVoucherHDR.VoucherDate = dtVoucherDate.Value;
                entBankVoucherHDR.RecordStatus = false;
                entBankVoucherHDR.FK_MVReceiptType = cmbPaymentType.SelectedValue.ToString().ToInt32();
                entBankVoucherHDR.FK_BankAccountID = (Int32)cmbBankAccount.SelectedValue;
                entBankVoucherHDR.FK_AccountGroupID = cmbAccountGroup.SelectedValue.ToInt32() == 0
                    ? null
                    : (int?)cmbAccountGroup.SelectedValue;
                if (cmbCurrency.SelectedValue != null)
                {
                    entBankVoucherHDR.FK_CurrencyHDRID = (Int32)cmbCurrency.SelectedValue;
                    entBankVoucherHDR.ExRate = txtExRate.Value2;
                }
                entBankVoucherHDR.FK_CashierID = cmbCashier.SelectedValue.ToString().ToInt32();
                entBankVoucherHDR.Comments = txtComments.Text;
                entBankVoucherHDR.GrandTotal = lblGrandTotal.Value;
                entBankVoucherHDR.FK_MVMode = (int)ENMVMTVoucherMode.Payment;
                entBankVoucherHDR.IsAdvance = chkAdvance.Checked;
                if (NewRecord)
                {
                    db.BankVoucherHDRs.AddObject(entBankVoucherHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entBankVoucherHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted BankVoucherDTLs Items
                var a1 = entOldBankVoucherDTLs.Select(x => new { id = x.id });
                var a2 = entBankVoucherDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    BankVoucherDTL delItem = entOldBankVoucherDTLs.Where(x => x.id == deletedItem.id).First();
                    db.BankVoucherDTLs.DeleteObject(delItem);
                    entBankVoucherDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Deleted BankVoucherAllocationDTLs Items
                var cAl1 = entOldBankVoucherAllocationDTLs.Select(x => new { id = x.id });
                var cAl2 = entBankVoucherAllocationDTLs.Select(y => new { id = y.id });
                var deletedAllocation = cAl1.Except(cAl2);
                foreach (var deletedItem in deletedAllocation)
                {
                    BankVoucherAllocationDTL delItem = entOldBankVoucherAllocationDTLs.Where(x => x.id == deletedItem.id).First();
                    db.BankVoucherAllocationDTLs.DeleteObject(delItem);
                    entBankVoucherAllocationDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldBankVoucherAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entBankVoucherAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    BankVoucherAnalysisDTL andelItem = entOldBankVoucherAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.BankVoucherAnalysisDTLs.DeleteObject(andelItem);
                    entBankVoucherAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating BankVoucherDTLs
                foreach (BankVoucherDTL bankVoucherDTL in bindBankVoucherDTL.List)
                {
                    if (bankVoucherDTL.FK_AccountID != null)
                    {
                        bankVoucherDTL.FK_BankVoucherHDRID = entBankVoucherHDR.id;
                        bankVoucherDTL.ContextID = iContextID;
                        bankVoucherDTL.LocationID = GlobalFunctions.LoginLocationID;
                        bankVoucherDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.BankVoucherDTLs.Where(x => x.id == bankVoucherDTL.id).ToList().Count == 0)
                        {
                            db.BankVoucherDTLs.AddObject(bankVoucherDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(bankVoucherDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Adding or Updating BankVoucherAllocationDTLs
                foreach (BankVoucherAllocationDTL bankVoucherAllocationDTL in entBankVoucherAllocationDTLs)
                {
                    if (bankVoucherAllocationDTL.VoucherNo != null)
                    {
                        bankVoucherAllocationDTL.ContextID = iContextID;
                        bankVoucherAllocationDTL.LocationID = GlobalFunctions.LoginLocationID;
                        bankVoucherAllocationDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.BankVoucherAllocationDTLs.Where(x => x.id == bankVoucherAllocationDTL.id).ToList().Count == 0)
                        {
                            db.BankVoucherAllocationDTLs.AddObject(bankVoucherAllocationDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(bankVoucherAllocationDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (BankVoucherAnalysisDTL anlysisdtl in entBankVoucherAnalysisDTLs)
                {
                    anlysisdtl.FK_BankVoucherHDRID = entBankVoucherHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.BankVoucherAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.BankVoucherAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.BankPayment, entBankVoucherHDR.id);
                }
                #endregion
                db.SaveChanges();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataSync) { GlobalFunctions.AddToDataSync(entBankVoucherHDR.id, "BP"); }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_BankVoucherNo"))
                    {
                        atMessageBox.Show(MessageKeys.MsgVoucherNumberAlreadyExistsInBankPayment);
                        txtVoucherNo.Focus();
                        return false;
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
        private void CashReceiptView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.BankPayment;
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
        private void BankPaymentView_atAfterDelete(object source)
        {
            NewClick();
        }
        private bool BankPaymentView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entBankVoucherHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (entBankVoucherDTLs.Where(x => x.InstrumentStatus == (int)ENMVInstrumentStatus.Bounced).Any())
            {
                atMessageBox.Show("Bank Payment contains bounced cheques you can't edit!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.BankPayment, dtVoucherDate.Value, entBankVoucherHDR.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                return false;
            }
            return true;
        }
        private bool BankPaymentView_atPrint(object source)
        {
            if (cmbPaymentType.SelectedValue == null)
            {
                errProvider.SetError(cmbPaymentType, MessageKeys.MsgReceiptTypeMustBeSelected);
                return false;
            }
            if (entBankVoucherHDR.id == 0)
            {
                atMessageBox.Show("Save Voucher Before Print!");
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Bank Payment", entBankVoucherHDR.id, cmbPaymentType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;
        }
        private void BankPaymentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }

        private bool BankPaymentView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingBankPayment)
            {
                PrintClick();
            }
            this.CashReceiptView_atNewClick(this);
            return true;
        }
        #endregion

        #region GridMethods
        private BankVoucherDTL getCurrent()
        {
            try
            {
                if (dgDetails.CurrentRow != null)
                {
                    BankVoucherDTL BankVoucherDTL = (BankVoucherDTL)dgDetails.CurrentRow.DataBoundItem;
                    return BankVoucherDTL;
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
            if (!bindBankVoucherDTL.AllowNew) { return; } 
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
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            BankVoucherDTL bankVoucherDTL = getCurrent();
            if (bankVoucherDTL == null) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Account.Name)
            {
                bankVoucherDTL.OldBalance = aniHelper.getAccountBalance(bankVoucherDTL.FK_AccountID.toInt32(), dtVoucherDate.Value, bankVoucherDTL.FK_VoucherHDRID ?? 0);
                entBankVoucherAllocationDTLs.RemoveAll(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id);
                bankVoucherDTL.Discount = 0; bankVoucherDTL.Amount = 0;
                initRowDTL(bankVoucherDTL);
                if (bankVoucherDTL.InstrumentDate == null)
                {
                    bankVoucherDTL.InstrumentDate = DateTime.Now.Date;
                }
                if (bankVoucherDTL.SubmittedDate == null)
                {
                    bankVoucherDTL.SubmittedDate = DateTime.Now.Date;
                }
                CalcRowAmount();
                CalcGrandAmount();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_InstrumentType.Name)
            {
                SetDefaultInstrumentStatus();
            }
            if (bankVoucherDTL.id == 0)
            {
                bankVoucherDTL.id = entBankVoucherDTLs.Count + 99999999;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_InclusiveAmount.Name)
            {
                bankVoucherDTL.Amount = bankVoucherDTL.InclusiveAmount;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                bankVoucherDTL.InclusiveAmount = bankVoucherDTL.Amount;
            }
            CalcRowAmount();
            CalcGrandAmount();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                bankVoucherDTL.InclusiveAmount = bankVoucherDTL.NetAmount - bankVoucherDTL.Discount;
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
            BankVoucherDTL bankVoucherDTL = getCurrent();
            if (bankVoucherDTL != null)
            {
                if (bankVoucherDTL.InstrumentStatus == (int)ENMVInstrumentStatus.Bounced)
                {
                    e.Cancel = true;
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
                {
                    decimal dcAmount = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id).Sum(x => x.Payment).ToDecimal();
                    if (dcAmount != 0)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Discount.Name)
                {
                    decimal dcDiscount = entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id).Sum(x => x.Discount).ToDecimal();
                    if (dcDiscount != 0)
                    {
                        e.Cancel = true;
                    }
                }

            }
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (onLoad)
            {
                return;
            }
            else
            {
                if (dgDetails.CurrentRow.DataBoundItem != null)
                {
                    dgDetails.CurrentRow.ErrorText = string.Empty;
                    BankVoucherDTL bvDtls = new BankVoucherDTL();
                    if (dgDetails.CurrentCell.OwningColumn.Name == col_InstrumentType.Name)
                    {
                        if (e.FormattedValue.ToString() == string.Empty)
                        {
                            dgDetails.CurrentRow.ErrorText = MessageKeys.MsgInstrumentType + " " + MessageKeys.MsgMustBeEntered;
                            e.Cancel = true;
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (dgDetails.CurrentCell.OwningColumn.Name == colSubmittedDate.Name)
                    {
                        if (e.FormattedValue != null)
                        {
                            DateTime submitDate = Convert.ToDateTime(e.FormattedValue);
                            if (submitDate < GlobalFunctions.financialPeriod.FromDate.Value.Date)
                            {
                                dgDetails.CurrentRow.ErrorText = "Invalid submit date";
                                e.Cancel = true;
                            }
                            else if (submitDate > GlobalFunctions.financialPeriod.ToDate.Value.ToEnd())
                            {
                                dgDetails.CurrentRow.ErrorText = "Invalid submit date";
                                e.Cancel = true;
                            }
                        }
                        
                    }
                }
            }
        }
        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //if (onLoad) { return; }
            //if (e.RowIndex == -1) { return; }
            //dgDetails.EndEdit();
            //BankVoucherDTL bankVoucherDTL = getCurrent();
            //if (bankVoucherDTL == null) { return; }
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Account.Name)
            //{
            //    bankVoucherDTL.OldBalance = aniHelper.getAccountBalance(bankVoucherDTL.FK_AccountID.toInt32());
            //    entBankVoucherAllocationDTLs.RemoveAll(x => x.FK_BankVoucherDTLID == bankVoucherDTL.id);
            //    bankVoucherDTL.Discount = 0; bankVoucherDTL.Amount = 0;
            //    initRowDTL(bankVoucherDTL);
            //    if (bankVoucherDTL.InstrumentDate == null)
            //    {
            //        bankVoucherDTL.InstrumentDate = DateTime.Now.Date;
            //    }
            //    if (bankVoucherDTL.SubmittedDate == null)
            //    {
            //        bankVoucherDTL.SubmittedDate = DateTime.Now.Date;
            //    }
            //    CalcRowAmount();
            //    CalcGrandAmount();
            //}
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_InstrumentType.Name)
            //{
            //    SetDefaultInstrumentStatus();
            //}
            //if (bankVoucherDTL.id == 0)
            //{
            //    bankVoucherDTL.id = entBankVoucherDTLs.Count + 99999999;
            //}
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_InclusiveAmount.Name)
            //{
            //    bankVoucherDTL.Amount = bankVoucherDTL.InclusiveAmount;
            //}
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            //{
            //    bankVoucherDTL.InclusiveAmount = bankVoucherDTL.Amount;
            //}
            //CalcRowAmount();
            //CalcGrandAmount();
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            //{
            //    bankVoucherDTL.InclusiveAmount = bankVoucherDTL.NetAmount - bankVoucherDTL.Discount;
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

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (NewRecord)
                UpdateAccountBalanceColumn();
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
                frmBankAnalysis frm = new frmBankAnalysis(entBankVoucherAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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

            foreach (BankVoucherDTL bankVoucherDTL in entBankVoucherDTLs)
            {
                if (GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
                {
                    CalculateInclusiveAmount(bankVoucherDTL);
                }
                TaxCalculations(bankVoucherDTL);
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
            int iTax1AccountID = aniHelper.getAccountIDofTax1Payment(entSlabAccountSettings);
            int iTax2AccountID = aniHelper.getAccountIDofTax2Payment(entSlabAccountSettings);
            int iTax3AccountID = aniHelper.getAccountIDofTax3Payment(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATPayment(entSlabAccountSettings);
            int iCGSTAccountID = aniHelper.getAccountIDofCGSTPayment(entSlabAccountSettings);
            int iSGSTAccountID = aniHelper.getAccountIDofSGSTPayment(entSlabAccountSettings);
            int iIGSTAccountID = aniHelper.getAccountIDofIGSTPayment(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountPayment(entSlabAccountSettings);
            int iBankAccountID = cmbBankAccount.SelectedValue.ToString2().ToInt32();
            decimal dcmGrandTotal = lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            #region Removing Deleted Vouchers
            var a1 = entOldBankVoucherDTLs.Select(x => new { id = x.id });
            var a2 = entBankVoucherDTLs.Select(y => new { id = y.id });
            var deletedItems = a1.Except(a2);
            foreach (var deletedItem in deletedItems)
            {
                BankVoucherDTL delItem = entOldBankVoucherDTLs.Where(x => x.id == deletedItem.id).First();
                if (delItem.FK_VoucherHDRID != null)
                {
                    aniHelper.DeleteVoucher(delItem.FK_VoucherHDRID, ref db);
                }
                if (delItem.FK_BouncedVoucherHDRID != null)
                {
                    aniHelper.DeleteVoucher(delItem.FK_BouncedVoucherHDRID, ref db);
                }
            }
            #endregion
            List<int> postStatus = new List<int>();
            postStatus.Add((int)ENMVInstrumentStatus.Submitted);
            postStatus.Add((int)ENMVInstrumentStatus.Cleared);
            foreach (BankVoucherDTL dtl in entBankVoucherDTLs.Where(x => x.InstrumentStatus == (int)ENMVInstrumentStatus.None && x.FK_MVInstrumentType == (int)ENMVInstrumentType.Cheque))
            {
                aniHelper.DeleteVoucher(dtl.FK_VoucherHDRID, ref db);
            }

            int i = -1;
            foreach (BankVoucherDTL dtl in entBankVoucherDTLs.Where(x => postStatus.Contains(x.InstrumentStatus.toInt32()) || x.FK_MVInstrumentType != (int)ENMVInstrumentType.Cheque))
            {
                if (dtl.FK_AccountID != null)
                {
                    List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                    if (dtl.FK_VoucherHDRID == null || dtl.FK_VoucherHDRID == 0)
                    {
                        blnNewRecord = true;
                        entVoucherHdr = new VoucherHDR();
                        entVoucherHdr.id = i;
                    }
                    else
                    {
                        blnNewRecord = false;
                        entVoucherHdr = db.VoucherHDRs.Where(x => x.id == dtl.FK_VoucherHDRID).SingleOrDefault();
                    }
                    //Voucher Hdr Entry
                    DateTime dtVdate;
                    if (dtl.FK_MVInstrumentType == (int)ENMVInstrumentType.Cheque || dtl.FK_MVInstrumentType == (int)ENMVInstrumentType.DD)
                    {
                        dtVdate = dtl.SubmittedDate == null ? dtVoucherDate.Value : dtl.SubmittedDate.ToDateTime();
                    }
                    else
                    {
                        dtVdate = dtVoucherDate.Value;
                    }
                    aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVdate
                        , cmbCurrency.SelectedValue.ToString().ToInt32(), dtl.NetAmount.ToDecimal(), txtVoucherNo.Text, "BP");
                    string sNarration = entAccounts.Where(x => x.id == dtl.FK_AccountID).SingleOrDefault().LedgerName;
                    // Credit Amount from Bank Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iBankAccountID, sNarration, dcExRate, (dtl.NetAmount.ToDecimal() * dcExRate) * (-1), dtl.NetAmount.ToDecimal() * (-1), txtComments.Text, dtl.Remarks,dtl.Narration);
                    
                    //Debit Gross Amount to Grid Account (Party Account)
                    aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, dtl.FK_AccountID.toInt32(), cmbBankAccount.Text, dcExRate, ((dtl.Amount.ToDecimal() - dtl.Discount.ToDecimal()) * dcExRate), (dtl.Amount.ToDecimal() - dtl.Discount.ToDecimal()), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit Discount to Grid Account (Party Account)
                    if (dtl.Discount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID.toInt32(), aniHelper.getLedNameFromAccountID(iDiscountAccountID), dcExRate, (dtl.Discount.ToDecimal() * dcExRate), dtl.Discount.ToDecimal() , txtComments.Text, dtl.Remarks,dtl.Narration);

                    //Debit Tax1 Posting
                    if (dtl.TAX1Amount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iTax1AccountID, cmbBankAccount.Text, dcExRate, (dtl.TAX1Amount.ToDecimal() * dcExRate), dtl.TAX1Amount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    // Tax2 Posting
                    if (dtl.TAX2Amount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iTax2AccountID, cmbBankAccount.Text, dcExRate, (dtl.TAX2Amount.ToDecimal() * dcExRate), dtl.TAX2Amount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    // Tax3 Posting
                    if (dtl.TAX3Amount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iTax3AccountID, cmbBankAccount.Text, dcExRate, (dtl.TAX3Amount.ToDecimal() * dcExRate), dtl.TAX3Amount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    if (dtl.Discount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iDiscountAccountID, cmbBankAccount.Text, dcExRate, (dtl.Discount.ToDecimal() * dcExRate) * (-1), dtl.Discount.ToDecimal() * (-1), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit Vat
                    if (dtl.VATAmount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iVatAccountID, cmbBankAccount.Text, dcExRate, (dtl.VATAmount.ToDecimal() * dcExRate), dtl.VATAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit CGST
                    if (dtl.CGSTAmount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iCGSTAccountID, cmbBankAccount.Text, dcExRate, (dtl.CGSTAmount.ToDecimal() * dcExRate), dtl.CGSTAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit SGST
                    if (dtl.SGSTAmount != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iSGSTAccountID, cmbBankAccount.Text, dcExRate, (dtl.SGSTAmount.ToDecimal() * dcExRate), dtl.SGSTAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);
                    //Debit IGST
                    if (dtl.IGSTAmount.Value != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iIGSTAccountID, cmbBankAccount.Text, dcExRate, (dtl.IGSTAmount.ToDecimal() * dcExRate), dtl.IGSTAmount.ToDecimal(), txtComments.Text, dtl.Remarks,dtl.Narration);


                    List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
                    entAnalysisDTL = entBankVoucherAnalysisDTLs.Select(x => new AnalysisDTL
                    {
                        AnalysisType = x.FK_MTAnalysisType,
                        AnalysisValue = x.FK_MVAnalysisValue,
                        Percentage = x.Percentage,
                        Value = (dtl.NetAmount * x.Percentage / 100)

                    }).ToList();
                    aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
                    dtl.FK_VoucherHDRID = entVoucherHdr.id;
                    i--;
                }
            }
            if (entBankVoucherHDR.FK_VoucherHdrID != null)
            {
                aniHelper.DeleteVoucher(entBankVoucherHDR.FK_VoucherHdrID, ref db);
            }


        }

        #endregion

        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            AdvancedSearchView frm = new AdvancedSearchView((int)ENMVMTVoucherMode.Payment, NumberFormat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.SelectedID != 0)
                {
                    ReLoadData(frm.SelectedID);
                }
            }
        }

        #region Pending Works
        // Voucher Posting -Completed,Rounding Issue
        //Forex Posting -Need to Done
        // Grid Navigation --
        // Inclusive Rate --Done
        #endregion
    }
}
