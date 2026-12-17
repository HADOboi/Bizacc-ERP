using atACC.ANI.Transactions.POS.SubForms;
using atACC.ANI.Transactions.SubForms;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using LocalORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace atACC.ANI.Transactions
{
    public partial class POSView : FormBase, IPOSView
    {
        // new change
        #region Private Variable
        byte[] bytesToSend = new byte[1] { 0x0C }; // send hex code 0C to clear screen
        LoyaltyTransaction entLoyaltyTransaction;
        //  int iCurrentGroupID;
        //   int iProductsPerPage;
        string chCurrentMobileNoKey;
        //  int iNoofPages;
        bool NewRecord = false;
        int iDefaultBankAccount;
        int iDefaultBankAccountOnline;
        int iDefaultMultirate;
        string sResubmitVoucherNo;
        SqlHelper sqlHelper;
        atACCContextEntities db;
        //    List<ProductGroup> entProductGroups;
        //    List<Product> entproducts;
        int iContextID, iDefaultSalesAccount, iCurrencyID, iDefaultCash, iDefaultDepo, iDefaultSalesMan, iDefaultSalesType;
        decimal dcmExRate = 1;
        ANIHelper aniHelper;
        string NumberFormat, sQtyFormat;
        POSHDR entPOSHdr;
        List<POSDTL> entOldPOSDTL;
        bool blnSanctioningRequired = false;
        List<AccountLedger> entCustomers;
        List<Branch> entDepoBranches;
        List<CurrencyClass> entCurrencys;
        List<Employee> entSalesMans;
        List<PromotionHDR> entPromotions;
        List<MasterValue> entSalesTypes;
        List<MasterValue> entTables;
        List<POSPayment> entPOSPayments;
        List<POSPayment> entOldPOSPayments;
        ENMVMTTransactionType transType;
        List<MenuAccessRights> m_MenuAccessRights;
        List<POSAnalysisDTL> entPOSAnalysisDTLs;
        List<POSAnalysisDTL> entOldPOSAnalysisDTLs;
        decimal TotalSalesmanCommissionValue = 0;
        decimal CardCommissionValue = 0;
        int iTmr = 0;
        int iTmrHold = 0;
        PoleDisplay entPoleDisplay;
        VoucherHDR entVoucherHdr;
        VoucherHDR entVoucherHdrPayment;
        VoucherHDR entVoucherHdrCardCommission;
        Bank entDefaultBank;
        Bank entDefaultBankOnline;
        List<UpDownData> _Vouchers;
        
        private bool blnPartyUnderCashInHand = false;
        WeighScale _weighScale;
        DataGridViewTextBoxEditingControl textbox;
        decimal previousExRate;
        decimal dcmActualTendered;
        decimal dcmCurrentQty;
        int iBillMultirate;
        int iOldBillMultirate;
        int SelectedBatchID;
        List<ProductBatch> entProductBatches;
        string Column;
        VoucherHDR entVoucherHdrSalesmanCommission;


        List<Product> entFavourites;
        Point DiscountVocherPanelMouseDownLocation;
        DiscountVoucherTransaction entDiscountVoucherTransaction;
        BundlingClass bundlingClass;
        Product productForRateFromBarcode;
        bool blnEnableSaving = false;
        bool blnEditAccess = true;
        bool blnSaveAccess = true;
        bool blnDeleteAccess = true;
        bool blnPromotion = false;
        int iSalesAccountID, iTax1AccountID, iTax2AccountID, iTax3AccountID, iAddnlTaxAccountID;
        int iVatAccountID, iCGSTAccountID, iSGSTAccountID, iIGSTAccountID, iDiscountAccountID, iExiseDutyAccountID;
        int iRoundoffSalesID;
        int iRetryCount = 0;
        int iLastRow = -1;

        #endregion
        #region Constructor
        public POSView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            //  iProductsPerPage = 500;
            transType = ENMVMTTransactionType.POS;
            sqlHelper = new SqlHelper();
            LoadVouchers();
            GetSeqNo("");
            if (GlobalFunctions._oemData.POSLogo != null)
            {

                picLogo.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.POSLogo);
                picLogo.Visible = true;
            }
            //if (GlobalFunctions.blnInclusiveRateInSales)
            //{
            //    numkeypad.RateButton.Enabled = false;
            //    colRate.ReadOnly = true;
            //}
            RestoreColumnWidth();
            m_MenuAccessRights = GlobalFunctions2.entMenuAccessRights.Where(x => x.FK_MenuContextID == (int)EnContextID.ANI_POSView).ToList();
            if (m_MenuAccessRights != null && m_MenuAccessRights.Count > 0)
            {
                MenuAccessRights menuAccess = m_MenuAccessRights.First();

                btnSave.Visible = blnSaveAccess = menuAccess.EnableSave.toBool();
                btnCardPay.Visible = btnCashPay.Visible = btnSave.Visible;
                btnPrint.Visible = menuAccess.EnablePrint.toBool();
                blnEditAccess = menuAccess.EnableEdit.toBool();
                btnDelete.Visible = blnDeleteAccess = menuAccess.EnableDelete.toBool();
            }

            txtAddnlRoundoff.isReverseSign = GlobalFunctions2.blnAddnlRoundoffAsDiscount;
            blnPromotion = GlobalFunctions.blnEnablePromotion;
            btnToggleQty.Visible = GlobalFunctions.blnFreeIssues;
            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                btnDelete.Visible = btnReturnMode.Visible = false;
                ANICommon.ZConnString = sqlHelper.getConnectionString().Replace(" ", ",");
            }
        }
        #endregion
        #region Public Methods
        public void LoadVouchers()
        {
            try
            {

                string sTempVno = txtVoucherNo.Text;
                db = atContext.CreateContext();
                _Vouchers = db.POSHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Take(1000)
                    .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
                txtVoucherNo.DataSource = _Vouchers;
                if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                txtVoucherNo.Text = sTempVno;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void ReLoadData(string sVNo)
        {
            try
            {
                db = atContext.CreateContext();
                int _id = db.POSHDRs.Where(x => x.VoucherNo == sVNo
                    && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                    ).Select(x => x.id).FirstOrDefault();
                if (_id != 0)
                {
                    ReLoadData(_id);
                }
                else
                {
                    string sEnteredVNO = txtVoucherNo.Text;
                    ClearAll();

                    txtVoucherNo.Text = sEnteredVNO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ReLoadData(int iSelected)
        {
            ClearAll();
            NewRecord = false;
            db = atContext.CreateContext();
            entPOSHdr = db.POSHDRs.Where(x => x.id == iSelected).SingleOrDefault();
            if (entPOSHdr != null)
            {
                btnSave.Text = MessageKeys.MsgUpdate;
                btnSave.Visible = blnEditAccess || (entPOSHdr.HoldStatus ?? false);
                btnCardPay.Visible = btnCashPay.Visible = btnSave.Visible;
                txtVoucherNo.Text = entPOSHdr.VoucherNo;
                dtVoucherDate.Value = entPOSHdr.VoucherDate.Value;
                lblcurrentdatetime.Text = dtVoucherDate.Value.ToString();
                txtAddnlRoundoff.Value = entPOSHdr.AddnlRoundoff.ToDecimal();
                dcmActualTendered = entPOSHdr.CashPaid.ToDecimal();
                if (GlobalFunctions.blnEnableLoyaltyCard)
                {
                    entLoyaltyTransaction = db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                   && x.VType == "POS"
                   && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                   ).SingleOrDefault();
                }
                else
                {
                    entLoyaltyTransaction = null;
                }
                Branch brDepo = db.Branches.Where(x => x.id == entPOSHdr.FK_DepoBranchID).SingleOrDefault();
                if (brDepo != null)
                {
                    btnDepo.Tag = entPOSHdr.FK_DepoBranchID;
                    btnDepo.Text = brDepo.Name;
                    lbldepo.Text = btnDepo.Text;
                }
                SetCurrency(entPOSHdr.FK_CurrencyHdrID.toInt32());
                AccountLedger customerAc = db.AccountLedgers.Where(x => x.id == entPOSHdr.FK_CashAccountID).SingleOrDefault();
                if (customerAc != null)
                {
                    btnCustomer.Tag = entPOSHdr.FK_CashAccountID;
                    btnCustomer.Text = customerAc.LedgerName;
                }
                blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(entPOSHdr.FK_CashAccountID.ToInt32());
                ShowPartyBalance();
                MasterValue mvSalesType = db.MasterValues.Where(x => x.id == entPOSHdr.FK_SalesType).SingleOrDefault();
                if (mvSalesType != null)
                {
                    btnSalesType.Tag = entPOSHdr.FK_SalesType;
                    btnSalesType.Text = mvSalesType.Name;
                    lblsalestype.Text = btnSalesType.Text;
                }
                MasterValue mvTable = db.MasterValues.Where(x => x.id == entPOSHdr.FK_Table).SingleOrDefault();
                if (mvTable != null)
                {
                    btnTable.Tag = entPOSHdr.FK_Table;
                    btnTable.Text = mvTable.Name;
                    lblTable.Text = btnTable.Text;
                }

                if (!entPOSHdr.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else if (GlobalFunctions.blnEInvoicingPhase2 && !entPOSHdr.HoldStatus.toBool())
                {
                    EInvoiceHDR invoiceHDR = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == txtVoucherNo.Text);
                    if (invoiceHDR != null)
                    {
                        lblStatus.Text = GlobalFunctions.GetZStatus(invoiceHDR.ACstate ?? "NOT SUBMITTED");
                        if (lblStatus.Text.Length > 20)
                            lblStatus.Text = lblStatus.Text.Substring(0, 20);
                        if (invoiceHDR.FromVoucherNo != null)
                            lblStatus.Text += " < " + invoiceHDR.FromVoucherNo;
                        if (invoiceHDR.ToVoucherNo != null)
                            lblStatus.Text += " > " + invoiceHDR.ToVoucherNo;

                        btnSave.Enabled = false;
                    }
                    else
                    {
                        lblStatus.Text = "Not Saved";
                        btnSave.Enabled = true;
                    }
                    lblStatus.Visible = true;
                }
                else if (entPOSHdr.Cancelled.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblStatus.Visible = true;
                    btnSave.Enabled = false;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    btnSave.Enabled = true;
                }
                lblHoldStatus.Visible = entPOSHdr.HoldStatus.toBool();
                btnDelete.Visible = blnDeleteAccess && 
                    (!GlobalFunctions.blnEInvoicingPhase2 || lblHoldStatus.Visible);
                Employee empSalesMan = db.Employees.Where(x => x.id == entPOSHdr.FK_SalesmanID).SingleOrDefault();
                if (empSalesMan != null)
                {
                    btnSalesMan.Tag = entPOSHdr.FK_SalesmanID;
                    btnSalesMan.Text = empSalesMan.Name;

                }
                else
                {
                    btnSalesMan.Tag = "";
                    btnSalesMan.Text = "";
                }
                lbluser.Text = btnSalesMan.Text;
                if (entLoyaltyTransaction != null)
                {
                    lblPreviousBillPoints.Value = entLoyaltyTransaction.PreviousPoint.toInt32();
                    lblCurrentBillPoints.Value = entLoyaltyTransaction.Point.toInt32();
                    txtRedeemPoints.Value = entLoyaltyTransaction.Redemption.toInt32();
                    lblLoyaltyDiscount.Value = entLoyaltyTransaction.LoyaltyDiscount.ToDecimal();
                    getAvailablePoints();
                }
                else
                {
                    txtRedeemPoints.Value = 0;
                    lblPreviousBillPoints.Value = 0;
                    lblCurrentBillPoints.Value = 0;
                    lblLoyaltyDiscount.Value = 0;
                    lblLoyaltyDiscountPercentage.Value = 0;

                }
                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
                {
                    DiscountVoucherTransaction discountVoucherTransaction = db.DiscountVoucherTransactions.Where(x =>
                                                   x.FK_TransactionTypeID == (int)ENMVMTTransactionType.POS &&
                                                   x.VoucherNo == entPOSHdr.VoucherNo).SingleOrDefault();
                    if (discountVoucherTransaction != null)
                    {
                        entDiscountVoucherTransaction = discountVoucherTransaction;
                        ctrlDiscountVoucher.ReloadData(discountVoucherTransaction);
                    }
                    else
                    {
                        entDiscountVoucherTransaction = new DiscountVoucherTransaction();
                        ctrlDiscountVoucher.Clear();
                    }
                    //ctrlDiscountVoucher.Enabled = false;
                }
                #endregion
                txtPartyName.Text = entPOSHdr.PartysName;
                txtAddDisc.Value = entPOSHdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entPOSHdr.AddnlDiscountPerc.ToDecimal();
                txtMobileNo.Text = entPOSHdr.MobileNumber.ToString();
                txtRemarks.Text = entPOSHdr.Remarks;


                var CurrentDtl = (from pdtl in db.POSDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_POSHDRID == entPOSHdr.id
                                  select new { pdtl, prd }).ToList();

                List<int?> unitsIDs = CurrentDtl.Select(x => x.pdtl.FK_UnitID).ToList();
                var pUnits = (from unit in db.ProductUnits
                              where unitsIDs.Contains(unit.id)
                              select new { id = unit.id, UnitName = unit.Name }
                            ).ToList();
                var FinalResult = (from main in CurrentDtl
                                   join unit in pUnits on main.pdtl.FK_UnitID equals unit.id into UnitGrp
                                   from pu in UnitGrp.DefaultIfEmpty()
                                   select new { main.pdtl, main.prd, pu }).ToList();
                FinalResult.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.UnitName = x.pu == null ? GlobalFunctions.strDefaultCaption : x.pu.UnitName;
                    x.pdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.POS, x.pdtl.FK_ProductID, entPOSHdr.id, x.pdtl.id);
                });
                GlobalFunctions.entPOSDtls = FinalResult.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                bindDTL.DataSource = GlobalFunctions.entPOSDtls;
                entOldPOSDTL = new List<POSDTL>(GlobalFunctions.entPOSDtls);
                entPOSPayments = db.POSPayments.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList();
                entOldPOSPayments = new List<POSPayment>(entPOSPayments);
                entPOSAnalysisDTLs = db.POSAnalysisDTLs.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList();
                entOldPOSAnalysisDTLs = new List<POSAnalysisDTL>(entPOSAnalysisDTLs);
                fnBindGrid();
                LoaddgItemCombo();
            }
            CalcNetTotal();
        }
        #endregion

        #region PoleDisplay
        private void LoadPoleDisplayEntity()
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                entPoleDisplay = sdb.PoleDisplays.SingleOrDefault();
            }
        }
        public void ShowDisplayMessage(string strData)
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                try
                {
                    if (spPort.IsOpen)
                        spPort.Close();
                    spPort.Open();
                    spPort.Write(bytesToSend, 0, 1);
                    spPort.Write(strData);
                    spPort.Close();
                }
                catch (Exception e)
                {
                    atMessageBox.Show(e.Message, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }
        private void initPoleDisplay()
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                try
                {
                    spPort = new System.IO.Ports.SerialPort();
                    spPort.PortName = entPoleDisplay.PORTName;
                    spPort.BaudRate = entPoleDisplay.BaudRate.ToInt32();
                    spPort.DataBits = entPoleDisplay.DataBits.toInt32();
                    spPort.Parity = (System.IO.Ports.Parity)GlobalFunctions.getParity(entPoleDisplay.Parity);
                    spPort.ReadBufferSize = entPoleDisplay.ReadBufferSize.toInt32();
                    spPort.WriteBufferSize = entPoleDisplay.WriteBufferSize.toInt32();
                    spPort.StopBits = (System.IO.Ports.StopBits)entPoleDisplay.StopBits;

                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.Message);
                }
            }
        }
        private void FindPosItem()
        {
            try
            {
                POSItemSearchView frm = new POSItemSearchView(GlobalFunctions.entPOSDtls);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.selectedItem != null)
                    {
                        int _selectedIndex = GlobalFunctions.entPOSDtls.IndexOf(frm.selectedItem);
                        if (_selectedIndex != -1)
                        {
                            bindDTL.Position = _selectedIndex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
            }
        }
        #endregion
        #region Private Methods
        private void RecalculateAnalysis()
        {
            //if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entPOSAnalysisDTLs.Count == 0)
            {
                entPOSAnalysisDTLs.Add(new POSAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandAmount.Value
                });
                return;
            }
            foreach (POSAnalysisDTL dtl in entPOSAnalysisDTLs)
            {
                dtl.Value = (lblGrandAmount.Value * dtl.Percentage / 100).ToDecimal();
            }
        }
        private void SetFontSize(Button btn)
        {
            btn.Font = new Font(btn.Font.FontFamily, btn.Text.Length > 15 ? 9 : 12, btn.Font.Style);
        }
        private int GetDefaultBankAccountID(ENMVInstrumentType instrumentType)
        {
            return instrumentType == ENMVInstrumentType.OnlineBanking ? iDefaultBankAccountOnline : iDefaultBankAccount;
        }
        private void ShowDiscountVoucher()
        {
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                pnlDiscountVoucher.Visible = true;
                ctrlDiscountVoucher.SetFocus();
            }
        }
        private void fnBindGrid()
        {
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = null;
            bindDTL.DataSource = null;
            bindDTL.DataSource = GlobalFunctions.entPOSDtls;
            dgItems.DataSource = bindDTL;

        }
        private void LoadSlabAccounts()
        {
            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
            entSlabAccountSettings = db.SlabAccountSettings.ToList();
            iSalesAccountID = iDefaultSalesAccount;
            iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
            iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
            iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
            iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
            iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
            iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
            iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
            iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
            iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
            iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
            iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
        }
        private void initEntities()
        {
            entCustomers = aniHelper.GetCashorPartyEntity(db);
            int ibranchtype = (int)ENMVBranchType.Depot;
            entDepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID).Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entSalesMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
            entSalesTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            entTables = aniHelper.GetMasterValues(db, ENMasterTypeT4.POSTables);
            entLoyaltyTransaction = new LoyaltyTransaction();
            entFavourites = db.Products.Where(x => x.POSFavourite == true).OrderBy(x => x.Name).ToList();
            entDiscountVoucherTransaction = new DiscountVoucherTransaction();
            ctrlDiscountVoucher.Clear();

            entPromotions = db.PromotionHDRs.ToList();
            entPromotions.Add(new PromotionHDR { id = 0, Name = MessageKeys.MsgNone });

            dgItems.Columns[colQty.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgItems.Columns[colFreeQty.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgItems.Columns[colRate.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colNetAmount.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colVAT.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colCGST.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colSGST.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colIGST.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colIGST.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns[colUnit.Name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            entPOSAnalysisDTLs = new List<POSAnalysisDTL>();
            entOldPOSAnalysisDTLs = new List<POSAnalysisDTL>(entPOSAnalysisDTLs);
            productForRateFromBarcode = db.Products.Where(x => x.Code == GlobalFunctions.strProductCodeForRateFromBarcode).FirstOrDefault();

            if (GlobalFunctions.blnUserType1 || GlobalFunctions.blnUserTypeInPOS)
                GlobalFunctions.LoadProductUserTypes(1);
            if (GlobalFunctions.blnUserType2)
                GlobalFunctions.LoadProductUserTypes(2);
            if (GlobalFunctions.blnUserType3)
                GlobalFunctions.LoadProductUserTypes(3);
            if (GlobalFunctions.blnUserType4)
                GlobalFunctions.LoadProductUserTypes(4);
        }
        private int getAvailablePoints()
        {
            int iPreviousPoints = 0;
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                int? iLoyaltyCardID = entLoyaltyTransaction.FK_LoyaltyCardID;
                int? iLoyaltyCustomerID = entLoyaltyTransaction.FK_LoyaltyCustomerID;
                if (iLoyaltyCustomerID == null) { return 0; }
                iPreviousPoints = db1.LoyaltyTransactions.Where(x =>
                    (iLoyaltyCardID == null ? x.FK_LoyaltyCardID == null : x.FK_LoyaltyCardID == iLoyaltyCardID)
                    && x.FK_LoyaltyCustomerID == iLoyaltyCustomerID
                    && ((x.VNo + "-" + x.VType) != (txtVoucherNo.Text + "-POS"))
                    ).Sum(x => x.Point - (x.Redemption == null ? 0 : x.Redemption)).toInt32();
            }
            return iPreviousPoints;
        }
        private void ShowStockMonitor()
        {
            try
            {
                StockMonitorView _stockMonitor = new StockMonitorView(0);
                _stockMonitor.ShowDialog();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void fnCalculateLoyaltyPoint()
        {
            if (entLoyaltyTransaction == null) { return; }
            if (entLoyaltyTransaction.FK_LoyaltyCustomerID == null) { return; }
            int iPoint = 0;
            if (GlobalFunctions.entPOSDtls.Count <= 0) { return; }
            List<int> _iproducts = GlobalFunctions.entPOSDtls.Where(x => x.FK_ProductID != null).Select(x => (int)x.FK_ProductID).ToList();
            var _Groups = db.Products.Where(x => _iproducts.Contains(x.id))
                .Select(x => new
                {
                    ProductID = x.id,
                    GroupID = x.FK_ProductGroupID
                }
                ).ToList();
            var varGroupSales = (from dtl in GlobalFunctions.entPOSDtls
                                 join grp in _Groups
                                 on dtl.FK_ProductID equals grp.ProductID
                                 select new
                                 {
                                     NetAmount = dtl.NetAmount,
                                     GroupID = grp.GroupID,
                                 })
                                .GroupBy(x => x.GroupID)
                                .Select(c => new
                                {
                                    SumAmount = c.Sum(c1 => c1.NetAmount),
                                    GroupID = c.Key
                                });
            DataSet dsResult = new DataSet();
            int iPointExpiryDays = 0;
            int iCurrentPointExpiry = 0;
            foreach (var dtl in varGroupSales)
            {
                sqlHelper = new SqlHelper();
                List<SqlParameter> sqlPrameters = new List<SqlParameter>();
                sqlPrameters.Add(new SqlParameter("CardID", entLoyaltyTransaction.FK_LoyaltyCardID == null ? 0 : entLoyaltyTransaction.FK_LoyaltyCardID));
                sqlPrameters.Add(new SqlParameter("CustomerID", entLoyaltyTransaction.FK_LoyaltyCustomerID));
                sqlPrameters.Add(new SqlParameter("VoucherDate", dtVoucherDate.Value));
                sqlPrameters.Add(new SqlParameter("GroupID", dtl.GroupID.ToInt32()));
                sqlPrameters.Add(new SqlParameter("NetAmount", dtl.SumAmount.ToDecimal()));
                dsResult = sqlHelper.ExecuteProcedure("SpCalculateLoyaltyPoint", sqlPrameters);
                if (dsResult.Tables[0].Rows.Count > 0)
                {
                    iPoint = iPoint + dsResult.Tables[0].Rows[0]["SumPoint"].ToString().ToInt32();
                }
                iCurrentPointExpiry = dsResult.Tables[0].Rows[0]["PointExpiryDays"].ToString().ToInt32();
                if (iCurrentPointExpiry > iPointExpiryDays)
                {
                    iPointExpiryDays = iCurrentPointExpiry;
                }
            }
            entLoyaltyTransaction.Point = iPoint;
            entLoyaltyTransaction.PointExpiryDate = dtVoucherDate.Value.AddDays(iPointExpiryDays);
            lblCurrentBillPoints.Value = iPoint;
        }
        private void getPointDiscount()
        {
            if (lblPreviousBillPoints.Value < txtRedeemPoints.Value)
            {
                txtRedeemPoints.Value = 0;
            }
            lblLoyaltyDiscount.Value = 0;
            lblLoyaltyDiscountPercentage.Value = 0;
            var varPointSett = (from pnt in db.LoyaltyPointSettings
                                join prd in db.PeriodRanges on pnt.FK_PeriodRangeID equals prd.id
                                where (EntityFunctions.TruncateTime(prd.StartDate) <= EntityFunctions.TruncateTime(dtVoucherDate.Value)
                                && EntityFunctions.TruncateTime(prd.EndDate) >= EntityFunctions.TruncateTime(dtVoucherDate.Value))
                                && (pnt.isRangeBased == false || pnt.isRangeBased == null)
                                select pnt
                                  ).ToList();


            if (varPointSett != null && varPointSett.Count > 0)
            {
                LoyaltyPointSetting sett = varPointSett.FirstOrDefault();
                if (sett != null)
                {
                    int iPoint = sett.StartPoint.toInt32();
                    if (iPoint <= 0) { return; }
                    decimal dcmValue = sett.Value.ToDecimal();
                    decimal dcmValueofOnePoint = dcmValue / iPoint;
                    if (sett.FK_MVValueType == (int)ENMVMTValueType.FLAT)
                    {
                        lblLoyaltyDiscount.Value = txtRedeemPoints.Value * dcmValueofOnePoint;
                    }
                    else
                    {
                        lblLoyaltyDiscountPercentage.Value = txtRedeemPoints.Value * dcmValueofOnePoint;
                    }
                }

            }
            else
            {
                LoyaltyPointSetting sett = (from pnt in db.LoyaltyPointSettings
                                            join prd in db.PeriodRanges on pnt.FK_PeriodRangeID equals prd.id
                                            where (EntityFunctions.TruncateTime(prd.StartDate) <= EntityFunctions.TruncateTime(dtVoucherDate.Value)
                                            && EntityFunctions.TruncateTime(prd.EndDate) >= EntityFunctions.TruncateTime(dtVoucherDate.Value))
                                            && pnt.isRangeBased == true
                                            && (pnt.StartPoint <= txtRedeemPoints.Value && pnt.EndPoint >= txtRedeemPoints.Value)
                                            select pnt
                                  ).ToList().FirstOrDefault();
                if (sett != null)
                {
                    if (sett.FK_MVValueType == (int)ENMVMTValueType.FLAT)
                    {
                        lblLoyaltyDiscount.Value = sett.Value.ToDecimal();
                    }
                    else
                    {
                        lblLoyaltyDiscountPercentage.Value = sett.Value.ToDecimal();
                    }
                }

            }
            entLoyaltyTransaction.Redemption = txtRedeemPoints.Value.ToInt32();
            entLoyaltyTransaction.LoyaltyDiscount = lblLoyaltyDiscount.Value;

        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            colFreeQty.DefaultCellStyle.Format = sQtyFormat;
            colQty.DefaultCellStyle.Format = sQtyFormat;
            colRate.DefaultCellStyle.Format = NumberFormat;
            colNetAmount.DefaultCellStyle.Format = NumberFormat;
            colCGST.DefaultCellStyle.Format = NumberFormat;
            colSGST.DefaultCellStyle.Format = NumberFormat;
            colIGST.DefaultCellStyle.Format = NumberFormat;
            colVAT.DefaultCellStyle.Format = NumberFormat;
            colDiscount.DefaultCellStyle.Format = NumberFormat;
            colCGST.Visible = GlobalFunctions.blnCGSTColumnInPOS && GlobalFunctions.blnGST;
            colSGST.Visible = GlobalFunctions.blnCGSTColumnInPOS && GlobalFunctions.blnGST;
            colIGST.Visible = GlobalFunctions.blnCGSTColumnInPOS && GlobalFunctions.blnGST;
            colVAT.Visible = GlobalFunctions.blnVATColumnInPOS && GlobalFunctions.blnVAT;
            colDiscount.Visible = GlobalFunctions.blnDiscountColumnInPOS && GlobalFunctions.blnSpecialDiscount;
            colRate.ReadOnly = colQty.ReadOnly = GlobalFunctions.blnUsrLockRateEdit;
            colUserType.Visible = GlobalFunctions.blnUserTypeInPOS;
            colUserType.HeaderText = GlobalFunctions.UserType1Caption;
            txtAddDisc.Format = NumberFormat;
            txtAddDiscPerc.Format = NumberFormat;
            txtAddnlRoundoff.Format = NumberFormat;
            lblGrandAmount.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;
            lblTotDiscount.Format = NumberFormat;
            txtExRate.Format = ANICommon.ExRateFormat;
            lblTotTax.Format = NumberFormat;
            ctrlDiscountVoucher.Format = NumberFormat;
            lblPurchaseRate.Format = NumberFormat;
            lblMinSalesRate.Format = NumberFormat;
            lblMinSalesRateProfit.Format = NumberFormat;
            if (GlobalFunctions.blnVoucherCancelling) { btnDelete.Text = "Cancel"; }
            colFreeQty.Visible = GlobalFunctions.blnFreeIssues;
            colUnit.Visible = GlobalFunctions.blnUnit;
            txtAddDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscCap.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddnlDiscountPercCap.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDisc.Visible = GlobalFunctions.blnAddnlDiscount;
            btnSalesType.Visible = GlobalFunctions.blnShowSalesType;
            btnCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
            btnTable.Visible = lblTable.Visible = lblTableCap.Visible = GlobalFunctions.blnPOSForRestaurants;
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                _weighScale = sdb.WeighScales.SingleOrDefault();
            }
            col_Batch.Visible = GlobalFunctions.blnBatchSelectionInPOS;
            lblPurchaseRate.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
            lblPurchaseRateCap.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
        }
        //private void LoadGroups()
        //{
        //    entProductGroups = db.ProductGroups.ToList();
        //    foreach (ProductGroup prdGroup in entProductGroups)
        //    {
        //        atPOSButton btnGroup = new atPOSButton();
        //        btnGroup.Text = prdGroup.Name;
        //        btnGroup.Tag = prdGroup.id;
        //        btnGroup.FlatStyle = FlatStyle.Flat;
        //        btnGroup.FlatAppearance.BorderSize = 0;
        //        btnGroup.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        //        btnGroup.ForeColor = Color.Black;
        //        btnGroup.BackColor =SystemColors.ButtonShadow;
        //        btnGroup.Size = new Size(100, 60);
        //        btnGroup.Click += (snd, e) =>
        //        {
        //            int iGroupID = btnGroup.Tag.ToString().ToInt32();
        //            iCurrentGroupID = iGroupID;
        //            int itemCount = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).Count();
        //            LoadPages(itemCount);
        //            entproducts = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).OrderBy(x=>x.Name).Take(iProductsPerPage).ToList();
        //            LoadProducts();
        //        };
        //        flowGroup.Controls.Add(btnGroup);
        //    }
        //}
        //private void LoadPages(int itemCount)
        //{
        //    decimal dcmNoofPages=itemCount / iProductsPerPage;
        //    decimal dcrounded = dcmNoofPages - Math2.Round(dcmNoofPages, 0);
        //    if (dcrounded != 0)
        //    {
        //        dcmNoofPages = dcmNoofPages + 1;
        //    }
        //    iNoofPages=dcmNoofPages.ToString().ToInt32();
        //    flowpages.Controls.Clear();
        //    for (int i = 1; i <= iNoofPages; i++)
        //    {
        //        atPOSButton btnPage = new atPOSButton();
        //        btnPage.Text = i.ToString();
        //        btnPage.Size = new Size(50, 30);
        //        btnPage.FlatStyle = FlatStyle.Flat;
        //        btnPage.FlatAppearance.BorderSize = 0;
        //        btnPage.BackColor = Color.FromArgb(163, 158, 239);
        //        btnPage.ForeColor = Color.Black;
        //        btnPage.Click += (sdd, ee) =>
        //        {
        //            int iPageNumber=btnPage.Text.ToInt32();
        //            entproducts = db.Products.Where(x => x.FK_ProductGroupID == iCurrentGroupID)
        //                .OrderBy(x=>x.Name)
        //                .Skip((iPageNumber - 1) * iProductsPerPage)
        //                .Take(iProductsPerPage).ToList();
        //            LoadProducts();
        //        };
        //        flowpages.Controls.Add(btnPage);
        //    }
        //}
        //private void LoadProducts()
        //{

        //    flowProducts.Controls.Clear();

        //    foreach (Product product in entproducts)
        //    {
        //        atPOSButton btnProduct = new atPOSButton();
        //        btnProduct.Text = product.Name;
        //        btnProduct.Size = new Size(150, 80);
        //        btnProduct.FlatStyle = FlatStyle.Flat;
        //        btnProduct.FlatAppearance.BorderSize = 0;
        //        btnProduct.ForeColor = Color.Black;
        //        btnProduct.BackColor =SystemColors.ButtonShadow;
        //        btnProduct.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        //        btnProduct.Tag = product;
        //        if (GlobalFunctions.blnProductImageInPOSButton)
        //        {
        //            ProductVRL pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == product.id).SingleOrDefault();
        //            if (pvrl != null && pvrl.ProductImage != null)
        //            {
        //                btnProduct.BackgroundImage = ANIHelper.byteArrayToImage(pvrl.ProductImage);
        //                btnProduct.BackgroundImageLayout = ImageLayout.Stretch;
        //                btnProduct.TextAlign = ContentAlignment.BottomCenter;
        //                btnProduct.FlatAppearance.BorderSize = 1;

        //            }
        //            else
        //            {
        //                btnProduct.Image = null;
        //            }
        //        }
        //        btnProduct.Click += (sndd, ee) =>
        //        {
        //            Product _selectedProduct = (Product)btnProduct.Tag;
        //            POSDTL _posdtl = AddProduct(_selectedProduct);
        //            if (GlobalFunctions.blnShowRateEditWindow)
        //            {
        //                EditPOSItem(_posdtl);
        //            }
        //            txtItemSearch.Focus();
        //        };
        //        flowProducts.Controls.Add(btnProduct);
        //    }
        //}
        private void LoadMoreOptions()
        {
            List<Control> _controls = new List<Control>();
            // Cash Drawer
            atGradientPanel btnCashDrawer = new atGradientPanel();
            btnCashDrawer.Text = MessageKeys.MsgCashDrawer;
            btnCashDrawer.Name = "btnCashDrawer";
            ApplyDesign(ref btnCashDrawer);
            btnCashDrawer.Click += new EventHandler(btnOpenCashDrawer_Click);
            _controls.Add(btnCashDrawer);

            // Hold Bill
            atGradientPanel btnHoldBill = new atGradientPanel();
            btnHoldBill.Text = MessageKeys.MsgHold + " [F6]";
            btnHoldBill.Name = "btnHoldBill";
            ApplyDesign(ref btnHoldBill);
            btnHoldBill.Click += new EventHandler(btnHold_Click);
            _controls.Add(btnHoldBill);
            // Retrieve Bill
            atGradientPanel btnRetriveBill = new atGradientPanel();
            btnRetriveBill.Text = MessageKeys.MsgRetrieve + " [F7]";
            btnRetriveBill.Name = "btnRetrieave";
            ApplyDesign(ref btnRetriveBill);
            btnRetriveBill.Click += new EventHandler(btnRetrive_Click);
            _controls.Add(btnRetriveBill);

            //Tax Totals
            if (GlobalFunctions.blnTax1 || GlobalFunctions.blnTax2 || GlobalFunctions.blnTax3 || GlobalFunctions.blnAddnlTax
                || GlobalFunctions.blnVAT || GlobalFunctions.blnGST)
            {
                atGradientPanel btnTotals = new atGradientPanel();
                btnTotals.Text = MessageKeys.MsgTaxDetails;
                btnTotals.Name = "btnTaxDetails";
                ApplyDesign(ref btnTotals);
                btnTotals.Click += new EventHandler(btnTaxDetails_Click);
                _controls.Add(btnTotals);
            }
            //Weigh Scale
            //atGradientPanel btnWeighScale = new atGradientPanel();
            //btnWeighScale.Text = MessageKeys.MsgWeighingScale;
            //btnWeighScale.Name = "btnWeighScale";
            //ApplyDesign(ref btnWeighScale);
            //btnWeighScale.Click += new EventHandler(btnWeighScale_Click);
            //_controls.Add(btnWeighScale);
            // Search Bill 
            atGradientPanel btnSearchBill = new atGradientPanel();
            btnSearchBill.Text = MessageKeys.MsgSearchBill;
            btnSearchBill.Name = "btnSearchBill";
            ApplyDesign(ref btnSearchBill);
            btnSearchBill.Click += new EventHandler(btnFind_Click);
            _controls.Add(btnSearchBill);
            // Payments 
            atGradientPanel btnPayments = new atGradientPanel();
            btnPayments.Text = MessageKeys.MsgPayments;
            btnPayments.Name = "btnPayments";
            ApplyDesign(ref btnPayments);
            btnPayments.Click += new EventHandler(btnSaveAndPrint_Click);
            _controls.Add(btnPayments);

            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                // Loyalty Details 
                atGradientPanel btnLoyaltyDetails = new atGradientPanel();
                btnLoyaltyDetails.Text = MessageKeys.MsgLoyaltyDetails;
                btnLoyaltyDetails.Name = "btnLoyaltyDetails";
                ApplyDesign(ref btnLoyaltyDetails);
                btnLoyaltyDetails.Click += new EventHandler(btnShowLoyaltyDetails_Click);
                _controls.Add(btnLoyaltyDetails);
                // Loyalty History 
                atGradientPanel btnLoyaltyHistory = new atGradientPanel();
                btnLoyaltyHistory.Text = MessageKeys.MsgLoyaltyHistory;
                btnLoyaltyHistory.Name = "btnLoyaltyHistory";
                ApplyDesign(ref btnLoyaltyHistory);
                btnLoyaltyHistory.Click += new EventHandler(btnShowLoyaltyHistory_Click);
                _controls.Add(btnLoyaltyHistory);
            }

            // Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                atGradientPanel btnDiscVoucher = new atGradientPanel();
                btnDiscVoucher.Text = MessageKeys.MsgDiscountVoucher + " [Ctrl + Alt + D]";
                btnDiscVoucher.Name = "btnDiscVoucher";
                ApplyDesign(ref btnDiscVoucher);
                btnDiscVoucher.Click += new EventHandler(btnDiscountVoucher_Click);
                _controls.Add(btnDiscVoucher);
            }

            try
            {
                // Close Cash Report
                MenuDetail _closecashmenu = GlobalFunctions.entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_CloseCashView).SingleOrDefault();
                if (_closecashmenu != null && _closecashmenu.MenuVisible.toBool())
                {
                    atGradientPanel btnCloseCash = new atGradientPanel();
                    btnCloseCash.Text = MessageKeys.MsgCloseSession;
                    btnCloseCash.Name = "btnCloseCash";
                    ApplyDesign(ref btnCloseCash);
                    btnCloseCash.Click += BtnCloseCash_Click;
                    _controls.Add(btnCloseCash);
                }
            }
            catch { }
            try
            {
                // POS Report
                MenuDetail _posreportMenu = GlobalFunctions.entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSReport).SingleOrDefault();
                if (_posreportMenu != null && _posreportMenu.MenuVisible.toBool())
                {
                    atGradientPanel btnposReport = new atGradientPanel();
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        btnposReport.Text = _posreportMenu.CaptionArabic;
                    }
                    else
                    {
                        btnposReport.Text = _posreportMenu.MenuCaption;
                    }
                    btnposReport.Name = "btnPOSReport";
                    ApplyDesign(ref btnposReport);
                    btnposReport.Click += BtnPOSReport_Click;
                    _controls.Add(btnposReport);
                }
            }
            catch { }

            atGradientPanel btnReturn = new atGradientPanel();
            btnReturn.Text = MessageKeys.MsgSalesReturn;
            btnReturn.Name = "btnSalesReturn";
            ApplyDesign(ref btnReturn);
            btnReturn.Click += new EventHandler(btnReturn_Click);
            _controls.Add(btnReturn);

            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                atGradientPanel btnResubmit = new atGradientPanel();
                btnResubmit.Text = "Resubmit";
                btnResubmit.Name = "btnResubmit";
                ApplyDesign(ref btnResubmit);
                btnResubmit.Click += new EventHandler(btnResubmit_Click);
                _controls.Add(btnResubmit);

                atGradientPanel btnResubmitAll = new atGradientPanel();
                btnResubmitAll.Text = "Resubmit ALl";
                btnResubmitAll.Name = "btnResubmitAll";
                ApplyDesign(ref btnResubmitAll);
                btnResubmitAll.Click += new EventHandler(btnResubmitAll_Click);
                _controls.Add(btnResubmitAll);
            }

            paggedMoreOptions.ChildControls = _controls;


        }

        private void BtnCloseCash_Click(object sender, EventArgs e)
        {

            atACC.Common.UIHelper _uIHelper = new UIHelper();
            _uIHelper.ActivateDialog((int)EnContextID.ADM_CloseCashView);
            txtBarcode.Focus();
            if (GlobalFunctions.AutoLogOut) this.Close();
        }
        private void BtnPOSReport_Click(object sender, EventArgs e)
        {

            atACC.Common.UIHelper _uIHelper = new UIHelper();
            _uIHelper.ActivateDialog((int)EnContextID.ANI_POSReport);
            txtBarcode.Focus();
        }
        private void ApplyDesign(ref atGradientPanel _obj)
        {
            _obj.Size = new Size(120, 70);
            _obj.Angle = 110F;
            _obj.Font = new System.Drawing.Font("Open Sans", 13);
            _obj.BackColor = System.Drawing.Color.SteelBlue;
            _obj.BottomColor = System.Drawing.Color.DodgerBlue;
            _obj.ForeColor = System.Drawing.Color.White;
            _obj.TextAdjestmentHeight = 0;
            _obj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            _obj.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
        }
        private void ApplyDesign(ref Button _obj)
        {
            _obj.Size = new Size(120, 70);
            _obj.FlatStyle = FlatStyle.Flat;
            _obj.Margin = new Padding(0, 3, 6, 3);
            _obj.Font = new System.Drawing.Font("Open Sans", 12);
            _obj.BackColor = System.Drawing.Color.DimGray;// System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125))))); ;            
            _obj.ForeColor = System.Drawing.Color.White;
            _obj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        }
        private POSDTL AddWeighScaleProduct(Product _selectedProduct, decimal dcmQty, decimal dcmAmount, int _ireadMethod)
        {
            POSDTL _newposdtl = new POSDTL();
            _newposdtl.FK_ProductID = _selectedProduct.id;
            _newposdtl.ProductCode = _selectedProduct.Code;
            _newposdtl.ProductName = _selectedProduct.Name;
            decimal dcmSalesRate = 0;
            if (dcmAmount != 0)
            {
                if (_ireadMethod == (int)ENMVWeighScaleReadMethod.AmountWise)
                {
                    dcmSalesRate = aniHelper.SelectRateFromProduct(_newposdtl, db, ENMVMTTransactionType.POS, (btnCustomer.Tag == null ? 0 : btnCustomer.Tag.ToInt32())).ToDecimal();
                    if (dcmSalesRate != 0)
                    {
                        dcmQty = dcmAmount / dcmSalesRate;
                    }
                    else
                    {
                        dcmSalesRate = dcmAmount;
                        dcmQty = 1;
                    }
                }
                else if (_ireadMethod == (int)ENMVWeighScaleReadMethod.QtyWise)
                {
                    dcmSalesRate = aniHelper.SelectRateFromProduct(_newposdtl, db, ENMVMTTransactionType.POS, (btnCustomer.Tag == null ? 0 : btnCustomer.Tag.ToInt32())).ToDecimal();
                }
                else if (_ireadMethod == (int)ENMVWeighScaleReadMethod.AmountAndQty)
                {
                    dcmSalesRate = dcmAmount / dcmQty;
                }
            }
            else
            {
                dcmSalesRate = aniHelper.SelectRateFromProduct(_newposdtl, db, ENMVMTTransactionType.POS, (btnCustomer.Tag == null ? 0 : btnCustomer.Tag.ToInt32())).ToDecimal();
            }
            _newposdtl.Rate = dcmSalesRate;
            _newposdtl.SalesRate = dcmSalesRate;
            _newposdtl.InclusiveRate = _newposdtl.Rate;
            _newposdtl.Qty = dcmQty * (lblReturnMode.Visible ? -1 : 1);

            ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == _selectedProduct.id && x.isBaseUnit == 1).FirstOrDefault();
            _newposdtl.FK_UnitID = productUnit == null ? null : (int?)productUnit.id;
            _newposdtl.UnitName = productUnit == null ? GlobalFunctions.strDefaultCaption : productUnit.Name;
            _newposdtl.FK_BatchID = null;
            _newposdtl.SlNo = GlobalFunctions.entPOSDtls.Count + 1;
            bindDTL.Add(_newposdtl);
            TaxCalculations(_newposdtl, true);
            CalcNetTotal(true);
            dgItems.Refresh();
            dgItems.FirstDisplayedScrollingRowIndex = dgItems.RowCount - 1;
            fnRefreshDisplay(_newposdtl);
            return _newposdtl;
        }
        private POSDTL AddProduct(Product _selectedProduct, int? _UnitID = null, int? _BatchID = null, decimal dcmSalesRate = 0)
        {
            if (_selectedProduct.Status == 0)
            {
                ProductNotFoundView view = new ProductNotFoundView();
                view.ShowDialog();
                return null;
            }
            string sUserType1 = SelectUserType1(_selectedProduct);
            POSDTL _newposdtl = new POSDTL();

            _newposdtl.FK_ProductID = _selectedProduct.id;
            _newposdtl.ProductCode = _selectedProduct.Code;
            if (iBillMultirate != 0)
            {
                _newposdtl.FK_RateID = iBillMultirate;
            }
            _newposdtl.ProductName = _newposdtl.ItemNote = _selectedProduct.Name;
            _newposdtl.Qty = dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1);
            ProductUnit productUnit;
            if (_UnitID == null)
            {
                productUnit = db.ProductUnits.Where(x =>
                                                        x.FK_ProductID == _newposdtl.FK_ProductID &&
                                                        x.isBaseUnit == 1).SingleOrDefault();
            }
            else
            {
                productUnit = db.ProductUnits.Where(x =>
                                                        x.FK_ProductID == _newposdtl.FK_ProductID &&
                                                        x.id == _UnitID).SingleOrDefault();
            }
            if (productUnit != null)
            {
                _newposdtl.UnitName = productUnit.Name;
                _newposdtl.FK_UnitID = productUnit.id;
            }
            else
            {
                _newposdtl.UnitName = GlobalFunctions.strDefaultCaption;
                _newposdtl.FK_UnitID = null;
            }

            _newposdtl.FK_BatchID = _BatchID == 0 ? null : _BatchID;
            _newposdtl.SlNo = GlobalFunctions.entPOSDtls.Count + 1;
            if (dcmSalesRate == 0)
            {
                dcmSalesRate = aniHelper.SelectRateFromProduct(_newposdtl, db, ENMVMTTransactionType.POS, (btnCustomer.Tag == null ? 0 : btnCustomer.Tag.ToInt32())).ToDecimal() / txtExRate.Value2;
            }
            _newposdtl.Rate = dcmSalesRate;
            _newposdtl.SalesRate = dcmSalesRate;
            _newposdtl.InclusiveRate = _newposdtl.Rate;
            _newposdtl.UserType1 = sUserType1 == "" ? null : sUserType1;
            if (blnPromotion) ApplyPromotion(_newposdtl);
            bindDTL.Add(_newposdtl);
            ANICommon.ShowSerialNumbers(_newposdtl, entPOSHdr.id, ENMVMTTransactionType.POS);
            TaxCalculations(_newposdtl, true);
            CalcNetTotal(true);
            if(txtAddDisc.Value > 0 || txtAddDiscPerc.Value > 0)
            {
                txtAddDisc.Value = txtAddDiscPerc.Value = 0;
                SplitAdditionalDiscount(false);
                fnRefreshOnDiscount();
            }
            dgItems.Refresh();
            dgItems.FirstDisplayedScrollingRowIndex = dgItems.RowCount - 1;
            fnRefreshDisplay(_newposdtl);
            return _newposdtl;
        }
        private void fnRefreshOnDiscount()
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                string sMessage = "Tot:" + (lblGross.Value + lblTotTax.Value).ToString(NumberFormat);
                sMessage = sMessage + " Disc:" + txtAddDisc.Value.ToString(NumberFormat);
                sMessage = sMessage + " Grand:" + lblGrandAmount.Value.ToString(NumberFormat);
                ShowDisplayMessage(sMessage);
            }
        }
        private void fnRefreshDisplay(POSDTL posDtl)
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                try
                {
                    if (posDtl != null)
                    {
                        string sMessage = String.Format("{0,-15}", posDtl.ProductName).Substring(0, 15);
                        sMessage = sMessage + " " + String.Format("{0,-4}", posDtl.Qty.ToString(sQtyFormat)).Substring(0, 4);
                        sMessage = sMessage + String.Format("{0,-6}", posDtl.Rate.ToString(NumberFormat)).Substring(0, 6) + " TOT:" + lblGrandAmount.Value.ToString(NumberFormat);
                        ShowDisplayMessage(sMessage);
                    }
                    else
                    {
                        string sMessage = lblGrandAmount.Value.ToString();
                        ShowDisplayMessage(sMessage);
                    }
                }
                catch { }
            }
        }
        private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (GlobalFunctions.entPOSDtls == null) { return; }
            if (GlobalFunctions.entPOSDtls.Count > 0)
            {
                lblGross.Value = GlobalFunctions.entPOSDtls.Sum(x => x.Amount).ToDecimal();
                lblTotalQty.Value = GlobalFunctions.entPOSDtls.Sum(x => x.Qty + x.FreeQty.ToDecimal()).ToDecimal();
                lblTotDiscount.Value = (GlobalFunctions.entPOSDtls.Sum(x => x.SlabDiscount).ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.SpcialDiscount).ToDecimal());
                if (blnUpdateAddDiscAmount)
                {
                    txtAddDisc.Value = GlobalFunctions.entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal();
                }
                lblTotTax.Value = GlobalFunctions.entPOSDtls.Sum(x => x.Tax1Amount).ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.Tax2Amount).ToDecimal()
                  + GlobalFunctions.entPOSDtls.Sum(x => x.Tax3Amount).ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.AddnlTaxAmount).ToDecimal()
                  + GlobalFunctions.entPOSDtls.Sum(x => x.ExciseAmount).ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.VATAmount).ToDecimal()
                  + GlobalFunctions.entPOSDtls.Sum(x => x.CGSTAmount).ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.SGSTAmount).ToDecimal()
                  + GlobalFunctions.entPOSDtls.Sum(x => x.IGSTAmount).ToDecimal();
                ;
                CalcGrandTotal();
            }
            else
            {
                lblGross.Value = 0;
                lblTotalQty.Value = 0;
                lblTotTax.Value = 0;
                lblGrandAmount.Value = 0;
                lblRoundoff.Value = 0;
                lblTotDiscount.Value = 0;
                GlobalFunctions.dcmCurrentBillAmount = lblGrandAmount.Value;
            }

        }
        private void CalcGrandTotal()
        {
            lblGrandAmount.Value = GlobalFunctions.entPOSDtls.Sum(x => x.NetAmount).ToDecimal();
            if (GlobalFunctions.blnSpecialRounOff)
            {
                lblRoundoff.Value = aniHelper.GetSpecialRoundOffValue(lblGrandAmount.Value);
                lblGrandAmount.Value -= lblRoundoff.Value;
            }
            else if (GlobalFunctions.strRoundoffSaleses != "")
            {
                decimal dcBeforeRoundOff = lblGrandAmount.Value;
                lblGrandAmount.Value = Math2.Round(lblGrandAmount.Value, GlobalFunctions.strRoundoffSaleses.ToInt32());
                lblRoundoff.Value = dcBeforeRoundOff - lblGrandAmount.Value;
            }
            lblGrandAmount.Value = lblGrandAmount.Value + txtAddnlRoundoff.Value;
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                if (lblLoyaltyDiscountPercentage.Value > 0)
                {
                    lblLoyaltyDiscount.Value = (lblGrandAmount.Value * lblLoyaltyDiscountPercentage.Value / 100);
                }

                lblGrandAmount.Value = lblGrandAmount.Value - lblLoyaltyDiscount.Value;
            }
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                if (ctrlDiscountVoucher.Discount > 0)
                {
                    lblGrandAmount.Value = lblGrandAmount.Value - ctrlDiscountVoucher.Discount.ToDecimal();
                }
            }
            GlobalFunctions.dcmCurrentBillAmount = lblGrandAmount.Value;
            RecalculateAnalysis();
        }
        public void ClearAll()
        {
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            errPvdr.Clear();
            lblReturnMode.Visible = false;
            lblStatus.Visible = false;
            btnSave.Text = MessageKeys.MsgSave;
            btnSave.Visible = blnSaveAccess;
            btnCardPay.Visible = btnCashPay.Visible = btnSave.Visible;
            lblHoldStatus.Visible = false;
            if (GlobalFunctions.blnEInvoicingPhase2) btnDelete.Visible = false;
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            entLoyaltyTransaction = new LoyaltyTransaction();
            txtRedeemPoints.Value = 0;
            lblPreviousBillPoints.Value = 0;
            lblCurrentBillPoints.Value = 0;
            lblLoyaltyDiscount.Value = 0;
            lblLoyaltyDiscountPercentage.Value = 0;
            CardCommissionValue = 0;
            NewRecord = true;
            lblGross.Value = 0;
            chCurrentMobileNoKey = "";
            lblTotDiscount.Value = 0;
            lblTotTax.Value = 0;
            iRetryCount = 0;
            lblGrandAmount.Value = 0;
            dcmActualTendered = 0;
            txtMobileNo.Text = "";
            txtRemarks.Text = "";
            txtPartyName.Text = "";
            txtBarcode.Text = "";
            sResubmitVoucherNo = "";
            dcmCurrentQty = 1;
            btnCustomer.Text = "Customer [F3]";
            btnDepo.Text = "Depo [F5]";
            btnCustomer.Tag = null;
            btnDepo.Tag = null;

            btnTable.Text = "";
            btnTable.Tag = null;
            lblTable.Text = btnTable.Text;
            btnTable.Refresh();

            lblTotalQty.Value = 0;
            iBillMultirate = iDefaultMultirate == -1 ? 0 : iDefaultMultirate;
            iOldBillMultirate = 0;
            lblPartyBalance.Text = "";
            SetCurrency(iCurrencyID);
            if (iDefaultCash != 0)
            {
                btnCustomer.Tag = iDefaultCash;
                AccountLedger al = entCustomers.Where(x => x.id == iDefaultCash).SingleOrDefault();
                if (al != null)
                {
                    btnCustomer.Text = al.LedgerName;
                    blnPartyUnderCashInHand = true;
                }
            }
            if (iDefaultDepo != 0)
            {
                Branch _defaultdepo = entDepoBranches.Where(x => x.id == iDefaultDepo).SingleOrDefault();
                if (_defaultdepo != null)
                {
                    btnDepo.Text = _defaultdepo.Name;
                    btnDepo.Tag = _defaultdepo.id;
                    lbldepo.Text = btnDepo.Text;
                }
            }
            txtAddDisc.Value = 0;
            txtAddDiscPerc.Value = 0;
            lblRoundoff.Value = 0;
            txtAddnlRoundoff.Value = 0;
            dtVoucherDate.Value = DateTime.Now;
            bindDTL.DataSource = null;
            entPOSHdr = new POSHDR();
            GlobalFunctions.entPOSDtls = new List<POSDTL>();
            entOldPOSDTL = new List<POSDTL>();
            entPOSPayments = new List<POSPayment>();
            entOldPOSPayments = new List<POSPayment>();
            entPOSAnalysisDTLs = new List<POSAnalysisDTL>();
            entOldPOSAnalysisDTLs = new List<POSAnalysisDTL>(entPOSAnalysisDTLs);
            fnBindGrid();
            entDiscountVoucherTransaction = new DiscountVoucherTransaction();
            bundlingClass = new BundlingClass();
            ctrlDiscountVoucher.Clear();
            ctrlDiscountVoucher.Enabled = true;
            dtVoucherDate.Enabled = false;
            chkDateLock.Checked = false;
            string sDisplayText1 = String.Format("{0,-20}", GlobalFunctions.strIdleDisplayText1).Substring(0, 20);
            string sDisplayText2 = String.Format("{0,-20}", GlobalFunctions.strIdleDisplayText2).Substring(0, 20);
            ShowDisplayMessage(sDisplayText1 + sDisplayText2);
            ApplyLoginUserSettings();
            CalcNetTotal();
            //btnSave.Visible = true;
            EnableSaving(true);
            GlobalFunctions.dcmCurrentBillAmount = lblGrandAmount.Value;
            chkPrintWhileSaving.Checked = GlobalFunctions.blnPrintWhileSavingSales;
        }
        private void ApplyLoginUserSettings()
        {
            if (GlobalFunctions.LoginUserID != (int)ENLoginUser.Admin && GlobalFunctions.LoginUserID != (int)ENLoginUser.PowerUser)
            {
                btnSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
                btnDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
                dtVoucherDate.Enabled = chkDateLock.Enabled = !GlobalFunctions.blnUsrDateLock;
                if (GlobalFunctions.blnAdminVerificationForEditPOSInvoice || GlobalFunctions.blnUsrLockVoucherNo)
                { txtVoucherNo.Enabled = false; }
                if (GlobalFunctions.blnAddnlDiscount)
                {
                    txtAddDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                    lblAddDiscCap.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                    txtAddDisc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                }
            }

        }
        public void GetSeqNo(string sVno)
        {
            int iSalesTypeID = btnSalesType.Tag == null ? 0 : btnSalesType.Tag.ToString().ToInt32();
            int iDepoID = btnDepo.Tag == null ? 0 : btnDepo.Tag.ToString().ToInt32();

            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.POS, iSalesTypeID, iDepoID, sVno, GlobalFunctions.CurrentFiscalPeriodID);

        }
        private void RestoreColumnWidth()
        {
            if (Properties.Settings.Default.POS_NO > 0)
                dgItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (Properties.Settings.Default.POS_NO > 0)
                dgItems.Columns[colslno.Name].Width = Properties.Settings.Default.POS_NO;

            if (Properties.Settings.Default.POS_CODE > 0)
                dgItems.Columns[colpcode.Name].Width = Properties.Settings.Default.POS_CODE;

            if (Properties.Settings.Default.POS_NAME > 0)
                dgItems.Columns[colpname.Name].Width = Properties.Settings.Default.POS_NAME;

            if (Properties.Settings.Default.POS_QTY > 0)
                dgItems.Columns[colQty.Name].Width = Properties.Settings.Default.POS_QTY;

            if (Properties.Settings.Default.POS_RATE > 0)
                dgItems.Columns[colRate.Name].Width = Properties.Settings.Default.POS_RATE;

            if (Properties.Settings.Default.POS_DISCOUNT > 0)
                dgItems.Columns[colDiscount.Name].Width = Properties.Settings.Default.POS_DISCOUNT;

            if (Properties.Settings.Default.POS_AMOUNT > 0)
                dgItems.Columns[colNetAmount.Name].Width = Properties.Settings.Default.POS_AMOUNT;

            if (Properties.Settings.Default.POS_USERTYPE1 > 0)
                dgItems.Columns[colUserType.Name].Width = Properties.Settings.Default.POS_USERTYPE1;


        }
        private void SaveColumnWidth()
        {
            Properties.Settings.Default.POS_NO = dgItems.Columns[colslno.Name].Width;
            Properties.Settings.Default.POS_CODE = dgItems.Columns[colpcode.Name].Width;
            Properties.Settings.Default.POS_NAME = dgItems.Columns[colpname.Name].Width;
            Properties.Settings.Default.POS_QTY = dgItems.Columns[colQty.Name].Width;
            Properties.Settings.Default.POS_RATE = dgItems.Columns[colRate.Name].Width;
            Properties.Settings.Default.POS_AMOUNT = dgItems.Columns[colNetAmount.Name].Width;
            Properties.Settings.Default.POS_DISCOUNT = dgItems.Columns[colDiscount.Name].Width;
            Properties.Settings.Default.POS_USERTYPE1 = dgItems.Columns[colUserType.Name].Width;
            Properties.Settings.Default.Save();
        }
        private bool ValidateSave()
        {
            if (txtVoucherNo.Text.Trim() == "")
            {
                errPvdr.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberCannotBeBlank);
                txtVoucherNo.Focus();
                return false;
            }
            if (btnCustomer.Tag == null)
            {
                errPvdr.SetError(btnCustomer, MessageKeys.MsgCustomerMustBeSelected);
                atMessageBox.Show(MessageKeys.MsgCustomerMustBeSelected);
                return false;
            }
            if (btnDepo.Tag == null)
            {
                errPvdr.SetError(btnDepo, MessageKeys.MsgDepoMustbeSelected);
                atMessageBox.Show(MessageKeys.MsgDepoMustbeSelected);
                return false;
            }
            if (GlobalFunctions.blnMultiCurrency)
            {
                if (btnCurrency.Tag == null)
                {
                    errPvdr.SetError(btnCurrency, MessageKeys.MsgCurrencyMustBeSelected);
                    atMessageBox.Show(MessageKeys.MsgCurrencyMustBeSelected);
                    return false;
                }
            }
            if (btnSalesMan.Tag == null)
            {
                errPvdr.SetError(btnSalesMan, MessageKeys.MsgSalesManMustBeSelected);
                atMessageBox.Show(MessageKeys.MsgSalesManMustBeSelected);
                return false;
            }
            if (GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && entPOSHdr.FK_SalesmanID != null
                && entPOSHdr.FK_SalesmanID != GlobalFunctions.iLoginSalesManID && btnSave.Text == MessageKeys.MsgUpdate)
            {
                atMessageBox.Show(MessageKeys.MsgYouDoNotHaveThePrivilegeForEditingOtherSalesmansVoucher);
                return false;
            }
            if (btnSalesType.Tag == null)
            {
                errPvdr.SetError(btnSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                atMessageBox.Show(MessageKeys.MsgSalesTypeMustbBeSelected);
                return false;
            }
            if (GlobalFunctions.entPOSDtls.Count == 0)
            {
                errPvdr.SetError(btnSalesType, MessageKeys.MsgAtleastOneRowMustBeEntered);
                return false;
            }
            if (GlobalFunctions.dcmUserDiscountPercentage != 0)
            {
                if (txtAddDiscPerc.Value > GlobalFunctions.dcmUserDiscountPercentage)
                {
                    errPvdr.SetError(txtAddDiscPerc, MessageKeys.MsgDiscountPercMustBeLessThan + GlobalFunctions.dcmUserDiscountPercentage + MessageKeys.MsgForThisUser);
                    txtAddDiscPerc.Value = 0;
                    txtAddDisc.Value = 0;
                    SplitAdditionalDiscount(false);
                    return false;
                }
            }
            bool isRefernceFound = false;
            if (!NewRecord && !ANICommon.ValidateReferences(sqlHelper, ENMVMTTransactionType.POS, entPOSHdr.id, out isRefernceFound))
                return false;
            if (!NewRecord && isRefernceFound && entPOSHdr.FK_CashAccountID != btnCustomer.Tag.ToInt32())
            {
                atMessageBox.Show("Reference exists, Party cannot be changed"); return false;
            }
            foreach (DataGridViewRow drow in dgItems.Rows)
            {
                POSDTL posdtl = (POSDTL)drow.DataBoundItem;
                if (posdtl != null && posdtl.FK_ProductID != null)
                {
                    try
                    {
                        aniHelper.ValidateSalesRate(db, posdtl, 1);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message != "")
                        {
                            atMessageBox.Show(ex.Message);
                            //drow.ErrorText = ex.Message;
                            dgItems.CurrentCell = drow.Cells[colRate.Name];
                            return false;
                        }
                    }
                    if ((posdtl.Qty ?? 0) == 0 && (posdtl.FreeQty ?? 0) == 0)
                    {
                        atMessageBox.Show("Qty must be greater than 0");
                        dgItems.CurrentCell = drow.Cells[colQty.Name];
                        return false;
                    }
                    if (GlobalFunctions.blnEInvoicingPhase2)
                    {
                        if (posdtl.Qty < 0)
                        {
                            atMessageBox.Show("Qty must be greater than 0");
                            //drow.ErrorText = ex.Message;
                            dgItems.CurrentCell = drow.Cells[colQty.Name];
                            return false;
                        }
                        else if(posdtl.Rate < 0 || posdtl.GrossAmount < 0 || posdtl.AddnlDiscount < 0 ||
                            posdtl.SlabDiscount < 0 || posdtl.SpcialDiscount < 0 || posdtl.Discount2 <0 ||
                            posdtl.VATAmount < 0 || posdtl.NetAmount <0)
                        {
                            atMessageBox.Show("Amount must be greater than 0");
                            return false;
                        }
                    }
                    try
                    {
                        decimal? dcmOldQty = 0;
                        if (!NewRecord)
                        {
                            using (atACCContextEntities db2 = atContext.CreateContext())
                            {
                                var OldDTL = db2.POSDTLs.Where(x => x.id == posdtl.id).SingleOrDefault();
                                if (OldDTL != null)
                                {
                                    decimal? dcmCF = db2.ProductUnits.Where(x => x.FK_ProductID == OldDTL.FK_ProductID
                                       && x.id == OldDTL.FK_UnitID).Select(X => X.CF).SingleOrDefault();
                                    if (dcmCF == 0) { dcmCF = 1; }
                                    dcmOldQty = ((OldDTL.Qty == null ? 0 : OldDTL.Qty)
                                           + (OldDTL.FreeQty == null ? 0 : OldDTL.FreeQty)) * (dcmCF == null ? 1 : dcmCF);

                                }
                            }
                        }
                        aniHelper.ValidateNegetiveStock(posdtl, NewRecord, btnDepo.Tag.ToString().ToInt32(), dcmOldQty);

                    }
                    catch (Exception ex)
                    {
                        if (ex.Message != "")
                        {

                            //MessageBox.Show(ex.Message);
                            dgItems.CurrentCell = drow.Cells[colQty.Name];
                            return false;
                        }
                    }
                }
            }
            if (!NewRecord)
            {
                foreach (POSDTL item in GlobalFunctions.entPOSDtls.Where(x => x.id != 0 && x.EntityState != EntityState.Detached).ToList())
                {
                    if(!db.POSDTLs.Any(x=> x.id == item.id))
                    {
                        atMessageBox.Show("Data updated from other system, Please reload.");
                        return false;
                    }
                }                
            }
            return true;
        }
        private void RefreshProductDetailsPanel()
        {
            if (pnlProductDetails.Visible)
            {
                POSDTL posDTL = getCurrent();
                if (posDTL != null)
                {
                    lblPurchaseRate.Value = aniHelper.SelectRateFromProduct(posDTL, db, ENMVMTTransactionType.Purchase, (btnCustomer.Tag == null ? 0 : btnCustomer.Tag.ToInt32())).ToDecimal();
                    lblMinSalesRate.Value = aniHelper.GetDefaultRate(db, posDTL.FK_ProductID ?? 0).MinimumSalesRate.ToDecimal();
                    lblMinSalesRateProfit.Value = posDTL.Rate.ToDecimal() - lblMinSalesRate.Value;
                }
            }
            RefreshSalesman();
        }
        public void ApplyPromotion(POSDTL posDTL)
        {
            //DateTime dtDate = dtVoucherDate.Value.Date;
            //PromotionProductDTL promotion = (from phdr in db.PromotionHDRs
            //                                 join pdtl in db.PromotionProductDTLs on phdr.id equals pdtl.FK_PromotionHDRID
            //                                 where dtDate >= phdr.StartDate && dtDate <= phdr.EndDate
            //                                     && pdtl.FK_ProductID == posDTL.FK_ProductID
            //                                     && (posDTL.Qty + (posDTL.FreeQty ?? 0)) >= pdtl.FromQty
            //                                     && (posDTL.Qty + (posDTL.FreeQty ?? 0)) <= pdtl.ToQty
            //                                 select pdtl).FirstOrDefault();

            //posDTL.DiscountPerc = promotion != null ? promotion.DiscountPerc : 0;
            //posDTL.Amount = (posDTL.Qty * posDTL.Rate);
            ////Using Disc Rate
            //if (promotion != null && (promotion.DiscountRate ?? 0) != 0 && (posDTL.Amount ?? 0) != 0)
            //{
            //    if (posDTL.Rate - promotion.DiscountRate < 0)
            //    {
            //        posDTL.Rate = promotion.DiscountRate;
            //        posDTL.Amount = (posDTL.Qty * posDTL.Rate);
            //        posDTL.SpcialDiscount = posDTL.DiscountPerc = 0;
            //    }
            //    else
            //    {
            //        if (GlobalFunctions.blnInclusiveRateInSales)
            //        {
            //            decimal? dcDiscNetAmount = posDTL.Qty * promotion.DiscountRate;
            //            int iProductID = posDTL.FK_ProductID.ToInt32();
            //            Slab vatSlab = (from slab in db.Slabs
            //                            join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
            //                            where (EntityFunctions.TruncateTime(dtVoucherDate.Value) >= EntityFunctions.TruncateTime(slab.StartDate) && 
            //                                 EntityFunctions.TruncateTime(dtVoucherDate.Value) <= EntityFunctions.TruncateTime(slab.EndDate))
            //                                 && prdSlab.FK_ProductID == iProductID
            //                                 && prdSlab.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales
            //                                 && slab.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT
            //                            select slab).FirstOrDefault();

            //            decimal? dcVATRate = vatSlab == null ? 0 : vatSlab.Value;
            //            decimal? dcVATFrac = 1 + dcVATRate / 100;
            //            posDTL.SpcialDiscount = (posDTL.Amount * dcVATFrac - dcDiscNetAmount) / dcVATFrac;
            //            posDTL.DiscountPerc = posDTL.SpcialDiscount * 100 / posDTL.Amount;
            //        }
            //        else
            //        {
            //            posDTL.SpcialDiscount = ((posDTL.Rate - promotion.DiscountRate) * posDTL.Qty);
            //            posDTL.DiscountPerc = posDTL.SpcialDiscount * 100 / posDTL.Amount;
            //        }
            //    }

            //}
            //else
            //{
            //    posDTL.SpcialDiscount = posDTL.Amount.ToDecimal() * posDTL.DiscountPerc.ToDecimal() / 100;
            //}
            //posDTL.FK_PromotionHDRID = promotion != null ? promotion.FK_PromotionHDRID : null;
            //tmrHolded.Enabled = true;
            //lblHoldMsg.Visible = true;
            //lblHoldMsg.Text = promotion != null ? "Promotion Discount!" : "";
        }
        private void RefreshSalesman()
        {
            POSDTL posDTL = getCurrent();
            if (posDTL != null)
            {
                lbluser.Text = entSalesMans.Where(x => x.id == (posDTL.FK_SalesManID ?? btnSalesMan.Tag.ToInt32())).FirstOrDefault().Name;
            }
        }
        private void EnableSaving(bool blnEnable)
        {
            btnSave.Enabled = blnEnable;
            btnCashPay.Enabled = blnEnable;
            btnCardPay.Enabled = blnEnable;
            blnEnableSaving = blnEnable;
        }
        private bool SaveData(EnSaveType saveType)
        {
            try
            {
                if (GlobalFunctions.blnEnableSalesmanCommissionInSales)
                {
                    foreach (POSDTL posDTL in GlobalFunctions.entPOSDtls)
                    {
                        posDTL.FK_SalesManID = posDTL.FK_SalesManID ?? btnSalesMan.Tag.ToInt32();
                        int SalesmanID = posDTL.FK_SalesManID.ToInt32();
                        posDTL.SalesmanCommision = aniHelper.CalculateSalesmanCommission(db, SalesmanID, dtVoucherDate.Value, lblGrandAmount.Value);
                    }
                    TotalSalesmanCommissionValue = GlobalFunctions.entPOSDtls.Sum(x => (x.SalesmanCommision ?? 0));
                }
                else
                {
                    TotalSalesmanCommissionValue = 0;
                }

                if (blnPartyUnderCashInHand) // Remove cash payment in case of cash account from payments entity
                {
                    POSPayment _cashPayment = entPOSPayments.Where(x => x.isCash == true).SingleOrDefault();
                    if (_cashPayment != null)
                    {
                        entPOSPayments.Remove(_cashPayment);
                    }
                }
                if (!NewRecord)
                {
                    if (entPOSHdr.LocationID != GlobalFunctions.LoginLocationID)
                    {
                        atMessageBox.Show("You can't save transactions of other branch!");
                        return false;
                    }
                    if (saveType == EnSaveType.Hold && !lblHoldStatus.Visible)
                    {
                        atMessageBox.Show(MessageKeys.MsgCannotHoldAnInvoiceWhichIsAlreadySaved);
                        return false;
                    }
                    if (!lblHoldStatus.Visible && aniHelper.IsEditLocked(ENMVMTTransactionType.POS, dtVoucherDate.Value, entPOSHdr.id))
                    {
                        atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                        return false;
                    }
                }
                EnableSaving(false);
                if (!ValidateSave()) { EnableSaving(true); return false; }

                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entPOSHdr = new POSHDR();
                    dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
                    if (!dtVoucherDate.Enabled)
                        dtVoucherDate.Value = DateTime.Now;
                    if (saveType == EnSaveType.Hold)
                        GetHoldVoucherNo();
                    else
                        GetSeqNo(txtVoucherNo.Text);
                }
                else if (lblHoldStatus.Visible && saveType != EnSaveType.Hold)  // Retrieve
                {
                    UpdateHoldVoucherNo();
                }

                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entPOSHdr.Sanctioned = true;
                    if (saveType != EnSaveType.Hold)
                    {
                        PostVoucher();
                        entPOSHdr.FK_VoucherHdrID = entVoucherHdr.id;
                        if (entPOSPayments.Count() > 0)
                        {
                            entPOSHdr.FK_PaymentHDRID = entVoucherHdrPayment.id;
                        }
                        if (TotalSalesmanCommissionValue != 0)
                        {
                            entPOSHdr.FK_SalesmanCommissionVoucherHDRID = entVoucherHdrSalesmanCommission.id;
                        }
                        if (CardCommissionValue != 0)
                        {
                            entPOSHdr.FK_CardCommissionVoucherHDRID = entVoucherHdrCardCommission.id;
                        }
                    }
                }
                else
                {
                    entPOSHdr.Sanctioned = false;
                }
                #endregion
                #region Saving POS  Hdr Entity
                entPOSHdr.ContextID = iContextID;
                entPOSHdr.LocationID = GlobalFunctions.LoginLocationID;
                entPOSHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entPOSHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entPOSHdr.VoucherNo = txtVoucherNo.Text;
                entPOSHdr.VoucherDate = dtVoucherDate.Value;
                entPOSHdr.FK_DepoBranchID = btnDepo.Tag.ToString().ToInt32();
                entPOSHdr.GrandTotal = lblGrandAmount.Value;
                entPOSHdr.AddnlRoundoff = txtAddnlRoundoff.Value;
                entPOSHdr.FK_CashAccountID = btnCustomer.Tag.ToString2().ToInt32();
                entPOSHdr.FK_SalesType = btnSalesType.Tag.ToString2().ToInt32();
                entPOSHdr.FK_Table = btnTable.Tag == null ? null : (int?)btnTable.Tag;
                entPOSHdr.FK_SalesAccountID = iDefaultSalesAccount;
                entPOSHdr.FK_CurrencyHdrID = btnCurrency.Tag.ToInt32();
                entPOSHdr.ExRate = dcmExRate;
                entPOSHdr.DueDays = 0;
                entPOSHdr.PartysName = txtPartyName.Text;
                entPOSHdr.AddnlDiscount = txtAddDisc.Value;
                entPOSHdr.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entPOSHdr.Roundoff = lblRoundoff.Value;
                entPOSHdr.FK_SalesmanID = btnSalesMan.Tag.ToString().ToInt32();
                entPOSHdr.MobileNumber = txtMobileNo.Text;
                entPOSHdr.Remarks = txtRemarks.Text;
                entPOSHdr.CashPaid = dcmActualTendered;
                entPOSHdr.RecordStatus = false;
                entPOSHdr.RoundNo = GlobalFunctions2.iRoundDecimals;
                if (saveType == EnSaveType.Hold)
                {
                    entPOSHdr.HoldStatus = true;
                }
                else
                {
                    entPOSHdr.HoldStatus = false;
                }
                if (NewRecord)
                {
                    db.POSHDRs.AddObject(entPOSHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPOSHdr, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldPOSDTL.Select(x => new { id = x.id });
                var a2 = GlobalFunctions.entPOSDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    POSDTL delItem = entOldPOSDTL.Where(x => x.id == deletedItem.id).First();
                    db.POSDTLs.DeleteObject(delItem);
                    aniHelper.DeleteInventory(ref db, transType, entPOSHdr, delItem);
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.POS, entPOSHdr, delItem);
                    }
                }
                #endregion                
                #region Adding or Updating SalesDTLs
                int iRowNo = -1;
                foreach (POSDTL posDTL in GlobalFunctions.entPOSDtls)
                {
                    if (posDTL.FK_ProductID != null)
                    {
                        posDTL.FK_POSHDRID = entPOSHdr.id;
                        posDTL.ContextID = iContextID;
                        posDTL.LocationID = GlobalFunctions.LoginLocationID;
                        posDTL.LoginUserID = GlobalFunctions.LoginUserID;

                        if (db.POSDTLs.Count(x => x.id == posDTL.id) == 0)
                        {
                            if (GlobalFunctions.blnAutoBundleCreation && posDTL.id == 0)
                            {
                                posDTL.id = iRowNo;
                            }
                            db.POSDTLs.AddObject(posDTL);
                            aniHelper.SaveInventory(ref db, transType, entPOSHdr, posDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(posDTL, System.Data.EntityState.Modified);
                            aniHelper.UpdateInventory(ref db, transType, entPOSHdr, posDTL);
                        }

                        if (GlobalFunctions.blnAutoBundleCreation)
                        {
                            POSDTL oldPOSDTL = entOldPOSDTL.Where(x => x.id == posDTL.id).SingleOrDefault();
                            bundlingClass.SaveBundle(db, ENMVMTTransactionType.POS, entPOSHdr, posDTL, oldPOSDTL, iRowNo--);
                        }
                    }
                }
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = GlobalFunctions.entPOSDtls.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entPOSHdr.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.POS);
                }
                #endregion
                #region Removing Deleted Payments
                var p1 = entOldPOSPayments.Select(x => new { id = x.id });
                var p2 = entPOSPayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    POSPayment delItPay = entOldPOSPayments.Where(x => x.id == deletedItem.id).First();
                    db.POSPayments.DeleteObject(delItPay);
                }
                #endregion
                #region Adding or Updating Payments
                foreach (POSPayment posPayment in entPOSPayments)
                {
                    posPayment.FK_POSHDRID = entPOSHdr.id;
                    if (db.POSPayments.Where(x => x.id == posPayment.id).ToList().Count == 0)
                    {
                        db.POSPayments.AddObject(posPayment);

                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(posPayment, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldPOSAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entPOSAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    POSAnalysisDTL andelItem = entOldPOSAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.POSAnalysisDTLs.DeleteObject(andelItem);
                    entPOSAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (POSAnalysisDTL anlysisdtl in entPOSAnalysisDTLs)
                {
                    anlysisdtl.FK_POSHDRID = entPOSHdr.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.POSAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.POSAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region LoyaltyTransactions
                if (entLoyaltyTransaction != null && GlobalFunctions.blnEnableLoyaltyCard)
                {

                    int? iBalance = entLoyaltyTransaction.Balance;
                    int? iLoyaltyCardID = entLoyaltyTransaction.FK_LoyaltyCardID;
                    int? iFK_LoyaltyCustomerID = entLoyaltyTransaction.FK_LoyaltyCustomerID;
                    decimal? dcmLoyaltyDiscount = entLoyaltyTransaction.LoyaltyDiscount;
                    int? iPoint = entLoyaltyTransaction.Point;
                    DateTime? dtPointExpiryDate = entLoyaltyTransaction.PointExpiryDate;
                    int? iPreviousPoint = entLoyaltyTransaction.PreviousPoint;
                    int? iRedemption = entLoyaltyTransaction.Redemption;

                    if (db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                    && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                    && x.VType == "POS").Any())
                    {
                        entLoyaltyTransaction = db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                      && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                      && x.VType == "POS").FirstOrDefault();
                        if (entLoyaltyTransaction != null)
                        {
                            entLoyaltyTransaction.Balance = iBalance;
                            entLoyaltyTransaction.FK_LoyaltyCardID = iLoyaltyCardID;
                            entLoyaltyTransaction.FK_LoyaltyCustomerID = iFK_LoyaltyCustomerID;
                            entLoyaltyTransaction.LoyaltyDiscount = dcmLoyaltyDiscount;
                            entLoyaltyTransaction.Point = iPoint;
                            entLoyaltyTransaction.PointExpiryDate = dtPointExpiryDate;
                            entLoyaltyTransaction.Redemption = iRedemption;
                            entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                            entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_POSView;
                            db.ObjectStateManager.ChangeObjectState(entLoyaltyTransaction, System.Data.EntityState.Modified);
                        }
                    }
                    else
                    {
                        entLoyaltyTransaction = new LoyaltyTransaction();
                        entLoyaltyTransaction.Balance = iBalance;
                        entLoyaltyTransaction.FK_LoyaltyCardID = iLoyaltyCardID;
                        entLoyaltyTransaction.FK_LoyaltyCustomerID = iFK_LoyaltyCustomerID;
                        entLoyaltyTransaction.LoyaltyDiscount = dcmLoyaltyDiscount;
                        entLoyaltyTransaction.Point = iPoint;
                        entLoyaltyTransaction.PointExpiryDate = dtPointExpiryDate;
                        entLoyaltyTransaction.Redemption = iRedemption;

                        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                        entLoyaltyTransaction.VNo = txtVoucherNo.Text;
                        entLoyaltyTransaction.VType = "POS";
                        entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_POSView;
                        entLoyaltyTransaction.LocationID = GlobalFunctions.LoginLocationID;
                        entLoyaltyTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                        entLoyaltyTransaction.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                        db.LoyaltyTransactions.AddObject(entLoyaltyTransaction);
                    }
                }
                #endregion
                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
                {
                    entDiscountVoucherTransaction.ContextID = iContextID;
                    entDiscountVoucherTransaction.LocationID = GlobalFunctions.LoginLocationID;
                    entDiscountVoucherTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                    entDiscountVoucherTransaction.FK_TransactionTypeID = (int)ENMVMTTransactionType.POS;
                    entDiscountVoucherTransaction.VoucherNo = entPOSHdr.VoucherNo;
                    entDiscountVoucherTransaction.FK_DiscountVoucherID = ctrlDiscountVoucher.DiscountVoucherID;
                    entDiscountVoucherTransaction.Value = ctrlDiscountVoucher.Discount * -1;

                    if (NewRecord || !db.DiscountVoucherTransactions.Any(x => x.id == entDiscountVoucherTransaction.id))
                    {
                        db.DiscountVoucherTransactions.AddObject(entDiscountVoucherTransaction);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entDiscountVoucherTransaction, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.POS, entPOSHdr.id);
                }
                #endregion
                #region E-Invoice
                bool isB2B = false;
                EInvoiceHDR invHdr = null;
                if (GlobalFunctions.blnEInvoicingPhase2 && saveType != EnSaveType.Hold)
                {
                    isB2B = btnSalesType.Text.Contains("B2B");
                    string sInvType = "388";
                    string sInvSubType = btnSalesType.Text.Contains("Export") ?
                        "0100100" :
                        isB2B ? "0100000" : "0211010";

                    Party party = db.Parties.FirstOrDefault(x => x.FK_Account == entPOSHdr.FK_CashAccountID);

                    PartyDTL partyDtl = null;
                    if (party != null)
                    {
                        partyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == party.id);
                    }
                    if (isB2B && (partyDtl == null ? "" : partyDtl.Tax2No) == "")
                    {
                        throw new Exception("Party VAT No not set. Cannot save.");
                    }
                    if (isB2B && partyDtl.Tax2No.Trim().Length != 15)
                    {
                        throw new Exception("Party VAT No is not valid");
                    }
                    invHdr = new EInvoiceHDR
                    {
                        VoucherNo = entPOSHdr.VoucherNo,
                        InvoiceType = sInvType,
                        InvoiceSubType = sInvSubType,
                        VoucherDate = dtVoucherDate.Value,
                        SellerRegistrationName = GlobalFunctions.sCompanyName.ToXStr(),
                        SellerVATNo = GlobalFunctions.sCompanyVATNumber,
                        SellerBuildingNo = GlobalFunctions.sCompanyAddress2.ToXStr(),
                        SellerStreetName = GlobalFunctions.sCompanyAddress3.ToXStr(),
                        SellerCityName = GlobalFunctions.sCompanyCity.ToXStr(),
                        SellerCitySubDivisionName = GlobalFunctions.sCompanyDistrict.ToXStr(),
                        SellerCountrySubentity = GlobalFunctions.sCompanyState.ToXStr(),
                        SellerPlotIdentification = "",
                        SellerPostalZone = GlobalFunctions.sCompanyPostalCode,
                        BuyerContactName = (party == null ? btnCustomer.Text : party.Name).ToXStr(),
                        BuyerBuildingNo = (partyDtl == null ? "" : partyDtl.Address1).ToXStr(),
                        BuyerStreetName = (partyDtl == null ? "" : partyDtl.Address2).ToXStr(),
                        BuyerAddStreetName = "",
                        BuyerCityName = (partyDtl == null ? "" : partyDtl.City).ToXStr(),
                        BuyerDistrictName = (partyDtl == null ? "" : partyDtl.State).ToXStr(),
                        BuyerCountryName = (partyDtl == null ? "" : partyDtl.Country).ToXStr(),
                        BuyerCitySubDivisionName = "",
                        BuyerPlotIdentification = "",
                        BuyerPostalZone = partyDtl == null ? "" : partyDtl.PostalCode,
                        BuyerVATNo = partyDtl == null ? "" : partyDtl.Tax2No,
                        PaymentMeansCode = "10",
                        FromVoucherNo = sResubmitVoucherNo == "" ? null : sResubmitVoucherNo
                    };
                    db.EInvoiceHDRs.AddObject(invHdr);

                    foreach (POSDTL posDTL in bindDTL.List)
                    {
                        if (posDTL.FK_ProductID != null)
                        {
                            EInvoiceDTL invDtl = new EInvoiceDTL
                            {
                                VoucherNo = invHdr.VoucherNo,
                                ProductName = posDTL.ProductName.ToXStr(),
                                Qty = posDTL.Qty ?? 0,
                                Rate = posDTL.Rate ?? 0,
                                Discount = posDTL.SpcialDiscount ?? 0 + posDTL.AddnlDiscount ?? 0 + posDTL.SlabDiscount ?? 0,
                                Vat = posDTL.VATAmount ?? 0,
                                Net = posDTL.NetAmount ?? 0
                            };
                            db.EInvoiceDTLs.AddObject(invDtl);
                        }
                    }

                    if (sResubmitVoucherNo != "")
                    {
                        EInvoiceHDR invoiceHDR = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == sResubmitVoucherNo);
                        invoiceHDR.ACstate = "RESUBMITTED";
                        invoiceHDR.ToVoucherNo = entPOSHdr.VoucherNo;
                    }
                }
                #endregion
                db.SaveChanges();
                if (!blnPartyUnderCashInHand)
                    aniHelper.UpdatePartyBalanceInTransactionHDR(transType, entPOSHdr.id);
                #region Bundling Productrates
                if (GlobalFunctions.blnAutoBundleCreation)
                {
                    db = atContext.CreateContext();
                    foreach (BundlingTransaction bt in bundlingClass.bundlingTransactions)
                    {
                        if (bt.IsDelete)
                        {
                            bundlingClass.DeleteProductRates(db, bt.entBundlingHDR, bt.entBundlingDTLs);
                        }
                        else
                        {
                            bundlingClass.SaveProductRates(db, bt.NewRecord, bt.entBundlingHDR, bt.entBundlingDTLs, bt.entOldBundlingHDR, bt.entOldBundlingDTLs);
                        }
                    }
                    db.SaveChanges();
                }
                #endregion
                if (NewRecord)
                {
                    _Vouchers.Insert(0, new UpDownData() { id = entPOSHdr.id, Value = txtVoucherNo.Text });
                    txtVoucherNo.DataSource = _Vouchers;
                    if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                }
                #region Add To Product Rates
                if (saveType != EnSaveType.Hold)
                {

                    db = atContext.CreateContext();
                    if (!NewRecord)
                    {
                        aniHelper.RevertPreviousQty(ref db, iContextID, entPOSHdr.id, ENMVMTTransactionType.POS);
                        foreach (var deletedItem in deletedItems)
                        {
                            aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entPOSHdr.id, deletedItem.id, ENMVMTTransactionType.POS);
                        }
                    }
                    int i = 1;
                    foreach (POSDTL posDTL in GlobalFunctions.entPOSDtls)
                    {
                        if (posDTL.FK_ProductID != null)
                        {
                            IInventoryDTL2 inventoryDtl = (IInventoryDTL2)posDTL;
                            aniHelper.CreateNewBarcode(i, ref db, entPOSHdr, inventoryDtl, ENMVMTTransactionType.POS);
                        }
                        i++;
                    }
                    db.SaveChanges();

                }
                #endregion
                if (GlobalFunctions.blnEInvoicingPhase2 && saveType != EnSaveType.Hold)
                {

                    ANICommon.SignInvoiceZATCA(sqlHelper, txtVoucherNo.Text, invHdr.id);

                    if (isB2B)
                    {
                        if (!ANICommon.SubmitInvoiceZATCA(sqlHelper, txtVoucherNo.Text))
                        {
                            ReLoadData(txtVoucherNo.Text);
                            CancelInvoice();
                        }
                    }
                    else
                    {
                        ANICommon.SubmitInvoiceZATCAAsync(sqlHelper, txtVoucherNo.Text);
                    }
                }
                tmrHolded.Enabled = true;
                lblHoldMsg.Visible = true;
                if (saveType == EnSaveType.Hold)
                {
                    //atMessageBox.Show(MessageKeys.MsgVoucherHolded);
                    lblHoldMsg.Text = MessageKeys.MsgVoucherHolded;
                }
                else
                {
                    // atMessageBox.Show(MessageKeys.MsgVoucherSaved); 
                    lblHoldMsg.Text = MessageKeys.MsgVoucherSaved;
                    if (GlobalFunctions.blnDataSync) { GlobalFunctions.AddToDataSync(entPOSHdr.id, "POS"); }
                }
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("POS"); }
            }
            catch (UpdateException updEx)
            {
                try
                {
                    db.DetachAllEntities();
                    if (updEx.InnerException != null)
                    {
                        if (iRetryCount > 100)
                        {
                            ExceptionManager.Publish(updEx);
                            atMessageBox.Show(updEx.Message);
                            atMessageBox.Show(updEx.InnerException.Message);
                            return false;
                        }

                        if (updEx.InnerException.Message.Contains("UC_POSVoucherNo"))
                        {
                            iRetryCount = iRetryCount + 1;
                            return SaveData(saveType);
                        }
                    }
                }
                catch (Exception ex2)
                {
                    ExceptionManager.Publish(ex2);
                    atMessageBox.Show(ex2.Message);
                    atMessageBox.Show(ex2.InnerException.Message);
                    return false;
                }

                ExceptionManager.Publish(updEx);
                atMessageBox.Show(updEx.Message);
                atMessageBox.Show(updEx.InnerException.Message);
                return false;
            }
            catch (Exception ex)
            {
                try
                {
                    db.DetachAllEntities();
                    ExceptionManager.Publish(ex);
                    atMessageBox.Show(ex.Message);
                    return false;
                }
                catch (Exception ex2)
                {
                    ExceptionManager.Publish(ex2);
                    atMessageBox.Show(ex2.Message);
                    return false;
                }
            }
            return true;

        }
        private void DeleteInvoice()
        {
            int hdrid = entPOSHdr.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.POS, hdrid);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.POS);
            UpDownData _currentUpDown = _Vouchers.Where(x => x.id == entPOSHdr.id).FirstOrDefault();
            _Vouchers.Remove(_currentUpDown);
            foreach (POSDTL posDTL in GlobalFunctions.entPOSDtls)
            {
                if (posDTL.FK_ProductID != null)
                {
                    db.POSDTLs.DeleteObject(posDTL);
                    aniHelper.DeleteInventory(ref db, transType, entPOSHdr, posDTL);
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.POS, entPOSHdr, posDTL);
                    }
                }
            }
            if (GlobalFunctions.blnAutoBundleCreation)
            {
                foreach (BundlingTransaction bt in bundlingClass.bundlingTransactions)
                {
                    if (bt.IsDelete)
                    {
                        bundlingClass.DeleteProductRates(db, bt.entBundlingHDR, bt.entBundlingDTLs);
                    }
                }
            }
            foreach (POSPayment posPayment in entPOSPayments)
            {
                db.POSPayments.DeleteObject(posPayment);
            }
            foreach (POSAnalysisDTL posAnalysis in entPOSAnalysisDTLs)
            {
                db.POSAnalysisDTLs.DeleteObject(posAnalysis);
            }
            aniHelper.DeleteVoucher(entPOSHdr.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_SalesmanCommissionVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_CardCommissionVoucherHDRID, ref db);
            if (entLoyaltyTransaction != null)
            {
                db.LoyaltyTransactions.DeleteObject(entLoyaltyTransaction);
            }
            #region Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && entDiscountVoucherTransaction.id != 0)
            {
                db.DiscountVoucherTransactions.DeleteObject(entDiscountVoucherTransaction);
            }
            #endregion
            db.POSHDRs.DeleteObject(entPOSHdr);
            db.SaveChanges();

        }
        private void CancelInvoice()
        {
            entPOSHdr.Cancelled = true;
            entPOSHdr.RecordStatus = false;
            foreach (POSDTL posDTL in GlobalFunctions.entPOSDtls)
            {
                if (posDTL.FK_ProductID != null)
                    aniHelper.DeleteInventory(ref db, transType, entPOSHdr, posDTL);
                if (GlobalFunctions.blnAutoBundleCreation)
                {
                    bundlingClass.DeleteBundle(db, ENMVMTTransactionType.POS, entPOSHdr, posDTL);
                }
            }
            if (GlobalFunctions.blnAutoBundleCreation)
            {
                foreach (BundlingTransaction bt in bundlingClass.bundlingTransactions)
                {
                    if (bt.IsDelete)
                    {
                        bundlingClass.DeleteProductRates(db, bt.entBundlingHDR, bt.entBundlingDTLs);
                    }
                }
            }
            aniHelper.DeleteVoucher(entPOSHdr.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_SalesmanCommissionVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_CardCommissionVoucherHDRID, ref db);

            db.ObjectStateManager.ChangeObjectState(entPOSHdr, System.Data.EntityState.Modified);
            if (entLoyaltyTransaction != null)
            {
                db.LoyaltyTransactions.DeleteObject(entLoyaltyTransaction);
            }
            #region Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && entDiscountVoucherTransaction.id != 0)
            {
                db.DiscountVoucherTransactions.DeleteObject(entDiscountVoucherTransaction);
            }
            #endregion
            db.SaveChanges();

            if (chkPrintWhileSaving.Checked)
            {
                PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                if (printInvoice.PrintOut("POS", entPOSHdr.id, btnSalesType.Tag.ToString2().ToInt32(), GlobalFunctions.blnPrintPreview))
                {
                    SqlHelper _sqlHelper = new SqlHelper();
                    _sqlHelper.ExecuteNonQuery("update TB_ANI_POSHDR set PrintCount=isnull(PrintCount,0)+1 where id=" + entPOSHdr.id);
                }
            }
            else
            {
                if (Properties.Settings.Default.OpenCashDrawerWhileSave)
                {
                    OpenCashDrawer();
                }
            }
        }
        private bool LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            SetCurrency(iCurrencyID);
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().Value.toInt32();
            iDefaultMultirate = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultMultirate).Single().Value.toInt32();

            //Bank
            iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            entDefaultBank = db.Banks.Where(x => x.id == iDefaultBankAccount).SingleOrDefault();
            if (entDefaultBank == null)
            {
                atMessageBox.Show(MessageKeys.MsgDefaultBankAccountNotSet);

                if (GlobalFunctions.blnIsAdmin)
                {
                    atACC.ANI.Settings.SettingsView view = new Settings.SettingsView((int)ENSettingsTab.Default);
                    if (view.ShowDialog() == DialogResult.OK)
                    {
                        if (!LoadDefaultSettings())
                        {
                            this.Close();
                            return false;
                        }
                    }
                    else
                    {
                        this.Close();
                        return false;
                    }
                }
                else
                {
                    this.Close();
                    return false;
                }
            }
            iDefaultBankAccount = entDefaultBank.FK_AccountID.ToInt32();

            //Bank Online
            iDefaultBankAccountOnline = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBankOnline).Single().Value.toInt32();
            entDefaultBankOnline = db.Banks.Where(x => x.id == iDefaultBankAccountOnline).SingleOrDefault();
            if (entDefaultBankOnline == null)
            {
                iDefaultBankAccountOnline = iDefaultBankAccount;
                //atMessageBox.Show("Default Online Payment Bank Account not Set");
                //if (GlobalFunctions.blnIsAdmin)
                //{
                //    atACC.ANI.Settings.SettingsView view = new Settings.SettingsView((int)ENSettingsTab.Default);
                //    if (view.ShowDialog() == DialogResult.OK)
                //    {
                //        LoadDefaultSettings();
                //    }
                //    else
                //    {
                //        this.Close();
                //        return;
                //    }
                //}
                //else
                //{
                //    this.Close();
                //    return;
                //}
            }
            else
            {
                iDefaultBankAccountOnline = entDefaultBankOnline.FK_AccountID.ToInt32();
            }
            //Salesman
            iDefaultSalesMan = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesMan).Single().Value.toInt32();
            if (iDefaultSalesMan == 0)
            {
                atMessageBox.Show("Default Salesman not set");
                if (GlobalFunctions.blnIsAdmin)
                {
                    atACC.ANI.Settings.SettingsView view = new Settings.SettingsView((int)ENSettingsTab.Default);
                    if (view.ShowDialog() == DialogResult.OK)
                    {
                        LoadDefaultSettings();
                    }
                }
                //this.Close();
                //return;
            }
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
            return true;
        }
        private void ApplyDefaultSettings()
        {
            Branch branch = db.Branches.Where(x => x.id == iDefaultDepo).FirstOrDefault();
            if (branch != null)
            {
                btnDepo.Text = branch.Name;
                btnDepo.Tag = branch.id;
                lbldepo.Text = branch.Name;
                btnDepo.Refresh();
            }
            else
            {
                btnDepo.Text = string.Empty;
                btnDepo.Tag = null;
                lbldepo.Text = btnDepo.Text;
                btnDepo.Refresh();
            }


            AccountLedger customerAccount = db.AccountLedgers.Where(x => x.id == iDefaultCash).FirstOrDefault();
            if (customerAccount != null)
            {
                btnCustomer.Text = customerAccount.LedgerName;
                btnCustomer.Tag = iDefaultCash;
                btnCustomer.Refresh();
            }
            else
            {
                btnCustomer.Text = string.Empty;
                btnCustomer.Tag = null;
                btnCustomer.Refresh();
            }

            MasterValue mvSlabType;
            if (iDefaultSalesType != 0)
            {
                mvSlabType = db.MasterValues.Where(x => x.id == iDefaultSalesType).FirstOrDefault();
            }
            else
            {
                mvSlabType = db.MasterValues.Where(x => x.id == (int)ENMVMTSalesType.None).FirstOrDefault();
            }
            if (mvSlabType != null)
            {
                btnSalesType.Text = mvSlabType.Name;
                btnSalesType.Tag = mvSlabType.id;
                lblsalestype.Text = btnSalesType.Text;
                btnSalesType.Refresh();
            }
            else
            {
                btnSalesType.Text = string.Empty;
                btnSalesType.Tag = null;
                lblsalestype.Text = btnSalesType.Text;
                btnSalesType.Refresh();
            }

            var defaultSalesMan = db.Employees.Where(x => x.id == iDefaultSalesMan).SingleOrDefault();
            if (defaultSalesMan != null)
            {
                btnSalesMan.Text = defaultSalesMan.Name;
                btnSalesMan.Tag = defaultSalesMan.id;
                lbluser.Text = btnSalesMan.Text;
                btnSalesMan.Refresh();
            }
            else
            {
                btnSalesMan.Text = string.Empty;
                btnSalesMan.Tag = null;
                lbluser.Text = btnSalesMan.Text;
                btnSalesMan.Refresh();
            }
            var salesMan = (from login in db.LoginUsers
                            join emp in db.Employees on login.FK_EmployeeID equals emp.id
                            where emp.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan
                            && login.id == GlobalFunctions.LoginUserID
                            select emp
                         ).FirstOrDefault();
            if (salesMan != null)
            {
                btnSalesMan.Text = salesMan.Name;
                btnSalesMan.Tag = salesMan.id;
                lbluser.Text = btnSalesMan.Text;
                btnSalesMan.Refresh();
            }
        }
        private void GetHoldVoucherNo()
        {
            int iLastID = sqlHelper.ExecuteScalar("SELECT IDENT_CURRENT('TB_ANI_POSHDR')").ToInt32();
            txtVoucherNo.Text = "HLD-" + (iLastID + 1).ToString2();
        }
        private void UpdateHoldVoucherNo()
        {
            try
            {
                GetSeqNo("");
                sqlHelper.ExecuteNonQuery("Update TB_ANI_POSHDR Set VoucherNo = '" + txtVoucherNo.Text + "' where id = " + entPOSHdr.id);
            }
            catch (Exception ex)
            {
                if (ex.InnerException.Message.Contains("UC_POSVoucherNo"))
                {
                    UpdateHoldVoucherNo();
                }
                else
                {
                    throw ex;
                }
            }
        }
        private bool FillProductRateBarcode(int iProductRateID)
        {
            POSDTL posDtl = new POSDTL();
            if (posDtl == null) { return false; }

            ProductRates prate = db.ProductRates.Where(x => x.id == iProductRateID).Single();
            Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
            posDtl.ProductCode = p.Code;
            posDtl.ProductName = p.Name;
            posDtl.SlNo = GlobalFunctions.entPOSDtls.Count + 1;
            //  purchaseDtl.FK_ProductRateID = prate.id;
            posDtl.FK_ProductID = prate.FK_ProductID;
            posDtl.FK_BatchID = prate.FK_BatchID;
            posDtl.FK_RateID = prate.FK_RateID;
            posDtl.FK_UnitID = prate.FK_UnitID;
            posDtl.UserType1 = prate.UserType1;
            posDtl.UserType2 = prate.UserType2;
            posDtl.UserType3 = prate.UserType3;
            posDtl.UserType4 = prate.UserType4;
            posDtl.Qty = dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1);
            posDtl.Rate = prate.SalesRate / txtExRate.Value2;
            posDtl.InclusiveRate = posDtl.Rate;
            posDtl.iBarcode = iProductRateID;
            TaxCalculations(posDtl, true, true, false);
            ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == posDtl.FK_ProductID
           && x.id == posDtl.FK_UnitID).SingleOrDefault();
            if (productUnit != null)
            {
                posDtl.UnitName = productUnit.Name;
            }
            else
            {
                posDtl.UnitName = GlobalFunctions.strDefaultCaption;
            }
            bindDTL.Add(posDtl);
            dgItems.Refresh();
            dgItems.FirstDisplayedScrollingRowIndex = dgItems.RowCount - 1;
            CalcNetTotal();
            fnRefreshDisplay(posDtl);
            return true;
        }
        private bool isWeughScaleBarcode(string sBarcode)
        {
            string sWeightWhole = "", sWeightFraction = "", sRateWhole = "", sRateFraction = "";
            decimal dcmQty = 0, dcmAmount = 0;
            string sCheckDigit = "";
            if (_weighScale == null) { return false; }
            if (productForRateFromBarcode != null && sBarcode[0] == '*') { return false; }
            if (_weighScale.POSChar != "")
            {
                if (!(sBarcode.Substring(0, _weighScale.POSChar.Length) == _weighScale.POSChar)) // Check POS Char Found in Barcode
                {
                    return false;
                }
            }

            string spcode = sBarcode.Substring(_weighScale.POSChar.Length, _weighScale.PcodeLength.toInt32());
            Product _product = db.Products.Where(x => x.Code == spcode || x.InterNationalBarcode == spcode).FirstOrDefault();
            if (_product == null) { return false; }
            ProductVRL _productVRL = db.ProductVRLs.Where(x => x.FK_ProductID == _product.id).SingleOrDefault();
            if (_productVRL == null) { return false; }
            if (_productVRL.WeighScaleReadMode == null) { return false; }
            if (_productVRL.IsWeighingScaleProduct == null) { return false; }
            if (_productVRL.IsWeighingScaleProduct.toInt32() == 0) { return false; }
            if (_productVRL.WeighScaleReadMode == (int)ENMVWeighScaleReadMethod.QtyWise)
            {
                if (sBarcode.Length != (_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    + _weighScale.CheckDigit.ToInt32()))
                {
                    return false;
                }
                sWeightWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32(), _weighScale.WheightWholeLength.ToInt32());
                sWeightFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32(), _weighScale.WeightFractionLength.ToInt32());
                sCheckDigit = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32()
                + _weighScale.WeightFractionLength.ToInt32()
                , _weighScale.CheckDigit.ToInt32());
                dcmQty = (sWeightWhole + "." + sWeightFraction).ToDecimal();
                if (dcmQty == 0) { return false; }
                dcmAmount = 0;
            }
            else if (_productVRL.WeighScaleReadMode == (int)ENMVWeighScaleReadMethod.AmountWise)
            {
                if (sBarcode.Length != (_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32() + _weighScale.RateFractionLength.toInt32()
                    + _weighScale.CheckDigit.ToInt32()))
                {
                    return false;
                }
                sRateWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32(), _weighScale.RateWholeLength.toInt32());
                sRateFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32(), _weighScale.RateFractionLength.toInt32());
                sCheckDigit = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                + _weighScale.RateWholeLength.toInt32()
                + _weighScale.RateFractionLength.toInt32(), _weighScale.CheckDigit.ToInt32());
                dcmAmount = (sRateWhole + "." + sRateFraction).ToDecimal();
                if (dcmAmount == 0) { return false; }
                dcmQty = 1;
            }
            else if (_productVRL.WeighScaleReadMode == (int)ENMVWeighScaleReadMethod.AmountAndQty)
            {
                if (sBarcode.Length != (_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32() + _weighScale.RateFractionLength.ToInt32()
                    + _weighScale.CheckDigit.ToInt32()))
                {
                    return false;
                }
                sWeightWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32(), _weighScale.WheightWholeLength.ToInt32());
                sWeightFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32(), _weighScale.WeightFractionLength.ToInt32());
                sRateWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    , _weighScale.RateWholeLength.toInt32());
                sRateFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32(), _weighScale.RateFractionLength.toInt32());
                sCheckDigit = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32()
                + _weighScale.WeightFractionLength.ToInt32()
                + _weighScale.RateWholeLength.toInt32() + _weighScale.RateFractionLength.ToInt32()
                , _weighScale.CheckDigit.ToInt32());
                dcmQty = (sWeightWhole + "." + sWeightFraction).ToDecimal();
                dcmAmount = (sRateWhole + "." + sRateFraction).ToDecimal();
                if (dcmAmount == 0 && dcmQty == 0) { return false; }
            }
            if (sCheckDigit.Length != _weighScale.CheckDigit.ToInt32())
            {
                return false;
            }
            AddWeighScaleProduct(_product, dcmQty, dcmAmount, _productVRL.WeighScaleReadMode.toInt32());
            return true;


        }
        private DataGridViewRow GetProductBarcodeAlreadyExistRow(int _ProductID, DataGridViewRow currentRow)
        {
            DataGridViewRow droProductCodeExist = null;
            foreach (DataGridViewRow drow in dgItems.Rows)
            {
                if (drow != null && drow.DataBoundItem != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    ProductUnit punit = null;
                    if (_invDtl != null)
                    {
                        punit = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID
                            && x.isBaseUnit == 1
                            ).SingleOrDefault();
                    }
                    if (_invDtl.FK_ProductID == _ProductID && (_invDtl.FK_UnitID == null
                        || (punit != null && _invDtl.FK_UnitID == punit.id)
                        )
                        )
                    {
                        droProductCodeExist = drow;
                        break;
                    }
                }
            }
            return droProductCodeExist;
        }
        private DataGridViewRow GetProductBatchBarcodeAlreadyExistRow(int _ProductID, int? _BatchID, DataGridViewRow currentRow)
        {
            DataGridViewRow droProductCodeExist = null;
            foreach (DataGridViewRow drow in dgItems.Rows)
            {
                if (drow != null && drow.DataBoundItem != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    ProductUnit punit = null;
                    if (_invDtl != null)
                    {
                        punit = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID
                            && x.isBaseUnit == 1
                            ).SingleOrDefault();
                    }
                    if (_invDtl.FK_ProductID == _ProductID && (_invDtl.FK_BatchID ?? 0) == _BatchID && (_invDtl.FK_UnitID == null
                        || (punit != null && _invDtl.FK_UnitID == punit.id)
                        )
                        )
                    {
                        droProductCodeExist = drow;
                        break;
                    }
                }
            }
            return droProductCodeExist;
        }
        private DataGridViewRow GetUnitBarcodeAlreadyExistRow(string sunitBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow drowUnitBarcodeExist = null;
            ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sunitBarcode && x.isDefault == true).FirstOrDefault();
            if (prateUnit == null) { return null; }
            foreach (DataGridViewRow drow in dgItems.Rows)
            {
                if (drow != null && drow.DataBoundItem != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.FK_UnitID == prateUnit.FK_UnitID && _invDtl.FK_ProductID == prateUnit.FK_ProductID)
                    {
                        drowUnitBarcodeExist = drow;
                        break;
                    }
                }
            }
            return drowUnitBarcodeExist;
        }
        private bool FillBarcodeDetails(string sBarcodeID, bool isFromBarcode = false, KeyEventArgs e = null)
        {
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            if (sBarcodeID.Trim() == "") { return false; }
            Int64 iBarcodeID = sBarcodeID.ToInt64();
            //ProductRate id Barcode
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                return FillProductRateBarcode(sBarcodeID.ToInt32());
            }
            // Product Based Code
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any())
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();

                return LoadBatchMethod(product, isFromBarcode);
            }
            // Unit Based Barcode
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any())
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                if (prateUnit != null)
                {
                    DataGridViewRow dUnitBarcodeExist = GetUnitBarcodeAlreadyExistRow(sBarcodeID, dgItems.CurrentRow);
                    if (dUnitBarcodeExist != null && isFromBarcode && GlobalFunctions.blnUsingBarcodeSales)
                    {
                        POSDTL _posDtl = (POSDTL)dUnitBarcodeExist.DataBoundItem;
                        _posDtl.Qty = _posDtl.Qty + (dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1));
                        GlobalFunctions.entPOSDtls.Remove(_posDtl);
                        GlobalFunctions.entPOSDtls.Add(_posDtl);
                        dgItems.Refresh();

                        if (blnPromotion) ApplyPromotion(_posDtl);
                        LoadFullSerialNo();
                        RefreshProductDetailsPanel();
                        TaxCalculations(_posDtl, true);
                        CalcNetTotal(true);
                        dgItems.Refresh();
                        fnRefreshDisplay(_posDtl);
                        return true;

                    }
                    Product product = db.Products.Where(x => x.id == prateUnit.FK_ProductID).FirstOrDefault();
                    if (product != null)
                    {
                        AddProduct(product, prateUnit.FK_UnitID, null, 0);
                    }
                }
                return true;

            }
            // Batch Barcode
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any())
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).FirstOrDefault();
                Product product = db.Products.Where(x => x.id == prateBatch.FK_ProductID).FirstOrDefault();
                if (product != null)
                {
                    DataGridViewRow drPrateBarcodeExist = GetProductBatchBarcodeAlreadyExistRow(product.id, (int)prateBatch.FK_BatchID, dgItems.CurrentRow);
                    if (drPrateBarcodeExist != null && isFromBarcode && GlobalFunctions.blnUsingBarcodeSales)
                    {
                        POSDTL _posDtl = (POSDTL)drPrateBarcodeExist.DataBoundItem;
                        _posDtl.Qty = _posDtl.Qty + (dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1));
                        //_posDtl.Rate = prateBatch.SalesRate;
                        GlobalFunctions.entPOSDtls.Remove(_posDtl);
                        GlobalFunctions.entPOSDtls.Add(_posDtl);
                        dgItems.Refresh();

                        if (blnPromotion) ApplyPromotion(_posDtl);
                        LoadFullSerialNo();
                        RefreshProductDetailsPanel();
                        TaxCalculations(_posDtl, true);
                        CalcNetTotal(true);
                        dgItems.Refresh();
                        fnRefreshDisplay(_posDtl);
                        return true;
                    }
                    AddProduct(product, null, prateBatch.FK_BatchID, prateBatch.SalesRate.ToDecimal());
                }
                LoaddgItemCombo();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db, sBarcodeID, out iWeProductID))
            {
                Product product = db.Products.Where(x => x.id == iWeProductID).FirstOrDefault();
                return LoadBatchMethod(product, isFromBarcode);

            }
            else if (isWeughScaleBarcode(sBarcodeID))
            {

                return true;
            }
            else if (sBarcodeID.Length > 1 && sBarcodeID[0] == '*' && productForRateFromBarcode != null)
            {
                Product product = db.Products.Where(x => x.id == productForRateFromBarcode.id).FirstOrDefault();
                if (product != null)
                {
                    decimal dcmRateInBarcode = sBarcodeID.Substring(1).ToDecimal();
                    AddProduct(product, null, null, dcmRateInBarcode);
                }
                return true;
            }
            else if (sBarcodeID.Length == 20 && db.Products.Where(ANICommon.TextilesBarcodeMatch(sBarcodeID)).Any())
            {
                Product product = db.Products.Where(ANICommon.TextilesBarcodeMatch(sBarcodeID)).FirstOrDefault();

                dcmCurrentQty = ANICommon.GetTextilesBarcodeQty(sBarcodeID);
                decimal dcAmountInBarcode = ANICommon.GetTextilesBarcodeAmount(sBarcodeID);
                decimal dcRate = dcAmountInBarcode / (dcmCurrentQty == 0 ? 1 : dcmCurrentQty);
                AddProduct(product, null, null, dcRate);
                return true;
            }
            else
            {
                if (e != null)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                Console.Beep(800, 1000);
                this.BeginInvoke(new Action(() =>
                {
                    using (ProductNotFoundView f = new ProductNotFoundView())
                    {
                        f.ShowDialog();
                    }
                }));
                //ProductNotFoundView productNotFoundView = new ProductNotFoundView();
                //productNotFoundView.ShowDialog();
                return false;
            }
        }
        private void ShowPartyBalance()
        {
            if (!blnPartyUnderCashInHand)
            {
                lblPartyBalance.Text = MessageKeys.MsgBalance + " : " + aniHelper.getAccountBalance(btnCustomer.Tag.ToInt32()).ToString(GlobalFunctions.ReportAmountFormat);
            }
            else
            {
                lblPartyBalance.Text = "";
            }
        }
        private bool LoadBatchMethod(Product product, bool isFromBarcode = false)
        {
            try
            {
                if (product != null)
                {
                    if (GlobalFunctions.blnBatchSelectionInPOS)
                    {
                        //List<ProductBatch> _entProductBatch = db.ProductBatches.Where(x => x.FK_ProductID == product.id).ToList();

                        List<BatchClass> _entProductBatch = POSCommon.GetBatchClass(product.id, btnDepo.Tag.ToInt32());

                        if (_entProductBatch.Count > 0)
                        {
                            BatchSelectionPOSView frmBatch = new BatchSelectionPOSView(_entProductBatch, product.id, product.Name, ENMVMTTransactionType.POS);
                            if (frmBatch.ShowDialog() == DialogResult.OK)
                            {
                                SelectedBatchID = frmBatch.SelectedBatchID;
                                ProductRates pRates = aniHelper.GetDefaultBatchRate(db, product.id, SelectedBatchID);
                                DataGridViewRow drPrateBarcodeExist = GetProductBatchBarcodeAlreadyExistRow(product.id, SelectedBatchID, dgItems.CurrentRow);
                                if (drPrateBarcodeExist != null && isFromBarcode && GlobalFunctions.blnUsingBarcodeSales)
                                {
                                    POSDTL _posDtl = (POSDTL)drPrateBarcodeExist.DataBoundItem;
                                    _posDtl.Qty = _posDtl.Qty + (dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1));
                                    _posDtl.Rate = pRates.SalesRate;
                                    GlobalFunctions.entPOSDtls.Remove(_posDtl);
                                    GlobalFunctions.entPOSDtls.Add(_posDtl);
                                    dgItems.Refresh();

                                    LoadFullSerialNo();
                                    RefreshProductDetailsPanel();
                                    TaxCalculations(_posDtl, true);
                                    CalcNetTotal(true);
                                    dgItems.Refresh();
                                    fnRefreshDisplay(_posDtl);
                                    return true;
                                }
                                AddProduct(product, null, SelectedBatchID, (decimal)pRates.SalesRate);
                                LoaddgItemCombo();
                            }


                        }
                        else
                        {
                            DataGridViewRow drPrateBarcodeExist = GetProductBarcodeAlreadyExistRow(product.id, dgItems.CurrentRow);
                            if (drPrateBarcodeExist != null && isFromBarcode && GlobalFunctions.blnUsingBarcodeSales)
                            {
                                POSDTL _posDtl = (POSDTL)drPrateBarcodeExist.DataBoundItem;
                                _posDtl.Qty = _posDtl.Qty + (dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1));
                                GlobalFunctions.entPOSDtls.Remove(_posDtl);
                                GlobalFunctions.entPOSDtls.Add(_posDtl);
                                dgItems.Refresh();

                                LoadFullSerialNo();
                                RefreshProductDetailsPanel();
                                TaxCalculations(_posDtl, true);
                                CalcNetTotal(true);
                                dgItems.Refresh();
                                fnRefreshDisplay(_posDtl);
                                return true;
                            }
                            AddProduct(product);
                        }
                    }
                    else
                    {
                        DataGridViewRow drPrateBarcodeExist = GetProductBarcodeAlreadyExistRow(product.id, dgItems.CurrentRow);
                        if (drPrateBarcodeExist != null && isFromBarcode && GlobalFunctions.blnUsingBarcodeSales)
                        {
                            POSDTL _posDtl = (POSDTL)drPrateBarcodeExist.DataBoundItem;
                            _posDtl.Qty = _posDtl.Qty + (dcmCurrentQty * (lblReturnMode.Visible ? -1 : 1));
                            GlobalFunctions.entPOSDtls.Remove(_posDtl);
                            GlobalFunctions.entPOSDtls.Add(_posDtl);
                            dgItems.Refresh();

                            if (blnPromotion) ApplyPromotion(_posDtl);
                            LoadFullSerialNo();
                            RefreshProductDetailsPanel();
                            TaxCalculations(_posDtl, true);
                            CalcNetTotal(true);
                            dgItems.Refresh();
                            fnRefreshDisplay(_posDtl);
                            return true;
                        }
                        AddProduct(product);
                    }
                }

                return true;

            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                return false;
            }
        }



        private void LoaddgItemCombo()
        {
            if (GlobalFunctions.blnBatchSelectionInPOS)
            {
                foreach (DataGridViewRow dvRow in dgItems.Rows)
                {
                    POSDTL invDTL = (POSDTL)dvRow.DataBoundItem;
                    if (invDTL != null && invDTL.FK_ProductID != null)
                    {
                        LoadBatches(dvRow, invDTL.FK_ProductID.toInt32());
                    }
                }
            }
        }
        private void EditPOSItem(POSDTL posdtl)
        {
            if (Column == string.Empty)
            {
                Column = this.dgItems.CurrentCell.OwningColumn.Name;
            }
            posdtl.FK_SalesManID = posdtl.FK_SalesManID ?? btnSalesMan.Tag.ToInt32();
            EditPOSItemView frm = new EditPOSItemView(posdtl, NumberFormat, sQtyFormat, this, Column, entSalesMans, entPromotions);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == posdtl.FK_ProductID
                 && x.id == posdtl.FK_UnitID).SingleOrDefault();
                if (productUnit != null)
                {
                    posdtl.UnitName = productUnit.Name;
                }
                else
                {
                    posdtl.UnitName = GlobalFunctions.strDefaultCaption;
                }
                CalcNetTotal(true);
                dgItems.Refresh();
                fnRefreshDisplay(posdtl);
                RefreshSalesman();
            }
            if (posdtl.FK_PromotionHDRID == 0) posdtl.FK_PromotionHDRID = null;
        }
        private void SaveAndPrint(EnSaveType _saveType)
        {
            if (!btnSave.Enabled || !btnSave.Visible) { return; }
            if (SaveData(_saveType))
            {
                if (btnSalesType.Tag == null)
                {
                    atMessageBox.Show(MessageKeys.MsgSalesTypeMustbBeSelected);
                    return;
                }
                if (entPOSHdr.id == 0)
                {
                    atMessageBox.Show("Save Invoice Before Print!");
                }
                if (chkPrintWhileSaving.Checked)
                {
                    PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                    if (printInvoice.PrintOut("POS", entPOSHdr.id, btnSalesType.Tag.ToString2().ToInt32(), GlobalFunctions.blnPrintPreview))
                    {
                        SqlHelper _sqlHelper = new SqlHelper();
                        _sqlHelper.ExecuteNonQuery("update TB_ANI_POSHDR set PrintCount=isnull(PrintCount,0)+1 where id=" + entPOSHdr.id);
                    }
                }
                else
                {
                    if (Properties.Settings.Default.OpenCashDrawerWhileSave)
                    {
                        OpenCashDrawer();
                    }
                }
                ShowPreviousBillDetails();
                ClearAll();
                GetSeqNo("");
                txtBarcode.Focus();
            }
            else
            {
                EnableSaving(true);
            }
        }
        private void ReSaveData(string sVNo)
        {
            ReLoadData(sVNo);
            CancelInvoice();
            ClearAll();
            GetSeqNo("");
            ApplyDefaultSettings();

            db = atContext.CreateContext();
            entPOSHdr = db.POSHDRs.Where(x => x.VoucherNo == sVNo && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
            if (entPOSHdr != null)
            {
                txtAddnlRoundoff.Value = entPOSHdr.AddnlRoundoff.ToDecimal();
                dcmActualTendered = entPOSHdr.CashPaid.ToDecimal();
                if (GlobalFunctions.blnEnableLoyaltyCard)
                {
                    entLoyaltyTransaction = db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                   && x.VType == "POS"
                   && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                   ).SingleOrDefault();
                }
                else
                {
                    entLoyaltyTransaction = null;
                }
                Branch brDepo = db.Branches.Where(x => x.id == entPOSHdr.FK_DepoBranchID).SingleOrDefault();
                if (brDepo != null)
                {
                    btnDepo.Tag = entPOSHdr.FK_DepoBranchID;
                    btnDepo.Text = brDepo.Name;
                    lbldepo.Text = btnDepo.Text;
                }
                SetCurrency(entPOSHdr.FK_CurrencyHdrID.toInt32());
                AccountLedger customerAc = db.AccountLedgers.Where(x => x.id == entPOSHdr.FK_CashAccountID).SingleOrDefault();
                if (customerAc != null)
                {
                    btnCustomer.Tag = entPOSHdr.FK_CashAccountID;
                    btnCustomer.Text = customerAc.LedgerName;
                }
                blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(entPOSHdr.FK_CashAccountID.ToInt32());
                ShowPartyBalance();
                MasterValue mvSalesType = db.MasterValues.Where(x => x.id == entPOSHdr.FK_SalesType).SingleOrDefault();
                if (mvSalesType != null)
                {
                    btnSalesType.Tag = entPOSHdr.FK_SalesType;
                    btnSalesType.Text = mvSalesType.Name;
                    lblsalestype.Text = btnSalesType.Text;
                }
                MasterValue mvTable = db.MasterValues.Where(x => x.id == entPOSHdr.FK_Table).SingleOrDefault();
                if (mvTable != null)
                {
                    btnTable.Tag = entPOSHdr.FK_Table;
                    btnTable.Text = mvTable.Name;
                    lblTable.Text = btnTable.Text;
                }

                lblHoldStatus.Visible = entPOSHdr.HoldStatus.toBool();

                Employee empSalesMan = db.Employees.Where(x => x.id == entPOSHdr.FK_SalesmanID).SingleOrDefault();
                if (empSalesMan != null)
                {
                    btnSalesMan.Tag = entPOSHdr.FK_SalesmanID;
                    btnSalesMan.Text = empSalesMan.Name;

                }
                else
                {
                    btnSalesMan.Tag = "";
                    btnSalesMan.Text = "";
                }
                lbluser.Text = btnSalesMan.Text;
                if (entLoyaltyTransaction != null)
                {
                    lblPreviousBillPoints.Value = entLoyaltyTransaction.PreviousPoint.toInt32();
                    lblCurrentBillPoints.Value = entLoyaltyTransaction.Point.toInt32();
                    txtRedeemPoints.Value = entLoyaltyTransaction.Redemption.toInt32();
                    lblLoyaltyDiscount.Value = entLoyaltyTransaction.LoyaltyDiscount.ToDecimal();
                    getAvailablePoints();
                }
                else
                {
                    txtRedeemPoints.Value = 0;
                    lblPreviousBillPoints.Value = 0;
                    lblCurrentBillPoints.Value = 0;
                    lblLoyaltyDiscount.Value = 0;
                    lblLoyaltyDiscountPercentage.Value = 0;

                }
                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
                {
                    DiscountVoucherTransaction discountVoucherTransaction = db.DiscountVoucherTransactions.Where(x =>
                                                   x.FK_TransactionTypeID == (int)ENMVMTTransactionType.POS &&
                                                   x.VoucherNo == entPOSHdr.VoucherNo).SingleOrDefault();
                    if (discountVoucherTransaction != null)
                    {
                        entDiscountVoucherTransaction = discountVoucherTransaction;
                        ctrlDiscountVoucher.ReloadData(discountVoucherTransaction);
                    }
                    else
                    {
                        entDiscountVoucherTransaction = new DiscountVoucherTransaction();
                        ctrlDiscountVoucher.Clear();
                    }
                    //ctrlDiscountVoucher.Enabled = false;
                }
                #endregion
                txtPartyName.Text = entPOSHdr.PartysName;
                txtAddDisc.Value = entPOSHdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entPOSHdr.AddnlDiscountPerc.ToDecimal();
                txtMobileNo.Text = entPOSHdr.MobileNumber.ToString();
                txtRemarks.Text = entPOSHdr.Remarks;

                #region Copying DTL Data
                List<POSDTL> dtls = db.POSDTLs.Where(x => x.FK_POSHDRID == entPOSHdr.id && !(x.Qty == null && x.FreeQty == null))
                .OrderBy(x => x.SlNo)
                .ToList();
                GlobalFunctions.entPOSDtls.Clear();
                int iSlNo = 1;
                foreach (POSDTL dtl in dtls)
                {
                    Product p = db.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault();
                    POSDTL salesDtl = new POSDTL
                    {
                        SlNo = iSlNo++,
                        FK_ProductID = dtl.FK_ProductID,
                        ProductCode = p.Code,
                        ProductName = p.Name,
                        ItemNote = dtl.ItemNote,
                        FK_BatchID = dtl.FK_BatchID,
                        FK_UnitID = dtl.FK_UnitID,
                        FK_RateID = dtl.FK_RateID,
                        UserType1 = dtl.UserType1,
                        UserType2 = dtl.UserType2,
                        UserType3 = dtl.UserType3,
                        UserType4 = dtl.UserType4,
                        Rate = dtl.Rate,
                        Qty = dtl.Qty,
                        Amount = dtl.Amount,
                        SlabDiscountPerc = dtl.SlabDiscountPerc,
                        SlabDiscount = dtl.SlabDiscount,
                        AddnlDiscount = dtl.AddnlDiscount,
                        TaxableAmount = dtl.TaxableAmount,
                        CGSTPerc = dtl.CGSTPerc,
                        CGSTAmount = dtl.CGSTAmount,
                        SGSTPerc = dtl.SGSTPerc,
                        SGSTAmount = dtl.SGSTAmount,
                        IGSTPerc = dtl.IGSTPerc,
                        IGSTAmount = dtl.IGSTAmount,
                        VATPerc = dtl.VATPerc,
                        VATAmount = dtl.VATAmount,
                        ExcisePerc = dtl.ExcisePerc,
                        ExciseAmount = dtl.ExciseAmount,
                        Tax1Perc = dtl.Tax1Perc,
                        Tax1Amount = dtl.Tax1Amount,
                        Tax2Perc = dtl.Tax2Perc,
                        Tax2Amount = dtl.Tax2Amount,
                        Tax3Perc = dtl.Tax3Perc,
                        Tax3Amount = dtl.Tax3Amount,
                        AddnlTaxPerc = dtl.AddnlTaxPerc,
                        AddnlTaxAmount = dtl.AddnlTaxAmount,
                        InclusiveRate = dtl.InclusiveRate,
                        NetAmount = dtl.NetAmount,
                        DiscountPerc = dtl.DiscountPerc,
                        SpcialDiscount = dtl.SpcialDiscount,
                        AddnlDiscPerc = dtl.AddnlDiscPerc,
                        FreeQty = dtl.FreeQty,
                        FK_TAX1SlabID = dtl.FK_TAX1SlabID,
                        FK_TAX2SlabID = dtl.FK_TAX2SlabID,
                        FK_TAX3SlabID = dtl.FK_TAX3SlabID,
                        FK_AddnlTaxSlabID = dtl.FK_AddnlTaxSlabID,
                        FK_VATSlabID = dtl.FK_VATSlabID,
                        FK_DiscountSlabID = dtl.FK_DiscountSlabID,
                        FK_ExciseSlabID = dtl.FK_ExciseSlabID,
                        FK_GSTSlabID = dtl.FK_GSTSlabID,
                        AddnlAmount = dtl.AddnlAmount,
                        InclAddnlAmount = dtl.InclAddnlAmount,
                        SerialNumbers = dtl.SerialNumbers
                    };
                    if(salesDtl.AddnlDiscount < 0 || salesDtl.TaxableAmount < 0)
                    {
                        salesDtl.AddnlDiscount = salesDtl.AddnlDiscPerc =
                            txtAddDisc.Value = txtAddDiscPerc.Value = 0;
                    }

                    TaxCalculations(salesDtl);
                    GlobalFunctions.entPOSDtls.Add(salesDtl);
                }
                #endregion

                bindDTL.DataSource = GlobalFunctions.entPOSDtls;
                entOldPOSDTL = new List<POSDTL>(GlobalFunctions.entPOSDtls);

                entPOSPayments = new List<POSPayment>();
                foreach (var item in db.POSPayments.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList())
                {
                    entPOSPayments.Add(new POSPayment
                    {
                        ContextID = item.ContextID,
                        FK_AccountID = item.FK_AccountID,
                        FK_MVCardType = item.FK_MVCardType,
                        FK_MVInstrumentTypeID = item.FK_MVInstrumentTypeID,
                        FK_PaymentTerminalID = item.FK_PaymentTerminalID,
                        InstrumentDate = item.InstrumentDate,
                        InstrumentNo = item.InstrumentNo,
                        InstrumentStatus = item.InstrumentStatus,
                        isCash = item.isCash,
                        issuingBankName = item.issuingBankName,
                        Payment = item.Payment,
                        MerchantTransactionID = item.MerchantTransactionID,
                        acquirementId = item.acquirementId
                    });
                }
                entOldPOSPayments = new List<POSPayment>(entPOSPayments);

                entPOSAnalysisDTLs = new List<POSAnalysisDTL>();
                foreach (var item in db.POSAnalysisDTLs.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList())
                {
                    entPOSAnalysisDTLs.Add(new POSAnalysisDTL
                    {
                        FK_MTAnalysisType = item.FK_MTAnalysisType,
                        FK_MVAnalysisValue = item.FK_MVAnalysisValue,
                        Percentage = item.Percentage,
                        Value = item.Value
                    });
                }
                entOldPOSAnalysisDTLs = new List<POSAnalysisDTL>(entPOSAnalysisDTLs);

                fnBindGrid();
                LoaddgItemCombo();
            }           
            CalcNetTotal();

            sResubmitVoucherNo = sVNo;
            btnSave_Click(null, null);
            sResubmitVoucherNo = "";

        }
        private void ShowPreviousBillDetails()
        {
            if (!GlobalFunctions.blnShowBalanceAfterPaymentinWAC) { return; }

            decimal dcmOtherPaid = 0;
            List<POSPayment> entOtherPays = entPOSPayments.Where(x => x.isCash == false && x.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard).ToList();
            if (entOtherPays != null)
            {
                dcmOtherPaid = entOtherPays.Sum(x => x.Payment).ToDecimal();
            }

            decimal dcmCardPaid = 0;
            List<POSPayment> entCardPays = entPOSPayments.Where(x => x.isCash == false && x.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard).ToList();
            if (entCardPays != null)
            {
                dcmCardPaid = entCardPays.Sum(x => x.Payment).ToDecimal();
            }

            decimal dcmCashPaid = 0;
            if (blnPartyUnderCashInHand)
            {
                dcmCashPaid = dcmActualTendered > 0
                            ? dcmActualTendered
                            : lblGrandAmount.Value - dcmOtherPaid - dcmCardPaid;
            }
            else
            {
                if (dcmActualTendered > 0)
                {
                    dcmCashPaid = dcmActualTendered;
                }
                else
                {
                    POSPayment entcashPay = entPOSPayments.Where(x => x.isCash == true).FirstOrDefault();
                    if (entcashPay != null)
                    {
                        dcmCashPaid = entcashPay.Payment.ToDecimal();
                    }
                }
            }

            BalanceView frm = new BalanceView(NumberFormat, lblGrandAmount.Value, dcmOtherPaid, dcmCardPaid, dcmCashPaid);
            frm.ShowDialog(this);
        }
        private void SetCurrency(int _iCurrID)
        {
            CurrencyClass _currency = entCurrencys.Where(x => x.id == _iCurrID).SingleOrDefault();
            if (_currency == null) { return; }
            btnCurrency.Text = _currency.CurrencyName;
            btnCurrency.Tag = _currency.id;
            btnCurrency.Refresh();
            try
            {
                int _iCurrencyID = _currency.id;
                CurrencyClass entCurrency = entCurrencys.Where(x => x.id == _iCurrencyID).Single();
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
        public void AddProductsFromTouch(int _SelectedProductID)
        {
            Product product = db.Products.Where(x => x.id == _SelectedProductID).SingleOrDefault();
            if (product != null)
            {
                if (_SelectedProductID != 0 && !GlobalFunctions.blnShowRateEditWindow)
                {
                    string SelectedProductBarccode = db.Products.Where(x => x.id == _SelectedProductID).Select(x => x.Code).SingleOrDefault();
                    FillBarcodeDetails(SelectedProductBarccode);
                    SelectLastRow();
                }
                else if (_SelectedProductID != 0 && GlobalFunctions.blnShowRateEditWindow)
                {
                    string SelectedProductBarccode = db.Products.Where(x => x.id == _SelectedProductID).Select(x => x.Code).SingleOrDefault();
                    FillBarcodeDetails(SelectedProductBarccode);
                    SelectLastRow();
                    POSDTL _posdtl = getCurrent();
                    Column = "colRate";
                    EditPOSItem(_posdtl);
                }
            }

        }
        public void PlusQtyFromTouch(int iRowIndex, bool IsFreeQty)
        {
            dgItems.CurrentCell = dgItems.Rows[iRowIndex].Cells[(IsFreeQty ? colFreeQty.Index : colslno.Index)];
            btnPlus_Click(null, null);
        }
        public void FreeQtyFromTouch(int iRowIndex)
        {
            dgItems.CurrentCell = dgItems.Rows[iRowIndex].Cells[colslno.Index];
            ToggleFreeQty();
        }
        public void MinusQtyFromTouch(int iRowIndex, bool IsFreeQty)
        {
            dgItems.CurrentCell = dgItems.Rows[iRowIndex].Cells[(IsFreeQty ? colFreeQty.Index : colslno.Index)];
            btnMinus_Click(null, null);
        }
        public void RemoveRowFromTouch(int iRowIndex)
        {
            dgItems.CurrentCell = dgItems.Rows[iRowIndex].Cells[colslno.Index];
            btnRemove_Click(null, null);
        }
        public void ChangeQtyFromTouch(POSDTL posdtl)
        {
            if (posdtl != null)
            {
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
            }
        }
        public void AddProductsWithBatchFromTouch(int _SelectedProductID, int _BatchID)
        {
            Product product = db.Products.Where(x => x.id == _SelectedProductID).SingleOrDefault();
            if (product != null)
            {
                try
                {
                    ProductRates pRate = db.ProductRates.Where(x => x.FK_BatchID == _BatchID && x.FK_ProductID == product.id && x.isDefault == true).SingleOrDefault();
                    DataGridViewRow drPrateBarcodeExist = GetProductBatchBarcodeAlreadyExistRow(_SelectedProductID, _BatchID, dgItems.CurrentRow);
                    if (!GlobalFunctions.blnShowRateEditWindow)
                    {
                        if (SelectedBatchID != 0)
                        {
                            string SelectedBatchBarccode = pRate.BatchBarcode;
                            FillBarcodeDetails(SelectedBatchBarccode);
                        }
                        else if (SelectedBatchID == 0)
                        {
                            string SelectedProductBarccode = db.Products.Where(x => x.id == _SelectedProductID).Select(x => x.Code).SingleOrDefault();
                            FillBarcodeDetails(SelectedProductBarccode);
                        }
                    }
                    else
                    {
                        POSDTL _posdtl = AddProduct(product, null, _BatchID, (decimal)pRate.SalesRate);
                        if (_posdtl != null)
                        {
                            Column = "colRate";
                            EditPOSItem(_posdtl);
                        }
                    }
                    LoaddgItemCombo();

                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.Message);
                }
            }
        }
        private void ApplyExRate()
        {
            if (GlobalFunctions.entPOSDtls == null) { return; }
            decimal dcCurrentExRate = txtExRate.Value2;
            decimal dcExRateRatio = (previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate);
            if(dcExRateRatio == 1) { return; }
            foreach (POSDTL dtl in GlobalFunctions.entPOSDtls)
            {
                if (dtl.FK_ProductID != null)
                {
                    dtl.Rate = dcExRateRatio * dtl.Rate;
                    dtl.InclusiveRate = dcExRateRatio * dtl.InclusiveRate;
                    dtl.Amount = dcExRateRatio * dtl.Amount;
                    dtl.AddnlDiscount = dcExRateRatio * dtl.AddnlDiscount;
                    dtl.AddnlTaxAmount = dcExRateRatio * dtl.AddnlTaxAmount;
                    dtl.CGSTAmount = dcExRateRatio * dtl.CGSTAmount;
                    dtl.SGSTAmount = dcExRateRatio * dtl.SGSTAmount;
                    dtl.IGSTAmount = dcExRateRatio * dtl.IGSTAmount;
                    dtl.NetAmount = dcExRateRatio * dtl.NetAmount;
                    dtl.SlabDiscount = dcExRateRatio * dtl.SlabDiscount;
                    dtl.Tax1Amount = dcExRateRatio * dtl.Tax1Amount;
                    dtl.Tax2Amount = dcExRateRatio * dtl.Tax2Amount;
                    dtl.Tax3Amount = dcExRateRatio * dtl.Tax3Amount;
                    dtl.TaxableAmount = dcExRateRatio * dtl.TaxableAmount;
                    dtl.VATAmount = dcExRateRatio * dtl.VATAmount;
                    dtl.ExciseAmount = dcExRateRatio * dtl.ExciseAmount;
                    dtl.SpcialDiscount = dcExRateRatio * dtl.SpcialDiscount;
                }
            }
            CalcNetTotal();
            previousExRate = txtExRate.Value2;
            dgItems.Refresh();
        }
        private void fillMultiRate()
        {
            if (iOldBillMultirate == iBillMultirate) { return; }
            if (GlobalFunctions.entPOSDtls.Count > 0)
            {
                if (atMessageBox.Show("Do You Want to Change Multirate of All items?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (POSDTL dtl in GlobalFunctions.entPOSDtls)
            {
                if (dtl.FK_ProductID != null)
                {
                    if (iBillMultirate == 0)
                    {
                        dtl.FK_RateID = null;
                    }
                    else
                    {
                        dtl.FK_RateID = iBillMultirate;
                    }
                    dtl.Rate = aniHelper.SelectRateFromProduct(dtl, db, ENMVMTTransactionType.POS, (btnCustomer.Tag == null ? 0 : btnCustomer.Tag.ToInt32()));
                    dtl.SalesRate = dtl.Rate;
                    dtl.InclusiveRate = dtl.Rate;
                    TaxCalculations(dtl, true);
                }
            }
            CalcNetTotal();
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
        private void OpenCashDrawer()
        {
            string sprinter = ANICommon.GetDefaultPrinter();
            const string ESC = "\u001B";
            const string p = "\u0070";
            const string m = "\u0000";
            const string t1 = "\u0025";
            const string t2 = "\u0250";
            const string openTillCommand = ESC + p + m + t1 + t2;
            TextPrinter.SendStringToPrinter(sprinter, openTillCommand);
        }
        private void PopulateFavourites()
        {
            flowfavouriteitems.Controls.Clear();

            foreach (Product product in entFavourites)
            {
                POSButtonTouch btnProduct = new POSButtonTouch();
                btnProduct.Text = product.Name;
                btnProduct.Size = new Size(120, 100);
                //   btnProduct.FlatStyle = FlatStyle.Flat;
                //  btnProduct.FlatAppearance.BorderSize = 0;
                btnProduct.ForeColor = Color.FromArgb(61, 77, 125);
                btnProduct.BackColor = Color.LightGray;
                btnProduct.Margin = new Padding(7, 3, 0, 3);
                btnProduct.Font = new System.Drawing.Font("Open Sans", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnProduct.Tag = product;
                if (GlobalFunctions.blnProductImageInPOSButton)
                {
                    ProductVRL pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == product.id).SingleOrDefault();
                    if (pvrl != null && pvrl.ProductImage != null)
                    {

                        btnProduct.ProductImage = ANIHelper.byteArrayToImage(pvrl.ProductImage);
                        //btnProduct.BackgroundImageLayout = ImageLayout.Stretch;
                        //btnProduct.TextAlign = ContentAlignment.BottomCenter;
                        //btnProduct.FlatAppearance.BorderSize = 1;

                    }
                    else
                    {
                        btnProduct.BackgroundImage = null;
                    }
                }
                btnProduct.Clicked += (sndd, ee) =>
                {
                    Product _selectedProduct = (Product)btnProduct.Tag;
                    if (GlobalFunctions.blnBatchSelectionInPOS)
                    {
                        //List<ProductBatch> _entProductBatch = db.ProductBatches.Where(x => x.FK_ProductID == _selectedProduct.id).ToList();
                        List<BatchClass> _entProductBatch = POSCommon.GetBatchClass(_selectedProduct.id, btnDepo.Tag.ToInt32());
                        if (_entProductBatch.Count > 0)
                        {
                            BatchSelectionPOSView frmBatch = new BatchSelectionPOSView(_entProductBatch, product.id, product.Name, ENMVMTTransactionType.POS);
                            if (frmBatch.ShowDialog() == DialogResult.OK)
                            {
                                SelectedBatchID = frmBatch.SelectedBatchID;
                                AddProductsWithBatchFromTouch(_selectedProduct.id, SelectedBatchID);
                            }
                        }
                        else
                        {
                            AddProductsFromTouch(_selectedProduct.id);
                        }
                    }
                    else
                    {
                        AddProductsFromTouch(_selectedProduct.id);
                    }

                };
                flowfavouriteitems.Controls.Add(btnProduct);
            }
        }

        #endregion
        #region SlabCalculations
        private void CalculateAdditionalDiscountPercentage()
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                if (lblGross.Value > 0 && txtAddDisc.Value > 0)
                {
                    decimal _GTSValue = GlobalFunctions.entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (GlobalFunctions.entPOSDtls.Sum(x => x.SlabDiscount).ToString().ToDecimal() + GlobalFunctions.entPOSDtls.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                    txtAddDiscPerc.Value = _GTSValue == 0 ? 0 : Math2.Round(((txtAddDisc.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                }
                else
                {
                    txtAddDiscPerc.Value = 0m;
                }
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                if (lblGross.Value > 0 && txtAddDisc.Value > 0)
                {
                    decimal _GTValue = GlobalFunctions.entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (GlobalFunctions.entPOSDtls.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                    txtAddDiscPerc.Value = _GTValue == 0 ? 0 : Math2.Round(((txtAddDisc.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                }
                else
                {
                    txtAddDiscPerc.Value = 0m;
                }
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                if (lblGross.Value > 0 && txtAddDisc.Value > 0)
                {
                    decimal _GSValue = GlobalFunctions.entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (GlobalFunctions.entPOSDtls.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                    txtAddDiscPerc.Value = _GSValue == 0 ? 0 : Math2.Round(((txtAddDisc.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                }
                else
                {
                    txtAddDiscPerc.Value = 0m;
                }
            }
            else
            {
                lblGross.Value = GlobalFunctions.entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal();

                if (lblGross.Value > 0 && txtAddDisc.Value > 0)
                {
                    txtAddDiscPerc.Value = Math2.Round(((txtAddDisc.Value * 100) / lblGross.Value), NumberFormat.Substring(1, 1).ToInt32());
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
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);
            }
            CalcNetTotal(blnFromPercentage);
            dgItems.Refresh();
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (GlobalFunctions.entPOSDtls == null) { return; }
            if (GlobalFunctions.entPOSDtls.Count <= 0) { return; }
            lblGross.Value = GlobalFunctions.entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (POSDTL posDTL in GlobalFunctions.entPOSDtls)
            {
                if (posDTL.FK_ProductID != null)
                {
                    posDTL.GrossAmount = (posDTL.Qty * posDTL.Rate).ToDecimal();
                    posDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    posDTL.AddnlDiscount = (posDTL.GrossAmount * posDTL.AddnlDiscPerc / 100);
                    posDTL.AddnlDiscount = Math2.Round(posDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    TaxCalculations(posDTL);
                }
            }
            //Adjust round off diff
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = GlobalFunctions.entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDisc.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                POSDTL pdtl = GlobalFunctions.entPOSDtls.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
                TaxCalculations(pdtl, false);
            }
            else
            {
                decimal dcmAddDiscountAmount = GlobalFunctions.entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal();
                txtAddDisc.Value = dcmAddDiscountAmount;
            }
        }
        public void TaxCalculations(POSDTL _posDTL, bool blnUpdateAddDiscAmount = true, bool blnFetchSlabs = true, bool blnFromRate = false, bool blnRecursive = false)
        {

            ENMVMTTransactionType TransactionType = ENMVMTTransactionType.Sales;
            List<Slab> Slabs;
            Slab Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab, AddnlTaxSlab, DiscountSlab, ExciseDutySlab;
            int iProductID, iTransactionType;
            if (_posDTL != null)
            {
                if (_posDTL.FK_ProductID == null) { return; }

                iProductID = _posDTL.FK_ProductID.toInt32();
                iTransactionType = (int)TransactionType;
                if (blnFetchSlabs)
                {
                    initSlabPercentage(_posDTL);
                    Slabs = (from slab in db.Slabs
                             join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                             where (EntityFunctions.TruncateTime(dtVoucherDate.Value) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(dtVoucherDate.Value) <= EntityFunctions.TruncateTime(slab.EndDate))
                             && prdSlab.FK_ProductID == iProductID
                             && prdSlab.FK_MasterValueTransactionType == iTransactionType
                             select slab).ToList();
                    Tax1Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).FirstOrDefault();
                    Tax2Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).FirstOrDefault();
                    Tax3Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).FirstOrDefault();
                    GSTSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault();
                    VATSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault();
                    AddnlTaxSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).FirstOrDefault();
                    DiscountSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).FirstOrDefault();
                    ExciseDutySlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).FirstOrDefault();
                    if (Tax1Slab != null) _posDTL.FK_TAX1SlabID = Tax1Slab.id;
                    if (Tax2Slab != null) _posDTL.FK_TAX2SlabID = Tax2Slab.id;
                    if (Tax3Slab != null) _posDTL.FK_TAX3SlabID = Tax3Slab.id;
                    if (VATSlab != null) _posDTL.FK_VATSlabID = VATSlab.id;
                    if (AddnlTaxSlab != null) _posDTL.FK_AddnlTaxSlabID = AddnlTaxSlab.id;
                    if (DiscountSlab != null) _posDTL.FK_DiscountSlabID = DiscountSlab.id;
                    if (ExciseDutySlab != null) _posDTL.FK_ExciseSlabID = ExciseDutySlab.id;
                    if (GSTSlab != null) _posDTL.FK_GSTSlabID = GSTSlab.id;
                }
                else
                {
                    ClearTaxPercentageAndAmount(_posDTL);
                    Slabs = (from slab in db.Slabs
                             select slab).ToList();
                    Tax1Slab = Slabs.Where(x => x.id == _posDTL.FK_TAX1SlabID).SingleOrDefault();
                    Tax2Slab = Slabs.Where(x => x.id == _posDTL.FK_TAX2SlabID).SingleOrDefault();
                    Tax3Slab = Slabs.Where(x => x.id == _posDTL.FK_TAX3SlabID).SingleOrDefault();
                    GSTSlab = Slabs.Where(x => x.id == _posDTL.FK_GSTSlabID).SingleOrDefault();
                    VATSlab = Slabs.Where(x => x.id == _posDTL.FK_VATSlabID).SingleOrDefault();
                    AddnlTaxSlab = Slabs.Where(x => x.id == _posDTL.FK_AddnlTaxSlabID).SingleOrDefault();
                    DiscountSlab = Slabs.Where(x => x.id == _posDTL.FK_DiscountSlabID).SingleOrDefault();
                    ExciseDutySlab = Slabs.Where(x => x.id == _posDTL.FK_ExciseSlabID).SingleOrDefault();
                }

                decimal dcTotalInclusiveTaxPerc = getTotalInclusiveTaxPercentage(Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab, AddnlTaxSlab, DiscountSlab, ExciseDutySlab);

                #region Exclusive Rate From Inclusive Rate



                if (blnFromRate == false)
                {
                    if (TransactionType == ENMVMTTransactionType.Sales && GlobalFunctions.blnInclusiveRateInSales)
                    {
                        _posDTL.Rate = (_posDTL.InclusiveRate * 100) / (100 + dcTotalInclusiveTaxPerc);// Exclusive Rate
                    }
                }
                #endregion
                #region Applying Slab
                _posDTL.Amount = (_posDTL.Qty * _posDTL.Rate);
                _posDTL.GrossAmount = (_posDTL.Qty * _posDTL.Rate);
                _posDTL.NetAmount = _posDTL.GrossAmount;
                ApplyDiscount(DiscountSlab, _posDTL);
                ApplySpecialDiscount(_posDTL);
                ApplyAdditionalDiscount(_posDTL, blnUpdateAddDiscAmount);
                _posDTL.TaxableAmount = _posDTL.NetAmount;

                if (TransactionType == ENMVMTTransactionType.Sales && btnSalesType.Tag.ToString2().ToInt32() == (int)ENMVMTSalesType.NonTax)
                {
                    ClearTaxPercentageAndAmount(_posDTL);
                }
                else
                {
                    ApplyExcise(ExciseDutySlab, _posDTL);
                    ApplyTax1(Tax1Slab, _posDTL);
                    ApplyTax2(Tax2Slab, _posDTL, db);
                    ApplyTax3(Tax3Slab, _posDTL, db);
                    ApplyAddnlTax(AddnlTaxSlab, _posDTL, db);
                    ApplyVAT(VATSlab, _posDTL, db);
                    ApplyGST(GSTSlab, _posDTL, db, TransactionType, btnSalesType.Tag.ToString2().ToInt32());
                }
                #endregion
                #region Inclusive
                if (blnFromRate)
                {
                    if (TransactionType == ENMVMTTransactionType.Sales && GlobalFunctions.blnInclusiveRateInSales)
                    {
                        _posDTL.InclusiveRate = (_posDTL.Rate * (100 + dcTotalInclusiveTaxPerc)) / 100;// Inclusive  Rate
                    }
                }
                #endregion

                #region Round Amounts
                if (GlobalFunctions2.iRoundDecimals < 8)
                {
                    decimal dcActNetAmount = _posDTL.NetAmount.ToRound();

                    _posDTL.Amount = _posDTL.Amount.ToRound();
                    _posDTL.GrossAmount = _posDTL.GrossAmount.ToRound();
                    _posDTL.SlabDiscount = _posDTL.SlabDiscount.ToRound();
                    _posDTL.SpcialDiscount = _posDTL.SpcialDiscount.ToRound();
                    _posDTL.AddnlDiscount = _posDTL.AddnlDiscount.ToRound();
                    _posDTL.TaxableAmount = _posDTL.Amount - (_posDTL.SlabDiscount + _posDTL.SpcialDiscount + _posDTL.AddnlDiscount);
                    _posDTL.VATAmount = _posDTL.VATAmount.ToRound();
                    _posDTL.NetAmount = _posDTL.TaxableAmount + _posDTL.VATAmount;

                    decimal? dcDiff = _posDTL.NetAmount - dcActNetAmount;
                    if (dcDiff != 0 && !blnRecursive)
                    {
                        _posDTL.Rate -= (dcDiff / 10);
                        TaxCalculations(_posDTL, blnUpdateAddDiscAmount, blnFetchSlabs, blnFromRate, true);
                    }
                }
                #endregion

                tmrGrandTotal.Enabled = true;
                if (GlobalFunctions.blnEnableLoyaltyCard)
                {
                    fnCalculateLoyaltyPoint();
                }
            }
        }
        private void ApplySpecialDiscount(POSDTL posDTL)
        {
            if (blnPromotion)
            {
                DateTime dtDate = dtVoucherDate.Value.Date;
                PromotionProductDTL promotion = (from phdr in db.PromotionHDRs
                                                 join pdtl in db.PromotionProductDTLs on phdr.id equals pdtl.FK_PromotionHDRID
                                                 where dtDate >= phdr.StartDate && dtDate <= phdr.EndDate
                                                     && pdtl.FK_ProductID == posDTL.FK_ProductID
                                                     && (posDTL.Qty + (posDTL.FreeQty ?? 0)) >= pdtl.FromQty
                                                     && (posDTL.Qty + (posDTL.FreeQty ?? 0)) <= pdtl.ToQty
                                                 select pdtl).FirstOrDefault();
                
                //Using Disc Rate
                if (promotion != null && (promotion.DiscountRate ?? 0) != 0 && (posDTL.Amount ?? 0) != 0)
                {
                    if (posDTL.Rate > promotion.DiscountRate)
                    {
                        if (GlobalFunctions.blnInclusiveRateInSales)
                        {
                            decimal? dcDiscNetAmount = posDTL.Qty * promotion.DiscountRate;
                            int iProductID = posDTL.FK_ProductID.ToInt32();
                            Slab vatSlab = db.Slabs.FirstOrDefault(x=> x.id == posDTL.FK_VATSlabID);

                            decimal? dcVATRate = vatSlab == null ? 0 : vatSlab.Value;
                            decimal? dcVATFrac = 1 + dcVATRate / 100;
                            posDTL.SpcialDiscount = (posDTL.Amount * dcVATFrac - dcDiscNetAmount) / dcVATFrac;
                            posDTL.DiscountPerc = posDTL.SpcialDiscount * 100 / posDTL.Amount;
                        }
                        else
                        {
                            posDTL.SpcialDiscount = ((posDTL.Rate - promotion.DiscountRate) * posDTL.Qty);
                            posDTL.DiscountPerc = posDTL.SpcialDiscount * 100 / posDTL.Amount;
                        }
                    }

                }
                else
                {
                    posDTL.DiscountPerc = promotion != null ? promotion.DiscountPerc : 0;
                    posDTL.SpcialDiscount = posDTL.Amount.ToDecimal() * posDTL.DiscountPerc.ToDecimal() / 100;
                }
                posDTL.FK_PromotionHDRID = promotion != null ? promotion.FK_PromotionHDRID : null;
                tmrHolded.Enabled = true;
                lblHoldMsg.Visible = true;
                lblHoldMsg.Text = promotion != null ? "Promotion Discount!" : "";
            }

            posDTL.NetAmount -= (posDTL.SpcialDiscount ?? 0);
        }
        private decimal getTotalInclusiveTaxPercentage(params Slab[] slabs)
        {
            decimal totalPerc = 0;
            foreach (Slab slab in slabs)
            {
                if (slab != null && slab.isInclusive.toInt32() == 1 && slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount)
                {
                    totalPerc += slab.Value.ToDecimal();
                }
            }
            return totalPerc;
        }
        private void initSlabPercentage(IInventoryDTL inventoryDtl)
        {
            inventoryDtl.FK_TAX1SlabID = null;
            inventoryDtl.FK_TAX2SlabID = null;
            inventoryDtl.FK_TAX3SlabID = null;
            inventoryDtl.FK_VATSlabID = null;
            inventoryDtl.FK_ExciseSlabID = null;
            inventoryDtl.FK_AddnlTaxSlabID = null;
            inventoryDtl.FK_DiscountSlabID = null;
            inventoryDtl.FK_GSTSlabID = null;
            inventoryDtl.SlabDiscount = 0;
            inventoryDtl.SlabDiscountPerc = 0;
            inventoryDtl.ExciseAmount = 0;
            inventoryDtl.ExcisePerc = 0;
            inventoryDtl.Tax1Amount = 0;
            inventoryDtl.Tax1Perc = 0;
            inventoryDtl.Tax2Amount = 0;
            inventoryDtl.Tax2Perc = 0;
            inventoryDtl.Tax3Amount = 0;
            inventoryDtl.Tax3Perc = 0;
            inventoryDtl.AddnlTaxAmount = 0;
            inventoryDtl.AddnlTaxPerc = 0;
            inventoryDtl.VATAmount = 0;
            inventoryDtl.VATPerc = 0;
            inventoryDtl.CGSTAmount = 0;
            inventoryDtl.CGSTPerc = 0;
            inventoryDtl.SGSTAmount = 0;
            inventoryDtl.SGSTPerc = 0;
            inventoryDtl.IGSTAmount = 0;
            inventoryDtl.IGSTPerc = 0;
        }
        private void ClearTaxPercentageAndAmount(IInventoryDTL inventoryDtl)
        {
            inventoryDtl.SlabDiscount = 0;
            inventoryDtl.SlabDiscountPerc = 0;
            inventoryDtl.ExciseAmount = 0;
            inventoryDtl.ExcisePerc = 0;
            inventoryDtl.Tax1Amount = 0;
            inventoryDtl.Tax1Perc = 0;
            inventoryDtl.Tax2Amount = 0;
            inventoryDtl.Tax2Perc = 0;
            inventoryDtl.Tax3Amount = 0;
            inventoryDtl.Tax3Perc = 0;
            inventoryDtl.AddnlTaxAmount = 0;
            inventoryDtl.AddnlTaxPerc = 0;
            inventoryDtl.VATAmount = 0;
            inventoryDtl.VATPerc = 0;
            inventoryDtl.CGSTAmount = 0;
            inventoryDtl.CGSTPerc = 0;
            inventoryDtl.SGSTAmount = 0;
            inventoryDtl.SGSTPerc = 0;
            inventoryDtl.IGSTAmount = 0;
            inventoryDtl.IGSTPerc = 0;
        }
        private void ApplyDiscount(Slab DiscountSlab, IInventoryDTL purchaseDtl)
        {
            if (DiscountSlab == null) { return; }
            if (DiscountSlab.Value == 0) { return; }
            if (DiscountSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                if (DiscountSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)
                {
                    purchaseDtl.SlabDiscountPerc = DiscountSlab.Value;
                    purchaseDtl.SlabDiscount = (purchaseDtl.GrossAmount * purchaseDtl.SlabDiscountPerc / 100);
                }
                purchaseDtl.NetAmount = purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount;
            }
            else if (DiscountSlab.FK_MasterValueValueType == (int)ENMVMTValueType.FLAT)
            {
                if (DiscountSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)
                {
                    if (purchaseDtl.GrossAmount != 0)
                    {
                        purchaseDtl.SlabDiscountPerc = (DiscountSlab.Value * 100) / purchaseDtl.GrossAmount;
                    }
                    purchaseDtl.SlabDiscount = (DiscountSlab.Value * purchaseDtl.Qty);
                }
                purchaseDtl.NetAmount = purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount;
            }
        }

        private void ApplyAdditionalDiscount(IInventoryDTL purchaseDtl, bool IsUpdateAddlDiscount)
        {
            if (IsUpdateAddlDiscount)
            {
                if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
                {
                    purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - ((purchaseDtl.SlabDiscount ?? 0) + (purchaseDtl.SpcialDiscount ?? 0))) * (purchaseDtl.AddnlDiscPerc ?? 0) / 100;
                }
                else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
                {
                    purchaseDtl.AddnlDiscount = ((purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount ?? 0)) * (purchaseDtl.AddnlDiscPerc ?? 0) / 100);
                }
                else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
                {
                    purchaseDtl.AddnlDiscount = ((purchaseDtl.GrossAmount - (purchaseDtl.SpcialDiscount ?? 0)) * (purchaseDtl.AddnlDiscPerc ?? 0) / 100);
                }
                else
                {
                    purchaseDtl.AddnlDiscount = (purchaseDtl.NetAmount * (purchaseDtl.AddnlDiscPerc ?? 0) / 100);
                }
                purchaseDtl.AddnlDiscount = purchaseDtl.AddnlDiscount;
            }
            purchaseDtl.NetAmount -= purchaseDtl.AddnlDiscount ?? 0;
        }
        private void ApplyExcise(Slab ExciseSlab, IInventoryDTL purchaseDtl)
        {
            if (ExciseSlab == null) { return; }
            if (ExciseSlab.Value == 0) { return; }
            if (ExciseSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.ExcisePerc = ExciseSlab.Value;
                if (ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.ExciseAmount = (purchaseDtl.GrossAmount * purchaseDtl.ExcisePerc / 100);
                }
                else if (ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.ExciseAmount = (purchaseDtl.TaxableAmount * purchaseDtl.ExcisePerc / 100);
                }
                if (ExciseSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.ExciseAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.ExciseAmount;
                }
            }
        }
        private void ApplyTax1(Slab Tax1Slab, IInventoryDTL purchaseDtl)
        {
            if (Tax1Slab == null) { return; }
            if (Tax1Slab.Value == 0) { return; }
            if (Tax1Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.Tax1Perc = Tax1Slab.Value;
                if (Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.Tax1Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax1Perc / 100);
                }
                else if (Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.Tax1Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax1Perc / 100);
                }
                else if (Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.Tax1Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount) * purchaseDtl.Tax1Perc / 100);
                }
                if (Tax1Slab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax1Amount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax1Amount;
                }
            }

        }
        private void ApplyTax2(Slab Tax2Slab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (Tax2Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax2Slab.Value == 0) { return; }
            if (Tax2Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.Tax2Perc = Tax2Slab.Value;
                if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.Tax2Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax2Perc / 100);
                }
                else if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.Tax2Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax2Perc / 100);
                }
                else if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.Tax2Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.Tax2Perc / 100);
                }
                else if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax2Slab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.Tax2Amount = (dcanotherSlabAmount * purchaseDtl.Tax2Perc / 100);
                }
                if (Tax2Slab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax2Amount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax2Amount;
                }
            }
        }
        private void ApplyTax3(Slab Tax3Slab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (Tax3Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax3Slab.Value == 0) { return; }
            if (Tax3Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.Tax3Perc = Tax3Slab.Value;
                if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.Tax3Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax3Perc / 100);
                }
                else if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.Tax3Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax3Perc / 100);
                }
                else if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.Tax3Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount + purchaseDtl.Tax2Amount) * purchaseDtl.Tax3Perc / 100);
                }
                else if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax3Slab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.Tax3Amount = (dcanotherSlabAmount * purchaseDtl.Tax3Perc / 100);
                }
                if (Tax3Slab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax3Amount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax3Amount;
                }
            }
        }
        private void ApplyAddnlTax(Slab AddnlTaxSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (AddnlTaxSlab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            int PurchaseSalesType = btnSalesType.Tag.ToInt32();
            if (AddnlTaxSlab.Value == 0) { return; }
            if (GlobalFunctions.blnKeralaFloodCess && !(PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C))
            {
                return;
            }
            if (AddnlTaxSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.AddnlTaxPerc = AddnlTaxSlab.Value;
                if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.AddnlTaxAmount = (purchaseDtl.GrossAmount * purchaseDtl.AddnlTaxPerc / 100);
                }
                else if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.AddnlTaxAmount = (purchaseDtl.TaxableAmount * purchaseDtl.AddnlTaxPerc / 100);
                }
                else if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.AddnlTaxAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount + purchaseDtl.Tax2Amount + purchaseDtl.Tax3Amount) * purchaseDtl.AddnlTaxPerc / 100);
                }
                else if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(AddnlTaxSlab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.AddnlTaxAmount = (dcanotherSlabAmount * purchaseDtl.AddnlTaxPerc / 100);
                }
                if (AddnlTaxSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.AddnlTaxAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.AddnlTaxAmount;
                }
            }
        }
        private void ApplyVAT(Slab VATSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (VATSlab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (VATSlab.Value == 0) { return; }
            if (VATSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.VATPerc = VATSlab.Value;
                if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.VATAmount = (purchaseDtl.GrossAmount * purchaseDtl.VATPerc / 100);
                }
                else if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.VATAmount = (purchaseDtl.TaxableAmount * purchaseDtl.VATPerc / 100);
                }
                else if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.VATAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.VATPerc / 100);
                }
                else if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(VATSlab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.VATAmount = (dcanotherSlabAmount * purchaseDtl.VATPerc / 100);
                }
                if (VATSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.VATAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.VATAmount;
                }
            }
        }
        private void ApplyGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db, ENMVMTTransactionType TransactionType, int? PurchaseSalesType)
        {
            if (GSTSlab == null) { return; }
            if (PurchaseSalesType == null) { return; }
            if (GSTSlab.Value == 0) { return; }
            if (GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                bool? blnInterState = IsInterStateGST(TransactionType, PurchaseSalesType.Value);
                if (blnInterState != null)
                {
                    if (blnInterState.Value)
                    {
                        purchaseDtl.IGSTPerc = GSTSlab.Value;
                        ApplyIGST(GSTSlab, purchaseDtl, db);
                    }
                    else
                    {
                        purchaseDtl.CGSTPerc = GSTSlab.Value / 2;
                        purchaseDtl.SGSTPerc = GSTSlab.Value / 2;
                        ApplyCGSTAndSGST(GSTSlab, purchaseDtl, db);

                    }
                }
            }
        }
        private void ApplyCGSTAndSGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            decimal? dcanotherSlabAmount = 0;

            if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
            {
                purchaseDtl.CGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.SGSTPerc / 100);
            }
            else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
            {
                purchaseDtl.CGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.SGSTPerc / 100);
            }
            else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
            {
                purchaseDtl.CGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.SGSTPerc / 100);
            }
            else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
            {
                dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, purchaseDtl, db);
                purchaseDtl.CGSTAmount = (dcanotherSlabAmount * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = (dcanotherSlabAmount * purchaseDtl.SGSTPerc / 100);
            }
            if (GSTSlab.AddorLess == 1)
            {
                purchaseDtl.NetAmount = purchaseDtl.NetAmount + (purchaseDtl.CGSTAmount + purchaseDtl.SGSTAmount);
            }
            else
            {
                purchaseDtl.NetAmount = purchaseDtl.NetAmount - (purchaseDtl.CGSTAmount + purchaseDtl.SGSTAmount);
            }
        }
        private void ApplyIGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            decimal? dcanotherSlabAmount = 0;
            if (GSTSlab.Value == 0) { return; }
            if (GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.IGSTPerc = GSTSlab.Value;
                if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.IGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.IGSTPerc / 100);
                }
                else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.IGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.IGSTPerc / 100);
                }
                else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.IGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.IGSTPerc / 100);
                }
                else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.IGSTAmount = (dcanotherSlabAmount * purchaseDtl.IGSTPerc / 100);
                }
                if (GSTSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.IGSTAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.IGSTAmount;
                }
            }
        }
        private decimal? getAnotherSlabAmount(int? slabTypeID, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            decimal? dcAmount = 0;
            switch (slabTypeID)
            {
                case (int)ENMVMTSlabType.TAX1:
                    dcAmount = purchaseDtl.Tax1Amount;
                    break;
                case (int)ENMVMTSlabType.TAX2:
                    dcAmount = purchaseDtl.Tax2Amount;
                    break;
                case (int)ENMVMTSlabType.TAX3:
                    dcAmount = purchaseDtl.Tax3Amount;
                    break;
                case (int)ENMVMTSlabType.VAT:
                    dcAmount = purchaseDtl.VATAmount;
                    break;
            }

            return dcAmount;
        }
        public bool? IsInterStateGST(ENMVMTTransactionType TransType, int PurchaseSalesType)
        {
            if ((int)TransType == (int)ENMVMTTransactionType.Purchase)
            {
                if (PurchaseSalesType == (int)ENMVMTPurchaseType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTPurchaseType.GSTInterStateB2BUnreg)
                {
                    return true;
                }
                else if (PurchaseSalesType == (int)ENMVMTPurchaseType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTPurchaseType.GSTIntraStateB2BUnreg)
                {
                    return false;
                }
                else
                {
                    return null;
                }
            }
            else if ((int)TransType == (int)ENMVMTTransactionType.Sales)
            {
                if (PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C)
                {
                    return true;
                }
                else if (PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C)
                {
                    return false;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        private void EditPOSItemBatch(POSDTL posdtl)
        {
            //List<ProductBatch> _entProductBatch = db.ProductBatches.Where(x => x.FK_ProductID == posdtl.FK_ProductID).ToList();
            List<BatchClass> _entProductBatch = POSCommon.GetBatchClass(posdtl.FK_ProductID ?? 0, btnDepo.Tag.ToInt32());
            BatchSelectionPOSView frmBatch = new BatchSelectionPOSView(_entProductBatch, (int)posdtl.FK_ProductID, posdtl.ProductName, ENMVMTTransactionType.POS);
            if (frmBatch.ShowDialog() == DialogResult.OK)
            {
                SelectedBatchID = frmBatch.SelectedBatchID;
                ProductRates pRate = aniHelper.GetDefaultBatchRate(db, posdtl.FK_ProductID, SelectedBatchID);
                posdtl.FK_BatchID = SelectedBatchID == 0 ? null : (int?)SelectedBatchID;
                posdtl.Rate = pRate.SalesRate;
                dgItems.Refresh();
                TaxCalculations(posdtl, true);
                CalcNetTotal(true);
                dgItems.Refresh();
                fnRefreshDisplay(posdtl);
            }
        }

        #endregion
        #region Control Events
        private void txtAddDiscPerc_Enter(object sender, EventArgs e)
        {

        }
        private void txtAddDiscPerc_Leave(object sender, EventArgs e)
        {

        }
        private void txtAddDisc_Enter(object sender, EventArgs e)
        {

        }
        private void txtAddDisc_Leave(object sender, EventArgs e)
        {

        }
        private void txtAddnlRoundoff_Enter(object sender, EventArgs e)
        {

        }
        private void txtAddnlRoundoff_Leave(object sender, EventArgs e)
        {

        }
        private void btnPlus_Click(object sender, EventArgs e)
        {
            POSDTL posdtl = getCurrent();
            if (posdtl != null)
            {
                bool isFree = dgItems.CurrentCell != null && dgItems.CurrentCell.OwningColumn.Name == colFreeQty.Name;
                if (isFree)
                    posdtl.FreeQty = posdtl.FreeQty + 1;
                else
                    posdtl.Qty = posdtl.Qty == -1 && !GlobalFunctions.blnFreeIssues ? 1 : posdtl.Qty + 1;
                if (blnPromotion) ApplyPromotion(posdtl);
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
            }
            txtBarcode.Focus();
        }
        private void btnMinus_Click(object sender, EventArgs e)
        {
            POSDTL posdtl = getCurrent();
            if (posdtl != null)
            {
                bool isFree = dgItems.CurrentCell != null && dgItems.CurrentCell.OwningColumn.Name == colFreeQty.Name;
                if (GlobalFunctions.blnAdminverificationOnPOSReturn
                    && (!isFree && posdtl.Qty == 1 || isFree && posdtl.FreeQty == 1))
                {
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
                }
                if (isFree)
                {
                    posdtl.FreeQty = posdtl.FreeQty - 1;
                }
                else
                {
                    posdtl.Qty = posdtl.Qty == 1 && !GlobalFunctions.blnFreeIssues ? -1 : posdtl.Qty - 1;
                }
                if (blnPromotion) ApplyPromotion(posdtl);
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
            }
            txtBarcode.Focus();
        }
        private void ToggleFreeQty()
        {
            POSDTL posdtl = getCurrent();
            if (posdtl != null)
            {
                if ((posdtl.FreeQty ?? 0) == 0)
                {
                    posdtl.FreeQty = posdtl.Qty;
                    posdtl.Qty = 0;
                    dgItems.CurrentCell = dgItems.CurrentRow.Cells[colFreeQty.Index];
                }
                else
                {
                    posdtl.Qty = posdtl.FreeQty;
                    posdtl.FreeQty = 0;
                    dgItems.CurrentCell = dgItems.CurrentRow.Cells[colQty.Index];
                }

                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
            }
            txtBarcode.Focus();
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgItems.Rows)
            {
                row.Cells[colslno.Name].Value = i;
                i = i + 1;
            }

        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow != null)
            {
                if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteThisItem, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                if (GlobalFunctions.blnAdminVerificationForRemoveProductFromPOSInvoice && !NewRecord)
                {
                    atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
                    if (frmAdm.ShowDialog() == DialogResult.OK)
                    {
                        if (!frmAdm.blnSuccess)
                        {
                            return;
                        }
                        else
                        {
                            dgItems.Rows.Remove(dgItems.CurrentRow);
                            SplitAdditionalDiscount(false);
                            fnRefreshDisplay(null);
                            LoadFullSerialNo();
                            RefreshProductDetailsPanel();
                        }
                    }
                }
                else
                {
                    dgItems.Rows.Remove(dgItems.CurrentRow);
                    SplitAdditionalDiscount(false);
                    fnRefreshDisplay(null);
                    LoadFullSerialNo();
                    RefreshProductDetailsPanel();
                }
            }
            txtBarcode.Focus();
        }
        private void posItemList_POSListRemove(object source, POSRemoveItemEventArgs e)
        {
            CalcNetTotal(true);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            SelectCustomerView customer = new SelectCustomerView(entCustomers);
            if (customer.ShowDialog() == DialogResult.OK)
            {
                if (customer.SelectedID != null)
                {
                    blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(customer.SelectedID.toInt32());
                    AccountLedger al = db.AccountLedgers.Where(x => x.id == customer.SelectedID).SingleOrDefault();
                    if (!blnPartyUnderCashInHand && NewRecord)
                    {
                        Party _party = db.Parties.Where(x => x.FK_Account == al.id).FirstOrDefault();
                        if (_party != null)
                        {
                            PartyDTL _PartyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == _party.id).SingleOrDefault();
                            if (GlobalFunctions.blnMultiRate && iDefaultMultirate == -1)
                            {
                                if (_PartyDTL != null && _PartyDTL.FK_Multirate != null)
                                {
                                    iBillMultirate = _PartyDTL.FK_Multirate.toInt32();
                                }
                                else
                                {
                                    iBillMultirate = 0;
                                }
                                fillMultiRate();
                                iOldBillMultirate = iBillMultirate;
                            }
                            SetCurrency(_party.FK_CurrencyHDRID.ToInt32());
                        }
                    }
                    else
                    {
                        if (GlobalFunctions.blnMultiRate && iDefaultMultirate == -1)
                        {
                            iBillMultirate = 0;
                            fillMultiRate();
                            iOldBillMultirate = iBillMultirate;
                        }

                    }

                    btnCustomer.Text = al.LedgerName;
                    btnCustomer.Tag = al.id;
                    btnCustomer.Refresh();
                    ShowPartyBalance();
                }
            }
            txtBarcode.Focus();
        }
        private void btnSalesMan_Click(object sender, EventArgs e)
        {
            SelectSalesMan salesMan = new SelectSalesMan(entSalesMans);
            if (salesMan.ShowDialog() == DialogResult.OK)
            {
                if (salesMan.SelectedID != null)
                {
                    Employee emp = db.Employees.Where(x => x.id == salesMan.SelectedID).SingleOrDefault();
                    btnSalesMan.Text = emp.Name;
                    btnSalesMan.Tag = emp.id;
                    lbluser.Text = btnSalesMan.Text;
                    btnSalesMan.Refresh();
                }
            }
            txtBarcode.Focus();
        }
        private void btnSalesType_Click(object sender, EventArgs e)
        {
            SelectSalesTypeView salesType = new SelectSalesTypeView(entSalesTypes);
            if (salesType.ShowDialog() == DialogResult.OK)
            {
                if (salesType.SelectedID != null)
                {
                    MasterValue stype = db.MasterValues.Where(x => x.id == salesType.SelectedID).SingleOrDefault();
                    btnSalesType.Text = stype.Name;
                    btnSalesType.Tag = stype.id;
                    lblsalestype.Text = btnSalesType.Text;
                    btnSalesType.Refresh();
                    if (bindDTL.DataSource != null)
                    {
                        foreach (POSDTL dtl in GlobalFunctions.entPOSDtls)
                        {
                            if (dtl.FK_ProductID != null)
                                TaxCalculations(dtl);
                        }
                        CalcNetTotal();
                    }
                    if (NewRecord)
                    {
                        GetSeqNo("");
                    }
                }
            }
            txtBarcode.Focus();
        }
        private void btnDepo_Click(object sender, EventArgs e)
        {
            SelectDepoView depot = new SelectDepoView(entDepoBranches);
            if (depot.ShowDialog() == DialogResult.OK)
            {
                if (depot.SelectedID != null)
                {
                    Branch branch = db.Branches.Where(x => x.id == depot.SelectedID).SingleOrDefault();
                    btnDepo.Text = branch.Name;
                    btnDepo.Tag = branch.id;
                    lbldepo.Text = btnDepo.Text;
                    btnDepo.Refresh();
                    if (NewRecord)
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
            }
            txtBarcode.Focus();
        }
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.Add)
            {
                e.SuppressKeyPress = true;
            }

            if (e.KeyCode == Keys.Return)
            {
                FillBarcodeDetails(txtBarcode.Text, true, e);
                SelectLastRow();
                txtBarcode.Text = "";
                dcmCurrentQty = 1;
                e.Handled = true;
            }
        }
        private void tmrGrandTotal_Tick(object sender, EventArgs e)
        {
            if (lblGrandAmount.ForeColor == Color.Green)
            {
                lblGrandAmount.ForeColor = Color.Red;
            }
            else
            {
                lblGrandAmount.ForeColor = Color.Green;
            }
            iTmr++;
            if (iTmr > 10)
            {
                iTmr = 0;
                tmrGrandTotal.Enabled = false;
            }
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            GlobalFunctions.blnPrintWhileSavingSales = chkPrintWhileSaving.Checked;
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (frmAdm.blnSuccess)
                {
                    POSSettingsView sett = new POSSettingsView();
                    if (sett.ShowDialog() == DialogResult.OK)
                    {
                        GlobalFunctions.fnLoadANILocalSettings();
                        chkPrintWhileSaving.Checked = GlobalFunctions.blnPrintWhileSavingSales;
                        initPoleDisplay();
                        using (SettingsDbEntities sdb = new SettingsDbEntities())
                        {
                            _weighScale = sdb.WeighScales.SingleOrDefault();
                        }
                        btnClear_Click(sender, e);
                    }
                    // Impliment Code Here
                }
            }
        }
        private void btnOpenCashDrawer_Click(object sender, EventArgs e)
        {
            if (!GlobalFunctions.blnDisableAdminVerificationForCashDrawerInPOS)
            {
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
            }

            // impliment
            try
            {
                OpenCashDrawer();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
        #region Form Events
        private void POSView_Load(object sender, EventArgs e)
        {
            iContextID = (int)EnContextID.ANI_POSView;
            chkPrintWhileSaving.Checked = GlobalFunctions.blnPrintWhileSavingSales;
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                //pnlLoyaltyDetails.Location = atACC.Common.atLocalSettings.Default.LoyaltyPanelLocationPOS;
                pnlLoyaltyDetails.Visible = atACC.Common.atLocalSettings.Default.blnVisibleLoyaltyDetails;
                lblRedeedmPoints.Visible = txtRedeemPoints.Visible = true;
            }
            if (GlobalFunctions.blnAddnlRoundoffInSales && !GlobalFunctions.blnEInvoicingPhase2)
            {
                lblAddlRoundOff.Visible = txtAddnlRoundoff.Visible = true;
            }

            initEntities();
            LoadPoleDisplayEntity();
            initPoleDisplay();
            LoadSettings();
            LoadMoreOptions();
            LoadDefaultSettings();
            ApplyDefaultSettings();
            PopulateFavourites();
            LoadSlabAccounts();
            ClearAll();
            GetSeqNo("");
            dgItems.Columns["colQty"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgItems.Columns["colFreeQty"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgItems.Columns["colRate"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns["colNetAmount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns["colCGST"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns["colSGST"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns["colIGST"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgItems.Columns["colVAT"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (GlobalFunctions.boolSubScriptionExpired)
            {
                btnSave.Visible = blnSaveAccess = blnEditAccess = false;
                btnCardPay.Visible = btnCashPay.Visible = btnSave.Visible;
            }
            if (btnCustomer.Left + btnCustomer.Width + btnTable.Width + 10 < btnPanelDown.Left)
            {
                btnTable.Left = btnCustomer.Left + btnCustomer.Width + 10;
                btnTable.Top = btnCustomer.Top;
            }
        }
        private void POSView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control == true && e.KeyCode == Keys.F12)
            {
                ShowStockMonitor();
            }
            if (e.Control && e.Alt)
            {
                if (e.KeyCode == Keys.D)
                {
                    ShowDiscountVoucher();
                    e.Handled = true;
                }
            }
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.N:
                        EnableSaving(true);
                        break;
                    case Keys.E: // Editing Grid Item
                        POSDTL posdtl = getCurrent();
                        EditPOSItem(posdtl);
                        break;
                    case Keys.F:
                        FindPosItem();
                        break;
                    case Keys.C:
                        btnOpenCashDrawer_Click(sender, e);
                        break;
                    case Keys.P:
                        pnlProductDetails.Visible = !pnlProductDetails.Visible;
                        RefreshProductDetailsPanel();
                        break;
                    case Keys.T:
                        btnTaxDetails_Click(sender, e);
                        break;
                    case Keys.F6:
                        btnSalesType_Click(sender, e);
                        break;
                    case Keys.F7:
                        btnTable_Click(sender, e);
                        break;
                    case Keys.F1:
                        numKeyBoardPOS1_atQtyClick(null);
                        break;
                    case Keys.F2:
                        btnDepo_Click(sender, e);
                        break;
                    case Keys.F3:
                        btnCustomer_Click(sender, e);
                        break;
                    case Keys.G:
                        POSDTL posdtl1 = getCurrent();
                        Column = "colSpecialDiscount";
                        EditPOSItem(posdtl1);
                        break;
                    case Keys.D:
                        txtAddDiscPerc.Focus();
                        break;
                    case Keys.B:
                        txtAddDisc.Focus();
                        break;
                    case Keys.R:
                        txtAddnlRoundoff.Focus();
                        break;
                    case Keys.I:
                        POSDTL posdtl2 = getCurrent();
                        if (posdtl2 != null)
                        {
                            CommonInputBox inputBox = new CommonInputBox()
                            {
                                Caption = MessageKeys.MsgItemNote,
                                Message = "",
                                Value = posdtl2.ItemNote
                            };
                            if (inputBox.ShowDialog() == DialogResult.OK)
                                posdtl2.ItemNote = inputBox.Value;
                        }
                        break;
                    case Keys.M:
                        if (txtMobileNo.Enabled) { txtMobileNo.Focus(); }
                        break;
                    case Keys.L:
                        if (pnlLoyaltyDetails.Visible) { txtRedeemPoints.Focus(); }
                        break;
                    case Keys.F10:
                        if (e.Control)
                        {
                            ANICommon.ShowSerialNumbers(getCurrent(), entPOSHdr.id, ENMVMTTransactionType.POS);
                            CalcNetTotal(true);
                        }
                        break;
                    case Keys.Q:
                        ToggleFreeQty();
                        break;
                }
                return;
            }
            switch (e.KeyCode)
            {
                case Keys.Add:
                    btnPlus_Click(sender, e);
                    break;
                case Keys.Subtract:
                    if (!(splitContainer1.ActiveControl != null && splitContainer1.ActiveControl.Name == "txtAddnlRoundoff"))
                    {
                        btnMinus_Click(sender, e);
                    }

                    break;
            }
            switch (e.KeyCode)
            {
                case Keys.F1:
                    btnCardPay_Click(sender, e);
                    break;
                case Keys.F2:
                    dgItems.Focus();
                    break;
                case Keys.F3:
                    if (!GlobalFunctions.blnEInvoicingPhase2)
                    {
                        if (GlobalFunctions.blnAdminverificationOnPOSReturn)
                        {
                            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
                            if (frmAdm.ShowDialog() == DialogResult.OK)
                            {
                                if (!frmAdm.blnSuccess)
                                {
                                    return;
                                }
                                else
                                {
                                    lblReturnMode.Visible = !lblReturnMode.Visible;
                                    txtBarcode.Focus();
                                }
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            lblReturnMode.Visible = !lblReturnMode.Visible;
                            txtBarcode.Focus();
                        }
                    }
                    break;
                case Keys.F4:
                    btnSalesMan_Click(sender, e);
                    break;
                case Keys.F5:
                    numKeyBoardPOS1_atRateClick(null);
                    break;
                case Keys.F6:
                    btnHold_Click(sender, e);
                    break;
                case Keys.F7:
                    btnRetrive_Click(sender, e);
                    break;
                case Keys.F8:
                    btnSave_Click(sender, e);
                    break;
                case Keys.F9:
                    btnClear_Click(sender, e);
                    break;
                case Keys.F10:
                    txtBarcode.Focus();
                    break;
                case Keys.F11:
                    btnCashPay_Click(sender, e);
                    txtBarcode.Focus();
                    break;
                case Keys.F12:
                    btnSaveAndPrint_Click(sender, e);
                    break;
                case Keys.PageDown:
                    chkPrintWhileSaving.Checked = false;
                    btnSave_Click(sender, e);
                    break;
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (GlobalFunctions2.blnConformBeforeClear)
            {
                if (atMessageBox.Show(MessageKeys.MsgAreYouSureTo + " " + MessageKeys.MsgClear, MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
            }
            LoadVouchers();
            ClearAll();
            GetSeqNo("");
            ApplyDefaultSettings();
            txtBarcode.Focus();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!btnSave.Enabled || !btnSave.Visible) { return; }
            SaveAndPrint(EnSaveType.Save);
            ApplyDefaultSettings();
            txtBarcode.Focus();
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            FindInvoicesView find = new FindInvoicesView(EnSaveType.Save);
            if (find.ShowDialog() == DialogResult.OK)
            {
                ReLoadData(find.SelectedID);

            }
            txtBarcode.Focus();
        }
        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!btnSave.Enabled || !btnSave.Visible) { return; }
                EnableSaving(false);
                if (!ValidateSave()) { EnableSaving(true); txtBarcode.Focus(); return; }
                POSPaymentView payment = new POSPaymentView(txtVoucherNo.Text, entPOSPayments, lblGrandAmount.Value, NumberFormat, blnPartyUnderCashInHand, iDefaultBankAccount, iDefaultBankAccountOnline);
                if (payment.ShowDialog() == DialogResult.OK)
                {
                    SaveAndPrint(EnSaveType.Payments);
                }
                txtBarcode.Focus();
                EnableSaving(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
                EnableSaving(true);
            }
        }
        private void btnHold_Click(object sender, EventArgs e)
        {
            if (!btnSave.Enabled || !btnSave.Visible) { return; }
            if (GlobalFunctions.blnEnterPartynameBeforeHold && dgItems.RowCount > 0)
            {
                CommonInputBox inputBox = new CommonInputBox();
                inputBox.Caption = MessageKeys.MsgPartysName;
                inputBox.Message = MessageKeys.MsgEnterPartyName;
                inputBox.Value = txtPartyName.Text;
                if (inputBox.ShowDialog() == DialogResult.OK)
                    txtPartyName.Text = inputBox.Value;
            }
            if (btnTable.Visible && btnTable.Tag == null)
            {
                btnTable_Click(sender, e);
            }
            if (!SaveData(EnSaveType.Hold)) return;
            if (Properties.Settings.Default.PrintWhileHolding)
            {
                PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                if (printInvoice.PrintOut("POS Hold", entPOSHdr.id, btnSalesType.Tag.ToString2().ToInt32(), GlobalFunctions.blnPrintPreview))
                {
                    SqlHelper _sqlHelper = new SqlHelper();
                    _sqlHelper.ExecuteNonQuery("update TB_ANI_POSHDR set PrintCount=isnull(PrintCount,0)+1 where id=" + entPOSHdr.id);
                }
            }
            ClearAll();
            GetSeqNo("");
            txtBarcode.Focus();
        }
        private void btnRetrive_Click(object sender, EventArgs e)
        {
            FindInvoicesView find = new FindInvoicesView(EnSaveType.Hold);
            if (find.ShowDialog() == DialogResult.OK)
            {
                ReLoadData(find.SelectedID);
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
                dtVoucherDate.Value = DateTime.Now;
            }
            txtBarcode.Focus();
        }
        private void btnDiscountVoucher_Click(object sender, EventArgs e)
        {
            if (pnlDiscountVoucher.Visible)
            {
                pnlDiscountVoucher.Visible = false;
            }
            else
            {
                pnlDiscountVoucher.Visible = true;
                ctrlDiscountVoucher.SetFocus();
            }
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {
            SalesReturnView view = new SalesReturnView();
            view.ShowDialog();
        }
        private void btnResubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                //List<EInvoiceHDR> eInvoiceHDRs = db.EInvoiceHDRs.Where(x => x.InvoiceType == "388" && (x.ACstate == "NOT_REPORTED")).ToList();
                //foreach (var invoiceHDR in eInvoiceHDRs)
                //{

                //    ReSaveData(invoiceHDR.VoucherNo);
                //    ClearAll();
                //    GetSeqNo("");
                //}

                EInvoiceHDR invoiceHDR = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == txtVoucherNo.Text);
                if (invoiceHDR != null)
                {
                    if (invoiceHDR.ACstate == "CLEARED" || invoiceHDR.ACstate == "REPORTED" || invoiceHDR.ACstate == "RESUBMITTED")
                    {
                        atMessageBox.Show("Already Submitted");
                    }
                    else if (invoiceHDR.ACstate == "NOT_CLEARED" || invoiceHDR.ACstate == "NOT_REPORTED")
                    {
                        string sVNo = txtVoucherNo.Text;

                        ReSaveData(sVNo);

                        //atMessageBox.Show("Invoice No " + sVNo + " saved as " + txtVoucherNo.Text);
                    }
                    else // Not Submitted
                    {
                        ANICommon.SignInvoiceZATCA(sqlHelper, txtVoucherNo.Text, invoiceHDR.id);
                        if (!ANICommon.SubmitInvoiceZATCA(sqlHelper, txtVoucherNo.Text))
                        {
                            ReLoadData(txtVoucherNo.Text);
                            CancelInvoice();
                        }
                    }

                }
                ClearAll();
                GetSeqNo("");
                txtBarcode.Focus();
                //atMessageBox.Show("Done");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

        }
        private void btnResubmitAll_Click(object sender, EventArgs e)
        {
            try
            {
                if (atMessageBox.Show("Are you sure to submit all", MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
                Cursor = Cursors.WaitCursor;

                List<EInvoiceHDR> eInvoiceHDRs = db.EInvoiceHDRs.Where(x => x.ACstate == null || x.ACstate.Contains("Call failed"))
                    .OrderBy(x => x.id)
                    .ToList();
                foreach (var item in eInvoiceHDRs)
                {
                    ANICommon.SignInvoiceZATCA(sqlHelper, item.VoucherNo, item.id);
                    ANICommon.SubmitInvoiceZATCA(sqlHelper, item.VoucherNo);
                }

                atMessageBox.Show("Done");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (NewRecord) { return; }
                if (GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && btnSalesMan.Tag != null
               && btnSalesMan.Tag.ToInt32() != GlobalFunctions.iLoginSalesManID)
                {
                    atMessageBox.Show("You don't have the previlege for deleting other sales man's voucher!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!GlobalFunctions.blnDisableAdminVerificationForDeleteInPOS)
                {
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
                }
                else if (atMessageBox.Show(MessageKeys.MsgAreYouSureTo + " " + btnDelete.Text.Replace("&", "") + "  ?", MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    return;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    CancelInvoice();
                }
                else
                {
                    DeleteInvoice();
                }
                LoadVouchers();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                ClearAll();
                GetSeqNo("");
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void txtAddDiscPerc_KeyUp(object sender, KeyEventArgs e)
        {
            SplitAdditionalDiscount(true);
            fnRefreshOnDiscount();
        }
        private void txtAddDisc_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateAdditionalDiscountPercentage();
            SplitAdditionalDiscount(false);
            fnRefreshOnDiscount();
        }
        private void btnTaxDetails_Click(object sender, EventArgs e)
        {
            POSTaxDetailsView frm = new POSTaxDetailsView(GlobalFunctions.entPOSDtls);
            frm.ShowDialog();
            txtBarcode.Focus();
        }

        private void txtAddnlRoundoff_KeyUp(object sender, KeyEventArgs e)
        {
            CalcGrandTotal();
        }
        #endregion
        #region Grid Methods
        private POSDTL getCurrent()
        {
            try
            {

                if (dgItems.CurrentRow != null)
                {
                    POSDTL posDTL = (POSDTL)dgItems.CurrentRow.DataBoundItem;
                    return posDTL;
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
        private void SelectLastRow()
        {
            try
            {
                if (dgItems.Rows.Count <= 0) { return; }
                dgItems.ClearSelection();
                int nRowIndex = dgItems.Rows.Count - 1;
                int nColumnIndex = colQty.Index;
                //dgItems.Rows[nRowIndex].Selected = true;
                dgItems.Rows[nRowIndex].Cells[nColumnIndex].Selected = true;
                dgItems.CurrentCell = dgItems.Rows[nRowIndex].Cells[nColumnIndex];
                //In case if you want to scroll down as well.
                dgItems.FirstDisplayedScrollingRowIndex = nRowIndex;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
        #region Grid Events                
        private void dgItems_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow != null && dgItems.CurrentRow.Index != iLastRow)
            {
                RefreshProductDetailsPanel();
                iLastRow = dgItems.CurrentRow.Index;
            }
        }

        private void dgItems_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            POSDTL posdtl = getCurrent();
            if (dgItems.CurrentCell.OwningColumn.Name == col_Batch.Name)
            {
                EditPOSItemBatch(posdtl);
            }
            else
            {
                Column = this.dgItems.CurrentCell.OwningColumn.Name;
                EditPOSItem(posdtl);
            }
            txtBarcode.Focus();
        }
        private void dgItems_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Delete)
            {
                if (dgItems.CurrentRow != null)
                {
                    if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteThisItem, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                        return;
                    }
                    if (GlobalFunctions.blnAdminVerificationForRemoveProductFromPOSInvoice && !NewRecord)
                    {
                        atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
                        if (frmAdm.ShowDialog() == DialogResult.OK)
                        {
                            if (!frmAdm.blnSuccess)
                            {
                                return;
                            }
                        }
                    }
                    dgItems.Rows.Remove(dgItems.CurrentRow);
                }
                CalcNetTotal(true);
                fnRefreshDisplay(null);
            }
        }
        private void dgItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            POSDTL posdtl = getCurrent();
            if (posdtl != null)
            {
                if (dgItems.CurrentCell.OwningColumn.Name == colDiscount.Name)
                {
                    if (posdtl.Amount > 0 && posdtl.SpcialDiscount > 0)
                    {
                        posdtl.DiscountPerc = (posdtl.SpcialDiscount.ToDecimal() / posdtl.Amount.ToDecimal()) * 100;
                    }
                    else
                    {
                        posdtl.DiscountPerc = 0;
                    }
                }
                else if (dgItems.CurrentCell.OwningColumn.Name == colRate.Name)
                {
                    TaxCalculations(posdtl, true, true, true);
                }
                if (blnPromotion) ApplyPromotion(posdtl);
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
                if (dgItems.CurrentCell.OwningColumn.Name == colQty.Name || dgItems.CurrentCell.OwningColumn.Name == colRate.Name
                    || dgItems.CurrentCell.OwningColumn.Name == colDiscount.Name)
                {
                    txtBarcode.Focus();
                }
            }
        }
        private void dgItems_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);

                }
            }
        }


        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgItems.CurrentCell.OwningColumn.Name == colQty.Name || dgItems.CurrentCell.OwningColumn.Name == colRate.Name)
            {

                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                if ((e.KeyChar == '-') && ((sender as TextBox).Text.Contains('-') == false)) return;
                if ((e.KeyChar == '-') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
        }
        #endregion
        #region Instant Payment Methods
        private void CashPay()
        {
            POSPayment entcashPay = entPOSPayments.Where(x => x.isCash == true).FirstOrDefault();
            decimal dcmPaid = 0;
            if (entcashPay != null)
            {
                dcmPaid = entcashPay.Payment.ToDecimal();
            }
            if (blnPartyUnderCashInHand)
            {
                dcmPaid = dcmActualTendered;
            }
            PaymentDenominations frm = new PaymentDenominations(lblGrandAmount.Value, NumberFormat, dcmPaid);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.dcmTendered == 0) { return; }
                if (frm.blnDisablePrint) { chkPrintWhileSaving.Checked = false; }
                entPOSPayments.Clear();
                if (!blnPartyUnderCashInHand)
                {
                    AddCashPayment(frm.dcmTendered);
                }
                else
                {
                    if (frm.dcmChange > 0)
                    {
                        if (GlobalFunctions.blnCashCardAutoPostingInPOS)
                        {
                            AddOtherPayment(Properties.Settings.Default.DefaultTerminalID, frm.dcmChange, ENMVInstrumentType.CreditCard, (int)ENMVCardTypes.MasterCard, "1", dtVoucherDate.Value, null, "", "", "", iDefaultBankAccount, iDefaultBankAccountOnline);
                        }
                        else
                        {
                            OtherPay(ENMVInstrumentType.CreditCard, frm.dcmChange);
                            return;
                        }
                    }
                }
                dcmActualTendered = frm.dcmActualTendered;
                SaveAndPrint(EnSaveType.Payments);

            }
        }
        private void OtherPay(ENMVInstrumentType instrumentType, decimal dcmChange)
        {
            POSPayment otherPay = entPOSPayments.Where(x => x.isCash == false && x.FK_MVInstrumentTypeID == (int)instrumentType).FirstOrDefault();
            CardPaymentView frm = new CardPaymentView(txtVoucherNo.Text, dcmChange, NumberFormat, instrumentType, otherPay, GetDefaultBankAccountID(instrumentType));
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.dcmTenderAmount == 0) { return; }
                entPOSPayments.Clear();
                AddOtherPayment(frm.iPayTerminalID, frm.dcmTenderAmount, instrumentType, frm.iCardTypeID, frm.sInstrumentNo, frm.dtInstrument, frm.iInstrumentStatus, frm.sTransactionID, frm.acquirementId, frm.sIssueingBankName, frm.iSelectedBankAccountID, iDefaultBankAccountOnline);
                SaveAndPrint(EnSaveType.Payments);
            }
        }
        private void OtherPay(ENMVInstrumentType instrumentType)
        {
            POSPayment otherPay = entPOSPayments.Where(x => x.isCash == false && x.FK_MVInstrumentTypeID == (int)instrumentType).FirstOrDefault();
            CardPaymentView frm = new CardPaymentView(txtVoucherNo.Text, lblGrandAmount.Value, NumberFormat, instrumentType, otherPay, GetDefaultBankAccountID(instrumentType));
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.dcmTenderAmount == 0) { return; }
                if (frm.blnDisablePrint) { chkPrintWhileSaving.Checked = false; }
                entPOSPayments.Clear();
                AddOtherPayment(frm.iPayTerminalID, frm.dcmTenderAmount, instrumentType, frm.iCardTypeID, frm.sInstrumentNo, frm.dtInstrument, frm.iInstrumentStatus, frm.sTransactionID, frm.acquirementId, frm.sIssueingBankName, frm.iSelectedBankAccountID, iDefaultBankAccountOnline);
                SaveAndPrint(EnSaveType.Payments);
            }
        }
        private void AddCashPayment(decimal dcmPaidAmount)
        {
            POSPayment payment = new POSPayment();
            payment.id = (entPOSPayments.Count + 1) * -1;
            payment.isCash = true;
            payment.Payment = dcmPaidAmount;
            payment.FK_MVInstrumentTypeID = null;
            entPOSPayments.Add(payment);
        }
        private void AddOtherPayment(int? iPaymentTerminalID, decimal dcmPaidAmount, ENMVInstrumentType instrumentType, int? iCardType, string sInstrumentNo, DateTime? instrumentDate, Int16? blnInstrumentStatus, string MerchantTransactionID, string acquirementId, string issuingBankName, int iBankAccountID, int iBankAccountIDOnline)
        {
            POSPayment payment = new POSPayment();
            payment.id = (entPOSPayments.Count + 1) * -1;
            payment.isCash = false;
            payment.Payment = dcmPaidAmount;
            payment.FK_MVInstrumentTypeID = (int)instrumentType;
            if (iCardType != null)
            {
                payment.FK_MVCardType = iCardType;
            }
            payment.InstrumentNo = sInstrumentNo;
            payment.InstrumentDate = instrumentDate;
            payment.InstrumentStatus = blnInstrumentStatus;
            if (iPaymentTerminalID != 0)
            {
                payment.FK_PaymentTerminalID = iPaymentTerminalID;
            }
            payment.acquirementId = acquirementId;
            payment.MerchantTransactionID = MerchantTransactionID;
            payment.issuingBankName = issuingBankName;
            payment.FK_AccountID = instrumentType == ENMVInstrumentType.OnlineBanking ? iBankAccountIDOnline : iBankAccountID;
            entPOSPayments.Add(payment);
        }
        private void UpdateCashPayment(decimal dcmPaidAmount)
        {
            POSPayment payment = entPOSPayments.Where(x => x.isCash == true && x.FK_MVInstrumentTypeID == null).SingleOrDefault();
            decimal dcmCurrent = payment.Payment.ToDecimal();
            payment.Payment = dcmCurrent + dcmPaidAmount;
            payment.FK_MVInstrumentTypeID = null;
        }
        #endregion
        #region Account Posting
        private void PostVoucher()
        {
            bool blnNewRecord;
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                entVoucherHdrPayment = new VoucherHDR();
                entVoucherHdrCardCommission = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entPOSHdr.FK_VoucherHdrID != null && entPOSHdr.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entPOSHdr.FK_VoucherHdrID).SingleOrDefault();
                    blnNewRecord = false;
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
            }
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = btnCustomer.Tag.ToString2().ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(CashorPartyAccountID);

            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAddnlRoundoff.Value;
            decimal dcmGrandTotal = lblGrandAmount.Value;
            decimal dcExRate = txtExRate.Value2;
            bool isOtherPaymentFound = entPOSPayments.Where(x => x.isCash == false).Any();
            decimal dcmPartyAmount, dcmOtherPaymentSum;
            if (blnPartyUnderCashInHand && isOtherPaymentFound)
            {
                dcmOtherPaymentSum = entPOSPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
            }
            else
            {
                dcmPartyAmount = lblGrandAmount.Value;
            }
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , btnCurrency.Tag.ToInt32(), lblGrandAmount.Value, txtVoucherNo.Text, "POS");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, dcmPartyAmount, dcmPartyAmount, "", txtRemarks.Text);
            //Debit Gross Amount to Sales Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, btnCustomer.Text, dcExRate, (lblGross.Value * dcExRate) * (-1), lblGross.Value * (-1), "", txtRemarks.Text);
            decimal dcmTax1, dcmTax2, dcmTax3, dcmExciseDuty, dcmVat, dcmCGST, dcmSGST, dcmIGST, dcmAddnlTax;
            dcmTax1 = GlobalFunctions.entPOSDtls.Sum(x => x.Tax1Amount).ToDecimal();
            dcmTax2 = GlobalFunctions.entPOSDtls.Sum(x => x.Tax2Amount).ToDecimal();
            dcmTax3 = GlobalFunctions.entPOSDtls.Sum(x => x.Tax3Amount).ToDecimal();
            dcmExciseDuty = GlobalFunctions.entPOSDtls.Sum(x => x.ExciseAmount).ToDecimal();
            dcmVat = GlobalFunctions.entPOSDtls.Sum(x => x.VATAmount).ToDecimal();
            dcmCGST = GlobalFunctions.entPOSDtls.Sum(x => x.CGSTAmount).ToDecimal();
            dcmSGST = GlobalFunctions.entPOSDtls.Sum(x => x.SGSTAmount).ToDecimal();
            dcmIGST = GlobalFunctions.entPOSDtls.Sum(x => x.IGSTAmount).ToDecimal();
            dcmAddnlTax = GlobalFunctions.entPOSDtls.Sum(x => x.AddnlTaxAmount).ToDecimal();
            //Tax1 Posting
            if (dcmTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, btnCustomer.Text, dcExRate, (dcmTax1 * dcExRate) * (-1), dcmTax1 * (-1), "", txtRemarks.Text);
            // Tax2 Posting
            if (dcmTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, btnCustomer.Text, dcExRate, (dcmTax2 * dcExRate) * (-1), dcmTax2 * (-1), "", txtRemarks.Text);
            // Tax3 Posting
            if (dcmTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, btnCustomer.Text, dcExRate, (dcmTax3 * dcExRate) * (-1), dcmTax3 * (-1), "", txtRemarks.Text);
            //Excise Duty
            if (dcmExciseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, btnCustomer.Text, dcExRate, (dcmExciseDuty * dcExRate) * (-1), dcmExciseDuty * (-1), "", txtRemarks.Text);
            // Credit Total Discount 
            if (lblTotDiscount.Value != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, btnCustomer.Text, dcExRate, (lblTotDiscount.Value * dcExRate), lblTotDiscount.Value, "", txtRemarks.Text);
            // Round off Posting
            if (dcTotalRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, btnCustomer.Text, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff, "", txtRemarks.Text);
            //Debit Vat
            if (dcmVat != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, btnCustomer.Text, dcExRate, (dcmVat * dcExRate) * (-1), dcmVat * (-1), "", txtRemarks.Text);
            //Debit CGST
            if (dcmCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, btnCustomer.Text, dcExRate, (dcmCGST * dcExRate) * (-1), dcmCGST * (-1), "", txtRemarks.Text);
            //Debit SGST
            if (dcmSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, btnCustomer.Text, dcExRate, (dcmSGST * dcExRate) * (-1), dcmSGST * (-1), "", txtRemarks.Text);
            //Debit IGST
            if (dcmIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, btnCustomer.Text, dcExRate, (dcmIGST * dcExRate) * (-1), dcmIGST * (-1), "", txtRemarks.Text);
            //AddnlTax
            if (dcmAddnlTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, btnCustomer.Text, dcExRate, (dcmAddnlTax * dcExRate) * (-1), dcmAddnlTax * (-1), "", txtRemarks.Text);
            // Credit Total Discount 
            if (entLoyaltyTransaction != null && entLoyaltyTransaction.LoyaltyDiscount > 0)
            {
                int iDiscountOnLoyalty = (int)ENAccountLedgers.DiscountOnLoyalty_39;
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountOnLoyalty, btnCustomer.Text, dcExRate, (entLoyaltyTransaction.LoyaltyDiscount.ToDecimal() * dcExRate), entLoyaltyTransaction.LoyaltyDiscount.ToDecimal(), "", txtRemarks.Text);
            }
            //Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
            {
                int iDiscountVoucherAccountID = db.DiscountVouchers
                                        .Where(x => x.id == ctrlDiscountVoucher.DiscountVoucherID)
                                        .SingleOrDefault().FK_DiscountAccountID.ToInt32();
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountVoucherAccountID, btnCustomer.Text, dcExRate, ctrlDiscountVoucher.Discount.ToDecimal() * dcExRate, ctrlDiscountVoucher.Discount.ToDecimal(), "", txtRemarks.Text);
            }
            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            entAnalysisDTLs = entPOSAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTLs);

            #region Payment Posting

            bool blnNewPayment;
            entPOSHdr.FK_PaymentHDRID = db.POSHDRs.Where(x => x.id == entPOSHdr.id).Select(x => x.FK_PaymentHDRID).SingleOrDefault();
            entVoucherHdrPayment = aniHelper.GetVoucherHDR(db, NewRecord, entPOSHdr.FK_PaymentHDRID, out blnNewPayment);

            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entPOSPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value
                    , btnCurrency.Tag.ToInt32(), lblGrandAmount.Value, txtVoucherNo.Text, "POS-PAY");

            }
            foreach (POSPayment payment in entPOSPayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        // Debit to Cash Account
                        int iCashAccID = iDefaultCash != 0 ? iDefaultCash : (int)ENAccountLedgers.CashAccount_10;
                        string sParticulars = aniHelper.getLedNameFromAccountID(iCashAccID);
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccID, btnCustomer.Text, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        // Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sParticulars, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }

                }
                #endregion
                #region Non Cash
                else
                {
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        // Debit to Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, payment.FK_AccountID.ToInt32(), "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        //Debit to Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, payment.FK_AccountID.ToInt32(), "Cheque Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD)
                    {
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, payment.FK_AccountID.ToInt32(), "Other Payment", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking)
                    {
                        // Debit to Online Payment Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.OnlinePaymentReceived_192, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Online Payment Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, payment.FK_AccountID.ToInt32(), "Online Payment Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Online Payment Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.OnlinePaymentReceived_192, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {
                        // Debit to Ewallet Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.EWalletReceived_191, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "EWallet Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, payment.FK_AccountID.ToInt32(), "EWallet Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Ewallet Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.EWalletReceived_191, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                }
                #endregion
            }
            if (entVoucherDtlsPayment.Count > 0)
            {
                aniHelper.PostVoucher(blnNewPayment, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false, entAnalysisDTLs);
            }
            else if (entPOSHdr.FK_PaymentHDRID != null && entPOSHdr.FK_PaymentHDRID != 0)
            {
                aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref db);
            }
            #endregion

            #region Salesman Commission

            bool blnNewSalemanComm;
            entPOSHdr.FK_SalesmanCommissionVoucherHDRID = db.POSHDRs.Where(x => x.id == entPOSHdr.id).Select(x => x.FK_SalesmanCommissionVoucherHDRID).SingleOrDefault();
            entVoucherHdrSalesmanCommission = aniHelper.GetVoucherHDR(db, NewRecord, entPOSHdr.FK_SalesmanCommissionVoucherHDRID, out blnNewSalemanComm);

            atACCContextEntities db1 = atContext.CreateContext();

            int SalesmanCommissionAccID = 51;
            if (TotalSalesmanCommissionValue != 0 && GlobalFunctions.blnEnableSalesmanCommissionInSales)
            {
                List<VoucherDTL> entVoucherDtlSalesmanCommission = new List<VoucherDTL>();
                if (entVoucherHdrSalesmanCommission.id == 0)
                {
                    entVoucherHdrSalesmanCommission.id = -2;
                }
                aniHelper.DecorateVoucherHdr(entVoucherHdrSalesmanCommission, iContextID, "", dtVoucherDate.Value
                   , iCurrencyID, lblGrandAmount.Value, txtVoucherNo.Text, "POS-SM-COM");
                var salesmanDtls = from pd in GlobalFunctions.entPOSDtls
                                   group pd by pd.FK_SalesManID into grp
                                   select new { SalesmanID = grp.Key, Amount = grp.Sum(x => x.SalesmanCommision) };
                foreach (var item in salesmanDtls)
                {
                    int SalesManid = item.SalesmanID.ToInt32();
                    Employee emp = db1.Employees.Where(x => x.id == SalesManid).SingleOrDefault();
                    int SalesmanLedgerID = emp.FK_Account.toInt32();
                    aniHelper.AddVoucherDtl(entVoucherDtlSalesmanCommission, -2, SalesmanLedgerID, "Salesman Commission", dcExRate, (item.Amount.ToDecimal() * dcExRate) * (-1), item.Amount.ToDecimal() * (-1), "", txtRemarks.Text);
                    aniHelper.AddVoucherDtl(entVoucherDtlSalesmanCommission, -2, SalesmanCommissionAccID, emp.Name, dcExRate, (item.Amount.ToDecimal() * dcExRate), item.Amount.ToDecimal(), "", txtRemarks.Text);
                }

                aniHelper.PostVoucher(blnNewSalemanComm, entVoucherHdrSalesmanCommission, entVoucherDtlSalesmanCommission, ref db, false, entAnalysisDTLs);
            }
            else if (entPOSHdr.FK_SalesmanCommissionVoucherHDRID != null && entPOSHdr.FK_SalesmanCommissionVoucherHDRID != 0 && GlobalFunctions.blnEnableSalesmanCommissionInSales)
            {
                aniHelper.DeleteVoucher(entPOSHdr.FK_SalesmanCommissionVoucherHDRID, ref db);
            }
            #endregion

            #region Card Commission Posting
            if (GlobalFunctions.blnCardCommision)
            {
                bool blnNewCardCommission;
                entPOSHdr.FK_CardCommissionVoucherHDRID = db.POSHDRs.Where(x => x.id == entPOSHdr.id).Select(x => x.FK_CardCommissionVoucherHDRID).SingleOrDefault();
                entVoucherHdrCardCommission = aniHelper.GetVoucherHDR(db, NewRecord, entPOSHdr.FK_CardCommissionVoucherHDRID, out blnNewCardCommission);

                List<VoucherDTL> entVoucherDtlsCardCommission = new List<VoucherDTL>();
                if (entPOSPayments.Count() > 0) // Payment Found
                {
                    if (entVoucherHdrCardCommission.id == 0)
                    {
                        entVoucherHdrCardCommission.id = -5;
                    }
                    //Voucher Hdr Entry
                    aniHelper.DecorateVoucherHdr(entVoucherHdrCardCommission, iContextID, "", dtVoucherDate.Value
                        , iCurrencyID, lblGrandAmount.Value, txtVoucherNo.Text, "POS-CC-COM");

                }

                int iCardCommAccountID = (int)ENAccountLedgers.ProvisionforCardCommission_193;
                string SCardCommAccountName = aniHelper.getLedNameFromAccountID(iCardCommAccountID);
                foreach (POSPayment payment in entPOSPayments)
                {
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        MasterValue mvCard = db.MasterValues.FirstOrDefault(x => x.id == payment.FK_MVCardType);
                        if (mvCard != null && mvCard.Value.ToDecimal() > 0)
                        {
                            decimal dcCardCommAmount = payment.Payment.ToDecimal() * mvCard.Value.ToDecimal() / 100;
                            decimal dcVATRate = db.Slabs.Select(x => x.Value).Max().ToDecimal();
                            decimal dcCardCommVatAmount = dcCardCommAmount * dcVATRate / 100;
                            decimal dCardCommNetAmount = dcCardCommAmount + dcCardCommVatAmount;
                            int iSelectedBankAccount = payment.FK_AccountID == null ? iDefaultBankAccount : (int)payment.FK_AccountID;
                            string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                            CardCommissionValue += dcCardCommAmount;

                            // Debit to Card Commision
                            aniHelper.AddVoucherDtl(entVoucherDtlsCardCommission, -1, iCardCommAccountID, sBankName, dcExRate, dcCardCommAmount * dcExRate, dcCardCommAmount, "", txtRemarks.Text);
                            // Debit to vat on exp
                            aniHelper.AddVoucherDtl(entVoucherDtlsCardCommission, -1, (int)ENAccountLedgers.VATonExpenses_302430, sBankName, dcExRate, dcCardCommVatAmount * dcExRate, dcCardCommVatAmount, "", txtRemarks.Text);
                            //Credit Bank Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsCardCommission, -1, iSelectedBankAccount, SCardCommAccountName, dcExRate, (dCardCommNetAmount * dcExRate) * (-1), dCardCommNetAmount * (-1), "", txtRemarks.Text);
                        }

                    }
                }
                if (entVoucherDtlsCardCommission.Count > 0)
                {
                    aniHelper.PostVoucher(blnNewCardCommission, entVoucherHdrCardCommission, entVoucherDtlsCardCommission, ref db, false, entAnalysisDTLs);
                }
                else if (entPOSHdr.FK_CardCommissionVoucherHDRID != null && entPOSHdr.FK_CardCommissionVoucherHDRID != 0)
                {
                    aniHelper.DeleteVoucher(entPOSHdr.FK_CardCommissionVoucherHDRID, ref db);
                }
            }
            #endregion


        }

        #endregion
        #region Control Events
        private void btnCashPay_Click(object sender, EventArgs e)
        {
            CashPay();
            txtBarcode.Focus();
        }
        private void btnCardPay_Click(object sender, EventArgs e)
        {
            OtherPay(ENMVInstrumentType.CreditCard);
        }
        private void txtMobileNo_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Home) { return; }
            if (e.KeyCode == Keys.End) { return; }
            if (e.KeyCode == Keys.Back) { return; }
            if (e.KeyCode == Keys.Return) { return; }
            if (e.KeyCode == Keys.Escape) { return; }
            if (e.KeyCode == Keys.F9) { return; }
            if (e.KeyCode == Keys.F8) { return; }
            if (chCurrentMobileNoKey == "") { return; }
            e.Handled = true;
            POSLoyaltyCustomerSearchView frm = new POSLoyaltyCustomerSearchView(chCurrentMobileNoKey, true, btnCustomer.Tag.ToInt32());
            frm.StartPosition = FormStartPosition.CenterParent;
            //frm.Top = txtMobileNo.Top;
            //frm.Left = txtMobileNo.Left;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtMobileNo.Text = frm.SelectedMobileNo;
                txtPartyName.Text = frm.SelectedCustomerName;
                if (GlobalFunctions.blnEnableLoyaltyCard)
                {
                    if (entLoyaltyTransaction == null)
                    {
                        entLoyaltyTransaction = new LoyaltyTransaction();
                    }
                    if (frm.SelectedCardID != 0)
                    {
                        entLoyaltyTransaction.FK_LoyaltyCardID = frm.SelectedCardID;
                    }
                    entLoyaltyTransaction.FK_LoyaltyCustomerID = frm.SelectedCustomerID;
                    lblPreviousBillPoints.Value = getAvailablePoints();
                    SplitAdditionalDiscount(false);
                    txtRedeemPoints.Value = 0;
                    lblLoyaltyDiscount.Value = 0;
                    lblLoyaltyDiscountPercentage.Value = 0;
                    CalcGrandTotal();
                    if (GlobalFunctions.blnShowLoyaltyHistoryWhileMobileNumberSelection)
                    {
                        btnShowLoyaltyHistory_Click(sender, e);
                    }
                }
                if (GlobalFunctions.blnMultirateInLoyaltyCustomer)
                {
                    LoyaltyCustomer _cust = db.LoyaltyCustomers.Where(x => x.MobileNo == frm.SelectedMobileNo).FirstOrDefault();
                    if (_cust != null && _cust.FK_MultiRateID != null && iDefaultMultirate == -1)
                    {
                        iBillMultirate = _cust.FK_MultiRateID.ToInt32();
                        fillMultiRate();
                        iOldBillMultirate = iBillMultirate;
                    }
                }

            }
            chCurrentMobileNoKey = "";
        }
        private void txtMobileNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            chCurrentMobileNoKey = e.KeyChar.ToString();
        }
        private void txtRedeemPoints_Validating(object sender, CancelEventArgs e)
        {
            getPointDiscount();
            CalcGrandTotal();
        }
        private void btnShowLoyaltyDetails_Click(object sender, EventArgs e)
        {
            pnlLoyaltyDetails.Visible = !pnlLoyaltyDetails.Visible;
            if (pnlLoyaltyDetails.Visible == true)
            { txtRedeemPoints.Focus(); }
            else { txtBarcode.Focus(); }
        }
        private void btnShowLoyaltyHistory_Click(object sender, EventArgs e)
        {
            if (entLoyaltyTransaction == null) { atMessageBox.Show("Select Customer!"); return; }
            if (entLoyaltyTransaction.FK_LoyaltyCustomerID == null) { atMessageBox.Show("Select Customer!"); return; }
            LoyaltyPointHistoryView frm = new LoyaltyPointHistoryView(entLoyaltyTransaction.FK_LoyaltyCustomerID.toInt32(), dtVoucherDate.Value);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnLoyaltyClose_Click(object sender, EventArgs e)
        {
            pnlLoyaltyDetails.Visible = false;
        }
        private void POSView_FormClosing(object sender, FormClosingEventArgs e)
        {
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PrintWhileSavingSales, chkPrintWhileSaving.Checked);
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                atACC.Common.atLocalSettings.Default.blnVisibleLoyaltyDetails = pnlLoyaltyDetails.Visible;
                if (pnlLoyaltyDetails.Location.X > 0 && pnlLoyaltyDetails.Location.Y > 0)
                {
                    atACC.Common.atLocalSettings.Default.LoyaltyPanelLocationPOS = pnlLoyaltyDetails.Location;
                }
            }
            SaveColumnWidth();
        }
        private void dgItems_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }
        private void btnWeighScale_Click(object sender, EventArgs e)
        {
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (frmAdm.blnSuccess)
                {
                    WeighScaleSettingView sett = new WeighScaleSettingView();
                    if (sett.ShowDialog() == DialogResult.OK)
                    {
                        using (SettingsDbEntities sdb = new SettingsDbEntities())
                        {
                            _weighScale = sdb.WeighScales.SingleOrDefault();
                        }
                    }

                }
            }
            txtBarcode.Focus();
        }
        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabMoreOptions;
            pnlSelected2.Left = btnMoreOptions.Left;
        }
        private void btnFavourite_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabFavourite;
            pnlSelected2.Left = btnFavourite.Left;
        }
        private void btnPanelDown_Click(object sender, EventArgs e)
        {
            btnPanelDown.Visible = false;
            btnPanelUp.Visible = true;
            ExpandMain(25);
            //pnlSearch.Height = 125;
            //pnlMain.Top = pnlHeader.Height + pnlSearch.Height;
            //pnlMain.Height -= 75;
        }
        private void btnPanelUp_Click(object sender, EventArgs e)
        {
            btnPanelDown.Visible = true;
            btnPanelUp.Visible = false;
            ExpandMain(-25);
            //pnlSearch.Height = 50;
            //pnlMain.Top = pnlHeader.Height + pnlSearch.Height;
            //pnlMain.Height += 75;
            txtBarcode.Focus();
        }
        private void ExpandMain(int iExp)
        {
            for (int i = 0; i < 75; i += Math.Abs(iExp))
            {
                pnlSearch.Height += iExp;
                pnlMain.Top += iExp;
                pnlMain.Height -= iExp;

            }
        }
        private void numKeyBoardPOS1_atQtyClick(object source)
        {
            if (GlobalFunctions.blnReadQtyFromBarcodeInPOS && txtBarcode.Text != "")
            {
                dcmCurrentQty = txtBarcode.Value;
                if (dcmCurrentQty == 0) dcmCurrentQty = 1;
                txtBarcode.SelectAll();
            }
            else if (dgItems.CurrentRow != null)
            {
                dgItems.Focus();
                dgItems.CurrentCell = dgItems.CurrentRow.Cells[colQty.Name];
            }
        }
        private void numKeyBoardPOS1_atRateClick(object source)
        {
            if (dgItems.CurrentRow != null)
            {
                dgItems.Focus();
                dgItems.CurrentCell = dgItems.CurrentRow.Cells[colRate.Name];
            }
        }
        private void btnLookup_Click(object sender, EventArgs e)
        {
            int iDepoID = btnDepo.Tag == null ? 0 : btnDepo.Tag.ToInt32();
            ItemSearchPOSView frm = new ItemSearchPOSView("", ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null, iDepoID);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.DepoID = btnDepo.Tag.ToString().ToInt32();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                int SelectedProductRateID;
                SelectedProductRateID = frm.SelectedProductRateID;
                int _SelectedProductID = frm.selectedProductID;
                if (frm.selectedProductID == 0)
                {
                    atACC.ANI.Masters.ProductView prd = new Masters.ProductView(frm.selectedProductCode, frm.selectedProductName);
                    if (prd.ShowDialog() == DialogResult.OK)
                    {
                        _SelectedProductID = prd.SelectedProductID;
                        SelectedProductRateID = 0;
                    }
                }

                if (SelectedProductRateID != 0)
                {
                    FillProductRateBarcode(SelectedProductRateID);
                }
                else if (_SelectedProductID != 0 && !GlobalFunctions.blnBatchSelectionInPOS && !GlobalFunctions.blnShowRateEditWindow && !GlobalFunctions.blnUserTypeInPOS)
                {
                    string SelectedProductBarccode = db.Products.Where(x => x.id == _SelectedProductID).Select(x => x.Code).SingleOrDefault();
                    FillBarcodeDetails(SelectedProductBarccode);
                }
                else
                {
                    Product product = db.Products.Where(x => x.id == _SelectedProductID).SingleOrDefault();
                    if (product != null)
                    {
                        if (GlobalFunctions.blnBatchSelectionInPOS)
                        {
                            //List<ProductBatch> _entProductBatch = db.ProductBatches.Where(x => x.FK_ProductID == product.id).ToList();
                            List<BatchClass> _entProductBatch = POSCommon.GetBatchClass(product.id, btnDepo.Tag.ToInt32());
                            if (_entProductBatch.Count > 0)
                            {
                                BatchSelectionPOSView frmBatch = new BatchSelectionPOSView(_entProductBatch, product.id, product.Name, ENMVMTTransactionType.POS);
                                if (frmBatch.ShowDialog() == DialogResult.OK)
                                {
                                    SelectedBatchID = frmBatch.SelectedBatchID;
                                    ProductRates pRate = aniHelper.GetDefaultBatchRate(db, product.id, SelectedBatchID);
                                    if (!GlobalFunctions.blnShowRateEditWindow)
                                    {
                                        string SelectedBatchBarccode = pRate.BatchBarcode ?? "";
                                        if (SelectedBatchBarccode != "")
                                        {
                                            FillBarcodeDetails(SelectedBatchBarccode);
                                        }
                                        else
                                        {
                                            AddProduct(product, null, SelectedBatchID, (decimal)pRate.SalesRate);
                                            LoaddgItemCombo();
                                        }
                                    }
                                    else
                                    {
                                        POSDTL _posdtl = AddProduct(product, null, SelectedBatchID, (decimal)pRate.SalesRate);
                                        if (_posdtl != null)
                                        {
                                            Column = "colRate";
                                            EditPOSItem(_posdtl);
                                        }
                                    }
                                }
                                LoaddgItemCombo();
                            }
                            else
                            {
                                POSDTL _posdtl = AddProduct(product);
                                if (GlobalFunctions.blnShowRateEditWindow && _posdtl != null)
                                {
                                    Column = "colRate";
                                    EditPOSItem(_posdtl);
                                }

                            }

                        }
                        else
                        {
                            POSDTL _posdtl = AddProduct(product);
                            if (GlobalFunctions.blnShowRateEditWindow && _posdtl != null)
                            {
                                EditPOSItem(_posdtl);
                            }

                        }
                    }

                }
                SelectLastRow();
            }
            txtBarcode.Focus();
        }

        private static string SelectUserType1(Product product)
        {
            if (GlobalFunctions.blnUserTypeInPOS)
            {
                List<UserType1> entUserType1 = GlobalFunctions.GetProductUserType1(product.id);
                if (entUserType1.Count > 0)
                {
                    UserTypeSelectionPOSView frmUserType = new UserTypeSelectionPOSView(entUserType1, product.id, product.Name, ENMVMTTransactionType.POS);
                    if (frmUserType.ShowDialog() == DialogResult.OK)
                    {
                        return frmUserType.SelectedTypeName;
                    }
                }
            }
            return "";
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == '+' || e.KeyChar == '-')
            //{
            //    e.Handled = true;
            //}
        }
        private void tmrDateTime_Tick(object sender, EventArgs e)
        {
            if (NewRecord)
            {
                lblcurrentdatetime.Text = DateTime.Now.ToString();
            }

        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void lbluser_Click(object sender, EventArgs e)
        {

        }
        private void paggedMoreOptions_Load(object sender, EventArgs e)
        {

        }
        private void txtRedeemPoints_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                getPointDiscount();
                CalcGrandTotal();
            }
        }
        private void btnSeperator10_Click(object sender, EventArgs e)
        {

        }
        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {

        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (btnSalesType.Tag == null)
            {
                atMessageBox.Show(MessageKeys.MsgSalesTypeMustbBeSelected);
                return;
            }
            if (entPOSHdr.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return;
            }
            if (entPOSHdr.id != 0)
            {
                PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                if (printInvoice.PrintOut("POS", entPOSHdr.id, btnSalesType.Tag.ToString2().ToInt32(), GlobalFunctions.blnPrintPreview))
                {
                    SqlHelper _sqlHelper = new SqlHelper();
                    _sqlHelper.ExecuteNonQuery("update TB_ANI_POSHDR set PrintCount=isnull(PrintCount,0)+1 where id=" + entPOSHdr.id);
                }
            }
        }
        private void txtAddDiscPerc_Validating(object sender, CancelEventArgs e)
        {
            if (GlobalFunctions.dcmUserDiscountPercentage != 0)
            {
                if (txtAddDiscPerc.Value > GlobalFunctions.dcmUserDiscountPercentage)
                {
                    errPvdr.SetError(txtAddDiscPerc, MessageKeys.MsgDiscountPercMustBeLessThan + GlobalFunctions.dcmUserDiscountPercentage + MessageKeys.MsgForThisUser);
                    txtAddDiscPerc.Value = 0;
                    txtAddDisc.Value = 0;
                    SplitAdditionalDiscount(false);
                    e.Cancel = true;
                }
            }
        }

        private void btnProductDetClose_Click(object sender, EventArgs e)
        {
            pnlProductDetails.Visible = false;
        }

        private void btn_TextChanged(object sender, EventArgs e)
        {
            SetFontSize((Button)sender);
        }

        private void tmrHolded_Tick(object sender, EventArgs e)
        {
            if (lblHoldMsg.ForeColor == Color.White)
            {
                lblHoldMsg.ForeColor = Color.Red;
            }
            else
            {
                lblHoldMsg.ForeColor = Color.White;
            }
            iTmrHold++;
            if (iTmrHold > 4)
            {
                iTmrHold = 0;
                tmrHolded.Enabled = false;
                lblHoldMsg.Visible = false;
            }
        }

        private void lblHoldStatus_VisibleChanged(object sender, EventArgs e)
        {
            if (lblHoldStatus.Visible) lblHoldMsg.Visible = false;
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            SelectTableView tableView = new SelectTableView(entTables);
            if (tableView.ShowDialog() == DialogResult.OK)
            {
                if (tableView.SelectedID != null)
                {
                    MasterValue stype = db.MasterValues.Where(x => x.id == tableView.SelectedID).SingleOrDefault();
                    btnTable.Text = stype.Name;
                    btnTable.Tag = stype.id;
                    lblTable.Text = btnTable.Text;
                    btnTable.Refresh();
                }
            }
            if (tableView.NewClicked)
                entTables = aniHelper.GetMasterValues(db, ENMasterTypeT4.POSTables);
            txtBarcode.Focus();
        }

        private void btnLanguage_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show("Are you sure to change language", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                GlobalFunctions2.LanguageCulture = GlobalFunctions2.LanguageCulture == "ar-QA" ? "en-US" : "ar-QA";
                this.Close();
            }

        }

        private void chkDateLock_CheckedChanged(object sender, EventArgs e)
        {
            dtVoucherDate.Enabled = chkDateLock.Checked;
        }

        private void btnToggleQty_Click(object sender, EventArgs e)
        {
            ToggleFreeQty();
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                ZATCAResultView view = new ZATCAResultView(txtVoucherNo.Text);
                view.ShowDialog();
            }
        }

        private void lblAuto_Click(object sender, EventArgs e)
        {
            txtAddDisc.Value = 0;
            SplitAdditionalDiscount(false);
            decimal dcRounded = Math.Floor(lblGrandAmount.Value);
            decimal dcDiff = lblGrandAmount.Value - dcRounded;
            do
            {
                txtAddDisc.Value = dcDiff;
                SplitAdditionalDiscount(false);
                dcDiff -= Convert.ToDecimal(1.0 / Math.Pow(10, GlobalFunctions.CompanyNoofDecimals));
            } while (lblGrandAmount.Value < dcRounded);
            CalculateAdditionalDiscountPercentage();
            fnRefreshOnDiscount();
        }

        private void dgItems_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            string sCurrentColName = dgItems.CurrentCell.OwningColumn.Name;
            if (sCurrentColName == colQty.Name || sCurrentColName == colRate.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() > GlobalFunctions.dcQtyRateLimit)
                {
                    Console.Beep(600, 1000);
                    atMessageBox.Show("Limit exceed for the column " + dgItems.CurrentCell.OwningColumn.HeaderText);
                    e.Cancel = true;
                }
            }
        }

        private void btnCurrency_Click(object sender, EventArgs e)
        {
            SelectCurrencyView currencyView = new SelectCurrencyView(entCurrencys);
            if (currencyView.ShowDialog() == DialogResult.OK)
            {
                if (currencyView.SelectedID != null)
                {
                    SetCurrency(currencyView.SelectedID.toInt32());

                }
            }
        }
        private void txtExRate_Enter(object sender, EventArgs e)
        {
            previousExRate = txtExRate.Value2;
        }
        private void txtExRate_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyExRate();
        }
        private void numkeypad_atEnterClick(object source)
        {
            txtBarcode.Focus();
        }

        private void txtBarcode_ImeModeChanged(object sender, EventArgs e)
        {

        }

        private void btnDiscountClose_Click(object sender, EventArgs e)
        {
            pnlDiscountVoucher.Visible = false;
        }

        private void ctrlDiscountVoucher_DiscountChanged(object sender, KeyEventArgs e)
        {
            if (e.IsNumericKey())
            {
                CalcGrandTotal();
            }
        }

        private void ctrlDiscountVoucher_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DiscountVocherPanelMouseDownLocation = e.Location;
            }
        }

        private void ctrlDiscountVoucher_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                pnlDiscountVoucher.Left += e.X - DiscountVocherPanelMouseDownLocation.X;
                pnlDiscountVoucher.Top += e.Y - DiscountVocherPanelMouseDownLocation.Y;
            }
        }

        private void btnTouchableProductList_Click(object sender, EventArgs e)
        {
            TouchableProductListView frm = new TouchableProductListView(this);
            frm.StartPosition = FormStartPosition.Manual;
            frm.Left = Screen.PrimaryScreen.Bounds.Width - frm.Width;
            frm.Top = 0;
            frm.ShowDialog();
        }
        private void btnItemSearch_Click(object sender, EventArgs e)
        {
            FindPosItem();
        }
        private void btnReturnMode_Click(object sender, EventArgs e)
        {
            if (GlobalFunctions.blnAdminverificationOnPOSReturn)
            {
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
            }
            if (lblReturnMode.Visible == false)
            {
                lblReturnMode.Visible = true;
                txtBarcode.Focus();
            }
            else
            {
                lblReturnMode.Visible = false;
                txtBarcode.Focus();
            }
        }
        private void dgItems_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void lblRoundoff_Click(object sender, EventArgs e)
        {

        }
        private void lblLoyaltyDiscountPercentage_Click(object sender, EventArgs e)
        {

        }

        private void lblLoyaltyDiscount_Click(object sender, EventArgs e)
        {

        }
        #endregion
        #region Pending Works
        // page hold

        // User Wise Settings
        // Favourite Products

        #endregion
    }
}
