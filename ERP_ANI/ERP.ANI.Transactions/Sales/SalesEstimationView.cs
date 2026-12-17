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
using System.IO;
using System.Net.Mail;
using System.Reflection;

namespace atACC.ANI.Transactions
{
    public partial class SalesEstimationView : SearchFormBase2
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

        List<SalesEstimationDTL> entSalesEstimationDTLs;
        List<SalesEstimationDTL> entOldSalesEstimationDTLs;
        List<SalesEstimationAdjustment> entSalesEstimationAdjustments;
        List<SalesEstimationAdjustment> entOldSalesEstimationAdjustments;
        List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysisDTLs;
        List<SalesEstimationAnalysisDTL> entOldSalesEstimationAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        SalesEstimationHDR entSalesEstimationHDR;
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
        List<CostingSalesEstimationMapping> entCostingSalesEstimationMappingsOld;
        bool blnExpression = false;
        VoucherHDR entVoucherHdr;
        atLocalSettings localSett;
        UIHelper uiHelper;
        SqlHelper sqlHelper;
        bool onLoad = false;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultSalesAccount, iDefaultSalesType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        bool blnSanctioningRequired = false;
        List<MasterValue> entStateCodes;
        int iBillMultirate;
		string sKeyChar = "";
        bool blnOnMerging = false;
        SerializationHelper _serHelper;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        int? _iEstimationHDRId, _iAgentID, _iPartyAccID;
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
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
                decimal _GTSValue = entSalesEstimationDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesEstimationDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entSalesEstimationDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entSalesEstimationDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesEstimationDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entSalesEstimationDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesEstimationDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				lblGross.Value = entSalesEstimationDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //SalesEstimationDTL.AddnlDiscount = (SalesEstimationDTL.GrossAmount - (SalesEstimationDTL.SlabDiscount + SalesEstimationDTL.SpcialDiscount)) * SalesEstimationDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
                // SalesEstimationDTL.AddnlDiscount = (SalesEstimationDTL.GrossAmount - SalesEstimationDTL.SlabDiscount) * SalesEstimationDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
			{
                // SalesEstimationDTL.AddnlDiscount = (SalesEstimationDTL.GrossAmount - SalesEstimationDTL.SpcialDiscount) * SalesEstimationDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else
			{
				SplitAddnlDiscountGross(blnFromPercentage);
			}
			CalcNetTotal(blnFromPercentage);
		}
		private void SplitAddnlDiscountGross(bool blnFromPercentage)
		{
			if(entSalesEstimationDTLs.Count <= 0) { return; }
			lblGross.Value = entSalesEstimationDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
			foreach(SalesEstimationDTL SalesEstimationDTL in entSalesEstimationDTLs)
			{
				if(SalesEstimationDTL.FK_ProductID != null)
				{
					SalesEstimationDTL.GrossAmount = (SalesEstimationDTL.Qty * SalesEstimationDTL.Rate).ToDecimal();
					SalesEstimationDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
					SalesEstimationDTL.AddnlDiscount = SalesEstimationDTL.GrossAmount * SalesEstimationDTL.AddnlDiscPerc / 100;
					SalesEstimationDTL.AddnlDiscount = Math2.Round(SalesEstimationDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
					TaxCalculations(SalesEstimationDTL);
				}
			}
			dgDetails.Refresh();

			//Adjust round off diff
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entSalesEstimationDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				SalesEstimationDTL pdtl = entSalesEstimationDTLs.First();
				pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				TaxCalculations(pdtl, null, false);
				dgDetails.Refresh();
			}
			else
			{
				txtAddDiscAmount.Value = entSalesEstimationDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
			}
		}
		#endregion
        #region Constructor
        public SalesEstimationView()
        {
            InitializeComponent();
            dgDetails.sGridID = "FF021053-CEE3-49BF-8582-7D11CCF934A6";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            uiHelper = new UIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_SalesEstimation ;
            bindSalesEstimationDTL.AddingNew += new AddingNewEventHandler(bindSalesEstimationDTL_AddingNew);
            localSett = new atLocalSettings();
            _serHelper = new SerializationHelper();
            ToolStripMenuItem mnuImport = new ToolStripMenuItem();
            mnuImport.BackColor = Color.White;
            mnuImport.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuImport.Text = "Import";
            mnuImport.Image = Properties.Resources.Import;
            mnuImport.Click += new EventHandler(mnuImport_Click);
            ShareMenu.Items.Add(mnuImport);

            btnAgainstCosting.Visible = GlobalFunctions.blnEnableSalesCosting;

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
        public SalesEstimationView(int? iEstimationHDRId, int? iAgentID, int? iPartyAccID):this()
        {
            _iEstimationHDRId = iEstimationHDRId;
            _iAgentID = iAgentID;
            _iPartyAccID = iPartyAccID;
        }
        void mnuExport_Click(object sender, EventArgs e)
        {
            Export();
        }
        void mnuImport_Click(object sender, EventArgs e)
        {
            Import();
        }
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            
            SendEmail();
            
        }
        void bindSalesEstimationDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindSalesEstimationDTL.Count)
            {
                bindSalesEstimationDTL.RemoveAt(bindSalesEstimationDTL.Count - 1);
            }

        }
        #endregion
        #region Public Properties
        public int SelectedVoucherID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public decimal SelectedVoucherGrandTotal { get; set; }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.SalesEstimationHDRs.OrderByDescending(x => x.id)
				.Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
				.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
				.Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
			txtVoucherNo.Items.Clear();
			txtVoucherNo.DataSource = _Vouchers;
			if(_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
			txtVoucherNo.Text = sTempVno;
		}
		public override void ReLoadData(string sVNo)
		{
			db = atContext.CreateContext();
            int _id = db.SalesEstimationHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
			if(_id != 0)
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
		public override void ReLoadData(int SalesEstimationHDRID)
		{
			db = atContext.CreateContext();
			onLoad = true;
			entSalesEstimationHDR = db.SalesEstimationHDRs.Where(x => x.id == SalesEstimationHDRID).SingleOrDefault();
			if(entSalesEstimationHDR != null)
			{
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entSalesEstimationHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entSalesEstimationHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesAccount
                if (entSalesAccounts.Where(x => x.id == entSalesEstimationHDR.FK_SalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entSalesEstimationHDR.FK_SalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entSalesEstimationHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entSalesEstimationHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref CmbDepo, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Saleman
                if (entSalesEstimationHDR.FK_SalesmanID != null)
                {
                    if (entSalesMans.Where(x => x.id == entSalesEstimationHDR.FK_SalesmanID).ToList().Count == 0)
                    {
                        Employee _Salesman = new Employee();
                        _Salesman = db.Employees.Where(x => x.id == entSalesEstimationHDR.FK_SalesmanID).SingleOrDefault();
                        entSalesMans.Add(_Salesman);
                        objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
                    }
                }
                #endregion

                #region Agent
                if (entSalesEstimationHDR.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entSalesEstimationHDR.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entSalesEstimationHDR.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion

                #region Doctor
                if (entSalesEstimationHDR.FK_DoctorID != null)
                {
                    if (entDoctors.Where(x => x.id == entSalesEstimationHDR.FK_DoctorID).ToList().Count == 0)
                    {
                        Employee _Doctor = new Employee();
                        _Doctor = db.Employees.Where(x => x.id == entSalesEstimationHDR.FK_DoctorID).SingleOrDefault();
                        entDoctors.Add(_Doctor);
                        objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                    }
                }
                #endregion
                #endregion
				NewRecord = false;
				txtVoucherNo.Text = entSalesEstimationHDR.VoucherNo;
				dtVoucherDate.Value = entSalesEstimationHDR.VoucherDate.Value;

				CmbDepo.SelectedValue = entSalesEstimationHDR.FK_DepoBranchID;
				txtAdnlRoundoff.Value = entSalesEstimationHDR.AddnlRoundoff.ToDecimal();
				cmbParty.SelectedValue = entSalesEstimationHDR.FK_CashAccountID;
				cmbSalesAccount.SelectedValue = entSalesEstimationHDR.FK_SalesAccountID;
				cmbCurrency.SelectedValue = entSalesEstimationHDR.FK_CurrencyHdrID;
				cmbSalesType.SelectedValue = entSalesEstimationHDR.FK_SalesType;

				if(!entSalesEstimationHDR.Sanctioned.toBool())
				{
					lblStatus.Text = MessageKeys.MsgSanctioningRequired;
					lblStatus.Visible = true;
				}
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
				if(entSalesEstimationHDR.Cancelled.toBool())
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
                ShowSalesRefNos();
                txtExRate.Value2 = entSalesEstimationHDR.ExRate.ToDecimal();
				txtDueDays.Value = entSalesEstimationHDR.DueDays.ToDecimal();
				txtPartyName.Text = entSalesEstimationHDR.PartysName;
				txtAddDiscAmount.Value = entSalesEstimationHDR.AddnlDiscount.ToDecimal();
				txtAddDiscPerc.Value = entSalesEstimationHDR.AddnlDiscountPerc.ToDecimal();
				if(entSalesEstimationHDR.FK_SalesmanID != null)
				{ cmbSalesMan.SelectedValue = entSalesEstimationHDR.FK_SalesmanID; }
				else { cmbSalesMan.SelectedIndex = -1; }
				if(entSalesEstimationHDR.FK_AgentID != null)
				{ cmbAgent.SelectedValue = entSalesEstimationHDR.FK_AgentID; }
				else { cmbAgent.SelectedIndex = -1; }
				if(entSalesEstimationHDR.FK_DoctorID != null)
				{ cmbDoctor.SelectedValue = entSalesEstimationHDR.FK_DoctorID; }
				else { cmbDoctor.SelectedIndex = -1; }
				txtMobile.Text = entSalesEstimationHDR.MobileNumber.ToString();
				txtCardNo.Text = entSalesEstimationHDR.CardNumber.ToString();
				txtPaid.Value = (decimal)entSalesEstimationHDR.CashReceivedAmount;
				var CurrentDtl = (from pdtl in db.SalesEstimationDTLs
								  join prd in db.Products on pdtl.FK_ProductID equals prd.id
								  where pdtl.FK_SalesEstimationHDRID == entSalesEstimationHDR.id
								  select new { pdtl, prd }).ToList();
				CurrentDtl.ForEach(x =>
				{
					x.pdtl.ProductCode = x.prd.Code;
					x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal() + x.pdtl.AddnlAmount.ToDecimal();
				});
				entSalesEstimationDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
				entOldSalesEstimationDTLs = new List<SalesEstimationDTL>(entSalesEstimationDTLs);
				entSalesEstimationAdjustments = db.SalesEstimationAdjustments.Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHDR.id).ToList();
				entOldSalesEstimationAdjustments = new List<SalesEstimationAdjustment>(entSalesEstimationAdjustments);
				entSalesEstimationAnalysisDTLs = db.SalesEstimationAnalysisDTLs.Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHDR.id).ToList();
				entOldSalesEstimationAnalysisDTLs = new List<SalesEstimationAnalysisDTL>(entSalesEstimationAnalysisDTLs);

                foreach (SalesEstimationDTL stkdtl in entSalesEstimationDTLs)
                {
                    if (stkdtl.FK_ProductID != null)
                    {
                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, stkdtl.FK_ProductID, entSalesEstimationHDR.id, stkdtl.id);
                        if (blnExpression)
                        {
                            stkdtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesEstimationDTLID == stkdtl.id).ToList();
                        }
                        #region Filling Costing Mapping DTL
                        entCostingSalesEstimationMappingsOld = db.CostingSalesEstimationMappings
                .Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHDR.id).ToList();
                        CostingSalesEstimationMapping siCostingMapp = entCostingSalesEstimationMappingsOld
                            .Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHDR.id && x.FK_SalesEstimationDTLID == stkdtl.id).SingleOrDefault();
                        if (siCostingMapp != null)
                        {
                            stkdtl.SalesCostingHDRID = siCostingMapp.FK_SalesCostingHDRID;
                            stkdtl.SalesCostingDTLID = siCostingMapp.FK_SalesCostingDTLID;
                            bindSalesEstimationDTL.AllowNew = false;
                        }
                        #endregion
                    }
                }

                BindGrid();
				foreach(DataGridViewRow dvRow in dgDetails.Rows)
				{
					SalesEstimationDTL objDTL = (SalesEstimationDTL)dvRow.DataBoundItem;
					if(objDTL != null && objDTL.FK_ProductID != null)
					{
						LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                        objDTL.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, objDTL.FK_ProductID, entSalesEstimationHDR.id, objDTL.id);
                    }
				}
				CalcTotalAdjustments();
				CalcNetTotal();
				LoadFullSerialNo();
				onLoad = false;
			}
		}
        #endregion
        #region Private Methods
        private void CopyInvoiceData()
        {
            SalesHDRDataAssigning();
            CopyPaste.ClearData();
            CopyPaste.entSalesEstimationHDR = entSalesEstimationHDR;
            CopyPaste.entSalesEstimationDTL = new List<SalesEstimationDTL>(entSalesEstimationDTLs);
            CopyPaste.entSalesEstimationAdjustment = new List<SalesEstimationAdjustment>(entSalesEstimationAdjustments);
            CopyPaste.entSalesEstimationAnalysisDTL = new List<SalesEstimationAnalysisDTL>(entSalesEstimationAnalysisDTLs);
            CopyPaste.blnCopied = true;
        }
        private void PasteInvoiceData()
        {
            if (!CopyPaste.blnCopied)
            {
                atMessageBox.Show("Nothing copied!");
                return;
            }
            int iDtlCount = CopyPaste.entSalesEstimationDTL.Count;
            if (iDtlCount == 0) { return; }
            if (CopyPaste.entSalesEstimationHDR != null)
            {
                if (atMessageBox.Show("Are you sure to paste copied estimation data ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                txtAddDiscAmount.Value = CopyPaste.entSalesEstimationHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = CopyPaste.entSalesEstimationHDR.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = CopyPaste.entSalesEstimationHDR.AddnlRoundoff.ToDecimal();
                entSalesEstimationHDR.DocThru = CopyPaste.entSalesEstimationHDR.DocThru;
                entSalesEstimationHDR.DueDays = CopyPaste.entSalesEstimationHDR.DueDays;
                cmbCurrency.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_CurrencyHdrID;
                CmbDepo.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_SalesAccountID;
                cmbSalesType.SelectedValue = CopyPaste.entSalesEstimationHDR.FK_SalesType;
                entSalesEstimationHDR.Mode = CopyPaste.entSalesEstimationHDR.Mode;
                entSalesEstimationHDR.Note1 = CopyPaste.entSalesEstimationHDR.Note1;
                entSalesEstimationHDR.Note2 = CopyPaste.entSalesEstimationHDR.Note2;
                txtMobile.Text = CopyPaste.entSalesEstimationHDR.MobileNumber;

                entSalesEstimationHDR.Note3 = CopyPaste.entSalesEstimationHDR.Note3;
                entSalesEstimationHDR.Note4 = CopyPaste.entSalesEstimationHDR.Note4;
                entSalesEstimationHDR.Note5 = CopyPaste.entSalesEstimationHDR.Note5;
                entSalesEstimationHDR.Transport = CopyPaste.entSalesEstimationHDR.Transport;
                entSalesEstimationHDR.Cases = CopyPaste.entSalesEstimationHDR.Cases;
                entSalesEstimationHDR.Notes = CopyPaste.entSalesEstimationHDR.Notes;
                txtPartyName.Text = CopyPaste.entSalesEstimationHDR.PartysName;
                entSalesEstimationHDR.RRMRNO = CopyPaste.entSalesEstimationHDR.RRMRNO;

                entSalesEstimationHDR.Remarks = CopyPaste.entSalesEstimationHDR.Remarks;
                entSalesEstimationHDR.DeliveryDate = CopyPaste.entSalesEstimationHDR.DeliveryDate;
                entSalesEstimationHDR.FK_StateCode = CopyPaste.entSalesEstimationHDR.FK_StateCode;
                entSalesEstimationHDR.ShippingContactPerson = CopyPaste.entSalesEstimationHDR.ShippingContactPerson;
                entSalesEstimationHDR.ShippingAddress1 = CopyPaste.entSalesEstimationHDR.ShippingAddress1;
                entSalesEstimationHDR.ShippingAddress2 = CopyPaste.entSalesEstimationHDR.ShippingAddress2;
                entSalesEstimationHDR.ShippingAddress3 = CopyPaste.entSalesEstimationHDR.ShippingAddress3;
                entSalesEstimationHDR.FK_MVCountryID = CopyPaste.entSalesEstimationHDR.FK_MVCountryID;
                entSalesEstimationHDR.ShippingPhoneNumber = CopyPaste.entSalesEstimationHDR.ShippingPhoneNumber;
                entSalesEstimationHDR.ShippingRemarks = CopyPaste.entSalesEstimationHDR.ShippingRemarks;

                #region Copying Adjustment
                entSalesEstimationAdjustments.Clear();
                foreach (SalesEstimationAdjustment adj in CopyPaste.entSalesEstimationAdjustment)
                {
                    SalesEstimationAdjustment piAdj = new SalesEstimationAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                    entSalesEstimationAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                entSalesEstimationAnalysisDTLs.Clear();
                foreach (SalesEstimationAnalysisDTL analysis in CopyPaste.entSalesEstimationAnalysisDTL)
                {
                    SalesEstimationAnalysisDTL siAnalysis = new SalesEstimationAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                    entSalesEstimationAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesEstimationDTLs.Clear();
            foreach (SalesEstimationDTL dtl in CopyPaste.entSalesEstimationDTL)
            {
                int iProductID = dtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesEstimationDTL SalesEstimationDtl = new SalesEstimationDTL();
                SalesEstimationDtl.FK_ProductID = dtl.FK_ProductID;
                SalesEstimationDtl.ProductCode = p.Code;
                SalesEstimationDtl.ProductName = p.Name;
                SalesEstimationDtl.ItemNote = dtl.ItemNote;
                SalesEstimationDtl.FK_BatchID = dtl.FK_BatchID;
                SalesEstimationDtl.FK_UnitID = dtl.FK_UnitID;
                SalesEstimationDtl.FK_RateID = dtl.FK_RateID;
                SalesEstimationDtl.UserType1 = dtl.UserType1;
                SalesEstimationDtl.UserType2 = dtl.UserType2;
                SalesEstimationDtl.UserType3 = dtl.UserType3;
                SalesEstimationDtl.UserType4 = dtl.UserType4;
                SalesEstimationDtl.Rate = dtl.Rate;
                SalesEstimationDtl.Qty = dtl.Qty;
                SalesEstimationDtl.Amount = dtl.Amount;
                SalesEstimationDtl.SlabDiscountPerc = dtl.SlabDiscountPerc;
                SalesEstimationDtl.SlabDiscount = dtl.SlabDiscount;
                SalesEstimationDtl.AddnlDiscount = dtl.AddnlDiscount;
                SalesEstimationDtl.TaxableAmount = dtl.TaxableAmount;
                SalesEstimationDtl.CGSTPerc = dtl.CGSTPerc;
                SalesEstimationDtl.CGSTAmount = dtl.CGSTAmount;
                SalesEstimationDtl.SGSTPerc = dtl.SGSTPerc;
                SalesEstimationDtl.SGSTAmount = dtl.SGSTAmount;
                SalesEstimationDtl.IGSTPerc = dtl.IGSTPerc;
                SalesEstimationDtl.IGSTAmount = dtl.IGSTAmount;
                SalesEstimationDtl.VATPerc = dtl.VATPerc;
                SalesEstimationDtl.VATAmount = dtl.VATAmount;
                SalesEstimationDtl.ExcisePerc = dtl.ExcisePerc;
                SalesEstimationDtl.ExciseAmount = dtl.ExciseAmount;
                SalesEstimationDtl.Tax1Perc = dtl.Tax1Perc;
                SalesEstimationDtl.Tax1Amount = dtl.Tax1Amount;
                SalesEstimationDtl.Tax2Perc = dtl.Tax2Perc;
                SalesEstimationDtl.Tax2Amount = dtl.Tax2Amount;
                SalesEstimationDtl.Tax3Perc = dtl.Tax3Perc;
                SalesEstimationDtl.Tax3Amount = dtl.Tax3Amount;
                SalesEstimationDtl.AddnlTaxPerc = dtl.AddnlTaxPerc;
                SalesEstimationDtl.AddnlTaxAmount = dtl.AddnlTaxAmount;
                SalesEstimationDtl.InclusiveRate = dtl.InclusiveRate;
                SalesEstimationDtl.NetAmount = dtl.NetAmount;
                // SalesEstimationDtl.FK_ProductRateID = dtl.FK_ProductRateID;
                SalesEstimationDtl.DiscountPerc = dtl.DiscountPerc;
                SalesEstimationDtl.SpcialDiscount = dtl.SpcialDiscount;
                SalesEstimationDtl.AddnlDiscPerc = dtl.AddnlDiscPerc;
                SalesEstimationDtl.FreeQty = dtl.FreeQty;
                SalesEstimationDtl.FK_TAX1SlabID = dtl.FK_TAX1SlabID;
                SalesEstimationDtl.FK_TAX2SlabID = dtl.FK_TAX2SlabID;
                SalesEstimationDtl.FK_TAX3SlabID = dtl.FK_TAX3SlabID;
                SalesEstimationDtl.FK_AddnlTaxSlabID = dtl.FK_AddnlTaxSlabID;
                SalesEstimationDtl.FK_VATSlabID = dtl.FK_VATSlabID;
                SalesEstimationDtl.FK_DiscountSlabID = dtl.FK_DiscountSlabID;
                SalesEstimationDtl.FK_ExciseSlabID = dtl.FK_ExciseSlabID;
                SalesEstimationDtl.FK_GSTSlabID = dtl.FK_GSTSlabID;
                SalesEstimationDtl.AddnlAmount = dtl.AddnlAmount;
                SalesEstimationDtl.InclAddnlAmount = dtl.InclAddnlAmount;
                
                entSalesEstimationDTLs.Add(SalesEstimationDtl);
            }
            BindGrid();
            #endregion
            ReloadGridCombos();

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
        private void ShowSalesRefNos()
        {
            string sql = @"(	SELECT 
                        STUFF(
                        (
                        select cast(',' as varchar(max)) + VoucherNo from(
                        select sh.VoucherNo from TB_ANI_EstimationSalesMapping SESIMapping 
                        inner join TB_ANI_SalesHDR sh on SESIMapping.FK_SalesInvoiceHDRID=sh.id
                        where SESIMapping.FK_SalesEstimationHDRID=" + entSalesEstimationHDR.id + @"
                        GROUP BY sh.VoucherNo
                        union all
                        select sh.VoucherNo from TB_ANI_OrderSalesMapping ordSiMapp
                        inner join TB_ANI_EstimationSalesOrderMapping SESOMapp on SESOMapp.FK_SalesOrderHDRID=ordSiMapp.FK_SalesOrderHDRID
                        inner join TB_ANI_SalesHDR sh on ordSiMapp.FK_SalesInvoiceHDRID=sh.id
                        where SESOMapp.FK_SalesEstimationHDRID=" + entSalesEstimationHDR.id + @"
                        group by sh.VoucherNo
                        ) as tbl
                          for xml path('')
	                        ), 1, 1, '') AS vnos )";
            string sSIVNos = sqlHelper.ExecuteScalar(sql);
            if (sSIVNos != "")
            {
                if (!lblStatus.Visible)
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = MessageKeys.MsgBilled + " - " + sSIVNos;
                }
                else
                {
                    lblStatus.Text += ", " + MessageKeys.MsgBilled + " - " + sSIVNos;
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
				.OrderBy(x => x.Name).ToList();
            if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
            {
                entStateCodes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesIndia)
                    .OrderBy(x => x.Name).ToList();
            }
            else if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.UnitedArabEmirates)
            {
                entStateCodes = (db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesUAE)).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entStateCodes = new List<MasterValue>();
            }
			entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
											.Where(x => x.FK_BranchType == ibranchtype && x.Status == true).OrderBy(x => x.Name).ToList();
			entCashorParty = aniHelper.GetCashorPartyEntity(db);
			entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45 && x.id != GlobalFunctions.iSalesReturnAccountID).OrderBy(x => x.LedgerName)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
				.ToList();
			entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();

			entSalesEstimationHDR = new SalesEstimationHDR();
			entAgents = db.Agents
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
				.OrderBy(x => x.Name).ToList();
            entSalesMans = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();

			entDoctors = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
				.ToList()
				.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.TemporaryDoctor).OrderBy(x => x.Name).ToList();
			entCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList).OrderBy(x => x.Name).ToList();
			entAgents.Add(new Agent() { id = 0, Name = "None" });
			entSalesMans.Add(new Employee() { id = 0, Name = "None" });
			entDoctors.Add(new Employee() { id = 0, Name = "None" });
			entProductRates = db.ProductRates.Where("1=2").ToList();
			entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
			MultiRate defaultMultirate = new MultiRate();
			defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
			defaultMultirate.id = 0;
			entMultirates.Add(defaultMultirate);
			entSalesType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
			List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
			entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
			entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
			entSalesEstimationDTLs = db.SalesEstimationDTLs.Where("1=2").ToList();
			entOldSalesEstimationDTLs = new List<SalesEstimationDTL>(entSalesEstimationDTLs);
			entSalesEstimationAdjustments = db.SalesEstimationAdjustments.Where("1=2").ToList();
			entOldSalesEstimationAdjustments = new List<SalesEstimationAdjustment>(entSalesEstimationAdjustments);
			entSalesEstimationAnalysisDTLs = db.SalesEstimationAnalysisDTLs.Where("1=2").ToList();
			entOldSalesEstimationAnalysisDTLs = new List<SalesEstimationAnalysisDTL>(entSalesEstimationAnalysisDTLs);
			entUserType1 = new List<UserType1>();
			entUserType2 = new List<UserType2>();
			entUserType3 = new List<UserType3>();
			entUserType4 = new List<UserType4>();
            var entPartyNames = db.SalesEstimationHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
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
			objLib.fnFillCombo(ref CmbDepo, entdepoBranches, "Name", "id");
			col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
			col_SalesMan.DisplayMember = "Name"; col_SalesMan.ValueMember = "id";
			col_SalesMan.DataSource = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
           
            objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
			objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
			objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
			objLib.fnFillCombo(ref cmbSalesType, entSalesType, "Description", "id");
			objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
			objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
			objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");

		}
        
        private void CalcRowAmount()
		{
			SalesEstimationDTL SalesEstimationDTL = new SalesEstimationDTL();
			SalesEstimationDTL = getCurrent();
			TaxCalculations(SalesEstimationDTL, dgDetails.CurrentCell);
		}
		private void Clear()
		{
			try
			{
				entSalesEstimationHDR = new SalesEstimationHDR();
				CmbDepo.SelectedIndex = -1;
				lblNetTot.Value = 0;
				lblTotQty.Value = 0;
				lblStatus.Visible = false;
				lblGross.Value = 0;
				lblTotQty.Value = 0;
				lblTotDiscount.Value = 0;
				lblTotalTax.Clear();
				txtTotalTax.Value = 0;
				blnOnMerging = false;
				lblNetTot.Value = 0;
				lblGrandTotal.Value = 0;
				lblRoundoff.Value = 0;
				dtVoucherDate.Value = DateTime.Now;
				entVoucherHdr = new VoucherHDR();
				ApplyDefaultSettingstoCombos();
				CalcTotalAdjustments();
				pnlPay.Visible = false;
				cmbAgent.SelectedIndex = -1;
				cmbSalesMan.SelectedIndex = -1;
				cmbDoctor.SelectedIndex = -1;
				ApplyLoginUserSettings();
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                dtOldMappDTL = new DataTable();
                dtOldMappHDR = new DataTable();
            }
			catch(Exception ex)
			{
				throw ex;
			}
		}
        private void DeleteExpressionValues(SalesEstimationDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_SalesEstimationDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        private void ApplyLoginUserSettings()
		{
			cmbSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
			btnNewSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
			CmbDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
			dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
			cmbSalesAccount.Enabled = !GlobalFunctions.blnUsrLockSalesAccount;
			if(GlobalFunctions.blnAddnlDiscount)
			{
				col_AddnlDiscount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
				col_AddnlDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
				txtAddDiscAmount.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
				txtAddDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
				lblAddDiscCap1.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
				lblAddDiscCap2.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
			}
			if(GlobalFunctions.blnSpecialDiscount)
			{
				col_SpcialDiscount.Visible = !GlobalFunctions.blnUsrHideSpecialDiscount;
				col_SpcialDiscountPerc.Visible = !GlobalFunctions.blnUsrHideSpecialDiscount;
			}
			if(GlobalFunctions.blnSlabDiscount)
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
			if(GlobalFunctions.iLoginSalesManID != 0)
			{
				cmbSalesMan.SelectedValue = GlobalFunctions.iLoginSalesManID;
			}
		}
		private void GetSeqNo(string svno)
		{
			int iSalesTypeID = cmbSalesType.SelectedValue == null ? 0 : cmbSalesType.SelectedValue.ToString().ToInt32();
			int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToString().ToInt32();
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalesEstimation, iSalesTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entSalesEstimationDTLs.Count > 0)
            {
                lblGross.Value = entSalesEstimationDTLs.Sum(x => x.Amount + (x.AddnlAmount ?? 0)).ToDecimal();
                lblTotQty.Value = entSalesEstimationDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entSalesEstimationDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entSalesEstimationDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entSalesEstimationDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entSalesEstimationDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entSalesEstimationDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entSalesEstimationDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entSalesEstimationDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entSalesEstimationDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entSalesEstimationDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entSalesEstimationDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entSalesEstimationDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entSalesEstimationDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST= entSalesEstimationDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;

                lblNetTot.Value = entSalesEstimationDTLs.Sum(x => x.NetAmount).ToDecimal();
				CalcGrandTotal();
            }
        }
		private void CalcGrandTotal()
		{
			lblGrandTotal.Value = lblNetTot.Value + txtAdjustment.Value;
			if(GlobalFunctions.strRoundoffSaleses != "")
			{
				decimal dcBeforeRoundOff = lblGrandTotal.Value;
				lblGrandTotal.Value = Math2.Round(lblGrandTotal.Value, GlobalFunctions.strRoundoffSaleses.ToInt32());
				lblRoundoff.Value = dcBeforeRoundOff - lblGrandTotal.Value;
			}
			lblGrandTotal.Value = lblGrandTotal.Value + txtAdnlRoundoff.Value;
            txtLocalCurrency.Value = lblGrandTotal.Value * txtExRate.Value2;
            RecalculateAnalysis();
            CalcCost();
		}
        private void SelectProductDetails()
        {
			SalesEstimationDTL salesDTL = (SalesEstimationDTL)dgDetails.CurrentRow.DataBoundItem;
			if(salesDTL != null)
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
            SalesEstimationDTL SalesEstimationDTL = getCurrent();
            if (SalesEstimationDTL != null)
            {
                int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToInt32();
                prdToolTip.RefreshDetails(SalesEstimationDTL.FK_ProductID.toInt32(), SalesEstimationDTL.FK_BatchID, SalesEstimationDTL.FK_UnitID, SalesEstimationDTL.FK_RateID,
                    SalesEstimationDTL.UserType1, SalesEstimationDTL.UserType2, SalesEstimationDTL.UserType3, SalesEstimationDTL.UserType4, NumberFormat,ENMVMTTransactionType.Sales,iDepoID);
            }
        }
        private ProductRates AddToProductRates(SalesEstimationDTL SalesEstimationDTL)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ProductRates prate = new ProductRates();
                prate.ContextID = iContextID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.FK_ProductID = SalesEstimationDTL.FK_ProductID;
                prate.FK_BatchID = SalesEstimationDTL.FK_BatchID;
                prate.FK_RateID = SalesEstimationDTL.FK_RateID;
                prate.FK_UnitID = SalesEstimationDTL.FK_UnitID;
                prate.UserType1 = SalesEstimationDTL.UserType1;
                prate.UserType2 = SalesEstimationDTL.UserType2;
                prate.UserType3 = SalesEstimationDTL.UserType3;
                prate.UserType4 = SalesEstimationDTL.UserType4;
                prate.SalesRate = SalesEstimationDTL.Rate * txtExRate.Value2;
                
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
        private void FillFromSE(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, isalesCostingHdrID;

            List<DataRow> salesCostingList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = salesCostingList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                isalesCostingHdrID = salesCostingList[0]["hdrid"].ToString().ToInt32();
                SalesCostingHDR hdr = db.SalesCostingHDRs.Where(x => x.id == isalesCostingHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesEstimationHDR.DocThru = hdr.DocThru;
                entSalesEstimationHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                txtExRate.Value2 = hdr.ExRate.ToDecimal();
                CmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entSalesEstimationHDR.Mode = hdr.Mode;
                entSalesEstimationHDR.Note1 = hdr.Note1;
                entSalesEstimationHDR.Note2 = hdr.Note2;
                entSalesEstimationHDR.Note3 = hdr.Note3;
                entSalesEstimationHDR.Note4 = hdr.Note4;
                entSalesEstimationHDR.Note5 = hdr.Note5;
                entSalesEstimationHDR.Transport = hdr.Transport;
                entSalesEstimationHDR.Cases = hdr.Cases;
                entSalesEstimationHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entSalesEstimationHDR.RRMRNO = hdr.RRMRNO;

                entSalesEstimationHDR.Remarks = hdr.Remarks;
                entSalesEstimationHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesEstimationHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesEstimationHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesEstimationHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesEstimationHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesEstimationHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesEstimationHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesEstimationHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesEstimationHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesCostingAdjustment> entSalesCostingAdjustments = db.SalesCostingAdjustments.Where(x => x.FK_SalesCostingHDRID == isalesCostingHdrID).ToList();
                entSalesEstimationAdjustments.Clear();
                foreach (SalesCostingAdjustment adj in entSalesCostingAdjustments)
                {
                    SalesEstimationAdjustment piAdj = new SalesEstimationAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                    entSalesEstimationAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                //List<SalesCostingAnalysisDTL> entSalesCostingAnalysis = db.SalesCostingAnalysisDTLs.Where(x => x.FK_SalesCostingHDRID == isalesCostingHdrID).ToList();
                //entSalesEstimationAnalysisDTLs.Clear();
                //foreach (SalesCostingAnalysisDTL analysis in entSalesCostingAnalysis)
                //{
                //    SalesEstimationAnalysisDTL piAnalysis = new SalesEstimationAnalysisDTL();
                //    CopyData(analysis, piAnalysis);
                //    piAnalysis.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                //    entSalesEstimationAnalysisDTLs.Add(piAnalysis);
                //}
                #endregion
            }
            #region Copying DTL Data
            entSalesEstimationDTLs.Clear();
            foreach (DataRow drow in salesCostingList)
            {
                if (drow["CurrentCostingQty"].ToString().ToDecimal() == 0 && drow["CurrentCostingFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesCostingDTL Costingdtl = db.SalesCostingDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Costingdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesEstimationDTL salesEstimationDtl = new SalesEstimationDTL();
                salesEstimationDtl.FK_ProductID = Costingdtl.FK_ProductID;
                salesEstimationDtl.SalesCostingHDRID = Costingdtl.FK_SalesCostingHDRID;
                salesEstimationDtl.SalesCostingDTLID = Costingdtl.id;
                salesEstimationDtl.ProductCode = p.Code;
                salesEstimationDtl.ProductName = p.Name;
                salesEstimationDtl.ItemNote = Costingdtl.ItemNote;
                salesEstimationDtl.FK_BatchID = Costingdtl.FK_BatchID;
                salesEstimationDtl.FK_UnitID = Costingdtl.FK_UnitID;
                salesEstimationDtl.FK_RateID = Costingdtl.FK_RateID;
                salesEstimationDtl.UserType1 = Costingdtl.UserType1;
                salesEstimationDtl.UserType2 = Costingdtl.UserType2;
                salesEstimationDtl.UserType3 = Costingdtl.UserType3;
                salesEstimationDtl.UserType4 = Costingdtl.UserType4;
                salesEstimationDtl.Rate = Costingdtl.Rate;
                salesEstimationDtl.Qty = drow["CurrentCostingQty"].ToString().ToDecimal();
                salesEstimationDtl.Amount = Costingdtl.Amount;
                salesEstimationDtl.SlabDiscountPerc = Costingdtl.SlabDiscountPerc;
                salesEstimationDtl.SlabDiscount = Costingdtl.SlabDiscount;
                salesEstimationDtl.AddnlDiscount = Costingdtl.AddnlDiscount;
                salesEstimationDtl.TaxableAmount = Costingdtl.TaxableAmount;
                salesEstimationDtl.CGSTPerc = Costingdtl.CGSTPerc;
                salesEstimationDtl.CGSTAmount = Costingdtl.CGSTAmount;
                salesEstimationDtl.SGSTPerc = Costingdtl.SGSTPerc;
                salesEstimationDtl.SGSTAmount = Costingdtl.SGSTAmount;
                salesEstimationDtl.IGSTPerc = Costingdtl.IGSTPerc;
                salesEstimationDtl.IGSTAmount = Costingdtl.IGSTAmount;
                salesEstimationDtl.VATPerc = Costingdtl.VATPerc;
                salesEstimationDtl.VATAmount = Costingdtl.VATAmount;
                salesEstimationDtl.ExcisePerc = Costingdtl.ExcisePerc;
                salesEstimationDtl.ExciseAmount = Costingdtl.ExciseAmount;
                salesEstimationDtl.Tax1Perc = Costingdtl.Tax1Perc;
                salesEstimationDtl.Tax1Amount = Costingdtl.Tax1Amount;
                salesEstimationDtl.Tax2Perc = Costingdtl.Tax2Perc;
                salesEstimationDtl.Tax2Amount = Costingdtl.Tax2Amount;
                salesEstimationDtl.Tax3Perc = Costingdtl.Tax3Perc;
                salesEstimationDtl.Tax3Amount = Costingdtl.Tax3Amount;
                salesEstimationDtl.AddnlTaxPerc = Costingdtl.AddnlTaxPerc;
                salesEstimationDtl.AddnlTaxAmount = Costingdtl.AddnlTaxAmount;
                salesEstimationDtl.InclusiveRate = Costingdtl.InclusiveRate;
                salesEstimationDtl.NetAmount = Costingdtl.NetAmount;
                //  salesEstimationDtl.FK_ProductRateID = Costingdtl.FK_ProductRateID;
                salesEstimationDtl.DiscountPerc = Costingdtl.DiscountPerc;
                salesEstimationDtl.SpcialDiscount = Costingdtl.SpcialDiscount;
                salesEstimationDtl.AddnlDiscPerc = Costingdtl.AddnlDiscPerc;
                salesEstimationDtl.FreeQty = drow["CurrentCostingFreeQty"].ToString().ToDecimal();
                salesEstimationDtl.FK_TAX1SlabID = Costingdtl.FK_TAX1SlabID;
                salesEstimationDtl.FK_TAX2SlabID = Costingdtl.FK_TAX2SlabID;
                salesEstimationDtl.FK_TAX3SlabID = Costingdtl.FK_TAX3SlabID;
                salesEstimationDtl.FK_AddnlTaxSlabID = Costingdtl.FK_AddnlTaxSlabID;
                salesEstimationDtl.FK_VATSlabID = Costingdtl.FK_VATSlabID;
                salesEstimationDtl.FK_DiscountSlabID = Costingdtl.FK_DiscountSlabID;
                salesEstimationDtl.FK_ExciseSlabID = Costingdtl.FK_ExciseSlabID;
                salesEstimationDtl.FK_GSTSlabID = Costingdtl.FK_GSTSlabID;
                salesEstimationDtl.AddnlAmount = Costingdtl.AddnlAmount;
                salesEstimationDtl.InclAddnlAmount = Costingdtl.InclAddnlAmount;
                salesEstimationDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesCosting, salesEstimationDtl.FK_ProductID, salesEstimationDtl.SalesCostingHDRID, salesEstimationDtl.SalesCostingDTLID);
                entSalesEstimationDTLs.Add(salesEstimationDtl);
            }
            BindGrid();
            #endregion
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                SalesEstimationDTL objDTL = (SalesEstimationDTL)dvRow.DataBoundItem;
                if (objDTL != null && objDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                    objDTL.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, objDTL.FK_ProductID, entSalesEstimationHDR.id, objDTL.id);
                }
            }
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
        private void UpdateProductRates(SalesEstimationDTL SalesEstimationDTL)
        {
            try
            {

                //ProductRates prate = db.ProductRates.Where(x => x.id == SalesEstimationDTL.FK_ProductRateID).Single();
                //prate.ContextID = iContextID;
                //prate.LocationID = GlobalFunctions.LoginLocationID;
                //prate.LoginUserID = GlobalFunctions.LoginUserID;
                //prate.FK_ProductID = SalesEstimationDTL.FK_ProductID;
                //prate.FK_BatchID = SalesEstimationDTL.FK_BatchID;
                //prate.FK_RateID = SalesEstimationDTL.FK_RateID;
                //prate.FK_UnitID = SalesEstimationDTL.FK_UnitID;
                //prate.UserType1 = SalesEstimationDTL.UserType1;
                //prate.UserType2 = SalesEstimationDTL.UserType2;
                //prate.UserType3 = SalesEstimationDTL.UserType3;
                //prate.UserType4 = SalesEstimationDTL.UserType4;
                //prate.SalesRate = SalesEstimationDTL.Rate * txtExRate.Value2;
                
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
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.SalesEstimation).Single().NoofDecimals.ToString2();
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
            txtPaid.Format = NumberFormat;
            lblBalance.Format = NumberFormat;
            txtAdnlRoundoff.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;
            lblCost.Format = NumberFormat;

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesEstimation);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInSales;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInSales;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameInSales;
            lblPartysName.Visible = GlobalFunctions.blnPartyNameInSales;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            cmbSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;
            lblSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;
            lblAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            cmbAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            lblDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            cmbDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            lblMobileNo.Visible = GlobalFunctions.blnShowMobileInSales;
            txtMobile.Visible = GlobalFunctions.blnShowMobileInSales;
            lblCardNumber.Visible = GlobalFunctions.blnShowCardNumberInSales;
            txtCardNo.Visible = GlobalFunctions.blnShowCardNumberInSales;
            btnNewParty.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Party).MenuVisible.Value;

            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            btnNewSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;
            btnNewDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;

            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            CmbDepo.Visible = GlobalFunctions.blnSubDepo;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
            if (GlobalFunctions.blnKeralaFloodCess)
            {
                col_AddnlTaxPerc.HeaderText = MessageKeys.MsgKFC + " %";
                col_AddnlTaxAmount.HeaderText = MessageKeys.MsgKFC;
            }

            txtLocalCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            atlblTot.Visible = !GlobalFunctions.blnMultiCurrency;

            lblCostCap.Visible = lblCost.Visible = GlobalFunctions.blnIsAdmin;
            blnExpression = db.ExpressionDTLs.Any();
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
            iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().Value.toInt32();
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbSalesAccount.SelectedValue = iDefaultSalesAccount;
            if (CmbDepo.Items.Count == 1)
                CmbDepo.SelectedIndex = 0;
            else
                CmbDepo.SelectedValue = iDefaultDepo;
            cmbSalesType.SelectedValue = iDefaultSalesType;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entSalesEstimationAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entSalesEstimationAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void CalcCost()
        {
            if (lblCost.Visible)
            {                
                decimal dcmCurrDtlCost = 0;
                foreach (SalesEstimationDTL dtl in entSalesEstimationDTLs)
                {
                    if (dtl.FK_ProductID != null)
                    {
                        dcmCurrDtlCost += aniHelper.GetSalesDtlCost(ref db, entSalesEstimationHDR, dtl, txtExRate.Value2);                        
                    }
                }
                lblCost.Value = dcmCurrDtlCost;
            }
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (SalesEstimationDTL dtl in entSalesEstimationDTLs) 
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
            foreach (SalesEstimationAdjustment adj in entSalesEstimationAdjustments)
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
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entSalesEstimationAnalysisDTLs.Count == 0)
            {
                entSalesEstimationAnalysisDTLs.Add(new SalesEstimationAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (SalesEstimationAnalysisDTL dtl in entSalesEstimationAnalysisDTLs)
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
            int hdrid = entSalesEstimationHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesEstimation, entSalesEstimationHDR.id);
            //List<ProductRates> _productRates = (from osdtl in db.SalesEstimationDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_SalesEstimationHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (CostingSalesEstimationMapping mapp in entCostingSalesEstimationMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            foreach (SalesEstimationDTL SalesEstimationDTL in entSalesEstimationDTLs)
            {
                if (SalesEstimationDTL.FK_ProductID != null)
                {
                    if (blnExpression)
                    {
                        DeleteExpressionValues(SalesEstimationDTL);
                    }
                    db.SalesEstimationDTLs.DeleteObject(SalesEstimationDTL);
                }
            }
            foreach (SalesEstimationAdjustment salesAdj in entSalesEstimationAdjustments)
            {
                db.SalesEstimationAdjustments.DeleteObject(salesAdj);
            }
            foreach (SalesEstimationAnalysisDTL salesAnalysis in entSalesEstimationAnalysisDTLs)
            {
                db.SalesEstimationAnalysisDTLs.DeleteObject(salesAnalysis);
            }
            aniHelper.DeleteVoucher(entSalesEstimationHDR.FK_VoucherHdrID, ref db);
            
            db.SalesEstimationHDRs.DeleteObject(entSalesEstimationHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entSalesEstimationHDR.Cancelled = true;
            foreach (CostingSalesEstimationMapping mapp in entCostingSalesEstimationMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            aniHelper.DeleteVoucher(entSalesEstimationHDR.FK_VoucherHdrID, ref db);
            db.ObjectStateManager.ChangeObjectState(entSalesEstimationHDR, System.Data.EntityState.Modified);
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
        private void ShowBalanceCalculator()
        {
            if (!SaveButton.Enabled) { return; }
            pnlPay.Visible = !pnlPay.Visible;
            if (pnlPay.Visible) { txtPaid.Focus(); }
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
        private void ShowHistory(DataGridViewCellEventArgs e)
        {
            
            
            if (!GlobalFunctions.blnSalesHistory) { return; }
            SalesEstimationDTL SalesEstimationDTL = getCurrent();
            if (SalesEstimationDTL != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)SalesEstimationDTL.FK_ProductID;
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
                dtHistory = sqlHelper.ExecuteProcedure("SpSalesEstimationHistory", sqlParameters).Tables[0];
                if (dtHistory.Rows.Count > 0) {
                    pnlSalesHistory.Visible = true;
                  //  PositionHistory(e); 
                }

                dgHistory.AutoGenerateColumns = false;
                bindHistory.DataSource = null;
                dgHistory.DataSource = null;
                bindHistory.DataSource = dtHistory;
                dgHistory.DataSource = bindHistory;
            }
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
        private void SalesHDRDataAssigning()
        {
            entSalesEstimationHDR.ContextID = iContextID;
            entSalesEstimationHDR.LocationID = GlobalFunctions.LoginLocationID;
            entSalesEstimationHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entSalesEstimationHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entSalesEstimationHDR.VoucherNo = txtVoucherNo.Text;
            entSalesEstimationHDR.VoucherDate = dtVoucherDate.Value;

            entSalesEstimationHDR.FK_DepoBranchID = CmbDepo.SelectedValue.ToString2().ToInt32();
            entSalesEstimationHDR.GrandTotal = lblGrandTotal.Value;
            entSalesEstimationHDR.AddnlRoundoff = txtAdnlRoundoff.Value;


            entSalesEstimationHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();


            entSalesEstimationHDR.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
            entSalesEstimationHDR.FK_SalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
            entSalesEstimationHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
            entSalesEstimationHDR.ExRate = txtExRate.Value2;
            entSalesEstimationHDR.DueDays = txtDueDays.Value;
            entSalesEstimationHDR.PartysName = txtPartyName.Text;
            entSalesEstimationHDR.AddnlDiscount = txtAddDiscAmount.Value;
            entSalesEstimationHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
            if (cmbSalesMan.SelectedValue != null && cmbSalesMan.Text != "None")
            {
                entSalesEstimationHDR.FK_SalesmanID = cmbSalesMan.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesEstimationHDR.FK_SalesmanID = null;
            }
            if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
            {
                entSalesEstimationHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesEstimationHDR.FK_AgentID = null;
            }
            if (cmbDoctor.SelectedValue != null && cmbDoctor.Text != "None")
            {
                entSalesEstimationHDR.FK_DoctorID = cmbDoctor.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesEstimationHDR.FK_DoctorID = null;
            }
            entSalesEstimationHDR.MobileNumber = txtMobile.Text;
            entSalesEstimationHDR.CardNumber = txtCardNo.Text;
            entSalesEstimationHDR.CashReceivedAmount = txtPaid.Value;
        }
        public void Export()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Sales Estimation files (*.ses)|*.ses";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entSalesEstimationDTLs != null && entSalesEstimationDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    SalesEstimationSerialize _salesSerialize = new SalesEstimationSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesEstimationHDR = entSalesEstimationHDR;
                    _salesSerialize.entSalesEstimationDTLs = entSalesEstimationDTLs;
                    _salesSerialize.entSalesEstimationAdjustments = entSalesEstimationAdjustments;
                    _salesSerialize.entSalesEstimationAnalysisDTLs = entSalesEstimationAnalysisDTLs;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.ExportSalesEstimation(_salesSerialize, svDlg.FileName);
                }
            }
        }
        public void Import()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Sales Estimation files (*.ses)|*.ses";
            if (opnDlg.ShowDialog() == DialogResult.OK)
            {
                SalesEstimationSerialize _salesSerialize = new SalesEstimationSerialize();
                _salesSerialize = _serHelper.ImportSalesEstimation(opnDlg.FileName);
                if (_salesSerialize != null)
                {
                    entSalesEstimationHDR = _salesSerialize.entSalesEstimationHDR;
                    entSalesEstimationDTLs = _salesSerialize.entSalesEstimationDTLs;
                    entSalesEstimationAdjustments = _salesSerialize.entSalesEstimationAdjustments;
                    entSalesEstimationAnalysisDTLs = _salesSerialize.entSalesEstimationAnalysisDTLs;
                    entSalesEstimationHDR.id = 0;
                    foreach (SalesEstimationDTL dtl in entSalesEstimationDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesEstimationHDRID = 0;
                    }
                    foreach (SalesEstimationAdjustment dtl in entSalesEstimationAdjustments)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesEstimationHDRID = 0;
                    }
                    foreach (SalesEstimationAnalysisDTL dtl in entSalesEstimationAnalysisDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesEstimationHDRID = 0;
                    }
                    BindGrid();
                    foreach (DataGridViewRow dvRow in dgDetails.Rows)
                    {
                        SalesEstimationDTL objDTL = (SalesEstimationDTL)dvRow.DataBoundItem;
                        if (objDTL != null && objDTL.FK_ProductID != null)
                        {
                            LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                        }
                    }
                }
            }
        }
        private void FillPartyorSupplierDetails()
        {
            if (onLoad) { return; }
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
                if (NewRecord)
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
                        if (GlobalFunctions.blnShowAgentInSales && partyDtl.FK_AgentID != null)
                        {
                            cmbAgent.SelectedValue = partyDtl.FK_AgentID;
                        }
                        else
                        {
                            cmbAgent.SelectedValue = 0;
                        }
                    }

                    if (entSalesEstimationHDR.ShippingAddress1 == null || entSalesEstimationHDR.ShippingAddress1.Trim() == "") { entSalesEstimationHDR.ShippingAddress1 = partyDtl.ShippingAddress1; }
                    if (entSalesEstimationHDR.ShippingAddress2 == null || entSalesEstimationHDR.ShippingAddress2.Trim() == "") { entSalesEstimationHDR.ShippingAddress2 = partyDtl.ShippingAddress2; }
                    if (entSalesEstimationHDR.ShippingAddress3 == null || entSalesEstimationHDR.ShippingAddress3.Trim() == "") { entSalesEstimationHDR.ShippingAddress3 = partyDtl.ShippingAddress3; }
                    if (entSalesEstimationHDR.ShippingContactPerson == null || entSalesEstimationHDR.ShippingContactPerson.Trim() == "") { entSalesEstimationHDR.ShippingContactPerson = partyDtl.ShippingContactPerson; }
                    if (entSalesEstimationHDR.ShippingPhoneNumber == null || entSalesEstimationHDR.ShippingPhoneNumber.Trim() == "") { entSalesEstimationHDR.ShippingPhoneNumber = partyDtl.ShippingPhoneNumber; }
                    if (entSalesEstimationHDR.ShippingRemarks == null || entSalesEstimationHDR.ShippingRemarks.Trim() == "") { entSalesEstimationHDR.ShippingRemarks = partyDtl.ShippingRemarks; }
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
            if (entSalesEstimationDTLs.Count > 0)
            {
                if (atMessageBox.Show("Do You Want to Change Multirate of All items?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (SalesEstimationDTL salesDtl in entSalesEstimationDTLs)
            {
                salesDtl.FK_RateID = iBillMultirate;
                salesDtl.Rate = aniHelper.SelectRateFromProduct(salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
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
                if (entSalesEstimationDTLs != null && entSalesEstimationDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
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
                    string sPath = Application.StartupPath + "\\Temp\\SalesEstimation_" + txtVoucherNo.Text + ".ses";
                    string sExportPath = Application.StartupPath + "\\Temp\\SalesEstimation_" + txtVoucherNo.Text + ".pdf";
                    SalesEstimationSerialize _salesSerialize = new SalesEstimationSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesEstimationHDR = entSalesEstimationHDR;
                    _salesSerialize.entSalesEstimationDTLs = entSalesEstimationDTLs;
                    _salesSerialize.entSalesEstimationAdjustments = entSalesEstimationAdjustments;
                    _salesSerialize.entSalesEstimationAnalysisDTLs = entSalesEstimationAnalysisDTLs;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.ExportSalesEstimation(_salesSerialize, sPath);
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    _mailHelper.sSubject = "Sales Estimation Voucher No: " + txtVoucherNo.Text;

                    sBody = atLocalSettings.Default.SalesEmailTemplate;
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
                    if (entSalesEstimationHDR.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.PrintOut(MessageKeys.MsgSalesEstimation, entSalesEstimationHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), true, sExportPath);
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
                if (!bindSalesEstimationDTL.AllowNew) { return; }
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
        private SalesEstimationDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    SalesEstimationDTL SalesEstimationDTL = (SalesEstimationDTL)dgDetails.CurrentRow.DataBoundItem;
                    return SalesEstimationDTL;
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
                bindSalesEstimationDTL.DataSource = null;
                bindSalesEstimationDTL.DataSource = entSalesEstimationDTLs;
                dgDetails.DataSource = bindSalesEstimationDTL;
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
                entSalesEstimationDTLs = db.SalesEstimationDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscount;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscount;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscount;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTax;
                col_ExciseAmount.Visible = GlobalFunctions.blnExiseDuty;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

                col_Tax1Amount.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %";
                col_Tax3Perc.HeaderText = GlobalFunctions.Tax3Caption + " %";
                cmbSalesType.Visible = GlobalFunctions.blnShowSalesType;
                lblSalesType.Visible = GlobalFunctions.blnShowSalesType;
                col_VATAmount.Visible = GlobalFunctions.blnVAT;
                col_VATPerc.Visible = GlobalFunctions.blnVAT;
                col_Tax1Amount.Visible = GlobalFunctions.blnTax1;
                col_Tax1Perc.Visible = GlobalFunctions.blnTax1;
                col_Tax2Amount.Visible = GlobalFunctions.blnTax2;
                col_Tax2Perc.Visible = GlobalFunctions.blnTax2;
                col_Tax3Amount.Visible = GlobalFunctions.blnTax3;
                col_Tax3Perc.Visible = GlobalFunctions.blnTax3;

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
				col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInSales;
                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInSales;
                col_SalesMan.Visible = GlobalFunctions.blnSalesManInSalesInvoiceGrid;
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
                col_AddnlAmount.Visible = GlobalFunctions.blnAddnlAmountinSalesTransactions;
                col_InclAddnlAmount.Visible = GlobalFunctions.blnInclAddnlAmountinSalesTransactions;
                col_Expression.Visible = blnExpression;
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
                col_Tax1Amount.DefaultCellStyle.Format=NumberFormat;
                col_Tax2Amount.DefaultCellStyle.Format=NumberFormat;
                col_Tax3Amount.DefaultCellStyle.Format=NumberFormat;
                col_TaxableAmount.DefaultCellStyle.Format=NumberFormat;
                col_VATAmount.DefaultCellStyle.Format=NumberFormat;
                col_SpcialDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_his_qty.DefaultCellStyle.Format = NumberFormat;
                col_his_srate.DefaultCellStyle.Format = NumberFormat;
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
                col_AddnlAmount.DefaultCellStyle.Format = NumberFormat;
                col_InclAddnlAmount.DefaultCellStyle.Format = NumberFormat;
            }
            catch (Exception)
            {

                throw;
            }

        }
        private void ShowNewBatch(string BatchName)
        {
            SalesEstimationDTL SalesEstimationDTL = getCurrent();
            if (SalesEstimationDTL != null)
            {
                int iProductID = SalesEstimationDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, SalesEstimationDTL.FK_ProductID.toInt32(), BatchName);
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
            SalesEstimationDTL SalesEstimationDTL = getCurrent();
            if (SalesEstimationDTL != null)
            {
                int iProductID = SalesEstimationDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, SalesEstimationDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
		private void FillProductDetailsFromID(int iProductID)
        {
			SalesEstimationDTL salesDtl = getCurrent();
			if(salesDtl != null)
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
            DataGridViewRow drowProductExist = null;
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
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
                        drowProductExist = drow;
                        break;
                    }
                }
            }
            return drowProductExist;
        }
        private DataGridViewRow GetUnitBarcodeAlreadyExistRow(string sunitBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow drowUnitBarcodeExist = null;
            ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sunitBarcode && x.isDefault == true).FirstOrDefault();
            if (prateUnit == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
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
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            int? iSerialProductID;
            string serialString;
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodeSales && (GlobalFunctions.blnRateWiseBarcodeReading || GlobalFunctions.blnBatchSelection))
            {
                SalesEstimationDTL salesDtl = getCurrent();
                if (salesDtl == null) { return false; }
                int _SelectedProduct;
                DataGridViewRow drPrateBarcodeExist = GetProductRateBarcodeAlreadyExistRow(iBarcodeID, dgDetails.CurrentRow);
                if (drPrateBarcodeExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drPrateBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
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
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                DataGridViewRow drProductExist = GetProductAlreadyExistRow(product.id, dgDetails.CurrentRow);
                if (drProductExist != null && GlobalFunctions.blnUsingBarcodeSales)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drProductExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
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
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodeSales) // Unit Based Barcode
            {
                DataGridViewRow dUnitBarcodeExist = GetUnitBarcodeAlreadyExistRow(sBarcodeID, dgDetails.CurrentRow);
                if (dUnitBarcodeExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)dUnitBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
                    SplitAdditionalDiscount(false);
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                FillProductDetailsFromID(prateUnit.FK_ProductID.toInt32());
                //dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.SalesRate / txtExRate.Value2;
				dgDetails.CurrentRow.Cells[col_InclusiveRate.Name].Value = dgDetails.CurrentRow.Cells[col_Rate.Name].Value;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodeSales) // Batch Barcode
            {
                DataGridViewRow dBatchBarcodeExist = GetBatchBarcodeAlreadyExistRow(sBarcodeID, dgDetails.CurrentRow);
                if (dBatchBarcodeExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)dBatchBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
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
				dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.SalesRate / txtExRate.Value2;
				dgDetails.CurrentRow.Cells[col_InclusiveRate.Name].Value = dgDetails.CurrentRow.Cells[col_Rate.Name].Value;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcNetTotal();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db, sBarcodeID, out iWeProductID))
            {
                DataGridViewRow drProductExist = GetProductAlreadyExistRow(iWeProductID, dgDetails.CurrentRow);
                if (drProductExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drProductExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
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
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.SalesEstimation, out serialString, out iSerialProductID))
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
                this.Text = MessageKeys.MsgSalesEstimation;
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
                ShareButton.Visible = true;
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
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbSalesType.SelectedValue == null)
            {
                errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                return false;
            }
            if (entSalesEstimationHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Sales Estimation", entSalesEstimationHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;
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
                if (entSalesEstimationDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (CmbDepo.SelectedValue == null) { errProvider.SetError(CmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(CmbDepo, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbSalesType.SelectedValue == null) { errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected); cmbSalesType.Focus(); return false; }
                if (cmbSalesAccount.SelectedValue == null) { errProvider.SetError(cmbSalesAccount, MessageKeys.MsgSalesAccountMustBeSelected); cmbSalesAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    SalesEstimationDTL SalesEstimationDTL = (SalesEstimationDTL)drow.DataBoundItem;
                    if (SalesEstimationDTL != null && SalesEstimationDTL.FK_ProductID != null)
                    {
                        if (SalesEstimationDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (SalesEstimationDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (SalesEstimationDTL.Qty == null)
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((SalesEstimationDTL.Qty.ToDecimal() + SalesEstimationDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        try
                        {
                            aniHelper.ValidateSalesRate(db, SalesEstimationDTL, txtExRate.Value2);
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
                            //decimal? dcmOldQty = 0;
                            //if (!NewRecord)
                            //{
                            //    using (atACCContextEntities db2 = atContext.CreateContext())
                            //    {
                            //        var OldDTL = db2.SalesEstimationDTLs.Where(x => x.id == SalesEstimationDTL.id).SingleOrDefault();
                            //        if (OldDTL != null)
                            //        {
                            //            decimal? dcmCF = db2.ProductUnits.Where(x => x.FK_ProductID == OldDTL.FK_ProductID
                            //               && x.id == OldDTL.FK_UnitID).Select(X => X.CF).SingleOrDefault();
                            //            if (dcmCF == 0) { dcmCF = 1; }
                            //            dcmOldQty = ((OldDTL.Qty == null ? 0 : OldDTL.Qty)
                            //                   + (OldDTL.FreeQty == null ? 0 : OldDTL.FreeQty)) * (dcmCF == null ? 1 : dcmCF);

                            //        }
                            //    }
                            //}
                            //aniHelper.ValidateNegetiveStock(SalesEstimationDTL, NewRecord, CmbDepo.SelectedValue.ToInt32(), dcmOldQty);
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
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entSalesEstimationHDR.Sanctioned = true;
                }
                else
                {
                    entSalesEstimationHDR.Sanctioned = false;
                    //entSalesEstimationHDR.SanctioningStatus = (short)ENSanctioningStatus.Pending;
                    //entSalesEstimationHDR.SanctioningLevel = GlobalFunctions.iUsrSanctionLevel;
                }
                #endregion
                #region Saving Sales Order  Hdr Entity
                SalesHDRDataAssigning();

                if (NewRecord)
                {
                    db.SalesEstimationHDRs.AddObject(entSalesEstimationHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesEstimationHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldSalesEstimationDTLs.Select(x => new { id = x.id });
                var a2 = entSalesEstimationDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalesEstimationDTL delItem = entOldSalesEstimationDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.SalesEstimationDTLs.DeleteObject(delItem);
                    entSalesEstimationDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldSalesEstimationAdjustments.Select(x => new { id = x.id });
                var ad2 = entSalesEstimationAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    SalesEstimationAdjustment addelItem = entOldSalesEstimationAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.SalesEstimationAdjustments.DeleteObject(addelItem);
                    entSalesEstimationAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldSalesEstimationAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entSalesEstimationAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    SalesEstimationAnalysisDTL andelItem = entOldSalesEstimationAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.SalesEstimationAnalysisDTLs.DeleteObject(andelItem);
                    entSalesEstimationAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (SalesEstimationAdjustment adjustmentDtl in entSalesEstimationAdjustments)
                {
                        adjustmentDtl.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalesEstimationAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.SalesEstimationAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (SalesEstimationAnalysisDTL anlysisdtl in entSalesEstimationAnalysisDTLs)
                {
                    anlysisdtl.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesEstimationAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.SalesEstimationAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating SalesEstimationDTLs
                int iRowNo = 0;
                foreach (SalesEstimationDTL SalesEstimationDTL in bindSalesEstimationDTL.List)
                {
                    if (SalesEstimationDTL.FK_ProductID != null)
                    {
                        iRowNo--;
                        SalesEstimationDTL.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                        SalesEstimationDTL.ContextID = iContextID;
                        SalesEstimationDTL.LocationID = GlobalFunctions.LoginLocationID;
                        SalesEstimationDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (SalesEstimationDTL.FK_RateID == 0)
                        {
                            SalesEstimationDTL.FK_RateID = null;
                        }
                        if (SalesEstimationDTL.FK_BatchID == 0)
                        {
                            SalesEstimationDTL.FK_BatchID = null;
                        }
                        if (db.SalesEstimationDTLs.Where(x => x.id == SalesEstimationDTL.id).ToList().Count == 0)
                        {
                            SalesEstimationDTL.id = iRowNo;
                            db.SalesEstimationDTLs.AddObject(SalesEstimationDTL);
                        }
                        else
                        {
                           
                            db.ObjectStateManager.ChangeObjectState(SalesEstimationDTL, System.Data.EntityState.Modified);
                        }

                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (SalesEstimationDTL.ExpressionValues != null)
                            {
                                foreach (var item in SalesEstimationDTL.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_SalesEstimationDTLID = SalesEstimationDTL.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(SalesEstimationDTL);
                            foreach (var item in newValues)
                            {
                                db.ExpressionValueDTLs.AddObject(item);
                            }
                        }
                    }
                }
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entSalesEstimationDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entSalesEstimationHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.SalesEstimation);
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.SalesEstimation, entSalesEstimationHDR.id);
                }
                #endregion
                db.SaveChanges();
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    db = atContext.CreateContext();
                    SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesEstimation, entSalesEstimationHDR.id);
                    int i = 1;
                    foreach (SalesEstimationDTL SalesEstimationDTL in bindSalesEstimationDTL.List)
                    {
                        if (SalesEstimationDTL.FK_ProductID != null)
                        {
                            IInventoryDTL2 inventoryDtl = (IInventoryDTL2)SalesEstimationDTL;
                            SerialHelper.SaveSerialNos(ref db, ENMVMTTransactionType.SalesEstimation, entSalesEstimationHDR, inventoryDtl);
                        }
                        i++;
                    }
                    db.SaveChanges();
                }
                #region Adding or Updating Sales Costing Mapping
                entCostingSalesEstimationMappingsOld = db.CostingSalesEstimationMappings
                 .Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHDR.id).ToList();
                // Deleting Old Mappings
                foreach (CostingSalesEstimationMapping mapp in entCostingSalesEstimationMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (SalesEstimationDTL SalesEstimationDTL in bindSalesEstimationDTL.List)
                {
                    if (SalesEstimationDTL.FK_ProductID != null && SalesEstimationDTL.SalesCostingDTLID != null)
                    {
                        CostingSalesEstimationMapping NewMapp = new CostingSalesEstimationMapping();
                        NewMapp.FK_SalesCostingHDRID = SalesEstimationDTL.SalesCostingHDRID;
                        NewMapp.FK_SalesCostingDTLID = SalesEstimationDTL.SalesCostingDTLID;
                        NewMapp.FK_SalesEstimationHDRID = entSalesEstimationHDR.id;
                        NewMapp.FK_SalesEstimationDTLID = SalesEstimationDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.CostingSalesEstimationMappings.AddObject(NewMapp);
                    }
                }
                db.SaveChanges();
                #endregion
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if(FromOtherForm)
                {
                    SelectedVoucherID = entSalesEstimationHDR.id;
                    SelectedVoucherNo = entSalesEstimationHDR.VoucherNo;
                    SelectedVoucherGrandTotal = entSalesEstimationHDR.GrandTotal.Value;
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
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
					if(updEx.InnerException.Message.Contains("UC_SalesEstimationVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbSalesType.SelectedValue.ToInt32();
                            SalesEstimationHDR _sales = db.SalesEstimationHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_sales != null)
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
                e.MVTransactionType =(int)ENMVMTTransactionType.SalesEstimation;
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
		private void SalesEstimationView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
			ApplyLoginUserSettings();
		}

		private bool SalesEstimationView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entSalesEstimationHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.SalesEstimation, dtVoucherDate.Value, entSalesEstimationHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
			if(GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && cmbSalesMan.SelectedValue != null
			  && cmbSalesMan.SelectedValue.ToInt32() != GlobalFunctions.iLoginSalesManID)
			{
				atMessageBox.Show("You don't have the previlege for editing other sales man's voucher!");
				return false;
			}
            //if (blnSanctioningRequired && GlobalFunctions.blnMultiSanctioningLevel)
            //{
            //    if (entSalesEstimationHDR.SanctioningLevel != GlobalFunctions.iUsrSanctionLevel)
            //    {
            //        atMessageBox.Show("You can't edit transactions in other sanctioning level!");
            //        return false;
            //    }
            //}
            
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entSalesEstimationHDR.id, ENMVMTTransactionType.SalesEstimation);
                            if (GlobalFunctions.blnUsingBarcodeSales)
                            {                                
                                if (!blnOnMerging)
                                {
                                    dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                                }
                                blnOnMerging = false;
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
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnSalesInvoice))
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
                || dgDetails.CurrentCell.OwningColumn.Name == col_AddnlAmount.Name || dgDetails.CurrentCell.OwningColumn.Name == col_InclAddnlAmount.Name)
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
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null, iDepoID, iIsRawMaterial: 0);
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
                        if (blnExpression && _invDtl.FK_UnitID != null)
                        {
                            SalesEstimationDTL dTL = _invDtl as SalesEstimationDTL;
                            if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                            dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                            ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                        }
                        SelectProductDetails();
                        ANICommon.ShowSerialNumbers(getCurrent(), entSalesEstimationHDR.id, ENMVMTTransactionType.SalesEstimation);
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
                
                SalesEstimationDTL pdtl = getCurrent();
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
                SalesEstimationDTL pdtl = getCurrent();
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
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name==col_Qty.Name)
            {
                ShowHistory(e);
                depotWiseStockControl.ShowDepoWiseStock(getCurrent(), sQtyFormat, sqlHelper);
            }
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
        }
        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                pnlSalesHistory.Visible = false;
                depotWiseStockControl.Visible = false;
            }

        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (onLoad) { return; }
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
                SalesEstimationDTL dTL = getCurrent();
                if (dTL.FK_UnitID != null)
                {
                    if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                    dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                    ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                    CalcRowAmount();
                    CalcNetTotal();
                }
            }
            else if (e.Shift && e.KeyCode == Keys.Enter)
            {
                if (dgDetails.CurrentRow != null)
                {
                    entSalesEstimationDTLs.Insert(dgDetails.CurrentRow.Index, new SalesEstimationDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //SalesEstimationDTL pdtl = (SalesEstimationDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
            frmSalesEstimationAdditional frm = new frmSalesEstimationAdditional(entSalesEstimationHDR,entStateCodes);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            SalesEstimationAdjustmentView frm = new SalesEstimationAdjustmentView(entSalesEstimationAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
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
            foreach (SalesEstimationDTL dtl in entSalesEstimationDTLs)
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
                frmSalesEstimationAnalysis frm = new frmSalesEstimationAnalysis(entSalesEstimationAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
        private void PurchaseInvoiceView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.Alt)
            {
                if (e.KeyCode == Keys.C)
                {
                    CopyInvoiceData();
                }
                else if (e.KeyCode == Keys.V)
                {
                    PasteInvoiceData();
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
                        printInvoice.SetPrintFormat("Sales Estimation", cmbSalesType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.F5:
                        GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory,!GlobalFunctions.blnSalesHistory);
                        GlobalFunctions.blnSalesHistory = !GlobalFunctions.blnSalesHistory;
                        atNotify.Visible = true;
                        atNotify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        atNotify.BalloonTipText = "Sales Estimation History " + (GlobalFunctions.blnSalesHistory ? "Enabled" : "Disabled");
                        atNotify.Icon = SystemIcons.Application;
                        atNotify.ShowBalloonTip(500);
                        
                        break;
                    case Keys.A:
                        btnNewAgent_Click(sender, e);
                        break;
                    case Keys.F2:
                        if (btnNewParty.Visible)
                            btnNewParty_Click(sender, e);
                        break;
                    case Keys.F3:
                        SelectSlabView slabView = new SelectSlabView();
                        if (slabView.ShowDialog() == DialogResult.OK)
                        {
                            int iSlabTypeID = slabView.SelectedSlabTypeID;
                            int? iSlabID = slabView.SelectedSlabID;
							if(atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                foreach (IInventoryDTL invDtl in entSalesEstimationDTLs)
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
                        ANICommon.ShowSerialNumbers(getCurrent(),entSalesEstimationHDR.id, ENMVMTTransactionType.SalesEstimation);
                        CalcRowAmount();
                        CalcNetTotal();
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
                case Keys.F10:
                   // btnNewDoctor_Click(sender, e);
                    ShowBalanceCalculator();   // ctrl+f5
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
        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            lblBalance.Value = lblGrandTotal.Value - txtPaid.Value;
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
        private void btnNewDoctor_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
            frm.CurrentEmployeeType = (int)ENMVEmployeeType.TemporaryDoctor;
            frm.Text = MessageKeys.MsgDoctor;
            //frm.lblHeading.Text = MessageKeys.MsgDoctor;
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentEmployee != null)
                {
                    entDoctors.Add(frm.CurrentEmployee);
                    objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                    cmbDoctor.SelectedValue = frm.CurrentEmployee.id;
                }
            }
        }
        private void cmbParty_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowPartyDetails();
            FillPartyorSupplierDetails();
            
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
                    CmbDepo.Focus();
                }
            }
        }

        

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entSalesEstimationHDR != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entSalesEstimationHDR.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
            }
        }

        private void btnAgainstCosting_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }
            CostingSalesEstimationMappingView frm = new CostingSalesEstimationMappingView(entSalesEstimationHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldMappHDR, dtOldMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromSE(frm.dtMappDTL, frm.dtMappHDR);
                dtOldMappHDR = frm.dtMappHDR;
                dtOldMappDTL = frm.dtMappDTL;
            }
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            if (blnBlockExceptRate && e.ColumnIndex != col_Rate.Index && e.ColumnIndex!=col_InclusiveRate.Index ) { e.Cancel = true; }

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


        #endregion

        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entSalesEstimationHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            btnAdditional.Enabled = true;
            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;
            blnBlockGrid = true;
        }
        private void CmbDepo_SelectedIndexChanged(object sender, EventArgs e)
        {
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
            SalesSettings sett = new SalesSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
                GlobalFunctions.fnLoadANILocalSettings();
            }
        } 
        #endregion

        private bool SalesEstimationView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingSales)
            {
                PrintClick();
            }
            initEntities();
            return true;
        }
        private void SalesEstimationView_Shown(object sender, EventArgs e)
        {
            if((_iEstimationHDRId ?? 0) > 0)
            {
                ReLoadData(_iEstimationHDRId ?? 0);
                cmbParty.SelectedValue = _iPartyAccID;
                cmbAgent.SelectedValue = _iAgentID;                               
                onPopulate();
                AfterOnPopulate();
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
