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
namespace atACC.ANI.Transactions
{
    public partial class DeliveryNoteView : SearchFormBase2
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

        List<DeliveryNoteDTL> entDeliveryNoteDTLs;
        List<DeliveryNoteDTL> entOldDeliveryNoteDTLs;
        List<DeliveryNoteAdjustment> entDeliveryNoteAdjustments;
        List<DeliveryNoteAdjustment> entOldDeliveryNoteAdjustments;
        List<DeliveryNoteAnalysisDTL> entDeliveryNoteAnalysisDTLs;
        List<DeliveryNoteAnalysisDTL> entOldDeliveryNoteAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        DeliveryNoteHDR entDeliveryNoteHDR;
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
        List<OrderDeliveryNoteMapping> entOrderDeliveryNoteMappingsOld;
        List<EstimationDeliveryNoteMapping> entEstimationDeliveryNoteMappingsOld;
        List<SalesDeliveryNoteMapping> entSalesDeliveryNoteMappingOld;
		ENMVMTTransactionType transType;
        List<MasterValue> entStateCodes;
        int iBillMultirate;
		string sKeyChar = "";
        bool blnOnMerging = false;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        DataTable dtOldEstMappDTL;
        DataTable dtOldEstMappHDR;
        DataTable dtOldOrdMappDTL;
        DataTable dtOldOrdMappHDR;
        DataTable dtOldSalesMappDTL;
        DataTable dtOldSalesMappHDR;
        #endregion
        public string SalesID { get; set; }
        #region SlabCalculations
        private void TaxCalculations(IInventoryDTL deliveryNoteDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
		{
			aniHelper.TaxCalculations(deliveryNoteDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.Sales, cell, cmbSalesType.SelectedValue.ToString2().ToInt32(), blnUpdateAddDiscAmount);
		}
        #endregion
		#region AdditionalDiscount Calculations
		private void CalculateAdditionalDiscountPercentage()
		{
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entDeliveryNoteDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entDeliveryNoteDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entDeliveryNoteDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entDeliveryNoteDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entDeliveryNoteDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entDeliveryNoteDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entDeliveryNoteDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
			else
			{
				lblGross.Value = entDeliveryNoteDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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

                //DeliveryNoteDTL.AddnlDiscount = (DeliveryNoteDTL.GrossAmount - (DeliveryNoteDTL.SlabDiscount + DeliveryNoteDTL.SpcialDiscount)) * DeliveryNoteDTL.AddnlDiscPerc;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                // DeliveryNoteDTL.AddnlDiscount = (DeliveryNoteDTL.GrossAmount - DeliveryNoteDTL.SlabDiscount) * DeliveryNoteDTL.AddnlDiscPerc;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
			{
                SplitAddnlDiscountGross(blnFromPercentage);
                // DeliveryNoteDTL.AddnlDiscount = (DeliveryNoteDTL.GrossAmount - DeliveryNoteDTL.SpcialDiscount) * DeliveryNoteDTL.AddnlDiscPerc;
            }
			else
			{
				SplitAddnlDiscountGross(blnFromPercentage);
			}
			CalcNetTotal(blnFromPercentage);
		}
		private void SplitAddnlDiscountGross(bool blnFromPercentage)
		{
			if(entDeliveryNoteDTLs.Count <= 0) { return; }
			lblGross.Value = entDeliveryNoteDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
			foreach(DeliveryNoteDTL DeliveryNoteDTL in entDeliveryNoteDTLs)
			{
				if(DeliveryNoteDTL.FK_ProductID != null)
				{
					DeliveryNoteDTL.GrossAmount = (DeliveryNoteDTL.Qty * DeliveryNoteDTL.Rate).ToDecimal();
					DeliveryNoteDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
					DeliveryNoteDTL.AddnlDiscount = DeliveryNoteDTL.GrossAmount * DeliveryNoteDTL.AddnlDiscPerc / 100;
					DeliveryNoteDTL.AddnlDiscount = Math2.Round(DeliveryNoteDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
					TaxCalculations(DeliveryNoteDTL);
				}
			}
			dgDetails.Refresh();

			//Adjust round off diff
			if(!blnFromPercentage)
			{
				decimal dcCalculatedTotalDiscount = entDeliveryNoteDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
				decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
				DeliveryNoteDTL pdtl = entDeliveryNoteDTLs.First();
				pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				TaxCalculations(pdtl, null, false);
				dgDetails.Refresh();
			}
			else
			{
				txtAddDiscAmount.Value = entDeliveryNoteDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
			}
		}
		#endregion
        #region Constructor
        public DeliveryNoteView()
        {
            InitializeComponent();
            dgDetails.sGridID = "D237E215-40CA-48A8-A0A0-96D25188B08E";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            uiHelper = new UIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_DeliveryNote ;
			transType = ENMVMTTransactionType.DeliveryNote;
            bindDeliveryNoteDTL.AddingNew += new AddingNewEventHandler(bindDeliveryNoteDTL_AddingNew);
            localSett = new atLocalSettings();
            btnAgainstPO.Visible = GlobalFunctions.blnEnableSalesOrder;
            btnAgainstPE.Visible = GlobalFunctions.blnEnableSalesEstimation;
            
        }
        void bindDeliveryNoteDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindDeliveryNoteDTL.Count)
            {
                bindDeliveryNoteDTL.RemoveAt(bindDeliveryNoteDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.DeliveryNoteHDRs.OrderByDescending(x => x.id)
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
            int _id = db.DeliveryNoteHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int DeliveryNoteHDRID)
        {
                db = atContext.CreateContext();
                onLoad = true;
                entDeliveryNoteHDR = db.DeliveryNoteHDRs.Where(x => x.id == DeliveryNoteHDRID).SingleOrDefault();
            if (entDeliveryNoteHDR != null)
            {
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entDeliveryNoteHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entDeliveryNoteHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesAccount
                if (entSalesAccounts.Where(x => x.id == entDeliveryNoteHDR.FK_SalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entDeliveryNoteHDR.FK_SalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entDeliveryNoteHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entDeliveryNoteHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepo, entdepoBranches, "Name", "id");
                    objLib.fnFillCombo(ref col_Depot, new List<Branch>(entdepoBranches), "Name", "id");
                }
                #endregion

                #region Saleman
                if (entDeliveryNoteHDR.FK_SalesmanID != null)
                {
                    if (entSalesMans.Where(x => x.id == entDeliveryNoteHDR.FK_SalesmanID).ToList().Count == 0)
                    {
                        Employee _Salesman = new Employee();
                        _Salesman = db.Employees.Where(x => x.id == entDeliveryNoteHDR.FK_SalesmanID).SingleOrDefault();
                        entSalesMans.Add(_Salesman);
                        objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
                    }
                }
                #endregion

                #region Agent
                if (entDeliveryNoteHDR.FK_AgentID != null)
                {
                    if (entAgents.Where(x => x.id == entDeliveryNoteHDR.FK_AgentID).ToList().Count == 0)
                    {
                        Agent _Agent = new Agent();
                        _Agent = db.Agents.Where(x => x.id == entDeliveryNoteHDR.FK_AgentID).SingleOrDefault();
                        entAgents.Add(_Agent);
                        objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                    }
                }
                #endregion

                #region Doctor
                if (entDeliveryNoteHDR.FK_DoctorID != null)
                {
                    if (entDoctors.Where(x => x.id == entDeliveryNoteHDR.FK_DoctorID).ToList().Count == 0)
                    {
                        Employee _Doctor = new Employee();
                        _Doctor = db.Employees.Where(x => x.id == entDeliveryNoteHDR.FK_DoctorID).SingleOrDefault();
                        entDoctors.Add(_Doctor);
                        objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                    }
                }
                #endregion
                #endregion

                NewRecord = false;
                txtVoucherNo.Text = entDeliveryNoteHDR.VoucherNo;
                dtVoucherDate.Value = entDeliveryNoteHDR.VoucherDate.Value;
                
                cmbDepo.SelectedValue = entDeliveryNoteHDR.FK_DepoBranchID;
                txtAdnlRoundoff.Value = entDeliveryNoteHDR.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entDeliveryNoteHDR.FK_CashAccountID;
                cmbSalesAccount.SelectedValue = entDeliveryNoteHDR.FK_SalesAccountID;
                cmbCurrency.SelectedValue = entDeliveryNoteHDR.FK_CurrencyHdrID;
                cmbSalesType.SelectedValue = entDeliveryNoteHDR.FK_SalesType;
                
                if (!entDeliveryNoteHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entDeliveryNoteHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entDeliveryNoteHDR.ExRate.ToDecimal();
                txtDueDays.Value = entDeliveryNoteHDR.DueDays.ToDecimal();
                txtPartyName.Text = entDeliveryNoteHDR.PartysName;
                
                txtAddDiscAmount.Value = entDeliveryNoteHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entDeliveryNoteHDR.AddnlDiscountPerc.ToDecimal();
                if (entDeliveryNoteHDR.FK_SalesmanID != null)
                { cmbSalesMan.SelectedValue = entDeliveryNoteHDR.FK_SalesmanID; }
                else { cmbSalesMan.SelectedIndex = -1; }
                if (entDeliveryNoteHDR.FK_AgentID != null)
                { cmbAgent.SelectedValue = entDeliveryNoteHDR.FK_AgentID; }
                else { cmbAgent.SelectedIndex = -1; }
                if (entDeliveryNoteHDR.FK_DoctorID != null)
                { cmbDoctor.SelectedValue = entDeliveryNoteHDR.FK_DoctorID; }
                else { cmbDoctor.SelectedIndex = -1; }
                txtMobile.Text = entDeliveryNoteHDR.MobileNumber.ToString();
                txtCardNo.Text = entDeliveryNoteHDR.CardNumber.ToString();
                txtPaid.Value =(decimal)entDeliveryNoteHDR.CashReceivedAmount;


                var CurrentDtl = (from pdtl in db.DeliveryNoteDTLs
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal() + x.pdtl.AddnlAmount.ToDecimal();
                });
                entDeliveryNoteDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldDeliveryNoteDTLs = new List<DeliveryNoteDTL>(entDeliveryNoteDTLs);
                entDeliveryNoteAdjustments = db.DeliveryNoteAdjustments.Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                entOldDeliveryNoteAdjustments = new List<DeliveryNoteAdjustment>(entDeliveryNoteAdjustments);
                entDeliveryNoteAnalysisDTLs = db.DeliveryNoteAnalysisDTLs.Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                entOldDeliveryNoteAnalysisDTLs = new List<DeliveryNoteAnalysisDTL>(entDeliveryNoteAnalysisDTLs);
                foreach (DeliveryNoteDTL stkdtl in entDeliveryNoteDTLs)
                {
                    if (stkdtl.FK_ProductID != null)
                    {

                        stkdtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.DeliveryNote, stkdtl.FK_ProductID, entDeliveryNoteHDR.id, stkdtl.id);
                        if (blnExpression)
                        {
                            stkdtl.ExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_DeliveryNoteDTLID == stkdtl.id).ToList();
                        }
                        #region Filling Order Mapping DTL
                        entOrderDeliveryNoteMappingsOld = db.OrderDeliveryNoteMappings
                .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                        OrderDeliveryNoteMapping siOrderMapp = entOrderDeliveryNoteMappingsOld
                            .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id && x.FK_DeliveryNoteDTLID == stkdtl.id).SingleOrDefault();
                        if (siOrderMapp != null)
                        {
                            stkdtl.SalesOrderHDRID = siOrderMapp.FK_SalesOrderHDRID;
                            stkdtl.SalesOrderDTLID = siOrderMapp.FK_SalesOrderDTLID;
                            bindDeliveryNoteDTL.AllowNew = false;
                        }
                        #endregion
                        #region Filling Estimation Mapping DTL
                        entEstimationDeliveryNoteMappingsOld = db.EstimationDeliveryNoteMappings
                .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                        EstimationDeliveryNoteMapping siEstimationMapp = entEstimationDeliveryNoteMappingsOld
                            .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id && x.FK_DeliveryNoteDTLID == stkdtl.id).SingleOrDefault();
                        if (siEstimationMapp != null)
                        {
                            stkdtl.SalesEstimationHDRID = siEstimationMapp.FK_SalesEstimationHDRID;
                            stkdtl.SalesEstimationDTLID = siEstimationMapp.FK_SalesEstimationDTLID;
                            bindDeliveryNoteDTL.AllowNew = false;
                        }
                        #endregion
                        #region Filling Sales Delivery Note Mapping DTL
                        entSalesDeliveryNoteMappingOld = db.SalesDeliveryNoteMappings
                .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                        SalesDeliveryNoteMapping siDeliveryNoteMapp = entSalesDeliveryNoteMappingOld
                            .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id && x.FK_DeliveryNoteDTLID == stkdtl.id).SingleOrDefault();
                        if (siDeliveryNoteMapp != null)
                        {
                            stkdtl.SalesHDRID = siDeliveryNoteMapp.FK_SalesHDRID;
                            stkdtl.SalesDTLID = siDeliveryNoteMapp.FK_SalesDTLID;
                            bindDeliveryNoteDTL.AllowNew = false;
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
            }
        }
        #endregion
        #region Private Methods
        private void ShowSalesRefNos()
        {
            string sql = @"(	SELECT 
		                        STUFF(
		                        (
		                        select cast(',' as varchar(max)) + VoucherNo from(
		                        select sh.VoucherNo from TB_ANI_DeliveryNoteSalesMapping DNSIMapping 
		                        inner join TB_ANI_SalesHDR sh on DNSIMapping.FK_SalesHDRID=sh.id
		                        where DNSIMapping.FK_DeliveryNoteHDRID=" + entDeliveryNoteHDR.id + @"
		                        GROUP BY sh.VoucherNo
		                        union all
		                        select sh.VoucherNo from TB_ANI_OrderSalesMapping ordSiMapp
		                        inner join TB_ANI_DeliveryNoteHDR dn on dn.FK_SalesOrderHDRID=ordSiMapp.FK_SalesOrderHDRID
		                        inner join TB_ANI_SalesHDR sh on ordSiMapp.FK_SalesInvoiceHDRID=sh.id
		                        where dn.id=" + entDeliveryNoteHDR.id + @"
		                        and dn.FK_SalesOrderHDRID IS NOT NULL
		                        group by sh.VoucherNo
		                        ) as tbl
		                          for xml path('')
			                        ), 1, 1, '') AS deliverynotes )";
            string sSIVNos = sqlHelper.ExecuteScalar(sql);
            if(sSIVNos !="")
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
        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                DeliveryNoteDTL invDTL = (DeliveryNoteDTL)dvRow.DataBoundItem;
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
                                            .Where(x => x.FK_BranchType == ibranchtype && (x.Status == true)).OrderBy(x => x.Name).ToList();
            entCashorParty = aniHelper.GetCashorPartyEntity(db);
            entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45 && x.id!=GlobalFunctions.iSalesReturnAccountID)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))    
                .OrderBy(x=>x.LedgerName).ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();

            entDeliveryNoteHDR = new DeliveryNoteHDR();
            entAgents = db.Agents
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
                .ToList()
                .OrderBy(x=>x.Name).ToList();
            entSalesMans = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x=>x.Name).ToList();

            entDoctors = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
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
            entDeliveryNoteDTLs = db.DeliveryNoteDTLs.Where("1=2").ToList();
            entOldDeliveryNoteDTLs = new List<DeliveryNoteDTL>(entDeliveryNoteDTLs);
            entDeliveryNoteAdjustments = db.DeliveryNoteAdjustments.Where("1=2").ToList();
            entOldDeliveryNoteAdjustments = new List<DeliveryNoteAdjustment>(entDeliveryNoteAdjustments);
            entDeliveryNoteAnalysisDTLs = db.DeliveryNoteAnalysisDTLs.Where("1=2").ToList();
            entOldDeliveryNoteAnalysisDTLs = new List<DeliveryNoteAnalysisDTL>(entDeliveryNoteAnalysisDTLs);
            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
            var entPartyNames = db.DeliveryNoteHDRs.Select(x => new { PartyName = x.PartysName }).Distinct().ToList();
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
			DeliveryNoteDTL DeliveryNoteDTL = new DeliveryNoteDTL();
			DeliveryNoteDTL = getCurrent();
			TaxCalculations(DeliveryNoteDTL, dgDetails.CurrentCell);
        }
        private void Clear()
        {
            try
            {
                entDeliveryNoteHDR = new DeliveryNoteHDR();  
                cmbDepo.SelectedIndex = -1;
                bindDeliveryNoteDTL.AllowNew = true;
                lblNetTot.Value = 0;
                lblTotQty.Value = 0;
                lblStatus.Visible=false;
                lblGross.Value = 0;
                lblTotQty.Value = 0;
                blnOnMerging = false;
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
                pnlPay.Visible = false;
                cmbAgent.SelectedIndex = -1;
                cmbSalesMan.SelectedIndex = -1;
                cmbDoctor.SelectedIndex = -1;

                ApplyLoginUserSettings();
                //SaveButton.Visible = EditButton.Visible = true;
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                dtOldEstMappDTL = new DataTable();
                dtOldEstMappHDR = new DataTable();
                dtOldOrdMappDTL = new DataTable();
                dtOldOrdMappHDR = new DataTable();
                dtOldSalesMappDTL = new DataTable();
                dtOldSalesMappHDR = new DataTable();
            }
            catch (Exception ex)
            {
                throw ex;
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
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.DeliveryNote, iSalesTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entDeliveryNoteDTLs.Count > 0)
            {
                lblGross.Value = entDeliveryNoteDTLs.Sum(x => x.Amount + (x.AddnlAmount ?? 0)).ToDecimal();
                lblTotQty.Value = entDeliveryNoteDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entDeliveryNoteDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entDeliveryNoteDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entDeliveryNoteDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entDeliveryNoteDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entDeliveryNoteDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entDeliveryNoteDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entDeliveryNoteDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entDeliveryNoteDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entDeliveryNoteDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entDeliveryNoteDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entDeliveryNoteDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entDeliveryNoteDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entDeliveryNoteDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;

                lblNetTot.Value = entDeliveryNoteDTLs.Sum(x => x.NetAmount).ToDecimal();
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
			DeliveryNoteDTL deliveryNoteDTL = (DeliveryNoteDTL)dgDetails.CurrentRow.DataBoundItem;
			if(deliveryNoteDTL != null)
			{
				deliveryNoteDTL.Rate = aniHelper.SelectRateFromProduct(deliveryNoteDTL, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
                deliveryNoteDTL.Rate = deliveryNoteDTL.Rate / txtExRate.Value2;
				deliveryNoteDTL.InclusiveRate = deliveryNoteDTL.Rate;
				if(deliveryNoteDTL.Qty == null)
				{
					deliveryNoteDTL.Qty = 1;
				}
			}
        }
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            DeliveryNoteDTL DeliveryNoteDTL = getCurrent();
            if (DeliveryNoteDTL != null)
            {
                int iDepoID = DeliveryNoteDTL.FK_DepoBranchID ?? (cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32());
                prdToolTip.RefreshDetails(DeliveryNoteDTL.FK_ProductID.toInt32(), DeliveryNoteDTL.FK_BatchID, DeliveryNoteDTL.FK_UnitID, DeliveryNoteDTL.FK_RateID,
                    DeliveryNoteDTL.UserType1, DeliveryNoteDTL.UserType2, DeliveryNoteDTL.UserType3, DeliveryNoteDTL.UserType4, NumberFormat, ENMVMTTransactionType.Sales, iDepoID);
            }
        }
        private ProductRates AddToProductRates(DeliveryNoteDTL DeliveryNoteDTL)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ProductRates prate = new ProductRates();
                prate.ContextID = iContextID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.FK_ProductID = DeliveryNoteDTL.FK_ProductID;
                prate.FK_BatchID = DeliveryNoteDTL.FK_BatchID;
                prate.FK_RateID = DeliveryNoteDTL.FK_RateID;
                prate.FK_UnitID = DeliveryNoteDTL.FK_UnitID;
                prate.UserType1 = DeliveryNoteDTL.UserType1;
                prate.UserType2 = DeliveryNoteDTL.UserType2;
                prate.UserType3 = DeliveryNoteDTL.UserType3;
                prate.UserType4 = DeliveryNoteDTL.UserType4;
                prate.SalesRate = DeliveryNoteDTL.Rate * txtExRate.Value2;
                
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
        private void UpdateProductRates(DeliveryNoteDTL DeliveryNoteDTL)
        {
            try
            {

                //ProductRates prate = db.ProductRates.Where(x => x.id == DeliveryNoteDTL.FK_ProductRateID).Single();
                //prate.ContextID = iContextID;
                //prate.LocationID = GlobalFunctions.LoginLocationID;
                //prate.LoginUserID = GlobalFunctions.LoginUserID;
                //prate.FK_ProductID = DeliveryNoteDTL.FK_ProductID;
                //prate.FK_BatchID = DeliveryNoteDTL.FK_BatchID;
                //prate.FK_RateID = DeliveryNoteDTL.FK_RateID;
                //prate.FK_UnitID = DeliveryNoteDTL.FK_UnitID;
                //prate.UserType1 = DeliveryNoteDTL.UserType1;
                //prate.UserType2 = DeliveryNoteDTL.UserType2;
                //prate.UserType3 = DeliveryNoteDTL.UserType3;
                //prate.UserType4 = DeliveryNoteDTL.UserType4;
                //prate.SalesRate = DeliveryNoteDTL.Rate * txtExRate.Value2;
                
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
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.DeliveryNote).Single().NoofDecimals.ToString2();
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

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInDeliveryNote);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInSales;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffInSales;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameInSales;
            lblPartyNameCap.Visible = GlobalFunctions.blnPartyNameInSales;
            lblDueDaysCap.Visible = GlobalFunctions.blnDueDaysForReceivables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            cmbSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;
            lblSalesManCap.Visible = GlobalFunctions.blnSalesBySalesMan;

            lblAgentCap.Visible = GlobalFunctions.blnShowAgentInSales;
            cmbAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            lblDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            cmbDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            lblMobile.Visible = GlobalFunctions.blnShowMobileInSales;
            txtMobile.Visible = GlobalFunctions.blnShowMobileInSales;
            lblCardNumber.Visible = GlobalFunctions.blnShowCardNumberInSales;
            txtCardNo.Visible = GlobalFunctions.blnShowCardNumberInSales;
            btnNewParty.Visible = GlobalFunctions.entMenuDetails.FirstOrDefault(x => x.id == (int)EnContextID.ANI_Party).MenuVisible.Value;

            lblCurrencyCap.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRateCap.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            btnNewAgent.Visible = GlobalFunctions.blnShowAgentInSales;
            btnNewSalesMan.Visible = GlobalFunctions.blnSalesBySalesMan;
            btnNewDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;

            atlblsubbranch.Visible = GlobalFunctions.blnSubDepo;
            cmbDepo.Visible = GlobalFunctions.blnSubDepo;
            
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
            if (cmbDepo.Items.Count == 1)
                cmbDepo.SelectedIndex = 0;
            else
                cmbDepo.SelectedValue = iDefaultDepo;
            cmbSalesType.SelectedValue = iDefaultSalesType;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entDeliveryNoteAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entDeliveryNoteAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (DeliveryNoteDTL dtl in entDeliveryNoteDTLs) 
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
            foreach (DeliveryNoteAdjustment adj in entDeliveryNoteAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();
            
            CalcNetTotal();
            previousExRate = txtExRate.Value2;
        }
        private void DeleteExpressionValues(DeliveryNoteDTL delItem)
        {
            List<ExpressionValueDTL> expressionValues = db.ExpressionValueDTLs
                                        .Where(x => x.FK_DeliveryNoteDTLID == delItem.id).ToList();
            foreach (var item in expressionValues)
            {
                db.ExpressionValueDTLs.DeleteObject(item);
            }
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entDeliveryNoteAnalysisDTLs.Count == 0)
            {
                entDeliveryNoteAnalysisDTLs.Add(new DeliveryNoteAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (DeliveryNoteAnalysisDTL dtl in entDeliveryNoteAnalysisDTLs)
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
            int hdrid = entDeliveryNoteHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.DeliveryNote, entDeliveryNoteHDR.id);
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.DeliveryNote);
            // Deleting Old Order Mappings
            foreach (OrderDeliveryNoteMapping mapp in entOrderDeliveryNoteMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting Old Estimation Mappings
            foreach (EstimationDeliveryNoteMapping mapp in entEstimationDeliveryNoteMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting Old Sales Mappings
            foreach (SalesDeliveryNoteMapping salesDNMapp in entSalesDeliveryNoteMappingOld)
            {
                db.DeleteObject(salesDNMapp);
            }
            //List<ProductRates> _productRates = (from osdtl in db.DeliveryNoteDTLs
            //                                    join prd in db.ProductRates on osdtl.FK_ProductRateID equals prd.id
            //                                    where osdtl.FK_DeliveryNoteHDRID == hdrid
            //                                    select prd).ToList();
            //foreach (ProductRates prate in _productRates)
            //{
            //    db.ProductRates.DeleteObject(prate);
            //}
            foreach (DeliveryNoteDTL DeliveryNoteDTL in entDeliveryNoteDTLs)
            {
				if(DeliveryNoteDTL.FK_ProductID != null)
				{
                    if (blnExpression)
                    {
                        DeleteExpressionValues(DeliveryNoteDTL);
                    }
                    db.DeliveryNoteDTLs.DeleteObject(DeliveryNoteDTL);
					aniHelper.DeleteInventory(ref db, transType, entDeliveryNoteHDR, DeliveryNoteDTL);
				}
            }
            foreach (DeliveryNoteAdjustment salesAdj in entDeliveryNoteAdjustments)
            {
                db.DeliveryNoteAdjustments.DeleteObject(salesAdj);
            }
            foreach (DeliveryNoteAnalysisDTL salesAnalysis in entDeliveryNoteAnalysisDTLs)
            {
                db.DeliveryNoteAnalysisDTLs.DeleteObject(salesAnalysis);
            }
            aniHelper.DeleteVoucher(entDeliveryNoteHDR.FK_VoucherHdrID, ref db);
            
            db.DeliveryNoteHDRs.DeleteObject(entDeliveryNoteHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entDeliveryNoteHDR.Cancelled = true;
            entDeliveryNoteHDR.RecordStatus = false;

            int hdrid = entDeliveryNoteHDR.id;
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.DeliveryNote);
			foreach(DeliveryNoteDTL DeliveryNoteDTL in entDeliveryNoteDTLs)
			{
				if(DeliveryNoteDTL.FK_ProductID != null)
				{
					aniHelper.DeleteInventory(ref db, transType, entDeliveryNoteHDR, DeliveryNoteDTL);
				}
			}
            aniHelper.DeleteVoucher(entDeliveryNoteHDR.FK_VoucherHdrID, ref db);
            // Deleting Old Order Mappings
            foreach (OrderDeliveryNoteMapping mapp in entOrderDeliveryNoteMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting Old Estimation Mappings
            foreach (EstimationDeliveryNoteMapping mapp in entEstimationDeliveryNoteMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            // Deleting Old Sales Mappings
            foreach (SalesDeliveryNoteMapping salesDNMapp in entSalesDeliveryNoteMappingOld)
            {
                db.DeleteObject(salesDNMapp);
            }
            db.ObjectStateManager.ChangeObjectState(entDeliveryNoteHDR, System.Data.EntityState.Modified);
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
        private void ShowPurchaseHistory(DataGridViewCellEventArgs e)
        {
            if (!GlobalFunctions.blnPurchaseHistory) { return; }
            if (!GlobalFunctions.blnShowPurchaseRateWhileSelling || GlobalFunctions.blnUsrHidePurchaseRateWhileSelling) { return; }
            DeliveryNoteDTL salesDtl = getCurrent();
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
        private void ShowHistory(DataGridViewCellEventArgs e)
        {
            
            
            if (!GlobalFunctions.blnSalesHistory) { return; }
            DeliveryNoteDTL DeliveryNoteDTL = getCurrent();
            if (DeliveryNoteDTL != null)
            {
                DataTable dtHistory = new DataTable();
                int productID = (int)DeliveryNoteDTL.FK_ProductID;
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
                if (dtHistory.Rows.Count > 0)
                {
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

                    if (entDeliveryNoteHDR.ShippingAddress1 == null || entDeliveryNoteHDR.ShippingAddress1.Trim() == "") { entDeliveryNoteHDR.ShippingAddress1 = partyDtl.ShippingAddress1; }
                    if (entDeliveryNoteHDR.ShippingAddress2 == null || entDeliveryNoteHDR.ShippingAddress2.Trim() == "") { entDeliveryNoteHDR.ShippingAddress2 = partyDtl.ShippingAddress2; }
                    if (entDeliveryNoteHDR.ShippingAddress3 == null || entDeliveryNoteHDR.ShippingAddress3.Trim() == "") { entDeliveryNoteHDR.ShippingAddress3 = partyDtl.ShippingAddress3; }
                    if (entDeliveryNoteHDR.ShippingContactPerson == null || entDeliveryNoteHDR.ShippingContactPerson.Trim() == "") { entDeliveryNoteHDR.ShippingContactPerson = partyDtl.ShippingContactPerson; }
                    if (entDeliveryNoteHDR.ShippingPhoneNumber == null || entDeliveryNoteHDR.ShippingPhoneNumber.Trim() == "") { entDeliveryNoteHDR.ShippingPhoneNumber = partyDtl.ShippingPhoneNumber; }
                    if (entDeliveryNoteHDR.ShippingRemarks == null || entDeliveryNoteHDR.ShippingRemarks.Trim() == "") { entDeliveryNoteHDR.ShippingRemarks = partyDtl.ShippingRemarks; }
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
            if (entDeliveryNoteDTLs.Count > 0)
            {
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToChangeTheMultiRateOfAllItems, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (DeliveryNoteDTL salesDtl in entDeliveryNoteDTLs)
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
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindDeliveryNoteDTL.AllowNew) { return; }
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
        private DeliveryNoteDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    DeliveryNoteDTL DeliveryNoteDTL = (DeliveryNoteDTL)dgDetails.CurrentRow.DataBoundItem;
                    return DeliveryNoteDTL;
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
                bindDeliveryNoteDTL.DataSource = null;
                bindDeliveryNoteDTL.DataSource = entDeliveryNoteDTLs;
                dgDetails.DataSource = bindDeliveryNoteDTL;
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
                entDeliveryNoteDTLs = db.DeliveryNoteDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscount;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscount;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscount;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTax;
                col_ExciseAmount.Visible = GlobalFunctions.blnExiseDuty;

                col_Tax1Amount.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %";
                col_Tax3Perc.HeaderText = GlobalFunctions.Tax3Caption + " %";
                cmbSalesType.Visible = GlobalFunctions.blnShowSalesType;
                lblSalesTypeCap.Visible = GlobalFunctions.blnShowSalesType;
                col_VATAmount.Visible = GlobalFunctions.blnVAT;
                col_VATPerc.Visible = GlobalFunctions.blnVAT;
                col_Tax1Amount.Visible = GlobalFunctions.blnTax1;
                col_Tax1Perc.Visible = GlobalFunctions.blnTax1;
                col_Tax2Amount.Visible = GlobalFunctions.blnTax2;
                col_Tax2Perc.Visible = GlobalFunctions.blnTax2;
                col_Tax3Amount.Visible = GlobalFunctions.blnTax3;
                col_Tax3Perc.Visible = GlobalFunctions.blnTax3;
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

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


                col_AddnlAmount.Visible = GlobalFunctions.blnAddnlAmountinSalesTransactions;
                col_InclAddnlAmount.Visible = GlobalFunctions.blnInclAddnlAmountinSalesTransactions;

                if (col_InclusiveRate.Visible)
                {
                    col_InclusiveRate.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                }
                col_Rate.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                col_Amount.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
                col_NetAmount.Visible = !GlobalFunctions.blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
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
                col_phis_qty.DefaultCellStyle.Format = NumberFormat;
                col_phis_srate.DefaultCellStyle.Format = NumberFormat;
                col_phis_ExRate.DefaultCellStyle.Format = NumberFormat;
                col_phis_LCRate.DefaultCellStyle.Format = NumberFormat;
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
            DeliveryNoteDTL DeliveryNoteDTL = getCurrent();
            if (DeliveryNoteDTL != null)
            {
                int iProductID = DeliveryNoteDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, DeliveryNoteDTL.FK_ProductID.toInt32(), BatchName);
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
            DeliveryNoteDTL DeliveryNoteDTL = getCurrent();
            if (DeliveryNoteDTL != null)
            {
                int iProductID = DeliveryNoteDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, DeliveryNoteDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
        private void FillProductDetailsFromID(int iProductID)
        {
            DeliveryNoteDTL deliveryNoteDTL = getCurrent();
			if(deliveryNoteDTL != null)
            {
                if (iBillMultirate != 0)
                {
                    deliveryNoteDTL.FK_RateID = iBillMultirate;
                }
				aniHelper.FillProductDetailsFromID(iProductID, deliveryNoteDTL, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
				deliveryNoteDTL.Rate /= txtExRate.Value2;
				deliveryNoteDTL.InclusiveRate /= txtExRate.Value2;
				deliveryNoteDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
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
                DeliveryNoteDTL salesDtl = getCurrent();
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
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.DeliveryNote, out serialString, out iSerialProductID))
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
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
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

            if (GlobalFunctions.blnShowDNAfterSalesInvoice&& SalesID != null)
            {
                int iSalesID = SalesID.ToInt32();
                DataTable dtDTL, dtHdr;
                dtDTL = new DataTable();
                dtHdr = new DataTable();

                dtHdr.Columns.Add("id");
                dtHdr.Columns.Add("Selected");
                dtHdr.Rows.Add(iSalesID, 1);

                dtDTL.Columns.Add("hdrid");
                dtDTL.Columns.Add("dtlid");
                dtDTL.Columns.Add("CurrentQty");
                dtDTL.Columns.Add("CurrentFreeQty");
                dtDTL.Columns.Add("Selected");
                List<SalesDTL> dTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == iSalesID).OrderBy(x=> x.SlNo).ToList();
                foreach (SalesDTL dtl in dTLs)
                {
                    dtDTL.Rows.Add(iSalesID, dtl.id, dtl.Qty, dtl.FreeQty, 1);
                }

                FillFromSI(dtDTL, dtHdr);                
            }
        }
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbSalesType.SelectedValue == null)
            {
                errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                return false;
            }
            if (entDeliveryNoteHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Delivery Note", entDeliveryNoteHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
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
                if (entDeliveryNoteDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepo.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepo, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbSalesType.SelectedValue == null) { errProvider.SetError(cmbSalesType, MessageKeys.MsgSalesTypeMustbBeSelected); cmbSalesType.Focus(); return false; }
                if (cmbSalesAccount.SelectedValue == null) { errProvider.SetError(cmbSalesAccount, MessageKeys.MsgSalesAccountMustBeSelected); cmbSalesAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                bool blnisCallFromSI = false;
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    DeliveryNoteDTL DeliveryNoteDTL = (DeliveryNoteDTL)drow.DataBoundItem;
                    if (DeliveryNoteDTL != null)
                    {
                        if(DeliveryNoteDTL.SalesHDRID!=null)
                        {
                            blnisCallFromSI = true;
                        }
                        if (DeliveryNoteDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (DeliveryNoteDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (DeliveryNoteDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((DeliveryNoteDTL.Qty.ToDecimal() + DeliveryNoteDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        try
                        {
							aniHelper.ValidateSalesRate(db, DeliveryNoteDTL, txtExRate.Value2);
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
                            if (DeliveryNoteDTL.SalesDTLID == null)//not called from sales
                            {
                                decimal? dcmOldQty = 0;
                                if (!NewRecord)
                                {
                                    using (atACCContextEntities db2 = atContext.CreateContext())
                                    {
                                        var OldDTL = db2.DeliveryNoteDTLs.Where(x => x.id == DeliveryNoteDTL.id).SingleOrDefault();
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
                                aniHelper.ValidateNegetiveStock(DeliveryNoteDTL, NewRecord, DeliveryNoteDTL.FK_DepoBranchID ?? cmbDepo.SelectedValue.ToInt32(), dcmOldQty);
                            }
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
                if(GlobalFunctions.blnBlockDirectDeliveryNote && blnisCallFromSI==false)
                {
                    MessageBox.Show("Direct delivery note entry blocked for this user!");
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
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entDeliveryNoteHDR.Sanctioned = true;
                }
                else
                {
                    entDeliveryNoteHDR.Sanctioned = false;
                }
                #endregion
                #region Saving Sales Order  Hdr Entity
                entDeliveryNoteHDR.ContextID = iContextID;
                entDeliveryNoteHDR.LocationID = GlobalFunctions.LoginLocationID;
                entDeliveryNoteHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entDeliveryNoteHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entDeliveryNoteHDR.VoucherNo = txtVoucherNo.Text;
                entDeliveryNoteHDR.VoucherDate = dtVoucherDate.Value;
                entDeliveryNoteHDR.RecordStatus = false;
                entDeliveryNoteHDR.FK_DepoBranchID = cmbDepo.SelectedValue.ToString2().ToInt32();
                entDeliveryNoteHDR.GrandTotal = lblGrandTotal.Value;
                entDeliveryNoteHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                entDeliveryNoteHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                
                entDeliveryNoteHDR.FK_SalesType = cmbSalesType.SelectedValue.ToString2().ToInt32();
                entDeliveryNoteHDR.FK_SalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
                entDeliveryNoteHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entDeliveryNoteHDR.ExRate = txtExRate.Value2;
                entDeliveryNoteHDR.DueDays = txtDueDays.Value;
                entDeliveryNoteHDR.PartysName = txtPartyName.Text;
                entDeliveryNoteHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entDeliveryNoteHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                if (cmbSalesMan.SelectedValue != null && cmbSalesMan.Text != "None")
                {
                    entDeliveryNoteHDR.FK_SalesmanID = cmbSalesMan.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entDeliveryNoteHDR.FK_SalesmanID = null;
                }
                if (cmbAgent.SelectedValue != null && cmbAgent.Text != "None")
                {
                    entDeliveryNoteHDR.FK_AgentID = cmbAgent.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entDeliveryNoteHDR.FK_AgentID = null;
                }
                if (cmbDoctor.SelectedValue != null && cmbDoctor.Text != "None")
                {
                    entDeliveryNoteHDR.FK_DoctorID = cmbDoctor.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    entDeliveryNoteHDR.FK_DoctorID = null;
                }
                entDeliveryNoteHDR.MobileNumber = txtMobile.Text;
                entDeliveryNoteHDR.CardNumber = txtCardNo.Text;
                entDeliveryNoteHDR.CashReceivedAmount = txtPaid.Value;

                if (NewRecord)
                {
                    db.DeliveryNoteHDRs.AddObject(entDeliveryNoteHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entDeliveryNoteHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldDeliveryNoteDTLs.Select(x => new { id = x.id });
                var a2 = entDeliveryNoteDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    DeliveryNoteDTL delItem = entOldDeliveryNoteDTLs.Where(x => x.id == deletedItem.id).First();
                    if (blnExpression)
                    {
                        DeleteExpressionValues(delItem);
                    }
                    db.DeliveryNoteDTLs.DeleteObject(delItem);
                    entDeliveryNoteDTLs.Remove(delItem);
					aniHelper.DeleteInventory(ref db, transType, entDeliveryNoteHDR, delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldDeliveryNoteAdjustments.Select(x => new { id = x.id });
                var ad2 = entDeliveryNoteAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    DeliveryNoteAdjustment addelItem = entOldDeliveryNoteAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.DeliveryNoteAdjustments.DeleteObject(addelItem);
                    entDeliveryNoteAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldDeliveryNoteAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entDeliveryNoteAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    DeliveryNoteAnalysisDTL andelItem = entOldDeliveryNoteAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.DeliveryNoteAnalysisDTLs.DeleteObject(andelItem);
                    entDeliveryNoteAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating DeliveryNoteDTLs
                int iRowNo = 0;
                foreach (DeliveryNoteDTL DeliveryNoteDTL in bindDeliveryNoteDTL.List)
				{
					if(DeliveryNoteDTL.FK_ProductID != null)
					{
                        iRowNo--;
                        DeliveryNoteDTL.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
						DeliveryNoteDTL.ContextID = iContextID;
						DeliveryNoteDTL.LocationID = GlobalFunctions.LoginLocationID;
						DeliveryNoteDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (DeliveryNoteDTL.FK_RateID == 0)
                        {
                            DeliveryNoteDTL.FK_RateID = null;
                        }
                        if (DeliveryNoteDTL.FK_BatchID == 0)
                        {
                            DeliveryNoteDTL.FK_BatchID = null;
                        }
						if(db.DeliveryNoteDTLs.Where(x => x.id == DeliveryNoteDTL.id).ToList().Count == 0)
						{
                            DeliveryNoteDTL.id = iRowNo;
                            db.DeliveryNoteDTLs.AddObject(DeliveryNoteDTL);
							aniHelper.SaveInventory(ref db, transType, entDeliveryNoteHDR, DeliveryNoteDTL);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(DeliveryNoteDTL, System.Data.EntityState.Modified);
							aniHelper.UpdateInventory(ref db, transType, entDeliveryNoteHDR, DeliveryNoteDTL);
						}

                        if (blnExpression)
                        {
                            List<ExpressionValueDTL> newValues = new List<ExpressionValueDTL>();
                            if (DeliveryNoteDTL.ExpressionValues != null)
                            {
                                foreach (var item in DeliveryNoteDTL.ExpressionValues)
                                {
                                    newValues.Add(new ExpressionValueDTL
                                    {
                                        FK_DeliveryNoteDTLID = DeliveryNoteDTL.id,
                                        SlNo = item.SlNo,
                                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                                        Value = item.Value
                                    });
                                }
                            }
                            DeleteExpressionValues(DeliveryNoteDTL);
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
                    List<GridData> _griddata = entDeliveryNoteDTLs.Select(x => new GridData
                    {
                        FK_ProductID = x.FK_ProductID,
                        SlNo = x.SlNo,
                        ProductName = x.ProductName,
                        SerialNumbers = x.SerialNumbers,
                        TransactionID = entDeliveryNoteHDR.id,
                        TransactionDTLID = x.id,
                        Qty = x.Qty,
                        FQty = x.FreeQty
                    }
                    ).ToList();
                    foreach (DeliveryNoteDTL deliveryNoteDTL in bindDeliveryNoteDTL.List)
                    {
                        if (deliveryNoteDTL.FK_ProductID != null && deliveryNoteDTL.SalesDTLID == null)
                        {
                            SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.DeliveryNote);
                        }
                    }
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (DeliveryNoteAdjustment adjustmentDtl in entDeliveryNoteAdjustments)
                {
                        adjustmentDtl.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.DeliveryNoteAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.DeliveryNoteAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (DeliveryNoteAnalysisDTL anlysisdtl in entDeliveryNoteAnalysisDTLs)
                {
                    anlysisdtl.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.DeliveryNoteAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.DeliveryNoteAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.DeliveryNote, entDeliveryNoteHDR.id);
                }
                #endregion
                db.SaveChanges();
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
                    aniHelper.RevertPreviousQty(ref db, iContextID, entDeliveryNoteHDR.id, ENMVMTTransactionType.DeliveryNote);
                    foreach (var deletedItem in deletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entDeliveryNoteHDR.id, deletedItem.id, ENMVMTTransactionType.DeliveryNote);
                    }
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.DeliveryNote, entDeliveryNoteHDR.id);
                int i = 1;
                foreach (DeliveryNoteDTL deliveryNoteDTL in bindDeliveryNoteDTL.List)
                {
                    if (deliveryNoteDTL.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)deliveryNoteDTL;
						aniHelper.CreateNewBarcode(i, ref db, entDeliveryNoteHDR, inventoryDtl, ENMVMTTransactionType.DeliveryNote);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion
                db = atContext.CreateContext();
                #region Adding or Updating Order Mappings
                entOrderDeliveryNoteMappingsOld = db.OrderDeliveryNoteMappings
                 .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                // Deleting Old Mappings
                foreach (OrderDeliveryNoteMapping mapp in entOrderDeliveryNoteMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (DeliveryNoteDTL deliveryNoteDTL in bindDeliveryNoteDTL.List)
                {
                    if (deliveryNoteDTL.FK_ProductID != null && deliveryNoteDTL.SalesOrderDTLID != null)
                    {

                        OrderDeliveryNoteMapping NewMapp = new OrderDeliveryNoteMapping();
                        NewMapp.FK_SalesOrderHDRID = deliveryNoteDTL.SalesOrderHDRID;
                        NewMapp.FK_SalesOrderDTLID = deliveryNoteDTL.SalesOrderDTLID;
                        NewMapp.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                        NewMapp.FK_DeliveryNoteDTLID = deliveryNoteDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.OrderDeliveryNoteMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                #region Adding or Updating Estimation Mapping
                entEstimationDeliveryNoteMappingsOld = db.EstimationDeliveryNoteMappings
                 .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                // Deleting Old Mappings
                foreach (EstimationDeliveryNoteMapping mapp in entEstimationDeliveryNoteMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (DeliveryNoteDTL deliveryNoteDTL in bindDeliveryNoteDTL.List)
                {
                    if (deliveryNoteDTL.FK_ProductID != null && deliveryNoteDTL.SalesEstimationDTLID != null)
                    {
                        EstimationDeliveryNoteMapping NewMapp = new EstimationDeliveryNoteMapping();
                        NewMapp.FK_SalesEstimationHDRID = deliveryNoteDTL.SalesEstimationHDRID;
                        NewMapp.FK_SalesEstimationDTLID = deliveryNoteDTL.SalesEstimationDTLID;
                        NewMapp.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                        NewMapp.FK_DeliveryNoteDTLID = deliveryNoteDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.EstimationDeliveryNoteMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                #region Adding or Updating Purchase DeliveryNote Mapping
                entSalesDeliveryNoteMappingOld = db.SalesDeliveryNoteMappings
                 .Where(x => x.FK_DeliveryNoteHDRID == entDeliveryNoteHDR.id).ToList();
                // Deleting Old Mappings
                foreach (SalesDeliveryNoteMapping mapp in entSalesDeliveryNoteMappingOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (DeliveryNoteDTL deliveryNoteDTL in bindDeliveryNoteDTL.List)
                {
                    if (deliveryNoteDTL.FK_ProductID != null && deliveryNoteDTL.SalesDTLID != null)
                    {
                        SalesDeliveryNoteMapping NewMapp = new SalesDeliveryNoteMapping();
                        NewMapp.FK_SalesHDRID = deliveryNoteDTL.SalesHDRID;
                        NewMapp.FK_SalesDTLID = deliveryNoteDTL.SalesDTLID;
                        NewMapp.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                        NewMapp.FK_DeliveryNoteDTLID = deliveryNoteDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.SalesDeliveryNoteMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                db.SaveChanges(); // Save Changes For Mappings
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (GlobalFunctions.blnDataTransfer) { GlobalFunctions.AddToDataTransfer("DN"); }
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
					if(updEx.InnerException.Message.Contains("UC_DeliveryNoteVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbSalesType.SelectedValue.ToInt32();
                            DeliveryNoteHDR _sales = db.DeliveryNoteHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType =(int)ENMVMTTransactionType.DeliveryNote;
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
		private void DeliveryNoteView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
			ApplyLoginUserSettings();
		}

		private bool DeliveryNoteView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entDeliveryNoteHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.DeliveryNote, dtVoucherDate.Value, entDeliveryNoteHDR.id))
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
                            ANICommon.ShowSerialNumbers(getCurrent(), entDeliveryNoteHDR.id, ENMVMTTransactionType.DeliveryNote);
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
                int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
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
                    int SelectedProductRateID;
                    SelectedProductRateID = frm.SelectedProductRateID;
                    if (SelectedProductRateID != 0)
                    {
                        FillBarcodeDetails(SelectedProductRateID.ToString());
                        int index = dgDetails.SelectedCells[0].OwningRow.Index;
                        dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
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
                                (_invDtl as DeliveryNoteDTL).FK_DepoBranchID = frm.SelectedDepotID;
                            }
                            else
                            {
                                (_invDtl as DeliveryNoteDTL).FK_DepoBranchID = null;
                            }
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Product.Name];
                            if (blnExpression && _invDtl.FK_UnitID != null)
                            {
                                DeliveryNoteDTL dTL = _invDtl as DeliveryNoteDTL;
                                if (dTL.ExpressionValues == null) dTL.ExpressionValues = new List<ExpressionValueDTL>();
                                dTL.QtyExpression = ANICommon.ShowExpression(db, dTL.FK_UnitID, dTL.ExpressionValues, sQtyFormat);
                                ANICommon.ApplyExpression(dTL, dTL.QtyExpression);
                            }
                            SelectProductDetails();
                            ANICommon.ShowSerialNumbers(getCurrent(), entDeliveryNoteHDR.id, ENMVMTTransactionType.DeliveryNote);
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
                
                DeliveryNoteDTL pdtl = getCurrent();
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
                DeliveryNoteDTL pdtl = getCurrent();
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
                ShowPurchaseHistory(e);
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
                pnlPurchaseHistory.Visible = false;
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
                DeliveryNoteDTL dTL = getCurrent();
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
                    entDeliveryNoteDTLs.Insert(dgDetails.CurrentRow.Index, new DeliveryNoteDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            //DeliveryNoteDTL pdtl = (DeliveryNoteDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }
            entDeliveryNoteHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString().ToInt32();
            frmDeliveryNoteAdditional frm = new frmDeliveryNoteAdditional(entDeliveryNoteHDR,entStateCodes);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            DeliveryNoteAdjustmentView frm = new DeliveryNoteAdjustmentView(entDeliveryNoteAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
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
            foreach (DeliveryNoteDTL dtl in entDeliveryNoteDTLs)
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
                frmDeliveryNoteAnalysis frm = new frmDeliveryNoteAnalysis(entDeliveryNoteAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
                        printInvoice.SetPrintFormat("Delivery Note", cmbSalesType.SelectedValue.ToString().ToInt32());
                        break;
                    case Keys.F5:
                        GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory,!GlobalFunctions.blnSalesHistory);
                        GlobalFunctions.blnSalesHistory = !GlobalFunctions.blnSalesHistory;
                        atNotify.Visible = true;
                        atNotify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        atNotify.BalloonTipText = MessageKeys.MsgDeliveryNoteHistory + (GlobalFunctions.blnSalesHistory ? "Enabled" : "Disabled");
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
                            if (atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                foreach (IInventoryDTL invDtl in entDeliveryNoteDTLs)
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
                        ANICommon.ShowSerialNumbers(getCurrent(),entDeliveryNoteHDR.id, ENMVMTTransactionType.DeliveryNote);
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
                    btnNewDoctor_Click(sender, e);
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
            //frm.lblHeading.Text = "Sales Man";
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
            //frm.lblHeading.Text = "Doctor";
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
                    cmbDepo.Focus();
                }
            }
        }
        private void btnAgainstPE_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }

            EstimationDeliveryNoteMappingView frm = new EstimationDeliveryNoteMappingView(entDeliveryNoteHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldEstMappHDR, dtOldEstMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromSE(frm.dtMappDTL, frm.dtMappHDR);
                dtOldEstMappHDR = frm.dtMappHDR;
                dtOldEstMappDTL = frm.dtMappDTL;
            }
        }
        private void btnPI_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }

            SalesDRMappingView frm = new SalesDRMappingView(entDeliveryNoteHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldSalesMappHDR, dtOldSalesMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromSI(frm.dtMappDTL, frm.dtMappHDR);
                dtOldSalesMappHDR = frm.dtMappHDR;
                dtOldSalesMappDTL = frm.dtMappDTL;
            }
        }
        private void btnAgainstPO_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
                return;
            }

            OrderDeliveryNoteMappingView frm = new OrderDeliveryNoteMappingView(entDeliveryNoteHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldOrdMappHDR, dtOldOrdMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromSO(frm.dtMappDTL, frm.dtMappHDR);
                dtOldOrdMappHDR = frm.dtMappHDR;
                dtOldOrdMappDTL = frm.dtMappDTL;
            }
        }
        #endregion
        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entDeliveryNoteHDR.Cancelled.toBool())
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

       
        #region CallingFrom SO
        private void FillFromSO(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, isalesOrderHdrID;

            List<DataRow> salesOrderList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = salesOrderList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                isalesOrderHdrID = salesOrderList[0]["hdrid"].ToString().ToInt32();
                SalesOrderHDR hdr = db.SalesOrderHDRs.Where(x => x.id == isalesOrderHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entDeliveryNoteHDR.DocThru = hdr.DocThru;
                entDeliveryNoteHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entDeliveryNoteHDR.Mode = hdr.Mode;
                entDeliveryNoteHDR.Note1 = hdr.Note1;
                entDeliveryNoteHDR.Note2 = hdr.Note2;
                entDeliveryNoteHDR.Note3 = hdr.Note3;
                entDeliveryNoteHDR.Note4 = hdr.Note4;
                entDeliveryNoteHDR.Note5 = hdr.Note5;
                entDeliveryNoteHDR.Transport = hdr.Transport;
                entDeliveryNoteHDR.Cases = hdr.Cases;
                entDeliveryNoteHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entDeliveryNoteHDR.RRMRNO = hdr.RRMRNO;

                entDeliveryNoteHDR.Remarks = hdr.Remarks;
                entDeliveryNoteHDR.DeliveryDate = hdr.DeliveryDate;
                entDeliveryNoteHDR.FK_StateCode = hdr.FK_StateCode;
                entDeliveryNoteHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entDeliveryNoteHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entDeliveryNoteHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entDeliveryNoteHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entDeliveryNoteHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entDeliveryNoteHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entDeliveryNoteHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesOrderAdjustment> entSalesOrderAdjustments = db.SalesOrderAdjustments.Where(x => x.FK_SalesOrderHDRID == isalesOrderHdrID).ToList();
                entDeliveryNoteAdjustments.Clear();
                foreach (SalesOrderAdjustment adj in entSalesOrderAdjustments)
                {
                    DeliveryNoteAdjustment dnAdj = new DeliveryNoteAdjustment();
                    CopyData(adj, dnAdj);
                    dnAdj.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    entDeliveryNoteAdjustments.Add(dnAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesOrderAnalysisDTL> entSalesOrderAnalysis = db.SalesOrderAnalysisDTLs.Where(x => x.FK_SalesOrderHDRID == isalesOrderHdrID).ToList();
                entDeliveryNoteAnalysisDTLs.Clear();
                foreach (SalesOrderAnalysisDTL analysis in entSalesOrderAnalysis)
                {
                    DeliveryNoteAnalysisDTL dnAnalysis = new DeliveryNoteAnalysisDTL();
                    CopyData(analysis, dnAnalysis);
                    dnAnalysis.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    entDeliveryNoteAnalysisDTLs.Add(dnAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entDeliveryNoteDTLs.Clear();
            foreach (DataRow drow in salesOrderList)
            {
                if (drow["CurrentOrderQty"].ToString().ToDecimal() == 0 && drow["CurrentOrderFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesOrderDTL Orderdtl = db.SalesOrderDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = Orderdtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                DeliveryNoteDTL deliveryNoteDtl = new DeliveryNoteDTL();
                deliveryNoteDtl.FK_ProductID = Orderdtl.FK_ProductID;
                deliveryNoteDtl.SalesOrderHDRID = Orderdtl.FK_SalesOrderHDRID;
                deliveryNoteDtl.SalesOrderDTLID = Orderdtl.id;
                deliveryNoteDtl.ProductCode = p.Code;
                deliveryNoteDtl.ProductName = p.Name;
                deliveryNoteDtl.ItemNote = Orderdtl.ItemNote;
                deliveryNoteDtl.FK_BatchID = Orderdtl.FK_BatchID;
                deliveryNoteDtl.FK_UnitID = Orderdtl.FK_UnitID;
                deliveryNoteDtl.FK_RateID = Orderdtl.FK_RateID;
                deliveryNoteDtl.UserType1 = Orderdtl.UserType1;
                deliveryNoteDtl.UserType2 = Orderdtl.UserType2;
                deliveryNoteDtl.UserType3 = Orderdtl.UserType3;
                deliveryNoteDtl.UserType4 = Orderdtl.UserType4;
                deliveryNoteDtl.Rate = Orderdtl.Rate;
                deliveryNoteDtl.Qty = drow["CurrentOrderQty"].ToString().ToDecimal();
                deliveryNoteDtl.Amount = Orderdtl.Amount;
                deliveryNoteDtl.SlabDiscountPerc = Orderdtl.SlabDiscountPerc;
                deliveryNoteDtl.SlabDiscount = Orderdtl.SlabDiscount;
                deliveryNoteDtl.AddnlDiscount = Orderdtl.AddnlDiscount;
                deliveryNoteDtl.TaxableAmount = Orderdtl.TaxableAmount;
                deliveryNoteDtl.CGSTPerc = Orderdtl.CGSTPerc;
                deliveryNoteDtl.CGSTAmount = Orderdtl.CGSTAmount;
                deliveryNoteDtl.SGSTPerc = Orderdtl.SGSTPerc;
                deliveryNoteDtl.SGSTAmount = Orderdtl.SGSTAmount;
                deliveryNoteDtl.IGSTPerc = Orderdtl.IGSTPerc;
                deliveryNoteDtl.IGSTAmount = Orderdtl.IGSTAmount;
                deliveryNoteDtl.VATPerc = Orderdtl.VATPerc;
                deliveryNoteDtl.VATAmount = Orderdtl.VATAmount;
                deliveryNoteDtl.ExcisePerc = Orderdtl.ExcisePerc;
                deliveryNoteDtl.ExciseAmount = Orderdtl.ExciseAmount;
                deliveryNoteDtl.Tax1Perc = Orderdtl.Tax1Perc;
                deliveryNoteDtl.Tax1Amount = Orderdtl.Tax1Amount;
                deliveryNoteDtl.Tax2Perc = Orderdtl.Tax2Perc;
                deliveryNoteDtl.Tax2Amount = Orderdtl.Tax2Amount;
                deliveryNoteDtl.Tax3Perc = Orderdtl.Tax3Perc;
                deliveryNoteDtl.Tax3Amount = Orderdtl.Tax3Amount;
                deliveryNoteDtl.AddnlTaxPerc = Orderdtl.AddnlTaxPerc;
                deliveryNoteDtl.AddnlTaxAmount = Orderdtl.AddnlTaxAmount;
                deliveryNoteDtl.InclusiveRate = Orderdtl.InclusiveRate;
                deliveryNoteDtl.NetAmount = Orderdtl.NetAmount;
            //    deliveryNoteDtl.FK_ProductRateID = Orderdtl.FK_ProductRateID;
                deliveryNoteDtl.DiscountPerc = Orderdtl.DiscountPerc;
                deliveryNoteDtl.SpcialDiscount = Orderdtl.SpcialDiscount;
                deliveryNoteDtl.AddnlDiscPerc = Orderdtl.AddnlDiscPerc;
                deliveryNoteDtl.FreeQty = drow["CurrentOrderFreeQty"].ToString().ToDecimal();
                deliveryNoteDtl.FK_TAX1SlabID = Orderdtl.FK_TAX1SlabID;
                deliveryNoteDtl.FK_TAX2SlabID = Orderdtl.FK_TAX2SlabID;
                deliveryNoteDtl.FK_TAX3SlabID = Orderdtl.FK_TAX3SlabID;
                deliveryNoteDtl.FK_AddnlTaxSlabID = Orderdtl.FK_AddnlTaxSlabID;
                deliveryNoteDtl.FK_VATSlabID = Orderdtl.FK_VATSlabID;
                deliveryNoteDtl.FK_DiscountSlabID = Orderdtl.FK_DiscountSlabID;
                deliveryNoteDtl.FK_ExciseSlabID = Orderdtl.FK_ExciseSlabID;
                deliveryNoteDtl.FK_GSTSlabID = Orderdtl.FK_GSTSlabID;
                deliveryNoteDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesOrder, deliveryNoteDtl.FK_ProductID, deliveryNoteDtl.SalesOrderHDRID, deliveryNoteDtl.SalesOrderDTLID);
                deliveryNoteDtl.AddnlAmount = Orderdtl.AddnlAmount;
                deliveryNoteDtl.InclAddnlAmount = Orderdtl.InclAddnlAmount;
                if (blnExpression)
                {
                    deliveryNoteDtl.QtyExpression = Orderdtl.QtyExpression;
                    deliveryNoteDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.SalesOrder, Orderdtl.id);
                }
                entDeliveryNoteDTLs.Add(deliveryNoteDtl);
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
        #endregion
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
                entDeliveryNoteHDR.DocThru = hdr.DocThru;
                entDeliveryNoteHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entDeliveryNoteHDR.Mode = hdr.Mode;
                entDeliveryNoteHDR.Note1 = hdr.Note1;
                entDeliveryNoteHDR.Note2 = hdr.Note2;
                entDeliveryNoteHDR.Note3 = hdr.Note3;
                entDeliveryNoteHDR.Note4 = hdr.Note4;
                entDeliveryNoteHDR.Note5 = hdr.Note5;

                entDeliveryNoteHDR.Transport = hdr.Transport;
                entDeliveryNoteHDR.Cases = hdr.Cases;
                entDeliveryNoteHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entDeliveryNoteHDR.RRMRNO = hdr.RRMRNO;

                entDeliveryNoteHDR.Remarks = hdr.Remarks;
                entDeliveryNoteHDR.DeliveryDate = hdr.DeliveryDate;
                entDeliveryNoteHDR.FK_StateCode = hdr.FK_StateCode;
                entDeliveryNoteHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entDeliveryNoteHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entDeliveryNoteHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entDeliveryNoteHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entDeliveryNoteHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entDeliveryNoteHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entDeliveryNoteHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesEstimationAdjustment> entSalesEstimationAdjustments = db.SalesEstimationAdjustments.Where(x => x.FK_SalesEstimationHDRID == isalesEstimationHdrID).ToList();
                entDeliveryNoteAdjustments.Clear();
                foreach (SalesEstimationAdjustment adj in entSalesEstimationAdjustments)
                {
                    DeliveryNoteAdjustment piAdj = new DeliveryNoteAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    entDeliveryNoteAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysis = db.SalesEstimationAnalysisDTLs.Where(x => x.FK_SalesEstimationHDRID == isalesEstimationHdrID).ToList();
                entDeliveryNoteAnalysisDTLs.Clear();
                foreach (SalesEstimationAnalysisDTL analysis in entSalesEstimationAnalysis)
                {
                    DeliveryNoteAnalysisDTL piAnalysis = new DeliveryNoteAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    entDeliveryNoteAnalysisDTLs.Add(piAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entDeliveryNoteDTLs.Clear();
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
                DeliveryNoteDTL materialReceiptDtl = new DeliveryNoteDTL();
                materialReceiptDtl.FK_ProductID = Estimationdtl.FK_ProductID;
                materialReceiptDtl.SalesEstimationHDRID = Estimationdtl.FK_SalesEstimationHDRID;
                materialReceiptDtl.SalesEstimationDTLID = Estimationdtl.id;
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
                materialReceiptDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.SalesEstimation, materialReceiptDtl.FK_ProductID, materialReceiptDtl.SalesEstimationHDRID, materialReceiptDtl.SalesEstimationDTLID);
                materialReceiptDtl.AddnlAmount = Estimationdtl.AddnlAmount;
                materialReceiptDtl.InclAddnlAmount = Estimationdtl.InclAddnlAmount;
                if (blnExpression)
                {
                    materialReceiptDtl.QtyExpression = Estimationdtl.QtyExpression;
                    materialReceiptDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.SalesEstimation, Estimationdtl.id);
                }
                entDeliveryNoteDTLs.Add(materialReceiptDtl);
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

        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            if (entDeliveryNoteHDR != null && GlobalFunctions.blnUseNote5forHijriDate)
            {
                entDeliveryNoteHDR.Note5 = ANIHelper.ConvertDateCalendar(dtVoucherDate.Value, "Hijri", "en-US");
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

        private void usrPartyDetails_Load(object sender, EventArgs e)
        {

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

                if (col_Depot.Visible && entDeliveryNoteDTLs.Count(x => x.FK_DepoBranchID != null) > 0)
                {
                    if (atMessageBox.Show("Update Depot in Grid", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        foreach (DeliveryNoteDTL item in entDeliveryNoteDTLs)
                        {
                            item.FK_DepoBranchID = cmbDepo.SelectedValue == null ? null : (int?)cmbDepo.SelectedValue;
                        }
                    }
                }
            }
        }
        #endregion

        #region CallingFrom SI
        private void FillFromSI(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iProductID, isalesHdrID;

            List<DataRow> salesList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = salesList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                isalesHdrID = salesList[0]["hdrid"].ToString().ToInt32();
                SalesHDR hdr = db.SalesHDRs.Where(x => x.id == isalesHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entDeliveryNoteHDR.DocThru = hdr.DocThru;
                entDeliveryNoteHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepo.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_SalesAccountID;
                cmbSalesType.SelectedValue = hdr.FK_SalesType;
                cmbAgent.SelectedValue = hdr.FK_AgentID == null ? 0 : hdr.FK_AgentID;
                entDeliveryNoteHDR.Mode = hdr.Mode;
                entDeliveryNoteHDR.Note1 = hdr.Note1;
                entDeliveryNoteHDR.Note2 = hdr.Note2;
                entDeliveryNoteHDR.Note3 = hdr.Note3;
                entDeliveryNoteHDR.Note4 = hdr.Note4;
                entDeliveryNoteHDR.Note5 = hdr.Note5;
                entDeliveryNoteHDR.Transport = hdr.Transport;
                entDeliveryNoteHDR.Cases = hdr.Cases;
                entDeliveryNoteHDR.Notes = hdr.Notes;
                txtMobile.Text = hdr.MobileNumber;
                txtCardNo.Text = hdr.CardNumber;
                txtPartyName.Text = hdr.PartysName;
                entDeliveryNoteHDR.RRMRNO = hdr.RRMRNO;

                entDeliveryNoteHDR.Remarks = hdr.Remarks;
                entDeliveryNoteHDR.DeliveryDate = hdr.DeliveryDate;
                entDeliveryNoteHDR.FK_StateCode = hdr.FK_StateCode;
                entDeliveryNoteHDR.ShippingContactPerson = hdr.ShippingContactPerson;
                entDeliveryNoteHDR.ShippingAddress1 = hdr.ShippingAddress1;
                entDeliveryNoteHDR.ShippingAddress2 = hdr.ShippingAddress2;
                entDeliveryNoteHDR.ShippingAddress3 = hdr.ShippingAddress3;
                entDeliveryNoteHDR.FK_MVCountryID = hdr.FK_MVCountryID;
                entDeliveryNoteHDR.ShippingPhoneNumber = hdr.ShippingPhoneNumber;
                entDeliveryNoteHDR.ShippingRemarks = hdr.ShippingRemarks;

                #region Copying Adjustment
                List<SalesAdjustment> entSalesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == isalesHdrID).ToList();
                entDeliveryNoteAdjustments.Clear();
                foreach (SalesAdjustment adj in entSalesAdjustments)
                {
                    DeliveryNoteAdjustment mrAdj = new DeliveryNoteAdjustment();
                    CopyData(adj, mrAdj);
                    mrAdj.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    entDeliveryNoteAdjustments.Add(mrAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<SalesAnalysisDTL> entSalesAnalysis = db.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == isalesHdrID).ToList();
                entDeliveryNoteAnalysisDTLs.Clear();
                foreach (SalesAnalysisDTL analysis in entSalesAnalysis)
                {
                    DeliveryNoteAnalysisDTL mrAnalysis = new DeliveryNoteAnalysisDTL();
                    CopyData(analysis, mrAnalysis);
                    mrAnalysis.FK_DeliveryNoteHDRID = entDeliveryNoteHDR.id;
                    entDeliveryNoteAnalysisDTLs.Add(mrAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entDeliveryNoteDTLs.Clear();
            foreach (DataRow drow in salesList)
            {
                if (drow["CurrentQty"].ToString().ToDecimal() == 0 && drow["CurrentFreeQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                SalesDTL salesDtl = db.SalesDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iProductID = salesDtl.FK_ProductID.toInt32();
                Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
                DeliveryNoteDTL deliveryNoteDtl = new DeliveryNoteDTL();
                deliveryNoteDtl.FK_ProductID = salesDtl.FK_ProductID;
                deliveryNoteDtl.SalesHDRID = salesDtl.FK_SalesHDRID;
                deliveryNoteDtl.SalesDTLID = salesDtl.id;
                deliveryNoteDtl.ProductCode = p.Code;
                deliveryNoteDtl.ProductName = p.Name;
                deliveryNoteDtl.ItemNote = salesDtl.ItemNote;
                deliveryNoteDtl.FK_BatchID = salesDtl.FK_BatchID;
                deliveryNoteDtl.FK_UnitID = salesDtl.FK_UnitID;
                deliveryNoteDtl.FK_RateID = salesDtl.FK_RateID;
                deliveryNoteDtl.UserType1 = salesDtl.UserType1;
                deliveryNoteDtl.UserType2 = salesDtl.UserType2;
                deliveryNoteDtl.UserType3 = salesDtl.UserType3;
                deliveryNoteDtl.UserType4 = salesDtl.UserType4;
                deliveryNoteDtl.FK_DepoBranchID = salesDtl.FK_DepoBranchID;
                deliveryNoteDtl.Rate = salesDtl.Rate;
                deliveryNoteDtl.Qty = drow["CurrentQty"].ToString().ToDecimal();
                deliveryNoteDtl.Amount = salesDtl.Amount;
                deliveryNoteDtl.SlabDiscountPerc = salesDtl.SlabDiscountPerc;
                deliveryNoteDtl.SlabDiscount = salesDtl.SlabDiscount;
                deliveryNoteDtl.AddnlDiscount = salesDtl.AddnlDiscount;
                deliveryNoteDtl.TaxableAmount = salesDtl.TaxableAmount;
                deliveryNoteDtl.CGSTPerc = salesDtl.CGSTPerc;
                deliveryNoteDtl.CGSTAmount = salesDtl.CGSTAmount;
                deliveryNoteDtl.SGSTPerc = salesDtl.SGSTPerc;
                deliveryNoteDtl.SGSTAmount = salesDtl.SGSTAmount;
                deliveryNoteDtl.IGSTPerc = salesDtl.IGSTPerc;
                deliveryNoteDtl.IGSTAmount = salesDtl.IGSTAmount;
                deliveryNoteDtl.VATPerc = salesDtl.VATPerc;
                deliveryNoteDtl.VATAmount = salesDtl.VATAmount;
                deliveryNoteDtl.ExcisePerc = salesDtl.ExcisePerc;
                deliveryNoteDtl.ExciseAmount = salesDtl.ExciseAmount;
                deliveryNoteDtl.Tax1Perc = salesDtl.Tax1Perc;
                deliveryNoteDtl.Tax1Amount = salesDtl.Tax1Amount;
                deliveryNoteDtl.Tax2Perc = salesDtl.Tax2Perc;
                deliveryNoteDtl.Tax2Amount = salesDtl.Tax2Amount;
                deliveryNoteDtl.Tax3Perc = salesDtl.Tax3Perc;
                deliveryNoteDtl.Tax3Amount = salesDtl.Tax3Amount;
                deliveryNoteDtl.AddnlTaxPerc = salesDtl.AddnlTaxPerc;
                deliveryNoteDtl.AddnlTaxAmount = salesDtl.AddnlTaxAmount;
                deliveryNoteDtl.InclusiveRate = salesDtl.InclusiveRate;
                deliveryNoteDtl.NetAmount = salesDtl.NetAmount;
              //  deliveryNoteDtl.FK_ProductRateID = salesDtl.FK_ProductRateID;
                deliveryNoteDtl.DiscountPerc = salesDtl.DiscountPerc;
                deliveryNoteDtl.SpcialDiscount = salesDtl.SpcialDiscount;
                deliveryNoteDtl.AddnlDiscPerc = salesDtl.AddnlDiscPerc;
                deliveryNoteDtl.FreeQty = drow["CurrentFreeQty"].ToString().ToDecimal();
                deliveryNoteDtl.FK_TAX1SlabID = salesDtl.FK_TAX1SlabID;
                deliveryNoteDtl.FK_TAX2SlabID = salesDtl.FK_TAX2SlabID;
                deliveryNoteDtl.FK_TAX3SlabID = salesDtl.FK_TAX3SlabID;
                deliveryNoteDtl.FK_AddnlTaxSlabID = salesDtl.FK_AddnlTaxSlabID;
                deliveryNoteDtl.FK_VATSlabID = salesDtl.FK_VATSlabID;
                deliveryNoteDtl.FK_DiscountSlabID = salesDtl.FK_DiscountSlabID;
                deliveryNoteDtl.FK_ExciseSlabID = salesDtl.FK_ExciseSlabID;
                deliveryNoteDtl.FK_GSTSlabID = salesDtl.FK_GSTSlabID;
                deliveryNoteDtl.AddnlAmount = salesDtl.AddnlAmount;
                deliveryNoteDtl.InclAddnlAmount = salesDtl.InclAddnlAmount;
                deliveryNoteDtl.SerialNumbers = SerialHelper.GetSerialNos(ENMVMTTransactionType.Sales, deliveryNoteDtl.FK_ProductID, deliveryNoteDtl.SalesHDRID, deliveryNoteDtl.SalesDTLID);
                if (blnExpression)
                {
                    deliveryNoteDtl.QtyExpression = salesDtl.QtyExpression;
                    deliveryNoteDtl.ExpressionValues = ANICommon.FillExpression(db, ENMVMTTransactionType.Sales, salesDtl.id);
                }
                entDeliveryNoteDTLs.Add(deliveryNoteDtl);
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

        private bool DeliveryNoteView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingSales)
            {
                PrintClick();
            }
            initEntities();
            return true;
        }

        private void pnlHeader2_Paint(object sender, PaintEventArgs e)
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
