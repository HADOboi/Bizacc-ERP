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
    public partial class ServiceSalesOrderView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Service> entServices;
        List<ServiceSalesOrderDTL> entServiceSalesOrderDTLs;
        List<ServiceSalesOrderDTL> entOldServiceSalesOrderDTLs;
        List<ServiceSalesOrderAdjustment> entServiceSalesOrderAdjustments;
        List<ServiceSalesOrderAdjustment> entOldServiceSalesOrderAdjustments;
        List<ServiceSalesOrderAnalysisDTL> entServiceSalesOrderAnalysisDTLs;
        List<ServiceSalesOrderAnalysisDTL> entOldServiceSalesOrderAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        List<Employee> entServiceMans;
        ServiceSalesOrderHDR entServiceSalesOrderHDR;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entSalesAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        VoucherHDR entVoucherHdr;
        atLocalSettings localSett;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultServiceSalesAccount;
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
                decimal _GTSValue = entServiceSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServiceSalesOrderDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entServiceSalesOrderDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entServiceSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServiceSalesOrderDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entServiceSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServiceSalesOrderDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else
            {
                lblGross.Value = entServiceSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //ServiceSalesOrderDTL.AddnlDiscount = (ServiceSalesOrderDTL.GrossAmount - (ServiceSalesOrderDTL.SlabDiscount + ServiceSalesOrderDTL.SpcialDiscount)) * ServiceSalesOrderDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServiceSalesOrderDTL.AddnlDiscount = (ServiceSalesOrderDTL.GrossAmount - ServiceSalesOrderDTL.SlabDiscount) * ServiceSalesOrderDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServiceSalesOrderDTL.AddnlDiscount = (ServiceSalesOrderDTL.GrossAmount - ServiceSalesOrderDTL.SpcialDiscount) * ServiceSalesOrderDTL.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);   
            }
			CalcGrand(blnFromPercentage);
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (entServiceSalesOrderDTLs.Count <= 0) { return; }
            lblGross.Value = entServiceSalesOrderDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (ServiceSalesOrderDTL ServiceSalesOrderDTL in entServiceSalesOrderDTLs)
            {
                if (ServiceSalesOrderDTL.FK_ServiceID != null)
                {
                    ServiceSalesOrderDTL.GrossAmount = (ServiceSalesOrderDTL.Qty * ServiceSalesOrderDTL.Rate).ToDecimal();
                    ServiceSalesOrderDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    ServiceSalesOrderDTL.AddnlDiscount = ServiceSalesOrderDTL.GrossAmount * ServiceSalesOrderDTL.AddnlDiscPerc / 100;
                    ServiceSalesOrderDTL.AddnlDiscount = Math2.Round(ServiceSalesOrderDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    ServiceTaxCalculations(ServiceSalesOrderDTL);
                }
            }
            dgDetails.Refresh();
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = entServiceSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                ServiceSalesOrderDTL pdtl = entServiceSalesOrderDTLs.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
                ServiceTaxCalculations(pdtl, null, false);
                dgDetails.Refresh();
            }
            else
            {
                txtAddDiscAmount.Value = entServiceSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
            }
        }
        #endregion
		private void ServiceTaxCalculations(ServiceSalesOrderDTL serviceSalesOrderDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
		{
			aniHelper.ServiceTaxCalculations(serviceSalesOrderDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.ServiceSalesInvoice, cell, cmbServiceType.SelectedValue.ToInt32(), blnUpdateAddDiscAmount);
		}
        
        #endregion
        #region Constructor
        public ServiceSalesOrderView()
        {
            InitializeComponent();
            dgDetails.sGridID = "2DA7E8D2-88FC-48D9-8309-B120981A6A79";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            iContextID = (int)EnContextID.ANI_ServiceSalesOrderView;
            bindServiceSalesOrderDTL.AddingNew += new AddingNewEventHandler(bindServiceSalesOrderDTL_AddingNew);
            localSett = new atLocalSettings();
        }
        void bindServiceSalesOrderDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindServiceSalesOrderDTL.Count)
            {
                bindServiceSalesOrderDTL.RemoveAt(bindServiceSalesOrderDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServiceSalesOrderHDRs.OrderByDescending(x => x.id)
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
            int _id = db.ServiceSalesOrderHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int ServiceSalesOrderHDRID)
        {
                db = atContext.CreateContext();
                
                entServiceSalesOrderHDR = db.ServiceSalesOrderHDRs.Where(x => x.id == ServiceSalesOrderHDRID).SingleOrDefault();
            if (entServiceSalesOrderHDR != null)
            {
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entServiceSalesOrderHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entServiceSalesOrderHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesAccount
                if (entSalesAccounts.Where(x => x.id == entServiceSalesOrderHDR.FK_ServiceSalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entServiceSalesOrderHDR.FK_ServiceSalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entServiceSalesOrderHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entServiceSalesOrderHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Serviceman
                if (entServiceSalesOrderHDR.FK_ServiceManID != null)
                {
                    if (entServiceMans.Where(x => x.id == entServiceSalesOrderHDR.FK_ServiceManID).ToList().Count == 0)
                    {
                        Employee _Serviceman = new Employee();
                        _Serviceman = db.Employees.Where(x => x.id == entServiceSalesOrderHDR.FK_ServiceManID).SingleOrDefault();
                        entServiceMans.Add(_Serviceman);
                        objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                    }
                }
                #endregion
                #endregion

                txtVoucherNo.Text = entServiceSalesOrderHDR.VoucherNo;
                dtVoucherDate.Value = entServiceSalesOrderHDR.VoucherDate.Value;
                txtRemarks.Text = entServiceSalesOrderHDR.Remarks;
                cmbDepot.SelectedValue = entServiceSalesOrderHDR.FK_DepoBranchID.toInt32();
                txtAdnlRoundoff.Value = entServiceSalesOrderHDR.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entServiceSalesOrderHDR.FK_CashAccountID.toInt32();
                cmbSalesAccount.SelectedValue = entServiceSalesOrderHDR.FK_ServiceSalesAccountID.toInt32();
                cmbCurrency.SelectedValue = entServiceSalesOrderHDR.FK_CurrencyHdrID.toInt32();
                cmbServiceType.SelectedValue = entServiceSalesOrderHDR.FK_ServiceSalesType.toInt32();
                cmbServiceMan.SelectedValue = entServiceSalesOrderHDR.FK_ServiceManID.toInt32();
                txtMobileNumber.Text = entServiceSalesOrderHDR.MobileNumber;
                if (!entServiceSalesOrderHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entServiceSalesOrderHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entServiceSalesOrderHDR.ExRate.ToDecimal();
                txtDueDays.Value = entServiceSalesOrderHDR.DueDays.ToDecimal();
                txtPartyName.Text = entServiceSalesOrderHDR.PartysName;
                
                txtRemarks.Text = entServiceSalesOrderHDR.Remarks;
                txtAddDiscAmount.Value = entServiceSalesOrderHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entServiceSalesOrderHDR.AddnlDiscountPerc.ToDecimal();
                
                var CurrentDtl = (from pdtl in db.ServiceSalesOrderDTLs
                                  join prd in db.Services on pdtl.FK_ServiceID equals prd.id
                                  where pdtl.FK_ServiceSalesOrderHDRID == entServiceSalesOrderHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ServiceCode = x.prd.ServiceCode;
                    x.pdtl.ServiceName = x.prd.ServiceName;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                });
                entServiceSalesOrderDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldServiceSalesOrderDTLs = new List<ServiceSalesOrderDTL>(entServiceSalesOrderDTLs);
                entServiceSalesOrderAdjustments = db.ServiceSalesOrderAdjustments.Where(x => x.FK_ServiceSalesOrderHDRID == entServiceSalesOrderHDR.id).ToList();
                entOldServiceSalesOrderAdjustments = new List<ServiceSalesOrderAdjustment>(entServiceSalesOrderAdjustments);
                entServiceSalesOrderAnalysisDTLs = db.ServiceSalesOrderAnalysisDTLs.Where(x => x.FK_ServiceSalesOrderHDRID == entServiceSalesOrderHDR.id).ToList();
                entOldServiceSalesOrderAnalysisDTLs = new List<ServiceSalesOrderAnalysisDTL>(entServiceSalesOrderAnalysisDTLs);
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
            entCashorParty = aniHelper.GetCashorPartyEntity(db);
            entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 50)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entServiceMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan && x.Status == 1).ToList();
            entServiceSalesOrderHDR = new ServiceSalesOrderHDR();
			entSalesType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entServiceSalesOrderDTLs = db.ServiceSalesOrderDTLs.Where("1=2").ToList();
            entOldServiceSalesOrderDTLs = new List<ServiceSalesOrderDTL>(entServiceSalesOrderDTLs);
            entServiceSalesOrderAdjustments = db.ServiceSalesOrderAdjustments.Where("1=2").ToList();
            entOldServiceSalesOrderAdjustments = new List<ServiceSalesOrderAdjustment>(entServiceSalesOrderAdjustments);
            entServiceSalesOrderAnalysisDTLs = db.ServiceSalesOrderAnalysisDTLs.Where("1=2").ToList();
            entOldServiceSalesOrderAnalysisDTLs = new List<ServiceSalesOrderAnalysisDTL>(entServiceSalesOrderAnalysisDTLs);
            
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
            objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbServiceType, entSalesType, "Name", "id");
            objLib.fnFillCombo(ref cmbServiceMan, entServiceMans, "Name", "id");
        }
        private void CalcRowAmount()
        {
			ServiceSalesOrderDTL ServiceSalesOrderDTL = new ServiceSalesOrderDTL();
			ServiceSalesOrderDTL = getCurrent();
			ServiceTaxCalculations(ServiceSalesOrderDTL, dgDetails.CurrentCell);
        }
        private void ApplyLoginUserSettings()
        {
            cmbDepot.Enabled = !GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            cmbSalesAccount.Enabled = !GlobalFunctions.blnUsrLockServiceSalesAccount;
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
                entServiceSalesOrderHDR = new ServiceSalesOrderHDR();  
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
            int iServiceTypeID = cmbServiceType.SelectedValue == null ? 0 : cmbServiceType.SelectedValue.ToString().ToInt32();
            int iDepoID = cmbDepot.SelectedValue == null ? 0 : cmbDepot.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServiceSalesOrder, iServiceTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcGrand(bool blnUpdateAddDiscAmount = true)
        {
            if (entServiceSalesOrderDTLs.Count > 0)
            {
                lblGross.Value = entServiceSalesOrderDTLs.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entServiceSalesOrderDTLs.Sum(x => x.Qty).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entServiceSalesOrderDTLs.Sum(X => X.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entServiceSalesOrderDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entServiceSalesOrderDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entServiceSalesOrderDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entServiceSalesOrderDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entServiceSalesOrderDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entServiceSalesOrderDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entServiceSalesOrderDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entServiceSalesOrderDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entServiceSalesOrderDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entServiceSalesOrderDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entServiceSalesOrderDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entServiceSalesOrderDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;
                lblNetTot.Value = entServiceSalesOrderDTLs.Sum(x => x.NetAmount).ToDecimal();
                lblGrandTotal.Value = entServiceSalesOrderDTLs.Sum(x => x.NetAmount).ToDecimal()+txtAdjustment.Value;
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
            ServiceSalesOrderDTL ServiceSalesOrderDTL = getCurrent();
            if (ServiceSalesOrderDTL != null)
            {
                txtSalesRate.Text = getSalesRate(ServiceSalesOrderDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                ServiceSalesOrderDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            ServiceSalesOrderDTL ServiceSalesOrderDTL = getCurrent();
            if (ServiceSalesOrderDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(ServiceSalesOrderDTL.Rate.ToDecimal(),ServiceSalesOrderDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                ServiceSalesOrderDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.ServiceSalesInvoice).Single().NoofDecimals.ToString2();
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

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServiceSalesOrder);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffinService;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffinService;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameinServiceSales;
            lblPartyName.Visible = GlobalFunctions.blnPartyNameinServiceSales;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;

            cmbServiceMan.Visible = GlobalFunctions.blnShowServiceManInServiceInvoices;
            lblServiceMan.Visible = GlobalFunctions.blnShowServiceManInServiceInvoices;
            lblMobileNumber.Visible = GlobalFunctions.blnShowMobileNumberInServices;
            txtMobileNumber.Visible = GlobalFunctions.blnShowMobileNumberInServices;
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
            iDefaultServiceSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.ServiceSalesAccount).Single().Value.toInt32();

        }
        private void ApplyDefaultSettingstoCombos()
        {
            cmbCurrency.SelectedValue = iCurrencyID;
            cmbParty.SelectedValue = iDefaultCash;
            cmbSalesAccount.SelectedValue = iDefaultServiceSalesAccount;
            cmbDepot.SelectedValue = iDefaultDepo;
        }
        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entServiceSalesOrderAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entServiceSalesOrderAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (ServiceSalesOrderDTL dtl in entServiceSalesOrderDTLs) 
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
            foreach (ServiceSalesOrderAdjustment adj in entServiceSalesOrderAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();
            txtAddDiscAmount.Value = entServiceSalesOrderDTLs.Sum(X=>X.AddnlDiscount).ToDecimal();
            CalcGrand();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entServiceSalesOrderAnalysisDTLs.Count == 0)
            {
                entServiceSalesOrderAnalysisDTLs.Add(new ServiceSalesOrderAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (ServiceSalesOrderAnalysisDTL dtl in entServiceSalesOrderAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage/ 100).ToDecimal();
            }
        }
        private void DeleteInvoice()
        {
            foreach (ServiceSalesOrderDTL ServiceSalesOrderDTL in entServiceSalesOrderDTLs)
            {
                if (ServiceSalesOrderDTL.FK_ServiceID != null)
                    db.ServiceSalesOrderDTLs.DeleteObject(ServiceSalesOrderDTL);
            }
            foreach (ServiceSalesOrderAdjustment purchaseAdj in entServiceSalesOrderAdjustments)
            {
                db.ServiceSalesOrderAdjustments.DeleteObject(purchaseAdj);
            }
            foreach (ServiceSalesOrderAnalysisDTL purchaseAnalysis in entServiceSalesOrderAnalysisDTLs)
            {
                db.ServiceSalesOrderAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            aniHelper.DeleteVoucher(entServiceSalesOrderHDR.FK_VoucherHdrID, ref db);
            
            db.ServiceSalesOrderHDRs.DeleteObject(entServiceSalesOrderHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entServiceSalesOrderHDR.Cancelled = true;
            aniHelper.DeleteVoucher(entServiceSalesOrderHDR.FK_VoucherHdrID, ref db);
            db.ObjectStateManager.ChangeObjectState(entServiceSalesOrderHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
       
        private void fillServiceByCodeInCurrentRow()
        {
            if (dgDetails.CurrentCell.Value == null) { return; }
            int _ServiceID = 0;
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
                if (!bindServiceSalesOrderDTL.AllowNew) { return; }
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
        private ServiceSalesOrderDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    ServiceSalesOrderDTL ServiceSalesOrderDTL = (ServiceSalesOrderDTL)dgDetails.CurrentRow.DataBoundItem;
                    return ServiceSalesOrderDTL;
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
                bindServiceSalesOrderDTL.DataSource = null;
                bindServiceSalesOrderDTL.DataSource = entServiceSalesOrderDTLs;
                dgDetails.DataSource = bindServiceSalesOrderDTL;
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
                
                entServiceSalesOrderDTLs = db.ServiceSalesOrderDTLs.Where("1=2").ToList();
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
                cmbServiceType.Visible = GlobalFunctions.blnShowSalesType;
				lblServiceType.Visible = GlobalFunctions.blnShowSalesType;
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
                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInServiceSales;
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
            ServiceSalesOrderDTL pdtl = getCurrent();
            if (pdtl.Qty == null)
            {
                pdtl.Qty = 1;
            }
            Service service=db.Services.Where(x => x.id == _ServiceID).Single();
            pdtl.ServiceCode = service.ServiceCode;
            pdtl.ServiceName = service.ServiceName;
            pdtl.FK_ServiceID = _ServiceID;
			pdtl.Rate = service.SalesRate / txtExRate.Value2;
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
		private bool ServiceSalesOrderView_atAfterSave(object source)
		{
			if(GlobalFunctions.blnPrintWhileSavingSales)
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
                this.Text = MessageKeys.MsgServiceSalesOrder;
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
            if (cmbServiceType.SelectedValue == null)
            {
                errProvider.SetError(cmbServiceType, MessageKeys.MsgServiceTypeMustBeSelected);
                return false;
            }
            if (entServiceSalesOrderHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Sales Order", entServiceSalesOrderHDR.id, cmbServiceType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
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
                if (entServiceSalesOrderDTLs.Where(x => x.FK_ServiceID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbDepot.SelectedValue == null) { errProvider.SetError(cmbDepot, MessageKeys.MsgDepoMustbeSelected); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbDepot, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                if (cmbServiceType.SelectedValue == null) { errProvider.SetError(cmbServiceType, MessageKeys.MsgServicePurchaseTypeMustBeSelected); cmbServiceType.Focus(); return false; }
                if (cmbSalesAccount.SelectedValue == null) { errProvider.SetError(cmbSalesAccount, MessageKeys.MsgServicePurchaseAccountMustBeSelected); cmbSalesAccount.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    ServiceSalesOrderDTL ServiceSalesOrderDTL = (ServiceSalesOrderDTL)drow.DataBoundItem;
                    if (ServiceSalesOrderDTL != null && ServiceSalesOrderDTL.FK_ServiceID != null)
                    {
                        if (ServiceSalesOrderDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate)
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ServiceSalesOrderDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate) 
                        { 
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false; 
                        }
                        if (ServiceSalesOrderDTL.Qty == null) 
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((ServiceSalesOrderDTL.Qty.ToDecimal() + ServiceSalesOrderDTL.FreeQty.ToDecimal()) == 0)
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
                #region Voucher Sanctioning
                if (!blnSanctioningRequired)
                {
                    entServiceSalesOrderHDR.Sanctioned = true;
                }
                else
                {
                    entServiceSalesOrderHDR.Sanctioned = false;
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                entServiceSalesOrderHDR.ContextID = iContextID;
                entServiceSalesOrderHDR.LocationID = GlobalFunctions.LoginLocationID;
                entServiceSalesOrderHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entServiceSalesOrderHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entServiceSalesOrderHDR.VoucherNo = txtVoucherNo.Text;
                entServiceSalesOrderHDR.VoucherDate = dtVoucherDate.Value;
                entServiceSalesOrderHDR.Remarks = txtRemarks.Text;
                entServiceSalesOrderHDR.FK_DepoBranchID = cmbDepot.SelectedValue.ToString2().ToInt32();
                entServiceSalesOrderHDR.GrandTotal = lblGrandTotal.Value;
                entServiceSalesOrderHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                if (cmbServiceMan.SelectedValue != null)
                {
                    entServiceSalesOrderHDR.FK_ServiceManID = cmbServiceMan.SelectedValue.ToString().ToInt32();
                }
                entServiceSalesOrderHDR.MobileNumber = txtMobileNumber.Text;
                entServiceSalesOrderHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entServiceSalesOrderHDR.FK_PartyHdrID = null;

                entServiceSalesOrderHDR.FK_ServiceSalesType = cmbServiceType.SelectedValue.ToString2().ToInt32();
                entServiceSalesOrderHDR.FK_ServiceSalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
                entServiceSalesOrderHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entServiceSalesOrderHDR.ExRate = txtExRate.Value2;
                entServiceSalesOrderHDR.DueDays = txtDueDays.Value;
                entServiceSalesOrderHDR.PartysName = txtPartyName.Text;
                entServiceSalesOrderHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entServiceSalesOrderHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                if (NewRecord)
                {
                    db.ServiceSalesOrderHDRs.AddObject(entServiceSalesOrderHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServiceSalesOrderHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldServiceSalesOrderDTLs.Select(x => new { id = x.id });
                var a2 = entServiceSalesOrderDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ServiceSalesOrderDTL delItem = entOldServiceSalesOrderDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ServiceSalesOrderDTLs.DeleteObject(delItem);
                    entServiceSalesOrderDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldServiceSalesOrderAdjustments.Select(x => new { id = x.id });
                var ad2 = entServiceSalesOrderAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    ServiceSalesOrderAdjustment addelItem = entOldServiceSalesOrderAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.ServiceSalesOrderAdjustments.DeleteObject(addelItem);
                    entServiceSalesOrderAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldServiceSalesOrderAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entServiceSalesOrderAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ServiceSalesOrderAnalysisDTL andelItem = entOldServiceSalesOrderAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ServiceSalesOrderAnalysisDTLs.DeleteObject(andelItem);
                    entServiceSalesOrderAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (ServiceSalesOrderAdjustment adjustmentDtl in entServiceSalesOrderAdjustments)
                {
                        adjustmentDtl.FK_ServiceSalesOrderHDRID = entServiceSalesOrderHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.ServiceSalesOrderAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.ServiceSalesOrderAdjustments.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (ServiceSalesOrderAnalysisDTL anlysisdtl in entServiceSalesOrderAnalysisDTLs)
                {
                    anlysisdtl.FK_ServiceSalesOrderHDRID = entServiceSalesOrderHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ServiceSalesOrderAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ServiceSalesOrderAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating ServiceSalesOrderDTLs
                foreach (ServiceSalesOrderDTL ServiceSalesOrderDTL in bindServiceSalesOrderDTL.List)
                {
                    if (ServiceSalesOrderDTL.FK_ServiceID != null)
                    {
                        ServiceSalesOrderDTL.FK_ServiceSalesOrderHDRID = entServiceSalesOrderHDR.id;
                        ServiceSalesOrderDTL.ContextID = iContextID;
                        ServiceSalesOrderDTL.LocationID = GlobalFunctions.LoginLocationID;
                        ServiceSalesOrderDTL.LoginUserID = GlobalFunctions.LoginUserID;

                        if (db.ServiceSalesOrderDTLs.Where(x => x.id == ServiceSalesOrderDTL.id).ToList().Count == 0)
                        {
                            db.ServiceSalesOrderDTLs.AddObject(ServiceSalesOrderDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(ServiceSalesOrderDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.ServiceSalesOrder, entServiceSalesOrderHDR.id);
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
					if(updEx.InnerException.Message.Contains("UC_ServiceSalesOrderVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbServiceType.SelectedValue.ToInt32();
                            ServiceSalesOrderHDR _ServiceSales = db.ServiceSalesOrderHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_ServiceSalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_ServiceSales != null)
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
                e.MVTransactionType =(int)ENMVMTTransactionType.ServiceSalesOrder;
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
		private void ServiceSalesOrderView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            ApplyLoginUserSettings();
		}
		private bool ServiceSalesOrderView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entServiceSalesOrderHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.ServiceSalesOrder, dtVoucherDate.Value, entServiceSalesOrderHDR.id))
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
            if (dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                //fillServiceByCodeInCurrentRow();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                ServiceSalesOrderDTL pdtl = getCurrent();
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
           
            ServiceSalesOrderDTL ServiceSalesOrderDTL = getCurrent();
            if (ServiceSalesOrderDTL != null)
            {
                txtSalesRate.Text = ServiceSalesOrderDTL.SalesRate.ToString(NumberFormat);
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
                    entServiceSalesOrderDTLs.Insert(dgDetails.CurrentRow.Index, new ServiceSalesOrderDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            ServiceSalesOrderDTL pdtl = (ServiceSalesOrderDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
			atACC.ADM.Masters.PartyView frm = new ADM.Masters.PartyView(true);
			frm.EditButton.Enabled = false;
			frm.NewButton.Enabled = false;
			frm.DeleteButton.Enabled = false;
			frm.SearchButton.Enabled = false;
			if(frm.ShowDialog() == DialogResult.OK)
			{
				if(frm.CurrentParty != null)
				{
					AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == frm.CurrentParty.FK_Account).SingleOrDefault();
					if(accountLedger != null)
					{
						entCashorParty.Add(accountLedger);
					}
					objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
					cmbParty.SelectedValue = frm.CurrentParty.FK_Account;
				}
			}
		}
        private void txtprofitperc_KeyUp(object sender, KeyEventArgs e)
        {
            CalcSalesRate();
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            ServiceSalesOrderDTL ServiceSalesOrderDTL = getCurrent();
            if (ServiceSalesOrderDTL != null)
            {
                ServiceSalesOrderDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            frmServiceSalesOrderAdditional frm = new frmServiceSalesOrderAdditional(entServiceSalesOrderHDR);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            ServiceSalesOrderAdjustmentView frm = new ServiceSalesOrderAdjustmentView(entServiceSalesOrderAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
                CalcGrand();
            }
        }
        private void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ServiceSalesOrderDTL dtl in entServiceSalesOrderDTLs)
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
                frmServiceSalesOrderAnalysis frm = new frmServiceSalesOrderAnalysis(entServiceSalesOrderAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
            if (entServiceSalesOrderHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            btnAdditional.Enabled = true;
        }
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            SalesSettings sett = new SalesSettings();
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
