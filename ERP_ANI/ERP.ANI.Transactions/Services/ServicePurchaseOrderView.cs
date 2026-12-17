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
namespace atACC.ANI.Transactions
{
    public partial class ServicePurchaseOrderView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Service> entServices;
        List<ServicePurchaseOrderDTL> entServicePurchaseOrderDTLs;
        List<ServicePurchaseOrderDTL> entOldServicePurchaseOrderDTLs;
        List<ServicePurchaseOrderAdjustment> entServicePurchaseOrderAdjustments;
        List<ServicePurchaseOrderAdjustment> entOldServicePurchaseOrderAdjustments;
        List<ServicePurchaseOrderAnalysisDTL> entServicePurchaseOrderAnalysisDTLs;
        List<ServicePurchaseOrderAnalysisDTL> entOldServicePurchaseOrderAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entPurchaseType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        ServicePurchaseOrderHDR entServicePurchaseOrderHDR;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entPurchaseAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        VoucherHDR entVoucherHdr;
        atLocalSettings localSett;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultServicePurchaseAccount;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        bool blnSanctioningRequired = false;
		string sKeyChar = "";
        #endregion

        #region SlabCalculations
        #region AdditionalDiscount Calculations
        private void CalculateAdditionalDiscountPercentage()
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entServicePurchaseOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServicePurchaseOrderDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entServicePurchaseOrderDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entServicePurchaseOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServicePurchaseOrderDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entServicePurchaseOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServicePurchaseOrderDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else
            {
                lblGross.Value = entServicePurchaseOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

                if (lblGross.Value > 0 && txtAddDiscAmount.Value > 0)
                {
                    txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / lblGross.Value), NumberFormat.Substring(1, 1).ToInt32());
                }
                else
                {
                    txtAddDiscPerc.Value =0m;
                }
               
            }
            
        }
        private void SplitAdditionalDiscount(bool blnFromPercentage)
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                //ServicePurchaseOrderDTL.AddnlDiscount = (ServicePurchaseOrderDTL.GrossAmount - (ServicePurchaseOrderDTL.SlabDiscount + ServicePurchaseOrderDTL.SpcialDiscount)) * ServicePurchaseOrderDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServicePurchaseOrderDTL.AddnlDiscount = (ServicePurchaseOrderDTL.GrossAmount - ServicePurchaseOrderDTL.SlabDiscount) * ServicePurchaseOrderDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServicePurchaseOrderDTL.AddnlDiscount = (ServicePurchaseOrderDTL.GrossAmount - ServicePurchaseOrderDTL.SpcialDiscount) * ServicePurchaseOrderDTL.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);   
            }
			CalcGrand(blnFromPercentage);
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (entServicePurchaseOrderDTLs.Count <= 0) { return; }
            lblGross.Value = entServicePurchaseOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (ServicePurchaseOrderDTL ServicePurchaseOrderDTL in entServicePurchaseOrderDTLs)
            {
                if (ServicePurchaseOrderDTL.FK_ServiceID != null)
                {
                    ServicePurchaseOrderDTL.GrossAmount = (ServicePurchaseOrderDTL.Qty * ServicePurchaseOrderDTL.Rate).ToDecimal();
                    ServicePurchaseOrderDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    ServicePurchaseOrderDTL.AddnlDiscount = ServicePurchaseOrderDTL.GrossAmount * ServicePurchaseOrderDTL.AddnlDiscPerc / 100;
                    ServicePurchaseOrderDTL.AddnlDiscount = Math2.Round(ServicePurchaseOrderDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    ServiceTaxCalculations(ServicePurchaseOrderDTL);
                }
            }
            dgDetails.Refresh();
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = entServicePurchaseOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                ServicePurchaseOrderDTL pdtl = entServicePurchaseOrderDTLs.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
				ServiceTaxCalculations(pdtl, null, false);
                dgDetails.Refresh();
            }
            else
            {
                txtAddDiscAmount.Value = entServicePurchaseOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
            }
        }
        #endregion
		private void ServiceTaxCalculations(ServicePurchaseOrderDTL ServicePurchaseOrderDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
		{
			aniHelper.ServiceTaxCalculations(ServicePurchaseOrderDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.ServicePurchaseInvoice, cell, cmbPurchaseType.SelectedValue.ToInt32(), blnUpdateAddDiscAmount);
		}

        #endregion

        #region Constructor
        public ServicePurchaseOrderView()
        {
            InitializeComponent();
            dgDetails.sGridID = "43786C83-1C01-4517-B40A-E7E7BFDCD2EC";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            iContextID = (int)EnContextID.ANI_ServicePurchaseOrderView;
            bindServicePurchaseOrderDTL.AddingNew += new AddingNewEventHandler(bindServicePurchaseOrderDTL_AddingNew);
            localSett = new atLocalSettings();
        }
        void bindServicePurchaseOrderDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindServicePurchaseOrderDTL.Count)
            {
                bindServicePurchaseOrderDTL.RemoveAt(bindServicePurchaseOrderDTL.Count - 1);
            }

        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServicePurchaseOrderHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                 .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.ServicePurchaseOrderHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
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
        public override void ReLoadData(int ServicePurchaseOrderHDRID)
        {
                db = atContext.CreateContext();
                
                entServicePurchaseOrderHDR = db.ServicePurchaseOrderHDRs.Where(x => x.id == ServicePurchaseOrderHDRID).SingleOrDefault();
            if (entServicePurchaseOrderHDR != null)
            {
                #region Add Inactive Accounts
                #region Supplier
                if (entCashorParty.Where(x => x.id == entServicePurchaseOrderHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entServicePurchaseOrderHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region PurchaseAccount
                if (entPurchaseAccounts.Where(x => x.id == entServicePurchaseOrderHDR.FK_ServicePurchaseAccountID).ToList().Count == 0)
                {
                    AccountLedger _PurchaseAcc = new AccountLedger();
                    _PurchaseAcc = db.AccountLedgers.Where(x => x.id == entServicePurchaseOrderHDR.FK_ServicePurchaseAccountID).SingleOrDefault();
                    entPurchaseAccounts.Add(_PurchaseAcc);
                    objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entServicePurchaseOrderHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entServicePurchaseOrderHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                }
                #endregion
                #endregion
                txtVoucherNo.Text = entServicePurchaseOrderHDR.VoucherNo;
                dtVoucherDate.Value = entServicePurchaseOrderHDR.VoucherDate.Value;
                txtRemarks.Text = entServicePurchaseOrderHDR.Remarks;
                cmbDepot.SelectedValue = entServicePurchaseOrderHDR.FK_DepoBranchID.toInt32();
                txtAdnlRoundoff.Value = entServicePurchaseOrderHDR.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entServicePurchaseOrderHDR.FK_CashAccountID.toInt32();
                cmbPurchaseAccount.SelectedValue = entServicePurchaseOrderHDR.FK_ServicePurchaseAccountID.toInt32();
                cmbCurrency.SelectedValue = entServicePurchaseOrderHDR.FK_CurrencyHdrID.toInt32();
                cmbPurchaseType.SelectedValue = entServicePurchaseOrderHDR.FK_ServicePurchaseType.toInt32();
                dtPartyVoucherDate.Value = entServicePurchaseOrderHDR.PartyVoucherDate.ToDateTime();
                if (!entServicePurchaseOrderHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entServicePurchaseOrderHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entServicePurchaseOrderHDR.ExRate.ToDecimal();
                txtDueDays.Value = entServicePurchaseOrderHDR.DueDays.ToDecimal();
                txtPartyName.Text = entServicePurchaseOrderHDR.PartysName;
                txtPartyVno.Text = entServicePurchaseOrderHDR.PartysVno;
                txtRemarks.Text = entServicePurchaseOrderHDR.Remarks;
                txtAddDiscAmount.Value = entServicePurchaseOrderHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entServicePurchaseOrderHDR.AddnlDiscountPerc.ToDecimal();
                
                var CurrentDtl = (from pdtl in db.ServicePurchaseOrderDTLs
                                  join prd in db.Services on pdtl.FK_ServiceID equals prd.id
                                  where pdtl.FK_ServicePurchaseOrderHDRID == entServicePurchaseOrderHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ServiceCode = x.prd.ServiceCode;
                    x.pdtl.ServiceName = x.prd.ServiceName;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                });
                entServicePurchaseOrderDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldServicePurchaseOrderDTLs = new List<ServicePurchaseOrderDTL>(entServicePurchaseOrderDTLs);
                entServicePurchaseOrderAdjustments = db.ServicePurchaseOrderAdjustments.Where(x => x.FK_ServicePurchaseOrderHDRID == entServicePurchaseOrderHDR.id).ToList();
                entOldServicePurchaseOrderAdjustments = new List<ServicePurchaseOrderAdjustment>(entServicePurchaseOrderAdjustments);
                entServicePurchaseOrderAnalysisDTLs = db.ServicePurchaseOrderAnalysisDTLs.Where(x => x.FK_ServicePurchaseOrderHDRID == entServicePurchaseOrderHDR.id).ToList();
                entOldServicePurchaseOrderAnalysisDTLs = new List<ServicePurchaseOrderAnalysisDTL>(entServicePurchaseOrderAnalysisDTLs);
                BindGrid();
                CalcTotalAdjustments();
                CalcGrand();
                LoadFullSerialNo();
            }
        }
        #endregion

        #region Private Methods
        private void LoadServices()
        {
            entServices = db.Services.Where("1=2").ToList();
        }
        private void initEntities()
        {
            int ibranchtype = (int)ENMVBranchType.Depot;
            entParties = db.Parties.OrderBy(x=>x.Name).ToList();
            entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
											.Where(x => x.FK_BranchType == ibranchtype && x.Status == true).OrderBy(x => x.Name).ToList();
            entCashorParty = aniHelper.GetCashorSuppierEntity(db);
            entPurchaseAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 97)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();

            entServicePurchaseOrderHDR = new ServicePurchaseOrderHDR();
			entPurchaseType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entServicePurchaseOrderDTLs = db.ServicePurchaseOrderDTLs.Where("1=2").ToList();
            entOldServicePurchaseOrderDTLs = new List<ServicePurchaseOrderDTL>(entServicePurchaseOrderDTLs);
            entServicePurchaseOrderAdjustments = db.ServicePurchaseOrderAdjustments.Where("1=2").ToList();
            entOldServicePurchaseOrderAdjustments = new List<ServicePurchaseOrderAdjustment>(entServicePurchaseOrderAdjustments);
            entServicePurchaseOrderAnalysisDTLs = db.ServicePurchaseOrderAnalysisDTLs.Where("1=2").ToList();
            entOldServicePurchaseOrderAnalysisDTLs = new List<ServicePurchaseOrderAnalysisDTL>(entServicePurchaseOrderAnalysisDTLs);
            
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
            objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbPurchaseType, entPurchaseType, "Description", "id");
        }
        private void CalcRowAmount()
        {
			ServicePurchaseOrderDTL ServicePurchaseOrderDTL = new ServicePurchaseOrderDTL();
			ServicePurchaseOrderDTL = getCurrent();
			ServiceTaxCalculations(ServicePurchaseOrderDTL, dgDetails.CurrentCell);
        }
        private void ApplyLoginUserSettings()
        {
            cmbDepot.Enabled = !GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            cmbPurchaseAccount.Enabled = !GlobalFunctions.blnUsrLockServicePurchaseAccount;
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
        private void Clear()
        {
            try
            {
                entServicePurchaseOrderHDR = new ServicePurchaseOrderHDR();  
                cmbDepot.SelectedIndex = -1;
                lblNetTot.Value = 0;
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
                ApplyLoginUserSettings();
                CalcTotalAdjustments();
                //SaveButton.Visible = EditButton.Visible = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void GetSeqNo(string svno)
        {
            int iServiceTypeID = cmbPurchaseType.SelectedValue == null ? 0 : cmbPurchaseType.SelectedValue.ToString().ToInt32();
            int iDepoID = cmbDepot.SelectedValue == null ? 0 : cmbDepot.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServicePurchaseOrder, iServiceTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcGrand(bool blnUpdateAddDiscAmount = true)
        {
            if (entServicePurchaseOrderDTLs.Count > 0)
            {
                lblGross.Value = entServicePurchaseOrderDTLs.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entServicePurchaseOrderDTLs.Sum(x => x.Qty).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entServicePurchaseOrderDTLs.Sum(X => X.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entServicePurchaseOrderDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entServicePurchaseOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entServicePurchaseOrderDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entServicePurchaseOrderDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entServicePurchaseOrderDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entServicePurchaseOrderDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entServicePurchaseOrderDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entServicePurchaseOrderDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entServicePurchaseOrderDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entServicePurchaseOrderDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entServicePurchaseOrderDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entServicePurchaseOrderDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;
                lblNetTot.Value = entServicePurchaseOrderDTLs.Sum(x => x.NetAmount).ToDecimal();
                lblGrandTotal.Value = entServicePurchaseOrderDTLs.Sum(x => x.NetAmount).ToDecimal()+txtAdjustment.Value;
                if (GlobalFunctions.strRoundoffPurchases != "")
                {
                    decimal dcBeforeRoundOff = lblGrandTotal.Value;
                    lblGrandTotal.Value = Math2.Round(lblGrandTotal.Value, GlobalFunctions.strRoundoffPurchases.ToInt32());
                    lblRoundoff.Value = dcBeforeRoundOff - lblGrandTotal.Value;
                }
                lblGrandTotal.Value = lblGrandTotal.Value + txtAdnlRoundoff.Value;
                RecalculateAnalysis();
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
        private void CalcSalesRate()
        {
            ServicePurchaseOrderDTL ServicePurchaseOrderDTL = getCurrent();
            if (ServicePurchaseOrderDTL != null)
            {
                txtSalesRate.Text = getSalesRate(ServicePurchaseOrderDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                ServicePurchaseOrderDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            ServicePurchaseOrderDTL ServicePurchaseOrderDTL = getCurrent();
            if (ServicePurchaseOrderDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(ServicePurchaseOrderDTL.Rate.ToDecimal(),ServicePurchaseOrderDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                ServicePurchaseOrderDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.ServicePurchaseInvoice).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            txtAddDiscPerc.Visible = GlobalFunctions.blnAdditionalDiscountInService;
            txtAddDiscAmount.Visible = GlobalFunctions.blnAdditionalDiscountInService;
            lblAddDiscCap1.Visible = GlobalFunctions.blnAdditionalDiscountInService;
            lblAddDiscCap2.Visible = GlobalFunctions.blnAdditionalDiscountInService;
            txtAddDiscAmount.Format = NumberFormat;
            txtAddDiscPerc.Format = NumberFormat;
            txtSalesRate.Format = NumberFormat;
            txtprofitperc.Format = NumberFormat;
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

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServicePurchaseOrder);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffinService;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffinService;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffPurchases == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameinServicePurchase;
            lblSuppliersName.Visible = GlobalFunctions.blnPartyNameinServicePurchase;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForPayables;
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;

            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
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
            iDefaultServicePurchaseAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.ServicePurchaseAccount).Single().Value.toInt32();

        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbPurchaseAccount.SelectedValue = iDefaultServicePurchaseAccount;
            cmbDepot.SelectedValue = iDefaultDepo;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entServicePurchaseOrderAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entServicePurchaseOrderAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (ServicePurchaseOrderDTL dtl in entServicePurchaseOrderDTLs) 
            {
                if (dtl.FK_ServiceID != null)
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
            foreach (ServicePurchaseOrderAdjustment adj in entServicePurchaseOrderAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();
            txtAddDiscAmount.Value = entServicePurchaseOrderDTLs.Sum(X=>X.AddnlDiscount).ToDecimal();
            CalcGrand();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entServicePurchaseOrderAnalysisDTLs.Count == 0)
            {
                entServicePurchaseOrderAnalysisDTLs.Add(new ServicePurchaseOrderAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (ServicePurchaseOrderAnalysisDTL dtl in entServicePurchaseOrderAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage/ 100).ToDecimal();
            }
        }
        private void DeleteInvoice()
        {
            foreach (ServicePurchaseOrderDTL ServicePurchaseOrderDTL in entServicePurchaseOrderDTLs)
            {
                if (ServicePurchaseOrderDTL.FK_ServiceID != null)
                    db.ServicePurchaseOrderDTLs.DeleteObject(ServicePurchaseOrderDTL);
            }
            foreach (ServicePurchaseOrderAdjustment purchaseAdj in entServicePurchaseOrderAdjustments)
            {
                db.ServicePurchaseOrderAdjustments.DeleteObject(purchaseAdj);
            }
            foreach (ServicePurchaseOrderAnalysisDTL purchaseAnalysis in entServicePurchaseOrderAnalysisDTLs)
            {
                db.ServicePurchaseOrderAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            aniHelper.DeleteVoucher(entServicePurchaseOrderHDR.FK_VoucherHdrID, ref db);
            
            db.ServicePurchaseOrderHDRs.DeleteObject(entServicePurchaseOrderHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entServicePurchaseOrderHDR.Cancelled = true;
            aniHelper.DeleteVoucher(entServicePurchaseOrderHDR.FK_VoucherHdrID, ref db);
            db.ObjectStateManager.ChangeObjectState(entServicePurchaseOrderHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
       
        private void fillServiceByCodeInCurrentRow()
        {
            int _ServiceID = 0;
            if (dgDetails.CurrentCell.Value == null) { return; }
            string sCode = dgDetails.CurrentCell.Value.ToString();
            if (db.Products.Any(x => x.Code == sCode))
            {
                _ServiceID = db.Services.Where(x => x.ServiceCode == textbox.Text).First().id;
                fillService(_ServiceID);
                
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ServiceID.Name].Value == null) { return; }
                _ServiceID = dgDetails.CurrentRow.Cells[col_ServiceID.Name].Value.ToString().ToInt32();
                fillService(_ServiceID);
            }
        }
        #endregion

        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindServicePurchaseOrderDTL.AllowNew) { return; }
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
        private ServicePurchaseOrderDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    ServicePurchaseOrderDTL ServicePurchaseOrderDTL = (ServicePurchaseOrderDTL)dgDetails.CurrentRow.DataBoundItem;
                    return ServicePurchaseOrderDTL;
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
                bindServicePurchaseOrderDTL.DataSource = null;
                bindServicePurchaseOrderDTL.DataSource = entServicePurchaseOrderDTLs;
                dgDetails.DataSource = bindServicePurchaseOrderDTL;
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
                
                entServicePurchaseOrderDTLs = db.ServicePurchaseOrderDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscountInService;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscountInService;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAdditionalDiscountInService;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAdditionalDiscountInService;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTaxinService;
                col_ExciseAmount.Visible = GlobalFunctions.blnExciseDutyInService;
                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInServicePurchase;
                col_ItemNote.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.ItemNote);
                col_VATAmount.Visible = GlobalFunctions.blnVATinService;
                col_VATPerc.Visible = GlobalFunctions.blnVATinService;
                col_Tax1Amount.Visible = GlobalFunctions.blnTAX1inService;
                col_Tax1Perc.Visible = GlobalFunctions.blnTAX1inService;
                col_Tax2Amount.Visible = GlobalFunctions.blnTAX2inService;
                col_Tax2Perc.Visible = GlobalFunctions.blnTAX2inService;
                col_Tax3Amount.Visible = GlobalFunctions.blnTAX3inService;
                col_Tax3Perc.Visible = GlobalFunctions.blnTAX3inService;
                cmbPurchaseType.Visible = GlobalFunctions.blnShowPurchaseType;
				lblServiceType.Visible = GlobalFunctions.blnShowPurchaseType;
                col_Tax1Amount.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %";
                col_Tax3Perc.HeaderText = GlobalFunctions.Tax3Caption + " %";

                if (GlobalFunctions.blnGSTinService)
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

                col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInPurchase;
                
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
                col_Amount.DefaultCellStyle.Format = NumberFormat;
                col_Qty.DefaultCellStyle.Format = sQtyFormat;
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
                col_VATPerc.DefaultCellStyle.Format = NumberFormat;
                col_VATAmount.DefaultCellStyle.Format=NumberFormat;
                col_SpcialDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscPerc.DefaultCellStyle.Format = NumberFormat;
                lblNetTot.Format = NumberFormat;
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;
            }
            catch (Exception)
            {

                throw;
            }

        }
        
        private void fillService(int _ServiceID)
        {
            ServicePurchaseOrderDTL pdtl = getCurrent();
            if (pdtl.Qty == null)
            {
                pdtl.Qty = 1;
            }
            Service service=db.Services.Where(x => x.id == _ServiceID).Single();
            pdtl.ServiceCode = service.ServiceCode;
            pdtl.ServiceName = service.ServiceName;
            pdtl.FK_ServiceID = _ServiceID;
			pdtl.Rate = service.PurchaseRate / txtExRate.Value2;
			pdtl.InclusiveRate = pdtl.Rate;
			pdtl.AddnlDiscPerc = txtAddDiscPerc.Value;
           dgDetails.CurrentCell= MoveForward(dgDetails.CurrentCell);
            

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
       
        #endregion

        #region Form Events
		private bool ServicePurchaseOrderView_atAfterSave(object source)
		{
			if(GlobalFunctions.blnPrintWhileSavingPurchase)
			{
				PrintClick();
			}
            initEntities();
			return true;
		}
        private void PurchaseInvoiceView_atInitialise()
        {
            try
            {
                entAdjustmentAccounts = db.AccountLedgers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.LedgerName).ToList();
                entAddorLess = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AddorLess).ToList();
                LoadServices();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                LoadSettings();
                LoadDefaultSettings();
                GetSeqNo("");
                this.Text = MessageKeys.MsgServicePurchaseOrder;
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
                if (entServicePurchaseOrderDTLs.Where(x => x.FK_ServiceID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepot.SelectedValue == null) { errProvider.SetError(cmbDepot, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepot, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbPurchaseType.SelectedValue == null) { errProvider.SetError(cmbPurchaseType, MessageKeys.MsgServicePurchaseTypeMustBeSelected); cmbPurchaseType.Focus(); return false; }
                if (cmbPurchaseAccount.SelectedValue == null) { errProvider.SetError(cmbPurchaseAccount, MessageKeys.MsgServicePurchaseAccountMustBeSelected); cmbPurchaseAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    ServicePurchaseOrderDTL ServicePurchaseOrderDTL = (ServicePurchaseOrderDTL)drow.DataBoundItem;
                    if (ServicePurchaseOrderDTL != null && ServicePurchaseOrderDTL.FK_ServiceID != null)
                    {
                        if (ServicePurchaseOrderDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ServicePurchaseOrderDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ServicePurchaseOrderDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((ServicePurchaseOrderDTL.Qty.ToDecimal() + ServicePurchaseOrderDTL.FreeQty.ToDecimal()) == 0)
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
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }
                #region Sanctioning
                if (!blnSanctioningRequired)
                {
                    entServicePurchaseOrderHDR.Sanctioned = true;
                }
                else
                {
                    entServicePurchaseOrderHDR.Sanctioned = false;
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                entServicePurchaseOrderHDR.ContextID = iContextID;
                entServicePurchaseOrderHDR.LocationID = GlobalFunctions.LoginLocationID;
                entServicePurchaseOrderHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entServicePurchaseOrderHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entServicePurchaseOrderHDR.VoucherNo = txtVoucherNo.Text;
                entServicePurchaseOrderHDR.VoucherDate = dtVoucherDate.Value;
                entServicePurchaseOrderHDR.Remarks = txtRemarks.Text;
                entServicePurchaseOrderHDR.FK_DepoBranchID = cmbDepot.SelectedValue.ToString2().ToInt32();
                entServicePurchaseOrderHDR.GrandTotal = lblGrandTotal.Value;
                entServicePurchaseOrderHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                entServicePurchaseOrderHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entServicePurchaseOrderHDR.FK_PartyHdrID = null;
                entServicePurchaseOrderHDR.FK_ServicePurchaseType = cmbPurchaseType.SelectedValue.ToString2().ToInt32();
                entServicePurchaseOrderHDR.FK_ServicePurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
                entServicePurchaseOrderHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entServicePurchaseOrderHDR.ExRate = txtExRate.Value2;
                entServicePurchaseOrderHDR.DueDays = txtDueDays.Value;
                entServicePurchaseOrderHDR.PartysName = txtPartyName.Text;
                entServicePurchaseOrderHDR.PartysVno = txtPartyVno.Text;
                entServicePurchaseOrderHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entServicePurchaseOrderHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entServicePurchaseOrderHDR.PartyVoucherDate = dtPartyVoucherDate.Value;
                if (NewRecord)
                {
                    db.ServicePurchaseOrderHDRs.AddObject(entServicePurchaseOrderHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServicePurchaseOrderHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldServicePurchaseOrderDTLs.Select(x => new { id = x.id });
                var a2 = entServicePurchaseOrderDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ServicePurchaseOrderDTL delItem = entOldServicePurchaseOrderDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ServicePurchaseOrderDTLs.DeleteObject(delItem);
                    entServicePurchaseOrderDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldServicePurchaseOrderAdjustments.Select(x => new { id = x.id });
                var ad2 = entServicePurchaseOrderAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    ServicePurchaseOrderAdjustment addelItem = entOldServicePurchaseOrderAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.ServicePurchaseOrderAdjustments.DeleteObject(addelItem);
                    entServicePurchaseOrderAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldServicePurchaseOrderAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entServicePurchaseOrderAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ServicePurchaseOrderAnalysisDTL andelItem = entOldServicePurchaseOrderAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ServicePurchaseOrderAnalysisDTLs.DeleteObject(andelItem);
                    entServicePurchaseOrderAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (ServicePurchaseOrderAdjustment adjustmentDtl in entServicePurchaseOrderAdjustments)
                {
                        adjustmentDtl.FK_ServicePurchaseOrderHDRID = entServicePurchaseOrderHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.ServicePurchaseOrderAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.ServicePurchaseOrderAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (ServicePurchaseOrderAnalysisDTL anlysisdtl in entServicePurchaseOrderAnalysisDTLs)
                {
                    anlysisdtl.FK_ServicePurchaseOrderHDRID = entServicePurchaseOrderHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ServicePurchaseOrderAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ServicePurchaseOrderAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating ServicePurchaseOrderDTLs
                foreach (ServicePurchaseOrderDTL ServicePurchaseOrderDTL in bindServicePurchaseOrderDTL.List)
                {
                    if (ServicePurchaseOrderDTL.FK_ServiceID != null)
                    {
                        ServicePurchaseOrderDTL.FK_ServicePurchaseOrderHDRID = entServicePurchaseOrderHDR.id;
                        ServicePurchaseOrderDTL.ContextID = iContextID;
                        ServicePurchaseOrderDTL.LocationID = GlobalFunctions.LoginLocationID;
                        ServicePurchaseOrderDTL.LoginUserID = GlobalFunctions.LoginUserID;

                        if (db.ServicePurchaseOrderDTLs.Where(x => x.id == ServicePurchaseOrderDTL.id).ToList().Count == 0)
                        {
                            db.ServicePurchaseOrderDTLs.AddObject(ServicePurchaseOrderDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(ServicePurchaseOrderDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.ServicePurchaseOrder, entServicePurchaseOrderHDR.id);
                }
                #endregion
                db.SaveChanges();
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
					if(updEx.InnerException.Message.Contains("UC_ServicePurchaseOrderVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbPurchaseType.SelectedValue.ToInt32();
                            ServicePurchaseOrderHDR _ServicePurchase = db.ServicePurchaseOrderHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_ServicePurchaseType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_ServicePurchase != null)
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
			catch(Exception ex)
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
                e.MVTransactionType =(int)ENMVMTTransactionType.ServicePurchaseOrder;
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
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbPurchaseType.SelectedValue == null)
            {
                errProvider.SetError(cmbPurchaseType, MessageKeys.MsgServicePurchaseTypeMustBeSelected);
                return false;
            }
            if (entServicePurchaseOrderHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Purchase Order", entServicePurchaseOrderHDR.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
            return true;
        }
		private void ServicePurchaseOrderView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            ApplyLoginUserSettings();
		}

		private bool ServicePurchaseOrderView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entServicePurchaseOrderHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.ServicePurchaseOrder, dtVoucherDate.Value, entServicePurchaseOrderHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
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
                        cb.DropDownStyle = ComboBoxStyle.DropDown;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cb_Validated);
                        cb.Validated += new EventHandler(cb_Validated);
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
                        cb.KeyDown -= new KeyEventHandler(cb_KeyDown);
                        cb.KeyDown += new KeyEventHandler(cb_KeyDown);
                        cb.Focus();
                    }

                }
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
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
                int index = dgDetails.SelectedCells[0].OwningRow.Index;
                if (textbox.Text.Trim() != "")
                {
                    if (textbox.Text.Trim() != "" && textbox.Text.Trim() != dgDetails.CurrentCell.Tag.ToString2())
                    {
                        Service _service = db.Services.Where(x => x.ServiceCode == textbox.Text.Trim()).SingleOrDefault();
                        if (_service != null)
                        {
                            fillService(_service.id);
                        }
                    }
                }
                dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
            }
           
        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Service.Name)
            {
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
				if(e.KeyCode == Keys.Back) { return; }
				if(sKeyChar == string.Empty) { return; }

                e.Handled = true;
                int _SelectedService;
				ServiceSearchView frm = new ServiceSearchView(sKeyChar);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _SelectedService = frm.selectedServiceID;
                    fillService(_SelectedService);
                }
                else
                {
                    textbox.Text = "";
                }
            }
           
        }     
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            
           
        }
        void cb_Validating(object sender, CancelEventArgs e)
        {
            // Create New Service If Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Service.Name)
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
        }
        void cb_Validated(object sender, EventArgs e)
        {
            


        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if(dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }
            
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                    //fillServiceByCodeInCurrentRow();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                ServicePurchaseOrderDTL pdtl = getCurrent();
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

            CalcRowAmount();
            CalcGrand();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
          
            ServicePurchaseOrderDTL ServicePurchaseOrderDTL = getCurrent();
            if (ServicePurchaseOrderDTL != null)
            {
                txtSalesRate.Text = ServicePurchaseOrderDTL.SalesRate.ToString(NumberFormat);
                CalcProfitPercentage();
            }
            else
            {
                //txtSalesRate.Text = "0.00";
                //txtprofitperc.Text = "0.00";
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
            
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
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
            CalcGrand();
        }
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift && e.KeyCode == Keys.Enter)
            {
                if (dgDetails.CurrentRow != null)
                {
                    entServicePurchaseOrderDTLs.Insert(dgDetails.CurrentRow.Index, new ServicePurchaseOrderDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }

        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            ServicePurchaseOrderDTL pdtl = (ServicePurchaseOrderDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
            if (pdtl != null)
            {
                try
                {
                    int _CurrentProductID = pdtl.FK_ServiceID.toInt32();
                   
                }
                catch (Exception) { }
            }
            LoadCurrentSerialNo();
        }
        #endregion

        #region Control Events
		private void btnNewParty_Click(object sender, EventArgs e)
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
        private void txtprofitperc_KeyUp(object sender, KeyEventArgs e)
        {
            CalcSalesRate();
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            ServicePurchaseOrderDTL ServicePurchaseOrderDTL = getCurrent();
            if (ServicePurchaseOrderDTL != null)
            {
                ServicePurchaseOrderDTL.SalesRate = txtSalesRate.Text.ToDecimal();
                CalcProfitPercentage();
            }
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
                previousExRate = txtExRate.Value2;
            }
            catch (Exception) { }

        }
        private void btnAdditional_Click(object sender, EventArgs e)
        {
            frmServicePurchaseOrderAdditional frm = new frmServicePurchaseOrderAdditional(entServicePurchaseOrderHDR);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            ServicePurchaseOrderAdjustmentView frm = new ServicePurchaseOrderAdjustmentView(entServicePurchaseOrderAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
                CalcGrand();
            }
        }
        private void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ServicePurchaseOrderDTL dtl in entServicePurchaseOrderDTLs)
            {
                if(dtl.FK_ServiceID!=null)
                ServiceTaxCalculations(dtl);
            }
            CalcGrand();
            if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
            {
                GetSeqNo("");
            }
            else
            {
                GetSeqNo(txtVoucherNo.Text);
            }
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
                frmServicePurchaseOrderAnalysis frm = new frmServicePurchaseOrderAnalysis(entServicePurchaseOrderAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
			if(e.Control)
			{
				switch(e.KeyCode)
				{
					case Keys.F2:
						if(btnNewParty.Enabled == true) { btnNewParty_Click(sender, e); }
						break;
				}
			}
			else
			{
				switch(e.KeyCode)
				{
					case Keys.F3:
						if(btnAdditional.Enabled == true) { btnAdditional_Click(sender, e); }
						break;
					case Keys.F5:
						if(btnAnalysis.Enabled == true) { btnAnalysis_Click(sender, e); }
						break;
					case Keys.F6:
						if(btnAdjustment.Enabled == true) { btnAdjustment_Click(sender, e); }
						break;
					case Keys.F9:
						dgDetails.Focus();
						break;
				}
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
            SplitAdditionalDiscount(true);
        }
        #endregion

        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entServicePurchaseOrderHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            btnAdditional.Enabled = true;
        }
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            PurchaseSettings sett = new PurchaseSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
                
            }
        } 
        #endregion

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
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
