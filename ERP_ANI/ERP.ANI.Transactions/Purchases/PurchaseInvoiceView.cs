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
//using System.Data.Entity;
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
using LocalORM;
using System.IO;
using System.Net.Mail;
using System.Data.SqlClient;
using atACC.ANI.Transactions.Sales.SubForms;
namespace atACC.ANI.Transactions
{
    public partial class PurchaseInvoiceView :  SearchFormBase2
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

        List<PurchaseDTL> entPurchaseDtls;
        List<PurchaseDTL> entOldPurchaseDtls;
        List<PurchaseAdjustment> entPurchaseAdjustments;
        List<PurchaseAdjustment> entOldPurchaseAdjustments;
        List<PurchaseAnalysisDTL> entPurchaseAnalysisDTLs;
        List<PurchaseAnalysisDTL> entOldPurchaseAnalysisDTLs;
        List<PurchaseSalesDataMapping> entPurchaseSalesDataMapping;
        List<PurchaseSalesDataMapping> entOldPurchaseSalesDataMapping;
        List<Party> entParties;
        List<MasterValue> entPurchaseType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        PurchaseHDR entPurchaseHdr;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entPurchaseAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        WacHDR entWAC;
        VoucherHDR entVoucherHdr;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseAccount,iDefaultPurchaseType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        bool blnSanctioningRequired = false;
        List<OrderPurchaseMapping> entOrderPurchaseMappingsOld;
        List<EstimationPurchaseMapping> entEstimationPurchaseMappingsOld;
        List<MaterialReceiptPurchaseMapping> entMaterialReceiptPIMappingOld;
		ENMVMTTransactionType transType;
        int iBillMultirate;
		bool blnUpdateSalesRate;
		string sKeyChar = "";
        int iDefaultBankAccount;
        int iDefaultBankAccountID;
        Bank entDefaultBank;
        private bool blnPartyUnderCashInHand = false;
        List<PurchasePayment> entPurchasePayments;
        List<PurchasePayment> entOldPurchasePayments;
        VoucherHDR entVoucherHdrPayment;
        SerializationHelper _serHelper;
        WeightedAverageCosting frmWAC;
        List<Agent> entAgents;
        VoucherHDR entVoucherHdrAgentCommission;
        decimal AgentCommissionValue = 0;
        decimal AgentCommissionValuefromView = 0;
        decimal PrevAgentCommissionPerc = 0;
        int AgentLedgerID;
        string _strPurchaseID;
        SqlHelper sqlHelper;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        DataTable dtOldEstMappDTL;
        DataTable dtOldEstMappHDR;
        DataTable dtOldOrdMappDTL;
        DataTable dtOldOrdMappHDR;
        DataTable dtOldMRMappDTL;
        DataTable dtOldMRMappHDR;
        int iNewDTLId = 0;
        #endregion
        #region Constructor
        public PurchaseInvoiceView()
        {
            InitializeComponent();
            dgDetails.sGridID = "23D44A0B-0AE6-40A6-A2CF-F17C17D656BD";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_PurchaseInvoice;
			transType = ENMVMTTransactionType.Purchase;
            bindPurchaseDtl.AddingNew += new AddingNewEventHandler(bindPurchaseDtl_AddingNew);
            btnAgainstPO.Visible = GlobalFunctions.blnEnablePurchaseOrder;
            btnAgainstPE.Visible = GlobalFunctions.blnEnablePurchaseEstimation;
            btnMR.Visible = GlobalFunctions.blnEnableMaterialReceipt;
            lblSalesOrder.Visible = txtSalesOrder.Visible = btnSalesOrder.Visible = GlobalFunctions.blnCallSalesOrderInPOAndPI;
            _serHelper = new SerializationHelper();
            //toolStrip1.Items.Add(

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

            ToolStripMenuItem mnuExportExcel = new ToolStripMenuItem();
            mnuExportExcel.BackColor = Color.White;
            mnuExportExcel.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuExportExcel.Text = "Export To Excel";
            mnuExportExcel.Image = Properties.Resources.Export;
            mnuExportExcel.Click += new EventHandler(mnuExportExcel_Click);
            ShareMenu.Items.Add(mnuExportExcel);

            ToolStripMenuItem mnuImportExcel = new ToolStripMenuItem();
            mnuImportExcel.BackColor = Color.White;
            mnuImportExcel.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuImportExcel.Text = "Import From Excel";
            mnuImportExcel.Image = Properties.Resources.Export;
            mnuImportExcel.Click += MnuImportExcel_Click;
            ShareMenu.Items.Add(mnuImportExcel);

            ToolStripMenuItem mnuExportExcelBarcode = new ToolStripMenuItem();
            mnuExportExcelBarcode.BackColor = Color.White;
            mnuExportExcelBarcode.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuExportExcelBarcode.Text = "Export For Barcode";
            mnuExportExcelBarcode.Image = Properties.Resources.Export;
            mnuExportExcelBarcode.Click += new EventHandler(mnuExportExcelBarcode_Click);
            ShareMenu.Items.Add(mnuExportExcelBarcode);
        }
        void mnuExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                ExcelExport.ExportToExcelPI(entPurchaseHdr, entPurchaseDtls);
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        void mnuExportExcelBarcode_Click(object sender, EventArgs e)
        {
            try
            {
                ExcelExport.ExportToExcelPIForBarcode(entPurchaseHdr, entPurchaseDtls);
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void MnuImportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                
                DataSet dsData = new DataSet();
                dsData = ExcelExport.ImportFromExcelPI();
                if (dsData.Tables.Count > 0)
                {
                    NewClick();
                    DataTable dtHDR = new DataTable();
                    dtHDR = dsData.Tables[0];
                    txtAddDiscAmount.Value = dtHDR.Rows[0]["AddnlDiscount"].ToString().ToDecimal();
                    txtAddDiscAmount.Value = dtHDR.Rows[0]["AddnlDiscountPerc"].ToString().ToDecimal();
                    txtAdnlRoundoff.Value = dtHDR.Rows[0]["AddnlRoundoff"].ToString().ToDecimal();
                    entPurchaseHdr.DocThru = dtHDR.Rows[0]["DocThru"].ToString();
                    entPurchaseHdr.DueDays = dtHDR.Rows[0]["DueDays"].ToString().ToDecimal();
                    cmbCurrency.SelectedValue = dtHDR.Rows[0]["FK_CurrencyHdrID"].ToString().ToInt32();
                    txtExRate.Value2 = dtHDR.Rows[0]["ExRate"].ToString().ToDecimal();
                    cmbDepo.SelectedValue = dtHDR.Rows[0]["FK_DepoBranchID"].ToString().ToInt32();
                    entPurchaseHdr.Mode = dtHDR.Rows[0]["Mode"].ToString();
                    entPurchaseHdr.Transport = dtHDR.Rows[0]["Transport"].ToString();
                    entPurchaseHdr.Cases = dtHDR.Rows[0]["Cases"].ToString();
                    entPurchaseHdr.Notes = dtHDR.Rows[0]["Notes"].ToString();
                    entPurchaseHdr.Note1 = dtHDR.Rows[0]["Note1"].ToString();
                    entPurchaseHdr.Note2 = dtHDR.Rows[0]["Note2"].ToString();
                    entPurchaseHdr.Note3 = dtHDR.Rows[0]["Note3"].ToString();
                    entPurchaseHdr.Note4 = dtHDR.Rows[0]["Note4"].ToString();
                    entPurchaseHdr.Note5 = dtHDR.Rows[0]["Note5"].ToString();
                    txtPartyName.Text = dtHDR.Rows[0]["PartysName"].ToString();
                    txtRemarks.Text = dtHDR.Rows[0]["Remarks"].ToString();
                    entPurchaseHdr.RRMRNO = dtHDR.Rows[0]["RRMRNO"].ToString();

                    DataTable dtDTL = new DataTable();
                    dtDTL = dsData.Tables[1];
                    foreach (DataRow drow in dtDTL.Rows)
                    {

                        int iProductID = drow["FK_ProductID"].ToString().ToInt32();
                        Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                        PurchaseDTL purchaseDtl = new PurchaseDTL();
                        purchaseDtl.FK_ProductID = iProductID;
                        purchaseDtl.ProductCode = p.Code;
                        purchaseDtl.ProductName = p.Name;
                        purchaseDtl.ItemNote = drow["FK_ProductID"].ToString();
                        purchaseDtl.FK_BatchID = drow["FK_BatchID"].ToString().ToInt32();
                        purchaseDtl.FK_UnitID = drow["FK_UnitID"].ToString().ToInt32();
                        purchaseDtl.FK_RateID = drow["FK_RateID"].ToString().ToInt32();
                        purchaseDtl.UserType1 = drow["UserType1"].ToString();
                        purchaseDtl.UserType2 = drow["UserType2"].ToString();
                        purchaseDtl.UserType3 = drow["UserType3"].ToString();
                        purchaseDtl.UserType4 = drow["UserType4"].ToString();
                        purchaseDtl.Rate = drow["Rate"].ToString().ToDecimal();
                        purchaseDtl.Qty = drow["Qty"].ToString().ToDecimal();
                        purchaseDtl.FreeQty = drow["FreeQty"].ToString().ToDecimal();
                        purchaseDtl.Amount = drow["Amount"].ToString().ToDecimal();
                        purchaseDtl.SlabDiscountPerc = drow["SlabDiscountPerc"].ToString().ToDecimal();
                        purchaseDtl.SlabDiscount = drow["SlabDiscount"].ToString().ToDecimal();
                        purchaseDtl.AddnlDiscount = drow["AddnlDiscount"].ToString().ToDecimal();
                        purchaseDtl.TaxableAmount = drow["TaxableAmount"].ToString().ToDecimal();
                        purchaseDtl.CGSTPerc = drow["CGSTPerc"].ToString().ToDecimal();
                        purchaseDtl.CGSTAmount = drow["CGSTAmount"].ToString().ToDecimal();
                        purchaseDtl.SGSTPerc = drow["SGSTPerc"].ToString().ToDecimal();
                        purchaseDtl.SGSTAmount = drow["SGSTAmount"].ToString().ToDecimal();
                        purchaseDtl.IGSTPerc = drow["IGSTPerc"].ToString().ToDecimal();
                        purchaseDtl.IGSTAmount = drow["IGSTAmount"].ToString().ToDecimal();
                        purchaseDtl.VATPerc = drow["VATPerc"].ToString().ToDecimal();
                        purchaseDtl.VATAmount = drow["VATAmount"].ToString().ToDecimal();
                        purchaseDtl.ExcisePerc = drow["ExcisePerc"].ToString().ToDecimal();
                        purchaseDtl.ExciseAmount = drow["ExciseAmount"].ToString().ToDecimal();
                        purchaseDtl.Tax1Perc = drow["Tax1Perc"].ToString().ToDecimal();
                        purchaseDtl.Tax1Amount = drow["Tax1Amount"].ToString().ToDecimal();
                        purchaseDtl.Tax2Perc = drow["Tax2Perc"].ToString().ToDecimal();
                        purchaseDtl.Tax2Amount = drow["Tax2Amount"].ToString().ToDecimal();
                        purchaseDtl.Tax3Perc = drow["Tax3Perc"].ToString().ToDecimal();
                        purchaseDtl.Tax3Amount = drow["Tax3Amount"].ToString().ToDecimal();
                        purchaseDtl.AddnlTaxPerc = drow["AddnlTaxPerc"].ToString().ToDecimal();
                        purchaseDtl.AddnlTaxAmount = drow["AddnlTaxAmount"].ToString().ToDecimal();
                        purchaseDtl.InclusiveRate = drow["InclusiveRate"].ToString().ToDecimal();
                        purchaseDtl.NetAmount = drow["NetAmount"].ToString().ToDecimal();
                        purchaseDtl.DiscountPerc = drow["DiscountPerc"].ToString().ToDecimal();
                        purchaseDtl.SpcialDiscount = drow["SpcialDiscount"].ToString().ToDecimal();
                        purchaseDtl.AddnlDiscPerc = drow["AddnlDiscPerc"].ToString().ToDecimal();
                        purchaseDtl.FreeQty = drow["FreeQty"].ToString().ToDecimal();
                        purchaseDtl.FK_TAX1SlabID = drow["FK_TAX1SlabID"].ToString().ToInt32();
                        purchaseDtl.FK_TAX2SlabID = drow["FK_TAX2SlabID"].ToString().ToInt32();
                        purchaseDtl.FK_TAX3SlabID = drow["FK_TAX3SlabID"].ToString().ToInt32();
                        purchaseDtl.FK_AddnlTaxSlabID = drow["FK_AddnlTaxSlabID"].ToString().ToInt32();
                        purchaseDtl.FK_VATSlabID = drow["FK_VATSlabID"].ToString().ToInt32();
                        purchaseDtl.FK_DiscountSlabID = drow["FK_DiscountSlabID"].ToString().ToInt32();
                        purchaseDtl.FK_ExciseSlabID = drow["FK_ExciseSlabID"].ToString().ToInt32();
                        purchaseDtl.FK_GSTSlabID = drow["FK_GSTSlabID"].ToString().ToInt32();
                        entPurchaseDtls.Add(purchaseDtl);
                    }
                    BindGrid();
                    ReloadGridCombos();
                    //this.fnDisableCRUD();
                    EditButton.Enabled = false;
                    SaveButton.Enabled = true;
                    btnAdditional.Enabled = true;
                    btnAdjustment.Enabled = true;
                    btnAnalysis.Enabled = true;
                    btnAgainstPE.Enabled = true;
                    LoadFullSerialNo();
                    SplitAdditionalDiscount(false);

                }
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            SendEmail();
        }
        void mnuExport_Click(object sender, EventArgs e)
        {
            ExportPurchase();
        }
        void mnuImport_Click(object sender, EventArgs e)
        {
            ImportPurchase();
        }
        void bindPurchaseDtl_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindPurchaseDtl.Count)
            {
                bindPurchaseDtl.RemoveAt(bindPurchaseDtl.Count - 1);
            }

        }
        #endregion
		#region SlabCalculations
		private void TaxCalculations(IInventoryDTL purchaseDtl, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
		{
			aniHelper.TaxCalculations(purchaseDtl, dtVoucherDate.Value, db, ENMVMTTransactionType.Purchase, cell, cmbPurchaseType.SelectedValue.ToString2().ToInt32(), blnUpdateAddDiscAmount);
		}
		#endregion
		#region AdditionalDiscount Calculations
		private void CalculateAdditionalDiscountPercentage()
		{
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseDtls.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entPurchaseDtls.Sum(x => x.SpcialDiscount).ToString().ToDecimal() + entPurchaseDtls.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseDtls.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseDtls.Sum(x => x.SpcialDiscount).ToString().ToDecimal() + entPurchaseDtls.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				lblGross.Value = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				SplitAddnlDiscountGross(blnFromPercentage);
			}
			CalcNetTotal(blnFromPercentage);
		}
		private void SplitAddnlDiscountGross(bool blnFromPercentage)
		{
			if(entPurchaseDtls.Count <= 0) { return; }
			lblGross.Value = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal();
			foreach(PurchaseDTL purchaseDtl in entPurchaseDtls)
			{
				if(purchaseDtl.FK_ProductID != null)
				{
					purchaseDtl.GrossAmount = (purchaseDtl.Qty * purchaseDtl.Rate).ToDecimal();
					purchaseDtl.AddnlDiscPerc = txtAddDiscPerc.Value;
					purchaseDtl.AddnlDiscount = purchaseDtl.GrossAmount * purchaseDtl.AddnlDiscPerc / 100;
					purchaseDtl.AddnlDiscount = Math2.Round(purchaseDtl.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
					TaxCalculations(purchaseDtl);
				}
			}
			dgDetails.Refresh();

			//Adjust round of error
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entPurchaseDtls.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				PurchaseDTL pdtl = entPurchaseDtls.First();
				pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				TaxCalculations(pdtl, null, false);
				dgDetails.Refresh();
			}
			else
			{
				txtAddDiscAmount.Value = entPurchaseDtls.Sum(x => x.AddnlDiscount).ToDecimal();
			}
		}
		#endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.PurchaseHDRs.OrderByDescending(x => x.id)
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.PurchaseHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int purchaseHdrID)
        {
            db = atContext.CreateContext();
            entPurchaseHdr = db.PurchaseHDRs.Where(x => x.id == purchaseHdrID).SingleOrDefault();
            if (entPurchaseHdr != null)
            {
                #region Add Inactive Accounts
                #region Supplier
                if (entCashorParty.Where(x => x.id == entPurchaseHdr.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entPurchaseHdr.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region PurchaseAccount
                if (entPurchaseAccounts.Where(x => x.id == entPurchaseHdr.FK_PurchaseAccountID).ToList().Count == 0)
                {
                    AccountLedger _PurchaseAcc = new AccountLedger();
                    _PurchaseAcc = db.AccountLedgers.Where(x => x.id == entPurchaseHdr.FK_PurchaseAccountID).SingleOrDefault();
                    entPurchaseAccounts.Add(_PurchaseAcc);
                    objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entPurchaseHdr.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entPurchaseHdr.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Agent
                if (entPurchaseHdr.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entPurchaseHdr.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entPurchaseHdr.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion
                #endregion

                NewRecord = false;
                txtVoucherNo.Text = entPurchaseHdr.VoucherNo;
                dtVoucherDate.Value = entPurchaseHdr.VoucherDate.Value;
                txtRemarks.Text = entPurchaseHdr.Remarks;
                cmbDepo.SelectedValue = entPurchaseHdr.FK_DepoBranchID;
                txtAdnlRoundoff.Value = entPurchaseHdr.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entPurchaseHdr.FK_CashAccountID;
                cmbPurchaseAccount.SelectedValue = entPurchaseHdr.FK_PurchaseAccountID;
                cmbCurrency.SelectedValue = entPurchaseHdr.FK_CurrencyHdrID;
                cmbPurchaseType.SelectedValue = entPurchaseHdr.FK_PurchaseType;
                dtPartyVoucherDate.Value = entPurchaseHdr.PartyVoucherDate.ToDateTime();
                if (entPurchaseHdr.FK_AgentCommissionVoucherHDRID != null && GlobalFunctions.blnAgentCommissionInPurchaseInvoice)
                {
                    List<VoucherDTL> AgentCommissionDTL = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entPurchaseHdr.FK_AgentCommissionVoucherHDRID && x.FK_AccountID != 45).ToList();
                    AgentCommissionValue = AgentCommissionDTL.Select(x => x.HomeCurrencyAmount.ToDecimal() * (-1)).FirstOrDefault();
                    PrevAgentCommissionPerc = AgentCommissionValue / (entPurchaseHdr.GrandTotal.Value * entPurchaseHdr.ExRate.Value) * 100;
                }
                if (entPurchaseHdr.FK_AgentID != null)
                { cmbAgent.SelectedValue = entPurchaseHdr.FK_AgentID; }
                else { cmbAgent.SelectedIndex = -1; }
                if (entPurchaseHdr.FK_SalesOrderHDRID != null)
                {
                    txtSalesOrder.Text = db.SalesOrderHDRs.Where(x => x.id == entPurchaseHdr.FK_SalesOrderHDRID).Select(x => x.VoucherNo).SingleOrDefault();
                    txtSalesOrder.Tag = entPurchaseHdr.FK_SalesOrderHDRID;
                }
                else
                {
                    txtSalesOrder.Text = "";
                    txtSalesOrder.Tag = null;
                }
                if (!entPurchaseHdr.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entPurchaseHdr.Cancelled.toBool())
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
                txtExRate.Value2 = entPurchaseHdr.ExRate.ToDecimal();
                txtDueDays.Value = entPurchaseHdr.DueDays.ToDecimal();
                txtPartyName.Text = entPurchaseHdr.PartysName;
                txtPartyVno.Text = entPurchaseHdr.PartysVno;
                txtRemarks.Text = entPurchaseHdr.Remarks;
                txtAddDiscAmount.Value = entPurchaseHdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entPurchaseHdr.AddnlDiscountPerc.ToDecimal();
                
                var CurrentDtl = (from pdtl in db.PurchaseDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_PurchaseHDRID == entPurchaseHdr.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                    if (col_OtherUnit.Visible)
                        x.pdtl.OtherUnit = aniHelper.GetQtyinOtherUnit(x.pdtl.FK_ProductID, x.pdtl.Qty, x.pdtl.FreeQty, x.pdtl.FK_UnitID);
                });
				foreach(var currDtl in CurrentDtl)
				{
                    ProductRates _srate = aniHelper.GetDefaultRate(db, currDtl.pdtl.FK_ProductID.toInt32(), currDtl.pdtl.FK_BatchID, currDtl.pdtl.FK_UnitID, currDtl.pdtl.FK_RateID);
                    if (_srate != null)
                    {
                        currDtl.pdtl.SalesRate = _srate.SalesRate / txtExRate.Value2;
                        currDtl.pdtl.SalesRateLC = _srate.SalesRate;
                    }
                    FillSalesRates(currDtl.pdtl);
				}
                entPurchaseDtls = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldPurchaseDtls = new List<PurchaseDTL>(entPurchaseDtls);
                entPurchaseAdjustments = db.PurchaseAdjustments.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
                entOldPurchaseAdjustments = new List<PurchaseAdjustment>(entPurchaseAdjustments);
                entPurchaseAnalysisDTLs = db.PurchaseAnalysisDTLs.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
                entOldPurchaseAnalysisDTLs = new List<PurchaseAnalysisDTL>(entPurchaseAnalysisDTLs);
                entPurchaseSalesDataMapping = db.PurchaseSalesDataMappings.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
                entOldPurchaseSalesDataMapping = new List<PurchaseSalesDataMapping>(entPurchaseSalesDataMapping);
                int hdrid = entPurchaseHdr.id;
              
                foreach (PurchaseDTL stkdtl in entPurchaseDtls)
                {
                    if (stkdtl.FK_ProductID != null)
                    {

                        stkdtl.SerialNumbers= SerialHelper.GetSerialNos(ENMVMTTransactionType.Purchase, stkdtl.FK_ProductID, hdrid, stkdtl.id);
                      
                        #region Filling Order Mapping DTL
                        entOrderPurchaseMappingsOld = db.OrderPurchaseMappings
                .Where(x => x.FK_PurchaseInvoiceHDRID == entPurchaseHdr.id).ToList();
                        OrderPurchaseMapping piOrderMapp = entOrderPurchaseMappingsOld
                            .Where(x => x.FK_PurchaseInvoiceHDRID == entPurchaseHdr.id && x.FK_PurchaseInvoiceDTLID == stkdtl.id).SingleOrDefault();
                        if (piOrderMapp != null)
                        {
                            stkdtl.PurchaseOrderHDRID = piOrderMapp.FK_PurchaseOrderHDRID;
                            stkdtl.PurchaseOrderDTLID = piOrderMapp.FK_PurchaseOrderDTLID;
                            bindPurchaseDtl.AllowNew = false;
                        }
                        #endregion
                        #region Filling Estimation Mapping DTL
                        entEstimationPurchaseMappingsOld = db.EstimationPurchaseMappings
                .Where(x => x.FK_PurchaseInvoiceHDRID == entPurchaseHdr.id).ToList();
                        EstimationPurchaseMapping esMapp = entEstimationPurchaseMappingsOld
                            .Where(x => x.FK_PurchaseInvoiceHDRID == entPurchaseHdr.id && x.FK_PurchaseInvoiceDTLID == stkdtl.id).SingleOrDefault();
                        if (esMapp != null)
                        {
                            stkdtl.PurchaseEstimationHDRID = esMapp.FK_PurchaseEstimationHDRID;
                            stkdtl.PurchaseEstimationDTLID = esMapp.FK_PurchaseEstimationDTLID;
                            bindPurchaseDtl.AllowNew = false;
                        }
                        #endregion
                        #region Filling Material Receipt Mapping DTL
                        entMaterialReceiptPIMappingOld = db.MaterialReceiptPurchaseMappings
                .Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
                        MaterialReceiptPurchaseMapping MrMapp = entMaterialReceiptPIMappingOld
                            .Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id && x.FK_PurchaseDTLID == stkdtl.id).SingleOrDefault();
                        if (MrMapp != null)
                        {
                            stkdtl.MaterialReceiptHDRID = MrMapp.FK_MaterialReceiptHDRID;
                            stkdtl.MaterialReceiptDTLID = MrMapp.FK_MaterialReceiptDTLID;
                            bindPurchaseDtl.AllowNew = false;
                        }
                        #endregion
                    }
                }
                entPurchasePayments = db.PurchasePayments.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
                entOldPurchasePayments = new List<PurchasePayment>(entPurchasePayments);
                var MRRes = (from dn in db.MaterialReceiptHDRs
                             join mapp in db.MaterialReceiptPurchaseMappings on dn.id equals mapp.FK_MaterialReceiptHDRID
                             where mapp.FK_PurchaseHDRID == purchaseHdrID
                             orderby dn.id
                             select dn.VoucherNo).Distinct().ToList();
                if (MRRes.Count > 0)
                {
                    string sMaterialReceipts = String.Join(",", MRRes);
                    btnMR.Text = sMaterialReceipts;
                    tooltip.ToolTipTitle = MessageKeys.MsgMR;
                    tooltip.SetToolTip(btnMR, sMaterialReceipts);
                }
                else
                {
                    btnMR.Text = MessageKeys.MsgMR;
                    tooltip.Tag = null;
                    tooltip.SetToolTip(btnMR, "");
                }
                var ESRes = (from es in db.PurchaseEstimationHDRs
                             join mapp in db.EstimationPurchaseMappings on es.id equals mapp.FK_PurchaseEstimationHDRID
                             where mapp.FK_PurchaseInvoiceHDRID == purchaseHdrID
                             orderby es.id
                             select es.VoucherNo).Distinct().ToList();
                if (ESRes.Count > 0)
                {
                    string sEstimations = String.Join(",", ESRes);
                    btnAgainstPE.Text = sEstimations;
                    tooltip.ToolTipTitle = MessageKeys.MsgEstimation;
                    tooltip.SetToolTip(btnAgainstPE, sEstimations);
                }
                else
                {
                    btnAgainstPE.Text = MessageKeys.MsgEstimation;
                    tooltip.Tag = null;
                    tooltip.SetToolTip(btnAgainstPE, "");
                }
                var ORDRes = (from ord in db.PurchaseOrderHDRs
                              join mapp in db.OrderPurchaseMappings on ord.id equals mapp.FK_PurchaseOrderHDRID
                              where mapp.FK_PurchaseInvoiceHDRID == purchaseHdrID
                              orderby ord.id
                              select ord.VoucherNo).Distinct().ToList();
                if (ORDRes.Count > 0)
                {
                    string sOrders = String.Join(",", ORDRes);
                    btnAgainstPO.Text = sOrders;
                    tooltip.ToolTipTitle = MessageKeys.MsgOrder;
                    tooltip.SetToolTip(btnAgainstPO, sOrders);
                }
                else
                {
                    btnAgainstPO.Text = MessageKeys.MsgOrder;
                    tooltip.Tag = null;
                    tooltip.SetToolTip(btnAgainstPO, "");
                }


                BindGrid();
                ReloadGridCombos();
                CalcTotalAdjustments();
                CalcNetTotal();
                LoadFullSerialNo();
                partialpaid();
            }
        }
        #endregion
        #region Private Methods
        private bool CheckDuplicate()
        {
            PurchaseDTL dtl = getCurrent();
            if (dtl != null)
            {
                var dups = entPurchaseDtls
                    .Where(x => x.FK_ProductID == dtl.FK_ProductID && (x.FK_BatchID ?? 0) == (dtl.FK_BatchID ?? 0))
                    .GroupBy(x => new { x.FK_ProductID, x.FK_BatchID })
                .Where(g => g.Count() > 1)
                .SelectMany(x => x);
                if (dups != null)
                {
                    PurchaseDTL dup = dups.Where(x => x.SlNo != dtl.SlNo).FirstOrDefault();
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
        private bool ValidateReferenceNo()
        {
            if (!GlobalFunctions.blnBlockDuplicateReferenceNoInPurchase) return true;
            if (txtPartyVno.Text.Trim() == string.Empty) return true;
            int iPartId = cmbParty.SelectedValue.ToInt32();
            if (db.PurchaseHDRs.Any(x => x.FK_CashAccountID == iPartId && x.PartysVno == txtPartyVno.Text && x.id != entPurchaseHdr.id))
            {
                errProvider.SetError(txtPartyVno, MessageKeys.MsgReferenceBillNoAlreadyExistForTheSupplier);
                return false;
            }
            return true;
        }
        private void ShowProfitPercAndMarkup(DataGridViewCellEventArgs e)
        {
            if (GlobalFunctions.blnProfitMarginAndMarkUpInPurchaseInvoice && !GlobalFunctions.blnBlockProfitmarginandmarkupinPurchaseInvoice)
            {
                pnlProfit.Visible = true;
                PurchaseDTL purchaseDTL = getCurrent();
                if (purchaseDTL != null)
                {
                    decimal PurchaseRate = 0;
                    decimal SalesRate = 0;
                    int productID = (int)purchaseDTL.FK_ProductID;
                    if (e == null && textbox.Text != "")
                    {
                        decimal tempprate = (textbox.Text.ToDecimal() * purchaseDTL.Qty.ToDecimal()) / txtExRate.Value2;
                        decimal specialdisc = purchaseDTL.SpcialDiscount.ToDecimal() / txtExRate.Value2;
                        decimal slabdsic = purchaseDTL.SlabDiscount.ToDecimal() / txtExRate.Value2;
                        decimal adddisc = purchaseDTL.AddnlDiscount.ToDecimal() / txtExRate.Value2;
                        decimal totalDisc = specialdisc + slabdsic + adddisc;
                        PurchaseRate = tempprate - totalDisc;  
                    }
                    else
                    {
                        PurchaseRate = purchaseDTL.TaxableAmount.ToDecimal() / txtExRate.Value2;
                    }

                    if (purchaseDTL.SalesRate != null)
                    {
                        SalesRate = (purchaseDTL.SalesRate.ToDecimal() * purchaseDTL.Qty.ToDecimal()) / txtExRate.Value2;
                    }
                    else
                    {
                        SalesRate = aniHelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.toInt32(), purchaseDTL.FK_BatchID, purchaseDTL.FK_UnitID, purchaseDTL.FK_RateID).SalesRate.ToDecimal() / txtExRate.Value2 * purchaseDTL.Qty.ToDecimal();
                    }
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
            if (!GlobalFunctions.blnPurchaseHistory) { return; }
            PurchaseDTL purchaseDTL = getCurrent();
            if (purchaseDTL != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)purchaseDTL.FK_ProductID;
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", productID));
                sqlParameters.Add(new SqlParameter("CashAccountID", GlobalFunctions.blnSupplierNameInPurchaseHistory ? 0 : cmbParty.SelectedValue.ToString2().ToInt32()));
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
                dtHistory = sqlHelper.ExecuteProcedure("SpPurchaseHistory", sqlParameters).Tables[0];
                if (dtHistory.Rows.Count > 0) 
                { 
                    pnlPurchaseHistory.Visible = true; 
                    //PositionHistory(e);
                }
                //colledger.Visible = GlobalFunctions.blnSupplierNameInPurchaseHistory;
                dgHistory.AutoGenerateColumns = false;
                bindHistory.DataSource = null;
                dgHistory.DataSource = null;
                bindHistory.DataSource = dtHistory;
                dgHistory.DataSource = bindHistory;
                dgHistory.ClearSelection();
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
            pnlPurchaseHistory.Location = DisplayPoint1;
        }
        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                PurchaseDTL invDTL = (PurchaseDTL)dvRow.DataBoundItem;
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

            entPurchaseAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53 && x.id != GlobalFunctions.iPurchaseReturnAccountID)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)    
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entAgents = db.Agents
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .OrderBy(x => x.Name).ToList();
            entAgents.Add(new Agent() { id = 0, Name = "None" });

            entPurchaseHdr = new PurchaseHDR();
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
            entPurchaseDtls = db.PurchaseDTLs.Where("1=2").ToList();
            entOldPurchaseDtls = new List<PurchaseDTL>(entPurchaseDtls);
            entPurchaseAdjustments = db.PurchaseAdjustments.Where("1=2").ToList();
            entOldPurchaseAdjustments = new List<PurchaseAdjustment>(entPurchaseAdjustments);
            entPurchaseAnalysisDTLs = db.PurchaseAnalysisDTLs.Where("1=2").ToList();
            entOldPurchaseAnalysisDTLs = new List<PurchaseAnalysisDTL>(entPurchaseAnalysisDTLs);
            entPurchaseSalesDataMapping = new List<PurchaseSalesDataMapping>();
            entOldPurchaseSalesDataMapping = new List<PurchaseSalesDataMapping>();
            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
            entPurchasePayments = new List<PurchasePayment>();
            entOldPurchasePayments = new List<PurchasePayment>();
            var entPartyNames = db.PurchaseHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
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
            objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
            objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
			objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
			objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
			objLib.fnFillCombo(ref cmbPurchaseType, entPurchaseType, "Description", "id");
            objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
        }
        private void CalcRowAmount()
        {
			PurchaseDTL purchaseDtl = new PurchaseDTL();
			purchaseDtl = getCurrent();
			TaxCalculations(purchaseDtl, dgDetails.CurrentCell);
        }
        private void CalculateAgentCommission()
        {
            if (AgentCommissionValuefromView == 0)
            {
                if (!NewRecord && entPurchaseHdr.FK_AgentCommissionVoucherHDRID != null)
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
                entPurchaseHdr = new PurchaseHDR();  
                cmbDepo.SelectedIndex = -1;
                cmbAgent.SelectedIndex = -1;
                lblNetTot.Value = 0;
                bindPurchaseDtl.AllowNew = true;
                lblTotQty.Value = 0;
                lblStatus.Visible=false;
                lblGross.Value = 0;
                lblTotQty.Value = 0;
                lblTotDiscount.Value = 0;
                lblTotalTax.Clear();
                txtTotalTax.Value = 0;
                lblNetTot.Value = 0;
                lblGrandTotal.Value = 0;
                lblRoundoff.Value = 0;
				txtTotalPayment.Value = 0;
				txtBalance.Value = 0;
                AgentCommissionValue = AgentCommissionValuefromView = PrevAgentCommissionPerc = 0;
                dtVoucherDate.Value = DateTime.Now;
                entVoucherHdr = new VoucherHDR();
                ApplyDefaultSettingstoCombos();
                CalcTotalAdjustments();
                ApplyLoginUserSettings();
                btnMR.Text = "MR";
                btnAgainstPE.Text = "Estimation";
                btnAgainstPO.Text = "Order";
                entPurchasePayments = new List<PurchasePayment>();
                entOldPurchasePayments = new List<PurchasePayment>();
                lblPartialOrFullPaid.Text = "";
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                pnlProfit.Visible = false;
                dtOldEstMappDTL = new DataTable();
                dtOldEstMappHDR = new DataTable();
                dtOldOrdMappDTL = new DataTable();
                dtOldOrdMappHDR = new DataTable();
                dtOldMRMappDTL = new DataTable();
                dtOldMRMappHDR = new DataTable();
                chkupdatepurchaserate.Checked = GlobalFunctions.blnUpdatePurchaseRatefromPurchaseInvoice;
                iNewDTLId = 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void partialpaid()
        {
            //Function used to show whether the voucher number is partial,full paid or no payment yet 
            if (lblStatus.Visible == true)
            {
                lblPartialOrFullPaid.Visible = false;
            }
            else
            {
                DataSet dsResult = new DataSet();
                sqlHelper = new SqlHelper();
                List<SqlParameter> sqlPrameters = new List<SqlParameter>();
                sqlPrameters.Add(new SqlParameter("Purchaseid", entPurchaseHdr.id.ToInt32()));
                dsResult = sqlHelper.ExecuteProcedure("SPPurchasePartialOrFullPaid", sqlPrameters);
                string str = dsResult.Tables[0].Rows[0][0].ToString();
                lblPartialOrFullPaid.Text = str;
                //lblProfit.Text = str;
                lblPartialOrFullPaid.Visible = true;
            }
        }
        private void ApplyLoginUserSettings()
        {
            cmbDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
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
            int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToString().ToInt32();
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Purchase, iPurchaseTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entPurchaseDtls.Count > 0)
            {
                lblGross.Value = entPurchaseDtls.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entPurchaseDtls.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                if (GlobalFunctions.blnMultiQtyColumnInTransactions)
                {
                    List<int?> unitIDs = entPurchaseDtls.Select(x => x.FK_UnitID).ToList();
                    List<ProductUnit> productUnits = db.ProductUnits.Where(x => unitIDs.Contains(x.id)).ToList();
                    decimal baseQty = (from dtl in entPurchaseDtls
                                       join pu in productUnits on dtl.FK_UnitID equals pu.id
                                       select (pu.Name == GlobalFunctions.strMultiUnitName ||
                                        pu.Name == GlobalFunctions.strMultiUnitName2) ? (dtl.Qty ?? 0) : (dtl.Qty ?? 0) / 16
                                       ).Sum();

                    lblTotQty.Value = aniHelper.GetMultiQty(baseQty).ToDecimal();
                }
                if (blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entPurchaseDtls.Sum(X => X.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entPurchaseDtls.Sum(x => x.SlabDiscount).ToDecimal() + entPurchaseDtls.Sum(x => x.AddnlDiscount).ToDecimal() + entPurchaseDtls.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entPurchaseDtls.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entPurchaseDtls.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entPurchaseDtls.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entPurchaseDtls.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entPurchaseDtls.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entPurchaseDtls.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entPurchaseDtls.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entPurchaseDtls.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entPurchaseDtls.Sum(x => x.IGSTAmount).ToDecimal();
                lblNetTot.Value = entPurchaseDtls.Sum(x => x.NetAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;
				CalcGrandTotal();
            }
        }
		private void CalcGrandTotal()
		{
			lblGrandTotal.Value = lblNetTot.Value + txtAdjustment.Value;
			if(GlobalFunctions.strRoundoffPurchases != "")
			{
				decimal dcBeforeRoundOff = lblGrandTotal.Value;
				lblGrandTotal.Value = Math2.Round(lblGrandTotal.Value, GlobalFunctions.strRoundoffPurchases.ToInt32());
				lblRoundoff.Value = dcBeforeRoundOff - lblGrandTotal.Value;
			}
			lblGrandTotal.Value = lblGrandTotal.Value + txtAdnlRoundoff.Value;
            txtLocalCurrency.Value = lblGrandTotal.Value * txtExRate.Value2;
            lblTotalBalance.Value = lblPreviousBalance.Value - lblCashPaid.Value + lblGrandTotal.Value;
            RecalculateAnalysis();
			CalcPaymentTotal();
            CalcTotalSales();
		}
		private void CalcPaymentTotal()
		{
			txtTotalPayment.Value = entPurchasePayments.Sum(x => x.Payment).ToDecimal();
			txtBalance.Value = lblGrandTotal.Value - txtTotalPayment.Value;
		}
        private void FillSalesRates(PurchaseDTL entpurchaseDTL)
        {
            if (entpurchaseDTL == null) { return; }
            decimal dcmExRate = txtExRate.Value2;
            int iProductID = entpurchaseDTL.FK_ProductID.ToInt32();
            atACCContextEntities db = atContext.CreateContext();
            decimal dcmUnitCF = 1;
            ProductUnit _productUnit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == entpurchaseDTL.FK_UnitID).SingleOrDefault();
            if (_productUnit != null)
            {
                dcmUnitCF = _productUnit.CF.ToDecimal();
            }
            List<int> _rateids = new List<int>() { 1, 2, 3, 4 };
            
            decimal? dcmMrp = db.ProductRates.Where(x => x.FK_ProductID == iProductID
              && x.FK_RateID == null && x.FK_BatchID == null
              && (entpurchaseDTL.FK_UnitID==null?(x.FK_UnitID == null):x.FK_UnitID== entpurchaseDTL.FK_UnitID)
              && x.isDefault == true).Select(x=>x.MRPRate).FirstOrDefault() / txtExRate.Value2;
            entpurchaseDTL.MRPRate = dcmMrp.ToDecimal();
            List<ProductRates> prates = db.ProductRates.Where(x => x.FK_ProductID == iProductID &&
            _rateids.Contains((int)x.FK_RateID) && x.FK_UnitID == null && x.isDefault == true
            ).ToList();
            if (prates != null)
            {
                ProductRates _prate1 = prates.Where(x => x.FK_RateID == 1).SingleOrDefault();
                ProductRates _prate2 = prates.Where(x => x.FK_RateID == 2).SingleOrDefault();
                ProductRates _prate3 = prates.Where(x => x.FK_RateID == 3).SingleOrDefault();
                ProductRates _prate4 = prates.Where(x => x.FK_RateID == 4).SingleOrDefault();
                if (_prate1 != null)
                {
                    entpurchaseDTL.SalesRate1 = (_prate1.SalesRate.ToDecimal() / (dcmExRate == 0 ? 1 : dcmExRate)) * dcmUnitCF;
                }
                if (_prate2 != null)
                {
                    entpurchaseDTL.SalesRate2 = (_prate2.SalesRate.ToDecimal() / (dcmExRate == 0 ? 1 : dcmExRate)) * dcmUnitCF;
                }
                if (_prate3 != null)
                {
                    entpurchaseDTL.SalesRate3 = (_prate3.SalesRate.ToDecimal() / (dcmExRate == 0 ? 1 : dcmExRate)) * dcmUnitCF;
                }
                if (_prate4 != null)
                {
                    entpurchaseDTL.SalesRate4 = (_prate4.SalesRate.ToDecimal() / (dcmExRate == 0 ? 1 : dcmExRate)) * dcmUnitCF;
                }
            }
        }        
        private void SelectProductRate()
        {
            PurchaseDTL purchaseDtl = (PurchaseDTL)dgDetails.CurrentRow.DataBoundItem;
            if (purchaseDtl != null)
            {
                purchaseDtl.Rate = aniHelper.SelectRateFromProduct(purchaseDtl, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32())) / txtExRate.Value2;
                purchaseDtl.SalesRateLC = aniHelper.SelectRateFromProduct(purchaseDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32())) ;
                purchaseDtl.SalesRate = purchaseDtl.SalesRateLC / txtExRate.Value2;
                purchaseDtl.InclusiveRate = purchaseDtl.Rate;
				if(purchaseDtl.Qty == null)
				{
					purchaseDtl.Qty = 1;
                    purchaseDtl.StickerQty = 1;
				}
                FillSalesRates(purchaseDtl);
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
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            PurchaseDTL purchaseDtl = getCurrent();
            if (purchaseDtl != null)
            {
                int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
                prdToolTip.RefreshDetails(purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_BatchID, purchaseDtl.FK_UnitID, purchaseDtl.FK_RateID,
                    purchaseDtl.UserType1, purchaseDtl.UserType2, purchaseDtl.UserType3, purchaseDtl.UserType4, NumberFormat, ENMVMTTransactionType.Purchase, iDepoID);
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
            txtDueDays.Format = NumberFormat;
            txtExRate.Format = ANICommon.ExRateFormat;

            txtAdjustment.Format = NumberFormat;
            lblTotDiscount.Format = NumberFormat;
            lblTotalTax.Format = NumberFormat;
            txtTotalTax.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblNetTot.Format = NumberFormat;
            txtAdnlRoundoff.Format = NumberFormat;
			txtTotalPayment.Format = NumberFormat;
			txtBalance.Format = NumberFormat;

            lblProfitValue.Format = NumberFormat;
            lblMarginValue.Format = NumberFormat;
            lblMarkupValue.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;

            btnNewSupplier.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Supplier).MenuVisible.Value;
            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseInvoice);
			blnUpdateSalesRate = GlobalFunctions.blnGenerateSalesRateFromPurchase;
            //if (GlobalFunctions.blnBatch)
            //{
            //    blnUpdateSalesRate = false;
            //}
            btnMultiRate.Visible = blnUpdateSalesRate;

            chkupdatepurchaserate.Visible = true;
            

            // grpSalesRate.Visible = blnUpdateSalesRate;

            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInPurchase;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInPurchase;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameInPurchase;
            lblSuppliersName.Visible = GlobalFunctions.blnPartyNameInPurchase;
            lblDueDaysCap.Visible = GlobalFunctions.blnDueDaysForPayables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;

            lblCurrencyCap.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRateCap.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;
            lblAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;
            cmbAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;

            atlblsubbranch.Visible = GlobalFunctions.blnSubDepo;
            cmbDepo.Visible = GlobalFunctions.blnSubDepo;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
            btnPostSales.Visible = GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice;
            txtLocalCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            atlblTot.Visible = !GlobalFunctions.blnMultiCurrency;

            if (GlobalFunctions.blnProjectAsJobCard)
            {
                btnAnalysis.Text= "Job Card";
            }
            if (GlobalFunctions.blnManpowerSupplyManagement)
                Text = Text.Replace("Purchase", "Acquisition");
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
            iDefaultPurchaseType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseType).Single().Value.toInt32();
            iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            entDefaultBank = db.Banks.Where(x => x.id == iDefaultBankAccount).SingleOrDefault();
            if (entDefaultBank == null)
            {
                iDefaultBankAccountID = 0;
                return;
            }
            iDefaultBankAccountID = entDefaultBank.FK_AccountID.ToInt32();
        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbPurchaseAccount.SelectedValue = iDefaultPurchaseAccount;
            cmbDepo.SelectedValue = iDefaultDepo;
            cmbPurchaseType.SelectedValue = iDefaultPurchaseType;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entPurchaseAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entPurchaseAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void CalcTotalSales()
        {
            if (GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
            {
                lblSalesTotal.Value = entPurchaseSalesDataMapping.Sum(x => x.Amount).ToDecimal();
                lblSalesProfit.Value = lblSalesTotal.Value - lblGross.Value;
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
                                     && chdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                     && EntityFunctions.TruncateTime(chdr.VoucherDate) == dtVoucherDate.Value.Date
                                     select cdtl.NetAmount).Sum().ToDecimal();
                lblTotalBalance.Value = lblPreviousBalance.Value - lblCashPaid.Value + lblGrandTotal.Value;
            }
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            decimal dcConvValue = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate));
            foreach (PurchaseDTL dtl in entPurchaseDtls) 
            {
                if (dtl.FK_ProductID != null)
                {
                    dtl.Rate = dcConvValue * dtl.Rate;
                    dtl.SalesRate = dcConvValue * dtl.SalesRate;
                    dtl.SalesRateLC = dcCurrentExRate * dtl.SalesRate;
                    dtl.MRPRate = dcConvValue * dtl.MRPRate;
                    dtl.InclusiveRate = dcConvValue * dtl.InclusiveRate;
                    dtl.Amount = dcConvValue * dtl.Amount;
                    dtl.TaxableAmount = dcConvValue * dtl.TaxableAmount;
                    dtl.SlabDiscount = dcConvValue * dtl.SlabDiscount;
                    dtl.SpcialDiscount = dcConvValue * dtl.SpcialDiscount;
                    dtl.AddnlDiscount = dcConvValue * dtl.AddnlDiscount;
                    dtl.ExciseAmount = dcConvValue * dtl.ExciseAmount;
                    dtl.Tax1Amount = dcConvValue * dtl.Tax1Amount;
                    dtl.Tax2Amount = dcConvValue * dtl.Tax2Amount;
                    dtl.Tax3Amount = dcConvValue * dtl.Tax3Amount;
                    dtl.AddnlTaxAmount = dcConvValue * dtl.AddnlTaxAmount;
                    dtl.VATAmount = dcConvValue * dtl.VATAmount;
                    dtl.CGSTAmount = dcConvValue * dtl.CGSTAmount;
                    dtl.SGSTAmount = dcConvValue * dtl.SGSTAmount;
                    dtl.IGSTAmount = dcConvValue * dtl.IGSTAmount;
                    dtl.NetAmount = dcConvValue * dtl.NetAmount;
                }
            }
            foreach (PurchaseAdjustment adj in entPurchaseAdjustments)
            {
                adj.Value = dcConvValue * adj.Value;
            }
            CalcTotalAdjustments();
            
            CalcNetTotal();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entPurchaseAnalysisDTLs.Count == 0)
            {
                entPurchaseAnalysisDTLs.Add(new PurchaseAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (PurchaseAnalysisDTL dtl in entPurchaseAnalysisDTLs)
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
            int hdrid = entPurchaseHdr.id;
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.Purchase);

            //UpdateReferenceBarcodeRates
            foreach (PurchaseDTL purchaseDtl in entPurchaseDtls)
            {
                if (purchaseDtl.FK_ProductID != null)
                {
                    aniHelper.UpdateReferenceBarcodeRates(hdrid, purchaseDtl.id, ENMVMTTransactionType.Purchase, true);
                }
            }
            #region Deleting Order Purchase Mapping
            entOrderPurchaseMappingsOld = db.OrderPurchaseMappings
             .Where(x => x.FK_PurchaseInvoiceHDRID == hdrid).ToList();
            // Deleting Old Order Mappings
            foreach (OrderPurchaseMapping mapp in entOrderPurchaseMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Purchase, hdrid);
            #region Deleting Estimation Purchase Mapping
            entEstimationPurchaseMappingsOld = db.EstimationPurchaseMappings
             .Where(x => x.FK_PurchaseInvoiceHDRID == hdrid).ToList();
            // Deleting Old Estimation Mappings
            foreach (EstimationPurchaseMapping mapp in entEstimationPurchaseMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting Material Receipt Mapping
            // Deleting Old Mappings
            foreach (MaterialReceiptPurchaseMapping mapp in entMaterialReceiptPIMappingOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            //List<ProductRates> _productRates = (from osdtl in db.PurchaseDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_PurchaseHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (PurchaseDTL purchaseDtl in entPurchaseDtls)
            {
				if(purchaseDtl.FK_ProductID != null)
				{
					db.PurchaseDTLs.DeleteObject(purchaseDtl);
					aniHelper.DeleteInventory(ref db, transType, entPurchaseHdr, purchaseDtl);
				}
            }
            foreach (PurchaseAdjustment purchaseAdj in entPurchaseAdjustments)
            {
                db.PurchaseAdjustments.DeleteObject(purchaseAdj);
            }
            foreach (PurchaseAnalysisDTL purchaseAnalysis in entPurchaseAnalysisDTLs)
            {
                db.PurchaseAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            foreach (PurchaseSalesDataMapping purchaseSalesData in entPurchaseSalesDataMapping)
            {
                db.PurchaseSalesDataMappings.DeleteObject(purchaseSalesData);
            }
            aniHelper.DeleteVoucher(entPurchaseHdr.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPurchaseHdr.FK_PaymentVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entPurchaseHdr.FK_AgentCommissionVoucherHDRID, ref db);
            foreach (PurchasePayment purchasePayment in entPurchasePayments)
            {
                db.PurchasePayments.DeleteObject(purchasePayment);
            }
            db.PurchaseHDRs.DeleteObject(entPurchaseHdr);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, entPurchaseHdr.id, ENMVMTTransactionType.Purchase);
            entPurchaseHdr.Cancelled = true;
            entPurchaseHdr.RecordStatus = false;
            //UpdateReferenceBarcodeRates
            foreach (PurchaseDTL purchaseDtl in entPurchaseDtls)
            {
                if (purchaseDtl.FK_ProductID != null)
                {
                    aniHelper.UpdateReferenceBarcodeRates(entPurchaseHdr.id, purchaseDtl.id, ENMVMTTransactionType.Purchase, true);
                }
            }
            foreach (PurchaseDTL purchaseDtl in entPurchaseDtls)
			{
				if(purchaseDtl.FK_ProductID != null)
				{
					aniHelper.DeleteInventory(ref db, transType, entPurchaseHdr, purchaseDtl);
				}
			}
            aniHelper.DeleteVoucher(entPurchaseHdr.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPurchaseHdr.FK_PaymentVoucherHDRID, ref db);
            aniHelper.DeleteVoucher(entPurchaseHdr.FK_AgentCommissionVoucherHDRID, ref db);
            int hdrid = entPurchaseHdr.id;
            #region Deleting Order Purchase Mapping
            entOrderPurchaseMappingsOld = db.OrderPurchaseMappings
             .Where(x => x.FK_PurchaseInvoiceHDRID == hdrid).ToList();
            // Deleting Old Order Mappings
            foreach (OrderPurchaseMapping mapp in entOrderPurchaseMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting Estimation Purchase Mapping
            entEstimationPurchaseMappingsOld = db.EstimationPurchaseMappings
             .Where(x => x.FK_PurchaseInvoiceHDRID == hdrid).ToList();
            // Deleting Old Estimation Mappings
            foreach (EstimationPurchaseMapping mapp in entEstimationPurchaseMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            #region Deleting Material Receipt Mapping
            // Deleting Old Mappings
            foreach (MaterialReceiptPurchaseMapping mapp in entMaterialReceiptPIMappingOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion

            db.ObjectStateManager.ChangeObjectState(entPurchaseHdr, System.Data.EntityState.Modified);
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
            int iProductID = 0;
            string sCode = dgDetails.CurrentCell.Value.ToString();
            if (db.Products.Any(x => x.Code == sCode))
            {
                iProductID = db.Products.Where(x => x.Code == textbox.Text).First().id;
                FillProductDetailsFromID(iProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iProductID);
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ProductID.Name].Value == null) { return; }
                iProductID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProductDetailsFromID(iProductID);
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
            if (entPurchaseDtls.Count > 0)
            {
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToChangeMultirateOfAllItems, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (PurchaseDTL salesDtl in entPurchaseDtls)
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
		private void SetFocus()
		{
			if(GlobalFunctions.blnSetFocusToGridPurchase)
			{
				dgDetails.Focus();
				dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Code.Name];
			}
			else
			{
                cmbParty.Focus();
			}
		}
        private void PurchaseHDRDataAssigning()
        {
            entPurchaseHdr.ContextID = iContextID;
            entPurchaseHdr.LocationID = GlobalFunctions.LoginLocationID;
            entPurchaseHdr.LoginUserID = GlobalFunctions.LoginUserID;
            entPurchaseHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entPurchaseHdr.VoucherNo = txtVoucherNo.Text;
            entPurchaseHdr.VoucherDate = dtVoucherDate.Value;
            entPurchaseHdr.Remarks = txtRemarks.Text;
            entPurchaseHdr.FK_DepoBranchID = cmbDepo.SelectedValue.ToString2().ToInt32();
            entPurchaseHdr.GrandTotal = lblGrandTotal.Value;
            entPurchaseHdr.AddnlRoundoff = txtAdnlRoundoff.Value;
            entPurchaseHdr.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            entPurchaseHdr.FK_PurchaseType = cmbPurchaseType.SelectedValue.ToString2().ToInt32();
            entPurchaseHdr.FK_PurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
            entPurchaseHdr.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
            entPurchaseHdr.ExRate = txtExRate.Value2;
            entPurchaseHdr.DueDays = txtDueDays.Value;
            entPurchaseHdr.PartysName = txtPartyName.Text;
            entPurchaseHdr.PartysVno = txtPartyVno.Text;
            entPurchaseHdr.AddnlDiscount = txtAddDiscAmount.Value;
            entPurchaseHdr.AddnlDiscountPerc = txtAddDiscPerc.Value;
            entPurchaseHdr.RecordStatus = false;
            entPurchaseHdr.PartyVoucherDate = dtPartyVoucherDate.Value;
            if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
            {
                entPurchaseHdr.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entPurchaseHdr.FK_AgentID = null;
            }
            if (txtSalesOrder.Tag != null)
            {
                entPurchaseHdr.FK_SalesOrderHDRID = txtSalesOrder.Tag.ToInt32();
            }
            else
            {
                entPurchaseHdr.FK_SalesOrderHDRID = null;
            }
        }
        private void UpdateSalesRate(PurchaseDTL purchaseDtl)
        {
            try
            {
                int iProductID = purchaseDtl.FK_ProductID.ToInt32();
                decimal dcmCF = 1;
                bool blnIsBaseUnit = true;
                decimal dcmSalesRate, dcmSalesRate1, dcmSalesRate2, dcmSalesRate3, dcmSalesRate4,dcmMRPRate;
                ProductUnit _productUnit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == purchaseDtl.FK_UnitID).SingleOrDefault();
                if (_productUnit != null)
                {
                    dcmCF = _productUnit.CF.ToDecimal();
                    blnIsBaseUnit = _productUnit.isBaseUnit.toInt32() == 1 ? true : false;
                }
                // Base Rates
                dcmSalesRate = purchaseDtl.SalesRate.ToDecimal() / dcmCF * txtExRate.Value2;
                dcmSalesRate1 = purchaseDtl.SalesRate1.ToDecimal() / dcmCF * txtExRate.Value2;
                dcmSalesRate2 = purchaseDtl.SalesRate2.ToDecimal() / dcmCF * txtExRate.Value2;
                dcmSalesRate3 = purchaseDtl.SalesRate3.ToDecimal() / dcmCF * txtExRate.Value2;
                dcmSalesRate4 = purchaseDtl.SalesRate4.ToDecimal() / dcmCF * txtExRate.Value2;
                dcmMRPRate = purchaseDtl.MRPRate.ToDecimal() / dcmCF * txtExRate.Value2;
                if (_productUnit != null)
                {
                    // Update Current Unit
                    ProductRates _prateCurrent = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == _productUnit.id && x.FK_RateID == null && x.FK_BatchID == null
                           && x.isDefault == true).SingleOrDefault();
                    if (_prateCurrent != null)
                    {
                        _prateCurrent.SalesRate = purchaseDtl.SalesRate * txtExRate.Value2;
                        _prateCurrent.MRPRate = dcmMRPRate * dcmCF;
                        db.ObjectStateManager.ChangeObjectState(_prateCurrent, System.Data.EntityState.Modified);
                    }
                }
                if (blnIsBaseUnit)
                {
                    ProductRates _prate = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == null
                      && x.isDefault == true && x.FK_BatchID  == null).SingleOrDefault();
                    if (_prate != null)
                    {
                        _prate.SalesRate = dcmSalesRate;
                        _prate.MRPRate = dcmMRPRate;
                        db.ObjectStateManager.ChangeObjectState(_prate, System.Data.EntityState.Modified);
                    }
                }
                if ((!GlobalFunctions.blnUnitWiseRate) || (GlobalFunctions.blnUnitWiseRate && blnIsBaseUnit))
                {
                    ProductRates defaultRate = aniHelper.GetDefaultRate(db, iProductID);
                    if (defaultRate != null)
                    {
                        defaultRate.SalesRate = dcmSalesRate;
                        defaultRate.MRPRate = dcmMRPRate;
                        db.ObjectStateManager.ChangeObjectState(defaultRate, System.Data.EntityState.Modified);
                    }
                }
                ProductRates _prate1 = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == 1
                  && x.isDefault == true).SingleOrDefault();
                if (_prate1 != null)
                {
                    _prate1.SalesRate = dcmSalesRate1;
                    db.ObjectStateManager.ChangeObjectState(_prate1, System.Data.EntityState.Modified);
                }
                ProductRates _prate2 = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == 2
                  && x.isDefault == true).SingleOrDefault();
                if (_prate2 != null)
                {
                    _prate2.SalesRate = dcmSalesRate2;
                    db.ObjectStateManager.ChangeObjectState(_prate2, System.Data.EntityState.Modified);
                }
                ProductRates _prate3 = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == 3
                  && x.isDefault == true).SingleOrDefault();
                if (_prate3 != null)
                {
                    _prate3.SalesRate = dcmSalesRate3;
                    db.ObjectStateManager.ChangeObjectState(_prate3, System.Data.EntityState.Modified);
                }
                ProductRates _prate4 = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == 4
                  && x.isDefault == true).SingleOrDefault();
                if (_prate4 != null)
                {
                    _prate4.SalesRate = dcmSalesRate4;
                    db.ObjectStateManager.ChangeObjectState(_prate4, System.Data.EntityState.Modified);
                }
                if (!GlobalFunctions.blnUnitWiseRate && _productUnit!=null)
                {
                        List<ProductRates> entProductRates = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_RateID == null
                          && x.FK_UnitID != null && x.FK_UnitID != _productUnit.id && x.isDefault == true).ToList();
                        if (entProductRates != null)
                        {
                            foreach (ProductRates _rate in entProductRates)
                            {
                                ProductUnit _punit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == _rate.FK_UnitID).SingleOrDefault();
                                if (_punit != null)
                                {
                                    decimal dcmUnitRate = dcmSalesRate * _punit.CF.ToDecimal();
                                    _rate.SalesRate = dcmUnitRate;
                                     _rate.MRPRate = dcmMRPRate * _punit.CF.ToDecimal();
                                db.ObjectStateManager.ChangeObjectState(_rate, System.Data.EntityState.Modified);
                                }
                            }
                        }
                }
             
            }
            catch(Exception)
            {
                MessageBox.Show("Salesrate Updation failed!");
                throw;
            }
        }
		//private void UpdateSalesRateOld(PurchaseDTL purchaseDtl)
		//{
  //          try
  //          {
  //              int BaseUnitID = db.ProductUnits.Where(x => x.id == purchaseDtl.FK_UnitID && x.isBaseUnit == 1).Select(x => x.id).SingleOrDefault().ToInt32();
  //              decimal CFValue = db.ProductUnits.Where(x => x.id == purchaseDtl.FK_UnitID).Select(x => x.CF).SingleOrDefault().ToDecimal();

  //              int GetBaseUnitID = (from pu in db.ProductUnits
  //                                   join p in db.Products on pu.FK_ProductID equals p.id
  //                                   where pu.FK_ProductID == purchaseDtl.FK_ProductID && pu.id == purchaseDtl.FK_UnitID
  //                                   && pu.isBaseUnit == 1
  //                                   select pu).Select(x => x.id).SingleOrDefault();

  //              decimal NewSalesRate = purchaseDtl.SalesRate.ToDecimal();

  //              ProductRates productRate = new ProductRates();
  //              if (purchaseDtl.FK_UnitID != null && purchaseDtl.FK_RateID == null && purchaseDtl.FK_BatchID == null)
  //              {
  //                  if (GlobalFunctions.blnUnitWiseRate && BaseUnitID == 0)
  //                  {
  //                      productRate = aniHelper.GetDefaultUnitRate(db, purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_UnitID);
  //                  }
  //                  else if (GlobalFunctions.blnUnitWiseRate && BaseUnitID != 0)
  //                  {
  //                      productRate = aniHelper.GetDefaultUnitRate(db, purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_UnitID);
  //                      productRate = aniHelper.GetDefaultRate(db, purchaseDtl.FK_ProductID.toInt32());
  //                  }
  //                  else if (GlobalFunctions.blnUnit && !GlobalFunctions.blnUnitWiseRate && BaseUnitID == 0)
  //                  {
  //                      productRate = aniHelper.GetDefaultUnitRate(db, purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_UnitID);
  //                      productRate = aniHelper.GetDefaultUnitRate(db, purchaseDtl.FK_ProductID.toInt32(), GetBaseUnitID);
  //                      productRate = aniHelper.GetDefaultRate(db, purchaseDtl.FK_ProductID.toInt32());
  //                      NewSalesRate = purchaseDtl.SalesRate.ToDecimal() / CFValue;
  //                  }
  //                  else if (GlobalFunctions.blnUnit && !GlobalFunctions.blnUnitWiseRate && BaseUnitID != 0)
  //                  {
  //                      productRate = aniHelper.GetDefaultUnitRate(db, purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_UnitID);
  //                      productRate = aniHelper.GetDefaultRate(db, purchaseDtl.FK_ProductID.toInt32());
  //                  }
  //              }
  //              else if (GlobalFunctions.blnBatch && purchaseDtl.FK_BatchID != null && purchaseDtl.FK_UnitID == null)
  //              {
  //                  productRate = aniHelper.GetDefaultBatchRate(db, purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_BatchID);
  //              }
  //              else if (GlobalFunctions.blnMultiRate && purchaseDtl.FK_RateID != null && purchaseDtl.FK_UnitID == null)
  //              {
  //                  productRate = aniHelper.GetDefaultMultiRate(db, purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_RateID);
  //              }
  //              //else if (purchaseDtl.FK_UnitID == null)
  //              //{
  //              //    productRate = aniHelper.GetDefaultRate(db, purchaseDtl.FK_ProductID.toInt32());
  //              //}
  //              if (productRate != null)
  //              {
  //                  productRate.SalesRate = NewSalesRate;
  //                  db.ObjectStateManager.ChangeObjectState(productRate, System.Data.EntityState.Modified);
  //              }
  //          }
  //          catch (Exception)
  //          {
  //              MessageBox.Show("Salesrate Updation failed!");
  //              throw;
  //          }
  //      }
        public void MakeTempData()
        {
            try
            {
                if (GlobalFunctions.blnDisableRecoveryOfUnsavedData) { return; }
                if (entPurchaseDtls != null && entPurchaseDtls.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    PurchaseSerialize _purchaseSerialize = new PurchaseSerialize();
                    PurchaseHDRDataAssigning();
                    _purchaseSerialize.entPurchaseHDR = entPurchaseHdr;
                    _purchaseSerialize.entPurchaseDTLs = entPurchaseDtls;
                    _purchaseSerialize.entPurchaseAdjustments = entPurchaseAdjustments;
                    _purchaseSerialize.entPurchaseAnalysisDTLs = entPurchaseAnalysisDTLs;
                    _purchaseSerialize.entPurchasePayments = entPurchasePayments;
                    _purchaseSerialize.VoucherNo = txtVoucherNo.Text;
                    _purchaseSerialize.VoucherDate = dtVoucherDate.Value;
                    _purchaseSerialize.Party = cmbParty.Text;
                    _serHelper.CreatePurchase(_purchaseSerialize);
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
            PurchaseSerialize _salesSerialize = new PurchaseSerialize();
            List<PurchaseSerialize> entPurchaseSerializes = _serHelper.ReadAllMissingPurchase();
            if (entPurchaseSerializes.Count > 0)
            {
                UnSavedPurchaseView _missing = new UnSavedPurchaseView(entPurchaseSerializes);
                if (_missing.ShowDialog() == DialogResult.OK)
                {
                    if (_missing.SelectedItem != null)
                    {
                        entPurchaseHdr = _missing.SelectedItem.entPurchaseHDR;
                        entPurchaseDtls = _missing.SelectedItem.entPurchaseDTLs;
                        entPurchaseAdjustments = _missing.SelectedItem.entPurchaseAdjustments;
                        entPurchaseAnalysisDTLs = _missing.SelectedItem.entPurchaseAnalysisDTLs;
                        entPurchasePayments = _missing.SelectedItem.entPurchasePayments;
                        BindGrid();
                    }
                }
            }
        }
        public void ExportPurchase()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Purchase files (*.pur)|*.pur";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entPurchaseDtls != null && entPurchaseDtls.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    PurchaseSerialize _purchaseSerialize = new PurchaseSerialize();
                    PurchaseHDRDataAssigning();
                    _purchaseSerialize.entPurchaseHDR = entPurchaseHdr;
                    _purchaseSerialize.entPurchaseDTLs = entPurchaseDtls;
                    _purchaseSerialize.entPurchaseAdjustments = entPurchaseAdjustments;
                    _purchaseSerialize.entPurchaseAnalysisDTLs = entPurchaseAnalysisDTLs;
                    _purchaseSerialize.entPurchasePayments = entPurchasePayments;
                    _purchaseSerialize.VoucherNo = txtVoucherNo.Text;
                    _purchaseSerialize.VoucherDate = dtVoucherDate.Value;
                    _purchaseSerialize.Party = cmbParty.Text;
                    _serHelper.ExportPurchase(_purchaseSerialize, svDlg.FileName);
                }
            }
        }
        public void ImportPurchase()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Purchase files (*.pur)|*.pur";
            if (opnDlg.ShowDialog() == DialogResult.OK)
            {
                PurchaseSerialize _purchaseSerialize = new PurchaseSerialize();
                _purchaseSerialize = _serHelper.ImportPurchase(opnDlg.FileName);
                if (_purchaseSerialize != null)
                {
                    entPurchaseHdr = _purchaseSerialize.entPurchaseHDR;
                    entPurchaseDtls = _purchaseSerialize.entPurchaseDTLs;
                    entPurchaseAdjustments = _purchaseSerialize.entPurchaseAdjustments;
                    entPurchaseAnalysisDTLs = _purchaseSerialize.entPurchaseAnalysisDTLs;
                    entPurchasePayments = _purchaseSerialize.entPurchasePayments;
                    entPurchaseHdr.id = 0;
                    foreach (PurchaseDTL dtl in entPurchaseDtls)
                    {
                        dtl.id = 0;
                        dtl.FK_PurchaseHDRID = 0;
                    }
                    foreach (PurchaseAdjustment dtl in entPurchaseAdjustments)
                    {
                        dtl.id = 0;
                        dtl.FK_PurchaseHDRID = 0;
                    }
                    foreach (PurchaseAnalysisDTL dtl in entPurchaseAnalysisDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_PurchaseHDRID = 0;
                    }
                    foreach (PurchasePayment pay in entPurchasePayments)
                    {
                        pay.id = 0;
                        pay.FK_PurchaseHDRID = 0;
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
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartySupplierMustBeSelected);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entPurchaseDtls != null && entPurchaseDtls.Where(x => x.FK_ProductID != null).ToList().Count > 0)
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
                        MessageBox.Show(MessageKeys.MsgEmailAddressOfPartyOrSupplierMustBeSet);
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sPath = Application.StartupPath + "\\Temp\\Purchase_" + txtVoucherNo.Text + ".pur";
                    string sExportPath = Application.StartupPath + "\\Temp\\Purchase_" + txtVoucherNo.Text + ".pdf";
                    PurchaseSerialize _purchaseSerialize = new PurchaseSerialize();
                    PurchaseHDRDataAssigning();
                    _purchaseSerialize.entPurchaseHDR = entPurchaseHdr;
                    _purchaseSerialize.entPurchaseDTLs = entPurchaseDtls;
                    _purchaseSerialize.entPurchaseAdjustments = entPurchaseAdjustments;
                    _purchaseSerialize.entPurchaseAnalysisDTLs = entPurchaseAnalysisDTLs;
                    _purchaseSerialize.entPurchasePayments = entPurchasePayments;
                    _purchaseSerialize.VoucherNo = txtVoucherNo.Text;
                    _purchaseSerialize.VoucherDate = dtVoucherDate.Value;
                    _purchaseSerialize.Party = cmbParty.Text;
                    _serHelper.ExportPurchase(_purchaseSerialize, sPath);
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    _mailHelper.sSubject = "Purchase Invoice Voucher No: " + txtVoucherNo.Text;

                    sBody = atLocalSettings.Default.PurchaseEmailTemplate;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@CompanyAddress", GlobalFunctions.sCompanyAddress)
                    .Replace("@CompanyName", GlobalFunctions.sCompanyName)
                    .Replace("@CompanyEmail", GlobalFunctions.sCompanyEmail)
                    .Replace("@CompanyMobile", GlobalFunctions.sCompanyMobile)
                    .Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@GrandTotal", lblGrandTotal.Value.ToString(NumberFormat));

                    _mailHelper.sBody = sBody;
                    if (GlobalFunctions.blnConfirmationForEmail)
                    {
                        EmailConfirmationView emailConfirm = new EmailConfirmationView(_mailHelper.sSubject, _mailHelper.sBody);
                        if (emailConfirm.ShowDialog() == DialogResult.OK)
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
                    if (entPurchaseHdr.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.PrintOut(MessageKeys.MsgPurchaseInvoice, entPurchaseHdr.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), true, sExportPath);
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
        private void ShowPurchaseSalesData()
        {
            PurchaseDTL purchaseDTL = getCurrent();
            if(purchaseDTL != null)
            {
                if(purchaseDTL.id == 0)
                {
                    iNewDTLId--;
                    purchaseDTL.id = iNewDTLId;
                }
                List<PurchaseSalesDataMapping> purchaseSalesDatas = entPurchaseSalesDataMapping
                    .Where(x => x.FK_PurchaseDTLID == purchaseDTL.id)
                    .OrderBy(x=> x.SlNo).ToList();
                if (purchaseSalesDatas == null) purchaseSalesDatas = new List<PurchaseSalesDataMapping>();
                 PurchaseSalesDataMappingView view = new PurchaseSalesDataMappingView(db, purchaseDTL, purchaseSalesDatas, NumberFormat, sQtyFormat);
                if (view.ShowDialog() == DialogResult.OK)
                {
                    entPurchaseSalesDataMapping.RemoveAll(x => x.FK_PurchaseDTLID == purchaseDTL.id);
                    int iSlNo = 0;
                    purchaseSalesDatas.ForEach(x =>
                    {
                        x.FK_PurchaseDTLID = purchaseDTL.id;
                        x.SlNo = ++iSlNo;
                    });
                    entPurchaseSalesDataMapping.AddRange(purchaseSalesDatas);
                    CalcTotalSales();
                }
            }
        }
        private void ShowPurchaseSalesDataValidation()
        {
            PurchaseSalesDataValidationView view = new PurchaseSalesDataValidationView(entPurchaseDtls, entPurchaseSalesDataMapping, NumberFormat);
            view.ShowDialog();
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
        private void FindPurchaseItem()
        {
            try
            {
                PurchaseSearchView frm = new PurchaseSearchView(entPurchaseDtls);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.selectedItem != null)
                    {
                        int _selectedIndex = entPurchaseDtls.IndexOf(frm.selectedItem);
                        if (_selectedIndex != -1)
                        {
                            bindPurchaseDtl.Position = _selectedIndex;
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
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if(!bindPurchaseDtl.AllowNew) { return; }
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
        private PurchaseDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    PurchaseDTL purchaseDtl = (PurchaseDTL)dgDetails.CurrentRow.DataBoundItem;
                    return purchaseDtl;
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
                bindPurchaseDtl.DataSource = entPurchaseDtls;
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
                entPurchaseDtls = db.PurchaseDTLs.Where("1=2").ToList();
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
                colStickerQty.Visible = GlobalFunctions.blnStickerQtyInPurchase;
                col_SalesRate.Visible = GlobalFunctions.blnGenerateSalesRateFromPurchase;
                col_SalesRateLC.Visible = GlobalFunctions.blnGenerateSalesRateFromPurchase 
                    && GlobalFunctions.blnMultiCurrency;
                colDisc2.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;
                colDisc2Percentage.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;

                col_Tax1Amount.HeaderText=GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %" ;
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
				col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInPurchase;
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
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
                col_his_LCRate.Visible = GlobalFunctions.blnMultiCurrency;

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
                colStickerQty.DefaultCellStyle.Format = sQtyFormat;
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
                col_SlabDiscPerc.DefaultCellStyle.Format = NumberFormat;
                col_SalesRate.DefaultCellStyle.Format = NumberFormat;
                col_SalesRateLC.DefaultCellStyle.Format = NumberFormat;

                colDisc2.DefaultCellStyle.Format = NumberFormat;
                colDisc2Percentage.DefaultCellStyle.Format = NumberFormat;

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
                
                lblNetTot.Format = NumberFormat;
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;
                txtLocalCurrency.Format = NumberFormat;

            }
            catch (Exception)
            {

                throw;
            }

        }
        private void ShowNewBatch(string BatchName)
        {
            PurchaseDTL purchaseDtl = getCurrent();
            if (purchaseDtl != null)
            {
                int iProductID = purchaseDtl.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, purchaseDtl.FK_ProductID.toInt32(), BatchName);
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
            PurchaseDTL purchaseDtl = getCurrent();
            if (purchaseDtl != null)
            {
                int iProductID = purchaseDtl.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, purchaseDtl.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
        private void FillProductDetailsFromID(int _ProductID)
        {
            PurchaseDTL purchaseDTL = getCurrent();
			if(purchaseDTL != null)
            {
                if (iBillMultirate != 0)
                {
                    purchaseDTL.FK_RateID = iBillMultirate;
                }
				aniHelper.FillProductDetailsFromID(_ProductID, purchaseDTL, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
				purchaseDTL.Rate /= txtExRate.Value2;
				purchaseDTL.InclusiveRate /= txtExRate.Value2;
                purchaseDTL.SalesRateLC = purchaseDTL.SalesRate;
                purchaseDTL.SalesRate /= txtExRate.Value2;
				purchaseDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
				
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
                PurchaseDTL purchaseDtl = getCurrent();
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
                purchaseDtl.StickerQty = 1;
                purchaseDtl.Rate = prate.PurchaseRate;
                purchaseDtl.InclusiveRate = purchaseDtl.Rate;
                purchaseDtl.SalesRate = purchaseDtl.SalesRateLC = prate.SalesRate;
                purchaseDtl.iBarcode = iBarcodeID;
                LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);

                purchaseDtl.Rate /=  txtExRate.Value2;
				purchaseDtl.InclusiveRate /=  txtExRate.Value2;
				purchaseDtl.SalesRate /=  txtExRate.Value2;

				purchaseDtl.AddnlDiscPerc = txtAddDiscPerc.Value;
                FillSalesRates(purchaseDtl);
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
            else if(SerialHelper.isSerialNoBarcode(sBarcodeID,ENMVMTTransactionType.Purchase,out serialString,out iSerialProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iSerialProductID.ToInt32();
                FillProductDetailsFromID(iSerialProductID.ToInt32());
                LoadGridCombosRowWise(dgDetails.CurrentRow, iSerialProductID.ToInt32());
                IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
                if(_invDtl!=null)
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
                this.Text = MessageKeys.MsgPurchaseInvoice;
                entAdjustmentAccounts = db.AccountLedgers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.LedgerName).ToList();
                entAddorLess = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AddorLess).ToList();
                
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
				SetFocus();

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
                if (entPurchaseDtls.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepo.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbPurchaseType.SelectedValue == null) { errProvider.SetError(cmbPurchaseType,MessageKeys.MsgPurchaseTypeMustBeSelected); cmbPurchaseType.Focus(); return false; }
                if (cmbPurchaseAccount.SelectedValue == null) { errProvider.SetError(cmbPurchaseAccount, MessageKeys.MsgPurchaseAccountMustBeSelected); cmbPurchaseAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                if (!ValidateReferenceNo()) { return false; }
                if(GlobalFunctions.blnProjectAsJobCard && entPurchaseAnalysisDTLs.Count == 0)
                {
                    errProvider.SetError(btnAnalysis, "Job Card must be selected");
                    btnAnalysis_Click(null, null);
                }
                bool isRefernceFound = false;
                if (!NewRecord && !ANICommon.ValidateReferences(sqlHelper, ENMVMTTransactionType.Purchase, entPurchaseHdr.id, out isRefernceFound))
                    return false;
                if (!NewRecord && isRefernceFound && entPurchaseHdr.FK_CashAccountID != cmbParty.SelectedValue.ToInt32())
                {
                    atMessageBox.Show("Reference exists, Party cannot be changed"); return false;
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    PurchaseDTL purchasedtl = (PurchaseDTL)drow.DataBoundItem;
                    if (purchasedtl != null && purchasedtl.FK_ProductID != null)
                    {
                        if (purchasedtl.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (purchasedtl.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        
                        if (purchasedtl.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((purchasedtl.Qty.ToDecimal() + purchasedtl.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }

                        try
                        {
                            aniHelper.ValidateSalesRate(db, purchasedtl, txtExRate.Value2, true);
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
                    }
                }

                List<String> RefVouchers = (from pimrmapp in db.PurchaseMaterialReceiptMappings
                                            join mr in db.MaterialReceiptHDRs on pimrmapp.FK_MaterialReceiptHDRID equals mr.id
                                            where pimrmapp.FK_PurchaseHDRID == entPurchaseHdr.id
                                            select mr.VoucherNo).Distinct().ToList();
                if (RefVouchers.Count > 0)
                {
                    string sMsg = "This invoice has references to following Material Receipts, You must update these vouchers too. Do you want to continue?";
                    sMsg += Environment.NewLine;
                    sMsg += Environment.NewLine;
                    foreach (string s in RefVouchers)
                    {
                        sMsg += s + ", ";
                    }
                    sMsg = sMsg.Substring(0, sMsg.Length - 2);
                    if (atMessageBox.Show(sMsg, MessageBoxButtons.YesNo) == DialogResult.No)
                        return false;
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
                if (cmbAgent.Text != string.Empty && cmbAgent.SelectedValue.ToInt32() != 0 && GlobalFunctions.blnAgentCommissionInPurchaseInvoice)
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
                    entPurchaseHdr.Sanctioned = true;
                    PostVoucher();
                    entPurchaseHdr.FK_VoucherHdrID = entVoucherHdr.id;
                    if (entPurchasePayments.Count() > 0)
                    {
                        entPurchaseHdr.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
                    }
                    if (AgentCommissionValue != 0)
                    {
                        entPurchaseHdr.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
                    }
                }
                else
                {
                    entPurchaseHdr.Sanctioned = false;
                    if (entPurchaseHdr.FK_VoucherHdrID != null && entPurchaseHdr.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entPurchaseHdr.FK_VoucherHdrID, ref db);
                        entPurchaseHdr.FK_VoucherHdrID = null;
                    }
                    if (entPurchaseHdr.FK_PaymentVoucherHDRID != null && entPurchaseHdr.FK_PaymentVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entPurchaseHdr.FK_PaymentVoucherHDRID, ref db);
                        entPurchaseHdr.FK_PaymentVoucherHDRID = null;
                    }
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                PurchaseHDRDataAssigning();
                if (NewRecord)
                {
                    db.PurchaseHDRs.AddObject(entPurchaseHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPurchaseHdr, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldPurchaseDtls.Select(x => new { id = x.id });
                var a2 = entPurchaseDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    PurchaseDTL delItem = entOldPurchaseDtls.Where(x => x.id == deletedItem.id).First();
                    //int? productRateID = delItem.FK_ProductRateID;
                    //ProductRates rates = db.ProductRates.Where(x => x.id == productRateID).Single();
                    //db.ProductRates.DeleteObject(rates);
                    db.PurchaseDTLs.DeleteObject(delItem);
                    entPurchaseDtls.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entPurchaseHdr, delItem);
                    aniHelper.UpdateReferenceBarcodeRates(entPurchaseHdr.id, delItem.id, ENMVMTTransactionType.Purchase, true);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldPurchaseAdjustments.Select(x => new { id = x.id });
                var ad2 = entPurchaseAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    PurchaseAdjustment addelItem = entOldPurchaseAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.PurchaseAdjustments.DeleteObject(addelItem);
                    entPurchaseAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldPurchaseAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entPurchaseAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    PurchaseAnalysisDTL andelItem = entOldPurchaseAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.PurchaseAnalysisDTLs.DeleteObject(andelItem);
                    entPurchaseAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Removing Deleted Payments
                var p1 = entOldPurchasePayments.Select(x => new { id = x.id });
                var p2 = entPurchasePayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    PurchasePayment delItPay = entOldPurchasePayments.Where(x => x.id == deletedItem.id).First();
                    db.PurchasePayments.DeleteObject(delItPay);
                }
                #endregion
                
				#region Adding or Updating PurchaseDtls
				foreach(PurchaseDTL purchaseDtl in bindPurchaseDtl.List)
				{
					if(purchaseDtl.FK_ProductID != null)
					{
						purchaseDtl.FK_PurchaseHDRID = entPurchaseHdr.id;
						purchaseDtl.ContextID = iContextID;
						purchaseDtl.LocationID = GlobalFunctions.LoginLocationID;
						purchaseDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (purchaseDtl.FK_RateID == 0)
                        {
                            purchaseDtl.FK_RateID = null;
                        }
                        if (purchaseDtl.FK_BatchID == 0)
                        {
                            purchaseDtl.FK_BatchID = null;
                        }
						if(db.PurchaseDTLs.Where(x => x.id == purchaseDtl.id).ToList().Count == 0)
						{
							db.PurchaseDTLs.AddObject(purchaseDtl);
							aniHelper.SaveInventory(ref db, transType, entPurchaseHdr, purchaseDtl);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(purchaseDtl, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entPurchaseHdr, purchaseDtl);
						}
						if(blnUpdateSalesRate) { UpdateSalesRate(purchaseDtl); }
					}
				}
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entPurchaseDtls.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID=entPurchaseHdr.id,
                        TransactionDTLID=x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    foreach (PurchaseDTL PurchaseDTL in bindPurchaseDtl.List)
                    {
                        if (PurchaseDTL.FK_ProductID != null && PurchaseDTL.MaterialReceiptDTLID == null)
                        {
                            SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.Purchase);
                        }
                    }
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (PurchaseAdjustment adjustmentDtl in entPurchaseAdjustments)
                {
                        adjustmentDtl.FK_PurchaseHDRID = entPurchaseHdr.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.PurchaseAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.PurchaseAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (PurchaseAnalysisDTL anlysisdtl in entPurchaseAnalysisDTLs)
                {
                    anlysisdtl.FK_PurchaseHDRID = entPurchaseHdr.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.PurchaseAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.PurchaseAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating Payments
                foreach (PurchasePayment purchasePayment in entPurchasePayments)
                {
                    if (purchasePayment.Payment != 0)
                    {
                        purchasePayment.FK_PurchaseHDRID = entPurchaseHdr.id;
                        if (purchasePayment.FK_MVInstrumentTypeID == 0)
                        {
                            purchasePayment.FK_MVInstrumentTypeID = null;
                        }
                        if (db.PurchasePayments.Where(x => x.id == purchasePayment.id).ToList().Count == 0)
                        {
                            db.PurchasePayments.AddObject(purchasePayment);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(purchasePayment, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Removing Grid Items of PurchaseSalesData
                if (GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                {
                    var ap1 = entOldPurchaseSalesDataMapping.Select(x => new { id = x.id });
                    var ap2 = entPurchaseSalesDataMapping.Select(y => new { id = y.id });
                    var apdeletedItems = ap1.Except(ap2);
                    foreach (var andeletedItem in apdeletedItems)
                    {
                        PurchaseSalesDataMapping andelItem = entOldPurchaseSalesDataMapping.Where(x => x.id == andeletedItem.id).First();
                        db.PurchaseSalesDataMappings.DeleteObject(andelItem);
                        entPurchaseSalesDataMapping.Remove(andelItem);
                    }
                }
                #endregion
                #region Adding or Updating of PurchaseSalesData
                if (GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                {
                    foreach (PurchaseSalesDataMapping psd in entPurchaseSalesDataMapping)
                    {
                        if (psd.FK_AccountID != null)
                        {
                            psd.FK_PurchaseHDRID = entPurchaseHdr.id;
                            psd.ContextID = iContextID;
                            psd.LocationID = GlobalFunctions.LoginLocationID;
                            psd.LoginUserID = GlobalFunctions.LoginUserID;
                            if (db.PurchaseSalesDataMappings.Where(x => x.id == psd.id).ToList().Count == 0)
                            {
                                db.PurchaseSalesDataMappings.AddObject(psd);
                            }
                            else
                            {
                                db.ObjectStateManager.ChangeObjectState(psd, System.Data.EntityState.Modified);
                            }
                        }
                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.Purchase, entPurchaseHdr.id);
                }
                #endregion
                db.SaveChanges();
                

                db = atContext.CreateContext();
                #region Adding or Updating PurchaseOrder Mapping
                entOrderPurchaseMappingsOld = db.OrderPurchaseMappings
                 .Where(x => x.FK_PurchaseInvoiceHDRID == entPurchaseHdr.id).ToList();
                // Deleting Old Mappings
                foreach (OrderPurchaseMapping mapp in entOrderPurchaseMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (PurchaseDTL PurchaseDTL in bindPurchaseDtl.List)
                {
                    if (PurchaseDTL.FK_ProductID != null && PurchaseDTL.PurchaseOrderDTLID!=null)
                    {
                        OrderPurchaseMapping NewMapp = new OrderPurchaseMapping();
                        NewMapp.FK_PurchaseOrderHDRID = PurchaseDTL.PurchaseOrderHDRID;
                        NewMapp.FK_PurchaseOrderDTLID = PurchaseDTL.PurchaseOrderDTLID;
                        NewMapp.FK_PurchaseInvoiceHDRID = entPurchaseHdr.id;
                        NewMapp.FK_PurchaseInvoiceDTLID = PurchaseDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.OrderPurchaseMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                #region Adding or Updating PurchaseEstimation Mapping
                entEstimationPurchaseMappingsOld = db.EstimationPurchaseMappings
                 .Where(x => x.FK_PurchaseInvoiceHDRID == entPurchaseHdr.id).ToList();
                // Deleting Old Mappings
                foreach (EstimationPurchaseMapping mapp in entEstimationPurchaseMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (PurchaseDTL PurchaseDTL in bindPurchaseDtl.List)
                {
                    if (PurchaseDTL.FK_ProductID != null && PurchaseDTL.PurchaseEstimationDTLID!=null)
                    {
                        EstimationPurchaseMapping NewMapp = new EstimationPurchaseMapping();
                        NewMapp.FK_PurchaseEstimationHDRID = PurchaseDTL.PurchaseEstimationHDRID;
                        NewMapp.FK_PurchaseEstimationDTLID = PurchaseDTL.PurchaseEstimationDTLID;
                        NewMapp.FK_PurchaseInvoiceHDRID = entPurchaseHdr.id;
                        NewMapp.FK_PurchaseInvoiceDTLID = PurchaseDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.EstimationPurchaseMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                #region Adding or Updating Material Receipt Mapping
                entMaterialReceiptPIMappingOld = db.MaterialReceiptPurchaseMappings
                 .Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
                // Deleting Old Mappings
                foreach (MaterialReceiptPurchaseMapping mapp in entMaterialReceiptPIMappingOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (PurchaseDTL PurchaseDTL in bindPurchaseDtl.List)
                {
                    if (PurchaseDTL.FK_ProductID != null && PurchaseDTL.MaterialReceiptDTLID != null)
                    {
                        MaterialReceiptPurchaseMapping NewMapp = new MaterialReceiptPurchaseMapping();
                        NewMapp.FK_MaterialReceiptHDRID = PurchaseDTL.MaterialReceiptHDRID;
                        NewMapp.FK_MaterialReceiptDTLID = PurchaseDTL.MaterialReceiptDTLID;
                        NewMapp.FK_PurchaseHDRID = entPurchaseHdr.id;
                        NewMapp.FK_PurchaseDTLID = PurchaseDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.MaterialReceiptPurchaseMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                _strPurchaseID = entPurchaseHdr.id.ToString();
                db.SaveChanges(); // Save Changes For Mappings
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
                    //aniHelper.RevertPreviousQty(ref db, iContextID, entPurchaseHdr.id, ENMVMTTransactionType.Purchase);
                    foreach (PurchaseDTL pdtl in entOldPurchaseDtls)
                    {
                        aniHelper.RevertCurrentPreviousQty(ref db, iContextID, entPurchaseHdr.id, pdtl.id, ENMVMTTransactionType.Purchase);
                    }
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entPurchaseHdr.id, deletedItem.id, ENMVMTTransactionType.Purchase);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Purchase, entPurchaseHdr.id);
                int i = 1;
                foreach (PurchaseDTL purchaseDtl in bindPurchaseDtl.List)
                {
                    if (purchaseDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)purchaseDtl;
                        aniHelper.CreateNewBarcode(i, ref db, entPurchaseHdr, inventoryDtl, ENMVMTTransactionType.Purchase);


                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                if (GlobalFunctions.blnPrintBarcodeLabelsPurchase)
                {
                    try
                    {
                        BarcodeClick();
                    }
                    catch (Exception ex)
                    {
                        atMessageBox.Show(ex);
                    }
                }
                _serHelper.DeleteAllTemp("pur");
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("PURCHASE"); }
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
					if(updEx.InnerException.Message.Contains("UC_VoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbPurchaseType.SelectedValue.ToInt32();
                            PurchaseHDR _Purchase = db.PurchaseHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_PurchaseType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType =(int)ENMVMTTransactionType.Purchase;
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
                //partialpaid();
               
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
                entWAC = db.WacHDRs.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).SingleOrDefault();
                if (entWAC != null)
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistCouldNotBeDeleted + " ( " + MessageKeys.MsgWACVoucherNo + " : " + entWAC.VoucherNo + " )");
                    return false;
                }
                else
                {
                    if (GlobalFunctions.blnVoucherCancelling)
                    {
                        CancelInvoice();
                    }
                    else
                    {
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
        private bool PurchaseInvoiceView_atBarcodePrint(object source)
        {
            if (entPurchaseHdr.id == 0) 
            {
                atMessageBox.Show(MessageKeys.MsgSaveTransactionBeforePrintBarcode);
                return false;
            }
            BarcodeHelper barcodeHelper = new BarcodeHelper();
            List<InventoryDTL2> inventoryDTL = new List<InventoryDTL2>();
            entPurchaseDtls.ForEach(x =>
            {
                InventoryDTL2 inventoryDTL2 = new InventoryDTL2();
                x.CopyTo(inventoryDTL2, true);
                inventoryDTL.Add(inventoryDTL2);
            });
            return barcodeHelper.PrintBarcode(ref db, inventoryDTL,entPurchaseHdr.id,ENMVBarcodeTransactions.PurchaseInvoice);
            
        }
		private bool PurchaseInvoiceView_atPrint(object source)
		{
			if(cmbPurchaseType.SelectedValue == null)
			{
				errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected);
				return false;
			}
			if(entPurchaseHdr.id == 0)
			{
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
			}
			PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
			printInvoice.PrintOut("Purchase Invoice", entPurchaseHdr.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
			return true;
		}
		private void PurchaseInvoiceView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
            ApplyLoginUserSettings();
		}
		private void PurchaseInvoiceView_FormClosing(object sender, FormClosingEventArgs e)
		{
			_serHelper.DeleteAllTemp("pur");
            
            GlobalFunctions.SetGlobalSettings(ENANISettings.UpdatePurchaseRatefromPurchaseInvoice, chkupdatepurchaserate.Checked);

        }
		private void PurchaseInvoiceView_Shown(object sender, EventArgs e)
		{
			SetFocus();
            ReadMissingData();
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
                        if (dgDetails.CurrentCell.OwningColumn.Name == col_ItemNote.Name)
                        {
                            textbox.Multiline = true;
                        }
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entPurchaseHdr.id, ENMVMTTransactionType.Purchase);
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
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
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
                // Will Consider Later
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
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnPurchaseInvoice))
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
                    PurchaseDTL purDTL = getCurrent();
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
            {
                if (e.KeyChar.IsNotValidSearchChar()) { return; }
                if (e.Handled) { return; }

                e.Handled = true;
                dgDetails.NotifyCurrentCellDirty(true);

                int _SelectedProduct;
                int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Purchase, ENMVMTTransactionType.Purchase, null, iDepoID);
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
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_ProductName.Name];
                        SelectProductRate();
                        ANICommon.ShowSerialNumbers(getCurrent(), entPurchaseHdr.id, ENMVMTTransactionType.Purchase);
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                ShowProfitPercAndMarkup(null);
            }
        }
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {
                
                PurchaseDTL pdtl = getCurrent();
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
            if (dgDetails.CurrentCell.Value == null) { return; }
            if (dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name==col_Qty.Name)
            {
                PurchaseDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    pdtl.StickerQty = pdtl.Qty;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                PurchaseDTL pdtl = getCurrent();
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
                            SelectProductRate();
                        }
                    }

                }
                else
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                    if (cb.Value != null)
                    {
                        SelectProductRate();
                    }
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                PurchaseDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    pdtl.InclusiveRate = pdtl.Rate;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_SalesRate.Name)
            {
                PurchaseDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    pdtl.SalesRateLC = pdtl.SalesRate * txtExRate.Value2;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_SalesRateLC.Name)
            {
                PurchaseDTL pdtl = getCurrent();
                if (pdtl != null && txtExRate.Value != 0)
                {
                    pdtl.SalesRate = pdtl.SalesRateLC / txtExRate.Value2;
                    pdtl.SalesRateLC = pdtl.SalesRate * txtExRate.Value2;
                }
            }
            else if (dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                PurchaseDTL dtl = getCurrent();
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
                dgDetails.CurrentCell.OwningColumn.Name == col_Unit.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name
                ))
            {
                PurchaseDTL purDTL = getCurrent();
                if (purDTL != null)
                {
                    purDTL.OtherUnit = aniHelper.GetQtyinOtherUnit(purDTL.FK_ProductID, purDTL.Qty, purDTL.FreeQty, purDTL.FK_UnitID);
                }
            }

            CalcRowAmount();
            CalcNetTotal();
            MakeTempData();
            
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
             PurchaseDTL purchaseDtl = getCurrent();
            if (purchaseDtl != null)
            {
                // txtSalesRate.Text = purchaseDtl.SalesRate.ToString(NumberFormat);
               // CalcProfitPercentage();
            }
            else
            {
                //txtSalesRate.Text = "0.00";
                //txtprofitperc.Text = "0.00";
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                ShowHistory(e);
                this.Controls.SetChildIndex(this.pnlPurchaseHistory,1); 
                pnlPurchaseHistory.BringToFront();

                depotWiseStockControl.ShowDepoWiseStock(getCurrent(), sQtyFormat, sqlHelper);
                //if (GlobalFunctions.blnProjectAsJobCard) dgDetails.MoveForward();   commened to allow multiple qty
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name || dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                ShowProfitPercAndMarkup(e);
            }
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();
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
            if (sCurrentColName == colDisc2.Name || sCurrentColName == colDisc2Percentage.Name || sCurrentColName == col_SpcialDiscount.Name || sCurrentColName == col_SpcialDiscountPerc.Name || sCurrentColName == col_Rate.Name || sCurrentColName == col_Qty.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    e.Cancel = true;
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
                    entPurchaseDtls.Insert(dgDetails.CurrentRow.Index, new PurchaseDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //PurchaseDTL pdtl = (PurchaseDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
		private bool PurchaseInvoiceView_atAfterSave(object source)
		{
			if(GlobalFunctions.blnPrintWhileSavingPurchase)
			{
				PurchaseInvoiceView_atPrint(source);
			}
			initEntities();
            if (GlobalFunctions.blnShowWacAfterPurchase)
            {
                
                frmWAC = new WeightedAverageCosting();
                frmWAC.strPurchaseID = _strPurchaseID;
                this.WindowState = FormWindowState.Minimized;
                frmWAC.Show();
            }
			return default(bool);
		}

		private bool PurchaseInvoiceView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entPurchaseHdr.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.Purchase, dtVoucherDate.Value, entPurchaseHdr.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            entWAC = db.WacHDRs.Where(x=>x.FK_PurchaseHDRID == entPurchaseHdr.id).SingleOrDefault();
            if (entWAC != null)
            {
                atMessageBox.Show(MessageKeys.MsgCannotEditThisTransactionAsReferenceExistInWAC + " ( " + MessageKeys.MsgWACVoucherNo + " : "+ entWAC.VoucherNo + " )" );
                return false;
            }
            blnBlockGrid = false;
            blnBlockExceptRate = false;
            return true;
		}
        #endregion
        #region Control Events
		private void btnPayments_Click(object sender, EventArgs e)
		{
			int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
			blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);

			PurchasePaymentView payment = new PurchasePaymentView(entPurchasePayments, lblGrandTotal.Value, NumberFormat, blnPartyUnderCashInHand);
			if(payment.ShowDialog() == DialogResult.OK)
			{
				CalcPaymentTotal();
			}
		}

		private void btnExport_Click(object sender, EventArgs e)
		{
			ExportPurchase();
		}

		private void btnImport_Click(object sender, EventArgs e)
		{
			ImportPurchase();
		}
        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
				if(cmbCurrency.ValueMember == "") { return; }
				if(cmbCurrency.SelectedValue == null) { return; }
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
            frmPurchaseAdditional frm = new frmPurchaseAdditional(entPurchaseHdr);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            PurchaseAdjustmentView frm = new PurchaseAdjustmentView(entPurchaseAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
				CalcGrandTotal();
                MakeTempData();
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
			foreach(PurchaseDTL dtl in entPurchaseDtls)
			{
				if(dtl.FK_ProductID != null)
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
                frmPurchaseAnalysis frm = new frmPurchaseAnalysis(entPurchaseAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
                        printInvoice.SetPrintFormat("Purchase Invoice", cmbPurchaseType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.P:
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        btnPayments_Click(sender, e);
                        break;
					case Keys.F2:
                        if (btnNewSupplier.Visible)
                            btnNewSupplier_Click(sender, e);
						break;
                    case Keys.F:
                        FindPurchaseItem();
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        break;
                    case Keys.F3:
                        SelectSlabView slabView = new SelectSlabView();
                        if (slabView.ShowDialog() == DialogResult.OK)
                        {
                            int iSlabTypeID = slabView.SelectedSlabTypeID;
                            int? iSlabID = slabView.SelectedSlabID;
                            if (atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                foreach (IInventoryDTL invDtl in entPurchaseDtls)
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
                    case Keys.A:
                        btnNewAgent_Click(sender, e);
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        break;
                    case Keys.B:
                        if(GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                            pnlBillDetails.Visible = !pnlBillDetails.Visible;
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        break;
                    case Keys.F10:
                        ANICommon.ShowSerialNumbers(getCurrent(), entPurchaseHdr.id, ENMVMTTransactionType.Purchase);
                        CalcRowAmount();
                        CalcNetTotal();
                        break;
                    case Keys.F4:
                        
                        break;
                    case Keys.F9:
                        if (dgDetails.CurrentRow != null && dgDetails.CurrentRow.DataBoundItem != null && cmbParty.SelectedValue != null)
                        {
                            int iPartyID = cmbParty.SelectedValue.ToString().ToInt32();
                            string PartysName = "";
                            if (aniHelper.isUnderCashInHand(cmbParty.SelectedValue.ToString2().ToInt32()))
                            {
                                PartysName = txtPartyName.Text;
                            }
                            PurchaseDTL _purdtl = (PurchaseDTL)dgDetails.CurrentRow.DataBoundItem;
                            if (_purdtl != null)
                            {
                                ANICommon.ShowPurchaseSalesHistory(_purdtl.FK_ProductID.ToInt32(), iPartyID, PartysName);
                            }
                            e.Handled = true;
                        }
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
                        AgentCommissionView frm = new AgentCommissionView(cmbAgent.SelectedValue.ToInt32(), (lblGrandTotal.Value * txtExRate.Value2), NumberFormat, AgentCommissionValue,0);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            AgentCommissionValuefromView = frm.CommissionValue;
                        }
                        else
                        {
                            AgentCommissionValuefromView = 0;
                        }
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                if (e.KeyCode == Keys.F10)
                {
                    if (!e.Handled && GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                        ShowPurchaseSalesDataValidation();
                    e.Handled = true;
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
                case Keys.F7:
                    if (btnMultiRate.Visible) { btnMultiRate_Click(sender, e); }
                    break;
                case Keys.F10:
                    if(!e.Handled && GlobalFunctions.blnGenerateSalesInvoiceFromPurchaseInvoice)
                        ShowPurchaseSalesData();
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
        private void btnAgainstPO_Click(object sender, EventArgs e)
        {
            if (btnAgainstPO.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }

                OrderPurchaseMappingView frm = new OrderPurchaseMappingView(entPurchaseHdr, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldOrdMappHDR, dtOldOrdMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromPO(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldOrdMappHDR = frm.dtMappHDR;
                    dtOldOrdMappDTL = frm.dtMappDTL;
                }
            }
        }
        private void btnAgainstPE_Click(object sender, EventArgs e)
        {
            if (btnAgainstPE.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }

                EstimationPurchaseMappingView frm = new EstimationPurchaseMappingView(entPurchaseHdr, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldEstMappHDR, dtOldEstMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromPE(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldEstMappHDR = frm.dtMappHDR;
                    dtOldEstMappDTL = frm.dtMappDTL;
                }
            }
        }
        private void btnMR_Click(object sender, EventArgs e)
        {
            if (btnMR.Enabled && !EditButton.Enabled)
            {
                if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
                {
                    errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                    return;
                }

                MRPurchaseMappingView frm = new MRPurchaseMappingView(entPurchaseHdr, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldMRMappHDR, dtOldMRMappDTL);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FillFromMR(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldMRMappHDR = frm.dtMappHDR;
                    dtOldMRMappDTL = frm.dtMappDTL;
                }
            }
        }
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
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            if (entPurchasePayments.Where(x => x.isCash == true).Any() && blnPartyUnderCashInHand == true && EditButton.Enabled == false)
            {
                atMessageBox.Show(MessageKeys.MsgPleaseClearTheCashSettlementMadeInTheInvoice);
                cmbParty.SelectedValue = entPurchaseHdr.FK_CashAccountID;
                return;
            }
			FillPartyorSupplierDetails();
            CalcPreviousBalance();

        }
        private void btnSalesOrder_Click(object sender, EventArgs e)
        {
            SalesOrderListView frm = new SalesOrderListView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.entSelectedOrderDtls!=null)
                {
                    txtSalesOrder.Text = "Multi";
                    txtSalesOrder.Tag = frm.entSelectedOrderDtls;
                    FillFromSO(frm.entSelectedOrderDtls);
                }

            }
        }
        #endregion
        #region AccountPosting
        private void PostVoucher()
        {
            List<SlabAccountSetting> entSlabAccountSettings=new List<SlabAccountSetting>();
            entSlabAccountSettings=db.SlabAccountSettings.ToList();
            bool blnNewRecord;
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                entVoucherHdrPayment = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entPurchaseHdr.FK_VoucherHdrID != null && entPurchaseHdr.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entPurchaseHdr.FK_VoucherHdrID).SingleOrDefault();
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
            bool isOtherPaymentFound = entPurchasePayments.Where(x => x.isCash == false).Any();
            decimal dcmPartyAmount, dcmOtherPaymentSum;
            if (blnPartyUnderCashInHand && isOtherPaymentFound)
            {
                dcmOtherPaymentSum = entPurchasePayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
            }
            else
            {
                dcmPartyAmount = lblGrandTotal.Value;
            }
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(),lblGrandTotal.Value, txtVoucherNo.Text, "PI");
            // Credit Bill Amount to Supplier or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entPurchaseAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate) * (-1), dcmPartyAmount * (-1),"",txtRemarks.Text);
            //Debit Gross Amount to Purchase Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iPurchaseAccountID, cmbParty.Text, dcExRate, (lblGross.Value * dcExRate), lblGross.Value, "", txtRemarks.Text);
            //Tax1 Posting
            if (lblTotalTax.lblTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax1 * dcExRate), lblTotalTax.lblTax1, "", txtRemarks.Text);
            // Tax2 Posting
            if (lblTotalTax.lblTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax2 * dcExRate), lblTotalTax.lblTax2, "", txtRemarks.Text);
            // Tax3 Posting
            if (lblTotalTax.lblTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax3 * dcExRate), lblTotalTax.lblTax3, "", txtRemarks.Text);
            //Excise Duty
            if (lblTotalTax.lblExciseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblExciseDuty * dcExRate), lblTotalTax.lblExciseDuty, "", txtRemarks.Text);
            // Credit Total Discount 
            if (lblTotDiscount.Value != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, cmbParty.Text, dcExRate, (lblTotDiscount.Value * dcExRate) * (-1), lblTotDiscount.Value * (-1), "", txtRemarks.Text);
            // Round off Posting
            if(dcTotalRoundoff!=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffPurchaseID, cmbParty.Text, dcExRate, (dcTotalRoundoff * dcExRate) * (-1), dcTotalRoundoff * (-1), "", txtRemarks.Text);
            //Debit Vat
            if (lblTotalTax.lblVAT != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblVAT * dcExRate), lblTotalTax.lblVAT, "", txtRemarks.Text);
            //Debit CGST
            if (lblTotalTax.lblCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblCGST * dcExRate), lblTotalTax.lblCGST, "", txtRemarks.Text);
            //Debit SGST
            if (lblTotalTax.lblSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblSGST * dcExRate), lblTotalTax.lblSGST, "", txtRemarks.Text);
            //Debit IGST
            if (lblTotalTax.lblIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblIGST * dcExRate), lblTotalTax.lblIGST, "", txtRemarks.Text);
            //AddnlTax
            if (lblTotalTax.lblAddnlTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblAddnlTax * dcExRate), lblTotalTax.lblAddnlTax, "", txtRemarks.Text);
            


            // Purchase Adjustment
            foreach (PurchaseAdjustment adjustment in entPurchaseAdjustments)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(), "", txtRemarks.Text);
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) * (-1), adjustment.Value.ToDecimal() * (-1), "", txtRemarks.Text);
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entPurchaseAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTL,txtBalance.Value);


            #region Payment Posting
            
            bool blnNewPayment;
            entPurchaseHdr.FK_PaymentVoucherHDRID = db.PurchaseHDRs.Where(x => x.id == entPurchaseHdr.id).Select(x => x.FK_PaymentVoucherHDRID).SingleOrDefault();
            entVoucherHdrPayment = aniHelper.GetVoucherHDR(db, NewRecord, entPurchaseHdr.FK_PaymentVoucherHDRID, out blnNewPayment);

            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entPurchasePayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value
                    , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "PI-PAY");

            }
            foreach (PurchasePayment payment in entPurchasePayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;

                        string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                        // Credit from Cash Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, cmbParty.Text, dcExRate, (payment.Payment.ToDecimal() * dcExRate)  * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        // Debit To Supplier Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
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
                        // Credit from Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Purchase Account", dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Debit To Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        }
                        //Credit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, (payment.Payment.ToDecimal()* dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        //Debit To Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        //Credit from Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Purchase Account", dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Debit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                        }
                        //Credit from Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Cheque Received", dcExRate, (payment.Payment.ToDecimal() * dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        //Debit To Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                        || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {
                        //Credit From Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Other Payment", dcExRate, (payment.Payment.ToDecimal()* dcExRate) * (-1), payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        //Debit To Party Account

                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                    }
                }
                #endregion
            }
            if (entVoucherDtlsPayment.Count > 0)
            {
                aniHelper.PostVoucher(blnNewPayment, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false,entAnalysisDTL);
            }
            else if (entPurchaseHdr.FK_PaymentVoucherHDRID != null && entPurchaseHdr.FK_PaymentVoucherHDRID != 0)
            {
                aniHelper.DeleteVoucher(entPurchaseHdr.FK_PaymentVoucherHDRID, ref db);
            }
            #endregion

            #region Agent Commission
            
            bool blnNewAgentComm;
            entPurchaseHdr.FK_AgentCommissionVoucherHDRID = db.PurchaseHDRs.Where(x => x.id == entPurchaseHdr.id).Select(x => x.FK_AgentCommissionVoucherHDRID).SingleOrDefault();
            entVoucherHdrAgentCommission = aniHelper.GetVoucherHDR(db, NewRecord, entPurchaseHdr.FK_AgentCommissionVoucherHDRID, out blnNewAgentComm);

            if (cmbAgent.Text != null && cmbAgent.SelectedValue.ToInt32() != 0)
            {
                atACCContextEntities db1 = atContext.CreateContext();
                int AgentID = cmbAgent.SelectedValue.ToInt32();
                AgentLedgerID = db1.Agents.Where(x => x.id == AgentID).Select(x => x.FK_Account).SingleOrDefault();
            }

            int CommissionExpenceAccID = 45;

            if (AgentCommissionValue != 0 && cmbAgent.SelectedValue != null && GlobalFunctions.blnAgentCommissionInPurchaseInvoice) // must include settings also
            {
                List<VoucherDTL> entVoucherDtlAgentCommission = new List<VoucherDTL>();
                if (entVoucherHdrAgentCommission.id == 0)
                {
                    entVoucherHdrAgentCommission.id = -2;
                }
                aniHelper.DecorateVoucherHdr(entVoucherHdrAgentCommission, iContextID, "", dtVoucherDate.Value
                   , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "PI-AG-COM");

                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, AgentLedgerID, "Agent Commission", dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", txtRemarks.Text);
                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, CommissionExpenceAccID, cmbAgent.Text, dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", txtRemarks.Text);

                aniHelper.PostVoucher(blnNewAgentComm, entVoucherHdrAgentCommission, entVoucherDtlAgentCommission, ref db, false, entAnalysisDTL);
            }
            else if (entPurchaseHdr.FK_AgentCommissionVoucherHDRID != null && entPurchaseHdr.FK_AgentCommissionVoucherHDRID != 0 && GlobalFunctions.blnAgentCommissionInPurchaseInvoice)
            {
                aniHelper.DeleteVoucher(entPurchaseHdr.FK_AgentCommissionVoucherHDRID, ref db);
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
            if (entPurchaseHdr.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            if (btnAgainstPO.Text != MessageKeys.MsgOrder)
            {
                btnAgainstPO.Enabled = true;
            }
            else { btnAgainstPO.Enabled = false; }
            if (btnAgainstPE.Text != MessageKeys.MsgEstimation)
            {
                btnAgainstPE.Enabled = true;
            }
            else { btnAgainstPE.Enabled = false; }
            if (btnMR.Text != MessageKeys.MsgMR)
            {
                btnMR.Enabled = true;
            }
            else { btnMR.Enabled = false; }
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
                GlobalFunctions.fnLoadANISettings();
            }
        } 
        #endregion
        #region CallingFrom PO
        private void FillFromSO(List<SalesOrderClass> entOrderDTLids)
        {
            int iSalesOrderID = entOrderDTLids.FirstOrDefault().FK_HDRID.ToInt32();
            SalesOrderHDR _salesOrderHDR = db.SalesOrderHDRs.Where(x => x.id == iSalesOrderID).SingleOrDefault();
            txtAddDiscAmount.Value = _salesOrderHDR.AddnlDiscount.ToDecimal();
            txtAddDiscPerc.Value = _salesOrderHDR.AddnlDiscountPerc.ToDecimal();
            txtAdnlRoundoff.Value = _salesOrderHDR.AddnlRoundoff.ToDecimal();
            entPurchaseHdr.DocThru = _salesOrderHDR.DocThru;
            entPurchaseHdr.DueDays = _salesOrderHDR.DueDays;
            cmbCurrency.SelectedValue = _salesOrderHDR.FK_CurrencyHdrID;
            cmbDepo.SelectedValue = _salesOrderHDR.FK_DepoBranchID;
            entPurchaseHdr.Mode = _salesOrderHDR.Mode;
            entPurchaseHdr.Note1 = _salesOrderHDR.Note1;
            entPurchaseHdr.Note2 = _salesOrderHDR.Note2;
            entPurchaseHdr.Note3 = _salesOrderHDR.Note3;
            entPurchaseHdr.Note4 = _salesOrderHDR.Note4;
            entPurchaseHdr.Note5 = _salesOrderHDR.Note5;
            entPurchaseHdr.Transport = _salesOrderHDR.Transport;
            entPurchaseHdr.Cases = _salesOrderHDR.Cases;
            entPurchaseHdr.Notes = _salesOrderHDR.Notes;
            txtPartyName.Text = _salesOrderHDR.PartysName;
            txtRemarks.Text = _salesOrderHDR.Remarks;
            entPurchaseHdr.RRMRNO = _salesOrderHDR.RRMRNO;
            #region Copying Adjustment
            List<SalesOrderAdjustment> entSalesOrderAdjustment = db.SalesOrderAdjustments.Where(x => x.FK_SalesOrderHDRID == iSalesOrderID).ToList();
            entPurchaseAdjustments.Clear();
            foreach (SalesOrderAdjustment adj in entSalesOrderAdjustment)
            {
                PurchaseAdjustment piAdj = new PurchaseAdjustment();
                CopyData(adj, piAdj);
                piAdj.FK_PurchaseHDRID = entPurchaseHdr.id;
                entPurchaseAdjustments.Add(piAdj);
            }
            CalcTotalAdjustments();
            #endregion
            #region Copying Analysis
            List<SalesOrderAnalysisDTL> entSalesOrderAnalysisDtl = db.SalesOrderAnalysisDTLs.Where(x => x.FK_SalesOrderHDRID == iSalesOrderID).ToList();
            entPurchaseAnalysisDTLs.Clear();
            foreach (SalesOrderAnalysisDTL analysis in entSalesOrderAnalysisDtl)
            {
                PurchaseAnalysisDTL piAnalysis = new PurchaseAnalysisDTL();
                CopyData(analysis, piAnalysis);
                piAnalysis.FK_PurchaseHDRID = entPurchaseHdr.id;
                entPurchaseAnalysisDTLs.Add(piAnalysis);
            }
            #endregion
            #region Copying DTL Data
            entPurchaseDtls.Clear();
            
            foreach (SalesOrderClass dtlclass in entOrderDTLids)
            {
                SalesOrderDTL dtl = db.SalesOrderDTLs.Where(x => x.FK_SalesOrderHDRID == dtlclass.FK_HDRID
                  && x.id == dtlclass.id
                ).SingleOrDefault();
                if (dtl == null) { continue; }
                int iProductID = dtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                PurchaseDTL purchaseDtl = new PurchaseDTL();
                purchaseDtl.FK_ProductID = dtl.FK_ProductID;
                purchaseDtl.ProductCode = p.Code;
                purchaseDtl.ProductName = p.Name;
                purchaseDtl.ItemNote = dtl.ItemNote;
                purchaseDtl.FK_BatchID = dtl.FK_BatchID;
                purchaseDtl.FK_UnitID = dtl.FK_UnitID;
                purchaseDtl.FK_RateID = dtl.FK_RateID;
                purchaseDtl.UserType1 = dtl.UserType1;
                purchaseDtl.UserType2 = dtl.UserType2;
                purchaseDtl.UserType3 = dtl.UserType3;
                purchaseDtl.UserType4 = dtl.UserType4;
                purchaseDtl.Rate = dtl.Rate;
                purchaseDtl.Qty = dtl.Qty;
                purchaseDtl.FreeQty = dtl.FreeQty;
                purchaseDtl.Amount = dtl.Amount;
                purchaseDtl.SlabDiscountPerc = dtl.SlabDiscountPerc;
                purchaseDtl.SlabDiscount = dtl.SlabDiscount;
                purchaseDtl.AddnlDiscount = dtl.AddnlDiscount;
                purchaseDtl.TaxableAmount = dtl.TaxableAmount;
                purchaseDtl.CGSTPerc = dtl.CGSTPerc;
                purchaseDtl.CGSTAmount = dtl.CGSTAmount;
                purchaseDtl.SGSTPerc = dtl.SGSTPerc;
                purchaseDtl.SGSTAmount = dtl.SGSTAmount;
                purchaseDtl.IGSTPerc = dtl.IGSTPerc;
                purchaseDtl.IGSTAmount = dtl.IGSTAmount;
                purchaseDtl.VATPerc = dtl.VATPerc;
                purchaseDtl.VATAmount = dtl.VATAmount;
                purchaseDtl.ExcisePerc = dtl.ExcisePerc;
                purchaseDtl.ExciseAmount = dtl.ExciseAmount;
                purchaseDtl.Tax1Perc = dtl.Tax1Perc;
                purchaseDtl.Tax1Amount = dtl.Tax1Amount;
                purchaseDtl.Tax2Perc = dtl.Tax2Perc;
                purchaseDtl.Tax2Amount = dtl.Tax2Amount;
                purchaseDtl.Tax3Perc = dtl.Tax3Perc;
                purchaseDtl.Tax3Amount = dtl.Tax3Amount;
                purchaseDtl.AddnlTaxPerc = dtl.AddnlTaxPerc;
                purchaseDtl.AddnlTaxAmount = dtl.AddnlTaxAmount;
                purchaseDtl.InclusiveRate = dtl.InclusiveRate;
                purchaseDtl.NetAmount = dtl.NetAmount;
                purchaseDtl.DiscountPerc = dtl.DiscountPerc;
                purchaseDtl.SpcialDiscount = dtl.SpcialDiscount;
                purchaseDtl.AddnlDiscPerc = dtl.AddnlDiscPerc;
                purchaseDtl.FreeQty = dtl.FreeQty;
                purchaseDtl.FK_TAX1SlabID = dtl.FK_TAX1SlabID;
                purchaseDtl.FK_TAX2SlabID = dtl.FK_TAX2SlabID;
                purchaseDtl.FK_TAX3SlabID = dtl.FK_TAX3SlabID;
                purchaseDtl.FK_AddnlTaxSlabID = dtl.FK_AddnlTaxSlabID;
                purchaseDtl.FK_VATSlabID = dtl.FK_VATSlabID;
                purchaseDtl.FK_DiscountSlabID = dtl.FK_DiscountSlabID;
                purchaseDtl.FK_ExciseSlabID = dtl.FK_ExciseSlabID;
                purchaseDtl.FK_GSTSlabID = dtl.FK_GSTSlabID;
                purchaseDtl.SalesRateLC = aniHelper.GetDefaultRate(db, dtl.FK_ProductID.toInt32(), dtl.FK_BatchID, dtl.FK_UnitID, dtl.FK_RateID).SalesRate.ToDecimal();
                purchaseDtl.SalesRate = purchaseDtl.SalesRateLC / txtExRate.Value2;
                entPurchaseDtls.Add(purchaseDtl);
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
            //btnAgainstPO.Enabled = true;
            cmbParty.Enabled = false;

            //dgDetails.Enabled = false;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        private void FillFromPO(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, ipurchaseOrderHdrID;

            List<DataRow> purchaseOrderList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = purchaseOrderList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                ipurchaseOrderHdrID = purchaseOrderList[0]["hdrid"].ToString().ToInt32();
                PurchaseOrderHDR hdr = db.PurchaseOrderHDRs.Where(x => x.id == ipurchaseOrderHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entPurchaseHdr.DocThru = hdr.DocThru;
                entPurchaseHdr.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_PurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entPurchaseHdr.Mode = hdr.Mode;
                entPurchaseHdr.Note1 = hdr.Note1;
                entPurchaseHdr.Note2 = hdr.Note2;
                entPurchaseHdr.Note3 = hdr.Note3;
                entPurchaseHdr.Note4 = hdr.Note4;
                entPurchaseHdr.Note5 = hdr.Note5;

                entPurchaseHdr.Transport = hdr.Transport;
                entPurchaseHdr.Cases = hdr.Cases;
                entPurchaseHdr.Notes = hdr.Notes;

                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entPurchaseHdr.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<PurchaseOrderAdjustment> entPurchaseOrderAdjustments = db.PurchaseOrderAdjustments.Where(x => x.FK_PurchaseOrderHDRID == ipurchaseOrderHdrID).ToList();
                entPurchaseAdjustments.Clear();
                foreach (PurchaseOrderAdjustment adj in entPurchaseOrderAdjustments)
                {
                    PurchaseAdjustment piAdj = new PurchaseAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_PurchaseHDRID = entPurchaseHdr.id;
                    entPurchaseAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<PurchaseOrderAnalysisDTL> entPurchaseOrderAnalysis = db.PurchaseOrderAnalysisDTLs.Where(x => x.FK_PurchaseOrderHDRID == ipurchaseOrderHdrID).ToList();
                entPurchaseAnalysisDTLs.Clear();
                foreach (PurchaseOrderAnalysisDTL analysis in entPurchaseOrderAnalysis)
                {
                    PurchaseAnalysisDTL piAnalysis = new PurchaseAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_PurchaseHDRID = entPurchaseHdr.id;
                    entPurchaseAnalysisDTLs.Add(piAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entPurchaseDtls.Clear();
            foreach (DataRow drow in purchaseOrderList)
            {
                if (drow["CurrentOrderQty"].ToString().ToDecimal() == 0 && drow["CurrentOrderFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                PurchaseOrderDTL Orderdtl = db.PurchaseOrderDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Orderdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                PurchaseDTL purchaseDtl = new PurchaseDTL();
                purchaseDtl.FK_ProductID = Orderdtl.FK_ProductID;
                purchaseDtl.PurchaseOrderHDRID = Orderdtl.FK_PurchaseOrderHDRID;
                purchaseDtl.PurchaseOrderDTLID = Orderdtl.id;
                purchaseDtl.ProductCode = p.Code;
                purchaseDtl.ProductName = p.Name;
                purchaseDtl.ItemNote = Orderdtl.ItemNote;
                purchaseDtl.FK_BatchID = Orderdtl.FK_BatchID;
                purchaseDtl.FK_UnitID = Orderdtl.FK_UnitID;
                purchaseDtl.FK_RateID = Orderdtl.FK_RateID;
                purchaseDtl.UserType1 = Orderdtl.UserType1;
                purchaseDtl.UserType2 = Orderdtl.UserType2;
                purchaseDtl.UserType3 = Orderdtl.UserType3;
                purchaseDtl.UserType4 = Orderdtl.UserType4;
                purchaseDtl.Rate = Orderdtl.Rate;
                purchaseDtl.Qty = drow["CurrentOrderQty"].ToString().ToDecimal();
                purchaseDtl.Amount = Orderdtl.Amount;
                purchaseDtl.SlabDiscountPerc = Orderdtl.SlabDiscountPerc;
                purchaseDtl.SlabDiscount = Orderdtl.SlabDiscount;
                purchaseDtl.AddnlDiscount = Orderdtl.AddnlDiscount;
                purchaseDtl.TaxableAmount = Orderdtl.TaxableAmount;
                purchaseDtl.CGSTPerc = Orderdtl.CGSTPerc;
                purchaseDtl.CGSTAmount = Orderdtl.CGSTAmount;
                purchaseDtl.SGSTPerc = Orderdtl.SGSTPerc;
                purchaseDtl.SGSTAmount = Orderdtl.SGSTAmount;
                purchaseDtl.IGSTPerc = Orderdtl.IGSTPerc;
                purchaseDtl.IGSTAmount = Orderdtl.IGSTAmount;
                purchaseDtl.VATPerc = Orderdtl.VATPerc;
                purchaseDtl.VATAmount = Orderdtl.VATAmount;
                purchaseDtl.ExcisePerc = Orderdtl.ExcisePerc;
                purchaseDtl.ExciseAmount = Orderdtl.ExciseAmount;
                purchaseDtl.Tax1Perc = Orderdtl.Tax1Perc;
                purchaseDtl.Tax1Amount = Orderdtl.Tax1Amount;
                purchaseDtl.Tax2Perc = Orderdtl.Tax2Perc;
                purchaseDtl.Tax2Amount = Orderdtl.Tax2Amount;
                purchaseDtl.Tax3Perc = Orderdtl.Tax3Perc;
                purchaseDtl.Tax3Amount = Orderdtl.Tax3Amount;
                purchaseDtl.AddnlTaxPerc = Orderdtl.AddnlTaxPerc;
                purchaseDtl.AddnlTaxAmount = Orderdtl.AddnlTaxAmount;
                purchaseDtl.InclusiveRate = Orderdtl.InclusiveRate;
                purchaseDtl.NetAmount = Orderdtl.NetAmount;
              //  purchaseDtl.FK_ProductRateID = Orderdtl.FK_ProductRateID;
                purchaseDtl.DiscountPerc = Orderdtl.DiscountPerc;
                purchaseDtl.SpcialDiscount = Orderdtl.Qty > 0 ? Orderdtl.SpcialDiscount * purchaseDtl.Qty / Orderdtl.Qty : 0;
                purchaseDtl.AddnlDiscPerc = Orderdtl.AddnlDiscPerc;
                purchaseDtl.FreeQty = drow["CurrentOrderFreeQty"].ToString().ToDecimal();
                purchaseDtl.FK_TAX1SlabID = Orderdtl.FK_TAX1SlabID;
                purchaseDtl.FK_TAX2SlabID = Orderdtl.FK_TAX2SlabID;
                purchaseDtl.FK_TAX3SlabID = Orderdtl.FK_TAX3SlabID;
                purchaseDtl.FK_AddnlTaxSlabID = Orderdtl.FK_AddnlTaxSlabID;
                purchaseDtl.FK_VATSlabID = Orderdtl.FK_VATSlabID;
                purchaseDtl.FK_DiscountSlabID = Orderdtl.FK_DiscountSlabID;
                purchaseDtl.FK_ExciseSlabID = Orderdtl.FK_ExciseSlabID;
                purchaseDtl.FK_GSTSlabID = Orderdtl.FK_GSTSlabID;
                purchaseDtl.SalesRateLC = aniHelper.GetDefaultRate(db, Orderdtl.FK_ProductID.toInt32(), Orderdtl.FK_BatchID, Orderdtl.FK_UnitID, Orderdtl.FK_RateID).SalesRate.ToDecimal();
                purchaseDtl.SalesRate = purchaseDtl.SalesRateLC / txtExRate.Value2;
                purchaseDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.PurchaseOrder, purchaseDtl.FK_ProductID, purchaseDtl.PurchaseOrderHDRID, purchaseDtl.PurchaseOrderDTLID);
                entPurchaseDtls.Add(purchaseDtl);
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
			//btnAgainstPO.Enabled = true;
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

        private void btnMultiRate_Click(object sender, EventArgs e)
        {
            PurchaseDTL purchaseDTL = getCurrent();
            if (purchaseDTL == null) { return; }
            SetSalesRateView frm = new SetSalesRateView(purchaseDTL,NumberFormat,txtExRate.Value2);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                dgDetails.Focus();
                ShowProfitPercAndMarkup(null);
            }
        }

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entPurchaseHdr != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entPurchaseHdr.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
            }
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            if (blnBlockExceptRate && e.ColumnIndex != col_Rate.Index && e.ColumnIndex != col_InclusiveRate.Index
              && e.ColumnIndex != col_ItemNote.Index && e.ColumnIndex != col_UserType1.Index && e.ColumnIndex != col_UserType2.Index
              && e.ColumnIndex != col_UserType3.Index && e.ColumnIndex != col_UserType4.Index)
            {
                e.Cancel = true;
            }
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }

        private void chkupdatepurchaserate_CheckedChanged(object sender, EventArgs e)
        {

            GlobalFunctions.blnUpdatePurchaseRatefromPurchaseInvoice = chkupdatepurchaserate.Checked;

        }

        private void chkupdatepurchaserate_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void txtPartyVno_Validating(object sender, CancelEventArgs e)
        {
            errProvider.Clear();
            ValidateReferenceNo();
        }

        private void btnPostSales_Click(object sender, EventArgs e)
        {
            PurchaseSalesPostingView view = new PurchaseSalesPostingView();
            view.Show();
        }


        #endregion

        #region CallingFrom PE
        private void FillFromPE(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, ipurchaseEstimationHdrID;

            List<DataRow> purchaseEstimationList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = purchaseEstimationList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                ipurchaseEstimationHdrID = purchaseEstimationList[0]["hdrid"].ToString().ToInt32();
                PurchaseEstimationHDR hdr = db.PurchaseEstimationHDRs.Where(x => x.id == ipurchaseEstimationHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entPurchaseHdr.DocThru = hdr.DocThru;
                entPurchaseHdr.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_PurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entPurchaseHdr.Mode = hdr.Mode;
                entPurchaseHdr.Note1 = hdr.Note1;
                entPurchaseHdr.Note2 = hdr.Note2;
                entPurchaseHdr.Note3 = hdr.Note3;
                entPurchaseHdr.Note4 = hdr.Note4;
                entPurchaseHdr.Note5 = hdr.Note5;
                entPurchaseHdr.Transport = hdr.Transport;
                entPurchaseHdr.Cases = hdr.Cases;
                entPurchaseHdr.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entPurchaseHdr.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<PurchaseEstimationAdjustment> entPurchaseEstimationAdjustments = db.PurchaseEstimationAdjustments.Where(x => x.FK_PurchaseEstimationHDRID == ipurchaseEstimationHdrID).ToList();
                entPurchaseAdjustments.Clear();
                foreach (PurchaseEstimationAdjustment adj in entPurchaseEstimationAdjustments)
                {
                    PurchaseAdjustment piAdj = new PurchaseAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_PurchaseHDRID = entPurchaseHdr.id;
                    entPurchaseAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<PurchaseEstimationAnalysisDTL> entPurchaseEstimationAnalysis = db.PurchaseEstimationAnalysisDTLs.Where(x => x.FK_PurchaseEstimationHDRID == ipurchaseEstimationHdrID).ToList();
                entPurchaseAnalysisDTLs.Clear();
                foreach (PurchaseEstimationAnalysisDTL analysis in entPurchaseEstimationAnalysis)
                {
                    PurchaseAnalysisDTL piAnalysis = new PurchaseAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_PurchaseHDRID = entPurchaseHdr.id;
                    entPurchaseAnalysisDTLs.Add(piAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entPurchaseDtls.Clear();
            foreach (DataRow drow in purchaseEstimationList)
            {
                if (drow["CurrentEstimationQty"].ToString().ToDecimal() == 0 && drow["CurrentEstimationFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                PurchaseEstimationDTL Estimationdtl = db.PurchaseEstimationDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Estimationdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                PurchaseDTL purchaseDtl = new PurchaseDTL();
                purchaseDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                purchaseDtl.PurchaseEstimationHDRID = Estimationdtl.FK_PurchaseEstimationHdrID;
                purchaseDtl.PurchaseEstimationDTLID = Estimationdtl.id;
                purchaseDtl.ProductCode = p.Code;
                purchaseDtl.ProductName = p.Name;
                purchaseDtl.ItemNote = Estimationdtl.ItemNote;
                purchaseDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                purchaseDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                purchaseDtl.FK_RateID = Estimationdtl.FK_RateID;
                purchaseDtl.UserType1 = Estimationdtl.UserType1;
                purchaseDtl.UserType2 = Estimationdtl.UserType2;
                purchaseDtl.UserType3 = Estimationdtl.UserType3;
                purchaseDtl.UserType4 = Estimationdtl.UserType4;
                purchaseDtl.Rate = Estimationdtl.Rate;
                purchaseDtl.Qty = drow["CurrentEstimationQty"].ToString().ToDecimal();
                purchaseDtl.Amount = Estimationdtl.Amount;
                purchaseDtl.SlabDiscountPerc = Estimationdtl.SlabDiscountPerc;
                purchaseDtl.SlabDiscount = Estimationdtl.SlabDiscount;
                purchaseDtl.AddnlDiscount = Estimationdtl.AddnlDiscount;
                purchaseDtl.TaxableAmount = Estimationdtl.TaxableAmount;
                purchaseDtl.CGSTPerc = Estimationdtl.CGSTPerc;
                purchaseDtl.CGSTAmount = Estimationdtl.CGSTAmount;
                purchaseDtl.SGSTPerc = Estimationdtl.SGSTPerc;
                purchaseDtl.SGSTAmount = Estimationdtl.SGSTAmount;
                purchaseDtl.IGSTPerc = Estimationdtl.IGSTPerc;
                purchaseDtl.IGSTAmount = Estimationdtl.IGSTAmount;
                purchaseDtl.VATPerc = Estimationdtl.VATPerc;
                purchaseDtl.VATAmount = Estimationdtl.VATAmount;
                purchaseDtl.ExcisePerc = Estimationdtl.ExcisePerc;
                purchaseDtl.ExciseAmount = Estimationdtl.ExciseAmount;
                purchaseDtl.Tax1Perc = Estimationdtl.Tax1Perc;
                purchaseDtl.Tax1Amount = Estimationdtl.Tax1Amount;
                purchaseDtl.Tax2Perc = Estimationdtl.Tax2Perc;
                purchaseDtl.Tax2Amount = Estimationdtl.Tax2Amount;
                purchaseDtl.Tax3Perc = Estimationdtl.Tax3Perc;
                purchaseDtl.Tax3Amount = Estimationdtl.Tax3Amount;
                purchaseDtl.AddnlTaxPerc = Estimationdtl.AddnlTaxPerc;
                purchaseDtl.AddnlTaxAmount = Estimationdtl.AddnlTaxAmount;
                purchaseDtl.InclusiveRate = Estimationdtl.InclusiveRate;
                purchaseDtl.NetAmount = Estimationdtl.NetAmount;
              //  purchaseDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                purchaseDtl.DiscountPerc = Estimationdtl.DiscountPerc;
                purchaseDtl.SpcialDiscount = Estimationdtl.Qty > 0 ? Estimationdtl.SpcialDiscount * purchaseDtl.Qty / Estimationdtl.Qty : 0; 
                purchaseDtl.AddnlDiscPerc = Estimationdtl.AddnlDiscPerc;
                purchaseDtl.FreeQty = drow["CurrentEstimationFreeQty"].ToString().ToDecimal();
                purchaseDtl.FK_TAX1SlabID = Estimationdtl.FK_TAX1SlabID;
                purchaseDtl.FK_TAX2SlabID = Estimationdtl.FK_TAX2SlabID;
                purchaseDtl.FK_TAX3SlabID = Estimationdtl.FK_TAX3SlabID;
                purchaseDtl.FK_AddnlTaxSlabID = Estimationdtl.FK_AddnlTaxSlabID;
                purchaseDtl.FK_VATSlabID = Estimationdtl.FK_VATSlabID;
                purchaseDtl.FK_DiscountSlabID = Estimationdtl.FK_DiscountSlabID;
                purchaseDtl.FK_ExciseSlabID = Estimationdtl.FK_ExciseSlabID;
                purchaseDtl.FK_GSTSlabID = Estimationdtl.FK_GSTSlabID;
                purchaseDtl.SalesRateLC = aniHelper.GetDefaultRate(db, Estimationdtl.FK_ProductID.toInt32(), Estimationdtl.FK_BatchID, Estimationdtl.FK_UnitID, Estimationdtl.FK_RateID).SalesRate.ToDecimal();
                purchaseDtl.SalesRate = purchaseDtl.SalesRateLC / txtExRate.Value2;
                purchaseDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.PurchaseEstimation, purchaseDtl.FK_ProductID, purchaseDtl.PurchaseEstimationHDRID, purchaseDtl.PurchaseEstimationDTLID);
                entPurchaseDtls.Add(purchaseDtl);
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
			//btnAgainstPO.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        #endregion
        #region CallingFrom MR
        private void FillFromMR(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, imaterialReceiptHdrID;

            List<DataRow> materialReceiptList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = materialReceiptList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                imaterialReceiptHdrID = materialReceiptList[0]["hdrid"].ToString().ToInt32();
                MaterialReceiptHDR hdr = db.MaterialReceiptHDRs.Where(x => x.id == imaterialReceiptHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                
                entPurchaseHdr.DocThru = hdr.DocThru;
                entPurchaseHdr.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_PurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entPurchaseHdr.Mode = hdr.Mode;
                entPurchaseHdr.Note1 = hdr.Note1;
                entPurchaseHdr.Note2 = hdr.Note2;
                entPurchaseHdr.Note3 = hdr.Note3;
                entPurchaseHdr.Note4 = hdr.Note4;
                entPurchaseHdr.Note5 = hdr.Note5;

                entPurchaseHdr.Transport = hdr.Transport;
                entPurchaseHdr.Cases = hdr.Cases;
                entPurchaseHdr.Notes = hdr.Notes;

                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entPurchaseHdr.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<MaterialReceiptAdjustment> entMaterialReceiptAdjustments = db.MaterialReceiptAdjustments.Where(x => x.FK_MaterialReceiptHDRID == imaterialReceiptHdrID).ToList();
                entPurchaseAdjustments.Clear();
                foreach (MaterialReceiptAdjustment madj in entMaterialReceiptAdjustments)
                {
                    PurchaseAdjustment Adj = new PurchaseAdjustment();
                    CopyData(madj, Adj);
                    Adj.FK_PurchaseHDRID = entPurchaseHdr.id;
                    entPurchaseAdjustments.Add(Adj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<MaterialReceiptAnalysisDTL> entMaterialAnalysis = db.MaterialReceiptAnalysisDTLs.Where(x => x.FK_MaterialReceiptHDRID == imaterialReceiptHdrID).ToList();
                entPurchaseAnalysisDTLs.Clear();
                foreach (MaterialReceiptAnalysisDTL analysis in entMaterialAnalysis)
                {
                    PurchaseAnalysisDTL purchaseAnalysis = new PurchaseAnalysisDTL();
                    CopyData(analysis, purchaseAnalysis);
                    purchaseAnalysis.FK_PurchaseHDRID = entPurchaseHdr.id;
                    entPurchaseAnalysisDTLs.Add(purchaseAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entPurchaseDtls.Clear();
            foreach (DataRow drow in materialReceiptList)
            {
                if (drow["CurrentQty"].ToString().ToDecimal() == 0 && drow["CurrentFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                MaterialReceiptDTL mrdtl = db.MaterialReceiptDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = mrdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                PurchaseDTL pDtl = new PurchaseDTL();
                pDtl.FK_ProductID = mrdtl.FK_ProductID;
                pDtl.MaterialReceiptHDRID = mrdtl.FK_MaterialReceiptHdrID;
                pDtl.MaterialReceiptDTLID = mrdtl.id;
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
          //      pDtl.FK_ProductRateID = mrdtl.FK_ProductRateID;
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
                pDtl.SalesRateLC = aniHelper.GetDefaultRate(db, mrdtl.FK_ProductID.toInt32(), mrdtl.FK_BatchID, mrdtl.FK_UnitID, mrdtl.FK_RateID).SalesRate.ToDecimal();
                pDtl.SalesRate = pDtl.SalesRateLC / txtExRate.Value2;
                // Commented by lenin bcz mr serial number already added to stock
                // pDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.MaterialReceipt, pDtl.FK_ProductID, pDtl.MaterialReceiptHDRID, pDtl.MaterialReceiptDTLID);
                entPurchaseDtls.Add(pDtl);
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
			//btnMR.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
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

        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
           
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                pnlPurchaseHistory.Visible = false;
                depotWiseStockControl.Visible = false;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name ==  col_Rate.Name)
            {
                pnlProfit.Visible = false;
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
