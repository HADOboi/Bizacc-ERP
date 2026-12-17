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
using System.IO;
using System.Net.Mail;

namespace atACC.ANI.Transactions
{
    public partial class MaterialReceiptView :  SearchFormBase2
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

        List<MaterialReceiptDTL> entPurchaseDtls;
        List<MaterialReceiptDTL> entOldPurchaseDtls;
        List<MaterialReceiptAdjustment> entMaterialReceiptAdjustments;
        List<MaterialReceiptAdjustment> entOldMaterialReceiptAdjustments;
        List<MaterialReceiptAnalysisDTL> entMaterialReceiptAnalysisDTLs;
        List<MaterialReceiptAnalysisDTL> entOldMaterialReceiptAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entPurchaseType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        MaterialReceiptHDR entMaterialReceiptHdr;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entPurchaseAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        WacHDR entWAC;
        SerializationHelper _serHelper;
        VoucherHDR entVoucherHdr;
        atLocalSettings localSett;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultPurchaseAccount, iDefaultPurchaseType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        bool blnSanctioningRequired = false;
        List<OrderMaterialReceiptMapping> entOrderMaterialReceiptMappingsOld;
        List<EstimationMaterialReceiptMapping> entEstimationMaterialReceiptMappingsOld;
        List<PurchaseMaterialReceiptMapping> entPurchaseMaterialReceiptMappingOld;
		ENMVMTTransactionType transType;
        int iBillMultirate;
		string sKeyChar = "";
        List<Agent> entAgents;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        DataTable dtOldEstMappDTL;
        DataTable dtOldEstMappHDR;
        DataTable dtOldOrdMappDTL;
        DataTable dtOldOrdMappHDR;
        DataTable dtOldPurchaseMappDTL;
        DataTable dtOldPurchaseMappHDR;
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
                decimal _GTSValue = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseDtls.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entPurchaseDtls.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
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
                decimal _GSValue = entPurchaseDtls.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entPurchaseDtls.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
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
			foreach(MaterialReceiptDTL purchaseDtl in entPurchaseDtls)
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

			//Adjust round of diff
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entPurchaseDtls.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				MaterialReceiptDTL pdtl = entPurchaseDtls.First();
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
        #region Constructor
        public MaterialReceiptView()
        {
            InitializeComponent();
            dgDetails.sGridID = "1FAE6E85-C5B1-4079-AE22-2B73137CEF73";
            db = atContext.CreateContext();
            _serHelper = new SerializationHelper();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_MaterialReceipt;
			transType = ENMVMTTransactionType.MaterialReceipt;
            bindPurchaseDtl.AddingNew += new AddingNewEventHandler(bindPurchaseDtl_AddingNew);
            localSett = new atLocalSettings();
            btnAgainstPO.Visible = GlobalFunctions.blnEnablePurchaseOrder;
            btnAgainstPE.Visible = GlobalFunctions.blnEnablePurchaseEstimation;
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

        }
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            SendEmail();
        }
        void mnuExport_Click(object sender, EventArgs e)
        {
            ExportMR();
        }
        void mnuImport_Click(object sender, EventArgs e)
        {
            ImportMR();
        }
        void bindPurchaseDtl_AddingNew(object sender, AddingNewEventArgs e)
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
            List<UpDownData> _Vouchers = db.MaterialReceiptHDRs.OrderByDescending(x => x.id)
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
            int _id = db.MaterialReceiptHDRs.Where(x => x.VoucherNo == sVNo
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
                
                entMaterialReceiptHdr = db.MaterialReceiptHDRs.Where(x => x.id == purchaseHdrID).SingleOrDefault();
            if (entMaterialReceiptHdr != null)
            {
                #region Add Inactive Accounts
                #region Supplier
                if (entCashorParty.Where(x => x.id == entMaterialReceiptHdr.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entMaterialReceiptHdr.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region PurchaseAccount
                if (entPurchaseAccounts.Where(x => x.id == entMaterialReceiptHdr.FK_PurchaseAccountID).ToList().Count == 0)
                {
                    AccountLedger _PurchaseAcc = new AccountLedger();
                    _PurchaseAcc = db.AccountLedgers.Where(x => x.id == entMaterialReceiptHdr.FK_PurchaseAccountID).SingleOrDefault();
                    entPurchaseAccounts.Add(_PurchaseAcc);
                    objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entMaterialReceiptHdr.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entMaterialReceiptHdr.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Agent
                if (entMaterialReceiptHdr.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entMaterialReceiptHdr.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entMaterialReceiptHdr.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion
                #endregion

                NewRecord = false;
                txtVoucherNo.Text = entMaterialReceiptHdr.VoucherNo;
                dtVoucherDate.Value = entMaterialReceiptHdr.VoucherDate.Value;
                txtRemarks.Text = entMaterialReceiptHdr.Remarks;
                cmbDepo.SelectedValue = entMaterialReceiptHdr.FK_DepoBranchID;
                txtAdnlRoundoff.Value = entMaterialReceiptHdr.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entMaterialReceiptHdr.FK_CashAccountID;
                cmbPurchaseAccount.SelectedValue = entMaterialReceiptHdr.FK_PurchaseAccountID;
                cmbCurrency.SelectedValue = entMaterialReceiptHdr.FK_CurrencyHdrID;
                cmbPurchaseType.SelectedValue = entMaterialReceiptHdr.FK_PurchaseType;
                dtPartyVoucherDate.Value = entMaterialReceiptHdr.PartyVoucherDate.ToDateTime();
                if (entMaterialReceiptHdr.FK_AgentID != null)
                { cmbAgent.SelectedValue = entMaterialReceiptHdr.FK_AgentID; }
                else { cmbAgent.SelectedIndex = -1; }
                if (!entMaterialReceiptHdr.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entMaterialReceiptHdr.Cancelled.toBool())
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
                txtExRate.Value2 = entMaterialReceiptHdr.ExRate.ToDecimal();
                txtDueDays.Value = entMaterialReceiptHdr.DueDays.ToDecimal();
                txtPartyName.Text = entMaterialReceiptHdr.PartysName;
                txtPartyVno.Text = entMaterialReceiptHdr.PartysVno;
                txtRemarks.Text = entMaterialReceiptHdr.Remarks;
                txtAddDiscAmount.Value = entMaterialReceiptHdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entMaterialReceiptHdr.AddnlDiscountPerc.ToDecimal();
                
                var CurrentDtl = (from pdtl in db.MaterialReceiptDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_MaterialReceiptHdrID == entMaterialReceiptHdr.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                });
                entPurchaseDtls = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldPurchaseDtls = new List<MaterialReceiptDTL>(entPurchaseDtls);
                entMaterialReceiptAdjustments = db.MaterialReceiptAdjustments.Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                entOldMaterialReceiptAdjustments = new List<MaterialReceiptAdjustment>(entMaterialReceiptAdjustments);
                entMaterialReceiptAnalysisDTLs = db.MaterialReceiptAnalysisDTLs.Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                entOldMaterialReceiptAnalysisDTLs = new List<MaterialReceiptAnalysisDTL>(entMaterialReceiptAnalysisDTLs);

                int hdrid = entMaterialReceiptHdr.id;
                foreach (MaterialReceiptDTL stkdtl in entPurchaseDtls)
                {
                    if (stkdtl.FK_ProductID != null)
                    {
                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.MaterialReceipt, stkdtl.FK_ProductID, entMaterialReceiptHdr.id, stkdtl.id);
                        #region Filling Order Mapping DTL
                        entOrderMaterialReceiptMappingsOld = db.OrderMaterialReceiptMappings
                .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                        OrderMaterialReceiptMapping piOrderMapp = entOrderMaterialReceiptMappingsOld
                            .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id && x.FK_MaterialReceiptDTLID == stkdtl.id).SingleOrDefault();
                        if (piOrderMapp != null)
                        {
                            stkdtl.PurchaseOrderHDRID = piOrderMapp.FK_PurchaseOrderHDRID;
                            stkdtl.PurchaseOrderDTLID = piOrderMapp.FK_PurchaseOrderDTLID;
                            bindPurchaseDtl.AllowNew = false;
                        }
                        #endregion
                        #region Filling Estimation Mapping DTL
                        entEstimationMaterialReceiptMappingsOld = db.EstimationMaterialReceiptMappings
                .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                        EstimationMaterialReceiptMapping piEstimationMapp = entEstimationMaterialReceiptMappingsOld
                            .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id && x.FK_MaterialReceiptDTLID == stkdtl.id).SingleOrDefault();
                        if (piEstimationMapp != null)
                        {
                            stkdtl.PurchaseEstimationHDRID = piEstimationMapp.FK_PurchaseEstimationHDRID;
                            stkdtl.PurchaseEstimationDTLID = piEstimationMapp.FK_PurchaseEstimationDTLID;
                            bindPurchaseDtl.AllowNew = false;
                        }
                        #endregion
                        #region Filling Purchase Material Receipt Mapping DTL
                        entPurchaseMaterialReceiptMappingOld = db.PurchaseMaterialReceiptMappings
                .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                        PurchaseMaterialReceiptMapping piMaterialReceiptMapp = entPurchaseMaterialReceiptMappingOld
                            .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id && x.FK_MaterialReceiptDTLID == stkdtl.id).SingleOrDefault();
                        if (piMaterialReceiptMapp != null)
                        {
                            stkdtl.PurchaseHDRID = piMaterialReceiptMapp.FK_PurchaseHDRID;
                            stkdtl.PurchaseDTLID = piMaterialReceiptMapp.FK_PurchaseDTLID;
                            bindPurchaseDtl.AllowNew = false;
                        }
                        #endregion
                    }
                }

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
                MaterialReceiptDTL invDTL = (MaterialReceiptDTL)dvRow.DataBoundItem;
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
            entPurchaseAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53 && x.id!=GlobalFunctions.iPurchaseReturnAccountID)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)    
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entAgents = db.Agents
               .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
               .OrderBy(x => x.Name).ToList();
            entAgents.Add(new Agent() { id = 0, Name = "None" });

            entMaterialReceiptHdr = new MaterialReceiptHDR();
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
            entPurchaseDtls = db.MaterialReceiptDTLs.Where("1=2").ToList();
            entOldPurchaseDtls = new List<MaterialReceiptDTL>(entPurchaseDtls);
            entMaterialReceiptAdjustments = db.MaterialReceiptAdjustments.Where("1=2").ToList();
            entOldMaterialReceiptAdjustments = new List<MaterialReceiptAdjustment>(entMaterialReceiptAdjustments);
            entMaterialReceiptAnalysisDTLs = db.MaterialReceiptAnalysisDTLs.Where("1=2").ToList();
            entOldMaterialReceiptAnalysisDTLs = new List<MaterialReceiptAnalysisDTL>(entMaterialReceiptAnalysisDTLs);
            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
            var entPartyNames = db.MaterialReceiptHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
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
			MaterialReceiptDTL purchaseDtl = new MaterialReceiptDTL();
			purchaseDtl = getCurrent();
			TaxCalculations(purchaseDtl, dgDetails.CurrentCell);
        }
        private void Clear()
        {
            try
            {
                entMaterialReceiptHdr = new MaterialReceiptHDR(); 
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
                dtVoucherDate.Value = DateTime.Now;
                entVoucherHdr = new VoucherHDR();  
                ApplyDefaultSettingstoCombos();
                CalcTotalAdjustments();
                ApplyLoginUserSettings();
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                dtOldEstMappDTL = new DataTable();
                dtOldEstMappHDR = new DataTable();
                dtOldOrdMappDTL = new DataTable();
                dtOldOrdMappHDR = new DataTable();
                dtOldPurchaseMappDTL = new DataTable();
                dtOldPurchaseMappHDR = new DataTable();
            }
            catch (Exception ex)
            {
                throw ex;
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
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.MaterialReceipt, iPurchaseTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entPurchaseDtls.Count > 0)
            {
                lblGross.Value = entPurchaseDtls.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entPurchaseDtls.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entPurchaseDtls.Sum(x => x.AddnlDiscount).ToDecimal();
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
            RecalculateAnalysis();
		}
        private void SelectProductDetails()
        {
            MaterialReceiptDTL purchaseDtl = (MaterialReceiptDTL)dgDetails.CurrentRow.DataBoundItem;
            if (purchaseDtl != null)
            {
                purchaseDtl.Rate = aniHelper.SelectRateFromProduct(purchaseDtl, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32())) / txtExRate.Value2;
                purchaseDtl.SalesRate = aniHelper.SelectRateFromProduct(purchaseDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32())) / txtExRate.Value2;
                purchaseDtl.InclusiveRate = purchaseDtl.Rate;
				if(purchaseDtl.Qty == null)
				{
					purchaseDtl.Qty = 1;
                    purchaseDtl.StickerQty = 1;
				}

            }
        }
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            MaterialReceiptDTL purchaseDtl = getCurrent();
            if (purchaseDtl != null)
            {
                int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
                prdToolTip.RefreshDetails(purchaseDtl.FK_ProductID.toInt32(), purchaseDtl.FK_BatchID, purchaseDtl.FK_UnitID, purchaseDtl.FK_RateID,
                    purchaseDtl.UserType1, purchaseDtl.UserType2, purchaseDtl.UserType3, purchaseDtl.UserType4, NumberFormat,ENMVMTTransactionType.Purchase,iDepoID);
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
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
            lblRoundoff.Format = NumberFormat;

            btnNewSupplier.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Supplier).MenuVisible.Value;
            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInMaterialReceipt);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInPurchase;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInPurchase;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameInPurchase;
            lblSuppliersNameCap.Visible = GlobalFunctions.blnPartyNameInPurchase;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;

            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            cmbDepo.Visible = GlobalFunctions.blnSubDepo;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;

            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;
            lblAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;
            cmbAgent.Visible = GlobalFunctions.blnShowAgentInPurchaseInvoice;

            txtLocalCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            atlblTot.Visible = !GlobalFunctions.blnMultiCurrency;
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
            decimal dblAdd = entMaterialReceiptAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entMaterialReceiptAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (MaterialReceiptDTL dtl in entPurchaseDtls) 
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
            foreach (MaterialReceiptAdjustment adj in entMaterialReceiptAdjustments)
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
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entMaterialReceiptAnalysisDTLs.Count == 0)
            {
                entMaterialReceiptAnalysisDTLs.Add(new MaterialReceiptAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (MaterialReceiptAnalysisDTL dtl in entMaterialReceiptAnalysisDTLs)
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
            int hdrid = entMaterialReceiptHdr.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.MaterialReceipt, entMaterialReceiptHdr.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.MaterialReceipt);
            
            //UpdateReferenceBarcodeRates
            foreach (MaterialReceiptDTL purchaseDtl in entPurchaseDtls)
            {
                if (purchaseDtl.FK_ProductID != null)
                {
                    aniHelper.UpdateReferenceBarcodeRates(hdrid, purchaseDtl.id, ENMVMTTransactionType.MaterialReceipt, true);
                }
            }
            // Deleting Order Mappings
            foreach (OrderMaterialReceiptMapping mapp in entOrderMaterialReceiptMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting  Estimation Mappings
            foreach (EstimationMaterialReceiptMapping mapp in entEstimationMaterialReceiptMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting Purchase Material Receipt Mapping
            foreach (PurchaseMaterialReceiptMapping mapp in entPurchaseMaterialReceiptMappingOld)
            {
                db.DeleteObject(mapp);
            }
            foreach (MaterialReceiptDTL purchaseDtl in entPurchaseDtls)
            {
				if(purchaseDtl.FK_ProductID != null)
				{
					db.MaterialReceiptDTLs.DeleteObject(purchaseDtl);
					aniHelper.DeleteInventory(ref db, transType, entMaterialReceiptHdr, purchaseDtl);
				}
            }
            foreach (MaterialReceiptAdjustment purchaseAdj in entMaterialReceiptAdjustments)
            {
                db.MaterialReceiptAdjustments.DeleteObject(purchaseAdj);
            }
            foreach (MaterialReceiptAnalysisDTL purchaseAnalysis in entMaterialReceiptAnalysisDTLs)
            {
                db.MaterialReceiptAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            
            
            db.MaterialReceiptHDRs.DeleteObject(entMaterialReceiptHdr);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entMaterialReceiptHdr.Cancelled = true;
			int hdrid = entMaterialReceiptHdr.id;
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.MaterialReceipt);
            //UpdateReferenceBarcodeRates
            foreach (MaterialReceiptDTL purchaseDtl in entPurchaseDtls)
            {
                if (purchaseDtl.FK_ProductID != null)
                {
                    aniHelper.UpdateReferenceBarcodeRates(hdrid, purchaseDtl.id, ENMVMTTransactionType.MaterialReceipt, true);
                }
            }
            foreach (MaterialReceiptDTL purchaseDtl in entPurchaseDtls)
			{
				if(purchaseDtl.FK_ProductID != null)
				{
					aniHelper.DeleteInventory(ref db, transType, entMaterialReceiptHdr, purchaseDtl);
				}
			}
            // Deleting Order Mappings
            foreach (OrderMaterialReceiptMapping mapp in entOrderMaterialReceiptMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting  Estimation Mappings
            foreach (EstimationMaterialReceiptMapping mapp in entEstimationMaterialReceiptMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting Purchase Material Receipt Mapping
            foreach (PurchaseMaterialReceiptMapping mapp in entPurchaseMaterialReceiptMappingOld)
            {
                db.DeleteObject(mapp);
            }
            db.ObjectStateManager.ChangeObjectState(entMaterialReceiptHdr, System.Data.EntityState.Modified);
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
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToChangeTheMultiRateOfAllItems, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (MaterialReceiptDTL salesDtl in entPurchaseDtls)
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
        private void AssignMaterialReceiptHDR()
        {
            entMaterialReceiptHdr.ContextID = iContextID;
            entMaterialReceiptHdr.LocationID = GlobalFunctions.LoginLocationID;
            entMaterialReceiptHdr.LoginUserID = GlobalFunctions.LoginUserID;
            entMaterialReceiptHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entMaterialReceiptHdr.VoucherNo = txtVoucherNo.Text;
            entMaterialReceiptHdr.VoucherDate = dtVoucherDate.Value;
            entMaterialReceiptHdr.Remarks = txtRemarks.Text;
            entMaterialReceiptHdr.FK_DepoBranchID = cmbDepo.SelectedValue.ToString2().ToInt32();
            entMaterialReceiptHdr.GrandTotal = lblGrandTotal.Value;
            entMaterialReceiptHdr.AddnlRoundoff = txtAdnlRoundoff.Value;
            entMaterialReceiptHdr.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();

            entMaterialReceiptHdr.FK_PurchaseType = cmbPurchaseType.SelectedValue.ToString2().ToInt32();
            entMaterialReceiptHdr.FK_PurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
            entMaterialReceiptHdr.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
            entMaterialReceiptHdr.ExRate = txtExRate.Value2;
            entMaterialReceiptHdr.DueDays = txtDueDays.Value;
            entMaterialReceiptHdr.PartysName = txtPartyName.Text;
            entMaterialReceiptHdr.PartysVno = txtPartyVno.Text;
            entMaterialReceiptHdr.AddnlDiscount = txtAddDiscAmount.Value;
            entMaterialReceiptHdr.AddnlDiscountPerc = txtAddDiscPerc.Value;
            entMaterialReceiptHdr.PartyVoucherDate = dtPartyVoucherDate.Value;
            if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
            {
                entMaterialReceiptHdr.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entMaterialReceiptHdr.FK_AgentID = null;
            }
        }
        public void ExportMR()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Material Receipt files (*.mrt)|*.mrt";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entPurchaseDtls != null && entPurchaseDtls.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    MaterialReceiptSerialize _purchaseSerialize = new MaterialReceiptSerialize();
                    AssignMaterialReceiptHDR();
                    _purchaseSerialize.entMaterialReceiptHDR = entMaterialReceiptHdr;
                    _purchaseSerialize.entMaterialReceiptDTLs = entPurchaseDtls;
                    _purchaseSerialize.entMaterialReceiptAdjustments = entMaterialReceiptAdjustments;
                    _purchaseSerialize.entMaterialReceiptAnalysisDTLs = entMaterialReceiptAnalysisDTLs;
                    _purchaseSerialize.VoucherNo = txtVoucherNo.Text;
                    _purchaseSerialize.VoucherDate = dtVoucherDate.Value;
                    _purchaseSerialize.Party = cmbParty.Text;
                    _serHelper.ExportMaterialReceipt(_purchaseSerialize, svDlg.FileName);
                }
            }
        }
        public void ImportMR()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Material Receipt (*.mrt)|*.mrt";
            if (opnDlg.ShowDialog() == DialogResult.OK)
            {
                MaterialReceiptSerialize _purchaseSerialize = new MaterialReceiptSerialize();
                _purchaseSerialize = _serHelper.ImportMaterialReceipt(opnDlg.FileName);
                if (_purchaseSerialize != null)
                {
                    entMaterialReceiptHdr = _purchaseSerialize.entMaterialReceiptHDR;
                    entPurchaseDtls = _purchaseSerialize.entMaterialReceiptDTLs;
                    entMaterialReceiptAdjustments = _purchaseSerialize.entMaterialReceiptAdjustments;
                    entMaterialReceiptAnalysisDTLs = _purchaseSerialize.entMaterialReceiptAnalysisDTLs;
                    entMaterialReceiptHdr.id = 0;
                    foreach (MaterialReceiptDTL dtl in entPurchaseDtls)
                    {
                        dtl.id = 0;
                        dtl.FK_MaterialReceiptHdrID = 0;
                    }
                    foreach (MaterialReceiptAdjustment dtl in entMaterialReceiptAdjustments)
                    {
                        dtl.id = 0;
                        dtl.FK_MaterialReceiptHDRID = 0;
                    }
                    foreach (MaterialReceiptAnalysisDTL dtl in entMaterialReceiptAnalysisDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_MaterialReceiptHDRID = 0;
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
                    string sPath = Application.StartupPath + "\\Temp\\MaterialReceipt_" + txtVoucherNo.Text + ".mrt";
                    string sExportPath = Application.StartupPath + "\\Temp\\MaterialReceipt_" + txtVoucherNo.Text + ".pdf";
                    MaterialReceiptSerialize _purchaseSerialize = new MaterialReceiptSerialize();
                    AssignMaterialReceiptHDR(); 
                    _purchaseSerialize.entMaterialReceiptHDR = entMaterialReceiptHdr;
                    _purchaseSerialize.entMaterialReceiptDTLs = entPurchaseDtls;
                    _purchaseSerialize.entMaterialReceiptAdjustments = entMaterialReceiptAdjustments;
                    _purchaseSerialize.entMaterialReceiptAnalysisDTLs = entMaterialReceiptAnalysisDTLs;
                    _purchaseSerialize.VoucherNo = txtVoucherNo.Text;
                    _purchaseSerialize.VoucherDate = dtVoucherDate.Value;
                    _purchaseSerialize.Party = cmbParty.Text;
                    _serHelper.ExportMaterialReceipt(_purchaseSerialize, sPath);
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    _mailHelper.sSubject = "Material Receipt Voucher No: " + txtVoucherNo.Text;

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
                    if (entMaterialReceiptHdr.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.PrintOut(MessageKeys.MsgMaterialReceipt, entMaterialReceiptHdr.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), true, sExportPath);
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
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindPurchaseDtl.AllowNew) { return; } 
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
        private MaterialReceiptDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    MaterialReceiptDTL purchaseDtl = (MaterialReceiptDTL)dgDetails.CurrentRow.DataBoundItem;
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
                
                entPurchaseDtls = db.MaterialReceiptDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscount;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscount;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscount;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTax;
                col_ExciseAmount.Visible = GlobalFunctions.blnExiseDuty;

                col_VATAmount.Visible = GlobalFunctions.blnVAT;
                col_VATPerc.Visible = GlobalFunctions.blnVAT;
                col_Tax1Amount.Visible = GlobalFunctions.blnTax1;
                col_Tax1Perc.Visible = GlobalFunctions.blnTax1;
                col_Tax2Amount.Visible = GlobalFunctions.blnTax2;
                col_Tax2Perc.Visible = GlobalFunctions.blnTax2;
                col_Tax3Amount.Visible = GlobalFunctions.blnTax3;
                col_Tax3Perc.Visible = GlobalFunctions.blnTax3;
                col_FreeQty.Visible = GlobalFunctions.blnFreeReceipts;
                colStickerQty.Visible = GlobalFunctions.blnStickerQtyInPurchase;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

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
				col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInPurchase;
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;

                if (col_InclusiveRate.Visible)
                {
                    col_InclusiveRate.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                }
                col_Rate.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                col_Amount.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                col_NetAmount.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                col_Rate.Visible = col_Amount.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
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
                col_SlabDiscPerc.DefaultCellStyle.Format = NumberFormat;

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

            }
            catch (Exception)
            {

                throw;
            }

        }
        private void ShowNewBatch(string BatchName)
        {
            MaterialReceiptDTL purchaseDtl = getCurrent();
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
            MaterialReceiptDTL purchaseDtl = getCurrent();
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
            MaterialReceiptDTL pdtl = getCurrent();
			if(pdtl != null)
            {
                if (iBillMultirate != 0)
                {
                    pdtl.FK_RateID = iBillMultirate;
                }
				aniHelper.FillProductDetailsFromID(_ProductID, pdtl, db, ENMVMTTransactionType.Purchase, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
				pdtl.Rate /= txtExRate.Value2;
				pdtl.InclusiveRate /= txtExRate.Value2;
				pdtl.SalesRate /= txtExRate.Value2;
				pdtl.AddnlDiscPerc = txtAddDiscPerc.Value;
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
                MaterialReceiptDTL purchaseDtl = getCurrent();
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
                // dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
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
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.MaterialReceipt, out serialString, out iSerialProductID))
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
                this.Text = MessageKeys.MsgMaterialReceipt;
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
				dtPartyVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtPartyVoucherDate.MaxDate = DateTime.Now.ToEnd();
                ShareButton.Visible = true;
                lblGrandTotal.Visible = atlblTot.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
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
                if (entPurchaseDtls.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepo.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbPurchaseType.SelectedValue == null) { errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected); cmbPurchaseType.Focus(); return false; }
                if (cmbPurchaseAccount.SelectedValue == null) { errProvider.SetError(cmbPurchaseAccount, MessageKeys.MsgPurchaseAccountMustBeSelected); cmbPurchaseAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                bool blnisCallFromPI = false;
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    MaterialReceiptDTL purchasedtl = (MaterialReceiptDTL)drow.DataBoundItem;
                    if (purchasedtl != null && purchasedtl.FK_ProductID != null)
                    {
                        if (purchasedtl.PurchaseHDRID != null)
                        {
                            blnisCallFromPI = true;
                        }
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
                    }
                }
                if (GlobalFunctions.blnBlockDirectMaterialReceipt && blnisCallFromPI == false)
                {
                    MessageBox.Show("Direct material Receipt entry blocked for this user!");
                    return false;
                }
                List<String> RefVouchers = (from mrpimapp in db.MaterialReceiptPurchaseMappings
                               join pi in db.PurchaseHDRs on mrpimapp.FK_PurchaseHDRID equals pi.id
                               where mrpimapp.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id
                               select pi.VoucherNo).Distinct().ToList();
                if (RefVouchers.Count > 0)
                {
                    string sMsg = "This invoice has references to following Purchase Invoices, You must update these vouchers too. Do you want to continue?";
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
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }
                #region Sanctioning
                if (!blnSanctioningRequired)
                {
                    entMaterialReceiptHdr.Sanctioned = true;
                }
                else
                {
                    entMaterialReceiptHdr.Sanctioned = false;
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                AssignMaterialReceiptHDR();
                if (NewRecord)
                {
                    db.MaterialReceiptHDRs.AddObject(entMaterialReceiptHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entMaterialReceiptHdr, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldPurchaseDtls.Select(x => new { id = x.id });
                var a2 = entPurchaseDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    MaterialReceiptDTL delItem = entOldPurchaseDtls.Where(x => x.id == deletedItem.id).First();
                    db.MaterialReceiptDTLs.DeleteObject(delItem);
                    entPurchaseDtls.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entMaterialReceiptHdr, delItem);
                    aniHelper.UpdateReferenceBarcodeRates(entMaterialReceiptHdr.id, delItem.id, ENMVMTTransactionType.MaterialReceipt, true);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldMaterialReceiptAdjustments.Select(x => new { id = x.id });
                var ad2 = entMaterialReceiptAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    MaterialReceiptAdjustment addelItem = entOldMaterialReceiptAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.MaterialReceiptAdjustments.DeleteObject(addelItem);
                    entMaterialReceiptAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldMaterialReceiptAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entMaterialReceiptAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    MaterialReceiptAnalysisDTL andelItem = entOldMaterialReceiptAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.MaterialReceiptAnalysisDTLs.DeleteObject(andelItem);
                    entMaterialReceiptAnalysisDTLs.Remove(andelItem);
                }
                #endregion
				#region Adding or Updating PurchaseDtls
				foreach(MaterialReceiptDTL purchaseDtl in bindPurchaseDtl.List)
				{
					if(purchaseDtl.FK_ProductID != null)
					{
						purchaseDtl.FK_MaterialReceiptHdrID = entMaterialReceiptHdr.id;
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
						if(db.MaterialReceiptDTLs.Where(x => x.id == purchaseDtl.id).ToList().Count == 0)
						{
							db.MaterialReceiptDTLs.AddObject(purchaseDtl);
							aniHelper.SaveInventory(ref db, transType, entMaterialReceiptHdr, purchaseDtl);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(purchaseDtl, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entMaterialReceiptHdr, purchaseDtl);
						}
					}
				}
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entPurchaseDtls.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entMaterialReceiptHdr.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    foreach (MaterialReceiptDTL materialReceiptDTL in bindPurchaseDtl.List)
                    {
                        if (materialReceiptDTL.FK_ProductID != null && materialReceiptDTL.PurchaseDTLID == null)
                        {
                            SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.MaterialReceipt);
                        }
                    }
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (MaterialReceiptAdjustment adjustmentDtl in entMaterialReceiptAdjustments)
                {
                        adjustmentDtl.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.MaterialReceiptAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.MaterialReceiptAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (MaterialReceiptAnalysisDTL anlysisdtl in entMaterialReceiptAnalysisDTLs)
                {
                    anlysisdtl.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.MaterialReceiptAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.MaterialReceiptAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.MaterialReceipt, entMaterialReceiptHdr.id);
                }
                #endregion
                db.SaveChanges();
                
                db = atContext.CreateContext();
                #region Adding or Updating Mappings
                entOrderMaterialReceiptMappingsOld = db.OrderMaterialReceiptMappings
                 .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                // Deleting Old Mappings
                foreach (OrderMaterialReceiptMapping mapp in entOrderMaterialReceiptMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (MaterialReceiptDTL materialReceiptDTL in bindPurchaseDtl.List)
                {
                    if (materialReceiptDTL.FK_ProductID != null && materialReceiptDTL.PurchaseOrderDTLID!=null)
                    {

                        OrderMaterialReceiptMapping NewMapp = new OrderMaterialReceiptMapping();
                        NewMapp.FK_PurchaseOrderHDRID = materialReceiptDTL.PurchaseOrderHDRID;
                        NewMapp.FK_PurchaseOrderDTLID = materialReceiptDTL.PurchaseOrderDTLID;
                        NewMapp.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                        NewMapp.FK_MaterialReceiptDTLID = materialReceiptDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.OrderMaterialReceiptMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                #region Adding or Updating PurchaseEstimation Mapping
                entEstimationMaterialReceiptMappingsOld = db.EstimationMaterialReceiptMappings
                 .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                // Deleting Old Mappings
                foreach (EstimationMaterialReceiptMapping mapp in entEstimationMaterialReceiptMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (MaterialReceiptDTL materialReceiptDTL in bindPurchaseDtl.List)
                {
                    if (materialReceiptDTL.FK_ProductID != null && materialReceiptDTL.PurchaseEstimationDTLID!=null)
                    {
                        EstimationMaterialReceiptMapping NewMapp = new EstimationMaterialReceiptMapping();
                        NewMapp.FK_PurchaseEstimationHDRID = materialReceiptDTL.PurchaseEstimationHDRID;
                        NewMapp.FK_PurchaseEstimationDTLID = materialReceiptDTL.PurchaseEstimationDTLID;
                        NewMapp.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                        NewMapp.FK_MaterialReceiptDTLID = materialReceiptDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.EstimationMaterialReceiptMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                #region Adding or Updating Purchase Material Receipt Mapping
                entPurchaseMaterialReceiptMappingOld = db.PurchaseMaterialReceiptMappings
                 .Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).ToList();
                // Deleting Old Mappings
                foreach (PurchaseMaterialReceiptMapping mapp in entPurchaseMaterialReceiptMappingOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (MaterialReceiptDTL materialReceiptDTL in bindPurchaseDtl.List)
                {
                    if (materialReceiptDTL.FK_ProductID != null && materialReceiptDTL.PurchaseDTLID != null)
                    {
                        PurchaseMaterialReceiptMapping NewMapp = new PurchaseMaterialReceiptMapping();
                        NewMapp.FK_PurchaseHDRID = materialReceiptDTL.PurchaseHDRID;
                        NewMapp.FK_PurchaseDTLID = materialReceiptDTL.PurchaseDTLID;
                        NewMapp.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                        NewMapp.FK_MaterialReceiptDTLID = materialReceiptDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.PurchaseMaterialReceiptMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                db.SaveChanges(); // Save Changes For Mappings
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
                    aniHelper.RevertPreviousQty(ref db, iContextID, entMaterialReceiptHdr.id, ENMVMTTransactionType.MaterialReceipt);
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entMaterialReceiptHdr.id, deletedItem.id, ENMVMTTransactionType.MaterialReceipt);
                    }
                }

                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.MaterialReceipt, entMaterialReceiptHdr.id);
                int i = 1;
                foreach (MaterialReceiptDTL materialReceiptDtl in bindPurchaseDtl.List)
                {
                    if (materialReceiptDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)materialReceiptDtl;
                        aniHelper.CreateNewBarcode(i, ref db, entMaterialReceiptHdr, inventoryDtl, ENMVMTTransactionType.MaterialReceipt);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                if (GlobalFunctions.blnPrintBarcodeLabelsPurchase)
                {
                    BarcodeClick();
                }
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
					if(updEx.InnerException.Message.Contains("UC_MaterialReceiptVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbPurchaseType.SelectedValue.ToInt32();
                            MaterialReceiptHDR _Purchase = db.MaterialReceiptHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_PurchaseType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType =(int)ENMVMTTransactionType.MaterialReceipt;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbPurchaseType.SelectedValue == null)
            {
                errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected);
                return false;
            }
            if (entMaterialReceiptHdr.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Material Receipt", entMaterialReceiptHdr.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;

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
                entWAC = db.WacHDRs.Where(x => x.FK_PurchaseHDRID == entMaterialReceiptHdr.id).SingleOrDefault();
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
        private bool MaterialReceiptView_atBarcodePrint(object source)
        {
            if (entMaterialReceiptHdr.id == 0)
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
            return barcodeHelper.PrintBarcode(ref db, inventoryDTL,entMaterialReceiptHdr.id,ENMVBarcodeTransactions.MaterialReceipt);
        }
		private void MaterialReceiptView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
			ApplyLoginUserSettings();
		}
		private bool MaterialReceiptView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entMaterialReceiptHdr.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.MaterialReceipt, dtVoucherDate.Value, entMaterialReceiptHdr.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            entWAC = db.WacHDRs.Where(x => x.FK_MaterialReceiptHDRID == entMaterialReceiptHdr.id).SingleOrDefault();
            if (entWAC != null)
            {
                atMessageBox.Show(MessageKeys.MsgCannotEditThisTransactionAsReferenceExistInWAC + " ( " + MessageKeys.MsgWACVoucherNo + " : " + entWAC.VoucherNo + " )");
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entMaterialReceiptHdr.id, ENMVMTTransactionType.MaterialReceipt);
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
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Product.Name];
                        SelectProductDetails();
                        ANICommon.ShowSerialNumbers(getCurrent(), entMaterialReceiptHdr.id, ENMVMTTransactionType.MaterialReceipt);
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
                
                MaterialReceiptDTL pdtl = getCurrent();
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                MaterialReceiptDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    pdtl.StickerQty = pdtl.Qty;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                MaterialReceiptDTL pdtl = getCurrent();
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
            CalcNetTotal();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
           
            
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                depotWiseStockControl.ShowDepoWiseStock(getCurrent(), sQtyFormat, sqlHelper);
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_SpcialDiscount.Name || dgDetails.CurrentCell.OwningColumn.Name == col_SpcialDiscountPerc.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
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
                    entPurchaseDtls.Insert(dgDetails.CurrentRow.Index, new MaterialReceiptDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //MaterialReceiptDTL pdtl = (MaterialReceiptDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
            frmMaterialReceiptAdditional frm = new frmMaterialReceiptAdditional(entMaterialReceiptHdr);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            MaterialReceiptAdjustmentView frm = new MaterialReceiptAdjustmentView(entMaterialReceiptAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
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
            foreach (MaterialReceiptDTL dtl in entPurchaseDtls)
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
                frmMaterialReceiptAnalysis frm = new frmMaterialReceiptAnalysis(entMaterialReceiptAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
                        printInvoice.SetPrintFormat("Material Receipt", cmbPurchaseType.SelectedValue.ToString().ToInt32());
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
                    case Keys.F10:
                         ANICommon.ShowSerialNumbers(getCurrent(), entMaterialReceiptHdr.id, ENMVMTTransactionType.MaterialReceipt);
                         CalcRowAmount();
                         CalcNetTotal();
                        break;
                    case Keys.A:
                        btnNewAgent_Click(sender, e);
                        break;
                }
                return;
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
        private void btnAgainstPO_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }

            OrderMaterialReceiptMappingView frm = new OrderMaterialReceiptMappingView(entMaterialReceiptHdr, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldOrdMappHDR, dtOldOrdMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromPO(frm.dtMappDTL, frm.dtMappHDR);
                dtOldOrdMappHDR = frm.dtMappHDR;
                dtOldOrdMappDTL = frm.dtMappDTL;
            }
        }
        private void btnAgainstPE_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }

            EstimationMaterialReceiptMappingView frm = new EstimationMaterialReceiptMappingView(entMaterialReceiptHdr, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldEstMappHDR, dtOldEstMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromPE(frm.dtMappDTL, frm.dtMappHDR);
                dtOldEstMappHDR = frm.dtMappHDR;
                dtOldEstMappDTL = frm.dtMappDTL;
            }
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }

            PurchaseMRMappingView frm = new PurchaseMRMappingView(entMaterialReceiptHdr, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldPurchaseMappHDR, dtOldPurchaseMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromPI(frm.dtMappDTL, frm.dtMappHDR);
                dtOldPurchaseMappHDR = frm.dtMappHDR;
                dtOldPurchaseMappDTL = frm.dtMappDTL;
            }
        }
        #endregion
        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entMaterialReceiptHdr.Cancelled.toBool())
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
        #region CallingFrom PO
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
                entMaterialReceiptHdr.DocThru = hdr.DocThru;
                entMaterialReceiptHdr.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_PurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entMaterialReceiptHdr.Mode = hdr.Mode;
                entMaterialReceiptHdr.Note1 = hdr.Note1;
                entMaterialReceiptHdr.Note2 = hdr.Note2;
                entMaterialReceiptHdr.Note3 = hdr.Note3;
                entMaterialReceiptHdr.Note4 = hdr.Note4;
                entMaterialReceiptHdr.Note5 = hdr.Note5;
                entMaterialReceiptHdr.Transport = hdr.Transport;
                entMaterialReceiptHdr.Cases = hdr.Cases;
                entMaterialReceiptHdr.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entMaterialReceiptHdr.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<PurchaseOrderAdjustment> entPurchaseOrderAdjustments = db.PurchaseOrderAdjustments.Where(x => x.FK_PurchaseOrderHDRID == ipurchaseOrderHdrID).ToList();
                entMaterialReceiptAdjustments.Clear();
                foreach (PurchaseOrderAdjustment adj in entPurchaseOrderAdjustments)
                {
                    MaterialReceiptAdjustment piAdj = new MaterialReceiptAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                    entMaterialReceiptAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<PurchaseOrderAnalysisDTL> entPurchaseOrderAnalysis = db.PurchaseOrderAnalysisDTLs.Where(x => x.FK_PurchaseOrderHDRID == ipurchaseOrderHdrID).ToList();
                entMaterialReceiptAnalysisDTLs.Clear();
                foreach (PurchaseOrderAnalysisDTL analysis in entPurchaseOrderAnalysis)
                {
                    MaterialReceiptAnalysisDTL piAnalysis = new MaterialReceiptAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                    entMaterialReceiptAnalysisDTLs.Add(piAnalysis);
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
                MaterialReceiptDTL materialReceiptDtl = new MaterialReceiptDTL();
                materialReceiptDtl.FK_ProductID = Orderdtl.FK_ProductID;
                materialReceiptDtl.PurchaseOrderHDRID = Orderdtl.FK_PurchaseOrderHDRID;
                materialReceiptDtl.PurchaseOrderDTLID = Orderdtl.id;
                materialReceiptDtl.ProductCode = p.Code;
                materialReceiptDtl.ProductName = p.Name;
                materialReceiptDtl.ItemNote = Orderdtl.ItemNote;
                materialReceiptDtl.FK_BatchID = Orderdtl.FK_BatchID;
                materialReceiptDtl.FK_UnitID = Orderdtl.FK_UnitID;
                materialReceiptDtl.FK_RateID = Orderdtl.FK_RateID;
                materialReceiptDtl.UserType1 = Orderdtl.UserType1;
                materialReceiptDtl.UserType2 = Orderdtl.UserType2;
                materialReceiptDtl.UserType3 = Orderdtl.UserType3;
                materialReceiptDtl.UserType4 = Orderdtl.UserType4;
                materialReceiptDtl.Rate = Orderdtl.Rate;
                materialReceiptDtl.Qty = drow["CurrentOrderQty"].ToString().ToDecimal();
                materialReceiptDtl.Amount = Orderdtl.Amount;
                materialReceiptDtl.SlabDiscountPerc = Orderdtl.SlabDiscountPerc;
                materialReceiptDtl.SlabDiscount = Orderdtl.SlabDiscount;
                materialReceiptDtl.AddnlDiscount = Orderdtl.AddnlDiscount;
                materialReceiptDtl.TaxableAmount = Orderdtl.TaxableAmount;
                materialReceiptDtl.CGSTPerc = Orderdtl.CGSTPerc;
                materialReceiptDtl.CGSTAmount = Orderdtl.CGSTAmount;
                materialReceiptDtl.SGSTPerc = Orderdtl.SGSTPerc;
                materialReceiptDtl.SGSTAmount = Orderdtl.SGSTAmount;
                materialReceiptDtl.IGSTPerc = Orderdtl.IGSTPerc;
                materialReceiptDtl.IGSTAmount = Orderdtl.IGSTAmount;
                materialReceiptDtl.VATPerc = Orderdtl.VATPerc;
                materialReceiptDtl.VATAmount = Orderdtl.VATAmount;
                materialReceiptDtl.ExcisePerc = Orderdtl.ExcisePerc;
                materialReceiptDtl.ExciseAmount = Orderdtl.ExciseAmount;
                materialReceiptDtl.Tax1Perc = Orderdtl.Tax1Perc;
                materialReceiptDtl.Tax1Amount = Orderdtl.Tax1Amount;
                materialReceiptDtl.Tax2Perc = Orderdtl.Tax2Perc;
                materialReceiptDtl.Tax2Amount = Orderdtl.Tax2Amount;
                materialReceiptDtl.Tax3Perc = Orderdtl.Tax3Perc;
                materialReceiptDtl.Tax3Amount = Orderdtl.Tax3Amount;
                materialReceiptDtl.AddnlTaxPerc = Orderdtl.AddnlTaxPerc;
                materialReceiptDtl.AddnlTaxAmount = Orderdtl.AddnlTaxAmount;
                materialReceiptDtl.InclusiveRate = Orderdtl.InclusiveRate;
                materialReceiptDtl.NetAmount = Orderdtl.NetAmount;
              //  materialReceiptDtl.FK_ProductRateID = Orderdtl.FK_ProductRateID;
                materialReceiptDtl.DiscountPerc = Orderdtl.DiscountPerc;
                materialReceiptDtl.SpcialDiscount = Orderdtl.SpcialDiscount;
                materialReceiptDtl.AddnlDiscPerc = Orderdtl.AddnlDiscPerc;
                materialReceiptDtl.FreeQty = drow["CurrentOrderFreeQty"].ToString().ToDecimal();
                materialReceiptDtl.FK_TAX1SlabID = Orderdtl.FK_TAX1SlabID;
                materialReceiptDtl.FK_TAX2SlabID = Orderdtl.FK_TAX2SlabID;
                materialReceiptDtl.FK_TAX3SlabID = Orderdtl.FK_TAX3SlabID;
                materialReceiptDtl.FK_AddnlTaxSlabID = Orderdtl.FK_AddnlTaxSlabID;
                materialReceiptDtl.FK_VATSlabID = Orderdtl.FK_VATSlabID;
                materialReceiptDtl.FK_DiscountSlabID = Orderdtl.FK_DiscountSlabID;
                materialReceiptDtl.FK_ExciseSlabID = Orderdtl.FK_ExciseSlabID;
                materialReceiptDtl.FK_GSTSlabID = Orderdtl.FK_GSTSlabID;
                materialReceiptDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.PurchaseOrder, materialReceiptDtl.FK_ProductID, materialReceiptDtl.PurchaseOrderHDRID, materialReceiptDtl.PurchaseOrderDTLID);
                entPurchaseDtls.Add(materialReceiptDtl);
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
            if (entMaterialReceiptHdr != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entMaterialReceiptHdr.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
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
                entMaterialReceiptHdr.DocThru = hdr.DocThru;
                entMaterialReceiptHdr.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_PurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entMaterialReceiptHdr.Mode = hdr.Mode;
                entMaterialReceiptHdr.Note1 = hdr.Note1;
                entMaterialReceiptHdr.Note2 = hdr.Note2;
                entMaterialReceiptHdr.Note3 = hdr.Note3;
                entMaterialReceiptHdr.Note4 = hdr.Note4;
                entMaterialReceiptHdr.Note5 = hdr.Note5;
                entMaterialReceiptHdr.Transport = hdr.Transport;
                entMaterialReceiptHdr.Cases = hdr.Cases;
                entMaterialReceiptHdr.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entMaterialReceiptHdr.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<PurchaseEstimationAdjustment> entPurchaseEstimationAdjustments = db.PurchaseEstimationAdjustments.Where(x => x.FK_PurchaseEstimationHDRID == ipurchaseEstimationHdrID).ToList();
                entMaterialReceiptAdjustments.Clear();
                foreach (PurchaseEstimationAdjustment adj in entPurchaseEstimationAdjustments)
                {
                    MaterialReceiptAdjustment piAdj = new MaterialReceiptAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                    entMaterialReceiptAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<PurchaseEstimationAnalysisDTL> entPurchaseEstimationAnalysis = db.PurchaseEstimationAnalysisDTLs.Where(x => x.FK_PurchaseEstimationHDRID == ipurchaseEstimationHdrID).ToList();
                entMaterialReceiptAnalysisDTLs.Clear();
                foreach (PurchaseEstimationAnalysisDTL analysis in entPurchaseEstimationAnalysis)
                {
                    MaterialReceiptAnalysisDTL piAnalysis = new MaterialReceiptAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                    entMaterialReceiptAnalysisDTLs.Add(piAnalysis);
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
                MaterialReceiptDTL materialReceiptDtl = new MaterialReceiptDTL();
                materialReceiptDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                materialReceiptDtl.PurchaseEstimationHDRID = Estimationdtl.FK_PurchaseEstimationHdrID;
                materialReceiptDtl.PurchaseEstimationDTLID = Estimationdtl.id;
                materialReceiptDtl.ProductCode = p.Code;
                materialReceiptDtl.ProductName = p.Name;
                materialReceiptDtl.ItemNote = Estimationdtl.ItemNote;
                materialReceiptDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                materialReceiptDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                materialReceiptDtl.FK_RateID = Estimationdtl.FK_RateID;
                materialReceiptDtl.UserType1 = Estimationdtl.UserType1;
                materialReceiptDtl.UserType2 = Estimationdtl.UserType2;
                materialReceiptDtl.UserType3 = Estimationdtl.UserType3;
                materialReceiptDtl.UserType4 = Estimationdtl.UserType4;
                materialReceiptDtl.Rate = Estimationdtl.Rate;
                materialReceiptDtl.Qty = drow["CurrentEstimationQty"].ToString().ToDecimal();
                materialReceiptDtl.Amount = Estimationdtl.Amount;
                materialReceiptDtl.SlabDiscountPerc = Estimationdtl.SlabDiscountPerc;
                materialReceiptDtl.SlabDiscount = Estimationdtl.SlabDiscount;
                materialReceiptDtl.AddnlDiscount = Estimationdtl.AddnlDiscount;
                materialReceiptDtl.TaxableAmount = Estimationdtl.TaxableAmount;
                materialReceiptDtl.CGSTPerc = Estimationdtl.CGSTPerc;
                materialReceiptDtl.CGSTAmount = Estimationdtl.CGSTAmount;
                materialReceiptDtl.SGSTPerc = Estimationdtl.SGSTPerc;
                materialReceiptDtl.SGSTAmount = Estimationdtl.SGSTAmount;
                materialReceiptDtl.IGSTPerc = Estimationdtl.IGSTPerc;
                materialReceiptDtl.IGSTAmount = Estimationdtl.IGSTAmount;
                materialReceiptDtl.VATPerc = Estimationdtl.VATPerc;
                materialReceiptDtl.VATAmount = Estimationdtl.VATAmount;
                materialReceiptDtl.ExcisePerc = Estimationdtl.ExcisePerc;
                materialReceiptDtl.ExciseAmount = Estimationdtl.ExciseAmount;
                materialReceiptDtl.Tax1Perc = Estimationdtl.Tax1Perc;
                materialReceiptDtl.Tax1Amount = Estimationdtl.Tax1Amount;
                materialReceiptDtl.Tax2Perc = Estimationdtl.Tax2Perc;
                materialReceiptDtl.Tax2Amount = Estimationdtl.Tax2Amount;
                materialReceiptDtl.Tax3Perc = Estimationdtl.Tax3Perc;
                materialReceiptDtl.Tax3Amount = Estimationdtl.Tax3Amount;
                materialReceiptDtl.AddnlTaxPerc = Estimationdtl.AddnlTaxPerc;
                materialReceiptDtl.AddnlTaxAmount = Estimationdtl.AddnlTaxAmount;
                materialReceiptDtl.InclusiveRate = Estimationdtl.InclusiveRate;
                materialReceiptDtl.NetAmount = Estimationdtl.NetAmount;
               // materialReceiptDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                materialReceiptDtl.DiscountPerc = Estimationdtl.DiscountPerc;
                materialReceiptDtl.SpcialDiscount = Estimationdtl.SpcialDiscount;
                materialReceiptDtl.AddnlDiscPerc = Estimationdtl.AddnlDiscPerc;
                materialReceiptDtl.FreeQty = drow["CurrentEstimationFreeQty"].ToString().ToDecimal();
                materialReceiptDtl.FK_TAX1SlabID = Estimationdtl.FK_TAX1SlabID;
                materialReceiptDtl.FK_TAX2SlabID = Estimationdtl.FK_TAX2SlabID;
                materialReceiptDtl.FK_TAX3SlabID = Estimationdtl.FK_TAX3SlabID;
                materialReceiptDtl.FK_AddnlTaxSlabID = Estimationdtl.FK_AddnlTaxSlabID;
                materialReceiptDtl.FK_VATSlabID = Estimationdtl.FK_VATSlabID;
                materialReceiptDtl.FK_DiscountSlabID = Estimationdtl.FK_DiscountSlabID;
                materialReceiptDtl.FK_ExciseSlabID = Estimationdtl.FK_ExciseSlabID;
                materialReceiptDtl.FK_GSTSlabID = Estimationdtl.FK_GSTSlabID;
                materialReceiptDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.PurchaseEstimation, materialReceiptDtl.FK_ProductID, materialReceiptDtl.PurchaseEstimationHDRID, materialReceiptDtl.PurchaseEstimationDTLID);
                entPurchaseDtls.Add(materialReceiptDtl);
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
        #endregion

        #region CallingFrom PI
        private void FillFromPI(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, ipurchaseHdrID;

            List<DataRow> purchaseList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = purchaseList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                ipurchaseHdrID = purchaseList[0]["hdrid"].ToString().ToInt32();
                PurchaseHDR hdr = db.PurchaseHDRs.Where(x => x.id == ipurchaseHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entMaterialReceiptHdr.DocThru = hdr.DocThru;
                entMaterialReceiptHdr.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_PurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_PurchaseType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entMaterialReceiptHdr.Mode = hdr.Mode;
                entMaterialReceiptHdr.Note1 = hdr.Note1;
                entMaterialReceiptHdr.Note2 = hdr.Note2;
                entMaterialReceiptHdr.Note3 = hdr.Note3;
                entMaterialReceiptHdr.Note4 = hdr.Note4;
                entMaterialReceiptHdr.Note5 = hdr.Note5;

                entMaterialReceiptHdr.Transport = hdr.Transport;
                entMaterialReceiptHdr.Cases = hdr.Cases;
                entMaterialReceiptHdr.Notes = hdr.Notes;

                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entMaterialReceiptHdr.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<PurchaseAdjustment> entPurchaseAdjustments = db.PurchaseAdjustments.Where(x => x.FK_PurchaseHDRID == ipurchaseHdrID).ToList();
                entMaterialReceiptAdjustments.Clear();
                foreach (PurchaseAdjustment adj in entPurchaseAdjustments)
                {
                    MaterialReceiptAdjustment mrAdj = new MaterialReceiptAdjustment();
                    CopyData(adj, mrAdj);
                    mrAdj.FK_MaterialReceiptHDRID= entMaterialReceiptHdr.id;
                    entMaterialReceiptAdjustments.Add(mrAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<PurchaseAnalysisDTL> entPurchaseAnalysis = db.PurchaseAnalysisDTLs.Where(x => x.FK_PurchaseHDRID == ipurchaseHdrID).ToList();
                entMaterialReceiptAnalysisDTLs.Clear();
                foreach (PurchaseAnalysisDTL analysis in entPurchaseAnalysis)
                {
                    MaterialReceiptAnalysisDTL mrAnalysis = new MaterialReceiptAnalysisDTL();
                    CopyData(analysis, mrAnalysis);
                    mrAnalysis.FK_MaterialReceiptHDRID = entMaterialReceiptHdr.id;
                    entMaterialReceiptAnalysisDTLs.Add(mrAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entPurchaseDtls.Clear();
            foreach (DataRow drow in purchaseList)
            {
                if (drow["CurrentQty"].ToString().ToDecimal() == 0 && drow["CurrentFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                PurchaseDTL purchaseDtl = db.PurchaseDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = purchaseDtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                MaterialReceiptDTL materialReceiptDtl = new MaterialReceiptDTL();
                materialReceiptDtl.FK_ProductID = purchaseDtl.FK_ProductID;
                materialReceiptDtl.PurchaseHDRID = purchaseDtl.FK_PurchaseHDRID;
                materialReceiptDtl.PurchaseDTLID = purchaseDtl.id;
                materialReceiptDtl.ProductCode = p.Code;
                materialReceiptDtl.ProductName = p.Name;
                materialReceiptDtl.ItemNote = purchaseDtl.ItemNote;
                materialReceiptDtl.FK_BatchID = purchaseDtl.FK_BatchID;
                materialReceiptDtl.FK_UnitID = purchaseDtl.FK_UnitID;
                materialReceiptDtl.FK_RateID = purchaseDtl.FK_RateID;
                materialReceiptDtl.UserType1 = purchaseDtl.UserType1;
                materialReceiptDtl.UserType2 = purchaseDtl.UserType2;
                materialReceiptDtl.UserType3 = purchaseDtl.UserType3;
                materialReceiptDtl.UserType4 = purchaseDtl.UserType4;
                materialReceiptDtl.Rate = purchaseDtl.Rate;
                materialReceiptDtl.Qty = drow["CurrentQty"].ToString().ToDecimal();
                materialReceiptDtl.Amount = purchaseDtl.Amount;
                materialReceiptDtl.SlabDiscountPerc = purchaseDtl.SlabDiscountPerc;
                materialReceiptDtl.SlabDiscount = purchaseDtl.SlabDiscount;
                materialReceiptDtl.AddnlDiscount = purchaseDtl.AddnlDiscount;
                materialReceiptDtl.TaxableAmount = purchaseDtl.TaxableAmount;
                materialReceiptDtl.CGSTPerc = purchaseDtl.CGSTPerc;
                materialReceiptDtl.CGSTAmount = purchaseDtl.CGSTAmount;
                materialReceiptDtl.SGSTPerc = purchaseDtl.SGSTPerc;
                materialReceiptDtl.SGSTAmount = purchaseDtl.SGSTAmount;
                materialReceiptDtl.IGSTPerc = purchaseDtl.IGSTPerc;
                materialReceiptDtl.IGSTAmount = purchaseDtl.IGSTAmount;
                materialReceiptDtl.VATPerc = purchaseDtl.VATPerc;
                materialReceiptDtl.VATAmount = purchaseDtl.VATAmount;
                materialReceiptDtl.ExcisePerc = purchaseDtl.ExcisePerc;
                materialReceiptDtl.ExciseAmount = purchaseDtl.ExciseAmount;
                materialReceiptDtl.Tax1Perc = purchaseDtl.Tax1Perc;
                materialReceiptDtl.Tax1Amount = purchaseDtl.Tax1Amount;
                materialReceiptDtl.Tax2Perc = purchaseDtl.Tax2Perc;
                materialReceiptDtl.Tax2Amount = purchaseDtl.Tax2Amount;
                materialReceiptDtl.Tax3Perc = purchaseDtl.Tax3Perc;
                materialReceiptDtl.Tax3Amount = purchaseDtl.Tax3Amount;
                materialReceiptDtl.AddnlTaxPerc = purchaseDtl.AddnlTaxPerc;
                materialReceiptDtl.AddnlTaxAmount = purchaseDtl.AddnlTaxAmount;
                materialReceiptDtl.InclusiveRate = purchaseDtl.InclusiveRate;
                materialReceiptDtl.NetAmount = purchaseDtl.NetAmount;
               // materialReceiptDtl.FK_ProductRateID = purchaseDtl.FK_ProductRateID;
                materialReceiptDtl.DiscountPerc = purchaseDtl.DiscountPerc;
                materialReceiptDtl.SpcialDiscount = purchaseDtl.SpcialDiscount;
                materialReceiptDtl.AddnlDiscPerc = purchaseDtl.AddnlDiscPerc;
                materialReceiptDtl.FreeQty = drow["CurrentFreeQty"].ToString().ToDecimal();
                materialReceiptDtl.FK_TAX1SlabID = purchaseDtl.FK_TAX1SlabID;
                materialReceiptDtl.FK_TAX2SlabID = purchaseDtl.FK_TAX2SlabID;
                materialReceiptDtl.FK_TAX3SlabID = purchaseDtl.FK_TAX3SlabID;
                materialReceiptDtl.FK_AddnlTaxSlabID = purchaseDtl.FK_AddnlTaxSlabID;
                materialReceiptDtl.FK_VATSlabID = purchaseDtl.FK_VATSlabID;
                materialReceiptDtl.FK_DiscountSlabID = purchaseDtl.FK_DiscountSlabID;
                materialReceiptDtl.FK_ExciseSlabID = purchaseDtl.FK_ExciseSlabID;
                materialReceiptDtl.FK_GSTSlabID = purchaseDtl.FK_GSTSlabID;
                materialReceiptDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.Purchase, materialReceiptDtl.FK_ProductID, materialReceiptDtl.PurchaseHDRID, materialReceiptDtl.PurchaseDTLID);
                entPurchaseDtls.Add(materialReceiptDtl);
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
			//btnPI.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        #endregion

        private bool MaterialReceiptView_atAfterSave(object source)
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
