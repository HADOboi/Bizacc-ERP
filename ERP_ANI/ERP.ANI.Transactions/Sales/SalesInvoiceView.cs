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
using System.Reflection;
using LocalORM;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.ANI.Transactions.Sales.SubForms;
using Aspose.Cells.Drawing;


namespace atACC.ANI.Transactions
{
    public partial class SalesInvoiceView : SearchFormBase2
    {
        #region Private Variables
        
        byte[] bytesToSend = new byte[1] { 0x0C }; // send hex code 0C to clear screen
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        Point LoyaltyPanelMouseDownLocation;
        Point DiscountVocherPanelMouseDownLocation;
        List<Product> entProducts;
        List<ProductBatch> entProductBatches;
        List<ProductUnit> entProductUnits;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        List<MultiRate> entMultirates;
        string chCurrentMobileNoKey;
        List<SalesDTL> entSalesDTLs;
        List<SalesDTL> entOldSalesDTLs;
        List<SalesAdjustment> entSalesAdjustments;
        List<SalesAdjustment> entOldSalesAdjustments;
        List<SalesAnalysisDTL> entSalesAnalysisDTLs;
        List<SalesAnalysisDTL> entOldSalesAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        List<int?> entOldProjects;
        string _strSalesID;
        DiscountVoucherTransaction entDiscountVoucherTransaction;
        SalesHDR entSalesHDR;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entSalesAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        List<Employee> entSalesMans;
        List<Agent> entAgents;
        List<Employee> entDoctors;
        List<MasterValue> entCountries;
        PoleDisplay entPoleDisplay;
        VoucherHDR entVoucherHdr;
        UIHelper uiHelper;
        SqlHelper sqlHelper;
        bool onLoad = false;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultSalesAccount,iDefaultSalesType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        bool blnSanctioningRequired = false;
        int iDefaultMultirate;
        List<OrderSalesMapping> entOrderSalesMappingsOld;
        List<EstimationSalesMapping> entEstimationSalesMappingsOld;
        List<DeliveryNoteSalesMapping> entDeliveryNoteSalesMappingOld;
        List<PurchaseSalesProjectMapping> entPurchaseSalesProjectMappingOld;
        ENMVMTTransactionType transType;
        List<MasterValue> entStateCodes;
        LoyaltyTransaction entLoyaltyTransaction;
        int iBillMultirate;
        string sKeyChar = "";
        bool blnOnMerging = false;
        List<SalesPayment> entSalesPayments;
        List<SalesPayment> entOldSalesPayments;
        private bool blnPartyUnderCashInHand = false;
        VoucherHDR entVoucherHdrPayment;
        VoucherHDR entVoucherHdrAgentCommission;
        VoucherHDR entVoucherHDRAgentCommissionPayment;
        VoucherHDR entVoucherHdrSalesmanCommission;
        VoucherHDR entVoucherHdrCardCommission;
        int iDefaultBankAccount;
        int iDefaultBankAccountID;
        int iDefaultOnlineBankAccountID;
        Bank entDefaultBank;
        List<UpDownData> _Vouchers;
        SerializationHelper _serHelper;
        decimal dcmPreviousBillAmount;
        decimal AgentCommissionValue = 0;
        int AgentPay = 0;
        decimal AgentCommissionValuefromView = 0;
        decimal PrevAgentCommissionPerc = 0;
        int AgentLedgerID;
        decimal SalesmanCommissionValue = 0;
        decimal CardCommissionValue = 0;
        int SalesmanLedgerID;
        WeighScale _weighScale;
        bool isDialogMode = false;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        bool blnExpression = false;
        DataTable dtOldEstMappDTL;
        DataTable dtOldEstMappHDR;
        DataTable dtOldOrdMappDTL;
        DataTable dtOldOrdMappHDR;
        DataTable dtOldDNMappDTL;
        DataTable dtOldDNMappHDR;
        DataTable dtOldPIMappDTL;
        DataTable dtOldPIMappHDR;
        DataTable dtOldMappHDR;
        BundlingClass bundlingClass;
        bool IsKeyDownHandled = false;
        int? _iSalesInvoiceID, _iEstimationHDRId, _iAgentID, _iPartyAccID;
        string sResubmitVoucherNo;
        DeliveryNoteView frmDN;
        //Stopwatch stopwatch;
        #endregion

        #region Public Properties
        public int SelectedVoucherID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public decimal SelectedVoucherGrandTotal { get; set; }
        
        #endregion

        #region SlabCalculations
        private void TaxCalculations(IInventoryDTL salesDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
        {
			aniHelper.TaxCalculations(salesDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.Sales, cell, cmbSalesType.SelectedValue.ToString2().ToInt32(), blnUpdateAddDiscAmount);
        }
        #endregion

		#region AdditionalDiscount Calculations
		private void CalculateAdditionalDiscountPercentage()
		{
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entSalesDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal()+ entSalesDTLs.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal() + entSalesDTLs.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				lblGross.Value = entSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

				if(lblGross.Value > 0 && txtAddDiscAmount.Value > 0)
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
			if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                //SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - (SalesDTL.SlabDiscount + SalesDTL.SpcialDiscount)) * SalesDTL.AddnlDiscPerc;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                // SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - SalesDTL.SlabDiscount) * SalesDTL.AddnlDiscPerc;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                // SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - SalesDTL.SpcialDiscount) * SalesDTL.AddnlDiscPerc;
            }
			else
			{
				SplitAddnlDiscountGross(blnFromPercentage);
			}
			CalcNetTotal(blnFromPercentage);
		}
		private void SplitAddnlDiscountGross(bool blnFromPercentage)
		{
			if(entSalesDTLs.Count <= 0) { return; }
			lblGross.Value = entSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
			foreach(SalesDTL SalesDTL in entSalesDTLs)
			{
				if(SalesDTL.FK_ProductID != null)
				{
					SalesDTL.GrossAmount = (SalesDTL.Qty * SalesDTL.Rate).ToDecimal();
					SalesDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
					SalesDTL.AddnlDiscount = SalesDTL.GrossAmount * SalesDTL.AddnlDiscPerc / 100;
					SalesDTL.AddnlDiscount = Math2.Round(SalesDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
					TaxCalculations(SalesDTL);
				}
			}
			dgDetails.Refresh();

			//Adjust round off diff
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entSalesDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				SalesDTL pdtl = entSalesDTLs.First();
				pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				TaxCalculations(pdtl, null, false);
				dgDetails.Refresh();
			}
			else
			{
				txtAddDiscAmount.Value = entSalesDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
			}
		}
		#endregion

        #region Constructor
        public SalesInvoiceView()
        {
            //stopwatch = Stopwatch.StartNew();
            InitializeComponent();
            dgDetails.sGridID= "5BE6E8D9-939D-49F9-B153-18E69374CFDA";
            db = atContext.CreateContext();
            _serHelper = new SerializationHelper();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            uiHelper = new UIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_SalesInvoice;
			transType = ENMVMTTransactionType.Sales;
            bindSalesDTL.AddingNew += new AddingNewEventHandler(bindSalesDTL_AddingNew);
            btnAgainstSO.Visible = GlobalFunctions.blnEnableSalesOrder;
            btnAgainstSE.Visible = GlobalFunctions.blnEnableSalesEstimation;
            btnDN.Visible = GlobalFunctions.blnEnableDeliveryNote;
            btnPI.Visible = GlobalFunctions.blnGenerateSalesForProjectUsingPurchase;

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

            ToolStripMenuItem mnuSendEmail = new ToolStripMenuItem();
            mnuSendEmail.BackColor = Color.White;
            mnuSendEmail.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendEmail.Text = "Send Email";
            mnuSendEmail.Image = Properties.Resources.Mail;
            mnuSendEmail.Click += new EventHandler(mnuSendEmail_Click);
            ShareMenu.Items.Add(mnuSendEmail);

            ToolStripMenuItem mnuMR = new ToolStripMenuItem();
            mnuMR.BackColor = Color.White;
            mnuMR.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuMR.Text = "Copy from MR";
            mnuMR.Image = Properties.Resources.Copy;
            mnuMR.Click += new EventHandler(mnuCallMR_Click);
            ShareMenu.Items.Add(mnuMR);

            ToolStripMenuItem mnuStockTransfer = new ToolStripMenuItem();
            mnuStockTransfer.BackColor = Color.White;
            mnuStockTransfer.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuStockTransfer.Text = "Copy from Stock Receipt";
            mnuStockTransfer.Image = Properties.Resources.Copy;
            mnuStockTransfer.Click += new EventHandler(mnuCallStockTransfer_Click);
            ShareMenu.Items.Add(mnuStockTransfer);
            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                ToolStripMenuItem mnuReSub = new ToolStripMenuItem();
                mnuReSub.BackColor = Color.White;
                mnuReSub.Font = new Font("Open Sans", 10, FontStyle.Regular);
                mnuReSub.Text = "Resubmit All";
                //mnuReSub.Image = Properties.Resources.Copy;
                mnuReSub.Click += new EventHandler(mnuCallReSub_Click);
                ShareMenu.Items.Add(mnuReSub);
                btnResubmit.Visible = true;
                EditButton.Visible = DeleteButton.Visible = false;
                ANICommon.ZConnString = sqlHelper.getConnectionString().Replace(" ", ",");
            }
            
        }
        public SalesInvoiceView(int? VoucherID) : this()
        {
            //InitializeComponent();
            isDialogMode = true;
            if (VoucherID != null)
            {
                SelectedVoucherID = VoucherID.Value;
            }

        }
        public SalesInvoiceView(int? iSalesInvoiceID,int? iEstimationHDRId,int? iAgentID,int? iPartyAccID) :this()
        {
            _iSalesInvoiceID = iSalesInvoiceID;
            _iEstimationHDRId = iEstimationHDRId;
            _iAgentID = iAgentID;
            _iPartyAccID = iPartyAccID;
        }
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
           
            SendEmail();

        }
        void mnuCallMR_Click(object sender, EventArgs e)
        {
            int DepotID = cmbDepo.SelectedValue.ToInt32();
            MRListView frm = new MRListView(NumberFormat, DepotID);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.iSelectedID == 0) { return; }
                FillFromMR(frm.iSelectedID);
            }
        }
        void mnuCallReSub_Click(object sender, EventArgs e)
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

                //List<EInvoiceHDR> invoiceHDRs = db.EInvoiceHDRs.Where(x => x.InvoiceType == "388" &&
                //    (x.ACstate == null || x.ACstate.Contains("Call failed") ||
                //     x.ACstate == "NOT_CLEARED" || x.ACstate == "NOT_REPORTED"))
                //    .ToList();
                //foreach (EInvoiceHDR invoiceHDR in invoiceHDRs)
                //{
                //    if (invoiceHDR.ACstate == null || invoiceHDR.ACstate.Contains("Call failed")) // Not Submitted
                //    {
                //        ANICommon.SignInvoiceZATCA(sqlHelper, invoiceHDR.VoucherNo);
                //        if (!ANICommon.SubmitInvoiceZATCA(sqlHelper, invoiceHDR.VoucherNo))
                //        {
                //            ReLoadData(invoiceHDR.VoucherNo);
                //            CancelInvoice();
                //        }
                //    }
                //    else
                //    {
                //        ReSaveData(invoiceHDR.VoucherNo);
                //    }
                //}
                //NewClick();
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
        void mnuCallStockTransfer_Click(object sender, EventArgs e)
        {
            int DepotID = cmbDepo.SelectedValue.ToInt32();
            StockReceiptListView frm = new StockReceiptListView(NumberFormat, DepotID);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.iSelectedID == 0) { return; }
                FillFromStockReceipt(frm.iSelectedID);
            }
        }
        void mnuExport_Click(object sender, EventArgs e)
        {
            ExportSales();
        }
        void mnuImport_Click(object sender, EventArgs e)
        {
            ImportSales();
        }
        void bindSalesDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindSalesDTL.Count)
            {
                bindSalesDTL.RemoveAt(bindSalesDTL.Count - 1);
            }

        }
        #endregion

        #region Public Methods
        private void ShowToolTip()
        {
            ToolTip tooltip;
            tooltip = new ToolTip();
            tooltip.SetToolTip(btnPayments, MessageKeys.MsgPayments + "Ctrl+P & F4" );
            
        }
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            _Vouchers = db.SalesHDRs.OrderByDescending(x => x.id)
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Where(x=>(GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).Take(1000).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0){ txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;   
        }
        public override void ReLoadData(string sVNo)
            {
                db = atContext.CreateContext();
                int _id=db.SalesHDRs
                    .Where(x => x.VoucherNo == sVNo
                    && x.FinancialPeriodID==GlobalFunctions.CurrentFiscalPeriodID
                    ).Select(x => x.id).FirstOrDefault();
                if (_id != 0)
                {
                    ReLoadData(_id);
                    onPopulate();
                    AfterOnPopulate();                
                }
                else
                {
                    int iTypeID = cmbSalesType.SelectedValue == null ? 0 : cmbSalesType.SelectedValue.ToInt32();
                    string sEnteredVNO = txtVoucherNo.Text;
                    NewClick();
                    cmbSalesType.SelectedValue = iTypeID;
                    txtVoucherNo.Text = sEnteredVNO;
                
                }
            }
        public override void ReLoadData(int SalesHDRID)
        {
            lblpreviousBillAmount.Text = "";
            dcmPreviousBillAmount = 0;
                db = atContext.CreateContext();
                onLoad = true;
                entSalesHDR = db.SalesHDRs.Where(x => x.id == SalesHDRID).SingleOrDefault();
            if (entSalesHDR != null)
            {
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entSalesHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entSalesHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesAccount
                if (entSalesAccounts.Where(x => x.id == entSalesHDR.FK_SalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entSalesHDR.FK_SalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entSalesHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entSalesHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
                    objLib.fnFillCombo(ref col_Depot, new List<Branch>(entdepoBranches), "Name", "id");
                }
                #endregion

                #region Saleman
                if(entSalesHDR.FK_SalesmanID != null)
                {
                    if (entSalesMans.Where(x => x.id == entSalesHDR.FK_SalesmanID).ToList().Count == 0)
                    {
                        Employee _Salesman = new Employee();
                        _Salesman = db.Employees.Where(x => x.id == entSalesHDR.FK_SalesmanID).SingleOrDefault();
                        entSalesMans.Add(_Salesman);
                        objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
                    }
                }
                #endregion

                #region Agent
                if (entSalesHDR.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entSalesHDR.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entSalesHDR.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion

                
                #endregion

                NewRecord = false;
                txtVoucherNo.Text = entSalesHDR.VoucherNo;
                dtVoucherDate.Value = entSalesHDR.VoucherDate.Value;
                entLoyaltyTransaction = db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                    && x.VType == "SI"
                    && x.FinancialPeriodID==GlobalFunctions.CurrentFiscalPeriodID
                    ).SingleOrDefault();
                if (entSalesHDR.FK_AgentCommissionVoucherHDRID != null && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    List<VoucherDTL> AgentCommissionDTL = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entSalesHDR.FK_AgentCommissionVoucherHDRID && x.FK_AccountID != 45).ToList();
                    AgentCommissionValue = AgentCommissionDTL.Select(x => x.HomeCurrencyAmount.ToDecimal()*(-1)).FirstOrDefault();
                    PrevAgentCommissionPerc = AgentCommissionValue / (entSalesHDR.GrandTotal.Value * entSalesHDR.ExRate.Value) * 100; 

                }
                if (entSalesHDR.FK_AgentCommissionPaymentHDRID != null)
                {
                    AgentPay = 1;
                }
                else { AgentPay = 0; }

                cmbDepo.SelectedValue = entSalesHDR.FK_DepoBranchID;
                txtAdnlRoundoff.Value = entSalesHDR.AddnlRoundoff.ToDecimal();
               
                if (entSalesHDR.CashOrCredit.toBool())
                {
                    radCash.Checked = true;
                    radCredit.Checked = false;
                }
                else
                {
                    radCash.Checked = false;
                    radCredit.Checked = true;
                }
                cmbParty.SelectedValue = entSalesHDR.FK_CashAccountID;
                cmbSalesAccount.SelectedValue = entSalesHDR.FK_SalesAccountID;
                cmbCurrency.SelectedValue = entSalesHDR.FK_CurrencyHdrID;
                cmbSalesType.SelectedValue = entSalesHDR.FK_SalesType;
                if (!entSalesHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else if (GlobalFunctions.blnEInvoicingPhase2)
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
                    }
                    else
                    {
                        lblStatus.Text = "Not Saved";
                        SaveButton.Visible = true;
                    }
                    lblStatus.Visible = true;
                }
                else if (entSalesHDR.Cancelled.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblStatus.Visible = true;
                    //EditButton.Visible = SaveButton.Visible = false;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    //EditButton.Visible = SaveButton.Visible = true;
                    
                }

                txtExRate.Value2 = entSalesHDR.ExRate.ToDecimal();
                txtDueDays.Value = entSalesHDR.DueDays.ToDecimal();
                txtPartyName.Text = entSalesHDR.PartysName;
                txtRemarks.Text = entSalesHDR.Remarks;
                txtAddDiscAmount.Value = entSalesHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entSalesHDR.AddnlDiscountPerc.ToDecimal();
                if (entSalesHDR.FK_SalesmanID != null)
                { cmbSalesMan.SelectedValue = entSalesHDR.FK_SalesmanID; }
                else { cmbSalesMan.SelectedIndex = -1; }
                if (entSalesHDR.FK_AgentID != null)
                { cmbAgent.SelectedValue = entSalesHDR.FK_AgentID; }
                else { cmbAgent.SelectedIndex = -1; }
                

                txtMobile.Text = entSalesHDR.MobileNumber.ToString();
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

                txtCardNo.Text = entSalesHDR.CardNumber.ToString();
                var CurrentDtl = (from pdtl in db.SalesDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_SalesHDRID == entSalesHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal() + x.pdtl.AddnlAmount.ToDecimal();
                    if(col_OtherUnit.Visible)
                        x.pdtl.OtherUnit = aniHelper.GetQtyinOtherUnit(x.pdtl.FK_ProductID, x.pdtl.Qty, x.pdtl.FreeQty, x.pdtl.FK_UnitID);
                });
                entSalesDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldSalesDTLs = new List<SalesDTL>(entSalesDTLs);
                entSalesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                entOldSalesAdjustments = new List<SalesAdjustment>(entSalesAdjustments);
                entSalesAnalysisDTLs = db.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                entOldSalesAnalysisDTLs = new List<SalesAnalysisDTL>(entSalesAnalysisDTLs);
                List<BarcodeTransaction> entBarcodeTransactions = db.BarcodeTransactions.Where(x => x.FK_TransactionID == entSalesHDR.id
                    && x.FK_TransactionTypeID == (int)ENMVMTTransactionType.Sales).ToList();
                bool blnGridAllowNew = true;
                foreach (SalesDTL stkdtl in entSalesDTLs)
                {
                    if (stkdtl.FK_ProductID != null)
                    {
                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.Sales, stkdtl.FK_ProductID, entSalesHDR.id, stkdtl.id);
                        if (blnExpression)
                        {
                            stkdtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesDTLID == stkdtl.id).ToList();
                        }
                        #region FillBarcode
                        //if(entBarcodeTransactions.Where(x => x.FK_TransactionDTLID == stkdtl.id).ToList().Count == 1)
                        //{
                        //    stkdtl.iBarcode = entBarcodeTransactions.Where(x => x.FK_TransactionDTLID == stkdtl.id).SingleOrDefault().FK_ProductRateID;
                        //}
                        #endregion
                        #region Filling Order Mapping DTL
                        entOrderSalesMappingsOld = db.OrderSalesMappings
                .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id).ToList();
                        OrderSalesMapping siOrderMapp = entOrderSalesMappingsOld
                            .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id && x.FK_SalesInvoiceDTLID == stkdtl.id).SingleOrDefault();
                        if (siOrderMapp != null)
                        {
                            stkdtl.SalesOrderHDRID = siOrderMapp.FK_SalesOrderHDRID;
                            stkdtl.SalesOrderDTLID = siOrderMapp.FK_SalesOrderDTLID;
                           //  blnGridAllowNew = false; Commented for vstar by lenin
                        }
                        #endregion
                        #region Filling Estimation Mapping DTL
                        entEstimationSalesMappingsOld = db.EstimationSalesMappings
                .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id).ToList();
                        EstimationSalesMapping siEstimationMapp = entEstimationSalesMappingsOld
                            .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id && x.FK_SalesInvoiceDTLID == stkdtl.id).SingleOrDefault();
                        if (siEstimationMapp != null)
                        {
                            stkdtl.SalesEstimationHDRID = siEstimationMapp.FK_SalesEstimationHDRID;
                            stkdtl.SalesEstimationDTLID = siEstimationMapp.FK_SalesEstimationDTLID;
                            blnGridAllowNew = false;
                        }
                        #endregion
                        #region Filling DeliveryNote Mapping DTL
                        entDeliveryNoteSalesMappingOld = db.DeliveryNoteSalesMappings
                .Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                        DeliveryNoteSalesMapping dnMapp = entDeliveryNoteSalesMappingOld
                            .Where(x => x.FK_SalesHDRID == entSalesHDR.id && x.FK_SalesDTLID == stkdtl.id).SingleOrDefault();
                        if (dnMapp != null)
                        {
                            stkdtl.DeliveryNoteHDRID = dnMapp.FK_DeliveryNoteHDRID;
                            stkdtl.DeliveryNoteDTLID = dnMapp.FK_DeliveryNoteDTLID;
                            blnGridAllowNew = false;
                        }
                        #endregion
                        #region Filling Purchase Mapping DTL
                        entPurchaseSalesProjectMappingOld = db.PurchaseSalesProjectMappings
                .Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                        PurchaseSalesProjectMapping piMapp = entPurchaseSalesProjectMappingOld
                            .Where(x => x.FK_SalesHDRID == entSalesHDR.id && x.FK_SalesDTLID == stkdtl.id).SingleOrDefault();
                        if (piMapp != null)
                        {
                            stkdtl.PurchaseHDRID = piMapp.FK_PurchaseHDRID;
                            stkdtl.PurchaseDTLID = piMapp.FK_PurchaseDTLID;
                        }
                        #endregion
                    }
                }
               
                entSalesPayments = db.SalesPayments.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                entOldSalesPayments = new List<SalesPayment>(entSalesPayments);
				bindSalesDTL.AllowNew = blnGridAllowNew;

                var DNRes = (from dn in db.DeliveryNoteHDRs
                           join mapp in db.DeliveryNoteSalesMappings on dn.id equals mapp.FK_DeliveryNoteHDRID
                           where mapp.FK_SalesHDRID == SalesHDRID
                           orderby dn.id
                           select dn.VoucherNo).Distinct().ToList();
                if (DNRes.Count > 0)
                {
                    string sdeliveryNotes = String.Join(",", DNRes);
                    btnDN.Text = sdeliveryNotes;
                    tooltip.ToolTipTitle = MessageKeys.MsgDeliveryNote;
                    tooltip.SetToolTip(btnDN, sdeliveryNotes);
                }
                else 
                {
                    btnDN.Text = MessageKeys.MsgDN;
                    tooltip.Tag = null;
                    tooltip.SetToolTip(btnDN, "");
                }
                var ESRes = (from es in db.SalesEstimationHDRs
                             join mapp in db.EstimationSalesMappings on es.id equals mapp.FK_SalesEstimationHDRID
                             where mapp.FK_SalesInvoiceHDRID == SalesHDRID
                             orderby es.id
                             select es.VoucherNo).Distinct().ToList();
                if (ESRes.Count > 0)
                {
                    string sEstimations = String.Join(",", ESRes);
                    btnAgainstSE.Text = sEstimations;
                    tooltip.ToolTipTitle = MessageKeys.MsgEstimation;
                    tooltip.SetToolTip(btnAgainstSE, sEstimations);
                }
                else
                {
                    btnAgainstSE.Text = MessageKeys.MsgEstimation;
                    tooltip.Tag = null;
                    tooltip.SetToolTip(btnAgainstSE, "");
                }
                var ORDRes = (from ord in db.SalesOrderHDRs
                              join mapp in db.OrderSalesMappings on ord.id equals mapp.FK_SalesOrderHDRID
                              where mapp.FK_SalesInvoiceHDRID == SalesHDRID
                              orderby ord.id
                              select ord.VoucherNo).Distinct().ToList();
                if (ORDRes.Count > 0)
                {
                    string sOrders = String.Join(",", ORDRes);
                    btnAgainstSO.Text = sOrders;
                    tooltip.ToolTipTitle = MessageKeys.MsgOrder;
                    tooltip.SetToolTip(btnAgainstSO, sOrders);
                }
                else
                {
                    btnAgainstSO.Text = MessageKeys.MsgOrder;
                    tooltip.Tag = null;
                    tooltip.SetToolTip(btnAgainstSO, "");
                }
                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
                {
                    DiscountVoucherTransaction discountVoucherTransaction = db.DiscountVoucherTransactions.Where(x =>
                                                   x.FK_TransactionTypeID == (int)ENMVMTTransactionType.Sales &&
                                                   x.VoucherNo == entSalesHDR.VoucherNo).SingleOrDefault();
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
                    ctrlDiscountVoucher.Enabled = false;
                }
                #endregion
              
                BindGrid();
                ReloadGridCombos();
                CalcTotalAdjustments();
                CalcNetTotal();
                LoadFullSerialNo();
                #region Purchase Cost
                if (GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                {
                    lblPurchaseCost.Value = (from psd in db.PurchaseSalesDataMappings
                                          join pd in db.PurchaseDTLs on psd.FK_PurchaseDTLID equals pd.id
                                          where psd.FK_SalesHDRID == entSalesHDR.id
                                          select pd.Rate * psd.Qty).Sum().ToDecimal();
                    lblPurchaseProfit.Value = lblGross.Value - lblPurchaseCost.Value;
                }
                #endregion
                onLoad = false;
                PartialPaid();
              
            }
        }
        
        #endregion

        #region Private Methods
        private bool IsProductionReferenceExist()
        {
            return sqlHelper.ExecuteScalar("select count(id) from TB_PRD_ProductionReceiptHDR where FK_SalesHDRID = " + entSalesHDR.id).ToInt32() > 0;
        }
        private void ShowDiscountVoucher()
        {
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                pnlDiscountVoucher.Visible = true;
                ctrlDiscountVoucher.SetFocus();
            }
        }
        private string getDeliveryNotes()
        {
            if (!GlobalFunctions.blnSalesTracking) { return ""; }
            string sDeliveryNotes="";
            var _salesOrders= entSalesDTLs.Select(x => x.SalesOrderHDRID).Distinct();
            foreach(var orderid in _salesOrders)
            {
                if (orderid == null) { continue; }
                DataSet dsOrders = new DataSet();
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.SqlParameters = new List<SqlParameter>();
                SqlParameter _paramOrderID = new SqlParameter("OrderID", SqlDbType.Int);
                _paramOrderID.Value = (int)orderid;
                _sqlhelper.SqlParameters.Add(_paramOrderID);
                dsOrders= _sqlhelper.ExecuteProcedure("spGetDeliveryNotes");
                if(dsOrders.Tables[0].Rows.Count>0)
                {
                    sDeliveryNotes = sDeliveryNotes + dsOrders.Tables[0].Rows[0][0].ToString() + ",";
                }
            }
            if(sDeliveryNotes.Length>0)
            {
                sDeliveryNotes = sDeliveryNotes.Substring(0,sDeliveryNotes.Length-1);
            }
            return sDeliveryNotes;
        }
        private bool SendSMSParty()
        {
            if (cmbParty.SelectedValue == null) { return false; }
            if (SMSHelper.SMSPartyTemplateFileName.Trim() == "") { MessageBox.Show("SMS party template not set!");return false; }
            string sMobileNumber = "", sCustomerName = "";
            int iPartyAccountID = cmbParty.SelectedValue.ToInt32();
            try
            {
                blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
                if (!blnPartyUnderCashInHand)
                {
                    sCustomerName = cmbParty.Text;
                    PartyDTL partydtl = (from pty in db.Parties
                                         join dtl in db.PartyDTLs on pty.id equals dtl.FK_PartyID
                                         where pty.FK_Account == iPartyAccountID
                                         select dtl
                                   ).FirstOrDefault();

                    // db.PartyDTLs.Where(x => x.FK_PartyID == iPartyAccountID).FirstOrDefault();
                    if (partydtl != null)
                    {
                        sMobileNumber = partydtl.MobileNumber;
                    }
                    else
                    {
                        SupplierDTL supplier = (from pty in db.Suppliers
                                                join dtl in db.SupplierDTLs on pty.id equals dtl.FK_SupplierID
                                                where pty.FK_Account == iPartyAccountID
                                                select dtl
                                     ).FirstOrDefault();
                        if (supplier != null)
                        {
                            sMobileNumber = supplier.MobileNumber;
                        }
                    }
                }
                else
                {
                    sCustomerName = txtPartyName.Text;
                }
                if (txtMobile.Text != "")
                {
                    sMobileNumber = txtMobile.Text;
                }
                if (sMobileNumber.Trim() == "") { return false; }
                if (sCustomerName.Trim() == "") { return false; }
                string sMessage = File.ReadAllText(SMSHelper.SMSPartyTemplateFileName);
                sMessage = sMessage.Replace("@CustomerName@", sCustomerName);
                sMessage = sMessage.Replace("@BillAmt@", lblGrandTotal.Value.ToString(NumberFormat));
                sMessage = sMessage.Replace("@BillDate@", dtVoucherDate.Value.ToString());
                sMessage = sMessage.Replace("@VoucherNo@", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@Discount@", txtAddDiscAmount.Value.ToString(NumberFormat));

                string sResult = SMSHelper.SendSMSBash(sMobileNumber, sMessage);
                MessageBox.Show("SMS : " + sResult);
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        private bool SendSMSAgent()
        {
            string sMobileNumber = "";
            string sAgentName = "";
            if (!GlobalFunctions.blnShowAgentInSales) { return false; }
            if (cmbAgent.SelectedValue == null) { return false; }
            try
            {
                int iAgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                AgentDTL _agentdtl = db.AgentDTLs.Where(x => x.FK_AgentID == iAgentID).SingleOrDefault();
                if (_agentdtl != null)
                {
                    sMobileNumber = _agentdtl.MobileNumber.ToString();
                }
                sAgentName = cmbAgent.Text;
                if (sMobileNumber.Trim() == "") { return false; }
                if (sAgentName.Trim() == "") { return false; }
                string sMessage = File.ReadAllText(SMSHelper.SMSAgentTemplateFileName);
                sMessage = sMessage.Replace("@Party@", cmbParty.Text);
                sMessage = sMessage.Replace("@AgentName@", sAgentName);
                sMessage = sMessage.Replace("@CommissionAmt@", AgentCommissionValue.ToString(NumberFormat));
                sMessage = sMessage.Replace("@BillDate@", dtVoucherDate.Value.ToString());
                sMessage = sMessage.Replace("@VoucherNo@", txtVoucherNo.Text);

                string sResult = SMSHelper.SendSMSBash(sMobileNumber, sMessage);
                MessageBox.Show("SMS " + sResult);
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        private void CopyInvoiceData()
        {
            SalesHDRDataAssigning();
            CopyPaste.ClearData();
            CopyPaste.entSalesHDR = entSalesHDR;
            CopyPaste.entSalesDTL = new List<SalesDTL>(entSalesDTLs);
            CopyPaste.entSalesAdjustment = new List<SalesAdjustment>(entSalesAdjustments);
            CopyPaste.entSalesAnalysisDTL = new List<SalesAnalysisDTL>(entSalesAnalysisDTLs);
            CopyPaste.entSalesPayment = new List<SalesPayment>(entSalesPayments);
            CopyPaste.blnCopied = true;
        }
        private void PasteInvoiceData()
        {
            if (!CopyPaste.blnCopied) 
            {
                atMessageBox.Show("Nothing copied!");
                return;
            }
            if (CopyPaste.entSalesHDR!=null)
            {
                int iDtlCount = CopyPaste.entSalesDTL.Count;
                if (iDtlCount == 0) { return; }
                if (atMessageBox.Show("Are you sure to paste copied invoice data ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                txtAddDiscAmount.Value = CopyPaste.entSalesHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = CopyPaste.entSalesHDR.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = CopyPaste.entSalesHDR.AddnlRoundoff.ToDecimal();
                entSalesHDR.DocThru = CopyPaste.entSalesHDR.DocThru;
                entSalesHDR.DueDays = CopyPaste.entSalesHDR.DueDays;
                cmbCurrency.SelectedValue = CopyPaste.entSalesHDR.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = CopyPaste.entSalesHDR.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = CopyPaste.entSalesHDR.FK_SalesAccountID;
                cmbSalesType.SelectedValue = CopyPaste.entSalesHDR.FK_SalesType;
                entSalesHDR.Mode = CopyPaste.entSalesHDR.Mode;
                entSalesHDR.Note1 = CopyPaste.entSalesHDR.Note1;
                entSalesHDR.Note2 = CopyPaste.entSalesHDR.Note2;
                txtMobile.Text = CopyPaste.entSalesHDR.MobileNumber;

                entSalesHDR.Note3 = CopyPaste.entSalesHDR.Note3;
                entSalesHDR.Note4 = CopyPaste.entSalesHDR.Note4;
                entSalesHDR.Note5 = CopyPaste.entSalesHDR.Note5;
                entSalesHDR.Transport = CopyPaste.entSalesHDR.Transport;
                entSalesHDR.Cases = CopyPaste.entSalesHDR.Cases;
                entSalesHDR.Notes = CopyPaste.entSalesHDR.Notes;
                txtPartyName.Text = CopyPaste.entSalesHDR.PartysName;
                entSalesHDR.RRMRNO = CopyPaste.entSalesHDR.RRMRNO;

                entSalesHDR.Remarks = CopyPaste.entSalesHDR.Remarks;
                entSalesHDR.DeliveryDate = CopyPaste.entSalesHDR.DeliveryDate;
                entSalesHDR.FK_StateCode = CopyPaste.entSalesHDR.FK_StateCode;
                entSalesHDR.ShippingContactPerson = CopyPaste.entSalesHDR.ShippingContactPerson;
                entSalesHDR.ShippingAddress1 = CopyPaste.entSalesHDR.ShippingAddress1;
                entSalesHDR.ShippingAddress2 = CopyPaste.entSalesHDR.ShippingAddress2;
                entSalesHDR.ShippingAddress3 = CopyPaste.entSalesHDR.ShippingAddress3;
                entSalesHDR.FK_MVCountryID = CopyPaste.entSalesHDR.FK_MVCountryID;
                entSalesHDR.ShippingPhoneNumber = CopyPaste.entSalesHDR.ShippingPhoneNumber;
                entSalesHDR.ShippingRemarks = CopyPaste.entSalesHDR.ShippingRemarks;

                #region Copying Adjustment
                entSalesAdjustments.Clear();
                foreach (SalesAdjustment adj in CopyPaste.entSalesAdjustment)
                {
                    SalesAdjustment piAdj = new SalesAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                entSalesAnalysisDTLs.Clear();
                foreach (SalesAnalysisDTL analysis in CopyPaste.entSalesAnalysisDTL)
                {
                    SalesAnalysisDTL siAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
                #region Copying DTL Data
                entSalesDTLs.Clear();
                foreach (SalesDTL dtl in CopyPaste.entSalesDTL)
                {
                    int iProductID = dtl.FK_ProductID.toInt32();
                    Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                    SalesDTL salesDtl = new SalesDTL();
                    salesDtl.FK_ProductID = dtl.FK_ProductID;
                    salesDtl.SalesEstimationHDRID = dtl.SalesEstimationHDRID;
                    salesDtl.SalesEstimationDTLID = dtl.SalesEstimationDTLID;
                    salesDtl.ProductCode = p.Code;
                    salesDtl.ProductName = p.Name;
                    salesDtl.ItemNote = dtl.ItemNote;
                    salesDtl.FK_BatchID = dtl.FK_BatchID;
                    salesDtl.FK_UnitID = dtl.FK_UnitID;
                    salesDtl.FK_RateID = dtl.FK_RateID;
                    salesDtl.UserType1 = dtl.UserType1;
                    salesDtl.UserType2 = dtl.UserType2;
                    salesDtl.UserType3 = dtl.UserType3;
                    salesDtl.UserType4 = dtl.UserType4;
                    salesDtl.Rate = dtl.Rate;
                    salesDtl.Qty = dtl.Qty;
                    salesDtl.Amount = dtl.Amount;
                    salesDtl.SlabDiscountPerc = dtl.SlabDiscountPerc;
                    salesDtl.SlabDiscount = dtl.SlabDiscount;
                    salesDtl.AddnlDiscount = dtl.AddnlDiscount;
                    salesDtl.TaxableAmount = dtl.TaxableAmount;
                    salesDtl.CGSTPerc = dtl.CGSTPerc;
                    salesDtl.CGSTAmount = dtl.CGSTAmount;
                    salesDtl.SGSTPerc = dtl.SGSTPerc;
                    salesDtl.SGSTAmount = dtl.SGSTAmount;
                    salesDtl.IGSTPerc = dtl.IGSTPerc;
                    salesDtl.IGSTAmount = dtl.IGSTAmount;
                    salesDtl.VATPerc = dtl.VATPerc;
                    salesDtl.VATAmount = dtl.VATAmount;
                    salesDtl.ExcisePerc = dtl.ExcisePerc;
                    salesDtl.ExciseAmount = dtl.ExciseAmount;
                    salesDtl.Tax1Perc = dtl.Tax1Perc;
                    salesDtl.Tax1Amount = dtl.Tax1Amount;
                    salesDtl.Tax2Perc = dtl.Tax2Perc;
                    salesDtl.Tax2Amount = dtl.Tax2Amount;
                    salesDtl.Tax3Perc = dtl.Tax3Perc;
                    salesDtl.Tax3Amount = dtl.Tax3Amount;
                    salesDtl.AddnlTaxPerc = dtl.AddnlTaxPerc;
                    salesDtl.AddnlTaxAmount = dtl.AddnlTaxAmount;
                    salesDtl.InclusiveRate = dtl.InclusiveRate;
                    salesDtl.NetAmount = dtl.NetAmount;
                    // salesDtl.FK_ProductRateID = dtl.FK_ProductRateID;
                    salesDtl.DiscountPerc = dtl.DiscountPerc;
                    salesDtl.SpcialDiscount = dtl.SpcialDiscount;
                    salesDtl.AddnlDiscPerc = dtl.AddnlDiscPerc;
                    salesDtl.FreeQty = dtl.FreeQty;
                    salesDtl.FK_TAX1SlabID = dtl.FK_TAX1SlabID;
                    salesDtl.FK_TAX2SlabID = dtl.FK_TAX2SlabID;
                    salesDtl.FK_TAX3SlabID = dtl.FK_TAX3SlabID;
                    salesDtl.FK_AddnlTaxSlabID = dtl.FK_AddnlTaxSlabID;
                    salesDtl.FK_VATSlabID = dtl.FK_VATSlabID;
                    salesDtl.FK_DiscountSlabID = dtl.FK_DiscountSlabID;
                    salesDtl.FK_ExciseSlabID = dtl.FK_ExciseSlabID;
                    salesDtl.FK_GSTSlabID = dtl.FK_GSTSlabID;
                    salesDtl.AddnlAmount = dtl.AddnlAmount;
                    salesDtl.InclAddnlAmount = dtl.InclAddnlAmount;
                    salesDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, salesDtl.FK_ProductID, salesDtl.SalesEstimationHDRID, salesDtl.SalesEstimationDTLID);
                    entSalesDTLs.Add(salesDtl);
                }
                BindGrid();
                #endregion
            }
            else if (CopyPaste.entSalesEstimationHDR != null)
            {
                int iDtlCount = CopyPaste.entSalesEstimationDTL.Count;
                if (iDtlCount == 0) { return; }
                if (atMessageBox.Show("Are you sure to paste copied estimation data ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                txtAddDiscAmount.Value = CopyPaste.entSalesEstimationHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = CopyPaste.entSalesEstimationHDR.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = CopyPaste.entSalesEstimationHDR.AddnlRoundoff.ToDecimal();
                entSalesHDR.DocThru = CopyPaste.entSalesEstimationHDR.DocThru;
                entSalesHDR.DueDays = CopyPaste.entSalesEstimationHDR.DueDays;
                cmbCurrency.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_SalesAccountID;
                cmbSalesType.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_SalesType;
                entSalesHDR.Mode = CopyPaste.entSalesEstimationHDR.Mode;
                entSalesHDR.Note1 = CopyPaste.entSalesEstimationHDR.Note1;
                entSalesHDR.Note2 = CopyPaste.entSalesEstimationHDR.Note2;
                txtMobile.Text = CopyPaste.entSalesEstimationHDR.MobileNumber;

                entSalesHDR.Note3 = CopyPaste.entSalesEstimationHDR.Note3;
                entSalesHDR.Note4 = CopyPaste.entSalesEstimationHDR.Note4;
                entSalesHDR.Note5 = CopyPaste.entSalesEstimationHDR.Note5;
                entSalesHDR.Transport = CopyPaste.entSalesEstimationHDR.Transport;
                entSalesHDR.Cases = CopyPaste.entSalesEstimationHDR.Cases;
                entSalesHDR.Notes = CopyPaste.entSalesEstimationHDR.Notes;
                txtPartyName.Text = CopyPaste.entSalesEstimationHDR.PartysName;
                entSalesHDR.RRMRNO = CopyPaste.entSalesEstimationHDR.RRMRNO;

                entSalesHDR.Remarks = CopyPaste.entSalesEstimationHDR.Remarks;
                entSalesHDR.DeliveryDate = CopyPaste.entSalesEstimationHDR.DeliveryDate;
                entSalesHDR.FK_StateCode = CopyPaste.entSalesEstimationHDR.FK_StateCode;
                entSalesHDR.ShippingContactPerson = CopyPaste.entSalesEstimationHDR.ShippingContactPerson;
                entSalesHDR.ShippingAddress1 = CopyPaste.entSalesEstimationHDR.ShippingAddress1;
                entSalesHDR.ShippingAddress2 = CopyPaste.entSalesEstimationHDR.ShippingAddress2;
                entSalesHDR.ShippingAddress3 = CopyPaste.entSalesEstimationHDR.ShippingAddress3;
                entSalesHDR.FK_MVCountryID = CopyPaste.entSalesEstimationHDR.FK_MVCountryID;
                entSalesHDR.ShippingPhoneNumber = CopyPaste.entSalesEstimationHDR.ShippingPhoneNumber;
                entSalesHDR.ShippingRemarks = CopyPaste.entSalesEstimationHDR.ShippingRemarks;

                #region Copying Adjustment
                entSalesAdjustments.Clear();
                foreach (SalesEstimationAdjustment adj in CopyPaste.entSalesEstimationAdjustment)
                {
                    SalesAdjustment piAdj = new SalesAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                entSalesAnalysisDTLs.Clear();
                foreach (SalesEstimationAnalysisDTL analysis in CopyPaste.entSalesEstimationAnalysisDTL)
                {
                    SalesAnalysisDTL siAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
                #region Copying DTL Data
                entSalesDTLs.Clear();
                foreach (SalesEstimationDTL dtl in CopyPaste.entSalesEstimationDTL)
                {
                    int iProductID = dtl.FK_ProductID.toInt32();
                    Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                    SalesDTL salesDtl = new SalesDTL();
                    salesDtl.FK_ProductID = dtl.FK_ProductID;
                    
                    salesDtl.ProductCode = p.Code;
                    salesDtl.ProductName = p.Name;
                    salesDtl.ItemNote = dtl.ItemNote;
                    salesDtl.FK_BatchID = dtl.FK_BatchID;
                    salesDtl.FK_UnitID = dtl.FK_UnitID;
                    salesDtl.FK_RateID = dtl.FK_RateID;
                    salesDtl.UserType1 = dtl.UserType1;
                    salesDtl.UserType2 = dtl.UserType2;
                    salesDtl.UserType3 = dtl.UserType3;
                    salesDtl.UserType4 = dtl.UserType4;
                    salesDtl.Rate = dtl.Rate;
                    salesDtl.Qty = dtl.Qty;
                    salesDtl.Amount = dtl.Amount;
                    salesDtl.SlabDiscountPerc = dtl.SlabDiscountPerc;
                    salesDtl.SlabDiscount = dtl.SlabDiscount;
                    salesDtl.AddnlDiscount = dtl.AddnlDiscount;
                    salesDtl.TaxableAmount = dtl.TaxableAmount;
                    salesDtl.CGSTPerc = dtl.CGSTPerc;
                    salesDtl.CGSTAmount = dtl.CGSTAmount;
                    salesDtl.SGSTPerc = dtl.SGSTPerc;
                    salesDtl.SGSTAmount = dtl.SGSTAmount;
                    salesDtl.IGSTPerc = dtl.IGSTPerc;
                    salesDtl.IGSTAmount = dtl.IGSTAmount;
                    salesDtl.VATPerc = dtl.VATPerc;
                    salesDtl.VATAmount = dtl.VATAmount;
                    salesDtl.ExcisePerc = dtl.ExcisePerc;
                    salesDtl.ExciseAmount = dtl.ExciseAmount;
                    salesDtl.Tax1Perc = dtl.Tax1Perc;
                    salesDtl.Tax1Amount = dtl.Tax1Amount;
                    salesDtl.Tax2Perc = dtl.Tax2Perc;
                    salesDtl.Tax2Amount = dtl.Tax2Amount;
                    salesDtl.Tax3Perc = dtl.Tax3Perc;
                    salesDtl.Tax3Amount = dtl.Tax3Amount;
                    salesDtl.AddnlTaxPerc = dtl.AddnlTaxPerc;
                    salesDtl.AddnlTaxAmount = dtl.AddnlTaxAmount;
                    salesDtl.InclusiveRate = dtl.InclusiveRate;
                    salesDtl.NetAmount = dtl.NetAmount;
                    // salesDtl.FK_ProductRateID = dtl.FK_ProductRateID;
                    salesDtl.DiscountPerc = dtl.DiscountPerc;
                    salesDtl.SpcialDiscount = dtl.SpcialDiscount;
                    salesDtl.AddnlDiscPerc = dtl.AddnlDiscPerc;
                    salesDtl.FreeQty = dtl.FreeQty;
                    salesDtl.FK_TAX1SlabID = dtl.FK_TAX1SlabID;
                    salesDtl.FK_TAX2SlabID = dtl.FK_TAX2SlabID;
                    salesDtl.FK_TAX3SlabID = dtl.FK_TAX3SlabID;
                    salesDtl.FK_AddnlTaxSlabID = dtl.FK_AddnlTaxSlabID;
                    salesDtl.FK_VATSlabID = dtl.FK_VATSlabID;
                    salesDtl.FK_DiscountSlabID = dtl.FK_DiscountSlabID;
                    salesDtl.FK_ExciseSlabID = dtl.FK_ExciseSlabID;
                    salesDtl.FK_GSTSlabID = dtl.FK_GSTSlabID;
                    salesDtl.AddnlAmount = dtl.AddnlAmount;
                    salesDtl.InclAddnlAmount = dtl.InclAddnlAmount;
                    
                    entSalesDTLs.Add(salesDtl);
                }
                BindGrid();
                #endregion
            }
            ReloadGridCombos();
            //this.fnDisableCRUD();
            //EditButton.Enabled = false;
            //SaveButton.Enabled = true;
            //btnAdditional.Enabled = true;
            //btnAdjustment.Enabled = true;
            //btnAnalysis.Enabled = true;
            //btnAgainstSO.Enabled = true;
            cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
            CopyPaste.blnCopied = false;
        }
       

        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                IInventoryDTL invDTL = (IInventoryDTL)dvRow.DataBoundItem;
                if (invDTL != null && invDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, invDTL.FK_ProductID.toInt32());
                }
            }

        }
        private void LoadProducts()
        {
            entProducts = new List<Product>();
        }
        private void initEntities()
        {
            
            entParties = GlobalFunctions.entParties;
            entStateCodes = GlobalFunctions.entStateCodes;
            entdepoBranches = GlobalFunctions.entdepoBranches;
            entCashorParty = GlobalFunctions.entCashorParty;
            entSalesAccounts = GlobalFunctions.entSalesAccounts;
            entCurrencys = (List<CurrencyClass>)GlobalFunctions.entCurrencies.Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();            
            entAgents = GlobalFunctions.entAgents;
            entSalesMans = GlobalFunctions.entSalesMans;
            entDoctors = GlobalFunctions.entDoctors;
            entCountries = GlobalFunctions.entCountries;
            entMultirates = GlobalFunctions.entMultirates;
            entSalesType = GlobalFunctions.entSalesType;
            entAnalysisTypes = GlobalFunctions.entAnalysisTypes;
            entAnalysisValues = GlobalFunctions.entAnalysisValues;
            entOldProjects = db.Projects.Where(x => x.FK_MVStatus == (int)ENMVProjectStatus.Completed)
                .Select(x => x.FK_MVProjectID).ToList();
            txtPartyName.LoadSuggest(GlobalFunctions.entPartyNames, "Name");
            txtRemarks.LoadSuggest(GlobalFunctions.entRemarks, "Name");
            if (GlobalFunctions.blnUserType1)
                GlobalFunctions.LoadProductUserTypes(1);
            if (GlobalFunctions.blnUserType2)
                GlobalFunctions.LoadProductUserTypes(2);
            if (GlobalFunctions.blnUserType3)
                GlobalFunctions.LoadProductUserTypes(3);
            if (GlobalFunctions.blnUserType4)
                GlobalFunctions.LoadProductUserTypes(4);

            

            
        }
        private void PopulateCombos()
        {
            onLoad = true;
            objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
            objLib.fnFillCombo(ref col_Depot, new List<Branch>(entdepoBranches), "Name", "id");
            cmbDepo.SelectedIndex = -1;
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
            col_SalesMan.DisplayMember = "Name"; col_SalesMan.ValueMember = "id";
            col_SalesMan.DataSource = GlobalFunctions.entSalesMans;


            objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");

            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbSalesType, entSalesType, "Description", "id");
            objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
            objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");

            onLoad = false;
        }
        private void CalcRowAmount()
        {
			SalesDTL SalesDTL = new SalesDTL();
			SalesDTL = getCurrent();
			TaxCalculations(SalesDTL, dgDetails.CurrentCell);
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                fnCalculateLoyaltyPoint();
            }
        }
        private int getAvailablePoints()
        {
            int iPreviousPoints = 0;
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                int? iLoyaltyCardID=entLoyaltyTransaction.FK_LoyaltyCardID;
                int? iLoyaltyCustomerID=entLoyaltyTransaction.FK_LoyaltyCustomerID;
                if(iLoyaltyCustomerID==null){return 0;}
                iPreviousPoints = db1.LoyaltyTransactions.Where(x =>
                    (iLoyaltyCardID == null ? x.FK_LoyaltyCardID == null : x.FK_LoyaltyCardID == iLoyaltyCardID)
                    ).ToList()
                    .Where(x=> x.FK_LoyaltyCustomerID == iLoyaltyCustomerID
                    &&
                    (
                    (x.VNo + "-" + x.VType + x.FinancialPeriodID.ToString2()) != (txtVoucherNo.Text + "-SI" + GlobalFunctions.CurrentFiscalPeriodID.ToString2())
                    )
                    ).Sum(x => x.Point-(x.Redemption==null?0:x.Redemption)).toInt32();
            }
            return iPreviousPoints;
        }
        private void fnCalculateLoyaltyPoint()
        {
            if (entLoyaltyTransaction == null) { return; }
            if (entLoyaltyTransaction.FK_LoyaltyCustomerID == null) { return; }
            int iPoint = 0;
            if (entSalesDTLs.Count <= 0) { return; }
            List<int> _iproducts = entSalesDTLs.Where(x=>x.FK_ProductID!=null).Select(x => (int)x.FK_ProductID).ToList();
            var _Groups = db.Products.Where(x => _iproducts.Contains(x.id))
                .Select(x => new 
                {
                    ProductID=x.id,
                    GroupID=x.FK_ProductGroupID
                }
                ).ToList();
            var varGroupSales = (from dtl in entSalesDTLs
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
                                    SumAmount=c.Sum(c1=>c1.NetAmount),
                                    GroupID=c.Key
                                });
            DataSet dsResult = new DataSet();
            int iPointExpiryDays=0;
            int iCurrentPointExpiry=0;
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
            var varPointSett=(from pnt in db.LoyaltyPointSettings
                             join prd in db.PeriodRanges on pnt.FK_PeriodRangeID equals prd.id
                             where (EntityFunctions.TruncateTime(prd.StartDate)<=EntityFunctions.TruncateTime(dtVoucherDate.Value)
                             && EntityFunctions.TruncateTime(prd.EndDate)>=EntityFunctions.TruncateTime(dtVoucherDate.Value))
                             && (pnt.isRangeBased==false || pnt.isRangeBased==null)
                                 select pnt 
                                  ).ToList();


            if (varPointSett!=null && varPointSett.Count > 0)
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
        private void CalculateAgentCommission()
        {
            if (AgentCommissionValuefromView == 0 )
            {
                if (!NewRecord && entSalesHDR.FK_AgentCommissionVoucherHDRID != null)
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
                entSalesHDR = new SalesHDR();                              
                entSalesDTLs = new List<SalesDTL>();
                entOldSalesDTLs = new List<SalesDTL>(entSalesDTLs);
                entSalesAdjustments = new List<SalesAdjustment>();
                entOldSalesAdjustments = new List<SalesAdjustment>(entSalesAdjustments);
                entSalesAnalysisDTLs = new List<SalesAnalysisDTL>();
                entOldSalesAnalysisDTLs = new List<SalesAnalysisDTL>(entSalesAnalysisDTLs);
                entUserType1 = new List<UserType1>();
                entUserType2 = new List<UserType2>();
                entUserType3 = new List<UserType3>();
                entUserType4 = new List<UserType4>();
                entSalesPayments = new List<SalesPayment>();
                entOldSalesPayments = new List<SalesPayment>();
                entLoyaltyTransaction = new LoyaltyTransaction();
                entDiscountVoucherTransaction = new DiscountVoucherTransaction();
                BindGrid();
                ctrlDiscountVoucher.Clear();
                ctrlDiscountVoucher.Enabled = true;
                bindSalesDTL.AllowNew = true;
                cmbDepo.SelectedIndex = -1;
                iBillMultirate = iDefaultMultirate == -1 ? 0 : iDefaultMultirate; ;
                lblNetTot.Value = 0;
                lblTotQty.Value = 0;
                lblStatus.Visible=false;
                lblGross.Value = 0;
                lblTotQty.Value = 0;
                lblTotDiscount.Value = 0;
                blnOnMerging = false;
                lblNetTot.Value = 0;
                lblGrandTotal.Value = 0;
                chCurrentMobileNoKey="";
                txtRedeemPoints.Value = 0;
                lblPreviousBillPoints.Value = 0;
                lblCurrentBillPoints.Value = 0;
                lblLoyaltyDiscount.Value = 0;
                lblLoyaltyDiscountPercentage.Value = 0;
                lblRoundoff.Value = 0;
				txtPayment.Value = 0;
				txtBalance.Value = 0;
                dtVoucherDate.Value = DateTime.Now;
                entVoucherHdr = new VoucherHDR();
                sResubmitVoucherNo = "";

                ApplyDefaultSettingstoCombos();
                CalcTotalAdjustments();
                cmbAgent.SelectedIndex = -1;
                cmbSalesMan.SelectedIndex = -1;
                ApplyLoginUserSettings();
                string sDisplayText1 = String.Format("{0,-20}", GlobalFunctions.strIdleDisplayText1).Substring(0, 20);
                string sDisplayText2 = String.Format("{0,-20}", GlobalFunctions.strIdleDisplayText2).Substring(0, 20);
                ShowDisplayMessage(sDisplayText1 + sDisplayText2);
                if (iDefaultCash != 0)
                {
                    blnPartyUnderCashInHand = true;
                }
                entSalesPayments = new List<SalesPayment>();
                entOldSalesPayments = new List<SalesPayment>();
                lblTotalTax.Clear();
                txtTotalTax.Value = 0;
				lblpreviousBillAmount.Text = "";
                AgentCommissionValue = AgentCommissionValuefromView = PrevAgentCommissionPerc = 0;
                AgentPay = 0;
                SalesmanCommissionValue = 0;
                CardCommissionValue = 0;
                btnDN.Text = "DN";
                btnAgainstSE.Text = "Estimation";
                btnAgainstSO.Text = "Order";

                if (dcmPreviousBillAmount > 0)
                {
                    lblpreviousBillAmount.Text = "Previous Bill : " + dcmPreviousBillAmount.ToString(NumberFormat);
                }
				lblProfit.Text = MessageKeys.MsgProfit + ": " + GlobalFunctions.getFormattedValue(NumberFormat, 0);
				
				//lblProfit.Visible = false;
                lblPartialOrFullPaid.Visible = false;
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                pnlProfit.Visible = false;
                dtOldEstMappDTL = new DataTable();
                dtOldEstMappHDR = new DataTable();
                dtOldOrdMappDTL = new DataTable();
                dtOldOrdMappHDR = new DataTable();
                dtOldDNMappDTL = new DataTable();
                dtOldDNMappHDR = new DataTable();
                dtOldPIMappDTL = new DataTable();
                dtOldPIMappHDR = new DataTable();
                dtOldMappHDR = new DataTable();
                radCash.Checked = true;
                bundlingClass = new BundlingClass();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PartialPaid()
        {
            if (lblProfit.Visible == true || lblpreviousBillAmount.Text != "")
            {
                lblPartialOrFullPaid.Visible = false;
            }
            else
            {
                DataSet dsResult = new DataSet();
                sqlHelper = new SqlHelper();
                List<SqlParameter> sqlPrameters = new List<SqlParameter>();
                sqlPrameters.Add(new SqlParameter("salesid", entSalesHDR.id.ToInt32()));
                dsResult = sqlHelper.ExecuteProcedure("SPSalesPartialOrFullPaid", sqlPrameters);
                string str = dsResult.Tables[0].Rows[0][0].ToString();
                lblPartialOrFullPaid.Text = str;
                //lblProfit.Text = str;
                lblPartialOrFullPaid.Visible = true;
            }
        }
        private void ApplyLoginUserSettings()
        {
            cmbSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
            btnNewSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
            cmbDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
            col_Depot.ReadOnly = GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            cmbSalesAccount.Enabled = !GlobalFunctions.blnUsrLockSalesAccount;
            if (GlobalFunctions.blnAddnlDiscount)
            {
                col_AddnlDiscount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                col_AddnlDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                txtAddDiscAmount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                txtAddDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                lblAddDiscount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                lblAddDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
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
            if (GlobalFunctions.iLoginSalesManID!=0)
            {
                cmbSalesMan.SelectedValue = GlobalFunctions.iLoginSalesManID;
            }
        }
        private void GetSeqNo(string sVno)
        {
            int iSalesTypeID=cmbSalesType.SelectedValue==null?0:cmbSalesType.SelectedValue.ToString().ToInt32();
            int iDepoID=cmbDepo.SelectedValue==null?0:cmbDepo.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Sales, iSalesTypeID, iDepoID, sVno,GlobalFunctions.CurrentFiscalPeriodID);
           
        }
		private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entSalesDTLs.Count > 0)
            {
              
                lblGross.Value = entSalesDTLs.Sum(x => x.Amount + (x.AddnlAmount ?? 0)).ToRound();
                
                lblTotQty.Value = entSalesDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                if (GlobalFunctions.blnMultiQtyColumnInTransactions)
                {
                    List<int?> unitIDs = entSalesDTLs.Select(x => x.FK_UnitID).ToList();
                    List<ProductUnit> productUnits = db.ProductUnits.Where(x => unitIDs.Contains(x.id)).ToList();
                    decimal baseQty = (from dtl in entSalesDTLs
                                       join pu in productUnits on dtl.FK_UnitID equals pu.id
                                       select (pu.Name == GlobalFunctions.strMultiUnitName ||
                                        pu.Name == GlobalFunctions.strMultiUnitName2) ? (dtl.Qty ?? 0) : (dtl.Qty ?? 0) / 16
                                       ).Sum();

                    lblTotQty.Value = aniHelper.GetMultiQty(baseQty).ToDecimal();
                }
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entSalesDTLs.Sum(x => x.AddnlDiscount).ToRound();
				}
                lblTotDiscount.Value = (entSalesDTLs.Sum(x => x.SlabDiscount).ToRound() + entSalesDTLs.Sum(x => x.AddnlDiscount).ToRound() + entSalesDTLs.Sum(x => x.SpcialDiscount).ToRound() + entSalesDTLs.Sum(x => x.Discount2).ToRound());
                lblTotalTax.lblTax1 = entSalesDTLs.Sum(x => x.Tax1Amount).ToRound();
                lblTotalTax.lblTax2 = entSalesDTLs.Sum(x => x.Tax2Amount).ToRound();
                lblTotalTax.lblTax3 = entSalesDTLs.Sum(x => x.Tax3Amount).ToRound();
                lblTotalTax.lblAddnlTax = entSalesDTLs.Sum(x => x.AddnlTaxAmount).ToRound();
                lblTotalTax.lblExciseDuty = entSalesDTLs.Sum(x => x.ExciseAmount).ToRound();
                lblTotalTax.lblVAT = entSalesDTLs.Sum(x => x.VATAmount).ToRound();
                lblTotalTax.lblCGST = entSalesDTLs.Sum(x => x.CGSTAmount).ToRound();
                lblTotalTax.lblSGST = entSalesDTLs.Sum(x => x.SGSTAmount).ToRound();
                lblTotalTax.lblIGST = entSalesDTLs.Sum(x => x.IGSTAmount).ToRound();
                
                lblNetTot.Value = entSalesDTLs.Sum(x => x.NetAmount).ToRound();
                txtTotalTax.Value = lblTotalTax.TotalTax;
                if (GlobalFunctions.blnExcludeReturnTaxFromTotalTaxInSales) // Customer specific requirement
                    txtTotalTax.Value -= entSalesDTLs.Where(x => (x.Qty + (x.FreeQty ?? 0)) < 0).Sum(x => x.VATAmount).ToRound();
                CalcGrandTotal();
                if (lblProfit.Visible) CalcProfit();
            }
        }
		private void CalcGrandTotal()
		{
			lblGrandTotal.Value = lblNetTot.Value + txtAdjustment.Value;
            if (GlobalFunctions.blnSpecialRounOff)
            {
                lblRoundoff.Value = aniHelper.GetSpecialRoundOffValue(lblGrandTotal.Value);
                lblGrandTotal.Value -= lblRoundoff.Value;
            }
            else if (GlobalFunctions.strRoundoffSaleses != "")
			{
				decimal dcBeforeRoundOff = lblGrandTotal.Value;
				lblGrandTotal.Value = Math2.Round(lblGrandTotal.Value, GlobalFunctions.strRoundoffSaleses.ToInt32());
				lblRoundoff.Value = dcBeforeRoundOff - lblGrandTotal.Value;
			}
			lblGrandTotal.Value = lblGrandTotal.Value + txtAdnlRoundoff.Value;
            txtLocalCurrency.Value = lblGrandTotal.Value * txtExRate.Value2;
            lblTotalBalance.Value = lblPreviousBalance.Value - lblCashPaid.Value + lblGrandTotal.Value;
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                if(lblLoyaltyDiscountPercentage.Value>0)
                {
                    lblLoyaltyDiscount.Value = (lblGrandTotal.Value * lblLoyaltyDiscountPercentage.Value / 100);
                }

                lblGrandTotal.Value = lblGrandTotal.Value - lblLoyaltyDiscount.Value;       
            }
            if(GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                if(ctrlDiscountVoucher.Discount > 0)
                {
                    lblGrandTotal.Value = lblGrandTotal.Value - ctrlDiscountVoucher.Discount.ToDecimal();
                }
            }
			CalcProfit();
			CalcPaymentTotal();
			RecalculateAnalysis();
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                SalesDTL salesDTL = getCurrent();
                fnRefreshDisplay(salesDTL);
            }
		}
        private void CalcPreviousBalance()
        {
            if (GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
            {
                int iAccID = cmbParty.SelectedValue.ToInt32();
                lblPreviousBalance.Value = aniHelper.getAccountBalance(iAccID, dtVoucherDate.Value.Date, false);
                lblCashPaid.Value = (from chdr in db.CashHDRs
                                     join cdtl in db.CashDTLs on chdr.id equals cdtl.FK_CashHDRID
                                     where cdtl.FK_AccountID == iAccID
                                     && chdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                     && EntityFunctions.TruncateTime(chdr.VoucherDate) == dtVoucherDate.Value.Date
                                     select cdtl.NetAmount).Sum().ToDecimal();
                lblTotalBalance.Value = lblPreviousBalance.Value - lblCashPaid.Value + lblGrandTotal.Value;
            }
        }
        private void CalcPaymentTotal()
		{
			txtPayment.Value = entSalesPayments.Sum(x => x.Payment).ToDecimal();
			txtBalance.Value = lblGrandTotal.Value - txtPayment.Value;
		}
        private void SelectProductDetails()
        {
            SalesDTL salesDTL = (SalesDTL)dgDetails.CurrentRow.DataBoundItem;
            if (salesDTL != null)
            {
				salesDTL.Rate = aniHelper.SelectRateFromProduct(salesDTL, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
                salesDTL.Rate = salesDTL.Rate / txtExRate.Value2;
				salesDTL.InclusiveRate = salesDTL.Rate;
				if(salesDTL.Qty == null)
				{
					salesDTL.Qty = 1;
				}
            }
        }
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            SalesDTL SalesDTL = getCurrent();
            if (SalesDTL != null)
            {
                int iDepoID = SalesDTL.FK_DepoBranchID ?? (cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32());
                int iPurchaseDTLID = GlobalFunctions.blnGenerateSalesForProjectUsingPurchase ? (SalesDTL.PurchaseDTLID ?? 0) : 0;
                prdToolTip.RefreshDetails(SalesDTL.FK_ProductID.toInt32(), SalesDTL.FK_BatchID, SalesDTL.FK_UnitID, SalesDTL.FK_RateID,
                    SalesDTL.UserType1, SalesDTL.UserType2, SalesDTL.UserType3, SalesDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales, iDepoID, iPurchaseDTLID);
            }
        }
        private bool CheckDuplicate()
        {
            SalesDTL dtl = getCurrent();
            if (dtl != null)
            {
                var dups = entSalesDTLs
                    .Where(x=> x.FK_ProductID == dtl.FK_ProductID && (x.FK_BatchID ?? 0) == (dtl.FK_BatchID ?? 0))
                    .GroupBy(x => new { x.FK_ProductID, x.FK_BatchID })
                .Where(g => g.Count() > 1)
                .SelectMany(x=> x);
                if (dups != null)
                {
                    SalesDTL dup = dups.Where(x => x.SlNo != dtl.SlNo).FirstOrDefault();
                    if (dup != null)
                    {
                        if (GlobalFunctions.strDuplicateProduct == "1")
                        {
                            if (MessageBox.Show("Duplicate product found in Sl No " + dup.SlNo
                                        + ", Do you want to continue?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                                return true;
                        }
                        else
                        {
                            atMessageBox.Show("Duplicate product found in Sl No " + dup.SlNo);
                            return true;
                        }
                    }
                }
                
            }
            return false;
        }
        private ProductRates AddToProductRates(SalesDTL SalesDTL)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ProductRates prate = new ProductRates();
                prate.ContextID = iContextID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.FK_ProductID = SalesDTL.FK_ProductID;
                prate.FK_BatchID = SalesDTL.FK_BatchID;
                prate.FK_RateID = SalesDTL.FK_RateID;
                prate.FK_UnitID = SalesDTL.FK_UnitID;
                prate.UserType1 = SalesDTL.UserType1;
                prate.UserType2 = SalesDTL.UserType2;
                prate.UserType3 = SalesDTL.UserType3;
                prate.UserType4 = SalesDTL.UserType4;
                prate.SalesRate = SalesDTL.Rate * txtExRate.Value2;
                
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
        private void UpdateProductRates(SalesDTL SalesDTL)
        {
            try
            {

                //ProductRates prate = db.ProductRates.Where(x => x.id == SalesDTL.FK_ProductRateID).Single();
                //prate.ContextID = iContextID;
                //prate.LocationID = GlobalFunctions.LoginLocationID;
                //prate.LoginUserID = GlobalFunctions.LoginUserID;
                //prate.FK_ProductID = SalesDTL.FK_ProductID;
                //prate.FK_BatchID = SalesDTL.FK_BatchID;
                //prate.FK_RateID = SalesDTL.FK_RateID;
                //prate.FK_UnitID = SalesDTL.FK_UnitID;
                //prate.UserType1 = SalesDTL.UserType1;
                //prate.UserType2 = SalesDTL.UserType2;
                //prate.UserType3 = SalesDTL.UserType3;
                //prate.UserType4 = SalesDTL.UserType4;
                //prate.SalesRate = SalesDTL.Rate * txtExRate.Value2;
                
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
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            txtAddDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDiscAmount.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDiscAmount.Format = NumberFormat;
            txtAddDiscPerc.Format = NumberFormat;
          
            txtDueDays.Format = NumberFormat;
            txtExRate.Format = ANICommon.ExRateFormat;

            txtAdjustment.Format = NumberFormat;
            lblTotDiscount.Format = NumberFormat;
            lblTotalTax.Format = NumberFormat;
            txtTotalTax.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblNetTot.Format = NumberFormat;
            txtAdnlRoundoff.Format = NumberFormat;
			txtPayment.Format = NumberFormat;
			txtBalance.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesInvoice);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis && !GlobalFunctions.blnGenerateSalesForProjectUsingPurchase;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            lblAddlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInSales;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInSales;                                                  
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            lblRoundoffcap.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameInSales;
            lblPartysName.Visible = GlobalFunctions.blnPartyNameInSales;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            cmbSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;
            lblSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;

            lblAgentCap.Visible = GlobalFunctions.blnShowAgentInSales;
            cmbAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            
            lblMobileNo.Visible = GlobalFunctions.blnShowMobileInSales;
            txtMobile.Visible = GlobalFunctions.blnShowMobileInSales;
            lblCardNumber.Visible = GlobalFunctions.blnShowCardNumberInSales;
            //usrPartyDetails.Top = cmbSalesType.Top;
            //usrPartyDetails.Top = btnNewParty.Top;
            txtCardNo.Visible = GlobalFunctions.blnShowCardNumberInSales;

            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            btnNewSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;

            btnNewParty.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Party).MenuVisible.Value;
            btnNewCustomer.Visible = GlobalFunctions.blnPartyNameInSales && GlobalFunctions.blnShowMobileInSales ;
            

            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            cmbDepo.Visible = GlobalFunctions.blnSubDepo;
            
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                _weighScale = sdb.WeighScales.SingleOrDefault();
            }
            if (GlobalFunctions.blnKeralaFloodCess)
            {
                col_AddnlTaxPerc.HeaderText = MessageKeys.MsgKFC + " %";
                col_AddnlTaxAmount.HeaderText = MessageKeys.MsgKFC;
            }
            lblProfitValue.Format = NumberFormat;
            lblMarginValue.Format = NumberFormat;
            lblMarkupValue.Format = NumberFormat;
            ctrlDiscountVoucher.Format = NumberFormat;

            txtLocalCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            atlblTot.Visible = !GlobalFunctions.blnMultiCurrency;

            blnExpression = db.ExpressionDTLs.Any();

            if (GlobalFunctions.blnManpowerSupplyManagement)
                Text = Text.Replace("Sales", "Placement");
        }
        private void LoadDefaultSettings()
        {
            iCurrencyID= GlobalFunctions.CompanyCurrencyID;
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultMultirate = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultMultirate).Single().Value.toInt32();

            //iDefaultBank = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().value;
            //iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().value;
            //iDefaultSalesMan = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesMan).Single().value;
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().Value.toInt32();
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
            iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            entDefaultBank = GlobalFunctions.entDefaultBank;
            iDefaultBankAccountID = entDefaultBank == null ? 0 : entDefaultBank.FK_AccountID.ToInt32();
            iDefaultOnlineBankAccountID = GlobalFunctions.entDefaultOnlineBank == null ? 0 : GlobalFunctions.entDefaultOnlineBank.FK_AccountID.ToInt32();

        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbSalesAccount.SelectedValue = iDefaultSalesAccount;            
            cmbSalesType.SelectedValue = iDefaultSalesType;
            if (cmbDepo.Items.Count == 1)
                cmbDepo.SelectedIndex = 0;
            else
                cmbDepo.SelectedValue = iDefaultDepo;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (SalesDTL dtl in entSalesDTLs) 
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
            foreach (SalesAdjustment adj in entSalesAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();
            
            CalcNetTotal();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            //if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entSalesAnalysisDTLs.Count == 0)
            {
                entSalesAnalysisDTLs.Add(new SalesAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (SalesAnalysisDTL dtl in entSalesAnalysisDTLs)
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
            int hdrid = entSalesHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Sales, entSalesHDR.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.Sales);
            #region Deleting Order Sales Mapping
            entOrderSalesMappingsOld = db.OrderSalesMappings
             .Where(x => x.FK_SalesInvoiceHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (OrderSalesMapping mapp in entOrderSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting Estimation Sales Mapping
            entEstimationSalesMappingsOld = db.EstimationSalesMappings
             .Where(x => x.FK_SalesInvoiceHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (EstimationSalesMapping mapp in entEstimationSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
			#region Deleting DeliveryNote Mapping
			entDeliveryNoteSalesMappingOld = db.DeliveryNoteSalesMappings
			 .Where(x => x.FK_SalesHDRID == hdrid).ToList();
			// Deleting Old Mappings
			foreach(DeliveryNoteSalesMapping mapp in entDeliveryNoteSalesMappingOld)
			{
				db.DeleteObject(mapp);
			}
            #endregion
            #region Deleting Purchase Mapping
            entPurchaseSalesProjectMappingOld = db.PurchaseSalesProjectMappings
             .Where(x => x.FK_SalesHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (PurchaseSalesProjectMapping mapp in entPurchaseSalesProjectMappingOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            //List<ProductRates> _productRates = (from osdtl in db.SalesDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_SalesHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (SalesDTL SalesDTL in entSalesDTLs)
            {
				if(SalesDTL.FK_ProductID != null)
				{
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.Sales, entSalesHDR, SalesDTL);
                    }
                    if (blnExpression)
                    {
                        DeleteExpressionValues(SalesDTL);
                    }
                    UpdatePurchaseSalesDataMapping(SalesDTL);
                    db.SalesDTLs.DeleteObject(SalesDTL);
					aniHelper.DeleteInventory(ref db, transType, entSalesHDR, SalesDTL);                    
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
            foreach (SalesAdjustment salesAdj in entSalesAdjustments)
            {
                db.SalesAdjustments.DeleteObject(salesAdj);
            }
            foreach (SalesAnalysisDTL salesAnalysis in entSalesAnalysisDTLs)
            {
                db.SalesAnalysisDTLs.DeleteObject(salesAnalysis);
            }
            foreach (SalesPayment salesPayment in entSalesPayments)
            {
                db.SalesPayments.DeleteObject(salesPayment);
            }
            aniHelper.DeleteVoucher(entSalesHDR.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionPaymentHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_SalesmanCommissionVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_CardCommissionVoucherHDRID, ref db);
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
            db.SalesHDRs.DeleteObject(entSalesHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, entSalesHDR.id, ENMVMTTransactionType.Sales);
            entSalesHDR.Cancelled = true;
            entSalesHDR.RecordStatus = false;

            foreach (SalesDTL SalesDTL in entSalesDTLs)
			{
				if(SalesDTL.FK_ProductID != null)
				{
                    UpdatePurchaseSalesDataMapping(SalesDTL);
                    aniHelper.DeleteInventory(ref db, transType, entSalesHDR, SalesDTL);
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.Sales, entSalesHDR, SalesDTL);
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
            aniHelper.DeleteVoucher(entSalesHDR.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionPaymentHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_SalesmanCommissionVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entSalesHDR.FK_CardCommissionVoucherHDRID, ref db);
            int hdrid = entSalesHDR.id;
            #region Deleting Order Sales Mapping
            entOrderSalesMappingsOld = db.OrderSalesMappings
             .Where(x => x.FK_SalesInvoiceHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (OrderSalesMapping mapp in entOrderSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting Estimation Sales Mapping
            entEstimationSalesMappingsOld = db.EstimationSalesMappings
             .Where(x => x.FK_SalesInvoiceHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (EstimationSalesMapping mapp in entEstimationSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting DeliveryNote Mapping
            entDeliveryNoteSalesMappingOld = db.DeliveryNoteSalesMappings
             .Where(x => x.FK_SalesHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (DeliveryNoteSalesMapping mapp in entDeliveryNoteSalesMappingOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting Purchase Mapping
            entPurchaseSalesProjectMappingOld = db.PurchaseSalesProjectMappings
             .Where(x => x.FK_SalesHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (PurchaseSalesProjectMapping mapp in entPurchaseSalesProjectMappingOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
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
            db.ObjectStateManager.ChangeObjectState(entSalesHDR, System.Data.EntityState.Modified);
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
        private void PositionHistory(DataGridViewCellEventArgs e)
        {
            int RowHeight1 = dgDetails.Rows[e.RowIndex].Height;
            int pcodeColumnIndex = dgDetails.CurrentRow.Cells[col_ProductID.Name].ColumnIndex;
            Rectangle cellRectCode = dgDetails.GetCellDisplayRectangle(pcodeColumnIndex, e.RowIndex, false);
            Rectangle CellRectangle1 = dgDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            CellRectangle1.X = dgDetails.Left + cellRectCode.Left;
            CellRectangle1.Y += 80 + dgDetails.Top + RowHeight1;
            Point DisplayPoint1 = PointToScreen(new Point(CellRectangle1.X, CellRectangle1.Y));
            pnlSalesHistory.Location = DisplayPoint1;
        }
        private void ShowProfitPercAndMarkup(DataGridViewCellEventArgs e)
        {
            if (GlobalFunctions.blnProfitMarginAndMarkUpInSalesInvoice && !GlobalFunctions.blnBlockProfitmarginandmarkupinSalesinvoice)
            {
                pnlProfit.Visible = true;
                SalesDTL salesDtl = getCurrent();
                if (salesDtl != null)
                {
                    decimal SalesRate = 0;
                    int productID = (int)salesDtl.FK_ProductID;
                    if (e == null && textbox.Text != "")
                    {
                        decimal tempsrate = (textbox.Text.ToDecimal() * salesDtl.Qty.ToDecimal()) / txtExRate.Value2;
                        decimal specialdisc = salesDtl.SpcialDiscount.ToDecimal() / txtExRate.Value2 ;
                        decimal slabdsic = salesDtl.SlabDiscount.ToDecimal() / txtExRate.Value2 ;
                        decimal adddisc = salesDtl.AddnlDiscount.ToDecimal() / txtExRate.Value2 ;
                        decimal totalDisc = specialdisc + slabdsic + adddisc;
                        SalesRate = tempsrate - totalDisc;  
                    }
                    else
                    {
                        SalesRate = salesDtl.TaxableAmount.ToDecimal() / txtExRate.Value2;
                    }
                    decimal PurchaseRate = aniHelper.GetSalesDtlCost(ref db, entSalesHDR, salesDtl, txtExRate.Value2);
                    decimal Profit = SalesRate - PurchaseRate;
                    decimal profitmargin = SalesRate != 0 ? (Profit / SalesRate) * 100 : 0;
                    decimal profitmarkup = PurchaseRate != 0 ? (Profit / PurchaseRate) * 100 : 0;

                    lblProfitValue.Value = Profit;
                    lblMarginValue.Value = profitmargin;
                    lblMarkupValue.Value = profitmarkup;
                }
                else
                {
                    lblProfitValue.Value = 0;
                    lblMarginValue.Value = 0;
                    lblMarkupValue.Value = 0;
                }
            }
            else
            { return; }
        }
        private void ShowHistory(DataGridViewCellEventArgs e)
        {
            if (!GlobalFunctions.blnSalesHistory) { return; }
            SalesDTL salesDtl = getCurrent();
            if (salesDtl != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)salesDtl.FK_ProductID;
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", productID));
                sqlParameters.Add(new SqlParameter("CashAccountID", GlobalFunctions.blnPartyNameInSalesHistory ? 0 : cmbParty.SelectedValue.ToString2().ToInt32()));
                if (aniHelper.isUnderCashInHand(cmbParty.SelectedValue.ToString2().ToInt32()))
                {
                    sqlParameters.Add(new SqlParameter("isCash", 1));
                    sqlParameters.Add(new SqlParameter("PartyName", txtPartyName.Text));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("isCash", 0));
                    sqlParameters.Add(new SqlParameter("PartyName", ""));
                }
                dtHistory = sqlHelper.ExecuteProcedure("SpSalesHistory", sqlParameters).Tables[0];
                if (dtHistory.Rows.Count > 0) 
                { 
                    pnlSalesHistory.Visible = true; 
                    //PositionHistory(e); 
                }
                //colledger.Visible = GlobalFunctions.blnPartyNameInSalesHistory;
                dgHistory.AutoGenerateColumns = false;
                bindHistory.DataSource = null;
                dgHistory.DataSource = null;
                bindHistory.DataSource = dtHistory;
                dgHistory.DataSource = bindHistory;
                dgHistory.CurrentCell = null;
            }
        }
        private void ShowPurchaseHistory(DataGridViewCellEventArgs e)
        {
            if (!GlobalFunctions.blnPurchaseHistory) { return; }
            if(!GlobalFunctions.blnShowPurchaseRateWhileSelling || GlobalFunctions.blnUsrHidePurchaseRateWhileSelling) { return; }
            SalesDTL salesDtl = getCurrent();
            if (salesDtl != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)salesDtl.FK_ProductID;
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", productID));
                sqlParameters.Add(new SqlParameter("CashAccountID", 0));
                sqlParameters.Add(new SqlParameter("isCash", 0));
                sqlParameters.Add(new SqlParameter("PartyName", ""));
                dtHistory = sqlHelper.ExecuteProcedure("SpPurchaseHistory", sqlParameters).Tables[0];
                if (dtHistory.Rows.Count > 0)
                {
                    pnlPurchaseHistory.Visible = true;
                    //PositionHistory(e); 
                }
                //colledger.Visible = GlobalFunctions.blnPartyNameInSalesHistory;
                dgPurchaseHistory.AutoGenerateColumns = false;
                bindPurchaseHistory.DataSource = null;
                dgPurchaseHistory.DataSource = null;
                bindPurchaseHistory.DataSource = dtHistory;
                dgPurchaseHistory.DataSource = bindPurchaseHistory;
                dgPurchaseHistory.CurrentCell = null;
            }
        }
        private void FillPartyorSupplierDetails(bool blnPartyUnderCashInHand)
        {
            if (onLoad) { return; }
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            // Fill From Loyalty Customer
            if (!blnPartyUnderCashInHand)
            {
                LoyaltyCustomer _Loyaltycustomer = db.LoyaltyCustomers.Where(x => x.FK_AccountID == iPartyAccountID).FirstOrDefault();
                if (_Loyaltycustomer != null)
                {
                    if (entLoyaltyTransaction == null)
                    {
                        entLoyaltyTransaction = new LoyaltyTransaction();
                    }
                    entLoyaltyTransaction.FK_LoyaltyCustomerID = _Loyaltycustomer.id;
                    LoyaltyCard _loyaltyCard = db.LoyaltyCards.Where(x => x.FK_LoyaltyCustomerID == _Loyaltycustomer.id
                        && x.FK_MVCardStatus == (int)ENMVLoyaltyCardStatus.Open).FirstOrDefault();
                    if (_loyaltyCard != null)
                    {
                        entLoyaltyTransaction.FK_LoyaltyCardID = _loyaltyCard.id;
                    }
                    txtMobile.Text = _Loyaltycustomer.MobileNo;
                    txtPartyName.Text = _Loyaltycustomer.CustomerName;
                }
                else if (NewRecord && !GlobalFunctions.blnEnableLoyaltyCard && db.Parties.Any(x => x.FK_Account == iPartyAccountID))
                {
                    PartyDTL partyDTL = (from p in db.Parties
                                         join pd in db.PartyDTLs on p.id equals pd.FK_PartyID
                                         where p.FK_Account == iPartyAccountID
                                         select pd).FirstOrDefault();
                    if (partyDTL != null)
                    {
                        txtMobile.Text = partyDTL.MobileNumber;
                        txtPartyName.Text = partyDTL.ContactPerson;
                    }
                }
                else
                {
                    // txtMobile.Text = "";
                   //  txtPartyName.Text = "";
                }
                blnPartyUnderCashInHand = false;
                radCredit.Enabled = true;
            }
            else
            {
             //   txtMobile.Text = "";
              //  txtPartyName.Text = "";
                blnPartyUnderCashInHand = true;
                radCash.Checked = true;
                radCredit.Enabled = false;
            }
            //--------------------------------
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
                        if (iDefaultMultirate == -1)
                        {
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
                        }
                        if (NewRecord)
                        {
                            if (GlobalFunctions.blnShowAgentInSales && supplierDtl.FK_AgentID != null)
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
                if(NewRecord)
                {
                    cmbCurrency.SelectedValue = party.FK_CurrencyHDRID;
                }
                PartyDTL partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == party.id).SingleOrDefault();
                if (partyDtl != null)
                {
                    if (partyDtl.FK_EmployeeSalesRep != null)
                    {
                        cmbSalesMan.SelectedValue = partyDtl.FK_EmployeeSalesRep;
                    }
                    if (partyDtl.DiscountPercentage != 0 && GlobalFunctions.blnAddnlDiscount)
                    {
                        txtAddDiscPerc.Value = partyDtl.DiscountPercentage.ToDecimal();
                        SplitAdditionalDiscount(true);
                    }
                    if (iDefaultMultirate == -1)
                    {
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
                    }
                    if (NewRecord)
                    {
                        if (GlobalFunctions.blnShowAgentInSales && partyDtl.FK_AgentID != null)
                        {
                            cmbAgent.SelectedValue = partyDtl.FK_AgentID;
                        }
                        else
                        {
                            cmbAgent.SelectedValue = 0;
                        }
                    }
                    txtDueDays.Value = partyDtl.DueDays.ToInt32();
                    if (entSalesHDR.ShippingAddress1 == null || entSalesHDR.ShippingAddress1.Trim() == "") { entSalesHDR.ShippingAddress1 = partyDtl.ShippingAddress1; }
                    if (entSalesHDR.ShippingAddress2 == null || entSalesHDR.ShippingAddress2.Trim() == "") { entSalesHDR.ShippingAddress2 = partyDtl.ShippingAddress2; }
                    if (entSalesHDR.ShippingAddress3 == null || entSalesHDR.ShippingAddress3.Trim() == "") { entSalesHDR.ShippingAddress3 = partyDtl.ShippingAddress3; }
                    if (entSalesHDR.ShippingContactPerson == null || entSalesHDR.ShippingContactPerson.Trim() == "") { entSalesHDR.ShippingContactPerson = partyDtl.ShippingContactPerson; }
                    if (entSalesHDR.ShippingPhoneNumber == null || entSalesHDR.ShippingPhoneNumber.Trim() == "") { entSalesHDR.ShippingPhoneNumber = partyDtl.ShippingPhoneNumber; }
                    if (entSalesHDR.ShippingRemarks == null || entSalesHDR.ShippingRemarks.Trim() == "") { entSalesHDR.ShippingRemarks = partyDtl.ShippingRemarks; }
                    // if (entSalesHDR.FK_MVCountryID == null) { entSalesHDR.ShippingRemarks = partyDtl.ShippingCountry; }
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
            if (entSalesDTLs.Count > 0)
            {
                if (atMessageBox.Show("Do You Want to Change Multirate of All items?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (SalesDTL salesDtl in entSalesDTLs)
            {
                if (salesDtl.FK_ProductID != null)
                {
                    salesDtl.FK_RateID = iBillMultirate;
                    salesDtl.Rate = aniHelper.SelectRateFromProduct(salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
                }
            }
            SplitAdditionalDiscount(false);
        }
		private bool IsNewComboItemAllowed(DataGridViewColumn col)
		{
			return col.Name != col_MultiRate.Name && col.Name != col_Unit.Name;
		}
        private void ShowPartyDetails()
        {
            if (onLoad) { return; }
            if (!GlobalFunctions.blnPartyInfoToolTip) { return; }
            usrPartyDetails.Visible = false;
            if (cmbParty.SelectedIndex != -1)
            {
                usrPartyDetails.Visible = usrPartyDetails.ShowDetails(cmbParty.SelectedValue.ToString2().ToInt32());
        }
        }
		private void SetFocus()
		{
			if(GlobalFunctions.blnSetFocusToGridSales)
			{
				dgDetails.Focus();
				dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Code.Name];
			}
			else
			{
                cmbParty.Focus();
				//CmbDepo.Focus();
			}
		}
        public void MakeTempData()
        {
            try
            {
                if (GlobalFunctions.blnDisableRecoveryOfUnsavedData) { return; }
                if (entSalesDTLs != null && entSalesDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    SalesSerialize _salesSerialize = new SalesSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesHDR = entSalesHDR;
                    _salesSerialize.entSalesDTLs = entSalesDTLs;
                    _salesSerialize.entSalesAdjustments = entSalesAdjustments;
                    _salesSerialize.entSalesAnalysisDTLs = entSalesAnalysisDTLs;
                    _salesSerialize.entSalesPayments = entSalesPayments;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.CreateSales(_salesSerialize);
                }
            }
            catch (Exception)
            {
                 atMessageBox.Show(MessageKeys.MsgSpecialCharactersWillNotBeAllowedWhileTemporaryFileCreationPleaseModifyTheVoucherNumberSeries);
            }
        }
        public void ReadMissingData()
        {
			if(GlobalFunctions.blnDisableRecoveryOfUnsavedData) { return; }
            if (!NewRecord) { return; }
            SalesSerialize _salesSerialize = new SalesSerialize();
            List<SalesSerialize> entSalesSerializes=_serHelper.ReadAllMissingSales();
            if (entSalesSerializes.Count > 0)
            {
                UnSavedSalesView _missing = new UnSavedSalesView(entSalesSerializes);
                if (_missing.ShowDialog() == DialogResult.OK)
                {
                    if (_missing.SelectedItem != null)
                    {
                        entSalesHDR = _missing.SelectedItem.entSalesHDR;
                        entSalesDTLs = _missing.SelectedItem.entSalesDTLs;
                        entSalesAdjustments = _missing.SelectedItem.entSalesAdjustments;
                        entSalesAnalysisDTLs = _missing.SelectedItem.entSalesAnalysisDTLs;
                        entSalesPayments = _missing.SelectedItem.entSalesPayments;
                        BindGrid();
                    }
                }
            }
        }
        private void UpdatePurchaseSalesDataMapping(SalesDTL dtl)
        {
            if(GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
            {
                PurchaseSalesDataMapping purchaseSalesDataMapping = db.PurchaseSalesDataMappings
                    .Where(x => x.FK_SalesDTLID == dtl.id && x.FK_SalesHDRID == entSalesHDR.id).FirstOrDefault();
                if(purchaseSalesDataMapping != null)
                {
                    purchaseSalesDataMapping.FK_SalesHDRID = purchaseSalesDataMapping.FK_SalesDTLID = null;
                    db.ObjectStateManager.ChangeObjectState(purchaseSalesDataMapping, System.Data.EntityState.Modified);
                }
            }
        }
        private void SalesHDRDataAssigning()
        {
            entSalesHDR.ContextID = iContextID;
            entSalesHDR.LocationID = GlobalFunctions.LoginLocationID;
            entSalesHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entSalesHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entSalesHDR.VoucherNo = txtVoucherNo.Text;
            entSalesHDR.VoucherDate = dtVoucherDate.Value;
            entSalesHDR.RecordStatus = false;

            entSalesHDR.FK_DepoBranchID = cmbDepo.SelectedValue.ToString2().ToInt32();
            entSalesHDR.GrandTotal = lblGrandTotal.Value;
            entSalesHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
            entSalesHDR.Roundoff = lblRoundoff.Value;
            entSalesHDR.Adjustment = txtAdjustment.Value;
            entSalesHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();

            entSalesHDR.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
            entSalesHDR.FK_SalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
            entSalesHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
            entSalesHDR.ExRate = txtExRate.Value2;
            entSalesHDR.DueDays = txtDueDays.Value;
            entSalesHDR.PartysName = txtPartyName.Text;
            entSalesHDR.AddnlDiscount = txtAddDiscAmount.Value;
            entSalesHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
            entSalesHDR.CashOrCredit = radCash.Checked ? true : false;
            if (cmbSalesMan.SelectedValue != null && cmbSalesMan.Text != "None")
            {
                entSalesHDR.FK_SalesmanID = cmbSalesMan.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesHDR.FK_SalesmanID = null;
            }
            if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
            {
                entSalesHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesHDR.FK_AgentID = null;
            }
            
            entSalesHDR.MobileNumber = txtMobile.Text;
			entSalesHDR.CardNumber = txtCardNo.Text;
            entSalesHDR.Remarks = txtRemarks.Text;
            //If QuickPay not clicked update CashReceivedAmount
            if (blnPartyUnderCashInHand)
			{
				decimal dcmOtherPaid = 0;
				List<SalesPayment> entOtherPays = entSalesPayments.Where(x => x.isCash == false).ToList();
				if(entOtherPays != null)
				{
					dcmOtherPaid = entOtherPays.Sum(x => x.Payment).ToDecimal();
				}
				entSalesHDR.CashReceivedAmount = lblGrandTotal.Value - dcmOtherPaid;
				
			}
            entSalesHDR.RoundNo = GlobalFunctions2.iRoundDecimals;
        }
        public void ExportSales()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Sales files (*.sls)|*.sls";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entSalesDTLs != null && entSalesDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    SalesSerialize _salesSerialize = new SalesSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesHDR = entSalesHDR;
                    _salesSerialize.entSalesDTLs = entSalesDTLs;
                    _salesSerialize.entSalesAdjustments = entSalesAdjustments;
                    _salesSerialize.entSalesAnalysisDTLs = entSalesAnalysisDTLs;
                    _salesSerialize.entSalesPayments = entSalesPayments;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.ExportSales(_salesSerialize,svDlg.FileName);
                }
            }
        }
        public void ImportSales()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Sales files (*.sls)|*.sls";
             if (opnDlg.ShowDialog() == DialogResult.OK)
             {
                 SalesSerialize _salesSerialize = new SalesSerialize();
                _salesSerialize= _serHelper.ImportSales(opnDlg.FileName);
                if (_salesSerialize != null)
                {
                    entSalesHDR = _salesSerialize.entSalesHDR;
                    entSalesDTLs = _salesSerialize.entSalesDTLs;
                    entSalesAdjustments = _salesSerialize.entSalesAdjustments;
                    entSalesAnalysisDTLs = _salesSerialize.entSalesAnalysisDTLs;
                    entSalesPayments = _salesSerialize.entSalesPayments;
                    entSalesHDR.id = 0;
                    foreach (SalesDTL dtl in entSalesDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesHDRID = 0;
                    }
                    foreach (SalesAdjustment dtl in entSalesAdjustments)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesHDRID = 0;
                    }
                    foreach (SalesAnalysisDTL dtl in entSalesAnalysisDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesHDRID = 0;
                    }
                    foreach(SalesPayment pay in entSalesPayments)
                    {
                        pay.id = 0;
                        pay.FK_SalesHDRID = 0;
                    }
                    BindGrid();
                    ReloadGridCombos();

                }
             }
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (cmbParty.SelectedValue == null)
                {
                    errProvider.SetError(cmbParty, "Party Must be selected!");
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entSalesDTLs != null && entSalesDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    string sTo = "";
                    int iAccountID = cmbParty.SelectedValue.ToString().ToInt32();
                    Party _party = db.Parties.Where(x => x.FK_Account == iAccountID).FirstOrDefault();
                    if (_party != null)
                    {
                        PartyDTL _partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == _party.id).FirstOrDefault();
                        if (_partyDtl != null)
                        {
                            sTo = _partyDtl.Email;
                        }
                    }
                    else
                    {
                        Supplier _supplier = db.Suppliers.Where(x => x.FK_Account == iAccountID).FirstOrDefault();
                        if (_supplier != null)
                        {
                            SupplierDTL supplierDtl = db.SupplierDTLs.Where(x => x.FK_SupplierID == _supplier.id).SingleOrDefault();
                            if (supplierDtl != null)
                            {
                                sTo = supplierDtl.Email;
                            }
                        }
                    }
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show("Email address of party or supplier must be set!");
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sPath = Application.StartupPath + "\\Temp\\Sales_" + txtVoucherNo.Text + ".sls";
                    string sExportPath = Application.StartupPath + "\\Temp\\Sales_" + txtVoucherNo.Text + ".pdf";
                    SalesSerialize _salesSerialize = new SalesSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesHDR = entSalesHDR;
                    _salesSerialize.entSalesDTLs = entSalesDTLs;
                    _salesSerialize.entSalesAdjustments = entSalesAdjustments;
                    _salesSerialize.entSalesAnalysisDTLs = entSalesAnalysisDTLs;
                    _salesSerialize.entSalesPayments = entSalesPayments;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.ExportSales(_salesSerialize, sPath);
                    string sBody ="";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    sBody = atLocalSettings.Default.SalesEmailTemplate;
                    sBody= sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@CompanyAddress", GlobalFunctions.sCompanyAddress)
                    .Replace("@CompanyName", GlobalFunctions.sCompanyName)
                    .Replace("@CompanyEmail", GlobalFunctions.sCompanyEmail)
                    .Replace("@CompanyMobile", GlobalFunctions.sCompanyMobile)
                    .Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@GrandTotal", lblGrandTotal.Value.ToString(NumberFormat));
                   
                    _mailHelper.sSubject = "Sales Invoice Voucher No: " + txtVoucherNo.Text;
                    _mailHelper.sBody = sBody;
                    if (GlobalFunctions.blnConfirmationForEmail)
                    {
                        EmailConfirmationView emailConfirm = new EmailConfirmationView(_mailHelper.sSubject,_mailHelper.sBody);
                        if(emailConfirm.ShowDialog()==DialogResult.OK)
                        {
                            _mailHelper.sSubject = emailConfirm.sSubject;
                            _mailHelper.sBody = emailConfirm.sBody;
                        }
                        this.Cursor = Cursors.WaitCursor;
                    }
                    if (File.Exists(sPath))
                    {
                        _mailHelper.entAttachments.Add(new Attachment(sPath));
                    }
                    if (entSalesHDR.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.PrintOut(MessageKeys.MsgSalesInvoice, entSalesHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), true, sExportPath);
                        if (File.Exists(sExportPath))
                        {
                            _mailHelper.entAttachments.Add(new Attachment(sExportPath));
                        }
                    }
                    _mailHelper.SendEmail();
                    if (File.Exists(sExportPath))
                    {
                        File.Delete(sExportPath);
                    }
                    if (File.Exists(sPath))
                    {
                        File.Delete(sPath);
                    }

                    MessageBox.Show("Sending mail succeeded");
                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private bool isWeughScaleBarcode(string sBarcode, out decimal dcmQty, out decimal dcmAmount, out int iProductID,out int iWeighScaleReadMode)
        {
            iWeighScaleReadMode=0;
            string sWeightWhole = "", sWeightFraction = "", sRateWhole = "", sRateFraction = "";
            dcmQty = 0; dcmAmount = 0; iProductID = 0;
            string sCheckDigit = "";
            if (_weighScale == null) { return false; }
            if (_weighScale.POSChar != "")
            {
                if (sBarcode.Substring(0, _weighScale.POSChar.Length) == _weighScale.POSChar) // Check POS Char Found in Barcode
                {
                    return false;
                }
            }
            string spcode = sBarcode.Substring(_weighScale.POSChar.Length, _weighScale.PcodeLength.toInt32());
            Product _product = db.Products.Where(x => x.Code == spcode).FirstOrDefault();
            if (_product == null) { return false; }
            ProductVRL _productVRL = db.ProductVRLs.Where(x => x.FK_ProductID == _product.id).SingleOrDefault();
            if (_productVRL == null) { return false; }
            if (_productVRL.WeighScaleReadMode == null) { return false; }
            if (_productVRL.IsWeighingScaleProduct == null) { return false; }
            if (_productVRL.IsWeighingScaleProduct.toInt32() == 0) { return false; }
            iWeighScaleReadMode = (int)_productVRL.WeighScaleReadMode;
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
                dcmQty = (sWeightWhole.ToString() + "." + sWeightFraction.ToString()).ToDecimal();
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
                dcmAmount = (sRateWhole.ToString() + "." + sRateFraction.ToString()).ToDecimal();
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
                dcmQty = (sWeightWhole.ToString() + "." + sWeightFraction.ToString()).ToDecimal();
                dcmAmount = (sRateWhole.ToString() + "." + sRateFraction.ToString()).ToDecimal();
                if (dcmAmount == 0 && dcmQty == 0) { return false; }
            }
            if (sCheckDigit.Length != _weighScale.CheckDigit.ToInt32())
            {
                return false;
            }
            iProductID = _product.id;
           // AddWeighScaleProduct(_product, dcmQty, dcmAmount);
            return true;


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
		private void CalcProfit()
		{
			 if(lblProfit.Visible)
			{
				decimal dcmBillProfit = 0;
				decimal dcmCurrDtlCost = 0;
				foreach(SalesDTL dtl in entSalesDTLs)
				{
					if(dtl.FK_ProductID != null)
					{
						dcmCurrDtlCost = aniHelper.GetSalesDtlCost(ref db, entSalesHDR, dtl, txtExRate.Value2);
                        dtl.Profit = dtl.TaxableAmount.ToDecimal() - dcmCurrDtlCost;
                        dcmBillProfit += dtl.Profit.Value;
					}
				}
				lblProfit.Text =MessageKeys.MsgProfit + ": " + GlobalFunctions.getFormattedValue(NumberFormat, dcmBillProfit);
			}
		}
        private void FindSalesItem()
        {
            try
            {
                SalesSearchView frm = new SalesSearchView(entSalesDTLs);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.selectedItem != null)
                    {
                        int _selectedIndex = entSalesDTLs.IndexOf(frm.selectedItem);
                        if (_selectedIndex != -1)
                        {
                            bindSalesDTL.Position = _selectedIndex;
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
                catch (Exception ex)
                {
					ExceptionManager.Process(ex);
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
					ExceptionManager.Process(ex);
                }
            }
        }
        private void fnRefreshDisplay(SalesDTL salesDtl)
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                try
                {
                    if (salesDtl != null)
                    {
                        string sMessage = String.Format("{0,-15}", salesDtl.ProductName).Substring(0, 15);
                        sMessage = sMessage + " " + String.Format("{0,-4}", salesDtl.Qty.ToString(NumberFormat)).Substring(0, 4);
                        sMessage = sMessage + String.Format("{0,-6}", salesDtl.Rate.ToString(NumberFormat)).Substring(0, 6) + " TOT:" + lblGrandTotal.Value.ToString(NumberFormat);
                        ShowDisplayMessage(sMessage);
                    }
                    else
                    {
                        string sMessage = lblGrandTotal.Value.ToString();
                        ShowDisplayMessage(sMessage);
                    }
                }
                catch { }
            }
        }
        #endregion

        #region GridMethods
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (!bindSalesDTL.AllowNew) { return; }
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
        private SalesDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    SalesDTL SalesDTL = (SalesDTL)dgDetails.CurrentRow.DataBoundItem;
                    return SalesDTL;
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
                bindSalesDTL.DataSource = null;
                bindSalesDTL.DataSource = entSalesDTLs;
                dgDetails.DataSource = bindSalesDTL;
                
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
                col_FreeQty.Visible = GlobalFunctions.blnFreeIssues;
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscount;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscount;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscount;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTax;
                col_ExciseAmount.Visible = GlobalFunctions.blnExiseDuty;

                colDisc2.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;
                colDisc2Percentage.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;

                col_VATAmount.Visible = GlobalFunctions.blnVAT;
                col_VATPerc.Visible = GlobalFunctions.blnVAT;
                col_Tax1Amount.Visible = GlobalFunctions.blnTax1;
                col_Tax1Perc.Visible = GlobalFunctions.blnTax1;
                col_Tax2Amount.Visible = GlobalFunctions.blnTax2;
                col_Tax2Perc.Visible = GlobalFunctions.blnTax2;
                col_Tax3Amount.Visible = GlobalFunctions.blnTax3;
                col_Tax3Perc.Visible = GlobalFunctions.blnTax3;
                
                
                
                

                col_Tax1Amount.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %";
                col_Tax3Perc.HeaderText = GlobalFunctions.Tax3Caption + " %";
                cmbSalesType.Visible = GlobalFunctions.blnShowSalesType;
                lblSalesType.Visible = GlobalFunctions.blnShowSalesType;
                if (GlobalFunctions.blnGST)
                {
                    col_SGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SGSTColumnInSales);
                    col_SGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SGSTColumnInSales);
                    col_IGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.IGSTColumnInSales);
                    col_IGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.IGSTColumnInSales);
                    col_CGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.CGSTColumnInSales);
                    col_CGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.CGSTColumnInSales);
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

                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInSales;
                col_SalesMan.Visible = GlobalFunctions.blnSalesManInSalesInvoiceGrid;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
                //History Grid
                col_his_usertype1.HeaderText = Common.GlobalFunctions.UserType1Caption;
                col_his_usertype2.HeaderText = Common.GlobalFunctions.UserType2Caption;
                col_his_usertype3.HeaderText = Common.GlobalFunctions.UserType3Caption;
                col_his_usertype4.HeaderText = Common.GlobalFunctions.UserType4Caption;
                col_his_bacth.Visible = GlobalFunctions.blnBatch;
                col_his_unit.Visible = GlobalFunctions.blnUnit;
                col_his_multirate.Visible = GlobalFunctions.blnMultiRate;
                col_his_usertype1.Visible = GlobalFunctions.blnUserType1;
                col_his_usertype2.Visible = GlobalFunctions.blnUserType2;
                col_his_usertype3.Visible = GlobalFunctions.blnUserType3;
                col_his_usertype4.Visible = GlobalFunctions.blnUserType4;
                col_his_ExRate.Visible = GlobalFunctions.blnMultiCurrency;
                

                //Purchase History Grid
                col_phis_usertype1.HeaderText = Common.GlobalFunctions.UserType1Caption;
                col_phis_usertype2.HeaderText = Common.GlobalFunctions.UserType2Caption;
                col_phis_usertype3.HeaderText = Common.GlobalFunctions.UserType3Caption;
                col_phis_usertype4.HeaderText = Common.GlobalFunctions.UserType4Caption;
                col_phis_bacth.Visible = GlobalFunctions.blnBatch;
                col_phis_unit.Visible = GlobalFunctions.blnUnit;
                col_phis_multirate.Visible = GlobalFunctions.blnMultiRate;
                col_phis_usertype1.Visible = GlobalFunctions.blnUserType1;
                col_phis_usertype2.Visible = GlobalFunctions.blnUserType2;
                col_phis_usertype3.Visible = GlobalFunctions.blnUserType3;
                col_phis_usertype4.Visible = GlobalFunctions.blnUserType4;
                col_phis_ExRate.Visible = GlobalFunctions.blnMultiCurrency;

                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInSales;
                col_AddnlAmount.Visible = GlobalFunctions.blnAddnlAmountinSalesTransactions;
                col_InclAddnlAmount.Visible = GlobalFunctions.blnInclAddnlAmountinSalesTransactions;
                col_OtherUnit.Visible = GlobalFunctions.blnOtherUnitColumnInTransactions;
                col_MultiQty.Visible = GlobalFunctions.blnMultiQtyColumnInTransactions;

                col_Expression.Visible = blnExpression;
                if (col_MultiQty.Visible) dgDetails.Columns[col_Qty.Index].ReadOnly = true;

                col_Depot.Visible = GlobalFunctions.blnSubDepo && GlobalFunctions.blnDepoinSalesGrid;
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
                col_SlabDiscount.DefaultCellStyle.Format=NumberFormat;
                col_SpcialDiscount.DefaultCellStyle.Format=NumberFormat;
                colDisc2.DefaultCellStyle.Format = NumberFormat;
                colDisc2Percentage.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Amount.DefaultCellStyle.Format=NumberFormat;
                col_Tax2Amount.DefaultCellStyle.Format=NumberFormat;
                col_Tax3Amount.DefaultCellStyle.Format=NumberFormat;
                col_TaxableAmount.DefaultCellStyle.Format=NumberFormat;
                col_VATAmount.DefaultCellStyle.Format=NumberFormat;
                col_SpcialDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_his_qty.DefaultCellStyle.Format = NumberFormat;
                col_his_srate.DefaultCellStyle.Format = NumberFormat;
                col_his_ExRate.DefaultCellStyle.Format = NumberFormat;
                col_his_LCRate.DefaultCellStyle.Format = NumberFormat;
                col_phis_qty.DefaultCellStyle.Format = NumberFormat;
                col_phis_srate.DefaultCellStyle.Format = NumberFormat;
                col_phis_ExRate.DefaultCellStyle.Format = NumberFormat;
                col_phis_LCRate.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscPerc.DefaultCellStyle.Format = NumberFormat;
                col_AddnlAmount.DefaultCellStyle.Format = NumberFormat;
                col_InclAddnlAmount.DefaultCellStyle.Format = NumberFormat;
                col_Profit.DefaultCellStyle.Format = NumberFormat;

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
            SalesDTL SalesDTL = getCurrent();
            if (SalesDTL != null)
            {
                int iProductID = SalesDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, SalesDTL.FK_ProductID.toInt32(), BatchName);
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
            SalesDTL SalesDTL = getCurrent();
            if (SalesDTL != null)
            {
                int iProductID = SalesDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, SalesDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
        private void FillProductDetailsFromID(int iProductID)
        {
            SalesDTL salesDtl = getCurrent();
            if (salesDtl != null) 
			{
                if (iBillMultirate != 0)
                {
                    salesDtl.FK_RateID = iBillMultirate;
                }
                aniHelper.FillProductDetailsFromID(iProductID, salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
				salesDtl.Rate /= txtExRate.Value2;
				salesDtl.InclusiveRate /= txtExRate.Value2;
				salesDtl.AddnlDiscPerc = txtAddDiscPerc.Value;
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

        private DataGridViewRow GetProductAlreadyExistRow(int _ProductID, DataGridViewRow currentRow)
        {
            DataGridViewRow drowProductExist=null;
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow!=currentRow)
                {
                    SalesDTL _invDtl = (SalesDTL)drow.DataBoundItem;
                    ProductUnit punit=null;
                    if(_invDtl!=null)
                    {
                        punit=db.ProductUnits.Where(x=>x.FK_ProductID ==_ProductID 
                            && x.isBaseUnit==1
                            ).SingleOrDefault();
                    }
                    if (_invDtl.FK_ProductID == _ProductID && (_invDtl.FK_UnitID == null
                        || (punit!=null && _invDtl.FK_UnitID==punit.id)
                        )
                        )
                    {
                        drowProductExist = drow;
                        break;
                    }
                }
            }
            return drowProductExist;
        }
        private DataGridViewRow GetUnitBarcodeAlreadyExistRow(string  sunitBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow drowUnitBarcodeExist = null;
            ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sunitBarcode && x.isDefault == true).FirstOrDefault();
            if (prateUnit == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.FK_UnitID==prateUnit.FK_UnitID && _invDtl.FK_ProductID==prateUnit.FK_ProductID)
                    {
                        drowUnitBarcodeExist = drow;
                        break;
                    }
                }
            }
            return drowUnitBarcodeExist;
        }
        private DataGridViewRow GetBatchBarcodeAlreadyExistRow(string sBatchBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow drowBatchBarcodeExist = null;
            ProductRates prateBatch = db.ProductRates.Where(x => x.BatchBarcode == sBatchBarcode).FirstOrDefault();
            if (prateBatch == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.FK_BatchID == prateBatch.FK_BatchID && _invDtl.FK_ProductID == prateBatch.FK_ProductID)
                    {
                        drowBatchBarcodeExist = drow;
                        break;
                    }
                }
            }
            return drowBatchBarcodeExist;
        }
        private DataGridViewRow GetProductRateBarcodeAlreadyExistRow(int iBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow droPrateBarcodeExist = null;
            ProductRates prate = db.ProductRates.Where(x => x.id == iBarcode).FirstOrDefault();
            if (prate == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.iBarcode == iBarcode)
                    {
                        droPrateBarcodeExist = drow;
                        break;
                    }
                }
            }
            return droPrateBarcodeExist;
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            int iWeighScaleMode=0;
            int? iSerialProductID;
            string serialString;
            decimal dcmWeQty,dcmWeAmount;
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodeSales && (GlobalFunctions.blnRateWiseBarcodeReading||GlobalFunctions.blnBatchSelection ))
            {
                SalesDTL salesDtl = getCurrent();
                if (salesDtl == null) { return false; }
                int _SelectedProduct;
                DataGridViewRow drPrateBarcodeExist = GetProductRateBarcodeAlreadyExistRow(iBarcodeID, dgDetails.CurrentRow);
                if (drPrateBarcodeExist != null && GlobalFunctions.blnMergeItemWhileUsingBarcode)
                {
                    SalesDTL _invDtl = (SalesDTL)drPrateBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    entSalesDTLs.Remove(_invDtl);
                    entSalesDTLs.Insert(entSalesDTLs.Count - 1, _invDtl);
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                    SplitAdditionalDiscount(false);
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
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
				salesDtl.Rate = prate.SalesRate / txtExRate.Value2;
                salesDtl.InclusiveRate = salesDtl.Rate;
                salesDtl.iBarcode = iBarcodeID;
                LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);

				salesDtl.AddnlDiscPerc = txtAddDiscPerc.Value;
                ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                DataGridViewRow drProductExist=GetProductAlreadyExistRow(product.id, dgDetails.CurrentRow);
                if (drProductExist != null && GlobalFunctions.blnUsingBarcodeSales && GlobalFunctions.blnMergeItemWhileUsingBarcode)
                {
                    SalesDTL _invDtl = (SalesDTL)drProductExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    entSalesDTLs.Remove(_invDtl);
                    entSalesDTLs.Insert(entSalesDTLs.Count - 1, _invDtl);
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                    SplitAdditionalDiscount(false);
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }

                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();                
                FillProductDetailsFromID(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodeSales) // Unit Based Barcode
            {
                DataGridViewRow dUnitBarcodeExist = GetUnitBarcodeAlreadyExistRow(sBarcodeID, dgDetails.CurrentRow);
                if (dUnitBarcodeExist != null && GlobalFunctions.blnMergeItemWhileUsingBarcode)
                {
                    SalesDTL _invDtl = (SalesDTL)dUnitBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    entSalesDTLs.Remove(_invDtl);
                    entSalesDTLs.Insert(entSalesDTLs.Count - 1, _invDtl);
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                    ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                    SplitAdditionalDiscount(false);
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                dgDetails.CurrentRow.Cells[col_Batch.Name].Value = null;
                dgDetails.CurrentRow.Cells[col_MultiRate.Name].Value = null;
                FillProductDetailsFromID(prateUnit.FK_ProductID.toInt32());
             //   dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.SalesRate / txtExRate.Value2;
				dgDetails.CurrentRow.Cells[col_InclusiveRate.Name].Value = dgDetails.CurrentRow.Cells[col_Rate.Name].Value;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodeSales) // Batch Barcode
            {
                DataGridViewRow dBatchBarcodeExist = GetBatchBarcodeAlreadyExistRow(sBarcodeID, dgDetails.CurrentRow);
                if (dBatchBarcodeExist != null && GlobalFunctions.blnMergeItemWhileUsingBarcode)
                {
                    SalesDTL _invDtl = (SalesDTL)dBatchBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    entSalesDTLs.Remove(_invDtl);
                    entSalesDTLs.Insert(entSalesDTLs.Count - 1, _invDtl);
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                    ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                    SplitAdditionalDiscount(false);
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                ProductRates prateBatch = db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillProductDetailsFromID(prateBatch.FK_ProductID.toInt32());
                dgDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = null;
                dgDetails.CurrentRow.Cells[col_MultiRate.Name].Value = null;
                dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.SalesRate / txtExRate.Value2;
				dgDetails.CurrentRow.Cells[col_InclusiveRate.Name].Value = dgDetails.CurrentRow.Cells[col_Rate.Name].Value;
                ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db,sBarcodeID, out iWeProductID))
            {
                DataGridViewRow drProductExist = GetProductAlreadyExistRow(iWeProductID, dgDetails.CurrentRow);
                if (drProductExist != null)
                {
                    SalesDTL _invDtl = (SalesDTL)drProductExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    entSalesDTLs.Remove(_invDtl);
                    entSalesDTLs.Insert(entSalesDTLs.Count - 1, _invDtl);
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                    ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                    SplitAdditionalDiscount(false);
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iWeProductID;
                FillProductDetailsFromID(iWeProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iWeProductID);
               
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (isWeughScaleBarcode(sBarcodeID, out dcmWeQty, out dcmWeAmount, out iWeProductID, out iWeighScaleMode))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iWeProductID;
                FillProductDetailsFromID(iWeProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iWeProductID);
                if (iWeighScaleMode == (int)ENMVWeighScaleReadMethod.QtyWise)
                {
                    dgDetails.CurrentRow.Cells[col_Qty.Name].Value = dcmWeQty;
                }
                else if (iWeighScaleMode == (int)ENMVWeighScaleReadMethod.AmountWise)
                {
                    decimal dcRate=dgDetails.CurrentRow.Cells[col_Rate.Name].Value.ToString2().ToDecimal();
                    if(dcRate!=0)
                    {
                        dgDetails.CurrentRow.Cells[col_Qty.Name].Value = dcmWeAmount /dcRate ;
                    }
                }
                else if (iWeighScaleMode == (int)ENMVWeighScaleReadMethod.AmountAndQty)
                {
                    dgDetails.CurrentRow.Cells[col_Qty.Name].Value = dcmWeQty;
                    dgDetails.CurrentRow.Cells[col_Rate.Name].Value = dcmWeAmount;
                }

                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.Sales, out serialString, out iSerialProductID))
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
            else if (sBarcodeID.Length == 20 && db.Products.Where(ANICommon.TextilesBarcodeMatch(sBarcodeID)).Any())
            {
                Product product = db.Products.Where(ANICommon.TextilesBarcodeMatch(sBarcodeID)).FirstOrDefault();
                
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();

                SalesDTL salesDtl = getCurrent();
                salesDtl.ProductCode = product.Code;
                salesDtl.ProductName = product.Name;
                salesDtl.FK_ProductID = product.id;
                salesDtl.Qty = ANICommon.GetTextilesBarcodeQty(sBarcodeID);
                salesDtl.GrossAmount = ANICommon.GetTextilesBarcodeAmount(sBarcodeID);
                salesDtl.Rate = salesDtl.GrossAmount / (salesDtl.Qty == 0 ? 1 : salesDtl.Qty);
                salesDtl.InclusiveRate = salesDtl.Rate;
                salesDtl.SalesRate = aniHelper.GetDefaultRate(db, _productID).SalesRate;

                ProductUnit productUnit = db.ProductUnits.FirstOrDefault(x => x.FK_ProductID == _productID && x.isBaseUnit == 1);
                salesDtl.FK_UnitID = productUnit != null ? (int?)productUnit.id : null;
                dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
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
                this.Text = MessageKeys.MsgSalesInvoice;
                GlobalFunctions.fnLoadMasterEntities(db);
                if (GlobalFunctions.blnEnableLoyaltyCard)
                {
                    pnlLoyaltyDetails.Location = atACC.Common.atLocalSettings.Default.LoyaltyPanelLocation;
                    pnlLoyaltyDetails.Visible = atACC.Common.atLocalSettings.Default.blnVisibleLoyaltyDetails;
                    btnShowLoyaltyDetails.Visible = true;
                    btnLoyaltyHistory.Visible = true;
                }
                else
                {
                    btnAgents.Location = btnLoyaltyHistory.Location;
                    btnAgents.Size = btnLoyaltyHistory.Size;
                    btnAgents.Text = "Agents";
                }
                btnAgents.Visible = GlobalFunctions.blnAgentJobInSalesInvoice;
                entAdjustmentAccounts = GlobalFunctions.entAdjustmentAccounts;
                entAddorLess = GlobalFunctions.entAddorLess;
                
                LoadSettings();
                LoadDefaultSettings();
                LoadProducts();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                
                LoadPoleDisplayEntity();
                initPoleDisplay();
                //GetSeqNo("");
                ShowToolTip();

                
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                radCash.Checked = true;
                pnlCashOrCredit.Visible = GlobalFunctions.blnCashOrCreditinSalesInvoice;
                lblPartialOrFullPaid.Visible = false;
                if (!GlobalFunctions.blnUsrHidePurchaseRateWhileSelling)
                    lblProfit.Visible = col_Profit.Visible = GlobalFunctions.blnShowProfitinSales;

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
                //initEntities();
                //initGridColumns();
                //ApplyGridStyles();
                //PopulateCombos();
                Clear();
                //BindGrid();                
                GetSeqNo("");
				SetFocus();
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.New);
                
            }
        }
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbSalesType.SelectedValue == null)
            {
                errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                return false;
            }
            if (entSalesHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            if(printInvoice.PrintOut("Sales Invoice", entSalesHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview))
            {
                SqlHelper _sqlHelper = new SqlHelper();
                _sqlHelper.ExecuteNonQuery("update TB_ANI_SalesHDR set PrintCount=isnull(PrintCount,0)+1 where id=" + entSalesHDR.id);
            }
            return true;
        }
        private void PurchaseInvoiceView_atAfterInitialise()
        {
            PurchaseInvoiceView_atNewClick(null);
        }
        private bool PurchaseInvoiceView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entSalesDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepo.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbSalesType.SelectedValue == null) { errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected); cmbSalesType.Focus(); return false; }
                if (cmbSalesAccount.SelectedValue == null) { errProvider.SetError(cmbSalesAccount, MessageKeys.MsgSalesAccountMustBeSelected); cmbSalesAccount.Focus(); return false; }                
                if(GlobalFunctions.blnRemarksMandatoryInSales)
                {
                    if (entSalesHDR == null) { atMessageBox.Show("Remarks must be entered!");return false; }
                    if(entSalesHDR.Remarks==null) { atMessageBox.Show("Remarks must be entered!"); return false; }
                    if(entSalesHDR.Remarks.Trim()=="") { atMessageBox.Show("Remarks must be entered!"); return false; }
                }
                if (GlobalFunctions.blnSalesmanMandatoryInSales)
                {
                    if (cmbSalesMan.SelectedValue.ToInt32() == 0) { errProvider.SetError(cmbSalesMan, "Salesman must be selected!"); cmbSalesMan.Focus(); return false; }
                }
                if (GlobalFunctions.blnCashOrCreditinSalesInvoice)
                {
                    int iPartyAccountID = cmbParty.SelectedValue.ToInt32();
                    blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
                    if (radCash.Checked && !blnPartyUnderCashInHand)
                    {
                        if (entSalesPayments.Sum(x => x.Payment).ToDecimal() != lblGrandTotal.Value)
                        {
                            MessageBox.Show("Full payment must be entered for cash invoice!");
                            return false;
                        }
                    }
                    if (!blnPartyUnderCashInHand && radCredit.Checked)
                    {
                        decimal dcmCreditLimit = 0;
                        var climit = (from pty in db.Parties
                                      join dtl in db.PartyDTLs on pty.id equals dtl.FK_PartyID
                                      where pty.FK_Account == iPartyAccountID
                                      select dtl.CreditLimit
                                     ).FirstOrDefault();
                        if (climit != null)
                        {
                            dcmCreditLimit = climit.ToDecimal();
                        }
                        else
                        {
                            var Supplierclimit = (from pty in db.Suppliers
                                          join dtl in db.SupplierDTLs on pty.id equals dtl.FK_SupplierID
                                          where pty.FK_Account == iPartyAccountID
                                          select dtl.CreditLimit
                                    ).FirstOrDefault();
                            dcmCreditLimit = Supplierclimit.ToDecimal();
                        }
                        if (dcmCreditLimit > 0)
                        {
                            decimal dcmCurrentBalance = aniHelper.getAccountBalance(iPartyAccountID, entSalesHDR.FK_VoucherHdrID.ToInt32());
                            decimal dcmNetBalance = dcmCurrentBalance + txtBalance.Value;
                            string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                            if (dcmNetBalance > dcmCreditLimit)
                            {
                                string _Message = "Credit Limit exceeded!" +
                                                   "\nCredit Limit Amount =  " + GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) +
                                                    "\nOld Balance = " + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentBalance) +
                                                   "\nCurrent Balance = " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance);
                                atMessageBox.Show(_Message, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }
                        }
                    }
                }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                if (GlobalFunctions.dcmUserDiscountPercentage != 0)
                {
                    if (txtAddDiscPerc.Value > GlobalFunctions.dcmUserDiscountPercentage)
                    {
                        errProvider.SetError(txtAddDiscPerc, "Discount percentage must be less than " + GlobalFunctions.dcmUserDiscountPercentage + " for this user");
                        txtAddDiscPerc.Value = 0;
                        txtAddDiscAmount.Value = 0;
                        SplitAdditionalDiscount(false);
                        return false;
                    }
                }
                if (GlobalFunctions.blnEInvoicingPhase2)
                {                    
                    if (cmbSalesType.Text.Contains("B2B"))
                    {
                        int iPartyAccountId = cmbParty.SelectedValue.ToInt32();
                        Party party = db.Parties.FirstOrDefault(x => x.FK_Account == iPartyAccountId);
                        if (party == null)
                        {
                            errProvider.SetError(cmbParty, "Party is not valid"); cmbParty.Focus(); return false;
                        }
                        else
                        {
                            PartyDTL partyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == party.id);
                            if (!cmbSalesType.Text.Contains("Export"))
                            {
                                if (string.IsNullOrEmpty(partyDtl.Tax2No))
                                {
                                    atMessageBox.Show("Party VAT No not set. Cannot save.");
                                    return false;
                                }
                                if (partyDtl.Tax2No.Length != 15)
                                {
                                    atMessageBox.Show("Party VAT No not valid. Cannot save.");
                                    return false;
                                }

                                if (partyDtl.Country == "" || partyDtl.Country == "Saudi Arabia")
                                {
                                    string sWarnMsg = "";
                                    if (string.IsNullOrEmpty(partyDtl.Address1))
                                    {
                                        sWarnMsg = "Party Building Number not set.";
                                    }
                                    else if (string.IsNullOrEmpty(partyDtl.Address2))
                                    {
                                        sWarnMsg = "Party Street Name not set.";
                                    }
                                    else if (string.IsNullOrEmpty(partyDtl.City))
                                    {
                                        sWarnMsg = "Party City not set.";
                                    }
                                    else if (string.IsNullOrEmpty(partyDtl.PostalCode))
                                    {
                                        sWarnMsg = "Party Postal Code not set.";
                                    }
                                    else if (string.IsNullOrEmpty(partyDtl.State))
                                    {
                                        sWarnMsg = "Party District not set.";
                                    }
                                    else if (string.IsNullOrEmpty(partyDtl.Country))
                                    {
                                        sWarnMsg = "Party Country not set.";
                                    }
                                    if (sWarnMsg != "")
                                    {
                                        if (atMessageBox.Show(sWarnMsg + "\nDo you want to continue?", MessageBoxButtons.YesNo) == DialogResult.No)
                                            return false;
                                    }
                                }
                            }
                            else if (string.IsNullOrEmpty(partyDtl.Country))
                            {
                                atMessageBox.Show("Party Country not set.");
                                return false;
                            }
                        }

                    }
                }
                bool isRefernceFound = false;
                if (!NewRecord && !ANICommon.ValidateReferences(sqlHelper, ENMVMTTransactionType.Sales, entSalesHDR.id, out isRefernceFound))
                    return false;
                if (!NewRecord && isRefernceFound && entSalesHDR.FK_CashAccountID != cmbParty.SelectedValue.ToInt32())
                {
                    atMessageBox.Show("Reference exists, Party cannot be changed"); return false;
                }


                if (!blnPartyUnderCashInHand && !aniHelper.CheckSalesmanCreditLimit(cmbSalesMan.SelectedValue.ToInt32(), txtBalance.Value, entSalesHDR.FK_VoucherHdrID ?? 0, dtVoucherDate.Value))
                    return false;

                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    SalesDTL SalesDTL = (SalesDTL)drow.DataBoundItem;
                    if (SalesDTL != null && SalesDTL.FK_ProductID != null)
                    {
                        if (SalesDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (SalesDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (SalesDTL.Qty == null)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((SalesDTL.Qty.ToDecimal() + SalesDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if (GlobalFunctions.blnEInvoicingPhase2 && SalesDTL.Qty < 0)
                        {
                            MessageBox.Show("Qty must be greater than 0");
                            //drow.ErrorText = ex.Message;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        try
                        {
                            aniHelper.ValidateSalesRate(db, SalesDTL, txtExRate.Value2);
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message != "")
                            {
                                drow.ErrorText = ex.Message;
                                dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                                return false;
                            }
                        }
                        try
                        {
                            if (SalesDTL.DeliveryNoteDTLID == null)// not called from dn
                            {
                                decimal? dcmOldQty = 0;
                                if (!NewRecord)
                                {
                                    using (atACCContextEntities db2 = atContext.CreateContext())
                                    {
                                        var OldDTL = db2.SalesDTLs.Where(x => x.id == SalesDTL.id).SingleOrDefault();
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
                                aniHelper.ValidateNegetiveStock(SalesDTL, NewRecord, SalesDTL.FK_DepoBranchID ?? cmbDepo.SelectedValue.ToInt32(), dcmOldQty);
                            }
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message != "")
                            {
                                //drow.ErrorText = ex.Message;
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
                if (cmbAgent.Text != string.Empty && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    CalculateAgentCommission();
                }
                else
                {
                    AgentCommissionValue = 0;
                }
                if (cmbSalesMan.Text != string.Empty && cmbSalesMan.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnEnableSalesmanCommissionInSales)
                {
                    int SalesmanID = cmbSalesMan.SelectedValue.ToString2().ToInt32();
                    SalesmanCommissionValue = aniHelper.CalculateSalesmanCommission(db, SalesmanID, dtVoucherDate.Value, lblGrandTotal.Value);
                }
                else
                {
                    SalesmanCommissionValue = 0;
                }

                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }
                dcmPreviousBillAmount = lblGrandTotal.Value;
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entSalesHDR.Sanctioned = true;
                    PostVoucher();
                    entSalesHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    if (entSalesPayments.Count() > 0)
                    {
                        entSalesHDR.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
                    }
                    if (AgentCommissionValue != 0)
                    {
                        entSalesHDR.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
                    }
                    if (AgentPay == 1)
                    {
                        entSalesHDR.FK_AgentCommissionPaymentHDRID = entVoucherHDRAgentCommissionPayment.id;
                    }
                    if (SalesmanCommissionValue != 0)
                    {
                        entSalesHDR.FK_SalesmanCommissionVoucherHDRID = entVoucherHdrSalesmanCommission.id;
                    }
                    if (CardCommissionValue != 0)
                    {
                        entSalesHDR.FK_CardCommissionVoucherHDRID = entVoucherHdrCardCommission.id;
                    }
                }
                else
                {
                    entSalesHDR.Sanctioned = false;
                    if (entSalesHDR.FK_VoucherHdrID != null && entSalesHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_VoucherHdrID, ref db);
                        entSalesHDR.FK_VoucherHdrID = null;
                    }
                    if (entSalesHDR.FK_PaymentVoucherHDRID != null && entSalesHDR.FK_PaymentVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
                        entSalesHDR.FK_PaymentVoucherHDRID = null;
                    }
                    if (entSalesHDR.FK_AgentCommissionVoucherHDRID != null && entSalesHDR.FK_AgentCommissionVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionVoucherHDRID, ref db);
                        entSalesHDR.FK_AgentCommissionVoucherHDRID = null;
                    }
                    if (entSalesHDR.FK_AgentCommissionPaymentHDRID != null && entSalesHDR.FK_AgentCommissionPaymentHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionPaymentHDRID, ref db);
                        entSalesHDR.FK_AgentCommissionPaymentHDRID = null;
                    }
                }
                #endregion
                #region Saving Sales Invoice  Hdr Entity
                SalesHDRDataAssigning();
                if (NewRecord)
                {
                    db.SalesHDRs.AddObject(entSalesHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesHDR, System.Data.EntityState.Modified);
                }
                #endregion
                
                
                
                #region Removing Deleted Payments
                var p1 = entOldSalesPayments.Select(x => new { id = x.id });
                var p2 = entSalesPayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    SalesPayment delItPay = entOldSalesPayments.Where(x => x.id == deletedItem.id).First();
                    db.SalesPayments.DeleteObject(delItPay);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldSalesDTLs.Select(x => new { id = x.id });
                var a2 = entSalesDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalesDTL delItem = entOldSalesDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    UpdatePurchaseSalesDataMapping(delItem);
                    db.SalesDTLs.DeleteObject(delItem);
                    entSalesDTLs.Remove(delItem);
                    aniHelper.DeleteInventory(ref db, transType, entSalesHDR, delItem);
                    
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.Sales, entSalesHDR, delItem);
                    }
                }
                #endregion
                #region Adding or Updating SalesDTLs
                int iRowNo = 0;
				foreach(SalesDTL SalesDTL in bindSalesDTL.List)
				{
					if(SalesDTL.FK_ProductID != null)
					{
                        iRowNo--;
                        SalesDTL.FK_SalesHDRID = entSalesHDR.id;
						SalesDTL.ContextID = iContextID;
						SalesDTL.LocationID = GlobalFunctions.LoginLocationID;
						SalesDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (SalesDTL.FK_RateID == 0)
                        {
                            SalesDTL.FK_RateID = null;
                        }
                        if (SalesDTL.FK_BatchID == 0)
                        {
                            SalesDTL.FK_BatchID = null;
                        }
                        if (SalesDTL.FK_AgentID == 0)
                        {
                            SalesDTL.FK_AgentID = null;
                        }
                        if (db.SalesDTLs.Where(x => x.id == SalesDTL.id).ToList().Count == 0)
						{
                            //ProductRates prate = AddToProductRates(SalesDTL);
                            //SalesDTL.FK_ProductRateID = prate.id;
                            SalesDTL.id = iRowNo;
                            db.SalesDTLs.AddObject(SalesDTL);
							aniHelper.SaveInventory(ref db, transType, entSalesHDR, SalesDTL);
						}
						else
						{
							//UpdateProductRates(SalesDTL);
							db.ObjectStateManager.ChangeObjectState(SalesDTL, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entSalesHDR, SalesDTL);
						}

                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (SalesDTL.ExpressionValues != null)
                            {
                                foreach (var item in SalesDTL.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_SalesDTLID = SalesDTL.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(SalesDTL);
                            foreach (var item in newValues)
                            {
                                db.ExpressionValueDTLs.AddObject(item);
                            }
                        }
                        if (GlobalFunctions.blnAutoBundleCreation)
                        {
                            SalesDTL oldSalesDTL = entOldSalesDTLs.Where(x => x.id == SalesDTL.id).SingleOrDefault();
                            bundlingClass.SaveBundle(db, ENMVMTTransactionType.Sales, entSalesHDR, SalesDTL, oldSalesDTL, iRowNo);
                        }
					}
				}
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entSalesDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entSalesHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    foreach (SalesDTL salesDTL in bindSalesDTL.List)
                    {
                        if (salesDTL.FK_ProductID != null)
                        {
                            if(salesDTL.DeliveryNoteDTLID == null)
                                SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.Sales);
                            else
                                SerialHelper.SaveSerialNos(ref db, transType, entSalesHDR, salesDTL, ENMVMTTransactionType.DeliveryNote);
                        }
                    }
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldSalesAdjustments.Select(x => new { id = x.id });
                var ad2 = entSalesAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    SalesAdjustment addelItem = entOldSalesAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.SalesAdjustments.DeleteObject(addelItem);
                    entSalesAdjustments.Remove(addelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (SalesAdjustment adjustmentDtl in entSalesAdjustments)
                {
                    adjustmentDtl.FK_SalesHDRID = entSalesHDR.id;
                    adjustmentDtl.ContextID = iContextID;
                    adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                    adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                    {
                        db.SalesAdjustments.AddObject(adjustmentDtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldSalesAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entSalesAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    SalesAnalysisDTL andelItem = entOldSalesAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.SalesAnalysisDTLs.DeleteObject(andelItem);
                    entSalesAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (SalesAnalysisDTL anlysisdtl in entSalesAnalysisDTLs)
                {
                    anlysisdtl.FK_SalesHDRID = entSalesHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.SalesAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating Payments
                foreach (SalesPayment salesPayment in entSalesPayments)
                {
                    if (salesPayment.Payment!=0)
                    {
                        salesPayment.FK_SalesHDRID = entSalesHDR.id;
                        if (salesPayment.FK_MVInstrumentTypeID == 0)
                        {
                            salesPayment.FK_MVInstrumentTypeID = null;
                        }
                        if (db.SalesPayments.Where(x => x.id == salesPayment.id).ToList().Count == 0)
                        {
                            db.SalesPayments.AddObject(salesPayment);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(salesPayment, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region LoyaltyTransactions
                if (entLoyaltyTransaction != null && GlobalFunctions.blnEnableLoyaltyCard)
                {
                    if (db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text && x.VType == "SI" 
                    && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                    ).Any())
                    {
                        entLoyaltyTransaction.ContextID =(int)EnContextID.ANI_SalesInvoice;
                        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                        db.ObjectStateManager.ChangeObjectState(entLoyaltyTransaction, System.Data.EntityState.Modified);
                    }
                    else
                    {
                        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                        entLoyaltyTransaction.VNo = txtVoucherNo.Text;
                        entLoyaltyTransaction.VType = "SI";
                        entLoyaltyTransaction.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                        entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_SalesInvoice;
                        entLoyaltyTransaction.LocationID = GlobalFunctions.LoginLocationID;
                        entLoyaltyTransaction.LoginUserID = GlobalFunctions.LoginUserID;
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
                    entDiscountVoucherTransaction.FK_TransactionTypeID = (int)ENMVMTTransactionType.Sales;
                    entDiscountVoucherTransaction.VoucherNo = entSalesHDR.VoucherNo;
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.Sales, entSalesHDR.id);
                }
                #endregion
                #region E-Invoice
                bool isB2B = false;
                EInvoiceHDR invHdr = null;
                if (GlobalFunctions.blnEInvoicingPhase2)
                {
                    
                    string sInvType = "388";
                    isB2B = cmbSalesType.Text.Contains("B2B");
                    string sInvSubType = cmbSalesType.Text.Contains("Export") ?
                        "0100100" :
                        isB2B ? "0100000" : "0211010";
                    
                    Party party = db.Parties.FirstOrDefault(x => x.FK_Account == entSalesHDR.FK_CashAccountID);

                    PartyDTL partyDtl = null;
                    if(party != null)
                    {
                        partyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == party.id);
                    }
                    
                    bool NewHdr = true;
                    invHdr = new EInvoiceHDR();
                    if(!NewRecord)
                    {
                        NewHdr = false;
                        invHdr = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == entSalesHDR.VoucherNo);
                        if(invHdr == null)
                        {
                            NewHdr = true;
                            invHdr = new EInvoiceHDR();
                        }
                    }
                    invHdr.VoucherNo = entSalesHDR.VoucherNo;
                    invHdr.InvoiceType = sInvType;
                    invHdr.InvoiceSubType = sInvSubType;
                    invHdr.VoucherDate = dtVoucherDate.Value;
                    invHdr.SellerRegistrationName = GlobalFunctions.sCompanyName.ToXStr();
                    invHdr.SellerVATNo = GlobalFunctions.sCompanyVATNumber;
                    invHdr.SellerBuildingNo = GlobalFunctions.sCompanyAddress2.ToXStr();
                    invHdr.SellerStreetName = GlobalFunctions.sCompanyAddress3.ToXStr();
                    invHdr.SellerCityName = GlobalFunctions.sCompanyCity.ToXStr();
                    invHdr.SellerCitySubDivisionName = GlobalFunctions.sCompanyDistrict.ToXStr();
                    invHdr.SellerCountrySubentity = GlobalFunctions.sCompanyState.ToXStr();
                    invHdr.SellerPlotIdentification = "";
                    invHdr.SellerPostalZone = GlobalFunctions.sCompanyPostalCode;
                    invHdr.BuyerContactName = (party == null ? cmbParty.Text : party.Name).ToXStr();
                    invHdr.BuyerBuildingNo = (partyDtl == null ? "" : partyDtl.Address1).ToXStr();
                    invHdr.BuyerStreetName = (partyDtl == null ? "" : partyDtl.Address2).ToXStr();
                    invHdr.BuyerAddStreetName = "";
                    invHdr.BuyerCityName = (partyDtl == null ? "" : partyDtl.City).ToXStr();
                    invHdr.BuyerDistrictName = (partyDtl == null ? "" : partyDtl.State).ToXStr();
                    invHdr.BuyerCountryName = (partyDtl == null ? "" : partyDtl.Country).ToXStr();
                    invHdr.BuyerCitySubDivisionName = "";
                    invHdr.BuyerPlotIdentification = "";
                    invHdr.BuyerPostalZone = partyDtl == null ? "" : partyDtl.PostalCode;
                    invHdr.BuyerVATNo = partyDtl == null ? "" : partyDtl.Tax2No;
                    invHdr.PaymentMeansCode = "10";
                    invHdr.FromVoucherNo = sResubmitVoucherNo == "" ? null : sResubmitVoucherNo;
                    if(NewHdr)
                        db.EInvoiceHDRs.AddObject(invHdr);

                    if (!NewRecord)
                    {
                        List<EInvoiceDTL> oldDtls = db.EInvoiceDTLs.Where(x => x.VoucherNo == entSalesHDR.VoucherNo).ToList();
                        foreach (var item in oldDtls)
                        {
                            db.EInvoiceDTLs.DeleteObject(item);
                        }
                    }
                    foreach (SalesDTL salesDTL in bindSalesDTL.List)
                    {
                        if (salesDTL.FK_ProductID != null)
                        {
                            EInvoiceDTL invDtl = new EInvoiceDTL
                            {
                                VoucherNo = entSalesHDR.VoucherNo,
                                ProductName = salesDTL.ProductName.ToXStr(),
                                Qty = salesDTL.Qty ?? 0,
                                Rate = salesDTL.Rate ?? 0,
                                Discount = salesDTL.SpcialDiscount ?? 0 + salesDTL.AddnlDiscount ?? 0 + salesDTL.SlabDiscount ?? 0,
                                Vat = salesDTL.VATAmount ?? 0,
                                Net = salesDTL.NetAmount ?? 0
                            };
                            db.EInvoiceDTLs.AddObject(invDtl);
                        }
                    }

                    if(sResubmitVoucherNo != "")
                    {
                        EInvoiceHDR invoiceHDR = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == sResubmitVoucherNo);
                        invoiceHDR.ACstate = "RESUBMITTED";
                        invoiceHDR.ToVoucherNo = entSalesHDR.VoucherNo;
                    }
                }
                #endregion
                db.SaveChanges();
				aniHelper.UpdatePartyBalanceInTransactionHDR(transType, entSalesHDR.id);
                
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
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
                    aniHelper.RevertPreviousQty(ref db, iContextID, entSalesHDR.id, ENMVMTTransactionType.Sales);
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entSalesHDR.id, deletedItem.id, ENMVMTTransactionType.Sales);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Sales, entSalesHDR.id);
                int i = 1;
                foreach (SalesDTL SalesDTL in bindSalesDTL.List)
                {
                    if (SalesDTL.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)SalesDTL;
						aniHelper.CreateNewBarcode(i, ref db, entSalesHDR, inventoryDtl, ENMVMTTransactionType.Sales);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                _strSalesID = entSalesHDR.id.ToString();
                SaveMappingDTL();

                if (GlobalFunctions.blnEInvoicingPhase2)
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

                _serHelper.DeleteAllTemp("sls");
               if (GlobalFunctions.blnMobileIntegration) 
                {
                    GlobalFunctions.AddToFireBase("REPORT");
                    if (GlobalFunctions.blnDeleteOrderFromMobileAfterInvoice)
                    {
                        List<int?> entOrderIDs = entSalesDTLs
                            .Where(x=>x.SalesOrderHDRID!=null)
                            .Select(x => x.SalesOrderHDRID)
                            .Distinct().ToList();
                        if (entOrderIDs != null)
                        {
                            foreach (int iorderID in entOrderIDs)
                            {
                                GlobalFunctions.AddToFireBase("DELORDER", iorderID.ToString());
                            }
                        }
                    }
                }
               if (GlobalFunctions.blnDataSync) { GlobalFunctions.AddToDataSync(entSalesHDR.id, "SI"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("SALES"); }
                if (GlobalFunctions.blnIntegratePRSCartMobileApp) { GlobalFunctions.AddToPRSCart("BILL", entSalesHDR.id.ToString()); }
               if (GlobalFunctions.blnEnableEwayBilling)
               {
                    if (entSalesHDR.GrandTotal > 50000 && entSalesHDR.FK_SalesType != (int)ENMVMTSalesType.None && entSalesHDR.FK_SalesType != (int)ENMVMTSalesType.NonTax)
                    {
                        if (MessageBox.Show("Do you want to generate eway bill ?", "Eway Bill", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            
                            if (GlobalFunctions.sCompanyGSTNumber.Trim() == "") { MessageBox.Show("GST Number must be set in company settings for generating Eway Bill");return true; }
                            if (GlobalFunctions.sCompanyPostalCode.Trim() == "") { MessageBox.Show("Postal Code must be set in company settings for generating Eway Bill"); return true; }
                            if (GlobalFunctions.sCompanyAddress.Trim() == "") { MessageBox.Show("Address must be set in company settings for generating Eway Bill"); return true; }
                            if (entSalesHDR.Mode==null || entSalesHDR.Mode.Trim() == "") 
                            { 
                                atMessageBox.Show("Mode must be entered for generating Eway Bill");
                                btnAdditional_Click(null, null);
                                return true; 
                            }
                            if (entSalesHDR.RRMRNO==null || entSalesHDR.RRMRNO.Trim() == "")
                            {
                                atMessageBox.Show("RR/MR/ Document Number must be entered for generating Eway Bill");
                                btnAdditional_Click(null, null);
                                return true; 
                            }
                            if (entSalesHDR.Cases == null || entSalesHDR.Cases.Trim() == "")
                            {
                                atMessageBox.Show("Vehicle Number must be entered for generating Eway Bill");
                                btnAdditional_Click(null, null);
                                return true;
                            }
                            if (entSalesHDR.Note2 == null || entSalesHDR.Note2.Trim() == "")
                            {
                                atMessageBox.Show("Distance of shipping must be entered for generating Eway Bill");
                                btnAdditional_Click(null, null);
                                return true;
                            }

                            Process process = new Process();
                                process.StartInfo.FileName = "EwayBill.exe";
                                string sArguments = @GlobalFunctions.ServerName + " \"" + GlobalFunctions.DatabaseName + "\" " + GlobalFunctions.DbUserName + " " + GlobalFunctions.DbPassword + " " + NumberFormat + " " + entSalesHDR.id.ToString();
                                process.StartInfo.Arguments = sArguments;
                                process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                                process.Start();
                         }
                    }

               }
                if (FromOtherForm)
                {
                    SelectedVoucherID = entSalesHDR.id;
                    SelectedVoucherNo = entSalesHDR.VoucherNo;
                    SelectedVoucherGrandTotal = entSalesHDR.GrandTotal.Value;
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                if (isDialogMode)
                {
                    SelectedVoucherID = entSalesHDR.id;
                    FromOtherForm = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                
                if (SMSHelper.SMSblnSendSMSToParty)
                {
                    if (NewRecord)
                    {
                        SendSMSParty();
                    }
                    else
                    {
                        if (MessageBox.Show("Do you want to send sms to party ?", "Send SMS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            SendSMSParty();
                        }
                    }
                }
                if(SMSHelper.SMSblnSendSMSToAgent)
                {
                    if (NewRecord)
                    {
                        SendSMSAgent();
                    }
                    else
                    {
                        if (MessageBox.Show("Do you want to send sms to agent ?", "Send SMS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            SendSMSAgent();
                        }
                    }
                }
                return true;
            }
			catch(UpdateException updEx)
            {				
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_SalesVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbSalesType.SelectedValue.ToInt32();
                            SalesHDR _sales = db.SalesHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_sales != null)
                            {
                                atMessageBox.Show(MessageKeys.MsgVoucherNumberAlreadyExistsInAnotherType);
                                return false;
                            }
                        }
                        return PurchaseInvoiceView_atSaveClick(source, e);
					}
                    else if (updEx.InnerException.Message.Contains("UC_TB_ANI_BundlingHDR_VoucherNo"))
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

        private void DeleteExpressionValues(SalesDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_SalesDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }


        private void SaveMappingDTL()
        {
            db = atContext.CreateContext();
            #region Adding or Updating Sales Order Mapping
            entOrderSalesMappingsOld = db.OrderSalesMappings
             .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id).ToList();
            // Deleting Old Mappings
            foreach (OrderSalesMapping mapp in entOrderSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Insert New Mappings
            foreach (SalesDTL salesDTL in bindSalesDTL.List)
            {
                if (salesDTL.FK_ProductID != null && salesDTL.SalesOrderDTLID != null)
                {
                    OrderSalesMapping NewMapp = new OrderSalesMapping();
                    NewMapp.FK_SalesOrderHDRID = salesDTL.SalesOrderHDRID;
                    NewMapp.FK_SalesOrderDTLID = salesDTL.SalesOrderDTLID;
                    NewMapp.FK_SalesInvoiceHDRID = entSalesHDR.id;
                    NewMapp.FK_SalesInvoiceDTLID = salesDTL.id;
                    NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                    NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                    db.OrderSalesMappings.AddObject(NewMapp);
                }
            }
            #endregion
            #region Adding or Updating Sales Estimation Mapping
            entEstimationSalesMappingsOld = db.EstimationSalesMappings
             .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id).ToList();
            // Deleting Old Mappings
            foreach (EstimationSalesMapping mapp in entEstimationSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Insert New Mappings
            foreach (SalesDTL salesDTL in bindSalesDTL.List)
            {
                if (salesDTL.FK_ProductID != null && salesDTL.SalesEstimationDTLID != null)
                {
                    EstimationSalesMapping NewMapp = new EstimationSalesMapping();
                    NewMapp.FK_SalesEstimationHDRID = salesDTL.SalesEstimationHDRID;
                    NewMapp.FK_SalesEstimationDTLID = salesDTL.SalesEstimationDTLID;
                    NewMapp.FK_SalesInvoiceHDRID = entSalesHDR.id;
                    NewMapp.FK_SalesInvoiceDTLID = salesDTL.id;
                    NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                    NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                    db.EstimationSalesMappings.AddObject(NewMapp);
                }
            }
            #endregion
            #region Adding or Updating Delivery Note Mapping
            entDeliveryNoteSalesMappingOld = db.DeliveryNoteSalesMappings
             .Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
            // Deleting Old Mappings
            foreach (DeliveryNoteSalesMapping mapp in entDeliveryNoteSalesMappingOld)
            {
                db.DeleteObject(mapp);
            }
            // Insert New Mappings
            foreach (SalesDTL salesDTL in bindSalesDTL.List)
            {
                if (salesDTL.FK_ProductID != null && salesDTL.DeliveryNoteDTLID != null)
                {
                    DeliveryNoteSalesMapping NewMapp = new DeliveryNoteSalesMapping();
                    NewMapp.FK_DeliveryNoteHDRID = salesDTL.DeliveryNoteHDRID;
                    NewMapp.FK_DeliveryNoteDTLID = salesDTL.DeliveryNoteDTLID;
                    NewMapp.FK_SalesHDRID = entSalesHDR.id;
                    NewMapp.FK_SalesDTLID = salesDTL.id;
                    NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                    NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                    db.DeliveryNoteSalesMappings.AddObject(NewMapp);
                }
            }
            #endregion
            #region Adding or Updating Purchase Mapping
            entPurchaseSalesProjectMappingOld = db.PurchaseSalesProjectMappings
             .Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
            // Deleting Old Mappings
            foreach (PurchaseSalesProjectMapping mapp in entPurchaseSalesProjectMappingOld)
            {
                db.DeleteObject(mapp);
            }
            // Insert New Mappings
            foreach (SalesDTL salesDTL in bindSalesDTL.List)
            {
                if (salesDTL.FK_ProductID != null && salesDTL.PurchaseDTLID != null)
                {
                    PurchaseSalesProjectMapping NewMapp = new PurchaseSalesProjectMapping();
                    NewMapp.FK_PurchaseHDRID = salesDTL.PurchaseHDRID;
                    NewMapp.FK_PurchaseDTLID = salesDTL.PurchaseDTLID;
                    NewMapp.FK_MVAnalysisValue = salesDTL.ProjectID;
                    NewMapp.FK_SalesHDRID = entSalesHDR.id;
                    NewMapp.FK_SalesDTLID = salesDTL.id;
                    NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                    NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                    
                    db.PurchaseSalesProjectMappings.AddObject(NewMapp);
                }
            }
            #endregion
            db.SaveChanges(); // Saving Mapping DTLs
        }

        private void PurchaseInvoiceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType =(int)ENMVMTTransactionType.Sales;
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
                SalesSearch entSalesSearch = new SalesSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entSalesSearch).Id);
                               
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
                if (GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && cmbSalesMan.SelectedValue != null
               && cmbSalesMan.SelectedValue.ToInt32() != GlobalFunctions.iLoginSalesManID)
                {
                    atMessageBox.Show("You don't have the previlege for deleting other sales man's voucher!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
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
		private bool SalesInvoiceView_atAfterSave(object source)
		{
			if(GlobalFunctions.blnPrintWhileSavingSales)
			{
				PrintClick();
                //if(GlobalFunctions.blnAgentJobInSalesInvoice && entSalesDTLs.Any(x=> x.FK_AgentID != null))
                //{
                //    SalesAgentJobView view = new SalesAgentJobView(entSalesHDR, cmbSalesType.SelectedValue.ToInt32(), entSalesDTLs, entAgents);
                //    view.Print();
                //}
			}
            if (GlobalFunctions.blnSendEmailWhileSavingSales)
            {
                SendEmail();
            }
          
            initEntities();

            if (GlobalFunctions.blnShowDNAfterSalesInvoice)
            {
                frmDN = new DeliveryNoteView();
                frmDN.SalesID= _strSalesID;                
                frmDN.Show();
            }
            return default(bool);
		}
		private void SalesInvoiceView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
            
            ApplyLoginUserSettings();
           



        }

		private void SalesInvoiceView_Shown(object sender, EventArgs e)
		{
            if(SelectedVoucherID != 0)
            {
                ReLoadData(SelectedVoucherID);
                onPopulate();
                AfterOnPopulate();
            }
            else if ((_iSalesInvoiceID ?? 0) > 0)
            {
                ReLoadData(_iSalesInvoiceID ?? 0);
                cmbParty.SelectedValue = _iPartyAccID;
                cmbAgent.SelectedValue = _iAgentID;
                List<SalesEstimationDTL> salesEstimationDTLs = db.SalesEstimationDTLs
                    .Where(x => x.FK_SalesEstimationHDRID == (_iEstimationHDRId ?? 0))
                    .OrderBy(x=> x.SlNo)
                    .ToList();
                foreach (SalesDTL item in entSalesDTLs)
                {
                    item.SalesEstimationHDRID = _iEstimationHDRId;
                    item.SalesEstimationDTLID = item.id;
                }
                onPopulate();
                AfterOnPopulate();
            }
			SetFocus();
            ReadMissingData();
            //stopwatch.Stop();
            //MessageBox.Show(stopwatch.Elapsed.TotalSeconds.ToString("0.00") + " Secs");
		}
		private void SalesInvoiceView_FormClosing(object sender, FormClosingEventArgs e)
		{
			if(GlobalFunctions.blnEnableLoyaltyCard)
			{
				atACC.Common.atLocalSettings.Default.blnVisibleLoyaltyDetails = pnlLoyaltyDetails.Visible;
				if(pnlLoyaltyDetails.Location.X > 0 && pnlLoyaltyDetails.Location.Y > 0)
				{
					atACC.Common.atLocalSettings.Default.LoyaltyPanelLocation = pnlLoyaltyDetails.Location;
				}
			}
			_serHelper.DeleteAllTemp("sls");
		}
		private bool SalesInvoiceView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entSalesHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.Sales, dtVoucherDate.Value, entSalesHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
			if(GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && cmbSalesMan.SelectedValue != null
				&& cmbSalesMan.SelectedValue.ToInt32() != GlobalFunctions.iLoginSalesManID)
			{
				atMessageBox.Show(MessageKeys.MsgYouDoNotHaveThePrivilegeForEditingOtherSalesmansVoucher);
				return false;
			}
            blnBlockGrid = false;
            blnBlockExceptRate = false;
            if (entDeliveryNoteSalesMappingOld != null && entDeliveryNoteSalesMappingOld.Count > 0)
            {
                blnBlockExceptRate = true;
            }
            if (entEstimationSalesMappingsOld != null && entEstimationSalesMappingsOld.Count > 0)
            {
                blnBlockExceptRate = true;
            }
            if (entOrderSalesMappingsOld != null && entOrderSalesMappingsOld.Count > 0)
            {
                blnBlockExceptRate = true;
            }

            if (IsProductionReferenceExist())
            {
                if(atMessageBox.Show("Production reference exist, Do you want to continue", MessageBoxButtons.YesNo)== DialogResult.No)
                    return false;
            }
            ctrlDiscountVoucher.Enabled = true;
            return true;
		}

        private void SalesInvoiceView_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = IsKeyDownHandled;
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
            if (e.KeyCode == Keys.Return)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() != "")
                    {
                        if (textbox.Text.Trim() != "" && textbox.Text.Trim() != dgDetails.CurrentCell.Tag.ToString2())
                        {
                            if (FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodeSales)
                            {
                                if (!blnOnMerging)
                                {
                                    dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                                }

                                e.Handled = true;
                                blnOnMerging = false;
                                return;
                            }
                            else
                            {
                                //  textbox.Text = "";
                            }
                        }
                    }
                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
                }
                else if(dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim()=="")
                    {
                        e.Handled = true;
                    }
                    else
                    {
                        if (col_Batch.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Batch.Index];
                        }
                        else if(col_Unit.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Unit.Index];
                        }
                        else if(col_MultiRate.Visible)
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
            else if (e.KeyCode == Keys.Add)
            {
                AddQty(1);
            }
            else if (e.KeyCode == Keys.Subtract)
            {
                AddQty(-1);
            }

        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {
            
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                ShowProfitPercAndMarkup(null);
            }
           
        }     
        
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name
                || dgDetails.CurrentCell.OwningColumn.Name == colDisc2.Name
                || dgDetails.CurrentCell.OwningColumn.Name == colDisc2Percentage.Name
                || dgDetails.CurrentCell.OwningColumn.Name == col_AddnlAmount.Name || dgDetails.CurrentCell.OwningColumn.Name == col_InclAddnlAmount.Name
                || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name
                )
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
                if (!e.Handled && dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
                {
                    SalesDTL purDTL = getCurrent();
                    if (purDTL != null)
                    {
                        if (db.ProductUnits.Any(x => x.id == purDTL.FK_UnitID && x.Name == GlobalFunctions.strMultiUnitName))
                            GlobalFunctions.AllowMultiQty(sender, e);
                    }
                }
                if (e.KeyChar == '+' || e.KeyChar == '-')
                    e.Handled = true;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.NotifyCurrentCellDirty(true);
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
            {
                if (e.KeyChar.IsNotValidSearchChar()) { return; }
                if (e.Handled) { return; }

                e.Handled = true;
                dgDetails.NotifyCurrentCellDirty(true);

                int _SelectedProduct;
                int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null, iDepoID, iBillMultirate, iIsRawMaterial : 0);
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

                    int SelectedProductRateID;

                    SelectedProductRateID = frm.SelectedProductRateID;
                    if (SelectedProductRateID != 0)
                    {
                        FillBarcodeDetails(SelectedProductRateID.ToString());
                        if (!blnOnMerging)
                        {
                            int index = dgDetails.SelectedCells[0].OwningRow.Index;
                            dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                        }
                        blnOnMerging = false;
                    }
                    else
                    {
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
                            if (GlobalFunctions.blnDepoinSalesGrid && frm.SelectedDepotID != 0) // MultiRate Popup
                            {
                                (_invDtl as SalesDTL).FK_DepoBranchID = frm.SelectedDepotID;
                            }
                            else
                            {
                                (_invDtl as SalesDTL).FK_DepoBranchID = null;
                            }
                            SelectProductDetails();
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_ProductName.Name];

                            if(blnExpression && _invDtl.FK_UnitID != null)
                            {
                                SalesDTL dTL = _invDtl as SalesDTL;
                                if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                                dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                                ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                            }

                            ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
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
                }
                else
                {
                    textbox.Text = "";
                }
            }
        }
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
            {
                if (e.KeyCode == Keys.F5)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnSalesInvoice))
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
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
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnSalesInvoice))
                        {
                            ShowNewBatch(cb.Text);
                        }
                    }
                }

            }

        }
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {
                
                SalesDTL pdtl = getCurrent();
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
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                SalesDTL pdtl = getCurrent();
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
                    if(GlobalFunctions.iMVRateSelection==(int)ENMVRateSelection.Product_Batch_MultiRate_UserType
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                SalesDTL dtl = getCurrent();
                if (dtl != null)
                {
                    decimal? dcMultiQty = dtl.MultiQty;
                    dtl.Qty = aniHelper.CalcMultiQty(db, dtl.FK_ProductID, dtl.FK_UnitID, ref dcMultiQty);
                    dtl.MultiQty = dcMultiQty;
                }
            }
            
            if (col_OtherUnit.Visible && 
                (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_FreeQty.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_Unit.Name
                ))
            {
                SalesDTL salesDTL = getCurrent();
                if(salesDTL != null)
                {
                    salesDTL.OtherUnit = aniHelper.GetQtyinOtherUnit(salesDTL.FK_ProductID, salesDTL.Qty, salesDTL.FreeQty, salesDTL.FK_UnitID);
                }
            }
            CalcRowAmount();
            CalcNetTotal();
            MakeTempData();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
         
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name==col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                ShowHistory(e);
                ShowPurchaseHistory(e);
                depotWiseStockControl.ShowDepoWiseStock(getCurrent(), sQtyFormat, sqlHelper);
                //if (GlobalFunctions.blnProjectAsJobCard) dgDetails.MoveForward(); commened to allow multiple qty
            }
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name || dgDetails.CurrentCell.OwningColumn.Name==col_ProductName.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                ShowProfitPercAndMarkup(e);
            }
        }
        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                pnlSalesHistory.Visible = false;
                pnlPurchaseHistory.Visible = false;
                depotWiseStockControl.Visible = false;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                pnlProfit.Visible = false;
            }
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            string sCurrentColName = dgDetails.CurrentCell.OwningColumn.Name;
            
            if (sCurrentColName==colDisc2.Name || sCurrentColName==colDisc2Percentage.Name ||  sCurrentColName == col_SpcialDiscount.Name || sCurrentColName == col_SpcialDiscountPerc.Name || sCurrentColName == col_Rate.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    e.Cancel = true;
                }

            }
            if (sCurrentColName == col_Qty.Name)
            {
                
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    // e.Cancel = true; Allow Negative Qty For Return
                }
            }
            if (sCurrentColName == col_Qty.Name || sCurrentColName == col_Rate.Name || sCurrentColName == col_InclusiveRate.Name)
            {

                if (e.FormattedValue.ToString().ToDecimal() > GlobalFunctions.dcQtyRateLimit)
                {
                    Console.Beep(600, 1000);
                    atMessageBox.Show("Limit exceed for the column " + dgDetails.CurrentCell.OwningColumn.HeaderText);
                     e.Cancel = true; 
                }
            }
            if (GlobalFunctions.strNegetiveStockRowWise !="0" && 
                (sCurrentColName == col_Qty.Name || sCurrentColName == col_FreeQty.Name))
            {
                try
                {
                    SalesDTL dtl = getCurrent();
                    if (dtl != null && dtl.DeliveryNoteDTLID == null) // not called from dn
                    {
                        decimal? dcmOldQty = 0;
                        if (!NewRecord)
                        {
                            using (atACCContextEntities db2 = atContext.CreateContext())
                            {
                                var OldDTL = db2.SalesDTLs.Where(x => x.id == dtl.id).SingleOrDefault();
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
                        aniHelper.ValidateNegetiveStock(dtl, NewRecord, dtl.FK_DepoBranchID ?? cmbDepo.SelectedValue.ToInt32(), dcmOldQty, true);
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message != "")
                    {
                        dgDetails.CurrentRow.ErrorText = ex.Message;
                        e.Cancel = true;
                    }
                }
            }

            if (GlobalFunctions.strDuplicateProduct != "0" && !e.Cancel &&
                (sCurrentColName == col_Qty.Name || sCurrentColName == col_FreeQty.Name))
            {
                e.Cancel = CheckDuplicate();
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
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.EditBarchOnSalesInvoice))
                        {
                            int batchid = dgDetails.CurrentCell.Value.ToString().ToInt32();
                            EditBatch(batchid);
                            e.Handled = true;
                        }
                    }
                }
                
            }
            else if (e.KeyCode == Keys.F2 && dgDetails.CurrentCell.OwningColumn.Name == col_Expression.Name)
            {
                e.Handled = true;
                SalesDTL dTL = getCurrent();
                if (dTL.FK_UnitID != null)
                {
                    if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                    dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                    ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                    CalcRowAmount();
                    CalcNetTotal();
                }
            }
            else if (e.KeyCode == Keys.F1)
            {
                e.Handled = true;
                SalesDTL dTL = getCurrent();
                AdditionalUsertTypesView view = new AdditionalUsertTypesView(dTL);
                view.ShowDialog();
            }
            else if(e.Shift && e.KeyCode == Keys.Enter)
            {
                if(dgDetails.CurrentRow != null)
                {
                    entSalesDTLs.Insert(dgDetails.CurrentRow.Index, new SalesDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
            else if(e.KeyCode == Keys.Add)
            {
                AddQty(1);
            }
            else if (e.KeyCode == Keys.Subtract)
            {
                AddQty(-1);
            }
        }

        private void AddQty(int v)
        {
            SalesDTL salesDTL = getCurrent();
            salesDTL.Qty += v;
            CalcRowAmount();
            CalcNetTotal();
        }

        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            // Commented By Lenin no all combo column populating after binding
            // e.rowindex not correct after binding
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            //SalesDTL pdtl = (SalesDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
		private void dtVoucherDate_Validating(object sender, CancelEventArgs e)
		{
			CalcRowAmount();
		}
		private void btnLoyaltyHistory_Click(object sender, EventArgs e)
		{
			if(entLoyaltyTransaction == null) { atMessageBox.Show("Select Customer!"); txtMobile.Focus(); return; }
			if(entLoyaltyTransaction.FK_LoyaltyCustomerID == null) { atMessageBox.Show("Select Customer!"); txtMobile.Focus(); return; }
			LoyaltyPointHistoryView frm = new LoyaltyPointHistoryView(entLoyaltyTransaction.FK_LoyaltyCustomerID.toInt32(), dtVoucherDate.Value);
			if(frm.ShowDialog() == DialogResult.OK)
			{

			}

		}
		private void btnPayments_Click(object sender, EventArgs e)
		{
			int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
			blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
			SalesPaymentView payment = new SalesPaymentView(entSalesPayments, lblGrandTotal.Value, NumberFormat, blnPartyUnderCashInHand);
			if(payment.ShowDialog() == DialogResult.OK)
			{
				CalcPaymentTotal();
			}
		}
		private void btnQuickPay_Click(object sender, EventArgs e)
		{
			if(iDefaultBankAccountID == 0)
			{
				atMessageBox.Show(MessageKeys.MsgDefaultBankAccountNotSet);
				return;
			}
            if (iDefaultOnlineBankAccountID == 0)
            {
                atMessageBox.Show(MessageKeys.MsgDefaultBankAccountNotSet);
                return;
            }
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
			blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
			QuickPayView payment = new QuickPayView(entSalesPayments, (lblGrandTotal.Value - txtAdnlRoundoff.Value), NumberFormat, blnPartyUnderCashInHand, txtAdnlRoundoff.Value, entSalesHDR.CashReceivedAmount.ToDecimal(), entSalesHDR.CashPaid.ToDecimal(),iDefaultCash,iDefaultBankAccountID, iDefaultOnlineBankAccountID);
			if(payment.ShowDialog() == DialogResult.OK)
			{
				entSalesPayments = payment.entSalesPaymentResult;
				txtAdnlRoundoff.Value = payment.CurrentRoundoff;
				entSalesHDR.CashReceivedAmount = payment.CurrentCashReceived;
				entSalesHDR.CashPaid = payment.dcmActualTendered;
				CalcGrandTotal();
				if(GlobalFunctions.blnSaveDirectlyFromQuickPayment)
				{
					SaveClick();
				}
			}
		}
		private void txtAddDiscPerc_Validating(object sender, CancelEventArgs e)
		{
			if(GlobalFunctions.dcmUserDiscountPercentage != 0)
			{
				if(txtAddDiscPerc.Value > GlobalFunctions.dcmUserDiscountPercentage)
				{
					errProvider.SetError(txtAddDiscPerc, MessageKeys.MsgDiscountPercMustBeLessThan + GlobalFunctions.dcmUserDiscountPercentage + " for this user");
					txtAddDiscPerc.Value = 0;
					txtAddDiscAmount.Value = 0;
					SplitAdditionalDiscount(false);
					e.Cancel = true;
				}
			}
		}
		private void btnNewCustomer_Click(object sender, EventArgs e)
		{
			LoyaltyCustomerView frmCust = new LoyaltyCustomerView(txtMobile.Text, true, cmbParty.SelectedValue.ToInt32());
			if(frmCust.ShowDialog() == DialogResult.OK)
			{

			}
		}
		private void txtMobile_KeyUp(object sender, KeyEventArgs e)
		{
			if(e.KeyCode == Keys.Home) { return; }
			if(e.KeyCode == Keys.End) { return; }
			if(e.KeyCode == Keys.Back) { return; }
			if(e.KeyCode == Keys.Return) { return; }
			if(e.KeyCode == Keys.Escape) { return; }
			if(e.KeyCode == Keys.F9) { return; }
			if(e.KeyCode == Keys.F8) { return; }
			if(chCurrentMobileNoKey == "") { return; }
			e.Handled = true;
			LoyaltyCustomerSearchView frm = new LoyaltyCustomerSearchView(chCurrentMobileNoKey, true, cmbParty.SelectedValue.ToInt32());
			frm.StartPosition = FormStartPosition.Manual;
			frm.Top = txtMobile.Top;
			frm.Left = txtMobile.Left;
			if(frm.ShowDialog() == DialogResult.OK)
			{
                this.Cursor = Cursors.WaitCursor;
				txtMobile.Text = frm.SelectedMobileNo;
				txtPartyName.Text = frm.SelectedCustomerName;
				if(entLoyaltyTransaction == null)
				{
					entLoyaltyTransaction = new LoyaltyTransaction();
				}
				if(frm.SelectedCardID != 0)
				{
					entLoyaltyTransaction.FK_LoyaltyCardID = frm.SelectedCardID;
				}
				entLoyaltyTransaction.FK_LoyaltyCustomerID = frm.SelectedCustomerID;
				lblPreviousBillPoints.Value = getAvailablePoints();
				    CalcRowAmount();
				                        txtRedeemPoints.Value = 0;
				        lblLoyaltyDiscount.Value = 0;
				lblLoyaltyDiscountPercentage.Value = 0;
				CalcGrandTotal();
                if (GlobalFunctions.blnMultirateInLoyaltyCustomer)
                {
                    LoyaltyCustomer _cust = db.LoyaltyCustomers.Where(x => x.MobileNo == frm.SelectedMobileNo).FirstOrDefault();
                    if (_cust != null && _cust.FK_MultiRateID != null)
                    {
                        iBillMultirate = _cust.FK_MultiRateID.ToInt32();
                        fillMultiRate();
                    }
                }

                this.Cursor = Cursors.Arrow;
            }
			chCurrentMobileNoKey = "";
		}
		private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
		{
			chCurrentMobileNoKey = e.KeyChar.ToString();
		}
		private void txtRedeemPoints_Validating(object sender, CancelEventArgs e)
		{
			getPointDiscount();
			CalcGrandTotal();
		}
		private void pnlLoyaltyDetails_MouseDown(object sender, MouseEventArgs e)
		{
			if(e.Button == MouseButtons.Left)
			{
				LoyaltyPanelMouseDownLocation = e.Location;
			}
		}
		private void pnlLoyaltyDetails_MouseMove(object sender, MouseEventArgs e)
		{
			if(e.Button == MouseButtons.Left)
			{
				pnlLoyaltyDetails.Left += e.X - LoyaltyPanelMouseDownLocation.X;
				pnlLoyaltyDetails.Top += e.Y - LoyaltyPanelMouseDownLocation.Y;
			}

		}
		private void btnLoyaltyClose_Click(object sender, EventArgs e)
		{
			pnlLoyaltyDetails.Visible = false;
		}
		private void btnShowLoyaltyDetails_Click(object sender, EventArgs e)
		{
			pnlLoyaltyDetails.Visible = !pnlLoyaltyDetails.Visible;
		}
        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.SelectedValue == null) { return; }
                if (onLoad || onClearControls) return;
                int iCurrencyID = cmbCurrency.SelectedValue.ToString2().ToInt32();

                CurrencyClass entCurrency = entCurrencys.Where(x => x.id == iCurrencyID).Single();
                int _sourcecurrencyId = GlobalFunctions.CompanyCurrencyID;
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
            string sDeliveryNotes = getDeliveryNotes();
            frmSalesAdditional frm = new frmSalesAdditional(entSalesHDR,entStateCodes, sDeliveryNotes, entDoctors);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            SalesAdjustmentView frm = new SalesAdjustmentView(entSalesAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
				CalcGrandTotal();
                MakeTempData();
            }
        }
        private void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (onLoad || onClearControls) return;
            if (NewRecord) 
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
            foreach (SalesDTL dtl in entSalesDTLs)
            {
                if(dtl.FK_ProductID!=null)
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
                List<MasterValue> analysisValues = entAnalysisValues.Where(x => !NewRecord || !entOldProjects.Contains(x.id)).ToList();
                frmSalesAnalysis frm = new frmSalesAnalysis(entSalesAnalysisDTLs, entAnalysisTypes, analysisValues, NumberFormat, lblGrandTotal.Value);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MakeTempData();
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
        private void PurchaseInvoiceView_KeyDown(object sender, KeyEventArgs e)
        {
            IsKeyDownHandled = false;
            if(e.Control && e.Alt)
            {
                if(e.KeyCode==Keys.C)
                {
                    CopyInvoiceData();
                }
                else if(e.KeyCode==Keys.V)
                {
                    PasteInvoiceData();
                }
                else if (e.KeyCode == Keys.D)
                {
                    ShowDiscountVoucher();
                    e.Handled = true;
                    IsKeyDownHandled = true;
                }
            }
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.F6:
                        if (cmbSalesType.SelectedValue == null)
                        {
                            errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                            return;
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.SetPrintFormat("Sales Invoice", cmbSalesType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.P:
						if(e.Alt)
						{
                            if (!GlobalFunctions.blnUsrHidePurchaseRateWhileSelling)
                            {
                                lblProfit.Visible = !lblProfit.Visible;
                                if (lblProfit.Visible)
                                {
                                    lblStatus.Visible = false;
                                    lblPartialOrFullPaid.Visible = false;
                                    col_Profit.Visible = false;
                                }
                                else if (!entSalesHDR.Sanctioned.toBool() || entSalesHDR.Cancelled.toBool())
                                {
                                    lblStatus.Visible = true;
                                    col_Profit.Visible = true;

                                }
                                CalcProfit();
                            }
						}
						else
						{
							btnPayments_Click(sender, e);
						}
                        e.Handled = true;
                        break;
                    case Keys.F5:                        
						GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory, !GlobalFunctions.blnSalesHistory);
                        atNotify.Visible = true;
                        atNotify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        atNotify.BalloonTipText = "Sales History " + (GlobalFunctions.blnSalesHistory ? "Enabled" : "Disabled");
                        atNotify.Icon = SystemIcons.Application;
                        atNotify.ShowBalloonTip(500);
                        
                        break;
                    case Keys.A:
                          btnNewAgent_Click(sender, e);
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        break;
                    case Keys.B:
                        if (GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                            pnlBillDetails.Visible = !pnlBillDetails.Visible;
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        break;
                    case Keys.F2:
                        if(btnNewParty.Visible)
                          btnNewParty_Click(sender, e);
                    break;
                    case Keys.F3:
                    SelectSlabView slabView = new SelectSlabView();
                    if (slabView.ShowDialog() == DialogResult.OK)
                    {
                        int iSlabTypeID = slabView.SelectedSlabTypeID;
                        int? iSlabID = slabView.SelectedSlabID;
                        if (atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            foreach (IInventoryDTL invDtl in entSalesDTLs)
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
                    case Keys.L:
                    if (GlobalFunctions.blnEnableLoyaltyCard && pnlLoyaltyDetails.Visible && txtRedeemPoints.Enabled)
                    {
                        txtRedeemPoints.Focus();
                    }
                    break;
                    case Keys.M:
                        if (txtMobile.Enabled && txtMobile.Visible) { txtMobile.Focus(); }
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        break;
                    case Keys.F10:
                            ANICommon.ShowSerialNumbers(getCurrent(), entSalesHDR.id, ENMVMTTransactionType.Sales);
                            CalcRowAmount();
                            CalcNetTotal();
                        break;
                    case Keys.F9:
                        if(dgDetails.CurrentRow != null && dgDetails.CurrentRow.DataBoundItem != null && cmbParty.SelectedValue!=null)
                        {
                            int iPartyID = cmbParty.SelectedValue.ToString().ToInt32();
                            string PartysName = "";
                            if (aniHelper.isUnderCashInHand(cmbParty.SelectedValue.ToString2().ToInt32()))
                            {
                                PartysName = txtPartyName.Text;
                            }
                            SalesDTL _salesdtl = (SalesDTL)dgDetails.CurrentRow.DataBoundItem;
                            if (_salesdtl != null)
                            {
                                ANICommon.ShowPurchaseSalesHistory(_salesdtl.FK_ProductID.ToInt32(), iPartyID, PartysName);
                            }
                            e.Handled = true;
                         }
                        break;
                    case Keys.F:
                        //FindSalesItem();
                        //e.Handled = true;
                        //e.SuppressKeyPress = true;
                        break;
                }
                return;
            }
            else if (e.Shift)
            {
                if (e.KeyCode == Keys.A)
                {
                    if (cmbAgent.Text != string.Empty && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                    {
                        AgentCommissionView frm = new AgentCommissionView(cmbAgent.SelectedValue.ToInt32(), (lblGrandTotal.Value * txtExRate.Value2), NumberFormat, AgentCommissionValue,AgentPay);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            AgentCommissionValuefromView = frm.CommissionValue;
                            AgentPay = frm.AgentPayment;
                        }
                        else
                        {
                            AgentCommissionValuefromView = 0;
                            AgentPay = 0;
                        }
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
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
                case Keys.F4:
                    btnQuickPay_Click(sender, e);
                    e.Handled = true;
                    break;
                case Keys.F7:
                    if(btnNewSalesMan.Visible)
                    btnNewSalesMan_Click(sender, e);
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
        private void txtPaid_Leave(object sender, EventArgs e)
        {

        }
        private void btnNewSalesMan_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
            frm.CurrentEmployeeType = (int)ENMVEmployeeType.SalesMan;
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            frm.Text = MessageKeys.MsgSalesman;
            //frm.lblHeading.Text = MessageKeys.MsgSalesman;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentEmployee != null)
                {
                    entSalesMans.Add(frm.CurrentEmployee);
                    objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
                    cmbSalesMan.SelectedValue = frm.CurrentEmployee.id;
                }
            }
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
        
        private void cmbParty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (onLoad || onClearControls) return;
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            if (entSalesPayments.Where(x => x.isCash == true).Any() && blnPartyUnderCashInHand == true && EditButton.Enabled == false)
            {
                atMessageBox.Show(MessageKeys.MsgPleaseClearTheCashSettlementMadeInTheInvoice);
                cmbParty.SelectedValue = entSalesHDR.FK_CashAccountID;
                return;
            }
            ShowPartyDetails();
            FillPartyorSupplierDetails(blnPartyUnderCashInHand);
            CalcPreviousBalance();
            if (NewRecord && GlobalFunctions.blnGST)
            {
                int _AccountID = cmbParty.SelectedValue.ToInt32();

                int? _StateCode = aniHelper.getStateCodeOfAccount(cmbParty.SelectedValue.ToInt32());
                if (_StateCode != null)
                {
                    entSalesHDR.FK_StateCode = _StateCode.Value;
                }

                int? iGstType = aniHelper.getGSTTypeOfAccount(cmbParty.SelectedValue.ToInt32(), entSalesType);
                if (iGstType != null)
                {
                    cmbSalesType.SelectedValue = iGstType.Value;
                    cmbSalesType.Enabled = false;
                }
                else
                {
                    cmbSalesType.Enabled = true;
                }
            }
        }
        private void cmbParty_Leave(object sender, EventArgs e)
        {
            usrPartyDetails.Visible = false;
        }
        private void btnNewParty_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.PartyView frm = new ADM.Masters.PartyView(true);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentParty != null)
                {
                    AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == frm.CurrentParty.FK_Account).SingleOrDefault();
                    if (accountLedger != null)
                    {
                        entCashorParty.Add(accountLedger);
                    }
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                    cmbParty.SelectedValue = frm.CurrentParty.FK_Account;
                    usrPartyDetails.Visible = false;
                    cmbDepo.Focus();
                }
            }
        }
        private void btnAgainstSO_Click(object sender, EventArgs e)
        {
            if (btnAgainstSO.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }

                OrderSalesMappingView frm = new OrderSalesMappingView(entSalesHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldOrdMappHDR, dtOldOrdMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromSO(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldOrdMappHDR = frm.dtMappHDR;
                    dtOldOrdMappDTL = frm.dtMappDTL;
                }
            }
        }
        private void btnAgainstSE_Click(object sender, EventArgs e)
        {
            if (btnAgainstSE.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }

                EstimationSalesMappingView frm = new EstimationSalesMappingView(entSalesHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldEstMappHDR, dtOldEstMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromSE(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldEstMappHDR = frm.dtMappHDR;
                    dtOldEstMappDTL = frm.dtMappDTL;
                }
            }
        }
        private void btnDN_Click(object sender, EventArgs e)
        {
            if (btnDN.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }
                DRSalesMappingView frm = new DRSalesMappingView(entSalesHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldDNMappHDR, dtOldDNMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromDR(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldDNMappHDR = frm.dtMappHDR;
                    dtOldDNMappDTL = frm.dtMappDTL;
                }
            }
        }
        private void CmbDepo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (onLoad || onClearControls) return;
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
                if(col_Depot.Visible && entSalesDTLs.Count(x=> x.FK_DepoBranchID != null) > 0)
                {
                    if(atMessageBox.Show("Update Depot in Grid",MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        foreach (SalesDTL item in entSalesDTLs)
                        {
                            item.FK_DepoBranchID = cmbDepo.SelectedValue == null ? null : (int?)cmbDepo.SelectedValue;
                        }
                    }
                }
            }
        }

        private void cmbParty_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entSalesHDR != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entSalesHDR.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
            }
        }
        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            if (e.ColumnIndex == col_Expression.Index) { e.Cancel = true; }
            if (blnBlockExceptRate)
            {
                if (dgDetails.CurrentRow == null) { return; }
                if (dgDetails.CurrentRow.DataBoundItem == null) { return; }
                SalesDTL _salesDTL = (SalesDTL)dgDetails.CurrentRow.DataBoundItem;
                if (_salesDTL != null)
                {
                    if (!(_salesDTL.SalesEstimationDTLID == null
                        && _salesDTL.SalesOrderDTLID == null
                        && _salesDTL.DeliveryNoteDTLID == null))
                    {
                        if (e.ColumnIndex != col_Rate.Index && e.ColumnIndex != col_InclusiveRate.Index
                          && e.ColumnIndex != col_ItemNote.Index && e.ColumnIndex != col_UserType1.Index && e.ColumnIndex != col_UserType2.Index
                          && e.ColumnIndex != col_UserType3.Index && e.ColumnIndex != col_UserType4.Index)
                        {
                            e.Cancel = true;
                        }
                    }
                }
            }
            

            #region Additional Amount Validation
            if (col_InclAddnlAmount.Visible &&
                (e.ColumnIndex == col_AddnlAmount.Index || e.ColumnIndex == col_InclAddnlAmount.Index))
            {
                IInventoryDTL inventoryDTL = (IInventoryDTL)dgDetails.CurrentRow.DataBoundItem;
                if (inventoryDTL != null)
                {
                    if (inventoryDTL.DiscountPerc.ToDecimal() > 0 || inventoryDTL.AddnlDiscPerc.ToDecimal() > 0)
                    {
                        dgDetails.CurrentRow.ErrorText = "Only Slab Discount is allowed";
                        e.Cancel = true;
                    }
                }
            }
            #endregion
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }

        private void btnDiscountClose_Click(object sender, EventArgs e)
        {
            pnlDiscountVoucher.Visible = false;
        }

        private void ctrlDiscountVoucherControl_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void ctrlDiscountVoucherControl_DiscountChanged(object sender, KeyEventArgs e)
        {
            if (e.IsNumericKey())
            {
                CalcGrandTotal();
            }
        }

        private void pnlDiscountVoucher_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DiscountVocherPanelMouseDownLocation = e.Location;
            }
        }

        private void pnlDiscountVoucher_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                pnlDiscountVoucher.Left += e.X - DiscountVocherPanelMouseDownLocation.X;
                pnlDiscountVoucher.Top += e.Y - DiscountVocherPanelMouseDownLocation.Y;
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

        private void cmbParty_Validating(object sender, CancelEventArgs e)
        {
            int iPartyAccountID = cmbParty.SelectedValue.ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            if (blnPartyUnderCashInHand)
            {
                radCash.Checked = true;
                radCredit.Checked = false;
                pnlCashOrCredit.Enabled = false;
            }
            else
            {
                pnlCashOrCredit.Enabled = true;
            }

        }
        private void cmbParty_Click(object sender, EventArgs e)
        {

        }
        private void pnlHeader3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void lblVoucherDate_Click(object sender, EventArgs e)
        {

        }



        private void btnPI_Click(object sender, EventArgs e)
        {
            if (btnPI.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }
                int iProjectID = 0;
                SalesAnalysisDTL salesAnalysisDTL = entSalesAnalysisDTLs.FirstOrDefault( x=> x.FK_MTAnalysisType == (int)ENMasterTypeT4.Projects);
                if(salesAnalysisDTL != null && salesAnalysisDTL.FK_MVAnalysisValue != null)
                {
                    if (salesAnalysisDTL.FK_MVAnalysisValue > 0)
                        iProjectID = salesAnalysisDTL.FK_MVAnalysisValue.Value;
                }
                PurchaseSalesProjectMappingView frm = new PurchaseSalesProjectMappingView(entSalesHDR, NumberFormat, iProjectID, dtOldPIMappHDR, dtOldPIMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromPI(frm.dtMappDTL, frm.dtMappHDR, frm.iProjectID);
                    dtOldPIMappHDR = frm.dtMappHDR;
                    dtOldPIMappDTL = frm.dtMappDTL;
                }
            }
        }
        #endregion

        #region CallingFrom SO
        private void FillFromSO(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, isalesOrderHdrID;

            List<DataRow> SalesOrderList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = SalesOrderList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount >= 1)
            {
                isalesOrderHdrID = SalesOrderList[0]["hdrid"].ToString().ToInt32();
                SalesOrderHDR hdr = db.SalesOrderHDRs.Where(x => x.id == isalesOrderHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesHDR.DocThru = hdr.DocThru;
                entSalesHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entSalesHDR.Mode = hdr.Mode;
                entSalesHDR.Note1 = hdr.Note1;
                entSalesHDR.Note2 = hdr.Note2;
                entSalesHDR.Note3 = hdr.Note3;
                entSalesHDR.Note4 = hdr.Note4;
                entSalesHDR.Note5 = hdr.Note5;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                entSalesHDR.Transport = hdr.Transport;
                entSalesHDR.Cases = hdr.Cases;
                entSalesHDR.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                entSalesHDR.RRMRNO = hdr.RRMRNO;

                txtRemarks.Text = hdr.Remarks;
                entSalesHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesOrderAdjustment> entSalesOrderAdjustments = db.SalesOrderAdjustments.Where(x => x.FK_SalesOrderHDRID == isalesOrderHdrID).ToList();
                entSalesAdjustments.Clear();
                foreach (SalesOrderAdjustment adj in entSalesOrderAdjustments)
                {
                    SalesAdjustment piAdj = new SalesAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesOrderAnalysisDTL> entSalesOrderAnalysis = db.SalesOrderAnalysisDTLs.Where(x => x.FK_SalesOrderHDRID == isalesOrderHdrID).ToList();
                entSalesAnalysisDTLs.Clear();
                foreach (SalesOrderAnalysisDTL analysis in entSalesOrderAnalysis)
                {
                    SalesAnalysisDTL siAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            foreach (DataRow drow in SalesOrderList)
            {
                if (drow["CurrentOrderQty"].ToString().ToDecimal() == 0 && drow["CurrentOrderFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesOrderDTL Orderdtl = db.SalesOrderDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Orderdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesDTL salesDtl = new SalesDTL();
                salesDtl.FK_ProductID = Orderdtl.FK_ProductID;
                salesDtl.SalesOrderHDRID = Orderdtl.FK_SalesOrderHDRID;
                salesDtl.SalesOrderDTLID = Orderdtl.id;
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                salesDtl.ItemNote = Orderdtl.ItemNote;
                salesDtl.FK_BatchID = Orderdtl.FK_BatchID;
                salesDtl.FK_UnitID = Orderdtl.FK_UnitID;
                salesDtl.FK_RateID = Orderdtl.FK_RateID;
                salesDtl.UserType1 = Orderdtl.UserType1;
                salesDtl.UserType2 = Orderdtl.UserType2;
                salesDtl.UserType3 = Orderdtl.UserType3;
                salesDtl.UserType4 = Orderdtl.UserType4;
                salesDtl.Rate = Orderdtl.Rate;
                salesDtl.Qty = drow["CurrentOrderQty"].ToString().ToDecimal();
                salesDtl.Amount = Orderdtl.Amount;
                salesDtl.SlabDiscountPerc = Orderdtl.SlabDiscountPerc;
                salesDtl.SlabDiscount = Orderdtl.SlabDiscount;
                salesDtl.AddnlDiscount = Orderdtl.AddnlDiscount;
                salesDtl.TaxableAmount = Orderdtl.TaxableAmount;
                salesDtl.CGSTPerc = Orderdtl.CGSTPerc;
                salesDtl.CGSTAmount = Orderdtl.CGSTAmount;
                salesDtl.SGSTPerc = Orderdtl.SGSTPerc;
                salesDtl.SGSTAmount = Orderdtl.SGSTAmount;
                salesDtl.IGSTPerc = Orderdtl.IGSTPerc;
                salesDtl.IGSTAmount = Orderdtl.IGSTAmount;
                salesDtl.VATPerc = Orderdtl.VATPerc;
                salesDtl.VATAmount = Orderdtl.VATAmount;
                salesDtl.ExcisePerc = Orderdtl.ExcisePerc;
                salesDtl.ExciseAmount = Orderdtl.ExciseAmount;
                salesDtl.Tax1Perc = Orderdtl.Tax1Perc;
                salesDtl.Tax1Amount = Orderdtl.Tax1Amount;
                salesDtl.Tax2Perc = Orderdtl.Tax2Perc;
                salesDtl.Tax2Amount = Orderdtl.Tax2Amount;
                salesDtl.Tax3Perc = Orderdtl.Tax3Perc;
                salesDtl.Tax3Amount = Orderdtl.Tax3Amount;
                salesDtl.AddnlTaxPerc = Orderdtl.AddnlTaxPerc;
                salesDtl.AddnlTaxAmount = Orderdtl.AddnlTaxAmount;
                salesDtl.InclusiveRate = Orderdtl.InclusiveRate;
                salesDtl.NetAmount = Orderdtl.NetAmount;
               // salesDtl.FK_ProductRateID = Orderdtl.FK_ProductRateID;
                salesDtl.DiscountPerc = Orderdtl.DiscountPerc;
                salesDtl.SpcialDiscount = Orderdtl.SpcialDiscount;
                salesDtl.AddnlDiscPerc = Orderdtl.AddnlDiscPerc;
                salesDtl.FreeQty = drow["CurrentOrderFreeQty"].ToString().ToDecimal();
                salesDtl.FK_TAX1SlabID = Orderdtl.FK_TAX1SlabID;
                salesDtl.FK_TAX2SlabID = Orderdtl.FK_TAX2SlabID;
                salesDtl.FK_TAX3SlabID = Orderdtl.FK_TAX3SlabID;
                salesDtl.FK_AddnlTaxSlabID = Orderdtl.FK_AddnlTaxSlabID;
                salesDtl.FK_VATSlabID = Orderdtl.FK_VATSlabID;
                salesDtl.FK_DiscountSlabID = Orderdtl.FK_DiscountSlabID;
                salesDtl.FK_ExciseSlabID = Orderdtl.FK_ExciseSlabID;
                salesDtl.FK_GSTSlabID = Orderdtl.FK_GSTSlabID;
                salesDtl.AddnlAmount = Orderdtl.AddnlAmount;
                salesDtl.InclAddnlAmount = Orderdtl.InclAddnlAmount;
                salesDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesOrder, salesDtl.FK_ProductID, salesDtl.SalesOrderHDRID, salesDtl.SalesOrderDTLID);
                if (blnExpression)
                {
                    salesDtl.QtyExpression = Orderdtl.QtyExpression;
                    salesDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.SalesOrder, Orderdtl.id);
                }
                salesDtl.UserType5 = Orderdtl.UserType5;
                salesDtl.UserType6 = Orderdtl.UserType6;
                salesDtl.UserType7 = Orderdtl.UserType7;
                salesDtl.UserType8 = Orderdtl.UserType8;
                salesDtl.UserType9 = Orderdtl.UserType9;
                salesDtl.UserType10 = Orderdtl.UserType10;
                salesDtl.UserType11 = Orderdtl.UserType11;
                salesDtl.UserType12 = Orderdtl.UserType12;
                entSalesDTLs.Add(salesDtl);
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
			//btnAgainstSO.Enabled = true;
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
        #endregion

        #region CallingFrom SE
        private void FillFromSE(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, isalesEstimationHdrID;

            List<DataRow> SalesEstimationList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = SalesEstimationList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                isalesEstimationHdrID = SalesEstimationList[0]["hdrid"].ToString().ToInt32();
                SalesEstimationHDR hdr = db.SalesEstimationHDRs.Where(x => x.id == isalesEstimationHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesHDR.DocThru = hdr.DocThru;
                entSalesHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entSalesHDR.Mode = hdr.Mode;
                entSalesHDR.Note1 = hdr.Note1;
                entSalesHDR.Note2 = hdr.Note2;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                entSalesHDR.Note3 = hdr.Note3;
                entSalesHDR.Note4 = hdr.Note4;
                entSalesHDR.Note5 = hdr.Note5;
                entSalesHDR.Transport = hdr.Transport;
                entSalesHDR.Cases = hdr.Cases;
                entSalesHDR.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                entSalesHDR.RRMRNO = hdr.RRMRNO;

                txtRemarks.Text = hdr.Remarks;
                entSalesHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesEstimationAdjustment> entSalesEstimationAdjustments = db.SalesEstimationAdjustments.Where(x => x.FK_SalesEstimationHDRID == isalesEstimationHdrID).ToList();
                entSalesAdjustments.Clear();
                foreach (SalesEstimationAdjustment adj in entSalesEstimationAdjustments)
                {
                    SalesAdjustment piAdj = new SalesAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysis = db.SalesEstimationAnalysisDTLs.Where(x => x.FK_SalesEstimationHDRID == isalesEstimationHdrID).ToList();
                entSalesAnalysisDTLs.Clear();
                foreach (SalesEstimationAnalysisDTL analysis in entSalesEstimationAnalysis)
                {
                    SalesAnalysisDTL siAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            foreach (DataRow drow in SalesEstimationList)
            {
                if (drow["CurrentEstimationQty"].ToString().ToDecimal() == 0 && drow["CurrentEstimationFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesEstimationDTL Estimationdtl = db.SalesEstimationDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Estimationdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesDTL salesDtl = new SalesDTL();
                salesDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                salesDtl.SalesEstimationHDRID = Estimationdtl.FK_SalesEstimationHDRID;
                salesDtl.SalesEstimationDTLID = Estimationdtl.id;
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                salesDtl.ItemNote = Estimationdtl.ItemNote;
                salesDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                salesDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                salesDtl.FK_RateID = Estimationdtl.FK_RateID;
                salesDtl.UserType1 = Estimationdtl.UserType1;
                salesDtl.UserType2 = Estimationdtl.UserType2;
                salesDtl.UserType3 = Estimationdtl.UserType3;
                salesDtl.UserType4 = Estimationdtl.UserType4;
                salesDtl.Rate = Estimationdtl.Rate;
                salesDtl.Qty = drow["CurrentEstimationQty"].ToString().ToDecimal();
                salesDtl.Amount = Estimationdtl.Amount;
                salesDtl.SlabDiscountPerc = Estimationdtl.SlabDiscountPerc;
                salesDtl.SlabDiscount = Estimationdtl.SlabDiscount;
                salesDtl.AddnlDiscount = Estimationdtl.AddnlDiscount;
                salesDtl.TaxableAmount = Estimationdtl.TaxableAmount;
                salesDtl.CGSTPerc = Estimationdtl.CGSTPerc;
                salesDtl.CGSTAmount = Estimationdtl.CGSTAmount;
                salesDtl.SGSTPerc = Estimationdtl.SGSTPerc;
                salesDtl.SGSTAmount = Estimationdtl.SGSTAmount;
                salesDtl.IGSTPerc = Estimationdtl.IGSTPerc;
                salesDtl.IGSTAmount = Estimationdtl.IGSTAmount;
                salesDtl.VATPerc = Estimationdtl.VATPerc;
                salesDtl.VATAmount = Estimationdtl.VATAmount;
                salesDtl.ExcisePerc = Estimationdtl.ExcisePerc;
                salesDtl.ExciseAmount = Estimationdtl.ExciseAmount;
                salesDtl.Tax1Perc = Estimationdtl.Tax1Perc;
                salesDtl.Tax1Amount = Estimationdtl.Tax1Amount;
                salesDtl.Tax2Perc = Estimationdtl.Tax2Perc;
                salesDtl.Tax2Amount = Estimationdtl.Tax2Amount;
                salesDtl.Tax3Perc = Estimationdtl.Tax3Perc;
                salesDtl.Tax3Amount = Estimationdtl.Tax3Amount;
                salesDtl.AddnlTaxPerc = Estimationdtl.AddnlTaxPerc;
                salesDtl.AddnlTaxAmount = Estimationdtl.AddnlTaxAmount;
                salesDtl.InclusiveRate = Estimationdtl.InclusiveRate;
                salesDtl.NetAmount = Estimationdtl.NetAmount;
               // salesDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                salesDtl.DiscountPerc = Estimationdtl.DiscountPerc;
                salesDtl.SpcialDiscount = Estimationdtl.SpcialDiscount;
                salesDtl.AddnlDiscPerc = Estimationdtl.AddnlDiscPerc;
                salesDtl.FreeQty = drow["CurrentEstimationFreeQty"].ToString().ToDecimal();
                salesDtl.FK_TAX1SlabID = Estimationdtl.FK_TAX1SlabID;
                salesDtl.FK_TAX2SlabID = Estimationdtl.FK_TAX2SlabID;
                salesDtl.FK_TAX3SlabID = Estimationdtl.FK_TAX3SlabID;
                salesDtl.FK_AddnlTaxSlabID = Estimationdtl.FK_AddnlTaxSlabID;
                salesDtl.FK_VATSlabID = Estimationdtl.FK_VATSlabID;
                salesDtl.FK_DiscountSlabID = Estimationdtl.FK_DiscountSlabID;
                salesDtl.FK_ExciseSlabID = Estimationdtl.FK_ExciseSlabID;
                salesDtl.FK_GSTSlabID = Estimationdtl.FK_GSTSlabID;
                salesDtl.AddnlAmount = Estimationdtl.AddnlAmount;
                salesDtl.InclAddnlAmount = Estimationdtl.InclAddnlAmount;
                salesDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, salesDtl.FK_ProductID, salesDtl.SalesEstimationHDRID, salesDtl.SalesEstimationDTLID);
                if (blnExpression)
                {
                    salesDtl.QtyExpression = Estimationdtl.QtyExpression;
                    salesDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.SalesEstimation, Estimationdtl.id);
                }
                entSalesDTLs.Add(salesDtl);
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
			//btnAgainstSO.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        private void FillFromPacking(DataTable dtHdr)
        {
            int iPdtlID, iProductID, iHdrID;

            List<DataRow> salesInvoiceList = dtHdr.Select("Selected=1").ToList();
            int iDtlCount = salesInvoiceList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount >= 1)
            {
                iHdrID = salesInvoiceList[0]["id"].ToString().ToInt32();
                SalesHDR hdr = db.SalesHDRs.Where(x => x.id == iHdrID).SingleOrDefault();
                
            }
            else
            {
                iHdrID = 0;
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            foreach (SalesPackingProductDTL dtl in db.SalesPackingProductDTLs.Where(x => x.FK_SalesPackingHDRID == iHdrID).ToList())
            {

                iProductID = dtl.FK_ProductID.toInt32();
                SalesDTL salesDtl = new SalesDTL();
                salesDtl.FK_ProductID = dtl.FK_ProductID;
                aniHelper.FillProductDetailsFromID(iProductID, salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
                //salesDtl.ProductCode = p.Code;
                //salesDtl.ProductName = p.Name;
                salesDtl.ItemNote = dtl.ItemNote;
                salesDtl.FK_BatchID = dtl.FK_BatchID;
                salesDtl.FK_UnitID = dtl.FK_UnitID;
                salesDtl.FK_RateID = dtl.FK_RateID;
                salesDtl.UserType1 = dtl.UserType1;
                salesDtl.UserType2 = dtl.UserType2;
                salesDtl.UserType3 = dtl.UserType3;
                salesDtl.UserType4 = dtl.UserType4;
                salesDtl.Qty = dtl.Qty;
                salesDtl.FreeQty = dtl.FreeQty;
                entSalesDTLs.Add(salesDtl);
            }
            BindGrid();
            #endregion

            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                SalesDTL objDTL = (SalesDTL)dvRow.DataBoundItem;
                if (objDTL != null && objDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                }
            }
            cmbParty.Enabled = false;

        }
        private void FillFromMR(int _mrid)
        {
            int iPdtlID, iProductID;
            if (_mrid != 0)
            {
                MaterialReceiptHDR hdr = db.MaterialReceiptHDRs.Where(x => x.id == _mrid).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesHDR.DocThru = hdr.DocThru;
                entSalesHDR.FK_CashAccountID = hdr.FK_CashAccountID;
                cmbParty.SelectedValue = entSalesHDR.FK_CashAccountID;
                entSalesHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = iDefaultSalesAccount;
                cmbSalesType.SelectedValue = iDefaultSalesType;
                entSalesHDR.Mode = hdr.Mode;
                entSalesHDR.Note1 = hdr.Note1;
                entSalesHDR.Note2 = hdr.Note2;
                txtMobile.Text = "";
                txtCardNo.Text = "";
                entSalesHDR.Note3 = hdr.Note3;
                entSalesHDR.Note4 = hdr.Note4;
                entSalesHDR.Note5 = hdr.Note5;
                entSalesHDR.Transport = hdr.Transport;
                entSalesHDR.Cases = hdr.Cases;
                entSalesHDR.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                entSalesHDR.RRMRNO = hdr.RRMRNO;

                txtRemarks.Text = hdr.Remarks;
                #region Copying Adjustment
                List<MaterialReceiptAdjustment> entMaterialReceiptAdjustments = db.MaterialReceiptAdjustments.Where(x => x.FK_MaterialReceiptHDRID == _mrid).ToList();
                entSalesAdjustments.Clear();
                foreach (MaterialReceiptAdjustment adj in entMaterialReceiptAdjustments)
                {
                    SalesAdjustment piAdj = new SalesAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<MaterialReceiptAnalysisDTL> mrAnalysis = db.MaterialReceiptAnalysisDTLs.Where(x => x.FK_MaterialReceiptHDRID == _mrid).ToList();
                entSalesAnalysisDTLs.Clear();
                foreach (MaterialReceiptAnalysisDTL analysis in mrAnalysis)
                {
                    SalesAnalysisDTL siAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            List<MaterialReceiptDTL> entMaterialReceiptDTL = db.MaterialReceiptDTLs.Where(x => x.FK_MaterialReceiptHdrID == _mrid).OrderBy(x => x.SlNo).ToList();
            foreach (MaterialReceiptDTL Estimationdtl in entMaterialReceiptDTL)
            {
                
                iPdtlID = Estimationdtl.id;
                iProductID = Estimationdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesDTL salesDtl = new SalesDTL();
                salesDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                salesDtl.ItemNote = Estimationdtl.ItemNote;
                salesDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                salesDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                salesDtl.FK_RateID = Estimationdtl.FK_RateID;
                salesDtl.UserType1 = Estimationdtl.UserType1;
                salesDtl.UserType2 = Estimationdtl.UserType2;
                salesDtl.UserType3 = Estimationdtl.UserType3;
                salesDtl.UserType4 = Estimationdtl.UserType4;
                salesDtl.Rate = Estimationdtl.Rate;
                salesDtl.Qty = Estimationdtl.Qty;
                salesDtl.Amount = Estimationdtl.Amount;
                salesDtl.SlabDiscountPerc = Estimationdtl.SlabDiscountPerc;
                salesDtl.SlabDiscount = Estimationdtl.SlabDiscount;
                salesDtl.AddnlDiscount = Estimationdtl.AddnlDiscount;
                salesDtl.TaxableAmount = Estimationdtl.TaxableAmount;
                salesDtl.CGSTPerc = Estimationdtl.CGSTPerc;
                salesDtl.CGSTAmount = Estimationdtl.CGSTAmount;
                salesDtl.SGSTPerc = Estimationdtl.SGSTPerc;
                salesDtl.SGSTAmount = Estimationdtl.SGSTAmount;
                salesDtl.IGSTPerc = Estimationdtl.IGSTPerc;
                salesDtl.IGSTAmount = Estimationdtl.IGSTAmount;
                salesDtl.VATPerc = Estimationdtl.VATPerc;
                salesDtl.VATAmount = Estimationdtl.VATAmount;
                salesDtl.ExcisePerc = Estimationdtl.ExcisePerc;
                salesDtl.ExciseAmount = Estimationdtl.ExciseAmount;
                salesDtl.Tax1Perc = Estimationdtl.Tax1Perc;
                salesDtl.Tax1Amount = Estimationdtl.Tax1Amount;
                salesDtl.Tax2Perc = Estimationdtl.Tax2Perc;
                salesDtl.Tax2Amount = Estimationdtl.Tax2Amount;
                salesDtl.Tax3Perc = Estimationdtl.Tax3Perc;
                salesDtl.Tax3Amount = Estimationdtl.Tax3Amount;
                salesDtl.AddnlTaxPerc = Estimationdtl.AddnlTaxPerc;
                salesDtl.AddnlTaxAmount = Estimationdtl.AddnlTaxAmount;
                salesDtl.InclusiveRate = Estimationdtl.InclusiveRate;
                salesDtl.NetAmount = Estimationdtl.NetAmount;
                // salesDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                salesDtl.DiscountPerc = Estimationdtl.DiscountPerc;
                salesDtl.SpcialDiscount = Estimationdtl.SpcialDiscount;
                salesDtl.AddnlDiscPerc = Estimationdtl.AddnlDiscPerc;
                salesDtl.FreeQty = Estimationdtl.FreeQty;
                salesDtl.FK_TAX1SlabID = Estimationdtl.FK_TAX1SlabID;
                salesDtl.FK_TAX2SlabID = Estimationdtl.FK_TAX2SlabID;
                salesDtl.FK_TAX3SlabID = Estimationdtl.FK_TAX3SlabID;
                salesDtl.FK_AddnlTaxSlabID = Estimationdtl.FK_AddnlTaxSlabID;
                salesDtl.FK_VATSlabID = Estimationdtl.FK_VATSlabID;
                salesDtl.FK_DiscountSlabID = Estimationdtl.FK_DiscountSlabID;
                salesDtl.FK_ExciseSlabID = Estimationdtl.FK_ExciseSlabID;
                salesDtl.FK_GSTSlabID = Estimationdtl.FK_GSTSlabID;
                salesDtl.AddnlAmount = Estimationdtl.AddnlAmount;
                salesDtl.InclAddnlAmount = Estimationdtl.InclAddnlAmount;
                salesDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.MaterialReceipt, salesDtl.FK_ProductID, _mrid, Estimationdtl.id);
                entSalesDTLs.Add(salesDtl);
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
            //btnAgainstSO.Enabled = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }

        private void lblPartialOrFullPaid_Click(object sender, EventArgs e)
        {
            List<SqlParameter> sqlParameters = new List<SqlParameter>
                {
                    new SqlParameter("TransID", entSalesHDR.id),
                    new SqlParameter("TransTypeID", (int)ENMVMTTransactionType.Sales)
                };
            DataSet ds = sqlHelper.ExecuteProcedure("Sp_GetReferenceVouchers", sqlParameters);
            StringBuilder sb = new StringBuilder();
            if (ds.Tables[0].Rows.Count > 0)
            {
                sb.Append("    " + "Voucher Type".PadRight(20) + "\t\tVoucher No".PadRight(20) + "\t\tAmount\n\n");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    sb.Append("    " + dr["VoucherType"].ToString().PadRight(20) + "\t\t" + dr["VoucherNo"].ToString().PadRight(20) + "\t\t" + dr["Amount"].ToString().ToDecimal().ToString(NumberFormat) + "\n"); ;
                }
                MessageBox.Show(sb.ToString(), "References");
            }
            else
            {
                MessageBox.Show("No reference found.", "References");
            }
        }

        private void btnAgainstPacking_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }
            //InvoiceSalesPackingMappingView frm = new InvoiceSalesPackingMappingView(entSalesPackingHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldMappHDR);
            //if (frm.ShowDialog() == DialogResult.OK)
            //{
            //    FillFromPacking(frm.dtMappHDR);
            //    dtOldMappHDR = frm.dtMappHDR;
            //}
        }

        private void atButton1_Click(object sender, EventArgs e)
        {
            //int iCount = 0;
            //List<int> vno = db.SalesHDRs.Select(x => x.id).ToList();
            //foreach (int item in vno)
            //{
            //    Clear();
            //    iCount++;
            //    atButton1.Text = vno.Count.ToString() + " / " + iCount.ToString();
            //    atButton1.Refresh();
            //    Application.DoEvents();

            //    ReLoadData(item);
            //    onPopulate();
            //    AfterOnPopulate();
            //    EditClick(e);
            //    PurchaseInvoiceView_atSaveClick(null, null);
            //}
            //atMessageBox.Show("Done");
            int iCount = 0;
            DataTable dt = sqlHelper.FillData("select VoucherNo from TB_ANI_EInvoiceHDR where VoucherNo in " +
                "(select VoucherNo from TB_ANI_EInvoiceDTL_Old) and ACstate in ('CLEARED', 'REPORTED')");
            foreach (DataRow dr in dt.Rows)
            {
                NewClick();
                iCount++;
                atButton1.Text = iCount.ToString();
                atButton1.Refresh();
                Application.DoEvents();

                int iPdtlID, iProductID;

                string sVNo = dr[0].ToString();
                SalesHDR hdr = db.SalesHDRs.Where(x => x.VoucherNo == sVNo).SingleOrDefault();
                cmbParty.SelectedValue = hdr.FK_CashAccountID;
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesHDR.DocThru = hdr.DocThru;
                entSalesHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entSalesHDR.Mode = hdr.Mode;
                entSalesHDR.Note1 = hdr.Note1;
                entSalesHDR.Note2 = hdr.Note2;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                entSalesHDR.Note3 = hdr.Note3;
                entSalesHDR.Note4 = hdr.Note4;
                entSalesHDR.Note5 = hdr.Note5;
                entSalesHDR.Transport = hdr.Transport;
                entSalesHDR.Cases = hdr.Cases;
                entSalesHDR.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                entSalesHDR.RRMRNO = hdr.RRMRNO;

                txtRemarks.Text = "Old Voucher No : " + hdr.VoucherNo;
                entSalesHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesHDR.ShippingRemarks = hdr.ShippingRemarks;


                DataTable dtDTL = sqlHelper.FillData("select * from TB_ANI_SalesDTL where FK_SalesHDRID = " + hdr.id);
                List<DataRow> SalesEstimationList = dtDTL.Select("1=1").ToList();
                int iDtlCount = SalesEstimationList.Count;
                if (iDtlCount == 0) { return; }


                #region Copying DTL Data
                entSalesDTLs.Clear();
                foreach (DataRow drow in SalesEstimationList)
                {

                    iPdtlID = drow["id"].ToString().ToInt32();
                    SalesDTL Estimationdtl = db.SalesDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                    iProductID = Estimationdtl.FK_ProductID.toInt32();
                    Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                    SalesDTL salesDtl = new SalesDTL();
                    salesDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                    salesDtl.ProductCode = p.Code;
                    salesDtl.ProductName = p.Name;
                    salesDtl.ItemNote = Estimationdtl.ItemNote;
                    salesDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                    salesDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                    salesDtl.FK_RateID = Estimationdtl.FK_RateID;
                    salesDtl.UserType1 = Estimationdtl.UserType1;
                    salesDtl.UserType2 = Estimationdtl.UserType2;
                    salesDtl.UserType3 = Estimationdtl.UserType3;
                    salesDtl.UserType4 = Estimationdtl.UserType4;
                    salesDtl.Rate = Estimationdtl.Rate;
                    salesDtl.Qty = Estimationdtl.Qty;
                    salesDtl.Amount = Estimationdtl.Amount;
                    salesDtl.SlabDiscountPerc = Estimationdtl.SlabDiscountPerc;
                    salesDtl.SlabDiscount = Estimationdtl.SlabDiscount;
                    salesDtl.AddnlDiscount = Estimationdtl.AddnlDiscount;
                    salesDtl.TaxableAmount = Estimationdtl.TaxableAmount;
                    salesDtl.CGSTPerc = Estimationdtl.CGSTPerc;
                    salesDtl.CGSTAmount = Estimationdtl.CGSTAmount;
                    salesDtl.SGSTPerc = Estimationdtl.SGSTPerc;
                    salesDtl.SGSTAmount = Estimationdtl.SGSTAmount;
                    salesDtl.IGSTPerc = Estimationdtl.IGSTPerc;
                    salesDtl.IGSTAmount = Estimationdtl.IGSTAmount;
                    salesDtl.VATPerc = Estimationdtl.VATPerc;
                    salesDtl.VATAmount = Estimationdtl.VATAmount;
                    salesDtl.ExcisePerc = Estimationdtl.ExcisePerc;
                    salesDtl.ExciseAmount = Estimationdtl.ExciseAmount;
                    salesDtl.Tax1Perc = Estimationdtl.Tax1Perc;
                    salesDtl.Tax1Amount = Estimationdtl.Tax1Amount;
                    salesDtl.Tax2Perc = Estimationdtl.Tax2Perc;
                    salesDtl.Tax2Amount = Estimationdtl.Tax2Amount;
                    salesDtl.Tax3Perc = Estimationdtl.Tax3Perc;
                    salesDtl.Tax3Amount = Estimationdtl.Tax3Amount;
                    salesDtl.AddnlTaxPerc = Estimationdtl.AddnlTaxPerc;
                    salesDtl.AddnlTaxAmount = Estimationdtl.AddnlTaxAmount;
                    salesDtl.InclusiveRate = Estimationdtl.InclusiveRate;
                    salesDtl.NetAmount = Estimationdtl.NetAmount;
                    // salesDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                    salesDtl.DiscountPerc = Estimationdtl.DiscountPerc;
                    salesDtl.SpcialDiscount = Estimationdtl.SpcialDiscount;
                    salesDtl.AddnlDiscPerc = Estimationdtl.AddnlDiscPerc;
                    salesDtl.FreeQty = Estimationdtl.FreeQty;
                    salesDtl.FK_TAX1SlabID = Estimationdtl.FK_TAX1SlabID;
                    salesDtl.FK_TAX2SlabID = Estimationdtl.FK_TAX2SlabID;
                    salesDtl.FK_TAX3SlabID = Estimationdtl.FK_TAX3SlabID;
                    salesDtl.FK_AddnlTaxSlabID = Estimationdtl.FK_AddnlTaxSlabID;
                    salesDtl.FK_VATSlabID = Estimationdtl.FK_VATSlabID;
                    salesDtl.FK_DiscountSlabID = Estimationdtl.FK_DiscountSlabID;
                    salesDtl.FK_ExciseSlabID = Estimationdtl.FK_ExciseSlabID;
                    salesDtl.FK_GSTSlabID = Estimationdtl.FK_GSTSlabID;
                    salesDtl.AddnlAmount = Estimationdtl.AddnlAmount;
                    salesDtl.InclAddnlAmount = Estimationdtl.InclAddnlAmount;
                    salesDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, salesDtl.FK_ProductID, salesDtl.SalesEstimationHDRID, salesDtl.SalesEstimationDTLID);
                    if (blnExpression)
                    {
                        salesDtl.ExpressionValues = new List<ExpressionValueDTL>();
                        List<ExpressionValueDTL> estimationExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesEstimationDTLID == Estimationdtl.id).ToList();
                        if (estimationExpressionValues != null)
                        {
                            foreach (var item in estimationExpressionValues)
                            {
                                salesDtl.ExpressionValues.Add(new ExpressionValueDTL
                                {
                                    SlNo = item.SlNo,
                                    FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                    Value = item.Value
                                });
                            }
                        }
                    }
                    entSalesDTLs.Add(salesDtl);
                }
                BindGrid();
                #endregion
                ReloadGridCombos();

                LoadFullSerialNo();
                SplitAdditionalDiscount(false);

                PurchaseInvoiceView_atSaveClick(null, null);

                ReLoadData(hdr.VoucherNo);

                entSalesDTLs.RemoveAll(x => x.SlNo > 1);
                BindGrid();
                ReloadGridCombos();
                LoadFullSerialNo();
                SplitAdditionalDiscount(false);

                PurchaseInvoiceView_atSaveClick(null, null);
            }
        }

        private void btnResubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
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

                        atMessageBox.Show("Invoice No " + sVNo + " saved as " + txtVoucherNo.Text);
                    }
                    else // Not Submitted
                    {
                        ANICommon.SignInvoiceZATCA(sqlHelper, invoiceHDR.VoucherNo, invoiceHDR.id);
                        if (!ANICommon.SubmitInvoiceZATCA(sqlHelper, invoiceHDR.VoucherNo))
                        {
                            ReLoadData(txtVoucherNo.Text);
                            CancelInvoice();
                        }
                    }
                    
                }
                NewClick();
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            
        }

        private void ReSaveData(string sVNo)
        {
            ReLoadData(sVNo);
            CancelInvoice();
            NewClick();

            SalesHDR hdr = db.SalesHDRs.Where(x => x.VoucherNo == sVNo && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();            
            cmbParty.SelectedValue = hdr.FK_CashAccountID;
            txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
            txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
            txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
            entSalesHDR.DocThru = hdr.DocThru;
            entSalesHDR.DueDays = hdr.DueDays;
            cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
            cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
            cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
            cmbSalesType.SelectedValue = hdr.FK_SalesType;
            cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
            entSalesHDR.Mode = hdr.Mode;
            entSalesHDR.Note1 = hdr.Note1;
            entSalesHDR.Note2 = hdr.Note2;
            txtMobile.Text = hdr.MobileNumber;
            txtCardNo.Text = hdr.CardNumber;
            entSalesHDR.Note3 = hdr.Note3;
            entSalesHDR.Note4 = hdr.Note4;
            entSalesHDR.Note5 = hdr.Note5;
            entSalesHDR.Transport = hdr.Transport;
            entSalesHDR.Cases = hdr.Cases;
            entSalesHDR.Notes = hdr.Notes;
            txtPartyName.Text = hdr.PartysName;
            entSalesHDR.RRMRNO = hdr.RRMRNO;

            txtRemarks.Text = hdr.Remarks;
            entSalesHDR.DeliveryDate = hdr.DeliveryDate;
            entSalesHDR.FK_StateCode = hdr.FK_StateCode;
            entSalesHDR.ShippingContactPerson = hdr.ShippingContactPerson;
            entSalesHDR.ShippingAddress1 = hdr.ShippingAddress1;
            entSalesHDR.ShippingAddress2 = hdr.ShippingAddress2;
            entSalesHDR.ShippingAddress3 = hdr.ShippingAddress3;
            entSalesHDR.FK_MVCountryID = hdr.FK_MVCountryID;
            entSalesHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
            entSalesHDR.ShippingRemarks = hdr.ShippingRemarks;


            List<SalesDTL> dtls = db.SalesDTLs.Where(x => x.FK_SalesHDRID == hdr.id)
                .OrderBy(x => x.SlNo)
                .ToList();

            #region Copying DTL Data
            entSalesDTLs.Clear();
            foreach (SalesDTL dtl in dtls)
            {
                Product p = db.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault();
                SalesDTL salesDtl = new SalesDTL
                {
                    SlNo = dtl.SlNo,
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
                    SerialNumbers = dtl.SerialNumbers,
                    FK_DepoBranchID = dtl.FK_DepoBranchID
                };
                TaxCalculations(salesDtl);
                entSalesDTLs.Add(salesDtl);
            }
            BindGrid();
            #endregion

            entSalesPayments = new List<SalesPayment>();
            foreach (var item in db.SalesPayments.Where(x => x.FK_SalesHDRID == hdr.id).ToList())
            {
                entSalesPayments.Add(new SalesPayment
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
                    Payment = item.Payment
                });
            }
            entOldSalesPayments = new List<SalesPayment>(entSalesPayments);

            entSalesAnalysisDTLs = new List<SalesAnalysisDTL>();
            foreach (var item in db.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == hdr.id).ToList())
            {
                entSalesAnalysisDTLs.Add(new SalesAnalysisDTL
                {
                    FK_MTAnalysisType = item.FK_MTAnalysisType,
                    FK_MVAnalysisValue = item.FK_MVAnalysisValue,
                    Percentage = item.Percentage,
                    Value = item.Value
                });
            }
            entOldSalesAnalysisDTLs = new List<SalesAnalysisDTL>(entSalesAnalysisDTLs);

            ReloadGridCombos();

            LoadFullSerialNo();
            SplitAdditionalDiscount(false);

            sResubmitVoucherNo = sVNo;
            PurchaseInvoiceView_atSaveClick(null, null);
            sResubmitVoucherNo = "";

        }

        private void depotWiseStockControl_Load(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            if(GlobalFunctions.blnEInvoicingPhase2)
            {
                ZATCAResultView view = new ZATCAResultView(txtVoucherNo.Text);
                view.ShowDialog();
            }
        }

        private void btnAgents_Click(object sender, EventArgs e)
        {
            SalesAgentJobView view = new SalesAgentJobView(entSalesHDR, cmbSalesType.SelectedValue.ToInt32(), entSalesDTLs, entAgents);
            view.ShowDialog();
        }

        

        private void FillFromStockReceipt(int _mrid)
        {
            int iPdtlID, iProductID;
            if (_mrid != 0)
            {
                StockReceiveHDR hdr = db.StockReceiveHDRs.Where(x => x.id == _mrid
                && GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)
                ).SingleOrDefault();
                txtAddDiscAmount.Value = 0;
                txtAddDiscPerc.Value = 0;
                txtAdnlRoundoff.Value = 0;
                entSalesHDR.DocThru = "";
                entSalesHDR.DueDays = 0;
                cmbCurrency.SelectedValue = iCurrencyID;
                cmbDepo.SelectedValue = hdr.FK_FromDepoID;
                cmbSalesAccount.SelectedValue = iDefaultSalesAccount;
                cmbSalesType.SelectedValue = iDefaultSalesType;
                entSalesHDR.Mode = "";
                entSalesHDR.Note1 = hdr.Note1;
                entSalesHDR.Note2 = hdr.Note2;
                txtMobile.Text = "";
                txtCardNo.Text = "";
                entSalesHDR.Note3 = hdr.Note3;
                entSalesHDR.Note4 = hdr.Note4;
                entSalesHDR.Note5 = hdr.Note5;
                entSalesHDR.Transport = "";
                entSalesHDR.Cases = "";
                entSalesHDR.Notes = "";
                txtPartyName.Text = "";
                entSalesHDR.RRMRNO = "";

                txtRemarks.Text = hdr.Remarks;
                #region Copying Adjustment
                entSalesAdjustments.Clear();
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<StockReceiveAnalysisDTL> mrAnalysis = db.StockReceiveAnalysisDTLs.Where(x => x.FK_StockReceiveHDRID == _mrid).ToList();
                entSalesAnalysisDTLs.Clear();
                foreach (StockReceiveAnalysisDTL analysis in mrAnalysis)
                {
                    SalesAnalysisDTL siAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            List<StockReceiveDTL> entstockTransferDTL = db.StockReceiveDTLs.Where(x => x.FK_StockReceiveHDRID == _mrid).OrderBy(x => x.SlNo).ToList();
            foreach (StockReceiveDTL Estimationdtl in entstockTransferDTL)
            {

                iPdtlID = Estimationdtl.id;
                iProductID = Estimationdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesDTL salesDtl = new SalesDTL();
                salesDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                salesDtl.ItemNote = Estimationdtl.ItemNote;
                salesDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                salesDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                salesDtl.FK_RateID = Estimationdtl.FK_RateID;
                salesDtl.UserType1 = Estimationdtl.UserType1;
                salesDtl.UserType2 = Estimationdtl.UserType2;
                salesDtl.UserType3 = Estimationdtl.UserType3;
                salesDtl.UserType4 = Estimationdtl.UserType4;
                salesDtl.Rate = Estimationdtl.Rate;
                salesDtl.InclusiveRate = Estimationdtl.Rate;
                salesDtl.Qty = Estimationdtl.Qty;
                salesDtl.FreeQty = Estimationdtl.FreeQty;
                salesDtl.Amount = Estimationdtl.Amount;
                salesDtl.TaxableAmount = Estimationdtl.Amount;
                salesDtl.NetAmount = Estimationdtl.Amount;
                // salesDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                TaxCalculations(salesDtl);
                salesDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.StockReceive, salesDtl.FK_ProductID, _mrid, Estimationdtl.id);
                entSalesDTLs.Add(salesDtl);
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
            //btnAgainstSO.Enabled = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        #endregion

        #region AccountPosting
        private void PostVoucher()
        {
            List<SlabAccountSetting> entSlabAccountSettings=new List<SlabAccountSetting>();
            entSlabAccountSettings=db.SlabAccountSettings.ToList();
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            bool blnNewRecord;
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                entVoucherHdrPayment = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entSalesHDR.FK_VoucherHdrID != null && entSalesHDR.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalesHDR.FK_VoucherHdrID).SingleOrDefault();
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
            int iSalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
            int iTax1AccountID=aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
            int iTax2AccountID=aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
            int iTax3AccountID=aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
            int iAddnlTaxAccountID=aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
            int iCGSTAccountID=aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
            int iSGSTAccountID=aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
            int iIGSTAccountID=aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
            int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
            
            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAdnlRoundoff.Value;
            decimal dcmGrandTotal=lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            bool isOtherPaymentFound = entSalesPayments.Where(x => x.isCash == false).Any();
                decimal dcmPartyAmount, dcmOtherPaymentSum;
                if (blnPartyUnderCashInHand && isOtherPaymentFound)
                {
                    dcmOtherPaymentSum = entSalesPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                    dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
                }
                else
                {
                    dcmPartyAmount = lblGrandTotal.Value;
                }
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(),lblGrandTotal.Value, txtVoucherNo.Text, "SI");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate), dcmPartyAmount, "", txtRemarks.Text);
            //Debit Gross Amount to Sales Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, cmbParty.Text, dcExRate, (lblGross.Value * dcExRate) * (-1), lblGross.Value * (-1), "", txtRemarks.Text);
            //Tax1 Posting
            if (lblTotalTax.lblTax1 !=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax1 * dcExRate) * (-1), lblTotalTax.lblTax1 * (-1), "", txtRemarks.Text);
            // Tax2 Posting
            if (lblTotalTax.lblTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax2 * dcExRate) * (-1), lblTotalTax.lblTax2 * (-1), "", txtRemarks.Text);
            // Tax3 Posting
            if (lblTotalTax.lblTax3!= 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax3 * dcExRate) * (-1), lblTotalTax.lblTax3 * (-1), "", txtRemarks.Text);
            //Excise Duty
            if (lblTotalTax.lblExciseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblExciseDuty * dcExRate) * (-1), lblTotalTax.lblExciseDuty * (-1), "", txtRemarks.Text);
            // Credit Total Discount 
            if (lblTotDiscount.Value != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, cmbParty.Text, dcExRate, (lblTotDiscount.Value * dcExRate), lblTotDiscount.Value, "", txtRemarks.Text);
            // Round off Posting
            if(dcTotalRoundoff!=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, cmbParty.Text, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff, "", txtRemarks.Text);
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
            
            // Sales Adjustment
            foreach (SalesAdjustment adjustment in entSalesAdjustments)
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
            // Credit Total Discount 
            if (entLoyaltyTransaction != null && entLoyaltyTransaction.LoyaltyDiscount>0)
            {
                int iDiscountOnLoyalty =(int)ENAccountLedgers.DiscountOnLoyalty_39;
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountOnLoyalty, cmbParty.Text, dcExRate, (entLoyaltyTransaction.LoyaltyDiscount.ToDecimal() * dcExRate), entLoyaltyTransaction.LoyaltyDiscount.ToDecimal(), "", txtRemarks.Text);
            }

            //Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
            {
                int iDiscountVoucherAccountID = db.DiscountVouchers
                                        .Where(x=> x.id == ctrlDiscountVoucher.DiscountVoucherID)
                                        .SingleOrDefault().FK_DiscountAccountID.ToInt32();
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountVoucherAccountID, cmbParty.Text, dcExRate, ctrlDiscountVoucher.Discount.ToDecimal() * dcExRate, ctrlDiscountVoucher.Discount.ToDecimal(), "", txtRemarks.Text);
            }
            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            entAnalysisDTLs = entSalesAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType=x.FK_MTAnalysisType,
                AnalysisValue=x.FK_MVAnalysisValue,
                Percentage=x.Percentage,
                Value=x.Value
            }).ToList();
            int CommissionExpenceAccID = (int)ENAccountLedgers.ProvisionforAgentCommission_45;
            if (GlobalFunctions.blnAgentJobInSalesInvoice)
            {
                foreach (SalesDTL dTL in entSalesDTLs)
                {
                    if(dTL.FK_AgentID != null && (dTL.AgentCommission ?? 0) !=0 )
                    {
                        Agent agent = db.Agents.Where(x => x.id == dTL.FK_AgentID).SingleOrDefault();
                        AgentLedgerID = agent.FK_Account;
                        string sAgent = agent.Name;
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, AgentLedgerID, "Agent Commission", dcExRate, (dTL.AgentCommission.Value * dcExRate) * (-1), dTL.AgentCommission.Value * (-1), "", txtRemarks.Text);
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, CommissionExpenceAccID, sAgent, dcExRate, (dTL.AgentCommission.Value * dcExRate), dTL.AgentCommission.Value, "", txtRemarks.Text);
                    }
                }
            }
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTLs,txtBalance.Value);

            #region Payment Posting
            bool blnNewPayment;
            entSalesHDR.FK_PaymentVoucherHDRID = db.SalesHDRs.Where(x => x.id == entSalesHDR.id).Select(x => x.FK_PaymentVoucherHDRID).SingleOrDefault();
            entVoucherHdrPayment = aniHelper.GetVoucherHDR(db, NewRecord, entSalesHDR.FK_PaymentVoucherHDRID, out blnNewPayment);
            
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entSalesPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value
                    , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SI-PAY");

            }
            
            foreach (SalesPayment payment in entSalesPayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                        string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                        // Debit to Cash Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, cmbParty.Text, dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        // Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sAccountName, dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                }
                #endregion
                #region Non Cash
                else
                {
                    int iSelectedBankAccount = payment.FK_AccountID == null ? iDefaultBankAccountID : (int)payment.FK_AccountID;
                    string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        // Debit to Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }

                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        //Debit to Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Sales Account", dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Cheque Received", dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        //Credit From Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, (payment.Payment.ToDecimal()* dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                        || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, cmbSalesAccount.Text, dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            //Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sBankName, dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                    }
                }
                #endregion
            }
            if (entVoucherDtlsPayment.Count > 0)
            {
                aniHelper.PostVoucher(blnNewPayment, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false, entAnalysisDTLs);
            }
            else if (entSalesHDR.FK_PaymentVoucherHDRID != null && entSalesHDR.FK_PaymentVoucherHDRID != 0)
            {
                aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
            }
            #endregion

            #region Agent Commission
            if (GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                bool blnNewAgentComm;
                entSalesHDR.FK_AgentCommissionVoucherHDRID = db.SalesHDRs.Where(x => x.id == entSalesHDR.id).Select(x => x.FK_AgentCommissionVoucherHDRID).SingleOrDefault();
                entVoucherHdrAgentCommission = aniHelper.GetVoucherHDR(db, NewRecord, entSalesHDR.FK_AgentCommissionVoucherHDRID, out blnNewAgentComm);

                if (cmbAgent.Text != null && cmbAgent.SelectedValue.ToInt32() != 0)
                {
                    atACCContextEntities db1 = atContext.CreateContext();
                    int AgentID = cmbAgent.SelectedValue.ToInt32();
                    AgentLedgerID = db1.Agents.Where(x => x.id == AgentID).Select(x => x.FK_Account).SingleOrDefault();
                }

                

                if (AgentCommissionValue != 0 && cmbAgent.SelectedValue != null && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    List<VoucherDTL> entVoucherDtlAgentCommission = new List<VoucherDTL>();
                    if (entVoucherHdrAgentCommission.id == 0)
                    {
                        entVoucherHdrAgentCommission.id = -2;
                    }
                    aniHelper.DecorateVoucherHdr(entVoucherHdrAgentCommission, iContextID, "", dtVoucherDate.Value
                       , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SI-AG-COM");

                    aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, AgentLedgerID, "Agent Commission", dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", txtRemarks.Text);
                    aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, CommissionExpenceAccID, cmbAgent.Text, dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", txtRemarks.Text);

                    aniHelper.PostVoucher(blnNewAgentComm, entVoucherHdrAgentCommission, entVoucherDtlAgentCommission, ref db, false, entAnalysisDTLs);
                }
                else if (entSalesHDR.FK_AgentCommissionVoucherHDRID != null && entSalesHDR.FK_AgentCommissionVoucherHDRID != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionVoucherHDRID, ref db);
                }
            }
            #endregion

            #region Agent Commission Payment
            if (GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                bool blnNewAgentCommPay;
                entSalesHDR.FK_AgentCommissionPaymentHDRID = db.SalesHDRs.Where(x => x.id == entSalesHDR.id).Select(x => x.FK_AgentCommissionPaymentHDRID).SingleOrDefault();
                entVoucherHDRAgentCommissionPayment = aniHelper.GetVoucherHDR(db, NewRecord, entSalesHDR.FK_AgentCommissionPaymentHDRID, out blnNewAgentCommPay);

                if (AgentPay == 1)
                {
                    string CashAccName = db.AccountLedgers.Where(x => x.id == iDefaultCash).SingleOrDefault().LedgerName;

                    List<VoucherDTL> entVoucherDtlAgentCommissionPayment = new List<VoucherDTL>();
                    if (entVoucherHDRAgentCommissionPayment.id == 0)
                    {
                        entVoucherHDRAgentCommissionPayment.id = -3;
                    }
                    aniHelper.DecorateVoucherHdr(entVoucherHDRAgentCommissionPayment, iContextID, "", dtVoucherDate.Value
                       , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SI-AG-PAY");

                    aniHelper.AddVoucherDtl(entVoucherDtlAgentCommissionPayment, -3, AgentLedgerID, CashAccName, dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", txtRemarks.Text);
                    aniHelper.AddVoucherDtl(entVoucherDtlAgentCommissionPayment, -3, iDefaultCash, cmbAgent.Text, dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", txtRemarks.Text);

                    aniHelper.PostVoucher(blnNewAgentCommPay, entVoucherHDRAgentCommissionPayment, entVoucherDtlAgentCommissionPayment, ref db, false, entAnalysisDTLs);
                }
                else if ((entSalesHDR.FK_AgentCommissionPaymentHDRID ?? 0) != 0)
                {
                    aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionPaymentHDRID, ref db);
                }
            }
            #endregion        

            #region Salesman Commission
            if (GlobalFunctions.blnEnableSalesmanCommissionInSales)
            {
                bool blnNewSalemanComm;
                entSalesHDR.FK_SalesmanCommissionVoucherHDRID = db.SalesHDRs.Where(x => x.id == entSalesHDR.id).Select(x => x.FK_SalesmanCommissionVoucherHDRID).SingleOrDefault();
                entVoucherHdrSalesmanCommission = aniHelper.GetVoucherHDR(db, NewRecord, entSalesHDR.FK_SalesmanCommissionVoucherHDRID, out blnNewSalemanComm);

                if (cmbSalesMan.Text != null && cmbSalesMan.SelectedValue.ToInt32() != 0)
                {
                    atACCContextEntities db1 = atContext.CreateContext();
                    int SalesManid = cmbSalesMan.SelectedValue.ToString2().ToInt32();
                    SalesmanLedgerID = db1.Employees.Where(x => x.id == SalesManid).Select(x => x.FK_Account).SingleOrDefault().toInt32();
                }

                int SalesmanCommissionAccID = 51;
                if (SalesmanCommissionValue != 0 && cmbSalesMan.SelectedValue != null && GlobalFunctions.blnEnableSalesmanCommissionInSales)
                {
                    List<VoucherDTL> entVoucherDtlSalesmanCommission = new List<VoucherDTL>();
                    if (entVoucherHdrSalesmanCommission.id == 0)
                    {
                        entVoucherHdrSalesmanCommission.id = -4;
                    }
                    aniHelper.DecorateVoucherHdr(entVoucherHdrSalesmanCommission, iContextID, "", dtVoucherDate.Value
                       , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SI-SM-COM");

                    aniHelper.AddVoucherDtl(entVoucherDtlSalesmanCommission, -4, SalesmanLedgerID, "Salesman Commission", dcExRate, (SalesmanCommissionValue * dcExRate) * (-1), SalesmanCommissionValue * (-1), "", txtRemarks.Text);
                    aniHelper.AddVoucherDtl(entVoucherDtlSalesmanCommission, -4, SalesmanCommissionAccID, cmbSalesMan.Text, dcExRate, (SalesmanCommissionValue * dcExRate), SalesmanCommissionValue, "", txtRemarks.Text);

                    aniHelper.PostVoucher(blnNewSalemanComm, entVoucherHdrSalesmanCommission, entVoucherDtlSalesmanCommission, ref db, false, entAnalysisDTLs);
                }
                else if (entSalesHDR.FK_SalesmanCommissionVoucherHDRID != null && entSalesHDR.FK_SalesmanCommissionVoucherHDRID != 0 && GlobalFunctions.blnEnableSalesmanCommissionInSales)
                {
                    aniHelper.DeleteVoucher(entSalesHDR.FK_SalesmanCommissionVoucherHDRID, ref db);
                }
            }
            #endregion

            #region Card Commission Posting
            if (GlobalFunctions.blnCardCommision)
            {
                bool blnNewCardCommission;
                entSalesHDR.FK_CardCommissionVoucherHDRID = db.SalesHDRs.Where(x => x.id == entSalesHDR.id).Select(x => x.FK_CardCommissionVoucherHDRID).SingleOrDefault();
                entVoucherHdrCardCommission = aniHelper.GetVoucherHDR(db, NewRecord, entSalesHDR.FK_CardCommissionVoucherHDRID, out blnNewCardCommission);

                List<VoucherDTL> entVoucherDtlsCardCommission = new List<VoucherDTL>();
                if (entSalesPayments.Count() > 0) // Payment Found
                {
                    if (entVoucherHdrCardCommission.id == 0)
                    {
                        entVoucherHdrCardCommission.id = -5;
                    }
                    //Voucher Hdr Entry
                    aniHelper.DecorateVoucherHdr(entVoucherHdrCardCommission, iContextID, "", dtVoucherDate.Value
                        , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SI-CC-COM");

                }

                int iCardCommAccountID = (int)ENAccountLedgers.ProvisionforCardCommission_193;
                string SCardCommAccountName = aniHelper.getLedNameFromAccountID(iCardCommAccountID);
                foreach (SalesPayment payment in entSalesPayments)
                {
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        MasterValue mvCard = db.MasterValues.FirstOrDefault(x => x.id == payment.FK_MVCardType);
                        if (mvCard != null && mvCard.Value.ToDecimal()>0)
                        {
                            decimal dcCardCommAmount = payment.Payment.ToDecimal() * mvCard.Value.ToDecimal() / 100;
                            decimal dcVATRate = db.Slabs.Select(x => x.Value).Max().ToDecimal();
                            decimal dcCardCommVatAmount = dcCardCommAmount * dcVATRate / 100;
                            decimal dCardCommNetAmount = dcCardCommAmount + dcCardCommVatAmount;

                            int iSelectedBankAccount = payment.FK_AccountID == null ? iDefaultBankAccountID : (int)payment.FK_AccountID;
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
                else if (entSalesHDR.FK_CardCommissionVoucherHDRID != null && entSalesHDR.FK_CardCommissionVoucherHDRID != 0)
                {
                    aniHelper.DeleteVoucher(entSalesHDR.FK_CardCommissionVoucherHDRID, ref db);
                }
            }
            #endregion
        }

        private void txtRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (GlobalFunctions.blnIntegratePRSCartMobileApp)
            {
                errProvider.SetError(txtRemarks, "Can't edit remarks when PRSCart integration is enabled!");
                e.Handled = true;
            }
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
            if (entSalesHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            if (btnAgainstSO.Text != MessageKeys.MsgOrder)
            {
                btnAgainstSO.Enabled = true;
                dgDetails.Enabled = false;
            }
            else 
            { 
                btnAgainstSO.Enabled = false;
                dgDetails.Enabled = true;
            }
            if (btnAgainstSE.Text != MessageKeys.MsgEstimation)
            {
                btnAgainstSE.Enabled = true;
                dgDetails.Enabled = false;
            }
            else 
            { 
                btnAgainstSE.Enabled = false;
                dgDetails.Enabled = true;
            }
            if (btnDN.Text != MessageKeys.MsgDN)
            {
                btnDN.Enabled = true;
                dgDetails.Enabled = false;
            }
            else 
            { 
                btnDN.Enabled = false;
                dgDetails.Enabled = true;
            }
            btnResubmit.Enabled = true;
            btnAdditional.Enabled = true;
            pnlProduct.Enabled = true;
            blnBlockGrid = true;
            btnResubmit.Enabled = true;
        }
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (!frmAdm.blnSuccess)
                {
                    using (SettingsDbEntities sdb = new SettingsDbEntities())
                    {
                        _weighScale = sdb.WeighScales.SingleOrDefault();
                    }
                    return;
                }
            }
            else
            {
                return;
            }
            SalesSettings sett = new SalesSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
				GlobalFunctions.fnLoadANILocalSettings();
                initPoleDisplay();
            }
        } 
        #endregion        

        #region CallingFrom DR
        private void FillFromDR(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, iDeliveryNoteHdrID;

            List<DataRow> DeliveryNoteList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = DeliveryNoteList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                iDeliveryNoteHdrID = DeliveryNoteList[0]["hdrid"].ToString().ToInt32();
                DeliveryNoteHDR hdr = db.DeliveryNoteHDRs.Where(x => x.id == iDeliveryNoteHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();

                entSalesHDR.DocThru = hdr.DocThru;
                entSalesHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entSalesHDR.Mode = hdr.Mode;
                entSalesHDR.Note1 = hdr.Note1;
                entSalesHDR.Note2 = hdr.Note2;
                entSalesHDR.Note3 = hdr.Note3;
                entSalesHDR.Note4 = hdr.Note4;
                entSalesHDR.Note5 = hdr.Note5;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                entSalesHDR.Transport = hdr.Transport;
                entSalesHDR.Cases = hdr.Cases;
                entSalesHDR.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                entSalesHDR.RRMRNO = hdr.RRMRNO;

                txtRemarks.Text = hdr.Remarks;
                entSalesHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<DeliveryNoteAdjustment> entDeliveryNoteAdjustments = db.DeliveryNoteAdjustments.Where(x => x.FK_DeliveryNoteHDRID == iDeliveryNoteHdrID).ToList();
                entSalesAdjustments.Clear();
                foreach (DeliveryNoteAdjustment madj in entDeliveryNoteAdjustments)
                {
                    SalesAdjustment Adj = new SalesAdjustment();
                    CopyData(madj, Adj);
                    Adj.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAdjustments.Add(Adj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<DeliveryNoteAnalysisDTL> entMaterialAnalysis = db.DeliveryNoteAnalysisDTLs.Where(x => x.FK_DeliveryNoteHDRID == iDeliveryNoteHdrID).ToList();
                entSalesAnalysisDTLs.Clear();
                foreach (DeliveryNoteAnalysisDTL analysis in entMaterialAnalysis)
                {
                    SalesAnalysisDTL SalesAnalysis = new SalesAnalysisDTL();
                    CopyData(analysis, SalesAnalysis);
                    SalesAnalysis.FK_SalesHDRID = entSalesHDR.id;
                    entSalesAnalysisDTLs.Add(SalesAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            foreach (DataRow drow in DeliveryNoteList)
            {
                if (drow["CurrentQty"].ToString().ToDecimal() == 0 && drow["CurrentFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                DeliveryNoteDTL mrdtl = db.DeliveryNoteDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = mrdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesDTL pDtl = new SalesDTL();
                pDtl.FK_ProductID = mrdtl.FK_ProductID;
                pDtl.DeliveryNoteHDRID = mrdtl.FK_DeliveryNoteHDRID;
                pDtl.DeliveryNoteDTLID = mrdtl.id;
                pDtl.ProductCode = p.Code;
                pDtl.ProductName = p.Name;
                pDtl.ItemNote = mrdtl.ItemNote;
                pDtl.FK_BatchID = mrdtl.FK_BatchID;
                pDtl.FK_UnitID = mrdtl.FK_UnitID;
                pDtl.FK_RateID = mrdtl.FK_RateID;
                pDtl.UserType1 = mrdtl.UserType1;
                pDtl.UserType2 = mrdtl.UserType2;
                pDtl.UserType3 = mrdtl.UserType3;
                pDtl.UserType4 = mrdtl.UserType4;
                pDtl.Rate = mrdtl.Rate;
                pDtl.Qty = drow["CurrentQty"].ToString().ToDecimal();
                pDtl.Amount = mrdtl.Amount;
                pDtl.SlabDiscountPerc = mrdtl.SlabDiscountPerc;
                pDtl.SlabDiscount = mrdtl.SlabDiscount;
                pDtl.AddnlDiscount = mrdtl.AddnlDiscount;
                pDtl.TaxableAmount = mrdtl.TaxableAmount;
                pDtl.CGSTPerc = mrdtl.CGSTPerc;
                pDtl.CGSTAmount = mrdtl.CGSTAmount;
                pDtl.SGSTPerc = mrdtl.SGSTPerc;
                pDtl.SGSTAmount = mrdtl.SGSTAmount;
                pDtl.IGSTPerc = mrdtl.IGSTPerc;
                pDtl.IGSTAmount = mrdtl.IGSTAmount;
                pDtl.VATPerc = mrdtl.VATPerc;
                pDtl.VATAmount = mrdtl.VATAmount;
                pDtl.ExcisePerc = mrdtl.ExcisePerc;
                pDtl.ExciseAmount = mrdtl.ExciseAmount;
                pDtl.Tax1Perc = mrdtl.Tax1Perc;
                pDtl.Tax1Amount = mrdtl.Tax1Amount;
                pDtl.Tax2Perc = mrdtl.Tax2Perc;
                pDtl.Tax2Amount = mrdtl.Tax2Amount;
                pDtl.Tax3Perc = mrdtl.Tax3Perc;
                pDtl.Tax3Amount = mrdtl.Tax3Amount;
                pDtl.AddnlTaxPerc = mrdtl.AddnlTaxPerc;
                pDtl.AddnlTaxAmount = mrdtl.AddnlTaxAmount;
                pDtl.InclusiveRate = mrdtl.InclusiveRate;
                pDtl.NetAmount = mrdtl.NetAmount;
              //  pDtl.FK_ProductRateID = mrdtl.FK_ProductRateID;
                pDtl.DiscountPerc = mrdtl.DiscountPerc;
                pDtl.SpcialDiscount = mrdtl.SpcialDiscount;
                pDtl.AddnlDiscPerc = mrdtl.AddnlDiscPerc;
                pDtl.FreeQty = drow["CurrentFreeQty"].ToString().ToDecimal();
                pDtl.FK_TAX1SlabID = mrdtl.FK_TAX1SlabID;
                pDtl.FK_TAX2SlabID = mrdtl.FK_TAX2SlabID;
                pDtl.FK_TAX3SlabID = mrdtl.FK_TAX3SlabID;
                pDtl.FK_AddnlTaxSlabID = mrdtl.FK_AddnlTaxSlabID;
                pDtl.FK_VATSlabID = mrdtl.FK_VATSlabID;
                pDtl.FK_DiscountSlabID = mrdtl.FK_DiscountSlabID;
                pDtl.FK_ExciseSlabID = mrdtl.FK_ExciseSlabID;
                pDtl.FK_GSTSlabID = mrdtl.FK_GSTSlabID;
                pDtl.AddnlAmount = mrdtl.AddnlAmount;
                pDtl.InclAddnlAmount = mrdtl.InclAddnlAmount;
                pDtl.FK_DepoBranchID = mrdtl.FK_DepoBranchID;
                if (blnExpression)
                {
                    pDtl.QtyExpression = mrdtl.QtyExpression;
                    pDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.DeliveryNote, mrdtl.id);
                }
                // Commented by lenin bcz dn serial number already added to stock
                // Uncommented by naseeb by saving Input field in SerialTracking table as zero
                pDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.DeliveryNote, pDtl.FK_ProductID, pDtl.DeliveryNoteHDRID, pDtl.DeliveryNoteDTLID);
                entSalesDTLs.Add(pDtl);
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
			//btnDN.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }


        #endregion

        #region CallingFrom PI
        private void FillFromPI(DataTable dtDTL, DataTable dtHdr, int iProjectID)
        {
            int iPdtlID, iProductID, iPurchaseInvoiceHdrID;

            #region Creating Analysis
            entSalesAnalysisDTLs.Clear();
            SalesAnalysisDTL SalesAnalysis = new SalesAnalysisDTL()
            {
                FK_MTAnalysisType = (int)ENMasterTypeT4.Projects,
                FK_MVAnalysisValue = iProjectID,
                Percentage = 100,
                Value = 0
            };
            entSalesAnalysisDTLs.Add(SalesAnalysis);
            #endregion

            Project proj = db.Projects.Where(x => x.FK_MVProjectID == iProjectID).SingleOrDefault();
            if (proj != null && proj.OwnerAccountID != null)
            {
                cmbParty.SelectedValue = proj.OwnerAccountID;
            }

            List<DataRow> PIList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = PIList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount >= 1)
            {
                iPurchaseInvoiceHdrID = PIList[0]["hdrid"].ToString().ToInt32();
                PurchaseHDR hdr = db.PurchaseHDRs.Where(x => x.id == iPurchaseInvoiceHdrID).SingleOrDefault();
                
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
   
            }
            #region Copying DTL Data
            entSalesDTLs.Clear();
            foreach (DataRow drow in PIList)
            {
                if (drow["CurrentQty"].ToString().ToDecimal() == 0 && drow["CurrentFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                PurchaseDTL mrdtl = db.PurchaseDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = mrdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesDTL pDtl = new SalesDTL();
                pDtl.FK_ProductID = mrdtl.FK_ProductID;
                pDtl.PurchaseHDRID = mrdtl.FK_PurchaseHDRID;
                pDtl.PurchaseDTLID = mrdtl.id;
                pDtl.ProjectID = iProjectID;
                pDtl.ProductCode = p.Code;
                pDtl.ProductName = p.Name;
                pDtl.ItemNote = mrdtl.ItemNote;
                pDtl.FK_BatchID = mrdtl.FK_BatchID;
                pDtl.FK_UnitID = mrdtl.FK_UnitID;
                pDtl.FK_RateID = mrdtl.FK_RateID;
                pDtl.UserType1 = mrdtl.UserType1;
                pDtl.UserType2 = mrdtl.UserType2;
                pDtl.UserType3 = mrdtl.UserType3;
                pDtl.UserType4 = mrdtl.UserType4;
                pDtl.Rate = drow["CurrentRate"].ToString().ToDecimal();
                pDtl.InclusiveRate = drow["CurrentRate"].ToString().ToDecimal();
                pDtl.Qty = drow["CurrentQty"].ToString().ToDecimal();
                pDtl.FreeQty = drow["CurrentFreeQty"].ToString().ToDecimal();
                pDtl.Amount = pDtl.Rate * pDtl.Qty;

                //pDtl.SlabDiscountPerc = mrdtl.SlabDiscountPerc;
                //pDtl.SlabDiscount = mrdtl.SlabDiscount;
                //pDtl.AddnlDiscount = mrdtl.AddnlDiscount;
                //pDtl.TaxableAmount = mrdtl.TaxableAmount;
                //pDtl.CGSTPerc = mrdtl.CGSTPerc;
                //pDtl.CGSTAmount = mrdtl.CGSTAmount;
                //pDtl.SGSTPerc = mrdtl.SGSTPerc;
                //pDtl.SGSTAmount = mrdtl.SGSTAmount;
                //pDtl.IGSTPerc = mrdtl.IGSTPerc;
                //pDtl.IGSTAmount = mrdtl.IGSTAmount;
                //pDtl.VATPerc = mrdtl.VATPerc;
                //pDtl.VATAmount = mrdtl.VATAmount;
                //pDtl.ExcisePerc = mrdtl.ExcisePerc;
                //pDtl.ExciseAmount = mrdtl.ExciseAmount;
                //pDtl.Tax1Perc = mrdtl.Tax1Perc;
                //pDtl.Tax1Amount = mrdtl.Tax1Amount;
                //pDtl.Tax2Perc = mrdtl.Tax2Perc;
                //pDtl.Tax2Amount = mrdtl.Tax2Amount;
                //pDtl.Tax3Perc = mrdtl.Tax3Perc;
                //pDtl.Tax3Amount = mrdtl.Tax3Amount;
                //pDtl.AddnlTaxPerc = mrdtl.AddnlTaxPerc;
                //pDtl.AddnlTaxAmount = mrdtl.AddnlTaxAmount;

                //pDtl.NetAmount = mrdtl.NetAmount;
                //pDtl.DiscountPerc = mrdtl.DiscountPerc;
                //pDtl.SpcialDiscount = mrdtl.SpcialDiscount;
                //pDtl.AddnlDiscPerc = mrdtl.AddnlDiscPerc;

                //pDtl.FK_TAX1SlabID = mrdtl.FK_TAX1SlabID;
                //pDtl.FK_TAX2SlabID = mrdtl.FK_TAX2SlabID;
                //pDtl.FK_TAX3SlabID = mrdtl.FK_TAX3SlabID;
                //pDtl.FK_AddnlTaxSlabID = mrdtl.FK_AddnlTaxSlabID;
                //pDtl.FK_VATSlabID = mrdtl.FK_VATSlabID;
                //pDtl.FK_DiscountSlabID = mrdtl.FK_DiscountSlabID;
                //pDtl.FK_ExciseSlabID = mrdtl.FK_ExciseSlabID;
                //pDtl.FK_GSTSlabID = mrdtl.FK_GSTSlabID;
                //pDtl.AddnlAmount = mrdtl.AddnlAmount;
                //pDtl.InclAddnlAmount = mrdtl.InclAddnlAmount;

                #region Fill Slabs
                List<Slab> Slabs;
                Slab Tax1Slab = null, Tax2Slab = null, Tax3Slab = null, GSTSlab = null, VATSlab = null, AddnlTaxSlab = null, DiscountSlab = null, ExciseDutySlab = null;
                DateTime invoiceDate = dtVoucherDate.Value;
                int iTransactionType = (int)ENMVMTTransactionType.Sales;
                Slabs = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(invoiceDate) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(invoiceDate) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == iTransactionType
                         select slab).ToList();
                if (GlobalFunctions.blnTax1) { Tax1Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).FirstOrDefault(); }
                if (GlobalFunctions.blnTax2) { Tax2Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).FirstOrDefault(); }
                if (GlobalFunctions.blnTax3) { Tax3Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).FirstOrDefault(); }
                if (GlobalFunctions.blnGST) { GSTSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault(); }
                if (GlobalFunctions.blnVAT) { VATSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault(); }
                if (GlobalFunctions.blnAddnlTax) { AddnlTaxSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).FirstOrDefault(); }
                if (GlobalFunctions.blnSlabDiscount) { DiscountSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).FirstOrDefault(); }
                if (GlobalFunctions.blnExiseDuty) { ExciseDutySlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).FirstOrDefault(); }
                if (Tax1Slab != null) pDtl.FK_TAX1SlabID = Tax1Slab.id;
                if (Tax2Slab != null) pDtl.FK_TAX2SlabID = Tax2Slab.id;
                if (Tax3Slab != null) pDtl.FK_TAX3SlabID = Tax3Slab.id;
                if (VATSlab != null) pDtl.FK_VATSlabID = VATSlab.id;
                if (AddnlTaxSlab != null) pDtl.FK_AddnlTaxSlabID = AddnlTaxSlab.id;
                if (DiscountSlab != null) pDtl.FK_DiscountSlabID = DiscountSlab.id;
                if (ExciseDutySlab != null) pDtl.FK_ExciseSlabID = ExciseDutySlab.id;
                if (GSTSlab != null) pDtl.FK_GSTSlabID = GSTSlab.id;
                #endregion
                TaxCalculations(pDtl);
                entSalesDTLs.Add(pDtl);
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
            //btnDN.Enabled = true;
            cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
            RecalculateAnalysis();
        }


        #endregion


        #region Pending Works

        // Product Rates Unit Update
        // Product Rate Fetching

        //------------

        //cellvalue changed event content move to cell end edit
        // Add CaclcualteLoyalty Function inside rowcalc
        // add transaction expiry date in scheme table
        // Save LoyaltyTransaction
        // Loyalty Amount Account Posting





        #endregion



    }
}
