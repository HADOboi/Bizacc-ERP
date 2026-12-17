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
    public partial class ServiceSalesInvoiceView :  SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Service> entServices;
        List<ServiceSalesDTL> entServiceSalesDTLs;
        List<ServiceSalesDTL> entOldServiceSalesDTLs;
        List<ServiceSalesAdjustment> entServiceSalesAdjustments;
        List<ServiceSalesAdjustment> entOldServiceSalesAdjustments;
        List<ServiceSalesAnalysisDTL> entServiceSalesAnalysisDTLs;
        List<ServiceSalesAnalysisDTL> entOldServiceSalesAnalysisDTLs;
        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        List<Employee> entServiceMans;
        ServiceSalesHDR entServiceSalesHDR;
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
        List<OrderServiceSalesMapping> entOrderServiceSalesMappingsOld;
		string sKeyChar = "";
        bool isDialogMode = false;
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
        int? _iServiceSalesInvoiceID, _iPartyAccID;
        #endregion
        #region Public Properties
        public int SelectedVoucherID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public decimal SelectedVoucherGrandTotal { get; set; }
        #endregion
        #region SlabCalculations
        #region AdditionalDiscount Calculations
        private void CalculateAdditionalDiscountPercentage()
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                decimal _GTSValue = entServiceSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServiceSalesDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal() + entServiceSalesDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTSValue), NumberFormat.Substring(1, 1).ToInt32());
                //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                decimal _GTValue = entServiceSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServiceSalesDTLs.Sum(x => x.SlabDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GTValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                decimal _GSValue = entServiceSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal() - (entServiceSalesDTLs.Sum(x => x.SpcialDiscount).ToString().ToDecimal());
                txtAddDiscPerc.Value = Math2.Round(((txtAddDiscAmount.Value * 100) / _GSValue), NumberFormat.Substring(1, 1).ToInt32());
                // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
            }
            else
            {
                lblGross.Value = entServiceSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();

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
                //ServiceSalesDTL.AddnlDiscount = (ServiceSalesDTL.GrossAmount - (ServiceSalesDTL.SlabDiscount + ServiceSalesDTL.SpcialDiscount)) * ServiceSalesDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServiceSalesDTL.AddnlDiscount = (ServiceSalesDTL.GrossAmount - ServiceSalesDTL.SlabDiscount) * ServiceSalesDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                SplitAddnlDiscountGross(blnFromPercentage);
                // ServiceSalesDTL.AddnlDiscount = (ServiceSalesDTL.GrossAmount - ServiceSalesDTL.SpcialDiscount) * ServiceSalesDTL.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);   
            }
			CalcGrand(blnFromPercentage);
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (entServiceSalesDTLs.Count <= 0) { return; }
            lblGross.Value = entServiceSalesDTLs.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (ServiceSalesDTL ServiceSalesDTL in entServiceSalesDTLs)
            {
                if (ServiceSalesDTL.FK_ServiceID != null)
                {
                    ServiceSalesDTL.GrossAmount = (ServiceSalesDTL.Qty * ServiceSalesDTL.Rate).ToDecimal();
                    ServiceSalesDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    ServiceSalesDTL.AddnlDiscount = ServiceSalesDTL.GrossAmount * ServiceSalesDTL.AddnlDiscPerc / 100;
                    ServiceSalesDTL.AddnlDiscount = Math2.Round(ServiceSalesDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    ServiceTaxCalculations(ServiceSalesDTL);
                }
            }
            dgDetails.Refresh();
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = entServiceSalesDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDiscAmount.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                ServiceSalesDTL pdtl = entServiceSalesDTLs.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
                ServiceTaxCalculations(pdtl, null, false);
                dgDetails.Refresh();
            }
            else
            {
                txtAddDiscAmount.Value = entServiceSalesDTLs.Sum(x => x.AddnlDiscount).ToDecimal();
            }
        }
        #endregion
		private void ServiceTaxCalculations(ServiceSalesDTL serviceSalesDTL, DataGridViewCell cell = null, bool blnUpdateAddDiscAmount = true)
		{
			aniHelper.ServiceTaxCalculations(serviceSalesDTL, dtVoucherDate.Value, db, ENMVMTTransactionType.ServiceSalesInvoice, cell, cmbServiceType.SelectedValue.ToInt32(), blnUpdateAddDiscAmount);
		}
        
        #endregion
        #region Constructor
        public ServiceSalesInvoiceView()
        {
            InitializeComponent();
            dgDetails.sGridID = "F4D707CC-9A66-4F13-AA62-7120A1A6E20E";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            iContextID = (int)EnContextID.ANI_ServiceSalesInvoiceView;
            bindServiceSalesDTL.AddingNew += new AddingNewEventHandler(bindServiceSalesDTL_AddingNew);
            localSett = new atLocalSettings();
        }
        public ServiceSalesInvoiceView(int? VoucherID) : this()
        {
            //InitializeComponent();
            isDialogMode = true;
            if (VoucherID != null)
            {
                SelectedVoucherID = VoucherID.Value;
            }
        }
        public ServiceSalesInvoiceView(int? iServiceSalesInvoiceID,int? iPartyAccID):this()
        {
            _iServiceSalesInvoiceID = iServiceSalesInvoiceID;
            _iPartyAccID = iPartyAccID;
        }
        void bindServiceSalesDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindServiceSalesDTL.Count)
            {
                bindServiceSalesDTL.RemoveAt(bindServiceSalesDTL.Count - 1);
            }

        }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServiceSalesHDRs.OrderByDescending(x => x.id)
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
            int _id = db.ServiceSalesHDRs.Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int ServiceSalesHDRID)
        {
                db = atContext.CreateContext();
                
                entServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.id == ServiceSalesHDRID).SingleOrDefault();
            if (entServiceSalesHDR != null)
            {
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entServiceSalesHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entServiceSalesHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #region SalesAccount
                if (entSalesAccounts.Where(x => x.id == entServiceSalesHDR.FK_ServiceSalesAccountID).ToList().Count == 0)
                {
                    AccountLedger _SalesAcc = new AccountLedger();
                    _SalesAcc = db.AccountLedgers.Where(x => x.id == entServiceSalesHDR.FK_ServiceSalesAccountID).SingleOrDefault();
                    entSalesAccounts.Add(_SalesAcc);
                    objLib.fnFillCombo(ref cmbSalesAccount, entSalesAccounts, "LedgerName", "id");
                }
                #endregion

                #region Depot
                if (entdepoBranches.Where(x => x.id == entServiceSalesHDR.FK_DepoBranchID).ToList().Count == 0)
                {
                    Branch _Depot = new Branch();
                    _Depot = db.Branches.Where(x => x.id == entServiceSalesHDR.FK_DepoBranchID).SingleOrDefault();
                    entdepoBranches.Add(_Depot);
                    objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                }
                #endregion

                #region Serviceman
                if (entServiceSalesHDR.FK_ServiceManID != null)
                {
                    if (entServiceMans.Where(x => x.id == entServiceSalesHDR.FK_ServiceManID).ToList().Count == 0)
                    {
                        Employee _Serviceman = new Employee();
                        _Serviceman = db.Employees.Where(x => x.id == entServiceSalesHDR.FK_ServiceManID).SingleOrDefault();
                        entServiceMans.Add(_Serviceman);
                        objLib.fnFillCombo(ref cmbDepot, entdepoBranches, "Name", "id");
                    }
                }
                #endregion
                #endregion

                txtVoucherNo.Text = entServiceSalesHDR.VoucherNo;
                dtVoucherDate.Value = entServiceSalesHDR.VoucherDate.Value;
                txtRemarks.Text = entServiceSalesHDR.Remarks;
                cmbDepot.SelectedValue = entServiceSalesHDR.FK_DepoBranchID.toInt32();
                txtAdnlRoundoff.Value = entServiceSalesHDR.AddnlRoundoff.ToDecimal();
                cmbParty.SelectedValue = entServiceSalesHDR.FK_CashAccountID.toInt32();
                cmbSalesAccount.SelectedValue = entServiceSalesHDR.FK_ServiceSalesAccountID.toInt32();
                cmbCurrency.SelectedValue = entServiceSalesHDR.FK_CurrencyHdrID.toInt32();
                cmbServiceType.SelectedValue = entServiceSalesHDR.FK_ServiceSalesType.toInt32();
                cmbServiceMan.SelectedValue = entServiceSalesHDR.FK_ServiceManID.toInt32();
                txtMobileNumber.Text = entServiceSalesHDR.MobileNumber;
                if (!entServiceSalesHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entServiceSalesHDR.Cancelled.toBool())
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
                txtExRate.Value2 = entServiceSalesHDR.ExRate.ToDecimal();
                txtDueDays.Value = entServiceSalesHDR.DueDays.ToDecimal();
                txtPartyName.Text = entServiceSalesHDR.PartysName;
                
                txtRemarks.Text = entServiceSalesHDR.Remarks;
                txtAddDiscAmount.Value = entServiceSalesHDR.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = entServiceSalesHDR.AddnlDiscountPerc.ToDecimal();
                
                var CurrentDtl = (from pdtl in db.ServiceSalesDTLs
                                  join prd in db.Services on pdtl.FK_ServiceID equals prd.id
                                  where pdtl.FK_ServiceSalesHDRID == entServiceSalesHDR.id
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ServiceCode = x.prd.ServiceCode;
                    x.pdtl.ServiceName = x.prd.ServiceName;
                    x.pdtl.GrossAmount = (x.pdtl.Qty * x.pdtl.Rate).ToDecimal();
                });
                entServiceSalesDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x=>x.SlNo).ToList();
                entOldServiceSalesDTLs = new List<ServiceSalesDTL>(entServiceSalesDTLs);
                entServiceSalesAdjustments = db.ServiceSalesAdjustments.Where(x => x.FK_ServiceSalesHDRID == entServiceSalesHDR.id).ToList();
                entOldServiceSalesAdjustments = new List<ServiceSalesAdjustment>(entServiceSalesAdjustments);
                entServiceSalesAnalysisDTLs = db.ServiceSalesAnalysisDTLs.Where(x => x.FK_ServiceSalesHDRID == entServiceSalesHDR.id).ToList();
                entOldServiceSalesAnalysisDTLs = new List<ServiceSalesAnalysisDTL>(entServiceSalesAnalysisDTLs);
                foreach (ServiceSalesDTL stkdtl in entServiceSalesDTLs)
                {
                    if (stkdtl.FK_ServiceID != null)
                    {
                        
                        #region Filling Order Mapping DTL
                        entOrderServiceSalesMappingsOld = db.OrderServiceSalesMappings
                .Where(x => x.FK_ServiceSalesInvoiceHDRID == entServiceSalesHDR.id).ToList();
                        OrderServiceSalesMapping siOrderMapp = entOrderServiceSalesMappingsOld
                            .Where(x => x.FK_ServiceSalesInvoiceHDRID == entServiceSalesHDR.id && x.FK_ServiceSalesInvoiceDTLID == stkdtl.id).SingleOrDefault();
                        if (siOrderMapp != null)
                        {
                            stkdtl.ServiceSalesOrderHDRID = siOrderMapp.FK_ServiceSalesOrderHDRID;
                            stkdtl.ServiceSalesOrderDTLID = siOrderMapp.FK_ServiceSalesOrderDTLID;
                            bindServiceSalesDTL.AllowNew = false;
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
            entCashorParty = aniHelper.GetCashorPartyEntity(db);
            entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 50)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .ToList();
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entServiceMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan && x.Status == 1).ToList();
            entServiceSalesHDR = new ServiceSalesHDR();
			entSalesType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x=>x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x=>x.Name).ToList();
            entServiceSalesDTLs = db.ServiceSalesDTLs.Where("1=2").ToList();
            entOldServiceSalesDTLs = new List<ServiceSalesDTL>(entServiceSalesDTLs);
            entServiceSalesAdjustments = db.ServiceSalesAdjustments.Where("1=2").ToList();
            entOldServiceSalesAdjustments = new List<ServiceSalesAdjustment>(entServiceSalesAdjustments);
            entServiceSalesAnalysisDTLs = db.ServiceSalesAnalysisDTLs.Where("1=2").ToList();
            entOldServiceSalesAnalysisDTLs = new List<ServiceSalesAnalysisDTL>(entServiceSalesAnalysisDTLs);
            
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
			ServiceSalesDTL ServiceSalesDTL = new ServiceSalesDTL();
			ServiceSalesDTL = getCurrent();
			ServiceTaxCalculations(ServiceSalesDTL, dgDetails.CurrentCell);
        }
        private void Clear()
        {
            try
            {
                entServiceSalesHDR = new ServiceSalesHDR();  
                cmbDepot.SelectedIndex = -1;
                bindServiceSalesDTL.AllowNew = true;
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
            int iServiceTypeID = cmbServiceType.SelectedValue == null ? 0 : cmbServiceType.SelectedValue.ToString().ToInt32();
            int iDepoID = cmbDepot.SelectedValue == null ? 0 : cmbDepot.SelectedValue.ToString().ToInt32();
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServiceSalesInvoice, iServiceTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcGrand(bool blnUpdateAddDiscAmount = true)
        {
            if (entServiceSalesDTLs.Count > 0)
            {
                lblGross.Value = entServiceSalesDTLs.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entServiceSalesDTLs.Sum(x => x.Qty).ToDecimal();
				if(blnUpdateAddDiscAmount)
				{
					txtAddDiscAmount.Value = entServiceSalesDTLs.Sum(X => X.AddnlDiscount).ToDecimal();
				}
                lblTotDiscount.Value = (entServiceSalesDTLs.Sum(x => x.SlabDiscount).ToDecimal() + entServiceSalesDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entServiceSalesDTLs.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTotalTax.lblTax1 = entServiceSalesDTLs.Sum(x => x.Tax1Amount).ToDecimal();
                lblTotalTax.lblTax2 = entServiceSalesDTLs.Sum(x => x.Tax2Amount).ToDecimal();
                lblTotalTax.lblTax3 = entServiceSalesDTLs.Sum(x => x.Tax3Amount).ToDecimal();
                lblTotalTax.lblAddnlTax = entServiceSalesDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblTotalTax.lblExciseDuty = entServiceSalesDTLs.Sum(x => x.ExciseAmount).ToDecimal();
                lblTotalTax.lblVAT = entServiceSalesDTLs.Sum(x => x.VATAmount).ToDecimal();
                lblTotalTax.lblCGST = entServiceSalesDTLs.Sum(x => x.CGSTAmount).ToDecimal();
                lblTotalTax.lblSGST = entServiceSalesDTLs.Sum(x => x.SGSTAmount).ToDecimal();
                lblTotalTax.lblIGST = entServiceSalesDTLs.Sum(x => x.IGSTAmount).ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;
                lblNetTot.Value = entServiceSalesDTLs.Sum(x => x.NetAmount).ToDecimal();
                lblGrandTotal.Value = entServiceSalesDTLs.Sum(x => x.NetAmount).ToDecimal()+txtAdjustment.Value;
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
            ServiceSalesDTL ServiceSalesDTL = getCurrent();
            if (ServiceSalesDTL != null)
            {
                txtSalesRate.Text = getSalesRate(ServiceSalesDTL.Rate.ToDecimal(), txtprofitperc.Text.ToDecimal()).ToString(NumberFormat);
                ServiceSalesDTL.SalesRate = txtSalesRate.Text.ToDecimal();
            }
            else
            {
                txtprofitperc.Text = "0.00";
                txtSalesRate.Text = "0.00";
            }
        }
        private void CalcProfitPercentage()
        {
            ServiceSalesDTL ServiceSalesDTL = getCurrent();
            if (ServiceSalesDTL != null)
            {
                txtprofitperc.Text = getProfitPercentage(ServiceSalesDTL.Rate.ToDecimal(),ServiceSalesDTL.SalesRate.ToDecimal()).ToString(NumberFormat);
                ServiceSalesDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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

            blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServiceSalesInvoice);
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lblAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffinService;
            txtAdnlRoundoff.Visible = GlobalFunctions.blnAddnlRoundoffinService;
            lblRoundoff.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            lblroundoffcap.Visible = (GlobalFunctions.strRoundoffSaleses == "" ? false : true);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            txtPartyName.Visible = GlobalFunctions.blnPartyNameinServiceSales;
            lblPartysName.Visible = GlobalFunctions.blnPartyNameinServiceSales;
            lblDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;
            txtDueDays.Visible = GlobalFunctions.blnDueDaysForReceivables;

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
            decimal dblAdd = entServiceSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entServiceSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (ServiceSalesDTL dtl in entServiceSalesDTLs) 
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
            foreach (ServiceSalesAdjustment adj in entServiceSalesAdjustments)
            {
                adj.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * adj.Value;
            }
            CalcTotalAdjustments();
            txtAddDiscAmount.Value = entServiceSalesDTLs.Sum(X=>X.AddnlDiscount).ToDecimal();
            CalcGrand();
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (lblGrandTotal.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entServiceSalesAnalysisDTLs.Count == 0)
            {
                entServiceSalesAnalysisDTLs.Add(new ServiceSalesAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lblGrandTotal.Value
                });
                return;
            }
            foreach (ServiceSalesAnalysisDTL dtl in entServiceSalesAnalysisDTLs)
            {
                dtl.Value = (lblGrandTotal.Value * dtl.Percentage/ 100).ToDecimal();
            }
        }
        private void DeleteInvoice()
        {
            int hdrid = entServiceSalesHDR.id;
            #region Deleting Order Sales Mapping
            entOrderServiceSalesMappingsOld = db.OrderServiceSalesMappings
             .Where(x => x.FK_ServiceSalesInvoiceHDRID == hdrid).ToList();
            // Deleting Old Mappings
            foreach (OrderServiceSalesMapping mapp in entOrderServiceSalesMappingsOld)
            {
                db.DeleteObject(mapp);
            }
            #endregion
            foreach (ServiceSalesDTL ServiceSalesDTL in entServiceSalesDTLs)
            {
                if (ServiceSalesDTL.FK_ServiceID != null)
                    db.ServiceSalesDTLs.DeleteObject(ServiceSalesDTL);
            }
            foreach (ServiceSalesAdjustment purchaseAdj in entServiceSalesAdjustments)
            {
                db.ServiceSalesAdjustments.DeleteObject(purchaseAdj);
            }
            foreach (ServiceSalesAnalysisDTL purchaseAnalysis in entServiceSalesAnalysisDTLs)
            {
                db.ServiceSalesAnalysisDTLs.DeleteObject(purchaseAnalysis);
            }
            aniHelper.DeleteVoucher(entServiceSalesHDR.FK_VoucherHdrID, ref db);
            
            db.ServiceSalesHDRs.DeleteObject(entServiceSalesHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entServiceSalesHDR.Cancelled = true;
            aniHelper.DeleteVoucher(entServiceSalesHDR.FK_VoucherHdrID, ref db);
            db.ObjectStateManager.ChangeObjectState(entServiceSalesHDR, System.Data.EntityState.Modified);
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
                if (!bindServiceSalesDTL.AllowNew) { return; }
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
        private ServiceSalesDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    ServiceSalesDTL ServiceSalesDTL = (ServiceSalesDTL)dgDetails.CurrentRow.DataBoundItem;
                    return ServiceSalesDTL;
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
                bindServiceSalesDTL.DataSource = null;
                bindServiceSalesDTL.DataSource = entServiceSalesDTLs;
                dgDetails.DataSource = bindServiceSalesDTL;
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
                
                entServiceSalesDTLs = db.ServiceSalesDTLs.Where("1=2").ToList();
                col_ItemNote.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.ItemNote);
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SlabDiscPerc.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SpcialDiscount.Visible = GlobalFunctions.blnSpecialDiscountInService;
                col_SpcialDiscountPerc.Visible = GlobalFunctions.blnSpecialDiscountInService;
                col_AddnlDiscount.Visible = GlobalFunctions.blnAdditionalDiscountInService;
                col_AddnlDiscPerc.Visible = GlobalFunctions.blnAdditionalDiscountInService;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTaxinService;
                col_ExciseAmount.Visible = GlobalFunctions.blnExciseDutyInService;
                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInServiceSales;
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
        private void fillService(int _ServiceID)
        {
            ServiceSalesDTL pdtl = getCurrent();
            if (pdtl.Qty == null)
            {
                pdtl.Qty = 1;
            }
            Service service = db.Services.Where(x => x.id == _ServiceID).Single();
            pdtl.ServiceCode = service.ServiceCode;
            pdtl.ServiceName = service.ServiceName;
            pdtl.FK_ServiceID = _ServiceID;
            pdtl.Rate = service.SalesRate / txtExRate.Value2;
            pdtl.InclusiveRate = pdtl.Rate;
            pdtl.AddnlDiscPerc = txtAddDiscPerc.Value;
            dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);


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
		private bool ServiceSalesInvoiceView_atAfterSave(object source)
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
                ApplyLoginUserSettings();
                PopulateCombos();
                LoadSettings();
                LoadDefaultSettings();
                GetSeqNo("");
                this.Text = MessageKeys.MsgServiceSalesInvoice;
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();

                cmbServiceMan.Visible = GlobalFunctions.blnShowServiceManInServiceInvoices;
                lblServiceMan.Visible = GlobalFunctions.blnShowServiceManInServiceInvoices;
                lblMobileNumber.Visible = GlobalFunctions.blnShowMobileNumberInServices;
                txtMobileNumber.Visible = GlobalFunctions.blnShowMobileNumberInServices;
                btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;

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
            if (entServiceSalesHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Sales Invoice", entServiceSalesHDR.id, cmbServiceType.SelectedValue.ToString().ToInt32(), GlobalFunctions.blnPrintPreview);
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
                if (entServiceSalesDTLs.Where(x => x.FK_ServiceID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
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
                    ServiceSalesDTL ServiceSalesDTL = (ServiceSalesDTL)drow.DataBoundItem;
                    if (ServiceSalesDTL != null && ServiceSalesDTL.FK_ServiceID != null)
                    {
                        if (ServiceSalesDTL.Rate <= 0 && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (ServiceSalesDTL.Rate == null && !GlobalFunctions.blnAllowZeroRate)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (ServiceSalesDTL.Qty == null)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((ServiceSalesDTL.Qty.ToDecimal() + ServiceSalesDTL.FreeQty.ToDecimal()) == 0)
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
                    entServiceSalesHDR.Sanctioned = true;
                    PostVoucher();
                    entServiceSalesHDR.FK_VoucherHdrID = entVoucherHdr.id;
                }
                else
                {
                    entServiceSalesHDR.Sanctioned = false;
                    if (entServiceSalesHDR.FK_VoucherHdrID != null && entServiceSalesHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entServiceSalesHDR.FK_VoucherHdrID, ref db);
                        entServiceSalesHDR.FK_VoucherHdrID = null;
                    }
                   
                }
                #endregion
                #region Saving Purchase Invoice  Hdr Entity
                entServiceSalesHDR.ContextID = iContextID;
                entServiceSalesHDR.LocationID = GlobalFunctions.LoginLocationID;
                entServiceSalesHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entServiceSalesHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entServiceSalesHDR.VoucherNo = txtVoucherNo.Text;
                entServiceSalesHDR.VoucherDate = dtVoucherDate.Value;
                entServiceSalesHDR.Remarks = txtRemarks.Text;
                entServiceSalesHDR.FK_DepoBranchID = cmbDepot.SelectedValue.ToString2().ToInt32();
                entServiceSalesHDR.GrandTotal = lblGrandTotal.Value;
                entServiceSalesHDR.AddnlRoundoff = txtAdnlRoundoff.Value;
                if (cmbServiceMan.SelectedValue != null)
                {
                    entServiceSalesHDR.FK_ServiceManID = cmbServiceMan.SelectedValue.ToString().ToInt32();
                }
                entServiceSalesHDR.MobileNumber = txtMobileNumber.Text;
                entServiceSalesHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
                entServiceSalesHDR.FK_PartyHdrID = null;

                entServiceSalesHDR.FK_ServiceSalesType = cmbServiceType.SelectedValue.ToString2().ToInt32();
                entServiceSalesHDR.FK_ServiceSalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
                entServiceSalesHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                entServiceSalesHDR.ExRate = txtExRate.Value2;
                entServiceSalesHDR.DueDays = txtDueDays.Value;
                entServiceSalesHDR.PartysName = txtPartyName.Text;
                entServiceSalesHDR.AddnlDiscount = txtAddDiscAmount.Value;
                entServiceSalesHDR.AddnlDiscountPerc = txtAddDiscPerc.Value;
                if (NewRecord)
                {
                    db.ServiceSalesHDRs.AddObject(entServiceSalesHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServiceSalesHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldServiceSalesDTLs.Select(x => new { id = x.id });
                var a2 = entServiceSalesDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ServiceSalesDTL delItem = entOldServiceSalesDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ServiceSalesDTLs.DeleteObject(delItem);
                    entServiceSalesDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Adjustment
                var ad1 = entOldServiceSalesAdjustments.Select(x => new { id = x.id });
                var ad2 = entServiceSalesAdjustments.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    ServiceSalesAdjustment addelItem = entOldServiceSalesAdjustments.Where(x => x.id == addeletedItem.id).First();
                    db.ServiceSalesAdjustments.DeleteObject(addelItem);
                    entServiceSalesAdjustments.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Analysis
                var an1 = entOldServiceSalesAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entServiceSalesAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ServiceSalesAnalysisDTL andelItem = entOldServiceSalesAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ServiceSalesAnalysisDTLs.DeleteObject(andelItem);
                    entServiceSalesAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Adjustment
                foreach (ServiceSalesAdjustment adjustmentDtl in entServiceSalesAdjustments)
                {
                    adjustmentDtl.FK_ServiceSalesHDRID = entServiceSalesHDR.id;
                    adjustmentDtl.ContextID = iContextID;
                    adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                    adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ServiceSalesAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                    {
                        db.ServiceSalesAdjustments.AddObject(adjustmentDtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (ServiceSalesAnalysisDTL anlysisdtl in entServiceSalesAnalysisDTLs)
                {
                    anlysisdtl.FK_ServiceSalesHDRID = entServiceSalesHDR.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ServiceSalesAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ServiceSalesAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Adding or Updating ServiceSalesDTLs
                foreach (ServiceSalesDTL ServiceSalesDTL in bindServiceSalesDTL.List)
                {
                    if (ServiceSalesDTL.FK_ServiceID != null)
                    {
                        ServiceSalesDTL.FK_ServiceSalesHDRID = entServiceSalesHDR.id;
                        ServiceSalesDTL.ContextID = iContextID;
                        ServiceSalesDTL.LocationID = GlobalFunctions.LoginLocationID;
                        ServiceSalesDTL.LoginUserID = GlobalFunctions.LoginUserID;

                        if (db.ServiceSalesDTLs.Where(x => x.id == ServiceSalesDTL.id).ToList().Count == 0)
                        {
                            db.ServiceSalesDTLs.AddObject(ServiceSalesDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(ServiceSalesDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.ServiceSalesInvoice, entServiceSalesHDR.id);
                }
                #endregion
                db.SaveChanges();
                db = atContext.CreateContext();
                #region Adding or Updating Sales Order Mapping
                entOrderServiceSalesMappingsOld = db.OrderServiceSalesMappings
                 .Where(x => x.FK_ServiceSalesInvoiceHDRID == entServiceSalesHDR.id).ToList();
                // Deleting Old Mappings
                foreach (OrderServiceSalesMapping mapp in entOrderServiceSalesMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (ServiceSalesDTL salesDTL in bindServiceSalesDTL.List)
                {
                    if (salesDTL.FK_ServiceID != null && salesDTL.ServiceSalesOrderDTLID != null)
                    {
                        OrderServiceSalesMapping NewMapp = new OrderServiceSalesMapping();
                        NewMapp.FK_ServiceSalesOrderHDRID = salesDTL.ServiceSalesOrderHDRID;
                        NewMapp.FK_ServiceSalesOrderDTLID = salesDTL.ServiceSalesOrderDTLID;
                        NewMapp.FK_ServiceSalesInvoiceHDRID = entServiceSalesHDR.id;
                        NewMapp.FK_ServiceSalesInvoiceDTLID = salesDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.OrderServiceSalesMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                db.SaveChanges();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                if (FromOtherForm)
                {
                    SelectedVoucherID = entServiceSalesHDR.id;
                    SelectedVoucherNo = entServiceSalesHDR.VoucherNo;
                    SelectedVoucherGrandTotal = entServiceSalesHDR.GrandTotal.Value;
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                if (isDialogMode)
                {
                    SelectedVoucherID = entServiceSalesHDR.id;
                    FromOtherForm = true;
                    this.DialogResult = DialogResult.OK;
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
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ServiceSalesVoucherNo"))
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = cmbServiceType.SelectedValue.ToInt32();
                            ServiceSalesHDR _ServiceSales = db.ServiceSalesHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_ServiceSalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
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
                e.MVTransactionType = (int)ENMVMTTransactionType.ServiceSalesInvoice;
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
        private void ServiceSalesInvoiceView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        private bool ServiceSalesInvoiceView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entServiceSalesHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.ServiceSalesInvoice, dtVoucherDate.Value, entServiceSalesHDR.id))
            {
                atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                return false;
            }
            return true;
        }

        private void ServiceSalesInvoiceView_Shown(object sender, EventArgs e)
        {
            if (SelectedVoucherID != 0)
            {
                ReLoadData(SelectedVoucherID);
                onPopulate();
                AfterOnPopulate();
            }
            else if((_iServiceSalesInvoiceID ?? 0) > 0)
            {
                ReLoadData(_iServiceSalesInvoiceID ?? 0);
                cmbParty.SelectedValue = _iPartyAccID;
                onPopulate();
                AfterOnPopulate();
            }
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
                if (e.KeyCode == Keys.Back) { return; }
                if (sKeyChar == string.Empty) { return; }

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
               // fillServiceByCodeInCurrentRow();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                ServiceSalesDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    if (pdtl.Amount == 0) { }
                    if (pdtl.Qty == 0 && pdtl.Rate == 0)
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

            ServiceSalesDTL ServiceSalesDTL = getCurrent();
            if (ServiceSalesDTL != null)
            {
                txtSalesRate.Text = ServiceSalesDTL.SalesRate.ToString(NumberFormat);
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
                    entServiceSalesDTLs.Insert(dgDetails.CurrentRow.Index, new ServiceSalesDTL());
                    BindGrid();
                    LoadFullSerialNo();
                    dgDetails.Refresh();
                }
            }

        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            ServiceSalesDTL pdtl = (ServiceSalesDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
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
                }
            }
        }
        private void btnAgainstSO_Click(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null || cmbParty.Text.Trim() == "")
            {
                errProvider.SetError(cmbParty, MessageKeys.MsgPartyorCashMustBeSelected);
                return;
            }

            OrderServiceSalesMappingView frm = new OrderServiceSalesMappingView(entServiceSalesHDR, NumberFormat, cmbParty.SelectedValue.ToString().ToInt32(), dtOldMappHDR, dtOldMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FillFromSO(frm.dtMappDTL, frm.dtMappHDR);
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
            ServiceSalesDTL ServiceSalesDTL = getCurrent();
            if (ServiceSalesDTL != null)
            {
                ServiceSalesDTL.SalesRate = txtSalesRate.Text.ToDecimal();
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
            frmServiceSalesAdditional frm = new frmServiceSalesAdditional(entServiceSalesHDR);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            ServiceSalesAdjustmentView frm = new ServiceSalesAdjustmentView(entServiceSalesAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
                CalcGrand();
            }
        }
        private void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ServiceSalesDTL dtl in entServiceSalesDTLs)
            {
                if (dtl.FK_ServiceID != null)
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
                frmServiceSalesAnalysis frm = new frmServiceSalesAnalysis(entServiceSalesAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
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
                if (entServiceSalesHDR.FK_VoucherHdrID != null && entServiceSalesHDR.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entServiceSalesHDR.FK_VoucherHdrID).SingleOrDefault();
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                }
            }
            List<VoucherDTL> entVoucherDtls=new List<VoucherDTL>();
            int CashorPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            int iSalesAccountID = cmbSalesAccount.SelectedValue.ToString2().ToInt32();
            int iTax1AccountID=aniHelper.getAccountIDofTax1ServiceSales(entSlabAccountSettings);
            int iTax2AccountID=aniHelper.getAccountIDofTax2ServiceSales(entSlabAccountSettings);
            int iTax3AccountID=aniHelper.getAccountIDofTax3ServiceSales(entSlabAccountSettings);
            int iAddnlTaxAccountID=aniHelper.getAccountIDofAdditionalTaxServiceSales(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATServiceSales(entSlabAccountSettings);
            int iCGSTAccountID=aniHelper.getAccountIDofCGSTServiceSales(entSlabAccountSettings);
            int iSGSTAccountID=aniHelper.getAccountIDofSGSTServiceSales(entSlabAccountSettings);
            int iIGSTAccountID=aniHelper.getAccountIDofIGSTServiceSales(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountServiceSales(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExciseServiceSales(entSlabAccountSettings);
            int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffServiceSales(entSlabAccountSettings);
            
            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAdnlRoundoff.Value;
            decimal dcmGrandTotal=lblGrandTotal.Value;
            decimal dcExRate = txtExRate.Value2;
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(),lblGrandTotal.Value, txtVoucherNo.Text, "SVSI");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) , dcmGrandTotal,"",txtRemarks.Text );
            //Credit Gross Amount to Sales Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, cmbParty.Text, dcExRate, (lblGross.Value * dcExRate) * (-1), lblGross.Value * (-1), "", txtRemarks.Text);
            //Tax1 Posting
            if (lblTotalTax.lblTax1 !=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax1 * dcExRate) * (-1), lblTotalTax.lblTax1 * (-1), "", txtRemarks.Text);
            // Tax2 Posting
            if (lblTotalTax.lblTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbParty.Text, dcExRate, (lblTotalTax.lblTax2 * dcExRate) * (-1), lblTotalTax.lblTax2 * (-1), "", txtRemarks.Text);
            // Tax3 Posting
            if (lblTotalTax.lblTax3 != 0)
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
            foreach (ServiceSalesAdjustment adjustment in entServiceSalesAdjustments)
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
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entServiceSalesAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value

            }).ToList();
            aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
            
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
            if (entServiceSalesHDR.Cancelled.toBool())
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

        #region CallingFrom SO
        private void FillFromSO(DataTable dtDTL, DataTable dtHdr)
        {
            int iPdtlID, iServiceID, isalesOrderHdrID;

            List<DataRow> SalesOrderList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = SalesOrderList.Count;
            if (iDtlCount == 0) { return; }
            int iPICount = dtHdr.Select("Selected=1").ToList().Count();
            if (iPICount == 1)
            {
                isalesOrderHdrID = SalesOrderList[0]["hdrid"].ToString().ToInt32();
                ServiceSalesOrderHDR hdr = db.ServiceSalesOrderHDRs.Where(x => x.id == isalesOrderHdrID).SingleOrDefault();
                txtAddDiscAmount.Value = hdr.AddnlDiscount.ToDecimal();
                txtAddDiscPerc.Value = hdr.AddnlDiscountPerc.ToDecimal();
                txtAdnlRoundoff.Value = hdr.AddnlRoundoff.ToDecimal();
                entServiceSalesHDR.DocThru = hdr.DocThru;
                entServiceSalesHDR.DueDays = hdr.DueDays;
                cmbCurrency.SelectedValue = hdr.FK_CurrencyHdrID;
				txtExRate.Value2 = hdr.ExRate.ToDecimal();
                cmbDepot.SelectedValue = hdr.FK_DepoBranchID;
                cmbSalesAccount.SelectedValue = hdr.FK_ServiceSalesAccountID;
                cmbServiceType.SelectedValue = hdr.FK_ServiceSalesType;
                entServiceSalesHDR.Mode = hdr.Mode;
                entServiceSalesHDR.Note1 = hdr.Note1;
                entServiceSalesHDR.Note2 = hdr.Note2;
                entServiceSalesHDR.Note3 = hdr.Note3;
                entServiceSalesHDR.Note4 = hdr.Note4;
                entServiceSalesHDR.Note5 = hdr.Note5;
                entServiceSalesHDR.Transport = hdr.Transport;
                entServiceSalesHDR.Cases = hdr.Cases;
                entServiceSalesHDR.Notes = hdr.Notes;
                txtPartyName.Text = hdr.PartysName;
                entServiceSalesHDR.RRMRNO = hdr.RRMRNO;
                #region Copying Adjustment
                List<ServiceSalesOrderAdjustment> entServiceSalesOrderAdjustments = db.ServiceSalesOrderAdjustments.Where(x => x.FK_ServiceSalesOrderHDRID == isalesOrderHdrID).ToList();
                entServiceSalesAdjustments.Clear();
                foreach (ServiceSalesOrderAdjustment adj in entServiceSalesOrderAdjustments)
                {
                    ServiceSalesAdjustment piAdj = new ServiceSalesAdjustment();
                    CopyData(adj, piAdj);
                    piAdj.FK_ServiceSalesHDRID = entServiceSalesHDR.id;
                    entServiceSalesAdjustments.Add(piAdj);
                }
                CalcTotalAdjustments();
                #endregion
                #region Copying Analysis
                List<ServiceSalesOrderAnalysisDTL> entServiceSalesOrderAnalysis = db.ServiceSalesOrderAnalysisDTLs.Where(x => x.FK_ServiceSalesOrderHDRID == isalesOrderHdrID).ToList();
                entServiceSalesAnalysisDTLs.Clear();
                foreach (ServiceSalesOrderAnalysisDTL analysis in entServiceSalesOrderAnalysis)
                {
                    ServiceSalesAnalysisDTL siAnalysis = new ServiceSalesAnalysisDTL();
                    CopyData(analysis, siAnalysis);
                    siAnalysis.FK_ServiceSalesHDRID = entServiceSalesHDR.id;
                    entServiceSalesAnalysisDTLs.Add(siAnalysis);
                }
                #endregion
            }
            #region Copying DTL Data
            entServiceSalesDTLs.Clear();
            foreach (DataRow drow in SalesOrderList)
            {
                if (drow["CurrentOrderQty"].ToString().ToDecimal() == 0)
                {
                    continue;
                }
                iPdtlID = drow["dtlid"].ToString().ToInt32();
                ServiceSalesOrderDTL Orderdtl = db.ServiceSalesOrderDTLs.Where(x => x.id == iPdtlID).SingleOrDefault();
                iServiceID = Orderdtl.FK_ServiceID.toInt32();
                Service s = db.Services.Where(x => x.id == iServiceID).SingleOrDefault();
                ServiceSalesDTL salesDtl = new ServiceSalesDTL();
                salesDtl.FK_ServiceID = Orderdtl.FK_ServiceID;
                salesDtl.ServiceSalesOrderHDRID = Orderdtl.FK_ServiceSalesOrderHDRID;
                salesDtl.ServiceSalesOrderDTLID = Orderdtl.id;
                salesDtl.ServiceCode = s.ServiceCode;
                salesDtl.ServiceName = s.ServiceName;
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
                salesDtl.IGSTPerc = Orderdtl.IGSTPerc;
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
                salesDtl.ItemNote = Orderdtl.ItemNote;
                // salesDtl.FK_ProductRateID = Orderdtl.FK_ProductRateID;
                salesDtl.DiscountPerc = Orderdtl.DiscountPerc;
                salesDtl.SpcialDiscount = Orderdtl.SpcialDiscount;
                salesDtl.AddnlDiscPerc = Orderdtl.AddnlDiscPerc;
                entServiceSalesDTLs.Add(salesDtl);
            }
            BindGrid();
            #endregion
			//this.fnDisableCRUD();
			//EditButton.Enabled = false;
			//SaveButton.Enabled = true;
			//btnAdditional.Enabled = true;
			//btnAdjustment.Enabled = true;
			//btnAnalysis.Enabled = true;
			//btnAgainstSO.Enabled = true;
			cmbParty.Enabled = false;
			dgDetails.Enabled = false;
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
