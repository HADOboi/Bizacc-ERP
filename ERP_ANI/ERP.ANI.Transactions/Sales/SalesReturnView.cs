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
using atACC.ANI.Transactions.Sales.SubForms;
using System.Diagnostics;
using System.CodeDom;
using Aspose.Cells.Charts;

namespace atACC.ANI.Transactions
{
    public partial class SalesReturnView : SearchFormBase2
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

        List<SalesReturnDTL> entSalesReturnDTLs;
        List<SalesReturnDTL> entOldSalesReturnDTLs;
        List<SalesReturnAdjustment> entSalesReturnAdjustments;
        List<SalesReturnAdjustment> entOldSalesReturnAdjustments;
        List<SalesReturnAnalysisDTL> entSalesReturnAnalysisDTLs;
        List<SalesReturnAnalysisDTL> entOldSalesReturnAnalysisDTLs;
        List<SalesReturnMapping> entSalesReturnMappingAccountOnly;
        Point DiscountVocherPanelMouseDownLocation;
        DiscountVoucherTransaction entDiscountVoucherTransaction;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        SalesReturnHDR entSalesReturnHDR;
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
        BundlingClass bundlingClass;

        VoucherHDR entVoucherHdr;
        VoucherHDR entVoucherHdrAgentCommission;
        atLocalSettings localSett;
        UIHelper uiHelper;
        SqlHelper sqlHelper;
        bool onLoad = false;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultSalesReturnAccount, iDefaultSalesType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        decimal AgentCommissionValue = 0;
        decimal AgentCommissionValuefromView = 0;
        decimal PrevAgentCommissionPerc = 0;
        int AgentLedgerID;
        bool blnSanctioningRequired = false;
        bool blnExpression = false;
        List<SalesReturnMapping> entSalesReturnMappingsOld;
        List<POSReturnMapping> entPOSReturnMappingsOld;
        ENMVMTTransactionType transType;
        List<MasterValue> entStateCodes;
        int iBillMultirate;
		string sKeyChar = "";
        bool blnOnMerging = false;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        DataTable dtOldSalesMappDTL;
        DataTable dtOldSalesMappHDR;
        DataTable dtOldPOSMappDTL;
        DataTable dtOldPOSMappHDR;
        bool IsKeyDownHandled = false;
        string sResubmitVoucherNo;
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
                decimal _GTSValue = entSalesReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesReturnDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entSalesReturnDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal()+ entSalesReturnDTLs.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entSalesReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesReturnDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entSalesReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entSalesReturnDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal() + entSalesReturnDTLs.Sum(x => x.Discount2).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				lblGross.Value = entSalesReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //SalesReturnDTL.AddnlDiscount = (SalesReturnDTL.GrossAmount - (SalesReturnDTL.SlabDiscount + SalesReturnDTL.SpcialDiscount)) * SalesReturnDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
                // SalesReturnDTL.AddnlDiscount = (SalesReturnDTL.GrossAmount - SalesReturnDTL.SlabDiscount) * SalesReturnDTL.AddnlDiscPerc;
                SplitAddnlDiscountGross(blnFromPercentage);
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
			{
                // SalesReturnDTL.AddnlDiscount = (SalesReturnDTL.GrossAmount - SalesReturnDTL.SpcialDiscount) * SalesReturnDTL.AddnlDiscPerc;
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
			if(entSalesReturnDTLs.Count <= 0) { return; }
			lblGross.Value = entSalesReturnDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
			foreach(SalesReturnDTL SalesReturnDTL in entSalesReturnDTLs)
			{
				if(SalesReturnDTL.FK_ProductID != null)
				{
					SalesReturnDTL.GrossAmount = (SalesReturnDTL.Qty * SalesReturnDTL.Rate).ToDecimal();
					SalesReturnDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
					SalesReturnDTL.AddnlDiscount = SalesReturnDTL.GrossAmount * SalesReturnDTL.AddnlDiscPerc / 100;
					SalesReturnDTL.AddnlDiscount = Math2.Round(SalesReturnDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
					TaxCalculations(SalesReturnDTL);
				}
			}
			dgDetails.Refresh();

			//Adjust round off diff
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entSalesReturnDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				SalesReturnDTL pdtl = entSalesReturnDTLs.First();
				pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				TaxCalculations(pdtl, null, false);
				dgDetails.Refresh();
			}
			else
			{
				txtAddDiscAmount.Value = entSalesReturnDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
			}
		}
		#endregion
        #region Constructor
        public SalesReturnView()
        {
            InitializeComponent();
            dgDetails.sGridID = "2B9BE65B-A067-4ABB-B831-9850FD4B96D2";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            uiHelper = new UIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_SalesReturn;
			transType = ENMVMTTransactionType.SalesReturn;
            bindSalesReturnDTL.AddingNew += new AddingNewEventHandler(bindSalesReturnDTL_AddingNew);
            localSett = new atLocalSettings();
            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                ToolStripMenuItem mnuReSub = new ToolStripMenuItem();
                mnuReSub.BackColor = Color.White;
                mnuReSub.Font = new Font("Open Sans", 10, FontStyle.Regular);
                mnuReSub.Text = "Resubmit All";
                //mnuReSub.Image = Properties.Resources.Copy;
                mnuReSub.Click += new EventHandler(mnuCallReSub_Click);
                ShareMenu.Items.Add(mnuReSub);

                EditButton.Visible = DeleteButton.Visible = false;
                btnResubmit.Visible = true;
                ANICommon.ZConnString = sqlHelper.getConnectionString().Replace(" ", ",");
            }
            
        }
        void mnuCallReSub_Click(object sender, EventArgs e)
        {
            try
            {
                if (atMessageBox.Show("Are you sure to submitt all", MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
                Cursor = Cursors.WaitCursor;
                List<EInvoiceHDR> invoiceHDRs = db.EInvoiceHDRs.Where(x => x.InvoiceType == "381" &&
                    (x.ACstate == null || x.ACstate.Contains("Call failed") ||
                     x.ACstate == "NOT_CLEARED" || x.ACstate == "NOT_REPORTED"))
                    .ToList();
                foreach (EInvoiceHDR invoiceHDR in invoiceHDRs)
                {
                    if (invoiceHDR.ACstate == null || invoiceHDR.ACstate.Contains("Call failed")) // Not Submitted
                    {
                        ANICommon.SignInvoiceZATCA(sqlHelper, invoiceHDR.VoucherNo, invoiceHDR.id);
                        if (!ANICommon.SubmitInvoiceZATCA(sqlHelper, invoiceHDR.VoucherNo))
                        {
                            ReLoadData(invoiceHDR.VoucherNo);
                            CancelInvoice();
                        }
                    }
                    else
                    {
                        ReSaveData(invoiceHDR.VoucherNo);
                    }
                }
                NewClick();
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
        void bindSalesReturnDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindSalesReturnDTL.Count)
            {
                bindSalesReturnDTL.RemoveAt(bindSalesReturnDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.SalesReturnHDRs.OrderByDescending(x => x.id)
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
            int _id = db.SalesReturnHDRs.Where(x => x.VoucherNo == sVNo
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
                int iTypeID = cmbSalesType.SelectedValue == null ? 0 : cmbSalesType.SelectedValue.ToInt32();
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                cmbSalesType.SelectedValue = iTypeID;
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        public override void ReLoadData(int SalesReturnHDRID)
        {
                db = atContext.CreateContext();
                onLoad = true;
                entSalesReturnHDR = db.SalesReturnHDRs.Where(x => x.id == SalesReturnHDRID).SingleOrDefault();
            if (entSalesReturnHDR != null)
            {
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entSalesReturnHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entSalesReturnHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesReturnAccount
                if (entSalesAccounts.Where(x => x.id == entSalesReturnHDR.FK_SalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entSalesReturnHDR.FK_SalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesReturnAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entSalesReturnHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entSalesReturnHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
                    objLib.fnFillCombo(ref col_Depot, new List<Branch>(entdepoBranches), "Name", "id");
                }
                #endregion

                #region Saleman
                if (entSalesReturnHDR.FK_SalesmanID != null)
                {
                    if (entSalesMans.Where(x => x.id == entSalesReturnHDR.FK_SalesmanID).ToList().Count == 0)
                    {
                        Employee _Salesman = new Employee();
                        _Salesman = db.Employees.Where(x => x.id == entSalesReturnHDR.FK_SalesmanID).SingleOrDefault();
                        entSalesMans.Add(_Salesman);
                        objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
                    }
                }
                #endregion

                #region Agent
                if (entSalesReturnHDR.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entSalesReturnHDR.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entSalesReturnHDR.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion

                #region Doctor
                if (entSalesReturnHDR.FK_DoctorID != null)
                {
                    if (entDoctors.Where(x => x.id == entSalesReturnHDR.FK_DoctorID).ToList().Count == 0)
                    {
                        Employee _Doctor = new Employee();
                        _Doctor = db.Employees.Where(x => x.id == entSalesReturnHDR.FK_DoctorID).SingleOrDefault();
                        entDoctors.Add(_Doctor);
                        objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                    }
                }
                #endregion
                #endregion

                NewRecord = false;
                txtVoucherNo.Text = entSalesReturnHDR.VoucherNo;
                dtVoucherDate.Value = entSalesReturnHDR.VoucherDate.Value;

                if (entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != null && GlobalFunctions.blnAgentCommissionInSalesInvoice)
                {
                    List<VoucherDTL> AgentCommissionDTL = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entSalesReturnHDR.FK_AgentCommissionVoucherHDRID && x.FK_AccountID != 45).ToList();
                    AgentCommissionValue = AgentCommissionDTL.Select(x => x.HomeCurrencyAmount.ToDecimal()).FirstOrDefault();
                    PrevAgentCommissionPerc = AgentCommissionValue / (entSalesReturnHDR.GrandTotal.Value * entSalesReturnHDR.ExRate.Value) * 100;
                }

                cmbDepo.SelectedValue = entSalesReturnHDR.FK_DepoBranchID;
                txtAdnlRoundoff.Value = entSalesReturnHDR.AddnlRoundoff.ToDecimal();
				cmbParty.SelectedValue = entSalesReturnHDR.FK_CashAccountID;
                cmbSalesReturnAccount.SelectedValue = entSalesReturnHDR.FK_SalesAccountID;
                cmbCurrency.SelectedValue = entSalesReturnHDR.FK_CurrencyHdrID;
                cmbSalesType.SelectedValue = entSalesReturnHDR.FK_SalesType;
                txtRemarks.Text = entSalesReturnHDR.Remarks;
                if (!entSalesReturnHDR.Sanctioned.toBool())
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
                    }
                    lblStatus.Visible = true;
                }
                else if (entSalesReturnHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entSalesReturnHDR.ExRate.ToDecimal();
                txtDueDays.Value = entSalesReturnHDR.DueDays.ToDecimal();
                txtPartyName.Text = entSalesReturnHDR.PartysName;
                
                txtAddDiscAmount.Value = entSalesReturnHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entSalesReturnHDR.AddnlDiscountPerc.ToDecimal();
                if (entSalesReturnHDR.FK_SalesmanID != null)
                { cmbSalesMan.SelectedValue = entSalesReturnHDR.FK_SalesmanID; }
                else { cmbSalesMan.SelectedIndex = -1; }
                if (entSalesReturnHDR.FK_AgentID != null)
                { cmbAgent.SelectedValue = entSalesReturnHDR.FK_AgentID; }
                else { cmbAgent.SelectedIndex = -1; }
                if (entSalesReturnHDR.FK_DoctorID != null)
                { cmbDoctor.SelectedValue = entSalesReturnHDR.FK_DoctorID; }
                else { cmbDoctor.SelectedIndex = -1; }
                txtMobile.Text = entSalesReturnHDR.MobileNumber.ToString();
                txtCardNo.Text = entSalesReturnHDR.CardNumber.ToString();
                txtPaid.Value =(decimal)entSalesReturnHDR.CashReceivedAmount;


                var CurrentDtl = (from pdtl in db.SalesReturnDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_SalesReturnHDRID == entSalesReturnHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal() + x.pdtl.AddnlAmount.ToDecimal();
                    if (col_OtherUnit.Visible)
                        x.pdtl.OtherUnit = aniHelper.GetQtyinOtherUnit(x.pdtl.FK_ProductID, x.pdtl.Qty, x.pdtl.FreeQty, x.pdtl.FK_UnitID);
                });
                entSalesReturnDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldSalesReturnDTLs = new List<SalesReturnDTL>(entSalesReturnDTLs);
                entSalesReturnAdjustments = db.SalesReturnAdjustments.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                entOldSalesReturnAdjustments = new List<SalesReturnAdjustment>(entSalesReturnAdjustments);
                entSalesReturnAnalysisDTLs = db.SalesReturnAnalysisDTLs.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                entOldSalesReturnAnalysisDTLs = new List<SalesReturnAnalysisDTL>(entSalesReturnAnalysisDTLs);

                entSalesReturnMappingAccountOnly = db.SalesReturnMappings.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id && x.FK_SalesReturnDTLID == null).ToList();
                

                foreach (SalesReturnDTL stkdtl in entSalesReturnDTLs)
                {
                    if (stkdtl.FK_ProductID != null)
                    {
                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesReturn, stkdtl.FK_ProductID, entSalesReturnHDR.id, stkdtl.id);
                        if (blnExpression)
                        {
                            stkdtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesReturnDTLID == stkdtl.id).ToList();
                        }
                        #region Filling Mapping DTL Sales
                        entSalesReturnMappingsOld = db.SalesReturnMappings
                .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                        SalesReturnMapping preturnMapp = entSalesReturnMappingsOld
                            .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id && x.FK_SalesReturnDTLID == stkdtl.id).SingleOrDefault();
                        if (preturnMapp != null && preturnMapp.FK_SalesInvoiceHDRID!=null)
                        {
                            stkdtl.SalesHDRID = preturnMapp.FK_SalesInvoiceHDRID;
                            stkdtl.SalesDTLID = preturnMapp.FK_SalesInvoiceDTLID;
                            bindSalesReturnDTL.AllowNew = false;
                            btnAgainstSI.Tag = "1";
                            btnAgainstPOS.Tag = "";
                        }
                        #endregion
                        #region Filling Mapping DTL POS
                        entPOSReturnMappingsOld = db.POSReturnMappings
                .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                        POSReturnMapping posreturnMapp = entPOSReturnMappingsOld
                            .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id && x.FK_SalesReturnDTLID == stkdtl.id).SingleOrDefault();
                        if (posreturnMapp != null && posreturnMapp.FK_POSHDRID!=null)
                        {
                            stkdtl.POSHDRID = posreturnMapp.FK_POSHDRID;
                            stkdtl.POSDTLID = posreturnMapp.FK_POSDTLID;
                            bindSalesReturnDTL.AllowNew = false;
                            btnAgainstPOS.Tag = "1";
                            btnAgainstSI.Tag = "";
                        }
                        #endregion
                    }
                }

                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
                {
                    DiscountVoucherTransaction discountVoucherTransaction = db.DiscountVoucherTransactions.Where(x =>
                                                   x.FK_TransactionTypeID == (int)ENMVMTTransactionType.SalesReturn &&
                                                   x.VoucherNo == entSalesReturnHDR.VoucherNo).SingleOrDefault();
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
                onLoad = false;
            }
        }
        #endregion
        #region Private Methods
        private void ShowDiscountVoucher()
        {
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                pnlDiscountVoucher.Visible = true;
                ctrlDiscountVoucher.SetFocus();
            }
        }
        
        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                SalesReturnDTL invDTL = (SalesReturnDTL)dvRow.DataBoundItem;
                if (invDTL != null && invDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, invDTL.FK_ProductID.toInt32());
                }
            }
        }
        private void FillFromSI(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, iSalesHdrID;

            List<DataRow> salesList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = salesList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                btnAgainstSI.Tag = "1";
                btnAgainstPOS.Tag = "";
                iSalesHdrID = salesList[0]["hdrid"].ToString().ToInt32();
                SalesHDR hdr = db.SalesHDRs.Where(x => x.id == iSalesHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesReturnHDR.DocThru = hdr.DocThru;
                entSalesReturnHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                
                entSalesReturnHDR.Mode = hdr.Mode;
                entSalesReturnHDR.Note1 = hdr.Note1;
                entSalesReturnHDR.Note2 = hdr.Note2;
                entSalesReturnHDR.Note3 = hdr.Note3;
                entSalesReturnHDR.Note4 = hdr.Note4;
                entSalesReturnHDR.Note5 = hdr.Note5;
                entSalesReturnHDR.Transport = hdr.Transport;
                entSalesReturnHDR.Cases = hdr.Cases;
                entSalesReturnHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entSalesReturnHDR.RRMRNO = hdr.RRMRNO;

                entSalesReturnHDR.Remarks = hdr.Remarks;
                entSalesReturnHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesReturnHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesReturnHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesReturnHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesReturnHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesReturnHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesReturnHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesReturnHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesReturnHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesAdjustment> entSalesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == iSalesHdrID).ToList();
                entSalesReturnAdjustments.Clear();
                foreach (SalesAdjustment adj in entSalesAdjustments)
                {
                    SalesReturnAdjustment returnAdj = new SalesReturnAdjustment();
                    CopyData(adj, returnAdj);
                    returnAdj.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                    entSalesReturnAdjustments.Add(returnAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesAnalysisDTL> entSalesAnalysis = db.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == iSalesHdrID).ToList();
                entSalesReturnAnalysisDTLs.Clear();
                foreach(SalesAnalysisDTL analysis in entSalesAnalysis)
                {
                    SalesReturnAnalysisDTL returnAnalysis = new SalesReturnAnalysisDTL();
                    CopyData(analysis, returnAnalysis);
                    returnAnalysis.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                    entSalesReturnAnalysisDTLs.Add(returnAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entSalesReturnDTLs.Clear();
            foreach (DataRow drow in salesList)
            {
                //if (drow["CurrentReturnQty"].ToString().ToDecimal() == 0)
                //{
                //    continue;
                //}
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesDTL salesdtl = db.SalesDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = salesdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesReturnDTL sreturnDtl = new SalesReturnDTL();
                sreturnDtl.FK_ProductID = salesdtl.FK_ProductID;
                sreturnDtl.SalesHDRID = salesdtl.FK_SalesHDRID;
                sreturnDtl.SalesDTLID = salesdtl.id;
                sreturnDtl.ProductCode = p.Code;
                sreturnDtl.ProductName = p.Name;
                sreturnDtl.ItemNote = salesdtl.ItemNote;
                sreturnDtl.FK_BatchID = salesdtl.FK_BatchID;
                sreturnDtl.FK_UnitID = salesdtl.FK_UnitID;
                sreturnDtl.FK_RateID = salesdtl.FK_RateID;
                sreturnDtl.UserType1 = salesdtl.UserType1;
                sreturnDtl.UserType2 = salesdtl.UserType2;
                sreturnDtl.UserType3 = salesdtl.UserType3;
                sreturnDtl.UserType4 = salesdtl.UserType4;
                sreturnDtl.FK_DepoBranchID = salesdtl.FK_DepoBranchID;
                sreturnDtl.Rate = salesdtl.Rate;
                sreturnDtl.Qty = drow["CurrentReturnQty"].ToString().ToDecimal();
                sreturnDtl.Amount = salesdtl.Amount;
                sreturnDtl.SlabDiscountPerc = salesdtl.SlabDiscountPerc;
                sreturnDtl.SlabDiscount = salesdtl.SlabDiscount;
                sreturnDtl.AddnlDiscount = salesdtl.AddnlDiscount;
                sreturnDtl.TaxableAmount = salesdtl.TaxableAmount;
                sreturnDtl.CGSTPerc = salesdtl.CGSTPerc;
                sreturnDtl.CGSTAmount = salesdtl.CGSTAmount;
                sreturnDtl.SGSTPerc = salesdtl.SGSTPerc;
                sreturnDtl.SGSTAmount = salesdtl.SGSTAmount;
                sreturnDtl.IGSTPerc = salesdtl.IGSTPerc;
                sreturnDtl.IGSTAmount = salesdtl.IGSTAmount;
                sreturnDtl.VATPerc = salesdtl.VATPerc;
                sreturnDtl.VATAmount = salesdtl.VATAmount;
                sreturnDtl.ExcisePerc = salesdtl.ExcisePerc;
                sreturnDtl.ExciseAmount = salesdtl.ExciseAmount;
                sreturnDtl.Tax1Perc = salesdtl.Tax1Perc;
                sreturnDtl.Tax1Amount = salesdtl.Tax1Amount;
                sreturnDtl.Tax2Perc = salesdtl.Tax2Perc;
                sreturnDtl.Tax2Amount = salesdtl.Tax2Amount;
                sreturnDtl.Tax3Perc = salesdtl.Tax3Perc;
                sreturnDtl.Tax3Amount = salesdtl.Tax3Amount;
                sreturnDtl.AddnlTaxPerc = salesdtl.AddnlTaxPerc;
                sreturnDtl.AddnlTaxAmount = salesdtl.AddnlTaxAmount;
                sreturnDtl.InclusiveRate = salesdtl.InclusiveRate;
                sreturnDtl.NetAmount = salesdtl.NetAmount;
                sreturnDtl.Discount2 = salesdtl.Discount2;
                sreturnDtl.Discount2Perc = salesdtl.Discount2Perc;
            //    sreturnDtl.FK_ProductRateID = salesdtl.FK_ProductRateID;
                sreturnDtl.DiscountPerc = salesdtl.DiscountPerc;
                sreturnDtl.SpcialDiscount = salesdtl.SpcialDiscount;
                sreturnDtl.AddnlDiscPerc = salesdtl.AddnlDiscPerc;
                sreturnDtl.FreeQty = drow["CurrentReturnFreeQty"].ToString().ToDecimal();
                sreturnDtl.FK_TAX1SlabID = salesdtl.FK_TAX1SlabID;
                sreturnDtl.FK_TAX2SlabID = salesdtl.FK_TAX2SlabID;
                sreturnDtl.FK_TAX3SlabID = salesdtl.FK_TAX3SlabID;
                sreturnDtl.FK_AddnlTaxSlabID = salesdtl.FK_AddnlTaxSlabID;
                sreturnDtl.FK_VATSlabID = salesdtl.FK_VATSlabID;
                sreturnDtl.FK_DiscountSlabID = salesdtl.FK_DiscountSlabID;
                sreturnDtl.FK_ExciseSlabID = salesdtl.FK_ExciseSlabID;
                sreturnDtl.FK_GSTSlabID = salesdtl.FK_GSTSlabID;
                sreturnDtl.AddnlAmount = salesdtl.AddnlAmount;
                sreturnDtl.InclAddnlAmount = salesdtl.InclAddnlAmount;
                sreturnDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.Sales, sreturnDtl.FK_ProductID, sreturnDtl.SalesHDRID, sreturnDtl.SalesDTLID);
                entSalesReturnDTLs.Add(sreturnDtl);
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
			//btnAgainstSI.Enabled = true;
			cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        private void FillFromPOS(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, iSalesHdrID;

            List<DataRow> salesList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = salesList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                btnAgainstPOS.Tag = "1";
                btnAgainstSI.Tag = "";
                iSalesHdrID = salesList[0]["hdrid"].ToString().ToInt32();
                POSHDR hdr = db.POSHDRs.Where(x => x.id == iSalesHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entSalesReturnHDR.DocThru = hdr.DocThru;
                entSalesReturnHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;

                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                entSalesReturnHDR.Mode = hdr.Mode;
                entSalesReturnHDR.Note1 = hdr.Note1;
                entSalesReturnHDR.Note2 = hdr.Note2;
                entSalesReturnHDR.Note3 = hdr.Note3;
                entSalesReturnHDR.Note4 = hdr.Note4;
                entSalesReturnHDR.Note5 = hdr.Note5;
                entSalesReturnHDR.Transport = hdr.Transport;
                entSalesReturnHDR.Cases = hdr.Cases;
                entSalesReturnHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entSalesReturnHDR.RRMRNO = hdr.RRMRNO;
                
            }
            #region Copying DTL Data
            entSalesReturnDTLs.Clear();
            foreach (DataRow drow in salesList)
            {
                if (drow["CurrentReturnQty"].ToString().ToDecimal() == 0 && drow["CurrentReturnFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                POSDTL salesdtl = db.POSDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = salesdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                SalesReturnDTL sreturnDtl = new SalesReturnDTL();
                sreturnDtl.FK_ProductID = salesdtl.FK_ProductID;
                sreturnDtl.POSHDRID = salesdtl.FK_POSHDRID;
                sreturnDtl.POSDTLID = salesdtl.id;
                sreturnDtl.ProductCode = p.Code;
                sreturnDtl.ProductName = p.Name;
                sreturnDtl.ItemNote = salesdtl.ItemNote;
                sreturnDtl.FK_BatchID = salesdtl.FK_BatchID;
                sreturnDtl.FK_UnitID = salesdtl.FK_UnitID;
                sreturnDtl.FK_RateID = salesdtl.FK_RateID;
                sreturnDtl.UserType1 = salesdtl.UserType1;
                sreturnDtl.UserType2 = salesdtl.UserType2;
                sreturnDtl.UserType3 = salesdtl.UserType3;
                sreturnDtl.UserType4 = salesdtl.UserType4;
                sreturnDtl.Rate = salesdtl.Rate;
                sreturnDtl.Qty = drow["CurrentReturnQty"].ToString().ToDecimal();
                sreturnDtl.Amount = salesdtl.Amount;
                sreturnDtl.SlabDiscountPerc = salesdtl.SlabDiscountPerc;
                sreturnDtl.SlabDiscount = salesdtl.SlabDiscount;
                sreturnDtl.AddnlDiscount = salesdtl.AddnlDiscount;
                sreturnDtl.TaxableAmount = salesdtl.TaxableAmount;
                sreturnDtl.CGSTPerc = salesdtl.CGSTPerc;
                sreturnDtl.CGSTAmount = salesdtl.CGSTAmount;
                sreturnDtl.SGSTPerc = salesdtl.SGSTPerc;
                sreturnDtl.SGSTAmount = salesdtl.SGSTAmount;
                sreturnDtl.IGSTPerc = salesdtl.IGSTPerc;
                sreturnDtl.IGSTAmount = salesdtl.IGSTAmount;
                sreturnDtl.VATPerc = salesdtl.VATPerc;
                sreturnDtl.VATAmount = salesdtl.VATAmount;
                sreturnDtl.ExcisePerc = salesdtl.ExcisePerc;
                sreturnDtl.ExciseAmount = salesdtl.ExciseAmount;
                sreturnDtl.Tax1Perc = salesdtl.Tax1Perc;
                sreturnDtl.Tax1Amount = salesdtl.Tax1Amount;
                sreturnDtl.Tax2Perc = salesdtl.Tax2Perc;
                sreturnDtl.Tax2Amount = salesdtl.Tax2Amount;
                sreturnDtl.Tax3Perc = salesdtl.Tax3Perc;
                sreturnDtl.Tax3Amount = salesdtl.Tax3Amount;
                sreturnDtl.AddnlTaxPerc = salesdtl.AddnlTaxPerc;
                sreturnDtl.AddnlTaxAmount = salesdtl.AddnlTaxAmount;
                sreturnDtl.InclusiveRate = salesdtl.InclusiveRate;
                sreturnDtl.NetAmount = salesdtl.NetAmount;
                //    sreturnDtl.FK_ProductRateID = salesdtl.FK_ProductRateID;
                sreturnDtl.DiscountPerc = salesdtl.DiscountPerc;
                sreturnDtl.SpcialDiscount = salesdtl.SpcialDiscount;
                sreturnDtl.AddnlDiscPerc = salesdtl.AddnlDiscPerc;
                sreturnDtl.FreeQty = drow["CurrentReturnFreeQty"].ToString().ToDecimal();
                sreturnDtl.FK_TAX1SlabID = salesdtl.FK_TAX1SlabID;
                sreturnDtl.FK_TAX2SlabID = salesdtl.FK_TAX2SlabID;
                sreturnDtl.FK_TAX3SlabID = salesdtl.FK_TAX3SlabID;
                sreturnDtl.FK_AddnlTaxSlabID = salesdtl.FK_AddnlTaxSlabID;
                sreturnDtl.FK_VATSlabID = salesdtl.FK_VATSlabID;
                sreturnDtl.FK_DiscountSlabID = salesdtl.FK_DiscountSlabID;
                sreturnDtl.FK_ExciseSlabID = salesdtl.FK_ExciseSlabID;
                sreturnDtl.FK_GSTSlabID = salesdtl.FK_GSTSlabID;
                sreturnDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.POS, sreturnDtl.FK_ProductID, sreturnDtl.POSHDRID, sreturnDtl.POSDTLID);
                entSalesReturnDTLs.Add(sreturnDtl);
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
            //btnAgainstSI.Enabled = true;
            cmbParty.Enabled = false;
            blnBlockExceptRate = true;
            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
        }
        private void LoadProducts()
        {
            entProducts = db.Products.Where("1=2").ToList();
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
                .ToList()
                .OrderBy(x=>x.Name).ToList();
            entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
											.Where(x => x.FK_BranchType == ibranchtype && x.Status == true).OrderBy(x => x.Name).ToList();
			entCashorParty = aniHelper.GetCashorPartyEntity(db);
            entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45 && x.id != GlobalFunctions.iSalesAccountID).OrderBy(x=>x.LedgerName)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))    
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();

            entSalesReturnHDR = new SalesReturnHDR();
            entDiscountVoucherTransaction = new DiscountVoucherTransaction();
            ctrlDiscountVoucher.Clear();
            entAgents = db.Agents
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .ToList()
                .OrderBy(x=>x.Name).ToList();
            entSalesMans = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x=>x.Name).ToList();

            entDoctors = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.TemporaryDoctor).OrderBy(x=>x.Name).ToList();
            entCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList).OrderBy(x=>x.Name).ToList();
            entAgents.Add(new Agent() { id = 0, Name = "None" });
            entSalesMans.Add(new Employee() { id = 0, Name = "None" });
            entDoctors.Add(new Employee() { id = 0, Name = "None" });
            entProductRates = db.ProductRates.Where("1=2").ToList();
            entMultirates = db.MultiRates.OrderBy(x=>x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
			entSalesType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entSalesReturnDTLs = db.SalesReturnDTLs.Where("1=2").ToList();
            entOldSalesReturnDTLs = new List<SalesReturnDTL>(entSalesReturnDTLs);
            entSalesReturnAdjustments = db.SalesReturnAdjustments.Where("1=2").ToList();
            entOldSalesReturnAdjustments = new List<SalesReturnAdjustment>(entSalesReturnAdjustments);
            entSalesReturnAnalysisDTLs = db.SalesReturnAnalysisDTLs.Where("1=2").ToList();
            entOldSalesReturnAnalysisDTLs = new List<SalesReturnAnalysisDTL>(entSalesReturnAnalysisDTLs);
            entSalesReturnMappingAccountOnly = new List<SalesReturnMapping>();

            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
            var entPartyNames = db.SalesReturnHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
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
            objLib.fnFillCombo(ref col_Depot, new List<Branch>(entdepoBranches), "Name", "id");
            col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";
            col_SalesMan.DisplayMember = "Name"; col_SalesMan.ValueMember = "id";
            col_SalesMan.DataSource = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x=>x.Name).ToList();

           
            objLib.fnFillCombo(ref cmbSalesReturnAccount, entSalesAccounts, "LedgerName", "id");
			objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbSalesType, entSalesType, "Description", "id");
            objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
            objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
            objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");

        }
        private void CalcRowAmount()
        {
			SalesReturnDTL SalesReturnDTL = new SalesReturnDTL();
			SalesReturnDTL = getCurrent();
			TaxCalculations(SalesReturnDTL, dgDetails.CurrentCell);
        }
        private void CalculateAgentCommission()
        {
            if (AgentCommissionValuefromView == 0)
            {
                if (!NewRecord && entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != null)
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
                entSalesReturnHDR = new SalesReturnHDR();
                entDiscountVoucherTransaction = new DiscountVoucherTransaction();
                ctrlDiscountVoucher.Clear();
                ctrlDiscountVoucher.Enabled = true;
                cmbDepo.SelectedIndex = -1;
                bindSalesReturnDTL.AllowNew = true;
                lblNetTot.Value = 0;
                lblTotQty.Value = 0;
                lblStatus.Visible=false;
                lblGross.Value = 0;
                lblTotQty.Value = 0;
                lblTotDiscount.Value = 0;
                blnOnMerging = false;
                btnAgainstSI.Tag = "";
                btnAgainstPOS.Tag = "";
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
                lblTotalTax.Clear();
                txtTotalTax.Value = 0;
                sResubmitVoucherNo = "";
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                dtOldSalesMappDTL = new DataTable();
                dtOldSalesMappHDR = new DataTable();
                dtOldPOSMappDTL = new DataTable();
                dtOldPOSMappHDR = new DataTable();
                bundlingClass = new BundlingClass();
                AgentCommissionValue = AgentCommissionValuefromView = PrevAgentCommissionPerc = 0;
                btnSetPayable.Tag = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void DeleteExpressionValues(SalesReturnDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_SalesReturnDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        private void ApplyLoginUserSettings()
        {
            cmbSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
            btnNewSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
            cmbDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
            col_Depot.ReadOnly = GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            cmbSalesReturnAccount.Enabled = !GlobalFunctions.blnUsrLockSalesReturnAccount;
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

            if (GlobalFunctions.iLoginSalesManID != 0)
            {
                cmbSalesMan.SelectedValue = GlobalFunctions.iLoginSalesManID;
            }
        }
        private void GetSeqNo(string svno)
        {
            int iSalesTypeID = cmbSalesType.SelectedValue == null ? 0 : cmbSalesType.SelectedValue.ToString().ToInt32();
            int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalesReturn, iSalesTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entSalesReturnDTLs.Count > 0)
            {
                lblGross.Value = entSalesReturnDTLs.Sum(x => x.Amount + (x.AddnlAmount ?? 0)).ToRound();
                lblTotQty.Value = entSalesReturnDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                if (GlobalFunctions.blnMultiQtyColumnInTransactions)
                {
                    List<int?> unitIDs = entSalesReturnDTLs.Select(x => x.FK_UnitID).ToList();
                    List<ProductUnit> productUnits = db.ProductUnits.Where(x => unitIDs.Contains(x.id)).ToList();
                    decimal baseQty = (from dtl in entSalesReturnDTLs
                                       join pu in productUnits on dtl.FK_UnitID equals pu.id
                                       select (pu.Name == GlobalFunctions.strMultiUnitName ||
                                        pu.Name == GlobalFunctions.strMultiUnitName2) ? (dtl.Qty ?? 0) : (dtl.Qty ?? 0) / 16
                                       ).Sum();

                    lblTotQty.Value = aniHelper.GetMultiQty(baseQty).ToDecimal();
                }
                if (blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entSalesReturnDTLs.Sum(x => x.AddnlDiscount).ToRound();
				}
                lblTotDiscount.Value = (entSalesReturnDTLs.Sum(x => x.SlabDiscount).ToRound() + entSalesReturnDTLs.Sum(x => x.AddnlDiscount).ToRound() + entSalesReturnDTLs.Sum(x => x.SpcialDiscount).ToRound());

                //**Total Tax
                lblTotalTax.lblExciseDuty = entSalesReturnDTLs.Sum(x => x.ExciseAmount).ToRound();
                lblTotalTax.lblTax1 = entSalesReturnDTLs.Sum(x => x.Tax1Amount).ToRound();
                lblTotalTax.lblTax2 = entSalesReturnDTLs.Sum(x => x.Tax2Amount).ToRound();
                lblTotalTax.lblTax3 = entSalesReturnDTLs.Sum(x => x.Tax3Amount).ToRound();
                lblTotalTax.lblAddnlTax = entSalesReturnDTLs.Sum(x => x.AddnlTaxAmount).ToRound();
                lblTotalTax.lblVAT = entSalesReturnDTLs.Sum(x => x.VATAmount).ToRound();
                lblTotalTax.lblCGST = entSalesReturnDTLs.Sum(x => x.CGSTAmount).ToRound();
                lblTotalTax.lblSGST = entSalesReturnDTLs.Sum(x => x.SGSTAmount).ToRound();
                lblTotalTax.lblIGST = entSalesReturnDTLs.Sum(x => x.IGSTAmount).ToRound();
                txtTotalTax.Value = lblTotalTax.TotalTax;

                lblNetTot.Value = entSalesReturnDTLs.Sum(x => x.NetAmount).ToRound();
				CalcGrandTotal();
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
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions)
            {
                if (ctrlDiscountVoucher.Discount > 0)
                {
                    lblGrandTotal.Value = lblGrandTotal.Value - ctrlDiscountVoucher.Discount.ToDecimal();
                }
            }
            lblGrandTotal.Value = lblGrandTotal.Value + txtAdnlRoundoff.Value;
            txtLocalCurrency.Value = lblGrandTotal.Value * txtExRate.Value2;
            RecalculateAnalysis();
		}
        private void SelectProductDetails()
        {
            SalesReturnDTL salesDTL = (SalesReturnDTL)dgDetails.CurrentRow.DataBoundItem;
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
            SalesReturnDTL SalesReturnDTL = getCurrent();
            if (SalesReturnDTL != null)
            {
                int iDepoID = SalesReturnDTL.FK_DepoBranchID ?? (cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32());
                prdToolTip.RefreshDetails(SalesReturnDTL.FK_ProductID.toInt32(), SalesReturnDTL.FK_BatchID, SalesReturnDTL.FK_UnitID, SalesReturnDTL.FK_RateID,
                    SalesReturnDTL.UserType1, SalesReturnDTL.UserType2, SalesReturnDTL.UserType3, SalesReturnDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales, iDepoID);
            }
        }
        private ProductRates AddToProductRates(SalesReturnDTL SalesReturnDTL)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ProductRates prate = new ProductRates();
                prate.ContextID = iContextID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.FK_ProductID = SalesReturnDTL.FK_ProductID;
                prate.FK_BatchID = SalesReturnDTL.FK_BatchID;
                prate.FK_RateID = SalesReturnDTL.FK_RateID;
                prate.FK_UnitID = SalesReturnDTL.FK_UnitID;
                prate.UserType1 = SalesReturnDTL.UserType1;
                prate.UserType2 = SalesReturnDTL.UserType2;
                prate.UserType3 = SalesReturnDTL.UserType3;
                prate.UserType4 = SalesReturnDTL.UserType4;
                prate.SalesRate = SalesReturnDTL.Rate * txtExRate.Value2;
                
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
        private void UpdateProductRates(SalesReturnDTL SalesReturnDTL)
        {
            try
            {

                //ProductRates prate = db.ProductRates.Where(x => x.id == SalesReturnDTL.FK_ProductRateID).Single();
                //prate.ContextID = iContextID;
                //prate.LocationID = GlobalFunctions.LoginLocationID;
                //prate.LoginUserID = GlobalFunctions.LoginUserID;
                //prate.FK_ProductID = SalesReturnDTL.FK_ProductID;
                //prate.FK_BatchID = SalesReturnDTL.FK_BatchID;
                //prate.FK_RateID = SalesReturnDTL.FK_RateID;
                //prate.FK_UnitID = SalesReturnDTL.FK_UnitID;
                //prate.UserType1 = SalesReturnDTL.UserType1;
                //prate.UserType2 = SalesReturnDTL.UserType2;
                //prate.UserType3 = SalesReturnDTL.UserType3;
                //prate.UserType4 = SalesReturnDTL.UserType4;
                //prate.SalesRate = SalesReturnDTL.Rate * txtExRate.Value2;
                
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
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.SalesReturn).Single().NoofDecimals.ToString2();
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
            ctrlDiscountVoucher.Format = NumberFormat;

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesReturn);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
      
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
            lblMobile.Visible = GlobalFunctions.blnShowMobileInSales;
            txtMobile.Visible = GlobalFunctions.blnShowMobileInSales;
            lblCardNumber.Visible = GlobalFunctions.blnShowCardNumberInSales;
            txtCardNo.Visible = GlobalFunctions.blnShowCardNumberInSales;
            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            btnNewSalesMan.Visible=GlobalFunctions.blnSalesBySalesMan;
            btnNewDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            btnNewParty.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Party).MenuVisible.Value;

            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            lblDepot.Visible = GlobalFunctions.blnSubDepo;
            cmbDepo.Visible = GlobalFunctions.blnSubDepo;
            
            if (GlobalFunctions.blnKeralaFloodCess)
            {
                col_AddnlTaxPerc.HeaderText = MessageKeys.MsgKFC + " %";
                col_AddnlTaxAmount.HeaderText = MessageKeys.MsgKFC;
            }

            txtLocalCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            blnExpression = db.ExpressionDTLs.Any();

            if (GlobalFunctions.blnManpowerSupplyManagement)
                Text = Text.Replace("Sales", "Placement");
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
            iDefaultSalesReturnAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesReturn).Single().Value.toInt32();
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbSalesReturnAccount.SelectedValue = iDefaultSalesReturnAccount;
            if (cmbDepo.Items.Count == 1)
                cmbDepo.SelectedIndex = 0;
            else
                cmbDepo.SelectedValue = iDefaultDepo;
            cmbSalesType.SelectedValue = iDefaultSalesType;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entSalesReturnAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entSalesReturnAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (SalesReturnDTL dtl in entSalesReturnDTLs) 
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
            foreach (SalesReturnAdjustment adj in entSalesReturnAdjustments)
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
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entSalesReturnAnalysisDTLs.Count == 0)
            {
                entSalesReturnAnalysisDTLs.Add(new SalesReturnAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (SalesReturnAnalysisDTL dtl in entSalesReturnAnalysisDTLs)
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
            int hdrid = entSalesReturnHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.SalesReturn);
            #region Deleting SalesReturn Mapping
            entSalesReturnMappingsOld = db.SalesReturnMappings
             .Where(x => x.FK_SalesReturnHDRID == hdrid).ToList();
            entPOSReturnMappingsOld = db.POSReturnMappings
             .Where(x => x.FK_SalesReturnHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (SalesReturnMapping mapp in entSalesReturnMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            foreach (POSReturnMapping posmapp in entPOSReturnMappingsOld)
            {
                db.DeleteObject(posmapp);
            }

            #endregion

            //List<ProductRates> _productRates = (from osdtl in db.SalesReturnDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_SalesReturnHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (SalesReturnDTL salesReturnDTL in entSalesReturnDTLs)
            {
				if(salesReturnDTL.FK_ProductID != null)
				{
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR, salesReturnDTL);
                    }
                    if (blnExpression)
                    {
                        DeleteExpressionValues(salesReturnDTL);
                    }
                    db.SalesReturnDTLs.DeleteObject(salesReturnDTL);
					aniHelper.DeleteInventory(ref db, transType, entSalesReturnHDR, salesReturnDTL);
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
            foreach (SalesReturnAdjustment salesAdj in entSalesReturnAdjustments)
            {
                db.SalesReturnAdjustments.DeleteObject(salesAdj);
            }
            foreach (SalesReturnAnalysisDTL salesAnalysis in entSalesReturnAnalysisDTLs)
            {
                db.SalesReturnAnalysisDTLs.DeleteObject(salesAnalysis);
            }
            #region Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && entDiscountVoucherTransaction.id != 0)
            {
                db.DiscountVoucherTransactions.DeleteObject(entDiscountVoucherTransaction);
            }
            #endregion
            aniHelper.DeleteVoucher(entSalesReturnHDR.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entSalesReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
            db.SalesReturnHDRs.DeleteObject(entSalesReturnHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entSalesReturnHDR.Cancelled = true;
            entSalesReturnHDR.RecordStatus = false;

            int hdrid = entSalesReturnHDR.id;
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.SalesReturn);
			foreach(SalesReturnDTL SalesReturnDTL in entSalesReturnDTLs)
			{
				if(SalesReturnDTL.FK_ProductID != null)
				{
					aniHelper.DeleteInventory(ref db, transType, entSalesReturnHDR, SalesReturnDTL);
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR, SalesReturnDTL);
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
            aniHelper.DeleteVoucher(entSalesReturnHDR.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entSalesReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
            //#region Deleting SalesReturn Mapping
            //entSalesReturnMappingsOld = db.SalesReturnMappings
            // .Where(x => x.FK_SalesReturnHDRID == hdrid).ToList();
            //entPOSReturnMappingsOld = db.POSReturnMappings
            // .Where(x => x.FK_SalesReturnHDRID == hdrid).ToList();
            //// Deleting Old Mappings
            //foreach (SalesReturnMapping mapp in entSalesReturnMappingsOld)
            //{
            //    db.DeleteObject(mapp);
            //}
            //foreach (POSReturnMapping posmapp in entPOSReturnMappingsOld)
            //{
            //    db.DeleteObject(posmapp);
            //}

            //#endregion
            #region Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && entDiscountVoucherTransaction.id != 0)
            {
                db.DiscountVoucherTransactions.DeleteObject(entDiscountVoucherTransaction);
            }
            #endregion
            db.ObjectStateManager.ChangeObjectState(entSalesReturnHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void SubmitInvoice()
        {
            using (Process process = new Process())
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.FileName = Application.StartupPath + "\\ZATCA\\ZatcaEaseOnboard.exe";
                startInfo.Arguments = txtVoucherNo.Text + " \"" + sqlHelper.getConnectionString().Replace(" ", ",") + "\"";
                process.StartInfo = startInfo;
                process.Start();
                process.WaitForExit();
            }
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
            SalesReturnDTL SalesReturnDTL = getCurrent();
            if (SalesReturnDTL != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)SalesReturnDTL.FK_ProductID;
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
                    if (entSalesReturnHDR.ShippingAddress1 == null || entSalesReturnHDR.ShippingAddress1.Trim() == "") { entSalesReturnHDR.ShippingAddress1 = partyDtl.ShippingAddress1; }
                    if (entSalesReturnHDR.ShippingAddress2 == null || entSalesReturnHDR.ShippingAddress2.Trim() == "") { entSalesReturnHDR.ShippingAddress2 = partyDtl.ShippingAddress2; }
                    if (entSalesReturnHDR.ShippingAddress3 == null || entSalesReturnHDR.ShippingAddress3.Trim() == "") { entSalesReturnHDR.ShippingAddress3 = partyDtl.ShippingAddress3; }
                    if (entSalesReturnHDR.ShippingContactPerson == null || entSalesReturnHDR.ShippingContactPerson.Trim() == "") { entSalesReturnHDR.ShippingContactPerson = partyDtl.ShippingContactPerson; }
                    if (entSalesReturnHDR.ShippingPhoneNumber == null || entSalesReturnHDR.ShippingPhoneNumber.Trim() == "") { entSalesReturnHDR.ShippingPhoneNumber = partyDtl.ShippingPhoneNumber; }
                    if (entSalesReturnHDR.ShippingRemarks == null || entSalesReturnHDR.ShippingRemarks.Trim() == "") { entSalesReturnHDR.ShippingRemarks = partyDtl.ShippingRemarks; }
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
            if (entSalesReturnDTLs.Count > 0)
            {
                if (atMessageBox.Show("Do You Want to Change Multirate of All items?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (SalesReturnDTL salesDtl in entSalesReturnDTLs)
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
				usrPartyDetails.Visible=usrPartyDetails.ShowDetails(cmbParty.SelectedValue.ToString2().ToInt32());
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
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindSalesReturnDTL.AllowNew) { return; }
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
        private SalesReturnDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    SalesReturnDTL SalesReturnDTL = (SalesReturnDTL)dgDetails.CurrentRow.DataBoundItem;
                    return SalesReturnDTL;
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
                bindSalesReturnDTL.DataSource = null;
                bindSalesReturnDTL.DataSource = entSalesReturnDTLs;
                dgDetails.DataSource = bindSalesReturnDTL;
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
                entSalesReturnDTLs = db.SalesReturnDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscount;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscount;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscount;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTax;
                col_ExciseAmount.Visible = GlobalFunctions.blnExiseDuty;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

                colDisc2.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;
                colDisc2Percentage.Visible = GlobalFunctions.blnAdditionalSpecialDiscount;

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
                col_OtherUnit.Visible = GlobalFunctions.blnOtherUnitColumnInTransactions;
                col_MultiQty.Visible = GlobalFunctions.blnMultiQtyColumnInTransactions;
                if (col_MultiQty.Visible) dgDetails.Columns[col_Qty.Index].ReadOnly = true;
                col_Expression.Visible = blnExpression;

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
                col_Tax1Amount.DefaultCellStyle.Format=NumberFormat;
                col_Tax2Amount.DefaultCellStyle.Format=NumberFormat;
                col_Tax3Amount.DefaultCellStyle.Format=NumberFormat;
                col_TaxableAmount.DefaultCellStyle.Format=NumberFormat;
                col_VATAmount.DefaultCellStyle.Format=NumberFormat;
                col_SpcialDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_his_qty.DefaultCellStyle.Format = NumberFormat;
                col_his_srate.DefaultCellStyle.Format = NumberFormat;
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
                col_AddnlAmount.DefaultCellStyle.Format = NumberFormat;
                col_InclAddnlAmount.DefaultCellStyle.Format = NumberFormat;
                col_MultiQty.DefaultCellStyle.Format = "N2";
            }
            catch (Exception)
            {

                throw;
            }

        }
        private void ShowNewBatch(string BatchName)
        {
            SalesReturnDTL SalesReturnDTL = getCurrent();
            if (SalesReturnDTL != null)
            {
                int iProductID = SalesReturnDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, SalesReturnDTL.FK_ProductID.toInt32(), BatchName);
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
            SalesReturnDTL SalesReturnDTL = getCurrent();
            if (SalesReturnDTL != null)
            {
                int iProductID = SalesReturnDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, SalesReturnDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
        private void FillProductDetailsFromID(int iProductID)
        {
			SalesReturnDTL salesDtl = getCurrent();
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
                SalesReturnDTL salesDtl = getCurrent();
                if (salesDtl == null) { return false; }
                int _SelectedProduct;
                DataGridViewRow drPrateBarcodeExist = GetProductRateBarcodeAlreadyExistRow(iBarcodeID, dgDetails.CurrentRow);
                if (drPrateBarcodeExist != null && GlobalFunctions.blnMergeItemWhileUsingBarcode)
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
                if (drProductExist != null && GlobalFunctions.blnUsingBarcodeSales && GlobalFunctions.blnMergeItemWhileUsingBarcode)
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
                if (dUnitBarcodeExist != null && GlobalFunctions.blnMergeItemWhileUsingBarcode)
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
                if (dBatchBarcodeExist != null && GlobalFunctions.blnMergeItemWhileUsingBarcode)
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
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.SalesReturn, out serialString, out iSerialProductID))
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
                this.Text = MessageKeys.MsgSalesReturn;
                entAdjustmentAccounts = db.AccountLedgers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn==true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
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
                
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();

                ShareButton.Visible = GlobalFunctions.blnEInvoicingPhase2;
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
            if (entSalesReturnHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Sales Return", entSalesReturnHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;
        }

        private bool PurchaseInvoiceView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entSalesReturnDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepo.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbSalesType.SelectedValue == null) { errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected); cmbSalesType.Focus(); return false; }
                if (cmbSalesReturnAccount.SelectedValue == null) { errProvider.SetError(cmbSalesReturnAccount, MessageKeys.MsgSalesAccountMustBeSelected); cmbSalesReturnAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                if (GlobalFunctions.blnEInvoicingPhase2)
                {

                    if (entSalesReturnDTLs[0].SalesHDRID == null && entSalesReturnDTLs[0].POSHDRID == null && entSalesReturnMappingAccountOnly.Count == 0)
                    {
                        atMessageBox.Show("Reference invoice is not selected");
                        return false;
                    }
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
                if (!NewRecord && !ANICommon.ValidateReferences(sqlHelper, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR.id, out isRefernceFound))
                    return false;
                if (!NewRecord && isRefernceFound && entSalesReturnHDR.FK_CashAccountID != cmbParty.SelectedValue.ToInt32())
                {
                    atMessageBox.Show("Reference exists, Party cannot be changed"); return false;
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    SalesReturnDTL SalesReturnDTL = (SalesReturnDTL)drow.DataBoundItem;
                    if (SalesReturnDTL != null && SalesReturnDTL.FK_ProductID != null)
                    {
                        if (SalesReturnDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (SalesReturnDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (SalesReturnDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((SalesReturnDTL.Qty.ToDecimal() + SalesReturnDTL.FreeQty.ToDecimal()) == 0)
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
                    entSalesReturnHDR.Sanctioned = true;
                    PostVoucher();
                    entSalesReturnHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    if (AgentCommissionValue != 0)
                    {
                        entSalesReturnHDR.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
                    }
                }
                else
                {
                    entSalesReturnHDR.Sanctioned = false;
                    if (entSalesReturnHDR.FK_VoucherHdrID != null && entSalesReturnHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesReturnHDR.FK_VoucherHdrID, ref db);
                        entSalesReturnHDR.FK_VoucherHdrID = null;
                    }
                    if (entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != null && entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
                        entSalesReturnHDR.FK_AgentCommissionVoucherHDRID = null;
                    }
                    if (entSalesReturnHDR.FK_PaymentVoucherHDRID != null && entSalesReturnHDR.FK_PaymentVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesReturnHDR.FK_PaymentVoucherHDRID, ref db);
                        entSalesReturnHDR.FK_PaymentVoucherHDRID = null;
                    }
                    
                }
                #endregion
                #region Saving Sales Return  Hdr Entity
                entSalesReturnHDR.ContextID = iContextID;
                entSalesReturnHDR.LocationID = GlobalFunctions.LoginLocationID;
                entSalesReturnHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entSalesReturnHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSalesReturnHDR.VoucherNo = txtVoucherNo.Text;
                entSalesReturnHDR.VoucherDate = dtVoucherDate.Value;
                entSalesReturnHDR.RecordStatus = false;

                entSalesReturnHDR.FK_DepoBranchID = cmbDepo.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.GrandTotal = lblGrandTotal.Value;
                entSalesReturnHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
				entSalesReturnHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.FK_SalesAccountID = cmbSalesReturnAccount.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.ExRate = txtExRate.Value2;
                entSalesReturnHDR.DueDays = txtDueDays.Value;
                entSalesReturnHDR.PartysName = txtPartyName.Text;
                entSalesReturnHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entSalesReturnHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entSalesReturnHDR.Roundoff = lblRoundoff.Value;
                entSalesReturnHDR.Adjustment = txtAdjustment.Value;
                if (cmbSalesMan.SelectedValue != null && cmbSalesMan.Text != "None")
                {
                    entSalesReturnHDR.FK_SalesmanID = cmbSalesMan.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entSalesReturnHDR.FK_SalesmanID = null;
                }
                if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
                {
                    entSalesReturnHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entSalesReturnHDR.FK_AgentID = null;
                }
                if (cmbDoctor.SelectedValue != null && cmbDoctor.Text != "None")
                {
                    entSalesReturnHDR.FK_DoctorID = cmbDoctor.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entSalesReturnHDR.FK_DoctorID = null;
                }
                entSalesReturnHDR.Remarks = txtRemarks.Text;
                entSalesReturnHDR.MobileNumber = txtMobile.Text;
                entSalesReturnHDR.CardNumber = txtCardNo.Text;
                entSalesReturnHDR.CashReceivedAmount = txtPaid.Value;
                entSalesReturnHDR.RoundNo = GlobalFunctions2.iRoundDecimals;
                if (NewRecord)
                {
                    db.SalesReturnHDRs.AddObject(entSalesReturnHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesReturnHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldSalesReturnDTLs.Select(x => new { id = x.id });
                var a2 = entSalesReturnDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalesReturnDTL delItem = entOldSalesReturnDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.SalesReturnDTLs.DeleteObject(delItem);
                    entSalesReturnDTLs.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entSalesReturnHDR, delItem);
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR, delItem);
                    }
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldSalesReturnAdjustments.Select(x => new { id = x.id });
                var ad2 = entSalesReturnAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    SalesReturnAdjustment addelItem = entOldSalesReturnAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.SalesReturnAdjustments.DeleteObject(addelItem);
                    entSalesReturnAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldSalesReturnAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entSalesReturnAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    SalesReturnAnalysisDTL andelItem = entOldSalesReturnAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.SalesReturnAnalysisDTLs.DeleteObject(andelItem);
                    entSalesReturnAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating SalesReturnDTLs
                int iRowNo = 0;
                foreach (SalesReturnDTL SalesReturnDTL in bindSalesReturnDTL.List)
				{
					if(SalesReturnDTL.FK_ProductID != null)
					{
                        iRowNo--;
                        SalesReturnDTL.FK_SalesReturnHDRID = entSalesReturnHDR.id;
						SalesReturnDTL.ContextID = iContextID;
						SalesReturnDTL.LocationID = GlobalFunctions.LoginLocationID;
						SalesReturnDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (SalesReturnDTL.FK_RateID == 0)
                        {
                            SalesReturnDTL.FK_RateID = null;
                        }
                        if (SalesReturnDTL.FK_BatchID == 0)
                        {
                            SalesReturnDTL.FK_BatchID = null;
                        }
						if(db.SalesReturnDTLs.Where(x => x.id == SalesReturnDTL.id).ToList().Count == 0)
						{
                            //ProductRates prate = AddToProductRates(SalesReturnDTL);
                            //SalesReturnDTL.FK_ProductRateID = prate.id;
                            SalesReturnDTL.id = iRowNo;
                            db.SalesReturnDTLs.AddObject(SalesReturnDTL);
							aniHelper.SaveInventory(ref db, transType, entSalesReturnHDR, SalesReturnDTL);
						}
						else
						{
							//UpdateProductRates(SalesReturnDTL);
							db.ObjectStateManager.ChangeObjectState(SalesReturnDTL, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entSalesReturnHDR, SalesReturnDTL);
						}
                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (SalesReturnDTL.ExpressionValues != null)
                            {
                                foreach (var item in SalesReturnDTL.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_SalesReturnDTLID = SalesReturnDTL.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(SalesReturnDTL);
                            foreach (var item in newValues)
                            {
                                db.ExpressionValueDTLs.AddObject(item);
                            }
                        }
                        if (GlobalFunctions.blnAutoBundleCreation)
                        {
                            SalesReturnDTL oldSalesReturnDTL = entOldSalesReturnDTLs.Where(x => x.id == SalesReturnDTL.id).SingleOrDefault();
                            bundlingClass.SaveBundle(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR, SalesReturnDTL, oldSalesReturnDTL, iRowNo);
                        }
                    }
				}
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entSalesReturnDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entSalesReturnHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.SalesReturn);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (SalesReturnAdjustment adjustmentDtl in entSalesReturnAdjustments)
                {
                        adjustmentDtl.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalesReturnAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.SalesReturnAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (SalesReturnAnalysisDTL anlysisdtl in entSalesReturnAnalysisDTLs)
                {
                    anlysisdtl.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesReturnAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.SalesReturnAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
                {
                    entDiscountVoucherTransaction.ContextID = iContextID;
                    entDiscountVoucherTransaction.LocationID = GlobalFunctions.LoginLocationID;
                    entDiscountVoucherTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                    entDiscountVoucherTransaction.FK_TransactionTypeID = (int)ENMVMTTransactionType.SalesReturn;
                    entDiscountVoucherTransaction.VoucherNo = entSalesReturnHDR.VoucherNo;
                    entDiscountVoucherTransaction.FK_DiscountVoucherID = ctrlDiscountVoucher.DiscountVoucherID;
                    entDiscountVoucherTransaction.Value = ctrlDiscountVoucher.Discount;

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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR.id);
                }
                #endregion

                bool isB2B = false;
                EInvoiceHDR invHdr = null;
                if (GlobalFunctions.blnEInvoicingPhase2 && NewRecord)
                {
                    isB2B = cmbSalesType.Text.Contains("B2B");
                    string sInvType = "381";
                    string sInvSubType = cmbSalesType.Text.Contains("Export") ?
                        "0100100" :
                        isB2B ? "0100000" : "0211010";
                    
                    Party party = db.Parties.FirstOrDefault(x => x.FK_Account == entSalesReturnHDR.FK_CashAccountID);
                    PartyDTL partyDtl = null;
                    if(party != null)
                        partyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == party.id);

                    int? iSalesHdr = entSalesReturnDTLs[0].SalesHDRID;
                    SalesHDR refSalesHdr = db.SalesHDRs.FirstOrDefault(x => x.id == iSalesHdr);

                    int? iPOSHdr = entSalesReturnDTLs[0].POSHDRID;
                    POSHDR refPOSHdr = db.POSHDRs.FirstOrDefault(x => x.id == iPOSHdr);

                    int? iOpenID = entSalesReturnMappingAccountOnly.Count > 0 ?
                        entSalesReturnMappingAccountOnly[0].FK_BillWiseOpeningID : null;
                    BillWiseOpening refBillWiseOB = db.BillWiseOpenings.FirstOrDefault(x => x.id == iOpenID);

                    if (refSalesHdr == null && refPOSHdr == null && refBillWiseOB == null)
                    {
                        throw new Exception("Return not allowed without Invoice Reference.");
                    }
                    
                    bool NewHdr = true;
                    invHdr = new EInvoiceHDR();
                    if (!NewRecord)
                    {
                        NewHdr = false;
                        invHdr = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == entSalesReturnHDR.VoucherNo);
                        if (invHdr == null)
                        {
                            NewHdr = true;
                            invHdr = new EInvoiceHDR();
                        }
                    }
                    invHdr.VoucherNo = entSalesReturnHDR.VoucherNo;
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
                    invHdr.RefVoucherNo = refSalesHdr != null
                        ? refSalesHdr.VoucherNo 
                        : (refPOSHdr != null 
                            ? refPOSHdr.VoucherNo 
                            : refBillWiseOB.VoucherNo
                         );

                    if (NewHdr)
                        db.EInvoiceHDRs.AddObject(invHdr);

                    if (!NewRecord)
                    {
                        List<EInvoiceDTL> oldDtls = db.EInvoiceDTLs.Where(x => x.VoucherNo == entSalesReturnHDR.VoucherNo).ToList();
                        foreach (var item in oldDtls)
                        {
                            db.EInvoiceDTLs.DeleteObject(item);
                        }
                    }
                    foreach (SalesReturnDTL salesDTL in bindSalesReturnDTL.List)
                    {
                        if (salesDTL.FK_ProductID != null)
                        {
                            EInvoiceDTL invDtl = new EInvoiceDTL
                            {
                                VoucherNo = entSalesReturnHDR.VoucherNo,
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
                    
                    if (sResubmitVoucherNo != "")
                    {
                        EInvoiceHDR invoiceHDR = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == sResubmitVoucherNo);
                        invoiceHDR.ACstate = "RESUBMITTED";
                    }
                }
                db.SaveChanges();
                

                #region Adding or Updating SalesReturn Mapping
                db = atContext.CreateContext();
                entSalesReturnMappingsOld = db.SalesReturnMappings
                 .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                // Deleting Old Mappings
                foreach (SalesReturnMapping mapp in entSalesReturnMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                if (entSalesReturnMappingAccountOnly.Any())
                {
                    foreach (SalesReturnMapping salesReturnMapp in entSalesReturnMappingAccountOnly)
                    {
                        if (salesReturnMapp.FK_SalesInvoiceHDRID != null || salesReturnMapp.FK_BillWiseOpeningID != null)
                        {
                            SalesReturnMapping NewMapp = new SalesReturnMapping();
                            NewMapp.FK_SalesInvoiceHDRID = salesReturnMapp.FK_SalesInvoiceHDRID;
                            NewMapp.FK_BillWiseOpeningID = salesReturnMapp.FK_BillWiseOpeningID;
                            NewMapp.FK_SalesReturnDTLID = null;
                            NewMapp.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                            NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                            NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                            db.SalesReturnMappings.AddObject(NewMapp);
                        }
                    }
                }
                else
                {
                    foreach (SalesReturnDTL salesReturnDTL in bindSalesReturnDTL.List)
                    {
                        if (salesReturnDTL.FK_ProductID != null && salesReturnDTL.SalesHDRID != null)
                        {
                            SalesReturnMapping NewMapp = new SalesReturnMapping();
                            NewMapp.FK_SalesInvoiceHDRID = salesReturnDTL.SalesHDRID;
                            NewMapp.FK_SalesInvoiceDTLID = salesReturnDTL.SalesDTLID;
                            NewMapp.FK_SalesReturnDTLID = salesReturnDTL.id;
                            NewMapp.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                            NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                            NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                            db.SalesReturnMappings.AddObject(NewMapp);
                        }
                    }
                }
                entPOSReturnMappingsOld = db.POSReturnMappings
                .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                // Deleting Old Mappings
                foreach (POSReturnMapping posmapp in entPOSReturnMappingsOld)
                {
                    db.DeleteObject(posmapp);
                }
                // Insert New Mappings
                foreach (SalesReturnDTL salesReturnDTL in bindSalesReturnDTL.List)
                {
                    if (salesReturnDTL.FK_ProductID != null && salesReturnDTL.POSHDRID != null)
                    {
                        POSReturnMapping NewPOSMapp = new POSReturnMapping();
                        NewPOSMapp.FK_POSHDRID = salesReturnDTL.POSHDRID;
                        NewPOSMapp.FK_POSDTLID = salesReturnDTL.POSDTLID;
                        NewPOSMapp.FK_SalesReturnDTLID = salesReturnDTL.id;
                        NewPOSMapp.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                        NewPOSMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewPOSMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.POSReturnMappings.AddObject(NewPOSMapp);
                    }
                }
                db.SaveChanges();
                #endregion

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
                    aniHelper.RevertPreviousQty(ref db, iContextID, entSalesReturnHDR.id, ENMVMTTransactionType.SalesReturn);
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entSalesReturnHDR.id, deletedItem.id, ENMVMTTransactionType.SalesReturn);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR.id);
                int i = 1;
                foreach (SalesReturnDTL salesReturnDtl in bindSalesReturnDTL.List)
                {
                    if (salesReturnDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)salesReturnDtl;
                        aniHelper.CreateNewBarcode(i, ref db, entSalesReturnHDR, inventoryDtl, ENMVMTTransactionType.SalesReturn);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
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
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("SRETURN"); }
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
					if(updEx.InnerException.Message.Contains("UC_SalesReturnNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbSalesType.SelectedValue.ToInt32();
                            SalesReturnHDR _sales = db.SalesReturnHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType =(int)ENMVMTTransactionType.SalesReturn;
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
		private void SalesReturnView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
			ApplyLoginUserSettings();
		}

		private bool SalesReturnView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entSalesReturnHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.SalesReturn, dtVoucherDate.Value, entSalesReturnHDR.id))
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
            blnBlockGrid = false;
            blnBlockExceptRate = false;
            ctrlDiscountVoucher.Enabled = true;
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entSalesReturnHDR.id, ENMVMTTransactionType.SalesReturn);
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
                || dgDetails.CurrentCell.OwningColumn.Name == colDisc2.Name
                || dgDetails.CurrentCell.OwningColumn.Name == colDisc2Percentage.Name
                || dgDetails.CurrentCell.OwningColumn.Name == col_AddnlAmount.Name || dgDetails.CurrentCell.OwningColumn.Name == col_InclAddnlAmount.Name
                || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name
                )
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
                if (!e.Handled && dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
                {
                    SalesReturnDTL purDTL = getCurrent();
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
                int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.SalesReturn, ENMVMTTransactionType.Sales, null, iDepoID, iIsRawMaterial: 0);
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
                                (_invDtl as SalesReturnDTL).FK_DepoBranchID = frm.SelectedDepotID;
                            }
                            else
                            {
                                (_invDtl as SalesReturnDTL).FK_DepoBranchID = null;
                            }
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Product.Name];
                            if (blnExpression && _invDtl.FK_UnitID != null)
                            {
                                SalesReturnDTL dTL = _invDtl as SalesReturnDTL;
                                if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                                dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                                ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                            }
                            SelectProductDetails();
                            ANICommon.ShowSerialNumbers(getCurrent(), entSalesReturnHDR.id, ENMVMTTransactionType.SalesReturn);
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
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {
                
                SalesReturnDTL pdtl = getCurrent();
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
                SalesReturnDTL pdtl = getCurrent();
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
            {
                SalesReturnDTL dtl = getCurrent();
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
                dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == col_Unit.Name
                ))
            {
                SalesReturnDTL salesDTL = getCurrent();
                if (salesDTL != null)
                {
                    salesDTL.OtherUnit = aniHelper.GetQtyinOtherUnit(salesDTL.FK_ProductID, salesDTL.Qty, salesDTL.FreeQty, salesDTL.FK_UnitID);
                }
            }
            CalcRowAmount();
            CalcNetTotal();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name==col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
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
                SalesReturnDTL dTL = getCurrent();
                if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                CalcRowAmount();
                CalcNetTotal();
            }
            else if (e.Shift && e.KeyCode == Keys.Enter)
            {
                if (dgDetails.CurrentRow != null)
                {
                    entSalesReturnDTLs.Insert(dgDetails.CurrentRow.Index, new SalesReturnDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //SalesReturnDTL pdtl = (SalesReturnDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
            frmSalesReturnAdditional frm = new frmSalesReturnAdditional(entSalesReturnHDR,entStateCodes);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            SalesReturnAdjustmentView frm = new SalesReturnAdjustmentView(entSalesReturnAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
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
            foreach (SalesReturnDTL dtl in entSalesReturnDTLs)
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
                frmSalesReturnAnalysis frm = new frmSalesReturnAnalysis(entSalesReturnAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
            IsKeyDownHandled = false;
            if (e.Control && e.Alt)
            {
                if (e.KeyCode == Keys.D)
                {
                    ShowDiscountVoucher();
                    e.Handled = true;
                    IsKeyDownHandled = true;
                }
            }
            else if (e.Control)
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
                        printInvoice.SetPrintFormat("Sales Return", cmbSalesType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.F5:
                        GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory,!GlobalFunctions.blnSalesHistory);
                        GlobalFunctions.blnSalesHistory = !GlobalFunctions.blnSalesHistory;
                        atNotify.Visible = true;
                        atNotify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        atNotify.BalloonTipText = "Sales Return History " + (GlobalFunctions.blnSalesHistory ? "Enabled" : "Disabled");
                        atNotify.Icon = SystemIcons.Application;
                        atNotify.ShowBalloonTip(500);
                        
                        break;
                    case Keys.A:
                        btnNewAgent_Click(sender, e);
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
                                foreach (IInventoryDTL invDtl in entSalesReturnDTLs)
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
                        ANICommon.ShowSerialNumbers(getCurrent(),entSalesReturnHDR.id, ENMVMTTransactionType.SalesReturn);
                        CalcRowAmount();
                        CalcNetTotal();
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
                case Keys.F4:
                    if (btnF4.Enabled && btnF4.Visible) { btnF4_Click(sender, e); }
                    break;
                case Keys.F5:
                    if (btnAnalysis.Enabled && btnAnalysis.Visible && dgDetails.CurrentCell.OwningColumn.Name != col_Batch.Name) 
                    { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F6:
                    if (btnAdjustment.Enabled && btnAdjustment.Visible) { btnAdjustment_Click(sender, e); }
                    break;
                case Keys.F7:
                    if (btnNewSalesMan.Visible)
                        btnNewSalesMan_Click(sender, e);
                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
            }
        }
        private void txtAddDiscAmount_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateAdditionalDiscountPercentage();
            SplitAdditionalDiscount(false);
        }
        private void txtAddDiscPerc_KeyUp(object sender, KeyEventArgs e)
        {
            SplitAdditionalDiscount(true);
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
        private void btnF4_Click(object sender, EventArgs e)
        {
            ShowBalanceCalculator();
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
            if (NewRecord && GlobalFunctions.blnGST)
            {
                int _AccountID = cmbParty.SelectedValue.ToInt32();

                int? _StateCode = aniHelper.getStateCodeOfAccount(cmbParty.SelectedValue.ToInt32());
                if (_StateCode != null)
                {
                    entSalesReturnHDR.FK_StateCode = _StateCode.Value;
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
					if(accountLedger != null)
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
        private void btnAgainstSI_Click(object sender, EventArgs e)
        {
            if(btnAgainstPOS.Tag.ToString()=="1")
            {
                MessageBox.Show("Already returned against POS");
                return;
            }
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }

            SalesReturnMappingView frm = new SalesReturnMappingView(entSalesReturnHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldSalesMappHDR, dtOldSalesMappDTL, entSalesReturnMappingAccountOnly);
            
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entSalesReturnMappingAccountOnly = new List<SalesReturnMapping>();
                if (frm.IsIndirect || frm.IsOpening)
                {                    
                    List<DataRow> salesList = frm.dtMappHDR.Select("Selected=1").ToList();
                    foreach (var item in salesList)
                    {
                        if (frm.IsIndirect)
                            entSalesReturnMappingAccountOnly.Add(new SalesReturnMapping
                            {
                                FK_SalesInvoiceHDRID = item["id"].ToInt32()
                            });
                        else
                        {
                            entSalesReturnMappingAccountOnly.Add(new SalesReturnMapping
                            {
                                FK_BillWiseOpeningID = item["id"].ToInt32()
                            });
                        }
                    }
                }
                else
                {
                    FillFromSI(frm.dtMappDTL, frm.dtMappHDR);
                    dtOldSalesMappHDR = frm.dtMappHDR;
                    dtOldSalesMappDTL = frm.dtMappDTL;
                }
                SetRemarks();
            }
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
                if (entSalesReturnHDR.FK_VoucherHdrID != null && entSalesReturnHDR.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalesReturnHDR.FK_VoucherHdrID).SingleOrDefault();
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
            int iSalesReturnAccountID = cmbSalesReturnAccount.SelectedValue.ToString2().ToInt32();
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
            
            AccountLedger entSalesReturnAccount = db.AccountLedgers.Where(x => x.id == iSalesReturnAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAdnlRoundoff.Value;
            decimal dcmGrandTotal=lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(),lblGrandTotal.Value, txtVoucherNo.Text, "SR");
            // Credit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesReturnAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) * (-1), dcmGrandTotal * (-1), "", entSalesReturnHDR.Remarks);
            //Debit Gross Amount to Sales Return Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesReturnAccountID, cmbParty.Text, dcExRate, (lblGross.Value * dcExRate), lblGross.Value, "", entSalesReturnHDR.Remarks);
            //Tax1 Posting
            if (lblTotalTax.lblTax1 !=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax1 * dcExRate), lblTotalTax.lblTax1, "", entSalesReturnHDR.Remarks);
            // Tax2 Posting
            if (lblTotalTax.lblTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax2 * dcExRate), lblTotalTax.lblTax2, "", entSalesReturnHDR.Remarks);
            // Tax3 Posting
            if (lblTotalTax.lblTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax3 * dcExRate), lblTotalTax.lblTax3, "", entSalesReturnHDR.Remarks);
            //Excise Duty
            if (lblTotalTax.lblExciseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblExciseDuty * dcExRate), lblTotalTax.lblExciseDuty, "", entSalesReturnHDR.Remarks);
            // Credit Total Discount 
            if (lblTotDiscount.Value != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, cmbParty.Text, dcExRate, (lblTotDiscount.Value * dcExRate) * (-1), lblTotDiscount.Value * (-1), "", entSalesReturnHDR.Remarks);
            // Round off Posting
            if(dcTotalRoundoff!=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, cmbParty.Text, dcExRate, (dcTotalRoundoff * dcExRate) * (-1), dcTotalRoundoff * (-1), "", entSalesReturnHDR.Remarks);
            //Debit Vat
            if (lblTotalTax.lblVAT != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblVAT * dcExRate), lblTotalTax.lblVAT, "", entSalesReturnHDR.Remarks);
            //Debit CGST
            if (lblTotalTax.lblCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblCGST * dcExRate), lblTotalTax.lblCGST, "", entSalesReturnHDR.Remarks);
            //Debit SGST
            if (lblTotalTax.lblSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblSGST * dcExRate), lblTotalTax.lblSGST, "", entSalesReturnHDR.Remarks);
            //Debit IGST
            if (lblTotalTax.lblIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblIGST * dcExRate), lblTotalTax.lblIGST, "", entSalesReturnHDR.Remarks);
            //AddnlTax
            if (lblTotalTax.lblAddnlTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblAddnlTax * dcExRate), lblTotalTax.lblAddnlTax, "", entSalesReturnHDR.Remarks);

            //Discount Voucher
            if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
            {
                int iDiscountVoucherAccountID = db.DiscountVouchers
                                        .Where(x => x.id == ctrlDiscountVoucher.DiscountVoucherID)
                                        .SingleOrDefault().FK_DiscountAccountID.ToInt32();
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountVoucherAccountID, cmbParty.Text, dcExRate, ctrlDiscountVoucher.Discount.ToDecimal() * dcExRate * (-1), ctrlDiscountVoucher.Discount.ToDecimal() * (-1), "", entSalesReturnHDR.Remarks);
            }

            // Sales Adjustment
            foreach (SalesReturnAdjustment adjustment in entSalesReturnAdjustments)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(), "", entSalesReturnHDR.Remarks);
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) * (-1), adjustment.Value.ToDecimal() * (-1), "", entSalesReturnHDR.Remarks);
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entSalesReturnAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);

            #region Agent Commission
            if (entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != null && entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                aniHelper.DeleteVoucher(entSalesReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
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
                   , iCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SR-AG-COM");

                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, AgentLedgerID, "Agent Commission", dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", entSalesReturnHDR.Remarks);
                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, CommissionExpenceAccID, cmbAgent.Text, dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", entSalesReturnHDR.Remarks);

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
            if (entSalesReturnHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            btnResubmit.Enabled = true;
            btnAdditional.Enabled = true;
            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;
            blnBlockGrid = true;
        }

        private void btnAgainstPOS_Click(object sender, EventArgs e)
        {
            if (btnAgainstSI.Tag.ToString() == "1")
            {
                MessageBox.Show("Already returned against Sales");
                return;
            }
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }

            POSReturnMappingView frm = new POSReturnMappingView(entSalesReturnHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldPOSMappHDR, dtOldPOSMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromPOS(frm.dtMappDTL, frm.dtMappHDR);
                dtOldPOSMappHDR = frm.dtMappHDR;
                dtOldPOSMappDTL = frm.dtMappDTL;
                SetRemarks();
            }
        }

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entSalesReturnHDR != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entSalesReturnHDR.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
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

                if (col_Depot.Visible && entSalesReturnDTLs.Count(x => x.FK_DepoBranchID != null) > 0)
                {
                    if (atMessageBox.Show("Update Depot in Grid", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        foreach (SalesReturnDTL item in entSalesReturnDTLs)
                        {
                            item.FK_DepoBranchID = cmbDepo.SelectedValue == null ? null : (int?)cmbDepo.SelectedValue;
                        }
                    }
                }
            }
        }

        private void atButton1_Click(object sender, EventArgs e)
        {
            //int iCount = 0;
            //List<int> vno = db.SalesReturnHDRs.Select(x => x.id).ToList();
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
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
                txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;

                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;

                entSalesReturnHDR.Mode = hdr.Mode;
                entSalesReturnHDR.Note1 = hdr.Note1;
                entSalesReturnHDR.Note2 = hdr.Note2;
                entSalesReturnHDR.Note3 = hdr.Note3;
                entSalesReturnHDR.Note4 = hdr.Note4;
                entSalesReturnHDR.Note5 = hdr.Note5;
                entSalesReturnHDR.Transport = hdr.Transport;
                entSalesReturnHDR.Cases = hdr.Cases;
                entSalesReturnHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entSalesReturnHDR.RRMRNO = hdr.RRMRNO;

                entSalesReturnHDR.Remarks = "Auto Return " + hdr.VoucherNo;
                entSalesReturnHDR.DeliveryDate = hdr.DeliveryDate;
                entSalesReturnHDR.FK_StateCode = hdr.FK_StateCode;
                entSalesReturnHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entSalesReturnHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entSalesReturnHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entSalesReturnHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entSalesReturnHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entSalesReturnHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entSalesReturnHDR.ShippingRemarks = hdr.ShippingRemarks;




                DataTable dtDTL = sqlHelper.FillData("select * from TB_ANI_SalesDTL where SlNo = 1 and FK_SalesHDRID = " + hdr.id);
                List<DataRow> salesList = dtDTL.Select("1=1").ToList();
                int iDtlCount = salesList.Count;
                if (iDtlCount == 0) { return; }

                #region Copying DTL Data
                entSalesReturnDTLs.Clear();
                foreach (DataRow drow in salesList)
                {

                    iPdtlID = drow["id"].ToString().ToInt32();
                    SalesDTL salesdtl = db.SalesDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                    iProductID = salesdtl.FK_ProductID.toInt32();
                    Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                    SalesReturnDTL sreturnDtl = new SalesReturnDTL();
                    sreturnDtl.FK_ProductID = salesdtl.FK_ProductID;
                    sreturnDtl.SalesHDRID = salesdtl.FK_SalesHDRID;
                    sreturnDtl.SalesDTLID = salesdtl.id;
                    sreturnDtl.ProductCode = p.Code;
                    sreturnDtl.ProductName = p.Name;
                    sreturnDtl.ItemNote = salesdtl.ItemNote;
                    sreturnDtl.FK_BatchID = salesdtl.FK_BatchID;
                    sreturnDtl.FK_UnitID = salesdtl.FK_UnitID;
                    sreturnDtl.FK_RateID = salesdtl.FK_RateID;
                    sreturnDtl.UserType1 = salesdtl.UserType1;
                    sreturnDtl.UserType2 = salesdtl.UserType2;
                    sreturnDtl.UserType3 = salesdtl.UserType3;
                    sreturnDtl.UserType4 = salesdtl.UserType4;
                    sreturnDtl.Rate = salesdtl.Rate;
                    sreturnDtl.Qty = salesdtl.Qty;
                    sreturnDtl.Amount = sreturnDtl.Amount;
                    sreturnDtl.SlabDiscountPerc = salesdtl.SlabDiscountPerc;
                    sreturnDtl.SlabDiscount = salesdtl.SlabDiscount;
                    sreturnDtl.AddnlDiscount = salesdtl.AddnlDiscount;
                    sreturnDtl.TaxableAmount = salesdtl.TaxableAmount;
                    sreturnDtl.CGSTPerc = salesdtl.CGSTPerc;
                    sreturnDtl.CGSTAmount = salesdtl.CGSTAmount;
                    sreturnDtl.SGSTPerc = salesdtl.SGSTPerc;
                    sreturnDtl.SGSTAmount = salesdtl.SGSTAmount;
                    sreturnDtl.IGSTPerc = salesdtl.IGSTPerc;
                    sreturnDtl.IGSTAmount = salesdtl.IGSTAmount;
                    sreturnDtl.VATPerc = salesdtl.VATPerc;
                    sreturnDtl.VATAmount = sreturnDtl.Amount * salesdtl.VATPerc / 100;
                    sreturnDtl.ExcisePerc = salesdtl.ExcisePerc;
                    sreturnDtl.ExciseAmount = salesdtl.ExciseAmount;
                    sreturnDtl.Tax1Perc = salesdtl.Tax1Perc;
                    sreturnDtl.Tax1Amount = salesdtl.Tax1Amount;
                    sreturnDtl.Tax2Perc = salesdtl.Tax2Perc;
                    sreturnDtl.Tax2Amount = salesdtl.Tax2Amount;
                    sreturnDtl.Tax3Perc = salesdtl.Tax3Perc;
                    sreturnDtl.Tax3Amount = salesdtl.Tax3Amount;
                    sreturnDtl.AddnlTaxPerc = salesdtl.AddnlTaxPerc;
                    sreturnDtl.AddnlTaxAmount = salesdtl.AddnlTaxAmount;
                    sreturnDtl.InclusiveRate = salesdtl.InclusiveRate;
                    sreturnDtl.NetAmount = salesdtl.NetAmount;
                    sreturnDtl.Discount2 = salesdtl.Discount2;
                    sreturnDtl.Discount2Perc = salesdtl.Discount2Perc;
                    //    sreturnDtl.FK_ProductRateID = salesdtl.FK_ProductRateID;
                    sreturnDtl.DiscountPerc = salesdtl.DiscountPerc;
                    sreturnDtl.SpcialDiscount = salesdtl.SpcialDiscount;
                    sreturnDtl.AddnlDiscPerc = salesdtl.AddnlDiscPerc;
                    sreturnDtl.FreeQty = 0;
                    sreturnDtl.FK_TAX1SlabID = salesdtl.FK_TAX1SlabID;
                    sreturnDtl.FK_TAX2SlabID = salesdtl.FK_TAX2SlabID;
                    sreturnDtl.FK_TAX3SlabID = salesdtl.FK_TAX3SlabID;
                    sreturnDtl.FK_AddnlTaxSlabID = salesdtl.FK_AddnlTaxSlabID;
                    sreturnDtl.FK_VATSlabID = salesdtl.FK_VATSlabID;
                    sreturnDtl.FK_DiscountSlabID = salesdtl.FK_DiscountSlabID;
                    sreturnDtl.FK_ExciseSlabID = salesdtl.FK_ExciseSlabID;
                    sreturnDtl.FK_GSTSlabID = salesdtl.FK_GSTSlabID;
                    sreturnDtl.AddnlAmount = salesdtl.AddnlAmount;
                    sreturnDtl.InclAddnlAmount = salesdtl.InclAddnlAmount;

                    entSalesReturnDTLs.Add(sreturnDtl);
                }
                BindGrid();
                #endregion
                ReloadGridCombos();

                LoadFullSerialNo();
                SplitAdditionalDiscount(false);


                #region Save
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
                    entSalesReturnHDR.Sanctioned = true;
                    PostVoucher();
                    entSalesReturnHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    if (AgentCommissionValue != 0)
                    {
                        entSalesReturnHDR.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
                    }
                }
                else
                {
                    entSalesReturnHDR.Sanctioned = false;
                    if (entSalesReturnHDR.FK_VoucherHdrID != null && entSalesReturnHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesReturnHDR.FK_VoucherHdrID, ref db);
                        entSalesReturnHDR.FK_VoucherHdrID = null;
                    }
                    if (entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != null && entSalesReturnHDR.FK_AgentCommissionVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);
                        entSalesReturnHDR.FK_AgentCommissionVoucherHDRID = null;
                    }
                    if (entSalesReturnHDR.FK_PaymentVoucherHDRID != null && entSalesReturnHDR.FK_PaymentVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesReturnHDR.FK_PaymentVoucherHDRID, ref db);
                        entSalesReturnHDR.FK_PaymentVoucherHDRID = null;
                    }

                }
                #endregion
                #region Saving Sales Return  Hdr Entity
                entSalesReturnHDR.ContextID = iContextID;
                entSalesReturnHDR.LocationID = GlobalFunctions.LoginLocationID;
                entSalesReturnHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entSalesReturnHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSalesReturnHDR.VoucherNo = txtVoucherNo.Text;
                entSalesReturnHDR.VoucherDate = dtVoucherDate.Value;
                entSalesReturnHDR.RecordStatus = false;

                entSalesReturnHDR.FK_DepoBranchID = cmbDepo.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.GrandTotal = lblGrandTotal.Value;
                entSalesReturnHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                entSalesReturnHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.FK_SalesAccountID = cmbSalesReturnAccount.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entSalesReturnHDR.ExRate = txtExRate.Value2;
                entSalesReturnHDR.DueDays = txtDueDays.Value;
                entSalesReturnHDR.PartysName = txtPartyName.Text;
                entSalesReturnHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entSalesReturnHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entSalesReturnHDR.Roundoff = lblRoundoff.Value;
                entSalesReturnHDR.Adjustment = txtAdjustment.Value;
                if (cmbSalesMan.SelectedValue != null && cmbSalesMan.Text != "None")
                {
                    entSalesReturnHDR.FK_SalesmanID = cmbSalesMan.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entSalesReturnHDR.FK_SalesmanID = null;
                }
                if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
                {
                    entSalesReturnHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entSalesReturnHDR.FK_AgentID = null;
                }
                if (cmbDoctor.SelectedValue != null && cmbDoctor.Text != "None")
                {
                    entSalesReturnHDR.FK_DoctorID = cmbDoctor.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entSalesReturnHDR.FK_DoctorID = null;
                }
                entSalesReturnHDR.MobileNumber = txtMobile.Text;
                entSalesReturnHDR.CardNumber = txtCardNo.Text;
                entSalesReturnHDR.CashReceivedAmount = txtPaid.Value;

                if (NewRecord)
                {
                    db.SalesReturnHDRs.AddObject(entSalesReturnHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesReturnHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldSalesReturnDTLs.Select(x => new { id = x.id });
                var a2 = entSalesReturnDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalesReturnDTL delItem = entOldSalesReturnDTLs.Where(x => x.id == deletedItem.id).First();
                    db.SalesReturnDTLs.DeleteObject(delItem);
                    entSalesReturnDTLs.Remove(delItem);
                    aniHelper.DeleteInventory(ref db, transType, entSalesReturnHDR, delItem);
                    if (GlobalFunctions.blnAutoBundleCreation)
                    {
                        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR, delItem);
                    }
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldSalesReturnAdjustments.Select(x => new { id = x.id });
                var ad2 = entSalesReturnAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    SalesReturnAdjustment addelItem = entOldSalesReturnAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.SalesReturnAdjustments.DeleteObject(addelItem);
                    entSalesReturnAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldSalesReturnAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entSalesReturnAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    SalesReturnAnalysisDTL andelItem = entOldSalesReturnAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.SalesReturnAnalysisDTLs.DeleteObject(andelItem);
                    entSalesReturnAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating SalesReturnDTLs
                int iRowNo = -1;
                foreach (SalesReturnDTL SalesReturnDTL in bindSalesReturnDTL.List)
                {
                    if (SalesReturnDTL.FK_ProductID != null)
                    {
                        SalesReturnDTL.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                        SalesReturnDTL.ContextID = iContextID;
                        SalesReturnDTL.LocationID = GlobalFunctions.LoginLocationID;
                        SalesReturnDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (SalesReturnDTL.FK_RateID == 0)
                        {
                            SalesReturnDTL.FK_RateID = null;
                        }
                        if (SalesReturnDTL.FK_BatchID == 0)
                        {
                            SalesReturnDTL.FK_BatchID = null;
                        }
                        if (db.SalesReturnDTLs.Where(x => x.id == SalesReturnDTL.id).ToList().Count == 0)
                        {
                            //ProductRates prate = AddToProductRates(SalesReturnDTL);
                            //SalesReturnDTL.FK_ProductRateID = prate.id;
                            SalesReturnDTL.id = iRowNo;
                            db.SalesReturnDTLs.AddObject(SalesReturnDTL);
                            aniHelper.SaveInventory(ref db, transType, entSalesReturnHDR, SalesReturnDTL);
                        }
                        else
                        {
                            //UpdateProductRates(SalesReturnDTL);
                            db.ObjectStateManager.ChangeObjectState(SalesReturnDTL, System.Data.EntityState.Modified);
                            aniHelper.UpdateInventory(ref db, transType, entSalesReturnHDR, SalesReturnDTL);
                        }

                        if (GlobalFunctions.blnAutoBundleCreation)
                        {
                            SalesReturnDTL oldSalesReturnDTL = entOldSalesReturnDTLs.Where(x => x.id == SalesReturnDTL.id).SingleOrDefault();
                            bundlingClass.SaveBundle(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR, SalesReturnDTL, oldSalesReturnDTL, iRowNo--);
                        }
                    }
                }
                #endregion
                #region Serial Number Validation
                if (GlobalFunctions.blnSerialNumberTracking)
                {
                    List<GridData> _griddata = entSalesReturnDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entSalesReturnHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.SalesReturn);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (SalesReturnAdjustment adjustmentDtl in entSalesReturnAdjustments)
                {
                    adjustmentDtl.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                    adjustmentDtl.ContextID = iContextID;
                    adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                    adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesReturnAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                    {
                        db.SalesReturnAdjustments.AddObject(adjustmentDtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (SalesReturnAnalysisDTL anlysisdtl in entSalesReturnAnalysisDTLs)
                {
                    anlysisdtl.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.SalesReturnAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.SalesReturnAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Discount Voucher
                if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
                {
                    entDiscountVoucherTransaction.ContextID = iContextID;
                    entDiscountVoucherTransaction.LocationID = GlobalFunctions.LoginLocationID;
                    entDiscountVoucherTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                    entDiscountVoucherTransaction.FK_TransactionTypeID = (int)ENMVMTTransactionType.SalesReturn;
                    entDiscountVoucherTransaction.VoucherNo = entSalesReturnHDR.VoucherNo;
                    entDiscountVoucherTransaction.FK_DiscountVoucherID = ctrlDiscountVoucher.DiscountVoucherID;
                    entDiscountVoucherTransaction.Value = ctrlDiscountVoucher.Discount;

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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR.id);
                }
                #endregion
                if (GlobalFunctions.blnEInvoicingPhase2 && NewRecord)
                {
                    string sInvType = "381";
                    string sInvSubType = cmbSalesType.Text.Contains("Export") ?
                        "0200100" :
                        cmbSalesType.Text.Contains("B2B") ? "0100000" : "0211010";
                    EInvoiceHDR prvInvHdr = db.EInvoiceHDRs.OrderByDescending(x => x.id).FirstOrDefault();
                    string sPIH = prvInvHdr == null ? "" : prvInvHdr.PIH;
                    if (prvInvHdr != null)
                    {
                        if (prvInvHdr.InvHash == null)
                        {
                            throw new Exception("Previus invoice (" + prvInvHdr.VoucherNo + ") not submitted. Cannot save.");
                        }
                        sPIH = prvInvHdr.InvHash;
                    }
                    Party party = db.Parties.FirstOrDefault(x => x.FK_Account == entSalesReturnHDR.FK_CashAccountID);
                    PartyDTL partyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == party.id);
                    int? iHdr = entSalesReturnDTLs[0].SalesHDRID;
                    SalesHDR refSalesHdr = db.SalesHDRs.FirstOrDefault(x => x.id == iHdr);
                    if (cmbSalesType.Text.Contains("B2B") && (partyDtl == null ? "" : partyDtl.Tax2No) == "")
                    {
                        throw new Exception("Party VAT No not set. Cannot save.");
                    }
                    EInvoiceHDR invHdr = new EInvoiceHDR
                    {
                        VoucherNo = entSalesReturnHDR.VoucherNo,
                        InvoiceType = sInvType,
                        InvoiceSubType = sInvSubType,
                        VoucherDate = dtVoucherDate.Value,
                        SellerRegistrationName = GlobalFunctions.sCompanyName,
                        SellerVATNo = GlobalFunctions.sCompanyVATNumber,
                        SellerBuildingNo = GlobalFunctions.sCompanyAddress2,
                        SellerStreetName = GlobalFunctions.sCompanyAddress3,
                        SellerCityName = GlobalFunctions.sCompanyCity,
                        SellerCitySubDivisionName = GlobalFunctions.sCompanyDistrict,
                        SellerCountrySubentity = GlobalFunctions.sCompanyState,
                        SellerPlotIdentification = "",
                        SellerPostalZone = GlobalFunctions.sCompanyPostalCode,
                        BuyerContactName = party == null ? entSalesReturnHDR.PartysName : party.Name,
                        BuyerBuildingNo = partyDtl == null ? "" : partyDtl.Address1,
                        BuyerStreetName = partyDtl == null ? "" : partyDtl.Address2,
                        BuyerAddStreetName = "",
                        BuyerCityName = partyDtl == null ? "" : partyDtl.City,
                        BuyerDistrictName = partyDtl == null ? "" : partyDtl.State,
                        BuyerCountryName = partyDtl == null ? "" : partyDtl.Country,
                        BuyerCitySubDivisionName = "",
                        BuyerPlotIdentification = "",
                        BuyerPostalZone = partyDtl == null ? "" : partyDtl.PostalCode,
                        BuyerVATNo = partyDtl == null ? "" : partyDtl.Tax2No,
                        PaymentMeansCode = "10",
                        PIH = sPIH,
                        RefVoucherNo = refSalesHdr.VoucherNo
                    };
                    db.EInvoiceHDRs.AddObject(invHdr);

                    foreach (SalesReturnDTL salesDTL in bindSalesReturnDTL.List)
                    {
                        if (salesDTL.FK_ProductID != null)
                        {
                            EInvoiceDTL invDtl = new EInvoiceDTL
                            {
                                VoucherNo = entSalesReturnHDR.VoucherNo,
                                ProductName = salesDTL.ProductName,
                                Qty = Math.Round(salesDTL.Qty ?? 0, 2),
                                Rate = Math.Round(salesDTL.Rate ?? 0, 2),
                                Discount = Math.Round(salesDTL.SpcialDiscount ?? 0, 2),
                            };
                            decimal? dAmt = invDtl.Qty * invDtl.Rate;
                            invDtl.Vat = dAmt * 15 / 100;
                            invDtl.Net = dAmt + invDtl.Vat;
                            db.EInvoiceDTLs.AddObject(invDtl);
                        }
                    }
                }
                db.SaveChanges();


                #region Adding or Updating SalesReturn Mapping
                db = atContext.CreateContext();
                entSalesReturnMappingsOld = db.SalesReturnMappings
                 .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                // Deleting Old Mappings
                foreach (SalesReturnMapping mapp in entSalesReturnMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                if (entSalesReturnMappingAccountOnly.Any())
                {
                    foreach (SalesReturnMapping salesReturnMapp in entSalesReturnMappingAccountOnly)
                    {
                        if (salesReturnMapp.FK_SalesInvoiceHDRID != null || salesReturnMapp.FK_BillWiseOpeningID != null)
                        {
                            SalesReturnMapping NewMapp = new SalesReturnMapping();
                            NewMapp.FK_SalesInvoiceHDRID = salesReturnMapp.FK_SalesInvoiceHDRID;
                            NewMapp.FK_BillWiseOpeningID = salesReturnMapp.FK_BillWiseOpeningID;
                            NewMapp.FK_SalesReturnDTLID = null;
                            NewMapp.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                            NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                            NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                            db.SalesReturnMappings.AddObject(NewMapp);
                        }
                    }
                }
                else
                {
                    foreach (SalesReturnDTL salesReturnDTL in bindSalesReturnDTL.List)
                    {
                        if (salesReturnDTL.FK_ProductID != null && salesReturnDTL.SalesHDRID != null)
                        {
                            SalesReturnMapping NewMapp = new SalesReturnMapping();
                            NewMapp.FK_SalesInvoiceHDRID = salesReturnDTL.SalesHDRID;
                            NewMapp.FK_SalesInvoiceDTLID = salesReturnDTL.SalesDTLID;
                            NewMapp.FK_SalesReturnDTLID = salesReturnDTL.id;
                            NewMapp.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                            NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                            NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                            db.SalesReturnMappings.AddObject(NewMapp);
                        }
                    }
                }
                entPOSReturnMappingsOld = db.POSReturnMappings
                .Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
                // Deleting Old Mappings
                foreach (POSReturnMapping posmapp in entPOSReturnMappingsOld)
                {
                    db.DeleteObject(posmapp);
                }
                // Insert New Mappings
                foreach (SalesReturnDTL salesReturnDTL in bindSalesReturnDTL.List)
                {
                    if (salesReturnDTL.FK_ProductID != null && salesReturnDTL.POSHDRID != null)
                    {
                        POSReturnMapping NewPOSMapp = new POSReturnMapping();
                        NewPOSMapp.FK_POSHDRID = salesReturnDTL.POSHDRID;
                        NewPOSMapp.FK_POSDTLID = salesReturnDTL.POSDTLID;
                        NewPOSMapp.FK_SalesReturnDTLID = salesReturnDTL.id;
                        NewPOSMapp.FK_SalesReturnHDRID = entSalesReturnHDR.id;
                        NewPOSMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewPOSMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.POSReturnMappings.AddObject(NewPOSMapp);
                    }
                }
                db.SaveChanges();
                #endregion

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
                    aniHelper.RevertPreviousQty(ref db, iContextID, entSalesReturnHDR.id, ENMVMTTransactionType.SalesReturn);
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entSalesReturnHDR.id, deletedItem.id, ENMVMTTransactionType.SalesReturn);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesReturn, entSalesReturnHDR.id);
                int i = 1;
                foreach (SalesReturnDTL salesReturnDtl in bindSalesReturnDTL.List)
                {
                    if (salesReturnDtl.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)salesReturnDtl;
                        aniHelper.CreateNewBarcode(i, ref db, entSalesReturnHDR, inventoryDtl, ENMVMTTransactionType.SalesReturn);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                if (GlobalFunctions.blnEInvoicingPhase2 && NewRecord)
                {
                    SubmitInvoice();
                }
                #endregion
            }
            atMessageBox.Show("Done");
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
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private bool ReSaveData(string sVNo)
        {
            ReLoadData(sVNo);
            CancelInvoice();
            NewClick();

            SalesReturnHDR hdr = db.SalesReturnHDRs.Where(x => x.VoucherNo == sVNo).SingleOrDefault();
            cmbParty.SelectedValue = hdr.FK_CashAccountID;
            txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
            txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
            txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
            entSalesReturnHDR.DocThru = hdr.DocThru;
            entSalesReturnHDR.DueDays = hdr.DueDays;
            cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
            cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
            cmbSalesReturnAccount.SelectedValue = hdr.FK_SalesAccountID;
            cmbSalesType.SelectedValue = hdr.FK_SalesType;
            cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
            entSalesReturnHDR.Mode = hdr.Mode;
            entSalesReturnHDR.Note1 = hdr.Note1;
            entSalesReturnHDR.Note2 = hdr.Note2;
            txtMobile.Text = hdr.MobileNumber;
            txtCardNo.Text = hdr.CardNumber;
            entSalesReturnHDR.Note3 = hdr.Note3;
            entSalesReturnHDR.Note4 = hdr.Note4;
            entSalesReturnHDR.Note5 = hdr.Note5;
            entSalesReturnHDR.Transport = hdr.Transport;
            entSalesReturnHDR.Cases = hdr.Cases;
            entSalesReturnHDR.Notes = hdr.Notes;
            txtPartyName.Text = hdr.PartysName;
            entSalesReturnHDR.RRMRNO = hdr.RRMRNO;

            entSalesReturnHDR.Remarks = hdr.Remarks;
            entSalesReturnHDR.DeliveryDate = hdr.DeliveryDate;
            entSalesReturnHDR.FK_StateCode = hdr.FK_StateCode;
            entSalesReturnHDR.ShippingContactPerson = hdr.ShippingContactPerson;
            entSalesReturnHDR.ShippingAddress1 = hdr.ShippingAddress1;
            entSalesReturnHDR.ShippingAddress2 = hdr.ShippingAddress2;
            entSalesReturnHDR.ShippingAddress3 = hdr.ShippingAddress3;
            entSalesReturnHDR.FK_MVCountryID = hdr.FK_MVCountryID;
            entSalesReturnHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
            entSalesReturnHDR.ShippingRemarks = hdr.ShippingRemarks;


            List<SalesReturnDTL> dtls = db.SalesReturnDTLs.Where(x => x.FK_SalesReturnHDRID == hdr.id)
                .OrderBy(x => x.SlNo)
                .ToList();

            foreach (SalesReturnDTL stkdtl in dtls)
            {
                if (stkdtl.FK_ProductID != null)
                {
                    stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesReturn, stkdtl.FK_ProductID, hdr.id, stkdtl.id);
                    #region Filling Mapping DTL Sales
                    entSalesReturnMappingsOld = db.SalesReturnMappings
            .Where(x => x.FK_SalesReturnHDRID == hdr.id).ToList();
                    SalesReturnMapping preturnMapp = entSalesReturnMappingsOld
                        .Where(x => x.FK_SalesReturnHDRID == hdr.id && x.FK_SalesReturnDTLID == stkdtl.id).SingleOrDefault();
                    if (preturnMapp != null && preturnMapp.FK_SalesInvoiceHDRID != null)
                    {
                        stkdtl.SalesHDRID = preturnMapp.FK_SalesInvoiceHDRID;
                        stkdtl.SalesDTLID = preturnMapp.FK_SalesInvoiceDTLID;
                        bindSalesReturnDTL.AllowNew = false;
                        btnAgainstSI.Tag = "1";
                        btnAgainstPOS.Tag = "";
                    }
                    #endregion
                    #region Filling Mapping DTL POS
                    entPOSReturnMappingsOld = db.POSReturnMappings
            .Where(x => x.FK_SalesReturnHDRID == hdr.id).ToList();
                    POSReturnMapping posreturnMapp = entPOSReturnMappingsOld
                        .Where(x => x.FK_SalesReturnHDRID == hdr.id && x.FK_SalesReturnDTLID == stkdtl.id).SingleOrDefault();
                    if (posreturnMapp != null && posreturnMapp.FK_POSHDRID != null)
                    {
                        stkdtl.POSHDRID = posreturnMapp.FK_POSHDRID;
                        stkdtl.POSDTLID = posreturnMapp.FK_POSDTLID;
                        bindSalesReturnDTL.AllowNew = false;
                        btnAgainstPOS.Tag = "1";
                        btnAgainstSI.Tag = "";
                    }
                    #endregion
                }
            }

            #region Copying DTL Data
            entSalesReturnDTLs.Clear();
            foreach (SalesReturnDTL dtl in dtls)
            {
                Product p = db.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault();
                SalesReturnDTL SalesReturnDtl = new SalesReturnDTL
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
                    SalesHDRID = dtl.SalesHDRID,
                    SalesDTLID = dtl.SalesDTLID,
                    FK_DepoBranchID = dtl.FK_DepoBranchID
                };
                TaxCalculations(SalesReturnDtl);
                entSalesReturnDTLs.Add(SalesReturnDtl);
            }
            BindGrid();
            #endregion

            
            entSalesReturnAnalysisDTLs = new List<SalesReturnAnalysisDTL>();
            foreach (var item in db.SalesReturnAnalysisDTLs.Where(x => x.FK_SalesReturnHDRID == hdr.id).ToList())
            {
                entSalesReturnAnalysisDTLs.Add(new SalesReturnAnalysisDTL
                {
                    FK_MTAnalysisType = item.FK_MTAnalysisType,
                    FK_MVAnalysisValue = item.FK_MVAnalysisValue,
                    Percentage = item.Percentage,
                    Value = item.Value
                });
            }
            entOldSalesReturnAnalysisDTLs = new List<SalesReturnAnalysisDTL>(entSalesReturnAnalysisDTLs);

            ReloadGridCombos();

            LoadFullSerialNo();
            SplitAdditionalDiscount(false);
            sResubmitVoucherNo = sVNo;
            PurchaseInvoiceView_atSaveClick(null, null);
            sResubmitVoucherNo = "";
            return true;
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            if (GlobalFunctions.blnEInvoicingPhase2)
            {
                ZATCAResultView view = new ZATCAResultView(txtVoucherNo.Text);
                view.ShowDialog();
            }
        }
        private void SetRemarks()
        {
            txtRemarks.Clear();
            foreach (SalesReturnMapping item in entSalesReturnMappingAccountOnly)
            {
                string sInvoiceNo = db.SalesHDRs.FirstOrDefault(x => x.id == item.FK_SalesInvoiceHDRID)?.VoucherNo;
                txtRemarks.Text += sInvoiceNo + ", ";
            }
            foreach (SalesReturnDTL item in entSalesReturnDTLs.Where(x=> x.SalesHDRID != null))
            {
                string sInvoiceNo = db.SalesHDRs.FirstOrDefault(x => x.id == item.SalesHDRID)?.VoucherNo;
                txtRemarks.Text += sInvoiceNo + ", ";
            }
            if (txtRemarks.Text != "") 
                txtRemarks.Text = txtRemarks.Text.Substring(0, txtRemarks.Text.Length - 2);
        }
        private void btnSetPayable_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show("Are you sure to remove reference to the Sales Invoice to make Sales Return payable?", MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            SetRemarks();
            entSalesReturnMappingAccountOnly = new List<SalesReturnMapping>();
            dtOldSalesMappHDR = new DataTable();
            dtOldSalesMappDTL = new DataTable();
            foreach (SalesReturnDTL dTL in entSalesReturnDTLs)
            {
                dTL.SalesHDRID = dTL.SalesDTLID = null;
            }
            atMessageBox.Show("References removed, Please Save to apply");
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

        private bool SalesReturnView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingSales)
            {
                PrintClick();
            }
            initEntities();
            return true;
        }
        private void lblCalcultorClose_Click(object sender, EventArgs e)
        {
            pnlPay.Visible = false;
        }

        private void SalesReturnView_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = IsKeyDownHandled;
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
