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
namespace atACC.ANI.Transactions
{
    public partial class ContraVoucherView : SearchFormBase2
    {
        #region Private Variable
        public atACCContextEntities db;
        List<Branch> entFromBranches;
        List<Branch> entToBranches;
        List<AccountLedger> entFromAccounts;
        List<AccountLedger> entToAccounts;
        List<CurrencyClass> entCurrencys;
        List<Employee> entCashiers;
        List<ContraVoucherAnalysisDTL> entContraAnalysisDTLs;
        List<ContraVoucherAnalysisDTL> entOldContraAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        string NumberFormat;
        decimal previousExRate;
        int iCurrencyID;
        ContraVoucher entContraVoucher;
        VoucherHDR entVoucherHdrFrom;
        VoucherHDR entVoucherHdrTo;
        #endregion

        #region Constructor
        public ContraVoucherView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_ContraVoucherView;
            db = atContext.CreateContext();
            entContraVoucher = new ContraVoucher();

            lblCurrency.Visible = false;
            lblExRate.Visible = false;
            txtExRate.Visible = false;
            cmbCurrency.Visible = false;
        }
        #endregion

        #region Public Methods
        public override void ReLoadData(int contraid)
        {
            db = atContext.CreateContext();
            entContraVoucher = db.ContraVouchers.Where(x => x.id == contraid).SingleOrDefault();
            if (entContraVoucher != null)
            {
                txtVoucherNo.Text = entContraVoucher.VoucherNo;
                dtVoucherDate.Value = entContraVoucher.VoucherDate.Value;
                cmbCurrency.SelectedValue = entContraVoucher.FK_CurrencyHDRID;
                txtExRate.Value2 = entContraVoucher.ExRate.ToDecimal();
                cmbfrombranch.SelectedValue = entContraVoucher.FromLocationID;
                cmbtobranch.SelectedValue = entContraVoucher.ToLocationID;
                cmbfromaccount.SelectedValue = entContraVoucher.FK_FromAccountID;
                cmbtoaccount.SelectedValue = entContraVoucher.FK_ToAccountID;
                cmbcashier.SelectedValue = entContraVoucher.FK_CashierID;
                txtremarks.Text = entContraVoucher.Remarks;
                txtamount.Value = entContraVoucher.Amount.ToDecimal();
                txtInstrumentNo.Text = entContraVoucher.InstrumentNo;
                dtInstrumentDate.Value = entContraVoucher.InstrumentDate ?? entContraVoucher.VoucherDate.Value;

                entContraAnalysisDTLs = db.ContraVoucherAnalysisDTLs.Where(X => X.FK_ContraVoucherID == contraid).ToList();
                entOldContraAnalysisDTLs = new List<ContraVoucherAnalysisDTL>(entContraAnalysisDTLs);
            }
        }
        
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ContraVouchers.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        #endregion

        #region Private Methods
        private void ApplyLoginUserSettings()
        {
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
        }
        private void loadsettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            cmbCurrency.SelectedValue = iCurrencyID;
            lblCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            cmbfrombranch.Enabled = GlobalFunctions.blnMultiBranchManagement;
            cmbtobranch.Enabled = GlobalFunctions.blnMultiBranchManagement;
            txtamount.Format = NumberFormat;
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;
            btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            txtExRate.Format = ANICommon.ExRateFormat;
        }
        private void populateCombos()
        {
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            if (GlobalFunctions.blnShowSalesmanAndServicemansInCashier)
            {
                entCashiers = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan
                            || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).OrderBy(x => x.Name).ToList();
            }
            else
            { 
                entCashiers = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier)
                    .OrderBy(x => x.Name).ToList();
            }
            objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "CurrencyName", "id");
            objLib.fnFillCombo(ref cmbcashier, entCashiers, "Name", "id");
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
        }
        private void PopulateLocations()
        {
            entFromBranches = db.Branches.Where(x => x.isLoginBranch == true && x.FK_BranchType!=(int)ENMVBranchType.Depot).Where(x => GlobalFunctions.entCurrentLocations.Contains(x.id))
               .OrderBy(x => x.Name).ToList();
            entToBranches = db.Branches.Where(x => x.isLoginBranch == true && x.FK_BranchType != (int)ENMVBranchType.Depot)
                .OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref cmbfrombranch, entFromBranches, "Name", "id");
            objLib.fnFillCombo(ref cmbtobranch, entToBranches, "Name", "id");
        }
        private void PopulateFromAccounts()
        {
            if (cmbfrombranch.SelectedValue == null)
            {
                entFromAccounts = new List<AccountLedger>();
            }
            else
            {
                int iLocationID = cmbfrombranch.SelectedValue.ToString().ToInt32();
                List<int> cashAccountIDs = aniHelper.GetAccountLedgers((int)ENAccountGroups.CashinHand).Select(x => x.id).ToList();
                List<int> bankAccountIDs = aniHelper.GetAccountLedgers((int)ENAccountGroups.Banks).Select(x => x.id).ToList();
                entFromAccounts = db.AccountLedgers.Where(x => cashAccountIDs.Contains(x.id) || bankAccountIDs.Contains(x.id))
                    .Where(x => (x.BuiltIn == true || GlobalFunctions.blnFilterBranchInMasters == false
                    || GlobalFunctions.entCurrentLocations.Contains(iLocationID)
                    ))
                    .OrderBy(x => x.LedgerName).ToList();
            }
            objLib.fnFillCombo(ref cmbfromaccount, entFromAccounts, "LedgerName", "id");
        }
        private void PopulateToAccounts()
        {
            if (cmbtobranch.SelectedValue == null)
            {
                entToAccounts = new List<AccountLedger>();
            }
            else
            {
                int iLocationID = cmbtobranch.SelectedValue.ToString().ToInt32();
                List<int> cashAccountIDs = aniHelper.GetAccountLedgers((int)ENAccountGroups.CashinHand).Select(x => x.id).ToList();
                List<int> bankAccountIDs = aniHelper.GetAccountLedgers((int)ENAccountGroups.Banks).Select(x => x.id).ToList();
                entToAccounts = db.AccountLedgers.Where(x => cashAccountIDs.Contains(x.id) || bankAccountIDs.Contains(x.id))
                    .Where(x => (x.BuiltIn == true || GlobalFunctions.blnFilterBranchInMasters == false
                    || GlobalFunctions.entCurrentLocations.Contains(iLocationID)))
                    .OrderBy(x => x.LedgerName).ToList();
            }
            objLib.fnFillCombo(ref cmbtoaccount, entToAccounts, "LedgerName", "id");
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ContraVoucher, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);

        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            txtamount.Value = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * txtamount.Value;
            previousExRate = txtExRate.Value2;
        }
        private void RecalculateAnalysis()
        {
            if (txtamount.Value <= 0) { return; }
            int iFromBranchID = cmbfrombranch.SelectedValue.ToInt32();
            int iToBranchID = cmbtobranch.SelectedValue.ToInt32();
            Branch fromBranch = db.Branches.Where(x => x.id == iFromBranchID).SingleOrDefault();
            Branch toBranch = db.Branches.Where(x => x.id == iToBranchID).SingleOrDefault();

            if (fromBranch != null && fromBranch.FK_MVAnalysisValue > 0
                && toBranch != null && toBranch.FK_MVAnalysisValue > 0)
            {
                entContraAnalysisDTLs.Add(new ContraVoucherAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = txtamount.Value
                });
                //Add/Update From Branch Analysis
                ContraVoucherAnalysisDTL fromAnalysisDTL;
                if (entContraAnalysisDTLs.Count == 0)
                    fromAnalysisDTL = new ContraVoucherAnalysisDTL();
                else
                    fromAnalysisDTL = entContraAnalysisDTLs[0];
                fromAnalysisDTL.FK_MTAnalysisType = fromBranch.FK_MTAnalysisType;
                fromAnalysisDTL.FK_MVAnalysisValue = fromBranch.FK_MVAnalysisValue;
                fromAnalysisDTL.Percentage = 100;
                fromAnalysisDTL.Value = txtamount.Value;
                fromAnalysisDTL.CreditDebit = (int)ENContraCreditDebit.Credit;
                if (entContraAnalysisDTLs.Count == 0)
                    entContraAnalysisDTLs.Add(fromAnalysisDTL);

                //Add/Update To Branch Analysis
                ContraVoucherAnalysisDTL toAnalysisDTL;
                if (entContraAnalysisDTLs.Count == 1)
                    toAnalysisDTL = new ContraVoucherAnalysisDTL();
                else
                    toAnalysisDTL = entContraAnalysisDTLs[1];
                toAnalysisDTL.FK_MTAnalysisType = toBranch.FK_MTAnalysisType;
                toAnalysisDTL.FK_MVAnalysisValue = toBranch.FK_MVAnalysisValue;
                toAnalysisDTL.Percentage = 100;
                toAnalysisDTL.Value = txtamount.Value;
                toAnalysisDTL.CreditDebit = (int)ENContraCreditDebit.Debit;
                if (entContraAnalysisDTLs.Count == 1)
                    entContraAnalysisDTLs.Add(toAnalysisDTL);

                //Remove Additional Analysis
                for (int i = 2; i < entContraAnalysisDTLs.Count; i++)
                {
                    entContraAnalysisDTLs.RemoveAt(i);
                }
                return;
            }
            foreach (ContraVoucherAnalysisDTL dtl in entContraAnalysisDTLs)
            {
                dtl.Value = (txtamount.Value * dtl.Percentage / 100).ToDecimal();
            }
        }
        private void Clear()
        {
            ApplyLoginUserSettings();
            entContraVoucher = new ContraVoucher();
            GetSeqNo("");
            cmbCurrency.SelectedValue = iCurrencyID;
            entContraAnalysisDTLs = new List<ContraVoucherAnalysisDTL>();
            entOldContraAnalysisDTLs = new List<ContraVoucherAnalysisDTL>(entContraAnalysisDTLs);
            cmbfrombranch.SelectedValue = GlobalFunctions.LoginLocationID;
            cmbtobranch.SelectedValue = GlobalFunctions.LoginLocationID;
        }
        #endregion

        #region Framework events
        private bool ContraVoucherView_atEditClick(object source, EditClickEventArgs e)
        {
            if (entContraVoucher.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            return true;
        }

        private bool ContraVoucherView_atPrint(object source)
        {
            if (entContraVoucher.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Contra Voucher", entContraVoucher.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private void ContraVoucherView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        private void ContraVoucherView_atInitialise()
        {
            ShareButton.Visible = false;
            MinimizeButton.Visible = MaximizeButton.Visible = false;

            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            objLib = new CommonLibClasses();
            populateCombos();
            loadsettings();
            PopulateLocations();
            Clear();
            txtVoucherNo.Focus();
        }
        private void ContraVoucherView_atNewClick(object source)
        {
            Clear();
            txtVoucherNo.Focus();
            
        }
        private void ContraVoucherView_atAfterInitialise()
        {
            Clear();
            txtVoucherNo.Focus();
        }
        private bool ContraVoucherView_atValidate(object source)
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                errProvider.RightToLeft = true;
            }
            if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
            if (cmbfrombranch.SelectedValue == null) { errProvider.SetError(cmbfrombranch, "From branch must be selected"); cmbfrombranch.Focus(); return false; }
            if (cmbtobranch.SelectedValue == null) { errProvider.SetError(cmbtobranch, "To branch must be selected"); cmbtobranch.Focus(); return false; }
            if (cmbfromaccount.SelectedValue == null) { errProvider.SetError(cmbfromaccount, "From account must be selected"); cmbtobranch.Focus(); return false; }
            if (cmbtoaccount.SelectedValue == null) { errProvider.SetError(cmbtoaccount, "To account must be selected"); cmbtoaccount.Focus(); return false; }
            if (cmbcashier.SelectedValue == null) { errProvider.SetError(cmbcashier, MessageKeys.MsgCashierMustBeSelected); cmbcashier.Focus(); return false; }
            if (txtamount.Value <= 0) { errProvider.SetError(txtamount, "Invalid Amount"); txtamount.Focus(); return false; }
            if(cmbfromaccount.SelectedValue.ToString()==cmbtoaccount.SelectedValue.ToString())
            {
                errProvider.SetError(cmbtoaccount, "From account and To Account must be different!"); cmbtoaccount.Focus(); return false;
            }
            return true;

        }
        private bool ContraVoucherView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                    entContraVoucher = new ContraVoucher();
                }
                PostVoucher();
                entContraVoucher.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entContraVoucher.FK_FromVoucherID = entVoucherHdrFrom.id;
                entContraVoucher.FK_ToVoucherID = entVoucherHdrTo.id;
                entContraVoucher.LocationID = GlobalFunctions.LoginLocationID;
                entContraVoucher.LoginUserID = GlobalFunctions.LoginUserID;
                entContraVoucher.VoucherNo = txtVoucherNo.Text;
                entContraVoucher.VoucherDate = dtVoucherDate.Value;
                entContraVoucher.FK_CurrencyHDRID = cmbCurrency.SelectedValue.ToString().ToInt32();
                entContraVoucher.ExRate = txtExRate.Value2;
                entContraVoucher.FromLocationID = cmbfrombranch.SelectedValue.ToString().ToInt32();
                entContraVoucher.ToLocationID = cmbtobranch.SelectedValue.ToString().ToInt32();
                entContraVoucher.FK_FromAccountID = cmbfromaccount.SelectedValue.ToString().ToInt32();
                entContraVoucher.FK_ToAccountID = cmbtoaccount.SelectedValue.ToString().ToInt32();
                entContraVoucher.FK_CashierID = cmbcashier.SelectedValue.ToString().ToInt32();
                entContraVoucher.Remarks = txtremarks.Text;
                entContraVoucher.Amount = txtamount.Value;
                entContraVoucher.InstrumentNo = txtInstrumentNo.Text;
                entContraVoucher.InstrumentDate = dtInstrumentDate.Value;
                if (NewRecord)
                {
                    db.ContraVouchers.AddObject(entContraVoucher);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entContraVoucher, System.Data.EntityState.Modified);
                }
                #region Removing Grid Items of Analysis
                var an1 = entOldContraAnalysisDTLs.Select(x => new { id = x.id });
                var an2 = entContraAnalysisDTLs.Select(y => new { id = y.id });
                var andeletedItems = an1.Except(an2);
                foreach (var andeletedItem in andeletedItems)
                {
                    ContraVoucherAnalysisDTL andelItem = entOldContraAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                    db.ContraVoucherAnalysisDTLs.DeleteObject(andelItem);
                    entContraAnalysisDTLs.Remove(andelItem);
                }
                #endregion
                #region Adding or Updating of Analysis
                foreach (ContraVoucherAnalysisDTL anlysisdtl in entContraAnalysisDTLs)
                {
                    anlysisdtl.FK_ContraVoucherID = entContraVoucher.id;
                    anlysisdtl.ContextID = iContextID;
                    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                    if (db.ContraVoucherAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                    {
                        db.ContraVoucherAnalysisDTLs.AddObject(anlysisdtl);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ContraVoucherNo"))
                    {
                        return ContraVoucherView_atSaveClick(source, e);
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

        private void ContraVoucherView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.ContraVoucher;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }

        private bool ContraVoucherView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                VoucherSearch entVoucherSearch = new VoucherSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entVoucherSearch).Id);

            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.AfterSearch);
            }
            return true;
        }
        private bool ContraVoucherView_atDelete(object source, DeleteClickEventArgs e)
        {

            try
            {
                foreach (ContraVoucherAnalysisDTL contraAnalysis in entContraAnalysisDTLs)
                {
                    db.ContraVoucherAnalysisDTLs.DeleteObject(contraAnalysis);
                }
                aniHelper.DeleteVoucher(entContraVoucher.FK_FromVoucherID, ref db);
                aniHelper.DeleteVoucher(entContraVoucher.FK_ToVoucherID, ref db);
                db.ContraVouchers.DeleteObject(entContraVoucher);
                db.SaveChanges();
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ContraVoucherView_atAfterDelete(object source)
        {
            NewClick();
        }
        #endregion

        #region Form events
        private void cmbfrombranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateFromAccounts();
            RecalculateAnalysis();
        }
        private void cmbtobranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateToAccounts();
            RecalculateAnalysis();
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
        private void txtExRate_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyExRate();
        }
        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                ContraAnalysisView frm = new ContraAnalysisView(entContraAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, txtamount.Value);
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
        private void txtamount_TextChanged(object sender, EventArgs e)
        {
            RecalculateAnalysis();
        }
        #endregion

        #region Voucher Posting
        private void PostVoucher()
        {
            aniHelper = new ANIHelper();
            bool blnNewRecord;
            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
            entSlabAccountSettings = db.SlabAccountSettings.ToList();
            if (NewRecord)
            {
                entVoucherHdrFrom = new VoucherHDR();
                entVoucherHdrTo = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entContraVoucher.FK_FromVoucherID != null && entContraVoucher.FK_FromVoucherID != 0)
                {
                    entVoucherHdrFrom = db.VoucherHDRs.Where(x => x.id == entContraVoucher.FK_FromVoucherID).SingleOrDefault();
                    entVoucherHdrTo = db.VoucherHDRs.Where(x => x.id == entContraVoucher.FK_ToVoucherID).SingleOrDefault();
                    blnNewRecord = false;
                }
                else
                {
                    entVoucherHdrFrom = new VoucherHDR();
                    entVoucherHdrTo = new VoucherHDR();
                    blnNewRecord = true;
                }
            }
          
            int iFromAccountID = cmbfromaccount.SelectedValue.ToString2().ToInt32();
            int iToAccountID = cmbtoaccount.SelectedValue.ToString().ToInt32();
            decimal dcExRate = txtExRate.Value2;
            int iFromLocationID = cmbfrombranch.SelectedValue.ToInt32();
            int iToLocationID = cmbtobranch.SelectedValue.ToInt32();
            //Voucher Hdr Entry From Account
            if (blnNewRecord) 
            {
                entVoucherHdrFrom.id = -1; 
            }
            
            aniHelper.DecorateVoucherHdr(entVoucherHdrFrom, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(), txtamount.Value, txtVoucherNo.Text, "CTR", iFromLocationID);
            List<VoucherDTL> entVoucherDtlsFrom = new List<VoucherDTL>();
            // Credit Amount to From Account
            aniHelper.AddVoucherDtl(entVoucherDtlsFrom, -1, iFromAccountID, cmbtoaccount.Text, dcExRate, (txtamount.Value* dcExRate)*-1, txtamount.Value*-1, "", txtremarks.Text);

            List<AnalysisDTL> entAnalysisDTLFrom = new List<AnalysisDTL>();
            entAnalysisDTLFrom = entContraAnalysisDTLs.Where(x => 
                x.CreditDebit == (int)ENContraCreditDebit.CreditDebit 
                || x.CreditDebit == (int)ENContraCreditDebit.Credit).Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value

            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdrFrom, entVoucherDtlsFrom, ref db, false, entAnalysisDTLFrom);

            //Voucher Hdr Entry To Account
            if (blnNewRecord)
            {
                entVoucherHdrTo.id = -2;
            }
            aniHelper.DecorateVoucherHdr(entVoucherHdrTo, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(), txtamount.Value, txtVoucherNo.Text, "CTR", iToLocationID);
            List<VoucherDTL> entVoucherDtlsTo = new List<VoucherDTL>();
            // Debit Amount to From Account
            aniHelper.AddVoucherDtl(entVoucherDtlsTo, -2, iToAccountID, cmbfromaccount.Text, dcExRate, (txtamount.Value * dcExRate) , txtamount.Value , "", txtremarks.Text);

            List<AnalysisDTL> entAnalysisDTLTo = new List<AnalysisDTL>();
            entAnalysisDTLTo = entContraAnalysisDTLs.Where(x =>
                x.CreditDebit == (int)ENContraCreditDebit.CreditDebit
                || x.CreditDebit == (int)ENContraCreditDebit.Debit).Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value

            }).ToList();
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdrTo, entVoucherDtlsTo, ref db, false, entAnalysisDTLTo);





        }

        #endregion

        

        
    }
}
