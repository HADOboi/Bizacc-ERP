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
namespace atACC.ANI.Transactions
{
    public partial class ServicePurchaseInvoiceView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Service> entServices;
        List<ServicePurchaseDTL> entServicePurchaseDTLs;
        List<ServicePurchaseDTL> entOldServicePurchaseDTLs;
        List<ServicePurchaseAdjustment> entServicePurchaseAdjustments;
        List<ServicePurchaseAdjustment> entOldServicePurchaseAdjustments;
        List<ServicePurchaseAnalysisDTL> entServicePurchaseAnalysisDTLs;
        List<ServicePurchaseAnalysisDTL> entOldServicePurchaseAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entPurchaseType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        ServicePurchaseHDR entServicePurchaseHDR;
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
        List<OrderServicePurchaseMapping> entOrderServicePurchaseMappingsOld;
		string sKeyChar = "";
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
        #endregion
        #region SlabCalculations
        #region AdditionalDiscount Calculations
        private void CalculateAdditionalDiscountPercentage()
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entServicePurchaseDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServicePurchaseDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entServicePurchaseDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entServicePurchaseDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServicePurchaseDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entServicePurchaseDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServicePurchaseDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else
            {
                lblGross.Value = entServicePurchaseDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //ServicePurchaseDTL.AddnlDiscount = (ServicePurchaseDTL.GrossAmount - (ServicePurchaseDTL.SlabDiscount + ServicePurchaseDTL.SpcialDiscount)) * ServicePurchaseDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServicePurchaseDTL.AddnlDiscount = (ServicePurchaseDTL.GrossAmount - ServicePurchaseDTL.SlabDiscount) * ServicePurchaseDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServicePurchaseDTL.AddnlDiscount = (ServicePurchaseDTL.GrossAmount - ServicePurchaseDTL.SpcialDiscount) * ServicePurchaseDTL.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);   
            }
			CalcGrand(blnFromPercentage);
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (entServicePurchaseDTLs.Count <= 0) { return; }
            lblGross.Value = entServicePurchaseDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (ServicePurchaseDTL ServicePurchaseDTL in entServicePurchaseDTLs)
            {
                if (ServicePurchaseDTL.FK_ServiceID != null)
                {
                    ServicePurchaseDTL.GrossAmount = (ServicePurchaseDTL.Qty * ServicePurchaseDTL.Rate).ToDecimal();
                    ServicePurchaseDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    ServicePurchaseDTL.AddnlDiscount = ServicePurchaseDTL.GrossAmount * ServicePurchaseDTL.AddnlDiscPerc / 100;
                    ServicePurchaseDTL.AddnlDiscount = Math2.Round(ServicePurchaseDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    ServiceTaxCalculations(ServicePurchaseDTL);
                }
            }
            dgDetails.Refresh();
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = entServicePurchaseDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                ServicePurchaseDTL pdtl = entServicePurchaseDTLs.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
                ServiceTaxCalculations(pdtl, null, false);
                dgDetails.Refresh();
            }
            else
            {
                txtAddDiscAmount.Value = entServicePurchaseDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
            }
        }
        #endregion
        private void ServiceTaxCalculations(ServicePurchaseDTL servicePurchaseDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
        {
			aniHelper.ServiceTaxCalculations(servicePurchaseDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.ServicePurchaseInvoice, cell, cmbPurchaseType.SelectedValue.ToInt32(), blnUpdateAddDiscAmount);               
        }
        
        #endregion
        #region Constructor
        public ServicePurchaseInvoiceView()
        {
            InitializeComponent();
            dgDetails.sGridID = "51D97292-FCB6-4497-8552-49F16363A251";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            iContextID = (int)EnContextID.ANI_srvPurchaseInvoice;
            bindServicePurchaseDTL.AddingNew += new AddingNewEventHandler(bindServicePurchaseDTL_AddingNew);
            localSett = new atLocalSettings();
        }
        void bindServicePurchaseDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindServicePurchaseDTL.Count)
            {
                bindServicePurchaseDTL.RemoveAt(bindServicePurchaseDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServicePurchaseHDRs.OrderByDescending(x => x.id)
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
            int _id = db.ServicePurchaseHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int ServicePurchaseHDRID)
        {
                db = atContext.CreateContext();
                
                entServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.id == ServicePurchaseHDRID).SingleOrDefault();
            if (entServicePurchaseHDR != null)
            {
                #region Add Inactive Accounts
                #region Supplier
                if (entCashorParty.Where(x => x.id == entServicePurchaseHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entServicePurchaseHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region PurchaseAccount
                if (entPurchaseAccounts.Where(x => x.id == entServicePurchaseHDR.FK_ServicePurchaseAccountID).ToList().Count == 0)
                {
                    AccountLedger _PurchaseAcc = new AccountLedger();
                    _PurchaseAcc = db.AccountLedgers.Where(x => x.id == entServicePurchaseHDR.FK_ServicePurchaseAccountID).SingleOrDefault();
                    entPurchaseAccounts.Add(_PurchaseAcc);
                    objLib.fnFillCombo(ref cmbPurchaseAccount, entPurchaseAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entServicePurchaseHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entServicePurchaseHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                }
                #endregion
                #endregion

                txtVoucherNo.Text = entServicePurchaseHDR.VoucherNo;
                dtVoucherDate.Value = entServicePurchaseHDR.VoucherDate.Value;
                txtRemarks.Text = entServicePurchaseHDR.Remarks;
                cmbDepot.SelectedValue = entServicePurchaseHDR.FK_DepoBranchID.toInt32();
                txtAdnlRoundoff.Value = entServicePurchaseHDR.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entServicePurchaseHDR.FK_CashAccountID.toInt32();
                cmbPurchaseAccount.SelectedValue = entServicePurchaseHDR.FK_ServicePurchaseAccountID.toInt32();
                cmbCurrency.SelectedValue = entServicePurchaseHDR.FK_CurrencyHdrID.toInt32();
                cmbPurchaseType.SelectedValue = entServicePurchaseHDR.FK_ServicePurchaseType.toInt32();
                dtPartyVoucherDate.Value = entServicePurchaseHDR.PartyVoucherDate.ToDateTime();
                if (!entServicePurchaseHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entServicePurchaseHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entServicePurchaseHDR.ExRate.ToDecimal();
                txtDueDays.Value = entServicePurchaseHDR.DueDays.ToDecimal();
                txtPartyName.Text = entServicePurchaseHDR.PartysName;
                txtPartyVno.Text = entServicePurchaseHDR.PartysVno;
                txtRemarks.Text = entServicePurchaseHDR.Remarks;
                txtAddDiscAmount.Value = entServicePurchaseHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entServicePurchaseHDR.AddnlDiscountPerc.ToDecimal();
                
                var CurrentDtl = (from pdtl in db.ServicePurchaseDTLs
                                  join prd in db.Services on pdtl.FK_ServiceID equals prd.id
                                  where pdtl.FK_ServicePurchaseHDRID == entServicePurchaseHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ServiceCode = x.prd.ServiceCode;
                    x.pdtl.ServiceName = x.prd.ServiceName;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                });
                entServicePurchaseDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldServicePurchaseDTLs = new List<ServicePurchaseDTL>(entServicePurchaseDTLs);
                entServicePurchaseAdjustments = db.ServicePurchaseAdjustments.Where(x => x.FK_ServicePurchaseHDRID == entServicePurchaseHDR.id).ToList();
                entOldServicePurchaseAdjustments = new List<ServicePurchaseAdjustment>(entServicePurchaseAdjustments);
                entServicePurchaseAnalysisDTLs = db.ServicePurchaseAnalysisDTLs.Where(x => x.FK_ServicePurchaseHDRID == entServicePurchaseHDR.id).ToList();
                entOldServicePurchaseAnalysisDTLs = new List<ServicePurchaseAnalysisDTL>(entServicePurchaseAnalysisDTLs);
                foreach (ServicePurchaseDTL stkdtl in entServicePurchaseDTLs)
                {
                    if (stkdtl.FK_ServiceID != null)
                    {
                        #region Filling Order Mapping DTL
                        entOrderServicePurchaseMappingsOld = db.OrderServicePurchaseMappings
                .Where(x => x.FK_ServicePurchaseInvoiceHDRID == entServicePurchaseHDR.id).ToList();
                        OrderServicePurchaseMapping piOrderMapp = entOrderServicePurchaseMappingsOld
                            .Where(x => x.FK_ServicePurchaseInvoiceHDRID == entServicePurchaseHDR.id && x.FK_ServicePurchaseInvoiceDTLID == stkdtl.id).SingleOrDefault();
                        if (piOrderMapp != null)
                        {
                            stkdtl.ServicePurchaseOrderHDRID = piOrderMapp.FK_ServicePurchaseOrderHDRID;
                            stkdtl.ServicePurchaseOrderDTLID = piOrderMapp.FK_ServicePurchaseOrderDTLID;
                            bindServicePurchaseDTL.AllowNew = false;
                        }
                        #endregion
                    }
                }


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

            entServicePurchaseHDR = new ServicePurchaseHDR();
			entPurchaseType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entServicePurchaseDTLs = db.ServicePurchaseDTLs.Where("1=2").ToList();
            entOldServicePurchaseDTLs = new List<ServicePurchaseDTL>(entServicePurchaseDTLs);
            entServicePurchaseAdjustments = db.ServicePurchaseAdjustments.Where("1=2").ToList();
            entOldServicePurchaseAdjustments = new List<ServicePurchaseAdjustment>(entServicePurchaseAdjustments);
            entServicePurchaseAnalysisDTLs = db.ServicePurchaseAnalysisDTLs.Where("1=2").ToList();
            entOldServicePurchaseAnalysisDTLs = new List<ServicePurchaseAnalysisDTL>(entServicePurchaseAnalysisDTLs);
            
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
			ServicePurchaseDTL servicePurchaseDTL = new ServicePurchaseDTL();
			servicePurchaseDTL = getCurrent();
			ServiceTaxCalculations(servicePurchaseDTL, dgDetails.CurrentCell);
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
                entServicePurchaseHDR = new ServicePurchaseHDR();  
                cmbDepot.SelectedIndex = -1;
                bindServicePurchaseDTL.AllowNew = true;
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
                dtOldMappDTL = new DataTable();
                dtOldMappHDR = new DataTable();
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
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServicePurchaseInvoice, iServiceTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcGrand(bool blnUpdateAddDiscAmount = true)
        {
            if (entServicePurchaseDTLs.Count > 0)
            {
                lblGross.Value = entServicePurchaseDTLs.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entServicePurchaseDTLs.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entServicePurchaseDTLs.Sum(X => X.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entServicePurchaseDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entServicePurchaseDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entServicePurchaseDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entServicePurchaseDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entServicePurchaseDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entServicePurchaseDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entServicePurchaseDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entServicePurchaseDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entServicePurchaseDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entServicePurchaseDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entServicePurchaseDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entServicePurchaseDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                lblNetTot.Value = entServicePurchaseDTLs.Sum(x => x.NetAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;
                lblGrandTotal.Value = entServicePurchaseDTLs.Sum(x => x.NetAmount).ToDecimal()+txtAdjustment.Value;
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
            ServicePurchaseDTL ServicePurchaseDTL = getCurrent();
            if (ServicePurchaseDTL != null)
            {
                txtSalesRate.Text = getSalesRate(ServicePurchaseDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                ServicePurchaseDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            ServicePurchaseDTL ServicePurchaseDTL = getCurrent();
            if (ServicePurchaseDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(ServicePurchaseDTL.Rate.ToDecimal(),ServicePurchaseDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                ServicePurchaseDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            txtAddDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDiscAmount.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscCap1.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscCap2.Visible = GlobalFunctions.blnAddnlDiscount;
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

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServicePurchaseInvoice);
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
            decimal dblAdd = entServicePurchaseAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entServicePurchaseAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (ServicePurchaseDTL dtl in entServicePurchaseDTLs) 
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
            foreach (ServicePurchaseAdjustment adj in entServicePurchaseAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();
            txtAddDiscAmount.Value = entServicePurchaseDTLs.Sum(X=>X.AddnlDiscount).ToDecimal();
            CalcGrand();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entServicePurchaseAnalysisDTLs.Count == 0)
            {
                entServicePurchaseAnalysisDTLs.Add(new ServicePurchaseAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (ServicePurchaseAnalysisDTL dtl in entServicePurchaseAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage/ 100).ToDecimal();
            }
        }
        private void DeleteInvoice()
        {
            try
            {
                int hdrid = entServicePurchaseHDR.id;
                #region Deleting Order Purchase Mapping
                entOrderServicePurchaseMappingsOld = db.OrderServicePurchaseMappings
                 .Where(x => x.FK_ServicePurchaseInvoiceHDRID == hdrid).ToList();
                // Deleting Old Order Mappings
                foreach (OrderServicePurchaseMapping mapp in entOrderServicePurchaseMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                #endregion
                foreach (ServicePurchaseDTL ServicePurchaseDTL in entServicePurchaseDTLs)
                {
                    if (ServicePurchaseDTL.FK_ServiceID != null)
                        db.ServicePurchaseDTLs.DeleteObject(ServicePurchaseDTL);
                }
                foreach (ServicePurchaseAdjustment purchaseAdj in entServicePurchaseAdjustments)
                {
                    db.ServicePurchaseAdjustments.DeleteObject(purchaseAdj);
                }
                foreach (ServicePurchaseAnalysisDTL purchaseAnalysis in entServicePurchaseAnalysisDTLs)
                {
                    db.ServicePurchaseAnalysisDTLs.DeleteObject(purchaseAnalysis);
                }
                aniHelper.DeleteVoucher(entServicePurchaseHDR.FK_VoucherHdrID, ref db);

                db.ServicePurchaseHDRs.DeleteObject(entServicePurchaseHDR);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CancelInvoice()
        {
            try
            {
                entServicePurchaseHDR.Cancelled = true;
                aniHelper.DeleteVoucher(entServicePurchaseHDR.FK_VoucherHdrID, ref db);
                db.ObjectStateManager.ChangeObjectState(entServicePurchaseHDR, System.Data.EntityState.Modified);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
                if (!bindServicePurchaseDTL.AllowNew) { return; }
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
        private ServicePurchaseDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    ServicePurchaseDTL ServicePurchaseDTL = (ServicePurchaseDTL)dgDetails.CurrentRow.DataBoundItem;
                    return ServicePurchaseDTL;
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
                bindServicePurchaseDTL.DataSource = null;
                bindServicePurchaseDTL.DataSource = entServicePurchaseDTLs;
                dgDetails.DataSource = bindServicePurchaseDTL;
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
                
                
                entServicePurchaseDTLs = db.ServicePurchaseDTLs.Where("1=2").ToList();
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscountInService;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscountInService;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAdditionalDiscountInService;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAdditionalDiscountInService;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTaxinService;
                col_ExciseAmount.Visible = GlobalFunctions.blnExciseDutyInService;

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

                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInServicePurchase;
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
            ServicePurchaseDTL pdtl = getCurrent();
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
		private bool ServicePurchaseInvoiceView_atAfterSave(object source)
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
                this.Text = MessageKeys.MsgServicePurchaseInvoice;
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
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            if (cmbPurchaseType.SelectedValue == null)
            {
                errProvider.SetError(cmbPurchaseType, MessageKeys.MsgPurchaseTypeMustBeSelected);
                return false;
            }
            if (entServicePurchaseHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Purchase Invoice", entServicePurchaseHDR.id, cmbPurchaseType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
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
                if (entServicePurchaseDTLs.Where(x => x.FK_ServiceID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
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
                    ServicePurchaseDTL ServicePurchaseDTL = (ServicePurchaseDTL)drow.DataBoundItem;
                    if (ServicePurchaseDTL != null && ServicePurchaseDTL.FK_ServiceID != null)
                    {
                        if (ServicePurchaseDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ServicePurchaseDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ServicePurchaseDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((ServicePurchaseDTL.Qty.ToDecimal() + ServicePurchaseDTL.FreeQty.ToDecimal()) == 0)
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
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entServicePurchaseHDR.Sanctioned = true;
                    PostVoucher();
                    entServicePurchaseHDR.FK_VoucherHdrID = entVoucherHdr.id;
                }
                else
                {
                    entServicePurchaseHDR.Sanctioned = false;
                    if (entServicePurchaseHDR.FK_VoucherHdrID != null && entServicePurchaseHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entServicePurchaseHDR.FK_VoucherHdrID, ref db);
                        entServicePurchaseHDR.FK_VoucherHdrID = null;
                    }
                   
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                entServicePurchaseHDR.ContextID = iContextID;
                entServicePurchaseHDR.LocationID = GlobalFunctions.LoginLocationID;
                entServicePurchaseHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entServicePurchaseHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entServicePurchaseHDR.VoucherNo = txtVoucherNo.Text;
                entServicePurchaseHDR.VoucherDate = dtVoucherDate.Value;
                entServicePurchaseHDR.Remarks = txtRemarks.Text;
                entServicePurchaseHDR.FK_DepoBranchID = cmbDepot.SelectedValue.ToString2().ToInt32();
                entServicePurchaseHDR.GrandTotal = lblGrandTotal.Value;
                entServicePurchaseHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                entServicePurchaseHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entServicePurchaseHDR.FK_PartyHdrID = null;

                entServicePurchaseHDR.FK_ServicePurchaseType = cmbPurchaseType.SelectedValue.ToString2().ToInt32();
                entServicePurchaseHDR.FK_ServicePurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
                entServicePurchaseHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entServicePurchaseHDR.ExRate = txtExRate.Value2;
                entServicePurchaseHDR.DueDays = txtDueDays.Value;
                entServicePurchaseHDR.PartysName = txtPartyName.Text;
                entServicePurchaseHDR.PartysVno = txtPartyVno.Text;
                entServicePurchaseHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entServicePurchaseHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entServicePurchaseHDR.PartyVoucherDate = dtPartyVoucherDate.Value;
                if (NewRecord)
                {
                    db.ServicePurchaseHDRs.AddObject(entServicePurchaseHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServicePurchaseHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldServicePurchaseDTLs.Select(x => new { id = x.id });
                var a2 = entServicePurchaseDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ServicePurchaseDTL delItem = entOldServicePurchaseDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ServicePurchaseDTLs.DeleteObject(delItem);
                    entServicePurchaseDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldServicePurchaseAdjustments.Select(x => new { id = x.id });
                var ad2 = entServicePurchaseAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    ServicePurchaseAdjustment addelItem = entOldServicePurchaseAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.ServicePurchaseAdjustments.DeleteObject(addelItem);
                    entServicePurchaseAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldServicePurchaseAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entServicePurchaseAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ServicePurchaseAnalysisDTL andelItem = entOldServicePurchaseAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ServicePurchaseAnalysisDTLs.DeleteObject(andelItem);
                    entServicePurchaseAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (ServicePurchaseAdjustment adjustmentDtl in entServicePurchaseAdjustments)
                {
                        adjustmentDtl.FK_ServicePurchaseHDRID = entServicePurchaseHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.ServicePurchaseAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.ServicePurchaseAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (ServicePurchaseAnalysisDTL anlysisdtl in entServicePurchaseAnalysisDTLs)
                {
                    anlysisdtl.FK_ServicePurchaseHDRID = entServicePurchaseHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ServicePurchaseAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ServicePurchaseAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating ServicePurchaseDTLs
                foreach (ServicePurchaseDTL ServicePurchaseDTL in bindServicePurchaseDTL.List)
                {
                    if (ServicePurchaseDTL.FK_ServiceID != null)
                    {
                        ServicePurchaseDTL.FK_ServicePurchaseHDRID = entServicePurchaseHDR.id;
                        ServicePurchaseDTL.ContextID = iContextID;
                        ServicePurchaseDTL.LocationID = GlobalFunctions.LoginLocationID;
                        ServicePurchaseDTL.LoginUserID = GlobalFunctions.LoginUserID;

                        if (db.ServicePurchaseDTLs.Where(x => x.id == ServicePurchaseDTL.id).ToList().Count == 0)
                        {
                            db.ServicePurchaseDTLs.AddObject(ServicePurchaseDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(ServicePurchaseDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.ServicePurchaseInvoice, entServicePurchaseHDR.id);
                }
                #endregion
                db.SaveChanges();
                db = atContext.CreateContext();
                #region Adding or Updating PurchaseOrder Mapping
                entOrderServicePurchaseMappingsOld = db.OrderServicePurchaseMappings
                 .Where(x => x.FK_ServicePurchaseInvoiceHDRID == entServicePurchaseHDR.id).ToList();
                // Deleting Old Mappings
                foreach (OrderServicePurchaseMapping mapp in entOrderServicePurchaseMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (ServicePurchaseDTL ServicePurchaseDTL in bindServicePurchaseDTL.List)
                {
                    if (ServicePurchaseDTL.FK_ServiceID != null && ServicePurchaseDTL.ServicePurchaseOrderDTLID != null)
                    {
                        OrderServicePurchaseMapping NewMapp = new OrderServicePurchaseMapping();
                        NewMapp.FK_ServicePurchaseOrderHDRID = ServicePurchaseDTL.ServicePurchaseOrderHDRID;
                        NewMapp.FK_ServicePurchaseOrderDTLID = ServicePurchaseDTL.ServicePurchaseOrderDTLID;
                        NewMapp.FK_ServicePurchaseInvoiceHDRID = entServicePurchaseHDR.id;
                        NewMapp.FK_ServicePurchaseInvoiceDTLID = ServicePurchaseDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.OrderServicePurchaseMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                db.SaveChanges();// Save Changes For Mappings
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
					if(updEx.InnerException.Message.Contains("UC_ServicePurchaseVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbPurchaseType.SelectedValue.ToInt32();
                            ServicePurchaseHDR _ServicePurchase = db.ServicePurchaseHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_ServicePurchaseType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType =(int)ENMVMTTransactionType.ServicePurchaseInvoice;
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
		private void ServicePurchaseInvoiceView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            ApplyLoginUserSettings();
		}
		private bool ServicePurchaseInvoiceView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entServicePurchaseHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.ServicePurchaseInvoice, dtVoucherDate.Value, entServicePurchaseHDR.id))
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
            try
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
            catch { }
           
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
            if (dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }
            
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                // fillServiceByCodeInCurrentRow();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                ServicePurchaseDTL pdtl = getCurrent();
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
          
            ServicePurchaseDTL ServicePurchaseDTL = getCurrent();
            if (ServicePurchaseDTL != null)
            {
                txtSalesRate.Text = ServicePurchaseDTL.SalesRate.ToString(NumberFormat);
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
                    entServicePurchaseDTLs.Insert(dgDetails.CurrentRow.Index, new ServicePurchaseDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }

        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            ServicePurchaseDTL pdtl = (ServicePurchaseDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
        
		private void btnAgainstPO_Click(object sender, EventArgs e)
		{
			if(cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
			{
				errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected);
				return;
			}

			OrderServicePurchaseMappingView frm = new OrderServicePurchaseMappingView(entServicePurchaseHDR, NumberFormat, cmbParty.SelectedValue.ToInt32(), dtOldMappHDR, dtOldMappDTL);
			if(frm.ShowDialog() == DialogResult.OK)
			{
				FillFromPO(frm.dtMappDTL, frm.dtMappHDR);
                dtOldMappHDR = frm.dtMappHDR;
                dtOldMappDTL = frm.dtMappDTL;
            }
		}
        private void txtprofitperc_KeyUp(object sender, KeyEventArgs e)
        {
            CalcSalesRate();
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            ServicePurchaseDTL ServicePurchaseDTL = getCurrent();
            if (ServicePurchaseDTL != null)
            {
                ServicePurchaseDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            frmServicePurchaseAdditional frm = new frmServicePurchaseAdditional(entServicePurchaseHDR);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            ServicePurchaseAdjustmentView frm = new ServicePurchaseAdjustmentView(entServicePurchaseAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
                CalcGrand();
            }
        }
        private void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ServicePurchaseDTL dtl in entServicePurchaseDTLs)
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
                frmServicePurchaseAnalysis frm = new frmServicePurchaseAnalysis(entServicePurchaseAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
        #region AccountPosting
        private void PostVoucher()
        {
            List<SlabAccountSetting> entSlabAccountSettings=new List<SlabAccountSetting>();
            entSlabAccountSettings=db.SlabAccountSettings.ToList();
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
            }
            else
            {
                if (entServicePurchaseHDR.FK_VoucherHdrID != null && entServicePurchaseHDR.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entServicePurchaseHDR.FK_VoucherHdrID).SingleOrDefault();
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                }
            }
            List<VoucherDTL> entVoucherDtls=new List<VoucherDTL>();
            int CashorPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            int iPurchaseAccountID = cmbPurchaseAccount.SelectedValue.ToString2().ToInt32();
            int iTax1AccountID=aniHelper.getAccountIDofTax1ServicePurchase(entSlabAccountSettings);
            int iTax2AccountID=aniHelper.getAccountIDofTax2ServicePurchase(entSlabAccountSettings);
            int iTax3AccountID=aniHelper.getAccountIDofTax3ServicePurchase(entSlabAccountSettings);
            int iAddnlTaxAccountID=aniHelper.getAccountIDofAdditionalTaxServicePurchase(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATServicePurchase(entSlabAccountSettings);
            int iCGSTAccountID=aniHelper.getAccountIDofCGSTServicePurchase(entSlabAccountSettings);
            int iSGSTAccountID=aniHelper.getAccountIDofSGSTServicePurchase(entSlabAccountSettings);
            int iIGSTAccountID=aniHelper.getAccountIDofIGSTServicePurchase(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountServicePurchase(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExciseServicePurchase(entSlabAccountSettings);
            int iRoundoffPurchaseID = aniHelper.getAccountIDofRoundoffServicePurchase(entSlabAccountSettings);
            
            AccountLedger entPurchaseAccount = db.AccountLedgers.Where(x => x.id == iPurchaseAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAdnlRoundoff.Value;
            decimal dcmGrandTotal=lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(),lblGrandTotal.Value, txtVoucherNo.Text, "SVPI");
            // Credit Bill Amount to Supplier or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entPurchaseAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) * (-1), dcmGrandTotal * (-1), "", txtRemarks.Text);
            //Debit Gross Amount to Purchase Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iPurchaseAccountID, cmbParty.Text, dcExRate, (lblGross.Value * dcExRate), lblGross.Value, "", txtRemarks.Text);
            //Tax1 Posting
            if (lblTotalTax.lblTax1 !=0)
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
            foreach (ServicePurchaseAdjustment adjustment in entServicePurchaseAdjustments)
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
            entAnalysisDTL = entServicePurchaseAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db,entAnalysisDTL);
            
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
            if (entServicePurchaseHDR.Cancelled.toBool())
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
        #region CallingFrom PO
        private void FillFromPO(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iServiceID, ipurchaseOrderHdrID;

            List<DataRow> purchaseOrderList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = purchaseOrderList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                ipurchaseOrderHdrID = purchaseOrderList[0]["hdrid"].ToString().ToInt32();
                ServicePurchaseOrderHDR hdr = db.ServicePurchaseOrderHDRs.Where(x => x.id == ipurchaseOrderHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entServicePurchaseHDR.DocThru = hdr.DocThru;
                entServicePurchaseHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepot.SelectedValue = hdr.FK_DepoBranchID;
                cmbPurchaseAccount.SelectedValue = hdr.FK_ServicePurchaseAccountID;
                cmbPurchaseType.SelectedValue = hdr.FK_ServicePurchaseType;
                entServicePurchaseHDR.Mode = hdr.Mode;
                entServicePurchaseHDR.Note1 = hdr.Note1;
                entServicePurchaseHDR.Note2 = hdr.Note2;
                entServicePurchaseHDR.Note3 = hdr.Note3;
                entServicePurchaseHDR.Note4 = hdr.Note4;
                entServicePurchaseHDR.Note5 = hdr.Note5;

                entServicePurchaseHDR.Transport = hdr.Transport;
                entServicePurchaseHDR.Cases = hdr.Cases;
                entServicePurchaseHDR.Notes = hdr.Notes;

                txtPartyName.Text = hdr.PartysName;
                txtPartyVno.Text = hdr.PartysVno;
                dtPartyVoucherDate.Value = hdr.PartyVoucherDate.ToDateTime();
                txtRemarks.Text = hdr.Remarks;
                entServicePurchaseHDR.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<ServicePurchaseOrderAdjustment> entServicePurchaseOrderAdjustments = db.ServicePurchaseOrderAdjustments.Where(x => x.FK_ServicePurchaseOrderHDRID == ipurchaseOrderHdrID).ToList();
                entServicePurchaseAdjustments.Clear();
                foreach (ServicePurchaseOrderAdjustment adj in entServicePurchaseOrderAdjustments)
                {
                    ServicePurchaseAdjustment piAdj = new ServicePurchaseAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_ServicePurchaseHDRID = entServicePurchaseHDR.id;
                    entServicePurchaseAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<ServicePurchaseOrderAnalysisDTL> entServicePurchaseOrderAnalysis = db.ServicePurchaseOrderAnalysisDTLs.Where(x => x.FK_ServicePurchaseOrderHDRID == ipurchaseOrderHdrID).ToList();
                entServicePurchaseAnalysisDTLs.Clear();
                foreach (ServicePurchaseOrderAnalysisDTL analysis in entServicePurchaseOrderAnalysis)
                {
                    ServicePurchaseAnalysisDTL piAnalysis = new ServicePurchaseAnalysisDTL();
                    CopyData(analysis, piAnalysis);
                    piAnalysis.FK_ServicePurchaseHDRID = entServicePurchaseHDR.id;
                    entServicePurchaseAnalysisDTLs.Add(piAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entServicePurchaseDTLs.Clear();
            foreach (DataRow drow in purchaseOrderList)
            {
                if (drow["CurrentOrderQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                ServicePurchaseOrderDTL Orderdtl = db.ServicePurchaseOrderDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iServiceID = Orderdtl.FK_ServiceID.toInt32();
                Service service = db.Services.Where(x => x.id == iServiceID).SingleOrDefault();
                ServicePurchaseDTL ServicepurchaseDtl = new ServicePurchaseDTL();
                ServicepurchaseDtl.FK_ServiceID = Orderdtl.FK_ServiceID;
                ServicepurchaseDtl.ServicePurchaseOrderHDRID = Orderdtl.FK_ServicePurchaseOrderHDRID;
                ServicepurchaseDtl.ServicePurchaseOrderDTLID = Orderdtl.id;
                ServicepurchaseDtl.ServiceCode = service.ServiceCode;
                ServicepurchaseDtl.ServiceName = service.ServiceName;
                ServicepurchaseDtl.Rate = Orderdtl.Rate;
                ServicepurchaseDtl.Qty = drow["CurrentOrderQty"].ToString().ToDecimal();
                ServicepurchaseDtl.Amount = Orderdtl.Amount;
                ServicepurchaseDtl.SlabDiscountPerc = Orderdtl.SlabDiscountPerc;
                ServicepurchaseDtl.SlabDiscount = Orderdtl.SlabDiscount;
                ServicepurchaseDtl.AddnlDiscount = Orderdtl.AddnlDiscount;
                ServicepurchaseDtl.TaxableAmount = Orderdtl.TaxableAmount;
                ServicepurchaseDtl.CGSTPerc = Orderdtl.CGSTPerc;
                ServicepurchaseDtl.CGSTAmount = Orderdtl.CGSTAmount;
                ServicepurchaseDtl.SGSTPerc = Orderdtl.SGSTPerc;
                ServicepurchaseDtl.SGSTAmount = Orderdtl.SGSTAmount;
                ServicepurchaseDtl.IGSTPerc = Orderdtl.IGSTPerc;
                ServicepurchaseDtl.IGSTPerc = Orderdtl.IGSTPerc;
                ServicepurchaseDtl.VATPerc = Orderdtl.VATPerc;
                ServicepurchaseDtl.VATAmount = Orderdtl.VATAmount;
                ServicepurchaseDtl.ExcisePerc = Orderdtl.ExcisePerc;
                ServicepurchaseDtl.ExciseAmount = Orderdtl.ExciseAmount;
                ServicepurchaseDtl.Tax1Perc = Orderdtl.Tax1Perc;
                ServicepurchaseDtl.Tax1Amount = Orderdtl.Tax1Amount;
                ServicepurchaseDtl.Tax2Perc = Orderdtl.Tax2Perc;
                ServicepurchaseDtl.Tax2Amount = Orderdtl.Tax2Amount;
                ServicepurchaseDtl.Tax3Perc = Orderdtl.Tax3Perc;
                ServicepurchaseDtl.Tax3Amount = Orderdtl.Tax3Amount;
                ServicepurchaseDtl.AddnlTaxPerc = Orderdtl.AddnlTaxPerc;
                ServicepurchaseDtl.AddnlTaxAmount = Orderdtl.AddnlTaxAmount;
                ServicepurchaseDtl.InclusiveRate = Orderdtl.InclusiveRate;
                ServicepurchaseDtl.NetAmount = Orderdtl.NetAmount;
                //  purchaseDtl.FK_ProductRateID = Orderdtl.FK_ProductRateID;
                ServicepurchaseDtl.DiscountPerc = Orderdtl.DiscountPerc;
                ServicepurchaseDtl.SpcialDiscount = Orderdtl.SpcialDiscount;
                ServicepurchaseDtl.AddnlDiscPerc = Orderdtl.AddnlDiscPerc;
                ServicepurchaseDtl.ItemNote = Orderdtl.ItemNote;
                entServicePurchaseDTLs.Add(ServicepurchaseDtl);
            }
            BindGrid();
            #endregion
			//this.fnDisableCRUD();
			//EditButton.Enabled = false;
			//SaveButton.Enabled = true;
			//btnAdditional.Enabled = true;
			//btnAdjustment.Enabled = true;
			//btnAnalysis.Enabled = true;
			//btnAgainstPO.Enabled = true;
			cmbParty.Enabled = false;
			dgDetails.Enabled = false;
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
        #endregion

        private void ServicePurchaseInvoiceView_Load(object sender, EventArgs e)
        {

        }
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
