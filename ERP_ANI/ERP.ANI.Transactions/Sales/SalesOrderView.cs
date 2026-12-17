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
using System.IO;
using System.Net.Mail;
using atACC.ANI.Transactions.Sales.SubForms;

namespace atACC.ANI.Transactions
{
    public partial class SalesOrderView : SearchFormBase2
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

        List<SalesOrderDTL> entSalesOrderDTLs;
        List<SalesOrderDTL> entOldSalesOrderDTLs;
        List<SalesOrderAdjustment> entSalesOrderAdjustments;
        List<SalesOrderAdjustment> entOldSalesOrderAdjustments;
        List<SalesOrderAnalysisDTL> entSalesOrderAnalysisDTLs;
        List<SalesOrderAnalysisDTL> entOldSalesOrderAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        SalesOrderHDR entSalesOrderHDR;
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
        List<EstimationSalesOrderMapping> entEstimationSalesOrderMappingsOld;
        VoucherHDR entVoucherHdr;
        atLocalSettings localSett;
        UIHelper uiHelper;
        SqlHelper sqlHelper;
        bool onLoad = false;
        bool blnExpression = false;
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
                decimal _GTSValue = entSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesOrderDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entSalesOrderDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesOrderDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesOrderDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				lblGross.Value = entSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //SalesOrderDTL.AddnlDiscount = (SalesOrderDTL.GrossAmount - (SalesOrderDTL.SlabDiscount + SalesOrderDTL.SpcialDiscount)) * SalesOrderDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
                // SalesOrderDTL.AddnlDiscount = (SalesOrderDTL.GrossAmount - SalesOrderDTL.SlabDiscount) * SalesOrderDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
			{
                // SalesOrderDTL.AddnlDiscount = (SalesOrderDTL.GrossAmount - SalesOrderDTL.SpcialDiscount) * SalesOrderDTL.AddnlDiscPerc;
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
			if(entSalesOrderDTLs.Count <= 0) { return; }
			lblGross.Value = entSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
			foreach(SalesOrderDTL SalesOrderDTL in entSalesOrderDTLs)
			{
				if(SalesOrderDTL.FK_ProductID != null)
				{
					SalesOrderDTL.GrossAmount = (SalesOrderDTL.Qty * SalesOrderDTL.Rate).ToDecimal();
					SalesOrderDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
					SalesOrderDTL.AddnlDiscount = SalesOrderDTL.GrossAmount * SalesOrderDTL.AddnlDiscPerc / 100;
					SalesOrderDTL.AddnlDiscount = Math2.Round(SalesOrderDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
					TaxCalculations(SalesOrderDTL);
				}
			}
			dgDetails.Refresh();

			//Adjust round off diff
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				SalesOrderDTL pdtl = entSalesOrderDTLs.First();
				pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				TaxCalculations(pdtl, null, false);
				dgDetails.Refresh();
			}
			else
			{
				txtAddDiscAmount.Value = entSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
			}
		}
		#endregion
        #region Constructor
        public SalesOrderView()
        {
            InitializeComponent();
            dgDetails.sGridID = "079171C1-97AB-4AE4-A13C-33446F97D5B3";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            uiHelper = new UIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_SalesOrder ;
            bindSalesOrderDTL.AddingNew += new AddingNewEventHandler(bindSalesOrderDTL_AddingNew);
            localSett = new atLocalSettings();
          
            btnAgainstSE.Visible = GlobalFunctions.blnEnableSalesEstimation;
            _serHelper = new SerializationHelper();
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
        void bindSalesOrderDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindSalesOrderDTL.Count)
            {
                bindSalesOrderDTL.RemoveAt(bindSalesOrderDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.SalesOrderHDRs.OrderByDescending(x => x.id)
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
			int _id = db.SalesOrderHDRs.Where(x => x.VoucherNo == sVNo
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
		public override void ReLoadData(int SalesOrderHDRID)
		{
			db = atContext.CreateContext();
			onLoad = true;
			entSalesOrderHDR = db.SalesOrderHDRs.Where(x => x.id == SalesOrderHDRID).SingleOrDefault();
			if(entSalesOrderHDR != null)
			{
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entSalesOrderHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entSalesOrderHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesAccount
                if (entSalesAccounts.Where(x => x.id == entSalesOrderHDR.FK_SalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entSalesOrderHDR.FK_SalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entSalesOrderHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entSalesOrderHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref CmbDepo, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Saleman
                if (entSalesOrderHDR.FK_SalesmanID != null)
                {
                    if (entSalesMans.Where(x => x.id == entSalesOrderHDR.FK_SalesmanID).ToList().Count == 0)
                    {
                        Employee _Salesman = new Employee();
                        _Salesman = db.Employees.Where(x => x.id == entSalesOrderHDR.FK_SalesmanID).SingleOrDefault();
                        entSalesMans.Add(_Salesman);
                        objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
                    }
                }
                #endregion

                #region Agent
                if (entSalesOrderHDR.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entSalesOrderHDR.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entSalesOrderHDR.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion

                #region Doctor
                if (entSalesOrderHDR.FK_DoctorID != null)
                {
                    if (entDoctors.Where(x => x.id == entSalesOrderHDR.FK_DoctorID).ToList().Count == 0)
                    {
                        Employee _Doctor = new Employee();
                        _Doctor = db.Employees.Where(x => x.id == entSalesOrderHDR.FK_DoctorID).SingleOrDefault();
                        entDoctors.Add(_Doctor);
                        objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                    }
                }
                #endregion
                #endregion

				NewRecord = false;
				txtVoucherNo.Text = entSalesOrderHDR.VoucherNo;
				dtVoucherDate.Value = entSalesOrderHDR.VoucherDate.Value;

				CmbDepo.SelectedValue = entSalesOrderHDR.FK_DepoBranchID;
				txtAdnlRoundoff.Value = entSalesOrderHDR.AddnlRoundoff.ToDecimal();
				cmbParty.SelectedValue = entSalesOrderHDR.FK_CashAccountID;
				cmbSalesAccount.SelectedValue = entSalesOrderHDR.FK_SalesAccountID;
				cmbCurrency.SelectedValue = entSalesOrderHDR.FK_CurrencyHdrID;
				cmbSalesType.SelectedValue = entSalesOrderHDR.FK_SalesType;
				if(!entSalesOrderHDR.Sanctioned.toBool())
				{
					lblStatus.Text = MessageKeys.MsgSanctioningRequired;
					lblStatus.Visible = true;
				}
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
				if(entSalesOrderHDR.Cancelled.toBool())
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
				txtExRate.Value2 = entSalesOrderHDR.ExRate.ToDecimal();
				txtDueDays.Value = entSalesOrderHDR.DueDays.ToDecimal();
				txtPartyName.Text = entSalesOrderHDR.PartysName;

				txtAddDiscAmount.Value = entSalesOrderHDR.AddnlDiscount.ToDecimal();
				txtAddDiscPerc.Value = entSalesOrderHDR.AddnlDiscountPerc.ToDecimal();
				if(entSalesOrderHDR.FK_SalesmanID != null)
				{ cmbSalesMan.SelectedValue = entSalesOrderHDR.FK_SalesmanID; }
				else { cmbSalesMan.SelectedIndex = -1; }
				if(entSalesOrderHDR.FK_AgentID != null)
				{ cmbAgent.SelectedValue = entSalesOrderHDR.FK_AgentID; }
				else { cmbAgent.SelectedIndex = -1; }
				if(entSalesOrderHDR.FK_DoctorID != null)
				{ cmbDoctor.SelectedValue = entSalesOrderHDR.FK_DoctorID; }
				else { cmbDoctor.SelectedIndex = -1; }
				txtMobile.Text = entSalesOrderHDR.MobileNumber;
				txtCardNo.Text = entSalesOrderHDR.CardNumber.ToString();
				txtPaid.Value = (decimal)entSalesOrderHDR.CashReceivedAmount;


				var CurrentDtl = (from pdtl in db.SalesOrderDTLs
								  join prd in db.Products on pdtl.FK_ProductID equals prd.id
								  where pdtl.FK_SalesOrderHDRID == entSalesOrderHDR.id
								  select new { pdtl, prd }).ToList();
				CurrentDtl.ForEach(x =>
				{
					x.pdtl.ProductCode = x.prd.Code;
					x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal() + x.pdtl.AddnlAmount.ToDecimal();
				});
				entSalesOrderDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
				entOldSalesOrderDTLs = new List<SalesOrderDTL>(entSalesOrderDTLs);
				entSalesOrderAdjustments = db.SalesOrderAdjustments.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
				entOldSalesOrderAdjustments = new List<SalesOrderAdjustment>(entSalesOrderAdjustments);
				entSalesOrderAnalysisDTLs = db.SalesOrderAnalysisDTLs.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
				entOldSalesOrderAnalysisDTLs = new List<SalesOrderAnalysisDTL>(entSalesOrderAnalysisDTLs);
				foreach(SalesOrderDTL stkdtl in entSalesOrderDTLs)
				{
					if(stkdtl.FK_ProductID != null)
					{
                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesOrder, stkdtl.FK_ProductID, entSalesOrderHDR.id, stkdtl.id);
                        if (blnExpression)
                        {
                            stkdtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesOrderDTLID == stkdtl.id).ToList();
                        }
                        #region Filling Estimation Mapping DTL
                        entEstimationSalesOrderMappingsOld = db.EstimationSalesOrderMappings
				.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
						EstimationSalesOrderMapping siEstimationMapp = entEstimationSalesOrderMappingsOld
							.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id && x.FK_SalesOrderDTLID == stkdtl.id).SingleOrDefault();
						if(siEstimationMapp != null)
						{
							stkdtl.SalesEstimationHDRID = siEstimationMapp.FK_SalesEstimationHDRID;
							stkdtl.SalesEstimationDTLID = siEstimationMapp.FK_SalesEstimationDTLID;
							bindSalesOrderDTL.AllowNew = false;
						}
						#endregion
					}
				}

				BindGrid();
				ReloadGridCombos();
				CalcTotalAdjustments();
				CalcNetTotal();
				LoadFullSerialNo();
				onLoad = false;
                InvoicedOrDelivered();
			}
		}
		#endregion
		#region Private Methods
		private void ReloadGridCombos()
		{
			foreach(DataGridViewRow dvRow in dgDetails.Rows)
			{
				SalesOrderDTL invDTL = (SalesOrderDTL)dvRow.DataBoundItem;
				if(invDTL != null && invDTL.FK_ProductID != null)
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
			entParties = db.Parties
				.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
				.OrderBy(x => x.Name).ToList();
			entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
											.Where(x => x.FK_BranchType == ibranchtype && x.Status == true).OrderBy(x => x.Name).ToList();
			entCashorParty = aniHelper.GetCashorPartyEntity(db);
			entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45 && x.id != GlobalFunctions.iSalesReturnAccountID)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
				.OrderBy(x => x.LedgerName).ToList();
			entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();

			entSalesOrderHDR = new SalesOrderHDR();
			entAgents = db.Agents
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
				.ToList()
				.OrderBy(x => x.Name).ToList();
			entSalesMans = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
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
			entSalesOrderDTLs = db.SalesOrderDTLs.Where("1=2").ToList();
			entOldSalesOrderDTLs = new List<SalesOrderDTL>(entSalesOrderDTLs);
			entSalesOrderAdjustments = db.SalesOrderAdjustments.Where("1=2").ToList();
			entOldSalesOrderAdjustments = new List<SalesOrderAdjustment>(entSalesOrderAdjustments);
			entSalesOrderAnalysisDTLs = db.SalesOrderAnalysisDTLs.Where("1=2").ToList();
			entOldSalesOrderAnalysisDTLs = new List<SalesOrderAnalysisDTL>(entSalesOrderAnalysisDTLs);
			entUserType1 = new List<UserType1>();
			entUserType2 = new List<UserType2>();
			entUserType3 = new List<UserType3>();
			entUserType4 = new List<UserType4>();
            var entPartyNames = db.SalesOrderHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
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
			SalesOrderDTL SalesOrderDTL = new SalesOrderDTL();
			SalesOrderDTL = getCurrent();
			TaxCalculations(SalesOrderDTL, dgDetails.CurrentCell);
		}
		private void Clear()
		{
			try
			{
				entSalesOrderHDR = new SalesOrderHDR();
				CmbDepo.SelectedIndex = -1;
				lblNetTot.Value = 0;
				bindSalesOrderDTL.AllowNew = true;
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
                lblInvoicedOrDelivered.Visible = false;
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
        private void DeleteExpressionValues(SalesOrderDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_SalesOrderDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        private void InvoicedOrDelivered()
        {
            if (lblStatus.Visible == true)
            {
                lblInvoicedOrDelivered.Visible = false;
            }
            else
            {
                DataSet dsResult = new DataSet();
                sqlHelper = new SqlHelper();
                List<SqlParameter> sqlPrameters = new List<SqlParameter>();
                sqlPrameters.Add(new SqlParameter("id", entSalesOrderHDR.id));
                dsResult = sqlHelper.ExecuteProcedure("SPSalesInvoicedOrDelivered", sqlPrameters);
                string str = dsResult.Tables[0].Rows[0][0].ToString();
                lblInvoicedOrDelivered.Text = str;
                //lblProfit.Text = str;
                lblInvoicedOrDelivered.Visible = true;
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
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalesOrder, iSalesTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entSalesOrderDTLs.Count > 0)
            {
                lblGross.Value = entSalesOrderDTLs.Sum(x => x.Amount + (x.AddnlAmount ?? 0)).ToDecimal();
                lblTotQty.Value = entSalesOrderDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entSalesOrderDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entSalesOrderDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entSalesOrderDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entSalesOrderDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entSalesOrderDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entSalesOrderDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entSalesOrderDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entSalesOrderDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entSalesOrderDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entSalesOrderDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST= entSalesOrderDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;

                lblNetTot.Value = entSalesOrderDTLs.Sum(x => x.NetAmount).ToDecimal();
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
		}
        private void SelectProductDetails()
        {
            SalesOrderDTL salesDTL = (SalesOrderDTL)dgDetails.CurrentRow.DataBoundItem;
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
            SalesOrderDTL SalesOrderDTL = getCurrent();
            if (SalesOrderDTL != null)
            {
                int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToInt32();
                prdToolTip.RefreshDetails(SalesOrderDTL.FK_ProductID.toInt32(), SalesOrderDTL.FK_BatchID, SalesOrderDTL.FK_UnitID, SalesOrderDTL.FK_RateID,
                    SalesOrderDTL.UserType1, SalesOrderDTL.UserType2, SalesOrderDTL.UserType3, SalesOrderDTL.UserType4, NumberFormat,ENMVMTTransactionType.Sales,iDepoID);
            }
        }
        private ProductRates AddToProductRates(SalesOrderDTL SalesOrderDTL)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ProductRates prate = new ProductRates();
                prate.ContextID = iContextID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.FK_ProductID = SalesOrderDTL.FK_ProductID;
                prate.FK_BatchID = SalesOrderDTL.FK_BatchID;
                prate.FK_RateID = SalesOrderDTL.FK_RateID;
                prate.FK_UnitID = SalesOrderDTL.FK_UnitID;
                prate.UserType1 = SalesOrderDTL.UserType1;
                prate.UserType2 = SalesOrderDTL.UserType2;
                prate.UserType3 = SalesOrderDTL.UserType3;
                prate.UserType4 = SalesOrderDTL.UserType4;
                prate.SalesRate = SalesOrderDTL.Rate * txtExRate.Value2;
                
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
        private void UpdateProductRates(SalesOrderDTL SalesOrderDTL)
        {
            try
            {

                //ProductRates prate = db.ProductRates.Where(x => x.id == SalesOrderDTL.FK_ProductRateID).Single();
                //prate.ContextID = iContextID;
                //prate.LocationID = GlobalFunctions.LoginLocationID;
                //prate.LoginUserID = GlobalFunctions.LoginUserID;
                //prate.FK_ProductID = SalesOrderDTL.FK_ProductID;
                //prate.FK_BatchID = SalesOrderDTL.FK_BatchID;
                //prate.FK_RateID = SalesOrderDTL.FK_RateID;
                //prate.FK_UnitID = SalesOrderDTL.FK_UnitID;
                //prate.UserType1 = SalesOrderDTL.UserType1;
                //prate.UserType2 = SalesOrderDTL.UserType2;
                //prate.UserType3 = SalesOrderDTL.UserType3;
                //prate.UserType4 = SalesOrderDTL.UserType4;
                //prate.SalesRate = SalesOrderDTL.Rate * txtExRate.Value2;
                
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
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.SalesOrder).Single().NoofDecimals.ToString2();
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
            txtTotalTax.Format = NumberFormat;
            lblTotalTax.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblNetTot.Format = NumberFormat;
            txtPaid.Format = NumberFormat;
            lblBalance.Format = NumberFormat;
            txtAdnlRoundoff.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesOrder);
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
            decimal dblAdd = entSalesOrderAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entSalesOrderAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (SalesOrderDTL dtl in entSalesOrderDTLs) 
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
            foreach (SalesOrderAdjustment adj in entSalesOrderAdjustments)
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
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entSalesOrderAnalysisDTLs.Count == 0)
            {
                entSalesOrderAnalysisDTLs.Add(new SalesOrderAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (SalesOrderAnalysisDTL dtl in entSalesOrderAnalysisDTLs)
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
            int hdrid = entSalesOrderHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesOrder, entSalesOrderHDR.id);
            // Deleting Old Mappings
            foreach (EstimationSalesOrderMapping mapp in entEstimationSalesOrderMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            //List<ProductRates> _productRates = (from osdtl in db.SalesOrderDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_SalesOrderHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (SalesOrderDTL SalesOrderDTL in entSalesOrderDTLs)
            {
                if (SalesOrderDTL.FK_ProductID != null)
                {
                    if (blnExpression)
                    {
                        DeleteExpressionValues(SalesOrderDTL);
                    }
                    db.SalesOrderDTLs.DeleteObject(SalesOrderDTL);
                }
            }
            foreach (SalesOrderAdjustment salesAdj in entSalesOrderAdjustments)
            {
                db.SalesOrderAdjustments.DeleteObject(salesAdj);
            }
            foreach (SalesOrderAnalysisDTL salesAnalysis in entSalesOrderAnalysisDTLs)
            {
                db.SalesOrderAnalysisDTLs.DeleteObject(salesAnalysis);
            }
            aniHelper.DeleteVoucher(entSalesOrderHDR.FK_VoucherHdrID, ref db);
            
            db.SalesOrderHDRs.DeleteObject(entSalesOrderHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entSalesOrderHDR.Cancelled = true;
            
            aniHelper.DeleteVoucher(entSalesOrderHDR.FK_VoucherHdrID, ref db);
            // Deleting Old Mappings
            foreach (EstimationSalesOrderMapping mapp in entEstimationSalesOrderMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            db.ObjectStateManager.ChangeObjectState(entSalesOrderHDR, System.Data.EntityState.Modified);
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
            SalesOrderDTL SalesOrderDTL = getCurrent();
            if (SalesOrderDTL != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)SalesOrderDTL.FK_ProductID;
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
                dtHistory = sqlHelper.ExecuteProcedure("SpSalesOrderHistory", sqlParameters).Tables[0];
                if (dtHistory.Rows.Count > 0) { pnlSalesHistory.Visible = true;
                  //  PositionHistory(e); 
                }

                dgHistory.AutoGenerateColumns = false;
                bindHistory.DataSource = null;
                dgHistory.DataSource = null;
                bindHistory.DataSource = dtHistory;
                dgHistory.DataSource = bindHistory;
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

                    if (entSalesOrderHDR.ShippingAddress1 == null || entSalesOrderHDR.ShippingAddress1.Trim() == "") { entSalesOrderHDR.ShippingAddress1 = partyDtl.ShippingAddress1; }
                    if (entSalesOrderHDR.ShippingAddress2 == null || entSalesOrderHDR.ShippingAddress2.Trim() == "") { entSalesOrderHDR.ShippingAddress2 = partyDtl.ShippingAddress2; }
                    if (entSalesOrderHDR.ShippingAddress3 == null || entSalesOrderHDR.ShippingAddress3.Trim() == "") { entSalesOrderHDR.ShippingAddress3 = partyDtl.ShippingAddress3; }
                    if (entSalesOrderHDR.ShippingContactPerson == null || entSalesOrderHDR.ShippingContactPerson.Trim() == "") { entSalesOrderHDR.ShippingContactPerson = partyDtl.ShippingContactPerson; }
                    if (entSalesOrderHDR.ShippingPhoneNumber == null || entSalesOrderHDR.ShippingPhoneNumber.Trim() == "") { entSalesOrderHDR.ShippingPhoneNumber = partyDtl.ShippingPhoneNumber; }
                    if (entSalesOrderHDR.ShippingRemarks == null || entSalesOrderHDR.ShippingRemarks.Trim() == "") { entSalesOrderHDR.ShippingRemarks = partyDtl.ShippingRemarks; }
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
            if (entSalesOrderDTLs.Count > 0)
            {
                if (atMessageBox.Show("Do You Want to Change Multirate of All items?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (SalesOrderDTL salesDtl in entSalesOrderDTLs)
            {
                salesDtl.FK_RateID = iBillMultirate;
                
                salesDtl.Rate = aniHelper.SelectRateFromProduct(salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
            }
            SplitAdditionalDiscount(false);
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
            entSalesOrderHDR.ContextID = iContextID;
            entSalesOrderHDR.LocationID = GlobalFunctions.LoginLocationID;
            entSalesOrderHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entSalesOrderHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entSalesOrderHDR.VoucherNo = txtVoucherNo.Text;
            entSalesOrderHDR.VoucherDate = dtVoucherDate.Value;

            entSalesOrderHDR.FK_DepoBranchID = CmbDepo.SelectedValue.ToString2().ToInt32();
            entSalesOrderHDR.GrandTotal = lblGrandTotal.Value;
            entSalesOrderHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
            entSalesOrderHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();

            entSalesOrderHDR.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
            entSalesOrderHDR.FK_SalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
            entSalesOrderHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
            entSalesOrderHDR.ExRate = txtExRate.Value2;
            entSalesOrderHDR.DueDays = txtDueDays.Value;
            entSalesOrderHDR.PartysName = txtPartyName.Text;
            entSalesOrderHDR.AddnlDiscount = txtAddDiscAmount.Value;
            entSalesOrderHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
            if (cmbSalesMan.SelectedValue != null && cmbSalesMan.Text != "None")
            {
                entSalesOrderHDR.FK_SalesmanID = cmbSalesMan.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesOrderHDR.FK_SalesmanID = null;
            }
            if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
            {
                entSalesOrderHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesOrderHDR.FK_AgentID = null;
            }
            if (cmbDoctor.SelectedValue != null && cmbDoctor.Text != "None")
            {
                entSalesOrderHDR.FK_DoctorID = cmbDoctor.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesOrderHDR.FK_DoctorID = null;
            }
            entSalesOrderHDR.MobileNumber = txtMobile.Text;
            entSalesOrderHDR.CardNumber = txtCardNo.Text;
            entSalesOrderHDR.CashReceivedAmount = txtPaid.Value;
        }
        public void Export()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Sales Order files (*.sor)|*.sor";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entSalesOrderDTLs != null && entSalesOrderDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    SalesOrderSerialize _salesSerialize = new SalesOrderSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesOrderHDR = entSalesOrderHDR;
                    _salesSerialize.entSalesOrderDTLs = entSalesOrderDTLs;
                    _salesSerialize.entSalesOrderAdjustments = entSalesOrderAdjustments;
                    _salesSerialize.entSalesOrderAnalysisDTLs = entSalesOrderAnalysisDTLs;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.ExportSalesOrder(_salesSerialize, svDlg.FileName);
                }
            }
        }
        public void Import()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Sales Order files (*.sor)|*.sor";
            if (opnDlg.ShowDialog() == DialogResult.OK)
            {
                SalesOrderSerialize _salesSerialize = new SalesOrderSerialize();
                _salesSerialize = _serHelper.ImportSalesOrder(opnDlg.FileName);
                if (_salesSerialize != null)
                {
                    entSalesOrderHDR = _salesSerialize.entSalesOrderHDR;
                    entSalesOrderDTLs = _salesSerialize.entSalesOrderDTLs;
                    entSalesOrderAdjustments = _salesSerialize.entSalesOrderAdjustments;
                    entSalesOrderAnalysisDTLs = _salesSerialize.entSalesOrderAnalysisDTLs;
                    entSalesOrderHDR.id = 0;
                    foreach (SalesOrderDTL dtl in entSalesOrderDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesOrderHDRID = 0;
                    }
                    foreach (SalesOrderAdjustment dtl in entSalesOrderAdjustments)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesOrderHDRID = 0;
                    }
                    foreach (SalesOrderAnalysisDTL dtl in entSalesOrderAnalysisDTLs)
                    {
                        dtl.id = 0;
                        dtl.FK_SalesOrderHDRID = 0;
                    }
                    BindGrid();
                    ReloadGridCombos();
                }
            }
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
                if (entSalesOrderDTLs != null && entSalesOrderDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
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
                    string sPath = Application.StartupPath + "\\Temp\\SalesOrder_" + txtVoucherNo.Text + ".sor";
                    string sExportPath = Application.StartupPath + "\\Temp\\SalesOrder_" + txtVoucherNo.Text + ".pdf";
                    SalesOrderSerialize _salesSerialize = new SalesOrderSerialize();
                    SalesHDRDataAssigning();
                    _salesSerialize.entSalesOrderHDR = entSalesOrderHDR;
                    _salesSerialize.entSalesOrderDTLs = entSalesOrderDTLs;
                    _salesSerialize.entSalesOrderAdjustments = entSalesOrderAdjustments;
                    _salesSerialize.entSalesOrderAnalysisDTLs = entSalesOrderAnalysisDTLs;
                    _salesSerialize.VoucherNo = txtVoucherNo.Text;
                    _salesSerialize.VoucherDate = dtVoucherDate.Value;
                    _salesSerialize.Party = cmbParty.Text;
                    _serHelper.ExportSalesOrder(_salesSerialize, sPath);
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    _mailHelper.sSubject = "Sales Order Voucher No: " + txtVoucherNo.Text;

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
                    if (entSalesOrderHDR.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.PrintOut(MessageKeys.MsgSalesOrder, entSalesOrderHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), true, sExportPath);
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
                if (!bindSalesOrderDTL.AllowNew) { return; }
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
        private SalesOrderDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    SalesOrderDTL SalesOrderDTL = (SalesOrderDTL)dgDetails.CurrentRow.DataBoundItem;
                    return SalesOrderDTL;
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
                bindSalesOrderDTL.DataSource = null;
                bindSalesOrderDTL.DataSource = entSalesOrderDTLs;
                dgDetails.DataSource = bindSalesOrderDTL;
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
                entSalesOrderDTLs = db.SalesOrderDTLs.Where("1=2").ToList();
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

                col_VATAmount.Visible = GlobalFunctions.blnVAT;
                col_VATPerc.Visible = GlobalFunctions.blnVAT;
                col_Tax1Amount.Visible = GlobalFunctions.blnTax1;
                col_Tax1Perc.Visible = GlobalFunctions.blnTax1;
                col_Tax2Amount.Visible = GlobalFunctions.blnTax2;
                col_Tax2Perc.Visible = GlobalFunctions.blnTax2;
                col_Tax3Amount.Visible = GlobalFunctions.blnTax3;
                col_Tax3Perc.Visible = GlobalFunctions.blnTax3;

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
            SalesOrderDTL SalesOrderDTL = getCurrent();
            if (SalesOrderDTL != null)
            {
                int iProductID = SalesOrderDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, SalesOrderDTL.FK_ProductID.toInt32(), BatchName);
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
            SalesOrderDTL SalesOrderDTL = getCurrent();
            if (SalesOrderDTL != null)
            {
                int iProductID = SalesOrderDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, SalesOrderDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
        private void FillProductDetailsFromID(int iProductID)
        {
			SalesOrderDTL salesDtl = getCurrent();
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
                SalesOrderDTL salesDtl = getCurrent();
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
                // dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.SalesRate / txtExRate.Value2;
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
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.SalesOrder, out serialString, out iSerialProductID))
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
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false ||x.BuiltIn==true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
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
                this.Text = MessageKeys.MsgSalesOrder;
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
        private bool PurchaseInvoiceView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entSalesOrderDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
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
                    SalesOrderDTL SalesOrderDTL = (SalesOrderDTL)drow.DataBoundItem;
                    if (SalesOrderDTL != null && SalesOrderDTL.FK_ProductID != null)
                    {
                        if (SalesOrderDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (SalesOrderDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (SalesOrderDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((SalesOrderDTL.Qty.ToDecimal() + SalesOrderDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        try
                        {
							aniHelper.ValidateSalesRate(db, SalesOrderDTL, txtExRate.Value2);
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
                            decimal? dcmOldQty = 0;
                            if (!NewRecord)
                            {
                                using (atACCContextEntities db2 = atContext.CreateContext())
                                {
                                    var OldDTL = db2.SalesOrderDTLs.Where(x => x.id == SalesOrderDTL.id).SingleOrDefault();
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
                            aniHelper.ValidateNegetiveStock(SalesOrderDTL, NewRecord, CmbDepo.SelectedValue.ToInt32(), dcmOldQty);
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
                    entSalesOrderHDR.Sanctioned = true;
                }
                else
                {
                    entSalesOrderHDR.Sanctioned = false;
                }
                #endregion
                #region Saving Sales Order  Hdr Entity
                SalesHDRDataAssigning();
                if (NewRecord)
                {
                    db.SalesOrderHDRs.AddObject(entSalesOrderHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesOrderHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldSalesOrderDTLs.Select(x => new { id = x.id });
                var a2 = entSalesOrderDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalesOrderDTL delItem = entOldSalesOrderDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.SalesOrderDTLs.DeleteObject(delItem);
                    entSalesOrderDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldSalesOrderAdjustments.Select(x => new { id = x.id });
                var ad2 = entSalesOrderAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    SalesOrderAdjustment addelItem = entOldSalesOrderAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.SalesOrderAdjustments.DeleteObject(addelItem);
                    entSalesOrderAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldSalesOrderAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entSalesOrderAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    SalesOrderAnalysisDTL andelItem = entOldSalesOrderAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.SalesOrderAnalysisDTLs.DeleteObject(andelItem);
                    entSalesOrderAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (SalesOrderAdjustment adjustmentDtl in entSalesOrderAdjustments)
                {
                        adjustmentDtl.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalesOrderAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.SalesOrderAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (SalesOrderAnalysisDTL anlysisdtl in entSalesOrderAnalysisDTLs)
                {
                    anlysisdtl.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesOrderAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.SalesOrderAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating SalesOrderDTLs
                int iRowNo = 0;
                foreach (SalesOrderDTL SalesOrderDTL in bindSalesOrderDTL.List)
                {
                    if (SalesOrderDTL.FK_ProductID != null)
                    {
                        iRowNo--;
                        SalesOrderDTL.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                        SalesOrderDTL.ContextID = iContextID;
                        SalesOrderDTL.LocationID = GlobalFunctions.LoginLocationID;
                        SalesOrderDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (SalesOrderDTL.FK_RateID == 0)
                        {
                            SalesOrderDTL.FK_RateID = null;
                        }
                        if (SalesOrderDTL.FK_BatchID == 0)
                        {
                            SalesOrderDTL.FK_BatchID = null;
                        }
                        if (db.SalesOrderDTLs.Where(x => x.id == SalesOrderDTL.id).ToList().Count == 0)
                        {
                            SalesOrderDTL.id = iRowNo;
                            db.SalesOrderDTLs.AddObject(SalesOrderDTL);
                        }
                        else
                        {
                           
                            db.ObjectStateManager.ChangeObjectState(SalesOrderDTL, System.Data.EntityState.Modified);
                        }

                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (SalesOrderDTL.ExpressionValues != null)
                            {
                                foreach (var item in SalesOrderDTL.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_SalesOrderDTLID = SalesOrderDTL.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(SalesOrderDTL);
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
                    List<GridData> _griddata = entSalesOrderDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entSalesOrderHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.SalesOrder);
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.SalesOrder, entSalesOrderHDR.id);
                }
                #endregion
                db.SaveChanges();
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    db = atContext.CreateContext();
                    SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesOrder, entSalesOrderHDR.id);
                    int i = 1;
                    foreach (SalesOrderDTL SalesOrderDTL in bindSalesOrderDTL.List)
                    {
                        if (SalesOrderDTL.FK_ProductID != null)
                        {
                            IInventoryDTL2 inventoryDtl = (IInventoryDTL2)SalesOrderDTL;
                            SerialHelper.SaveSerialNos(ref db, ENMVMTTransactionType.SalesOrder, entSalesOrderHDR, inventoryDtl);
                        }
                        i++;
                    }
                }
                #region Adding or Updating Sales Estimation Mapping
                entEstimationSalesOrderMappingsOld = db.EstimationSalesOrderMappings
                 .Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
                // Deleting Old Mappings
                foreach (EstimationSalesOrderMapping mapp in entEstimationSalesOrderMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (SalesOrderDTL SalesOrderDTL in bindSalesOrderDTL.List)
                {
                    if (SalesOrderDTL.FK_ProductID != null && SalesOrderDTL.SalesEstimationDTLID!=null)
                    {
                        EstimationSalesOrderMapping NewMapp = new EstimationSalesOrderMapping();
                        NewMapp.FK_SalesEstimationHDRID = SalesOrderDTL.SalesEstimationHDRID;
                        NewMapp.FK_SalesEstimationDTLID = SalesOrderDTL.SalesEstimationDTLID;
                        NewMapp.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                        NewMapp.FK_SalesOrderDTLID = SalesOrderDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.EstimationSalesOrderMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                db.SaveChanges(); // Save Changes For Mappings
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
					if(updEx.InnerException.Message.Contains("UC_SalesOrderVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbSalesType.SelectedValue.ToInt32();
                            SalesOrderHDR _sales = db.SalesOrderHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType =(int)ENMVMTTransactionType.SalesOrder;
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entSalesOrderHDR.id, ENMVMTTransactionType.SalesOrder);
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
                            SalesOrderDTL dTL = _invDtl as SalesOrderDTL;
                            if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                            dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                            ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                        }
                        SelectProductDetails();
                        ANICommon.ShowSerialNumbers(getCurrent(), entSalesOrderHDR.id, ENMVMTTransactionType.SalesOrder);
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
                
                SalesOrderDTL pdtl = getCurrent();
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
                SalesOrderDTL pdtl = getCurrent();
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

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
           
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();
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
                SalesOrderDTL dTL = getCurrent();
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
                SalesOrderDTL dTL = getCurrent();
                AdditionalUsertTypesView view = new AdditionalUsertTypesView(dTL);
                view.ShowDialog();
            }
            else if (e.Shift && e.KeyCode == Keys.Enter)
            {
                if (dgDetails.CurrentRow != null)
                {
                    entSalesOrderDTLs.Insert(dgDetails.CurrentRow.Index, new SalesOrderDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //SalesOrderDTL pdtl = (SalesOrderDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
            frmSalesOrderAdditional frm = new frmSalesOrderAdditional(entSalesOrderHDR,entStateCodes);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            SalesOrderAdjustmentView frm = new SalesOrderAdjustmentView(entSalesOrderAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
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
            foreach (SalesOrderDTL dtl in entSalesOrderDTLs)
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
                frmSalesOrderAnalysis frm = new frmSalesOrderAnalysis(entSalesOrderAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
                        printInvoice.SetPrintFormat("Sales Order", cmbSalesType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.F5:
                        GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory,!GlobalFunctions.blnSalesHistory);
                        GlobalFunctions.blnSalesHistory = !GlobalFunctions.blnSalesHistory;
                        atNotify.Visible = true;
                        atNotify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        atNotify.BalloonTipText = "Sales Order History " + (GlobalFunctions.blnSalesHistory ? "Enabled" : "Disabled");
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
                        if (atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow,  MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            foreach (IInventoryDTL invDtl in entSalesOrderDTLs)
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
                        ANICommon.ShowSerialNumbers(getCurrent(),entSalesOrderHDR.id, ENMVMTTransactionType.SalesOrder);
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
                    ShowBalanceCalculator();
                   // btnNewDoctor_Click(sender, e);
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
        #endregion
        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entSalesOrderHDR.Cancelled.toBool())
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
            SalesSettings sett = new SalesSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
                GlobalFunctions.fnLoadANILocalSettings();
            }
        } 
        #endregion
        private void btnAgainstSE_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }
            EstimationSalesOrderMappingView frm = new EstimationSalesOrderMappingView(entSalesOrderHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldMappHDR, dtOldMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromSE(frm.dtMappDTL, frm.dtMappHDR);
                dtOldMappHDR = frm.dtMappHDR;
                dtOldMappDTL = frm.dtMappDTL;
            }
        }
        private void btnNewCustomer_Click(object sender, EventArgs e)
        {
            LoyaltyCustomerView frmCust = new LoyaltyCustomerView(txtMobile.Text, true, cmbParty.SelectedValue.ToInt32());
            if (frmCust.ShowDialog() == DialogResult.OK)
            {

            }
        }
        #region CallingFrom SE
        private void FillFromSE(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, isalesEstimationHdrID;

            List<DataRow> salesEstimationList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = salesEstimationList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                isalesEstimationHdrID = salesEstimationList[0]["hdrid"].ToString().ToInt32();
                SalesEstimationHDR hdr = db.SalesEstimationHDRs.Where(x => x.id == isalesEstimationHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesOrderHDR.DocThru = hdr.DocThru;
                entSalesOrderHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                CmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entSalesOrderHDR.Mode = hdr.Mode;
                entSalesOrderHDR.Note1 = hdr.Note1;
                entSalesOrderHDR.Note2 = hdr.Note2;
                entSalesOrderHDR.Note3 = hdr.Note3;
                entSalesOrderHDR.Note4 = hdr.Note4;
                entSalesOrderHDR.Note5 = hdr.Note5;
                entSalesOrderHDR.Transport = hdr.Transport;
                entSalesOrderHDR.Cases = hdr.Cases;
                entSalesOrderHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entSalesOrderHDR.RRMRNO = hdr.RRMRNO;

                entSalesOrderHDR.Remarks = hdr.Remarks;
                entSalesOrderHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesOrderHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesOrderHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesOrderHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesOrderHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesOrderHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesOrderHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesOrderHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesOrderHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesEstimationAdjustment> entSalesEstimationAdjustments = db.SalesEstimationAdjustments.Where(x => x.FK_SalesEstimationHDRID == isalesEstimationHdrID).ToList();
                entSalesOrderAdjustments.Clear();
                foreach (SalesEstimationAdjustment adj in entSalesEstimationAdjustments)
                {
                    SalesOrderAdjustment piAdj = new SalesOrderAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                    entSalesOrderAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysis = db.SalesEstimationAnalysisDTLs.Where(x => x.FK_SalesEstimationHDRID == isalesEstimationHdrID).ToList();
                entSalesOrderAnalysisDTLs.Clear();
                foreach (SalesEstimationAnalysisDTL analysis in entSalesEstimationAnalysis)
                {
                    SalesOrderAnalysisDTL piAnalysis = new SalesOrderAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                    entSalesOrderAnalysisDTLs.Add(piAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesOrderDTLs.Clear();
            foreach (DataRow drow in salesEstimationList)
            {
                if (drow["CurrentEstimationQty"].ToString().ToDecimal() == 0 && drow["CurrentEstimationFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesEstimationDTL Estimationdtl = db.SalesEstimationDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Estimationdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesOrderDTL salesOrderDtl = new SalesOrderDTL();
                salesOrderDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                salesOrderDtl.SalesEstimationHDRID = Estimationdtl.FK_SalesEstimationHDRID;
                salesOrderDtl.SalesEstimationDTLID = Estimationdtl.id;
                salesOrderDtl.ProductCode = p.Code;
                salesOrderDtl.ProductName = p.Name;
                salesOrderDtl.ItemNote = Estimationdtl.ItemNote;
                salesOrderDtl.FK_BatchID = Estimationdtl.FK_BatchID;
                salesOrderDtl.FK_UnitID = Estimationdtl.FK_UnitID;
                salesOrderDtl.FK_RateID = Estimationdtl.FK_RateID;
                salesOrderDtl.UserType1 = Estimationdtl.UserType1;
                salesOrderDtl.UserType2 = Estimationdtl.UserType2;
                salesOrderDtl.UserType3 = Estimationdtl.UserType3;
                salesOrderDtl.UserType4 = Estimationdtl.UserType4;
                salesOrderDtl.Rate = Estimationdtl.Rate;
                salesOrderDtl.Qty = drow["CurrentEstimationQty"].ToString().ToDecimal();
                salesOrderDtl.Amount = Estimationdtl.Amount;
                salesOrderDtl.SlabDiscountPerc = Estimationdtl.SlabDiscountPerc;
                salesOrderDtl.SlabDiscount = Estimationdtl.SlabDiscount;
                salesOrderDtl.AddnlDiscount = Estimationdtl.AddnlDiscount;
                salesOrderDtl.TaxableAmount = Estimationdtl.TaxableAmount;
                salesOrderDtl.CGSTPerc = Estimationdtl.CGSTPerc;
                salesOrderDtl.CGSTAmount = Estimationdtl.CGSTAmount;
                salesOrderDtl.SGSTPerc = Estimationdtl.SGSTPerc;
                salesOrderDtl.SGSTAmount = Estimationdtl.SGSTAmount;
                salesOrderDtl.IGSTPerc = Estimationdtl.IGSTPerc;
                salesOrderDtl.IGSTAmount = Estimationdtl.IGSTAmount;
                salesOrderDtl.VATPerc = Estimationdtl.VATPerc;
                salesOrderDtl.VATAmount = Estimationdtl.VATAmount;
                salesOrderDtl.ExcisePerc = Estimationdtl.ExcisePerc;
                salesOrderDtl.ExciseAmount = Estimationdtl.ExciseAmount;
                salesOrderDtl.Tax1Perc = Estimationdtl.Tax1Perc;
                salesOrderDtl.Tax1Amount = Estimationdtl.Tax1Amount;
                salesOrderDtl.Tax2Perc = Estimationdtl.Tax2Perc;
                salesOrderDtl.Tax2Amount = Estimationdtl.Tax2Amount;
                salesOrderDtl.Tax3Perc = Estimationdtl.Tax3Perc;
                salesOrderDtl.Tax3Amount = Estimationdtl.Tax3Amount;
                salesOrderDtl.AddnlTaxPerc = Estimationdtl.AddnlTaxPerc;
                salesOrderDtl.AddnlTaxAmount = Estimationdtl.AddnlTaxAmount;
                salesOrderDtl.InclusiveRate = Estimationdtl.InclusiveRate;
                salesOrderDtl.NetAmount = Estimationdtl.NetAmount;
              //  salesOrderDtl.FK_ProductRateID = Estimationdtl.FK_ProductRateID;
                salesOrderDtl.DiscountPerc = Estimationdtl.DiscountPerc;
                salesOrderDtl.SpcialDiscount = Estimationdtl.SpcialDiscount;
                salesOrderDtl.AddnlDiscPerc = Estimationdtl.AddnlDiscPerc;
                salesOrderDtl.FreeQty = drow["CurrentEstimationFreeQty"].ToString().ToDecimal();
                salesOrderDtl.FK_TAX1SlabID = Estimationdtl.FK_TAX1SlabID;
                salesOrderDtl.FK_TAX2SlabID = Estimationdtl.FK_TAX2SlabID;
                salesOrderDtl.FK_TAX3SlabID = Estimationdtl.FK_TAX3SlabID;
                salesOrderDtl.FK_AddnlTaxSlabID = Estimationdtl.FK_AddnlTaxSlabID;
                salesOrderDtl.FK_VATSlabID = Estimationdtl.FK_VATSlabID;
                salesOrderDtl.FK_DiscountSlabID = Estimationdtl.FK_DiscountSlabID;
                salesOrderDtl.FK_ExciseSlabID = Estimationdtl.FK_ExciseSlabID;
                salesOrderDtl.FK_GSTSlabID = Estimationdtl.FK_GSTSlabID;
                salesOrderDtl.AddnlAmount = Estimationdtl.AddnlAmount;
                salesOrderDtl.InclAddnlAmount = Estimationdtl.InclAddnlAmount;
                salesOrderDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, salesOrderDtl.FK_ProductID, salesOrderDtl.SalesEstimationHDRID, salesOrderDtl.SalesEstimationDTLID);
                if (blnExpression)
                {
                    salesOrderDtl.QtyExpression = Estimationdtl.QtyExpression;
                    salesOrderDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.SalesEstimation, Estimationdtl.id);
                }
                entSalesOrderDTLs.Add(salesOrderDtl);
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
			//btnAgainstSE.Enabled = true;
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

        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbSalesType.SelectedValue == null)
            {
                errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                return false;
            }
            if (entSalesOrderHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Sales Order", entSalesOrderHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;
        }

        private void SalesOrderView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            //cmbCurrency_SelectedIndexChanged(source, e);
            ApplyLoginUserSettings();
        }

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entSalesOrderHDR != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entSalesOrderHDR.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
            }
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }
            if (blnBlockExceptRate && e.ColumnIndex != col_Rate.Index && e.ColumnIndex!=col_InclusiveRate.Index 
               && e.ColumnIndex!=col_ItemNote.Index && e.ColumnIndex!=col_UserType1.Index && e.ColumnIndex != col_UserType2.Index
               && e.ColumnIndex != col_UserType3.Index && e.ColumnIndex != col_UserType4.Index)
            {
                e.Cancel = true;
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

        

        private bool SalesOrderView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entSalesOrderHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.SalesOrder, dtVoucherDate.Value, entSalesOrderHDR.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                return false;
            }
            if (GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && cmbSalesMan.SelectedValue != null
               && cmbSalesMan.SelectedValue.ToInt32() != GlobalFunctions.iLoginSalesManID)
            {
                atMessageBox.Show("You don't have the previlege for editing other sales man's voucher!");
                return false;
            }
            blnBlockGrid = false;
            blnBlockExceptRate = false;
            return true;
        }

        private bool SalesOrderView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingSales)
            {
                PrintClick();
            }
            initEntities();
            return true;
        }

        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblSalesMan_Click(object sender, EventArgs e)
        {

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
