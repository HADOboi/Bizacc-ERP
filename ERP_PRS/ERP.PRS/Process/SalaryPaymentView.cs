using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace atACC.Payroll
{
    public partial class SalaryPaymentView : SearchFormBase2
    {
        #region Constructors

        public SalaryPaymentView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_SalaryPaymentView);
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            sqlHelper = new SqlHelper();
            lblCompSalaryEmployee.Tag = lblCompSalaryEmployee.Text;
            bindEmployeeDTL.AddingNew += BindEmployeeDTL_AddingNew;
        }

        private void BindEmployeeDTL_AddingNew(object sender, System.ComponentModel.AddingNewEventArgs e)
        {
            if (dgvEmployeeDTL.Rows.Count == bindEmployeeDTL.Count)
            {
                bindEmployeeDTL.RemoveAt(bindEmployeeDTL.Count - 1);
            }
        }
        #endregion

        #region Private Varibales

        private SalaryPaymentHDR entSalaryPaymentHDR;
        private List<SalaryPaymentHDR> m_SalaryPaymentHDRs;
        private List<SalaryPaymentEmployeeDTL> entSalaryPaymentEmployeeDtls;
        private List<SalaryPaymentEmployeeDTL> entSalaryPaymentEmployeeDtlsOld;

        VoucherHDR entVoucherHdr;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        ToolTip tooltip;
        bool blnFromOtherForm = false;
        bool blnSanctioningRequired = false;
        string _NumberFormat;
        #endregion

        #region Private Methods
        private void DisableControls()
        {
            txtProcessVoucherNo.Enabled = false;
            txtPeriod.Enabled = false;
            txtHR.Enabled = false;
        }
        private void InitGridColumns()
        {
            _NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            col_NetAmount.DefaultCellStyle.Format = _NumberFormat;
            col_TotalDeduction.DefaultCellStyle.Format = _NumberFormat;
            col_TotalEarnig.DefaultCellStyle.Format = _NumberFormat;
            col_Payment.DefaultCellStyle.Format = _NumberFormat;
            gvEarnings.AutoGenerateColumns = false;
            gvDeductions.AutoGenerateColumns = false;
            
            col_ValueDed.DefaultCellStyle.Format = _NumberFormat;
            col_ValueErn.DefaultCellStyle.Format = _NumberFormat;

            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            lblStatus.Visible = false;
            ShareButton.Visible = false;
            SettingsButton.Visible = false;
            SaveButton.Visible = EditButton.Visible = true;
        }
        private void CalcGrandTotal()
        {
            lblGrandTotal.Value = entSalaryPaymentEmployeeDtls.Sum(x => x.PaymentAmount).ToDecimal();
        }
        private void FnBindComponentDTLGrids(int iDtlID, string sEmpName)
        {
            var earnCompDTLs = (from SPC in db.SalaryProcessingComponentDTLs
                                                               join SC in db.SalaryComponents on SPC.FK_SalaryComponentID equals SC.id
                                                               where SC.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning
                                                               && SPC.FK_SalaryProcessingEmployeeDTLID == iDtlID
                                                               select new { SPC, SC }).ToList();
            var dedCompDTLs = (from SPC in db.SalaryProcessingComponentDTLs
                                                              join SC in db.SalaryComponents on SPC.FK_SalaryComponentID equals SC.id
                                                              where SC.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Deduction
                                                              && SPC.FK_SalaryProcessingEmployeeDTLID == iDtlID
                                                              select new { SPC, SC }).ToList();
            earnCompDTLs.ForEach(x =>
            {
                x.SPC.ComponentName = x.SC.ComponentName;
            });
            dedCompDTLs.ForEach(x =>
            {
                x.SPC.ComponentName = x.SC.ComponentName;
            });
            gvEarnings.DataSource = null;
            gvDeductions.DataSource = null;
            gvEarnings.DataSource = earnCompDTLs.Select(x => x.SPC).ToList();
            gvDeductions.DataSource = dedCompDTLs.Select(x => x.SPC).ToList();
            gvDeductions.CurrentCell = gvEarnings.CurrentCell = null;
            lblCompSalaryEmployee.Text =  lblCompSalaryEmployee.Tag + (sEmpName ==""? "" : " (" + sEmpName + ")");
        }        
        private void UpdateEmployeeDtlTotals()
        {
            var comDtls = (from SPYE in entSalaryPaymentEmployeeDtls
                          join SPE in db.SalaryProcessingEmployeeDTLs on SPYE.FK_SalaryProcessingEmployeeDTLID equals SPE.id
                          join SPC in db.SalaryProcessingComponentDTLs on SPYE.FK_SalaryProcessingEmployeeDTLID equals SPC.FK_SalaryProcessingEmployeeDTLID
                          join SC in db.SalaryComponents on SPC.FK_SalaryComponentID equals SC.id
                          join EMP in db.Employees on SPE.FK_EmployeeID equals EMP.id
                          select new { SPC, SC, EMP });
            foreach (SalaryPaymentEmployeeDTL empDtl in entSalaryPaymentEmployeeDtls)
            {
                var comDtl = comDtls
                    .Where(x => x.SPC.FK_SalaryProcessingEmployeeDTLID == empDtl.FK_SalaryProcessingEmployeeDTLID)
                    .ToList();
                empDtl.EmployeeName = comDtl.Select(x => x.EMP.Name).FirstOrDefault();
                    ;
                empDtl.TotalEarning = comDtl
                    .Where(x => x.SC.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning)
                    .Select(x => x.SPC.ComponentValue).Sum().ToDecimal();
                empDtl.TotalDeduction = comDtl
                    .Where(x => x.SC.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Deduction)
                    .Select(x => x.SPC.ComponentValue).Sum().ToDecimal();
                empDtl.NetAmount = empDtl.TotalEarning - empDtl.TotalDeduction;
            }
        }
        private void PopulatePaymentAccounts()
        {
            try
            {
                if (cmbMode.SelectedValue.ToInt32() == (int)ENMVPaymentMode.Cash)
                {
                    cmbBankCashAccount.DisplayMember = "LedgerName";
                    cmbBankCashAccount.ValueMember = "id";
                    List<AccountLedger> entPaymentAccounts = aniHelper.GetAccountLedgers((int)ENAccountGroups.CashinHand).ToList();
                    cmbBankCashAccount.DataSource = entPaymentAccounts.ToList();
                    
                }
                else if (cmbMode.SelectedValue.ToInt32() == (int)ENMVPaymentMode.Bank)
                {
                    cmbBankCashAccount.DisplayMember = "LedgerName";
                    cmbBankCashAccount.ValueMember = "id";
                    List<AccountLedger> entPaymentAccounts = aniHelper.GetAccountLedgers((int)ENAccountGroups.Banks).ToList();
                    cmbBankCashAccount.DataSource = entPaymentAccounts.ToList();                    
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulatSalaryPayment()
        {
            try
            {
                m_SalaryPaymentHDRs = db.SalaryPaymentHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {

                List<MasterValue> masterValues = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.PaymentMode).OrderBy(x => x.Name).ToList();
                cmbMode.DataSource = masterValues;
                cmbMode.DisplayMember = "Description";
                cmbMode.ValueMember = "id";
                cmbMode.SelectedIndex = -1;

                List<Employee> employess = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.PayrollAdmin).OrderBy(x => x.Name).ToList();
                Employee employee = new Employee { id = 0, Name = MessageKeys.MsgNone };
                employess.Add(employee);
                cmbEmployee.DataSource = employess;
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "id";      
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtVoucherNo, MessageKeys.MsgEnterVoucherNumber);
                tooltip.SetToolTip(dtPaymentDate, MessageKeys.MsgEnterSalaryPaymentDate);
                tooltip.SetToolTip(cmbMode, MessageKeys.MsgChooseEmployeeType);

                tooltip.SetToolTip(cmbBankCashAccount, MessageKeys.MsgChooseCategory);
                tooltip.SetToolTip(cmbMode, MessageKeys.MsgChooseEmployeeType);
                tooltip.SetToolTip(cmbEmployee, MessageKeys.MsgSelectPayrollAdmin);
                tooltip.SetToolTip(txtBankAccountNo, MessageKeys.MsgTotal);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnBindGrid()
        {
            dgvEmployeeDTL.AutoGenerateColumns = false;
            dgvEmployeeDTL.DataSource = null;
            bindEmployeeDTL.DataSource = null;
            bindEmployeeDTL.DataSource = entSalaryPaymentEmployeeDtls;
            dgvEmployeeDTL.DataSource = bindEmployeeDTL;
        }
        private void FnClearAll()
        {
            entSalaryPaymentHDR = new SalaryPaymentHDR();
            m_SalaryPaymentHDRs = new List<SalaryPaymentHDR>();
            entVoucherHdr = new VoucherHDR();
            objLib = new CommonLibClasses();

            entSalaryPaymentEmployeeDtls = new List<SalaryPaymentEmployeeDTL>();
            entSalaryPaymentEmployeeDtlsOld = new List<SalaryPaymentEmployeeDTL>();
            gvEarnings.DataSource = null;
            cmbMode.Focus();
            FnBindGrid();
        }
        private void GetSeqNo(string svno)
        {
            int iVoucherTypeID = 0;
            int iDepoID = 0;
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalaryPayment, iVoucherTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void PostVoucher()
        {            
            bool blnNewRecord;
            if (!NewRecord && entSalaryPaymentHDR.FK_VoucherHdrID != null && entSalaryPaymentHDR.FK_VoucherHdrID != 0)
            {
                entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalaryPaymentHDR.FK_VoucherHdrID).SingleOrDefault();
                blnNewRecord = false;
            }
            else
            {
                entVoucherHdr = new VoucherHDR();
                blnNewRecord = true;
            }
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            decimal dcExRate = 1;

            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtPaymentDate.Value
                , GlobalFunctions.CompanyCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SAL_PAY");

            var vDtls = (from empDtl in entSalaryPaymentEmployeeDtls
                         join procDtl in db.SalaryProcessingEmployeeDTLs on empDtl.FK_SalaryProcessingEmployeeDTLID equals procDtl.id
                         join emp in db.Employees on procDtl.FK_EmployeeID equals emp.id
                        select new { empDtl, emp }).ToList();
            foreach (var item in vDtls)
            {
                //Debit Amount to Employee Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, item.emp.FK_Account.toInt32(), cmbBankCashAccount.Text, dcExRate, item.empDtl.PaymentAmount.ToDecimal(), 1 , "", "");

                //Credit Amount to Bank / Cash Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, cmbBankCashAccount.SelectedValue.ToInt32(), item.emp.Name, dcExRate, item.empDtl.PaymentAmount.ToDecimal(), -1, "", "");
            }
            
            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            //entAnalysisDTLs = entSalesAnalysisDTLs.Select(x => new AnalysisDTL
            //{
            //    AnalysisType = x.FK_MTAnalysisType,
            //    AnalysisValue = x.FK_MVAnalysisValue,
            //    Percentage = x.Percentage,
            //    Value = x.Value
            //}).ToList();

            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTLs);

        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.SalaryPaymentHDRs.OrderByDescending(x => x.id)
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
            int _id = db.SalaryPaymentHDRs
                .Where(x => x.VoucherNo == sVNo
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
        public override void ReLoadData(int HDRID)
        {

            db = atContext.CreateContext();
            entSalaryPaymentHDR = db.SalaryPaymentHDRs.Where(x => x.id == HDRID).SingleOrDefault();
            if (entSalaryPaymentHDR != null)
            {
                NewRecord = false;
                txtVoucherNo.Text = entSalaryPaymentHDR.VoucherNo;
                dtPaymentDate.Value = entSalaryPaymentHDR.PaymentDate.Value;
                txtProcessVoucherNo.Tag = entSalaryPaymentHDR.FK_SalaryProcessingHDRID;
                var procHdr = (from pHdr in db.SalaryProcessingHDRs
                               join pr in db.SalaryPeriods on pHdr.FK_PeriodID equals pr.id
                               where pHdr.id == entSalaryPaymentHDR.FK_SalaryProcessingHDRID
                               select new { pHdr, pr }).SingleOrDefault();
                if (procHdr == null) return;
                txtProcessVoucherNo.Text = procHdr.pHdr.VoucherNo;
                txtPeriod.Text = procHdr.pr.PeriodName;
                if (procHdr.pHdr.FK_HRHDRID == null)
                {
                    txtHR.Text = MessageKeys.MsgNone;
                }
                else
                {
                    Employee employee = db.Employees.Where(x => x.id == procHdr.pHdr.FK_HRHDRID.Value).SingleOrDefault();
                    if (employee != null)
                        txtHR.Text = employee.Name;
                    else
                        txtHR.Text = "";
                }
                if (entSalaryPaymentHDR.FK_EmployeeID != null)
                {
                    cmbEmployee.SelectedValue = entSalaryPaymentHDR.FK_EmployeeID;
                }
                else
                {
                    cmbEmployee.SelectedValue = 0;
                }
                cmbMode.SelectedValue = entSalaryPaymentHDR.FK_PaymentMode;
                cmbBankCashAccount.SelectedValue = entSalaryPaymentHDR.FK_BankorCashAccountID;
                txtBankAccountNo.Text = entSalaryPaymentHDR.BankAccountNumber;
                txtIFSCCode.Text = entSalaryPaymentHDR.IFSCCode;


                if (!entSalaryPaymentHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entSalaryPaymentHDR.Cancelled.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblStatus.Visible = true;
                    EditButton.Visible = SaveButton.Visible = false;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    EditButton.Visible = SaveButton.Visible = true;
                }

                

                //Load Employee Dtls
                entSalaryPaymentEmployeeDtls = db.SalaryPaymentEmployeeDTLs
                    .Where(x => x.FK_SalaryPaymentHDRID == entSalaryPaymentHDR.id).ToList();
                //entSalaryPaymentEmployeeDtls.ForEach(x =>
                //{
                //    x.EmployeeName = x.TB_PRS_SalaryProcessingEmployeeDTL.TB_ADM_Employee.Name;
                //    List<SalaryProcessingComponentDTL> componentDTLs = db.SalaryProcessingComponentDTLs
                //                    .Where(y => y.FK_SalaryProcessingEmployeeDTLID == x.FK_SalaryProcessingEmployeeDTLID).ToList();

                //    x.TotalEarning = componentDTLs
                //                    .Where(x1 => x1.ComponentTypeID == (int)ENMVSalaryComponentType.Earning)
                //                    .Select(x1 => x1.ComponentValue)
                //                    .Sum().ToDecimal();
                //    x.TotalDeduction = componentDTLs
                //                    .Where(x1 => x1.ComponentTypeID == (int)ENMVSalaryComponentType.Deduction)
                //                    .Select(x1 => x1.ComponentValue)
                //                    .Sum().ToDecimal();
                    
                //});
                UpdateEmployeeDtlTotals();

                entSalaryPaymentEmployeeDtlsOld = new List<SalaryPaymentEmployeeDTL>(entSalaryPaymentEmployeeDtls);
                
                FnBindGrid();
                CalcGrandTotal();                
            }
        }
        #endregion

        #region Form Events
        private void SalaryPaymentView_atInitialise()
        {
            PopulateCombos();
            InitGridColumns();
            ShowToolTip();
            ShareButton.Visible = SettingsButton.Visible = false;
        }
        private void SalaryPaymentView_atNewClick(object source)
        {
            DisableControls();
            PopulatSalaryPayment();
            FnClearAll();
            FnBindGrid();
            InitGridColumns();
            GetSeqNo("");
        }
        private void SalaryPaymentView_atAfterInitialise()
        {
            NewClick();
        }
        private bool SalaryPaymentView_atSaveClick(object source, SaveClickEventArgs e)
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
                    entSalaryPaymentHDR.Sanctioned = true;
                    PostVoucher();

                }
                else
                {
                    entSalaryPaymentHDR.Sanctioned = false;
                }
                #endregion
                #region Saving SalaryPaymentHDR
                entSalaryPaymentHDR.ContextID = iContextID;
                entSalaryPaymentHDR.LocationID = GlobalFunctions.LoginLocationID;
                entSalaryPaymentHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entSalaryPaymentHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSalaryPaymentHDR.VoucherNo = txtVoucherNo.Text;
                entSalaryPaymentHDR.PaymentDate = dtPaymentDate.Value;
                entSalaryPaymentHDR.FK_SalaryProcessingHDRID = txtProcessVoucherNo.Tag.ToInt32();
                if (cmbEmployee.SelectedValue.ToInt32() != 0 && cmbEmployee.SelectedValue != null)
                {
                    entSalaryPaymentHDR.FK_EmployeeID = cmbEmployee.SelectedValue.ToInt32();
                }
                entSalaryPaymentHDR.FK_PaymentMode = cmbMode.SelectedValue.ToInt32();
                entSalaryPaymentHDR.FK_BankorCashAccountID = cmbBankCashAccount.SelectedValue.ToInt32();
                entSalaryPaymentHDR.BankAccountNumber = txtBankAccountNo.Text;
                entSalaryPaymentHDR.IFSCCode = txtIFSCCode.Text;
                entSalaryPaymentHDR.FK_VoucherHdrID = entVoucherHdr.id;
                entSalaryPaymentHDR.PaymentAmount = lblGrandTotal.Value;
                entSalaryPaymentHDR.Sanctioned = true;
                entSalaryPaymentHDR.Cancelled = false;
                if (NewRecord)
                {
                    db.SalaryPaymentHDRs.AddObject(entSalaryPaymentHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalaryPaymentHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted EmployeeDTLs Items
                var a1 = entSalaryPaymentEmployeeDtlsOld.Select(x => new { id = x.id });
                var a2 = entSalaryPaymentEmployeeDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalaryPaymentEmployeeDTL delItem = entSalaryPaymentEmployeeDtlsOld.Where(x => x.id == deletedItem.id).First();
                    db.SalaryPaymentEmployeeDTLs.DeleteObject(delItem);
                    entSalaryPaymentEmployeeDtls.Remove(delItem);
                }
                #endregion
                
                #region Removing Grid Items of Analysis
                //var an1 = entOldBankVoucherAnalysisDTLs.Select(x => new { id = x.id });
                //var an2 = entBankVoucherAnalysisDTLs.Select(y => new { id = y.id });
                //var andeletedItems = an1.Except(an2);
                //foreach (var andeletedItem in andeletedItems)
                //{
                //    BankVoucherAnalysisDTL andelItem = entOldBankVoucherAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                //    db.BankVoucherAnalysisDTLs.DeleteObject(andelItem);
                //    entBankVoucherAnalysisDTLs.Remove(andelItem);
                //}
                #endregion
                #region Adding or Updating EmployeeDTLs
                foreach (SalaryPaymentEmployeeDTL empDTL in bindEmployeeDTL.List)
                {
                    if (empDTL.PaymentAmount != null)
                    {
                        empDTL.FK_SalaryPaymentHDRID = entSalaryPaymentHDR.id;
                        empDTL.ContextID = iContextID;
                        empDTL.LocationID = GlobalFunctions.LoginLocationID;
                        empDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalaryPaymentEmployeeDTLs.Where(x => x.id == empDTL.id).ToList().Count == 0)
                        {
                            db.SalaryPaymentEmployeeDTLs.AddObject(empDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(empDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                
                #region Adding or Updating of Analysis
                //foreach (BankVoucherAnalysisDTL anlysisdtl in entBankVoucherAnalysisDTLs)
                //{
                //    anlysisdtl.FK_BankVoucherHDRID = entSalaryPaymentHDR.id;
                //    anlysisdtl.ContextID = iContextID;
                //    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                //    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                //    if (db.BankVoucherAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                //    {
                //        db.BankVoucherAnalysisDTLs.AddObject(anlysisdtl);
                //    }
                //    else
                //    {
                //        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                //    }
                //}
                #endregion
                db.SaveChanges();
                //if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                //if (GlobalFunctions.blnDataSync) { GlobalFunctions.AddToDataSync(entSalaryPaymentHDR.id, "BP"); }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_SalaryPaymentVoucherNo"))
                    {
                        return SalaryPaymentView_atSaveClick(source, e);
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
        private void SalaryPaymentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = db.SalaryPaymentHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                                       .Select(x => new { x.id, VoucherNo = x.VoucherNo, PayrollAdmin = x.TB_ADM_Employee.Name }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool SalaryPaymentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProcess = new { id = 0, VoucherNo = "", PayrollAdmin = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vProcess).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private bool SalaryPaymentView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (cmbMode.SelectedValue == null) { errProvider.SetError(cmbMode, MessageKeys.MsgModeMustBeSelected); cmbMode.Focus(); return false; }
                if (cmbBankCashAccount.SelectedValue == null) { errProvider.SetError(cmbBankCashAccount, MessageKeys.MsgBankOrCashAccountMustBeSelected); cmbBankCashAccount.Focus(); return false; }
                if (cmbEmployee.SelectedValue == null) { errProvider.SetError(cmbEmployee, MessageKeys.MsgSelectPayrollAdmin); cmbEmployee.Focus(); return false; }
                if (entSalaryPaymentEmployeeDtls.Where(x => x.PaymentAmount != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); btnSelect.Focus(); return false; }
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
        private bool SalaryPaymentView_atDelete(object source, DeleteClickEventArgs e)
        {
            if (GlobalFunctions.blnVoucherCancelling)
            {
                entSalaryPaymentHDR.Cancelled = true;
                aniHelper.DeleteVoucher(entSalaryPaymentHDR.FK_VoucherHdrID, ref db);
                db.ObjectStateManager.ChangeObjectState(entSalaryPaymentHDR, System.Data.EntityState.Modified);
            }
            else
            {
                foreach (SalaryPaymentEmployeeDTL empDTL in entSalaryPaymentEmployeeDtls)
                {
                    if (empDTL.TB_PRS_SalaryProcessingEmployeeDTL.FK_EmployeeID != null)
                    {
                        db.SalaryPaymentEmployeeDTLs.DeleteObject(empDTL);
                    }
                }
                aniHelper.DeleteVoucher(entSalaryPaymentHDR.FK_VoucherHdrID, ref db);
                db.SalaryPaymentHDRs.DeleteObject(entSalaryPaymentHDR);
            }
            db.SaveChanges();
            NewClick();
            return true;
        }
        private void SalaryPaymentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            DisableControls();
        }
        private bool SalaryPaymentView_atPrint(object source)
        {
            if (entSalaryPaymentHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Salary Payment", entSalaryPaymentHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        #endregion

        #region Control Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProcessingPaymentMappingView processingPayment = new ProcessingPaymentMappingView(entSalaryPaymentHDR, _NumberFormat);
            if (processingPayment.ShowDialog() == DialogResult.OK)
            {
                entSalaryPaymentEmployeeDtls = new List<SalaryPaymentEmployeeDTL>();
                DataRow[] rows = processingPayment.dtMappHDR.Select("Selected=1");
                txtProcessVoucherNo.Text = rows[0]["VoucherNo"].ToString2();
                txtProcessVoucherNo.Tag = rows[0]["ProcessID"].ToString2();
                txtPeriod.Text = rows[0]["Period"].ToString2();
                txtHR.Text = rows[0]["HR"].ToString2();

                rows = processingPayment.dtMappDTL.Select("Selected=1");
                foreach (DataRow row in rows)
                {
                    SalaryPaymentEmployeeDTL employeeDTL = new SalaryPaymentEmployeeDTL()
                    {
                        id = -(entSalaryPaymentEmployeeDtls.Count() + 1),
                        EmployeeName = row["EmployeeName"].ToString2(),
                        FK_SalaryProcessingEmployeeDTLID = row["FK_SalaryProcessingEmployeeDTLID"].ToInt32(),
                        PaymentAmount = row["PaymentAmount"].ToString2().ToDecimal()
                    };
                    entSalaryPaymentEmployeeDtls.Add(employeeDTL);
                }
                UpdateEmployeeDtlTotals();
                FnBindGrid();
                CalcGrandTotal();
            }
        }
        private void cmbMode_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulatePaymentAccounts();
        }

        private void dgvEmployeeDTL_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmployeeDTL.CurrentCell != null)
            {
                int iRow = dgvEmployeeDTL.CurrentCell.RowIndex;
                int iDtlID = dgvEmployeeDTL.Rows[iRow].Cells[col_ProcEmpDtlID.Name].Value.ToInt32();
                string sEmpName = dgvEmployeeDTL.Rows[iRow].Cells[col_Employee.Name].Value.ToString2();
                FnBindComponentDTLGrids(iDtlID, sEmpName);
            }
        }

        private void dgvEmployeeDTL_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcGrandTotal();
        }

        #endregion

    }
}
