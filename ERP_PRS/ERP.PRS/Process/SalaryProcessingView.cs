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
using atACC.Payroll.SubForms;

namespace atACC.Payroll
{
    public partial class SalaryProcessingView : SearchFormBase2
    {
        #region Constructors

        public SalaryProcessingView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_SalaryProcessingView);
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
        //Employee EmpName;

        private SalaryProcessingHDR entSalaryProcessingHDR;
        private List<SalaryProcessingHDR> m_SalaryProcessingHDRs;
        private List<SalaryProcessingEmployeeDTL> entSalaryProcessingEmployeeDtls;
        private List<SalaryProcessingEmployeeDTL> entSalaryProcessingEmployeeDtlsOld;
        private List<SalaryProcessingComponentDTL> entSalaryProcessingComponentDtls;
        private List<SalaryProcessingComponentDTL> entSalaryProcessingComponentDtlsOld;
        private List<SalaryAdvanceLoanRecovery> entSalaryAdvanceLoanRecovery;
        private List<SalaryAdvanceLoanRecovery> entSalaryAdvanceLoanRecoveryOld;

        VoucherHDR entVoucherHdr;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        ToolTip tooltip;
        bool blnFromOtherForm = false;
        bool blnSanctioningRequired = false;
        #endregion

        #region Private Methods
        private void InitGridColumns()
        {
            string NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            col_NetAmount.DefaultCellStyle.Format = NumberFormat;
            col_TotalDeduction.DefaultCellStyle.Format = NumberFormat;
            col_TotalEarning.DefaultCellStyle.Format = NumberFormat;

            gvEarnings.AutoGenerateColumns = false;
            gvDeductions.AutoGenerateColumns = false;
            
            col_ValueDed.DefaultCellStyle.Format = NumberFormat;
            col_ValueErn.DefaultCellStyle.Format = NumberFormat;
            lblGrandTotal.Format = NumberFormat;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            lblStatus.Visible = false;
            ShareButton.Visible = false;
            SettingsButton.Visible = false;
            SaveButton.Visible = EditButton.Visible = true;
        }
        private void CalcGrandTotal()
        {
            lblGrandTotal.Value = entSalaryProcessingEmployeeDtls.Sum(x => x.NetPay).ToDecimal();
        }
        private bool IsNewEmployee(int empID)
        {
            return !entSalaryProcessingEmployeeDtls.Any(x => x.FK_EmployeeID == empID);
        }
        private void FnBindComponentDTLGrids(int iDtlID, string sEmpName)
        {
            List<SalaryProcessingComponentDTL> earnCompDTLs = entSalaryProcessingComponentDtls
                .Where(x => x.ComponentTypeID == (int)ENMVSalaryComponentType.Earning 
                && x.FK_SalaryProcessingEmployeeDTLID == iDtlID)
                .ToList();
            List<SalaryProcessingComponentDTL> dedCompDTLs = entSalaryProcessingComponentDtls
                .Where(x => x.ComponentTypeID == (int)ENMVSalaryComponentType.Deduction 
                && x.FK_SalaryProcessingEmployeeDTLID == iDtlID)
                .ToList();
            gvEarnings.DataSource = null;
            gvDeductions.DataSource = null;
            gvEarnings.DataSource = earnCompDTLs;
            gvDeductions.DataSource = dedCompDTLs;
            gvDeductions.CurrentCell = gvEarnings.CurrentCell = null;
            lblCompSalaryEmployee.Text =  lblCompSalaryEmployee.Tag + (sEmpName ==""? "" : " (" + sEmpName + ")");
        }
        
        #endregion

        #region Populate Events
        public void PopulatSalaryProcessing()
        {
            try
            {
                m_SalaryProcessingHDRs = db.SalaryProcessingHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                cmbSalaryPeriod.DataSource = db.SalaryPeriods.OrderByDescending(x => x.PeriodYear).ToList();
                cmbSalaryPeriod.DisplayMember = "PeriodName";
                cmbSalaryPeriod.ValueMember = "id";
                cmbSalaryPeriod.SelectedIndex = -1;

                List<Employee> hrEmployess = db.Employees.Where(x=>x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.PayrollManager).OrderBy(x => x.Name).ToList();
                Employee entemployee = new Employee();
                entemployee.id = 0;
                entemployee.Name = MessageKeys.MsgNone;
                hrEmployess.Insert(0, entemployee);
                cmbPM.DataSource = hrEmployess;
                cmbPM.DisplayMember = "Name";
                cmbPM.ValueMember = "id";

                List<Department> departments = db.Departments.OrderBy(x => x.Name).ToList();
                Department department = new Department { id = 0, Name = MessageKeys.MsgAll };
                departments.Add(department);
                cmbDepartment.DataSource = departments;
                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "id";
                cmbDepartment.SelectedIndex = -1;

                List<Designation> designations = db.Designations.OrderBy(x => x.Name).ToList();
                Designation designation = new Designation() { id = 0, Name = MessageKeys.MsgAll };
                designations.Add(designation);
                cmbDesignation.DataSource = designations;
                cmbDesignation.DisplayMember = "Name";
                cmbDesignation.ValueMember = "id";
                cmbDesignation.SelectedIndex = -1;

                List<Category> categories = db.Categorys.OrderBy(x => x.Name).ToList();
                Category category = new Category() { id = 0, Name = MessageKeys.MsgAll };
                categories.Add(category);
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "id";
                cmbCategory.SelectedIndex = -1;

                List<MasterValue> masterValues = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.EmployeeType).OrderBy(x => x.Name).ToList();
                MasterValue masterValue = new MasterValue() { id = 0, Description = MessageKeys.MsgAll };
                masterValues.Add(masterValue);
                cmbEmployeeType.DataSource = masterValues;
                cmbEmployeeType.DisplayMember = "Description";
                cmbEmployeeType.ValueMember = "id";
                cmbEmployeeType.SelectedIndex = -1;
                               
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
                tooltip.SetToolTip(cmbSalaryPeriod, MessageKeys.MsgChooseSalaryPeriod);
                tooltip.SetToolTip(dtProcessingDate, MessageKeys.MsgEnterSalaryProcessingDate);
                tooltip.SetToolTip(cmbPM, MessageKeys.MsgSelectPayrollManager);
                tooltip.SetToolTip(cmbEmployeeType, MessageKeys.MsgChooseEmployeeType);
                tooltip.SetToolTip(cmbDepartment, MessageKeys.MsgChooseDepartment);
                tooltip.SetToolTip(cmbDesignation, MessageKeys.MsgChooseDesignation);
                tooltip.SetToolTip(cmbCategory, MessageKeys.MsgChooseCategory);
                tooltip.SetToolTip(cmbEmployeeType, MessageKeys.MsgChooseEmployeeType);
                tooltip.SetToolTip(txtName, MessageKeys.MsgChooseEmployee);
                tooltip.SetToolTip(txtTotalAmount, MessageKeys.MsgTotal);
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
            bindEmployeeDTL.DataSource = entSalaryProcessingEmployeeDtls;
            dgvEmployeeDTL.DataSource = bindEmployeeDTL;
        }
        private void FnClearAll()
        {
            entSalaryProcessingHDR = new SalaryProcessingHDR();
            m_SalaryProcessingHDRs = new List<SalaryProcessingHDR>();
            entVoucherHdr = new VoucherHDR();
            objLib = new CommonLibClasses();

            entSalaryProcessingEmployeeDtls = new List<SalaryProcessingEmployeeDTL>();
            entSalaryProcessingEmployeeDtlsOld = new List<SalaryProcessingEmployeeDTL>();
            entSalaryProcessingComponentDtls = new List<SalaryProcessingComponentDTL>();
            entSalaryProcessingComponentDtlsOld = new List<SalaryProcessingComponentDTL>();
            entSalaryAdvanceLoanRecovery = new List<SalaryAdvanceLoanRecovery>();
            entSalaryAdvanceLoanRecoveryOld = new List<SalaryAdvanceLoanRecovery>();
            gvDeductions.DataSource = null;
            gvEarnings.DataSource = null;
            cmbSalaryPeriod.Focus();
            FnBindGrid();
        }
        private void GetSeqNo(string svno)
        {
            int iVoucherTypeID = 0;
            int iDepoID = 0;
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalaryProcessing, iVoucherTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }

        private void PostVoucher()
        {            
            bool blnNewRecord;
            if (!NewRecord && entSalaryProcessingHDR.FK_VoucherHdrID != null && entSalaryProcessingHDR.FK_VoucherHdrID != 0)
            {
                entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalaryProcessingHDR.FK_VoucherHdrID).SingleOrDefault();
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
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtProcessingDate.Value
                , GlobalFunctions.CompanyCurrencyID, lblGrandTotal.Value, txtVoucherNo.Text, "SAL_PRO");

            var vDtls = (from empDtl in entSalaryProcessingEmployeeDtls
                        join comDtl in entSalaryProcessingComponentDtls on empDtl.id equals comDtl.FK_SalaryProcessingEmployeeDTLID
                        join emp in db.Employees on empDtl.FK_EmployeeID equals emp.id
                        join com in db.SalaryComponents on comDtl.FK_SalaryComponentID equals com.id
                        select new { empDtl, comDtl, emp, com }).ToList();
            foreach (var item in vDtls)
            {
                int iCompDebitCredit = (item.com.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning ? 1 : -1);
                int iEmpDebitCredit = (item.com.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Deduction ? 1 : -1);

                //Debit / Credit Amount to Component Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, item.com.FK_Account.toInt32(), item.emp.Name, dcExRate, item.comDtl.ComponentValue.ToDecimal(), iCompDebitCredit, "Salary Processing", "");

                //Credit / Debit Amount to Employee Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, item.emp.FK_Account.toInt32(), item.com.ComponentName, dcExRate, item.comDtl.ComponentValue.ToDecimal(), iEmpDebitCredit, "Salary Processing", "");

                if (item.com.FK_SystemType == (int)ENMVRePaymentType.Advance ||
                    item.com.FK_SystemType == (int)ENMVRePaymentType.Loan)
                {
                    string sComments = (item.com.FK_SystemType == (int)ENMVRePaymentType.Advance ? "Advance Repayment" : "Loan Repayment");
                    //Credit / Debit Amount to Component Account
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, item.com.FK_Account.toInt32(), item.emp.Name, dcExRate, item.comDtl.ComponentValue.ToDecimal(), -iCompDebitCredit, sComments, "");

                    //Debit / Credit  Amount to Employee Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, item.emp.FK_Account.toInt32(), item.com.ComponentName, dcExRate, item.comDtl.ComponentValue.ToDecimal(), -iEmpDebitCredit, sComments, "");

                }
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
            List<UpDownData> _Vouchers = db.SalaryProcessingHDRs.OrderByDescending(x => x.id)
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
            int _id = db.SalaryProcessingHDRs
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
            entSalaryProcessingHDR = db.SalaryProcessingHDRs.Where(x => x.id == HDRID).SingleOrDefault();
            if (entSalaryProcessingHDR != null)
            {
                NewRecord = false;
                txtVoucherNo.Text = entSalaryProcessingHDR.VoucherNo;
                dtProcessingDate.Value = entSalaryProcessingHDR.ProcessingDate.Value;                
                cmbSalaryPeriod.SelectedValue = entSalaryProcessingHDR.FK_PeriodID;
                if (entSalaryProcessingHDR.FK_HRHDRID != null)
                {
                    cmbPM.SelectedValue = entSalaryProcessingHDR.FK_HRHDRID;
                }
                else
                {
                    cmbPM.SelectedValue = 0;
                }
                if (!entSalaryProcessingHDR.Sanctioned.toBool())
                {
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                    lblStatus.Visible = true;
                }
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
                if (entSalaryProcessingHDR.Cancelled.toBool())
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

                //Load Component Dtls
                entSalaryProcessingComponentDtls = (from edtl in db.SalaryProcessingEmployeeDTLs
                                  join cdtl in db.SalaryProcessingComponentDTLs on edtl.id equals cdtl.FK_SalaryProcessingEmployeeDTLID
                                  where edtl.FK_SalaryProcessingHDRID == entSalaryProcessingHDR.id
                                  select cdtl).ToList();
                entSalaryProcessingComponentDtls.ForEach(z =>
                {
                    z.ComponentName = z.TB_PRS_SalaryComponent.ComponentName;
                    z.ComponentTypeID = z.TB_PRS_SalaryComponent.FK_SalaryComponentType.ToInt32();
                    z.EmployeeID = z.TB_PRS_SalaryProcessingEmployeeDTL.FK_EmployeeID.ToInt32();
                });

                //Load Employee Dtls
                entSalaryProcessingEmployeeDtls = db.SalaryProcessingEmployeeDTLs
                    .Where(x => x.FK_SalaryProcessingHDRID == entSalaryProcessingHDR.id).ToList();
                entSalaryProcessingEmployeeDtls.ForEach(x =>
                {
                    x.EmployeeName = x.TB_ADM_Employee.Name;
                    List<SalaryProcessingComponentDTL> componentDTLs = entSalaryProcessingComponentDtls
                                    .Where(y => y.FK_SalaryProcessingEmployeeDTLID == x.id).ToList();

                    x.TotalEarning = componentDTLs
                                    .Where(x1 => x1.ComponentTypeID == (int)ENMVSalaryComponentType.Earning)
                                    .Select(x1 => x1.ComponentValue)
                                    .Sum().ToDecimal();
                    x.TotalDeduction = componentDTLs
                                    .Where(x1 => x1.ComponentTypeID == (int)ENMVSalaryComponentType.Deduction)
                                    .Select(x1 => x1.ComponentValue)
                                    .Sum().ToDecimal();

                });

                //Load SalaryAdvanceLoanRecovery
                entSalaryAdvanceLoanRecovery = db.SalaryAdvanceLoanRecoverys
                    .Where(x => x.FK_SalaryProcessingHDRID == entSalaryProcessingHDR.id).ToList();

                entSalaryProcessingComponentDtlsOld = new List<SalaryProcessingComponentDTL>(entSalaryProcessingComponentDtls);
                entSalaryProcessingEmployeeDtlsOld = new List<SalaryProcessingEmployeeDTL>(entSalaryProcessingEmployeeDtls);
                entSalaryAdvanceLoanRecoveryOld = new List<SalaryAdvanceLoanRecovery>(entSalaryAdvanceLoanRecovery);

                FnBindGrid();
                CalcGrandTotal();
            }
        }
        #endregion

        #region Form Events
        private void SalaryProcessingView_atInitialise()
        {
            PopulateCombos();
            InitGridColumns();
            ShowToolTip();
            ShareButton.Visible = SettingsButton.Visible = false;
        }
        private void SalaryProcessingView_atNewClick(object source)
        {
            PopulatSalaryProcessing();
            FnClearAll();
            FnBindGrid();
            GetSeqNo("");
            InitGridColumns();
            cmbSalaryPeriod.Focus();
        }
        private void SalaryProcessingView_atAfterInitialise()
        {
            NewClick();
        }
        private bool SalaryProcessingView_atSaveClick(object source, SaveClickEventArgs e)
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
                    entSalaryProcessingHDR.Sanctioned = true;
                    PostVoucher();

                }
                else
                {
                    entSalaryProcessingHDR.Sanctioned = false;
                }
                #endregion
                #region Saving BankVoucherHDR
                entSalaryProcessingHDR.ContextID = iContextID;
                entSalaryProcessingHDR.LocationID = GlobalFunctions.LoginLocationID;
                entSalaryProcessingHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entSalaryProcessingHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSalaryProcessingHDR.VoucherNo = txtVoucherNo.Text;
                entSalaryProcessingHDR.ProcessingDate = dtProcessingDate.Value;
                entSalaryProcessingHDR.FK_PeriodID = cmbSalaryPeriod.SelectedValue.ToString().ToInt32();
                if (cmbPM.SelectedValue.ToInt32() != 0 && cmbPM.SelectedValue != null)
                {
                    entSalaryProcessingHDR.FK_HRHDRID = cmbPM.SelectedValue.ToString().ToInt32();
                }
                entSalaryProcessingHDR.FK_VoucherHdrID = entVoucherHdr.id;
                entSalaryProcessingHDR.TotalAmount = lblGrandTotal.Value;
                entSalaryProcessingHDR.Sanctioned = true;
                entSalaryProcessingHDR.Cancelled = false;
                if (NewRecord)
                {
                    db.SalaryProcessingHDRs.AddObject(entSalaryProcessingHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalaryProcessingHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted EmployeeDTLs Items
                var a1 = entSalaryProcessingEmployeeDtlsOld.Select(x => new { id = x.id });
                var a2 = entSalaryProcessingEmployeeDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalaryProcessingEmployeeDTL delItem = entSalaryProcessingEmployeeDtlsOld.Where(x => x.id == deletedItem.id).First();
                    db.SalaryProcessingEmployeeDTLs.DeleteObject(delItem);
                    entSalaryProcessingEmployeeDtls.Remove(delItem);
                }
                #endregion
                #region Removing Deleted ComponentDTLs Items
                var cAl1 = entSalaryProcessingComponentDtlsOld.Select(x => new { id = x.id });
                var cAl2 = entSalaryProcessingComponentDtls.Select(y => new { id = y.id });
                var deletedAllocation = cAl1.Except(cAl2);
                foreach (var deletedItem in deletedAllocation)
                {
                    SalaryProcessingComponentDTL delItem = entSalaryProcessingComponentDtlsOld.Where(x => x.id == deletedItem.id).First();
                    db.SalaryProcessingComponentDTLs.DeleteObject(delItem);
                    entSalaryProcessingComponentDtls.Remove(delItem);
                }
                #endregion
                #region Removing Deleted AdvanceLoan Items
                cAl1 = entSalaryAdvanceLoanRecoveryOld.Select(x => new { id = x.id });
                cAl2 = entSalaryAdvanceLoanRecovery.Select(y => new { id = y.id });
                deletedAllocation = cAl1.Except(cAl2);
                foreach (var deletedItem in deletedAllocation)
                {
                    SalaryAdvanceLoanRecovery delItem = entSalaryAdvanceLoanRecoveryOld.Where(x => x.id == deletedItem.id).First();
                    db.SalaryAdvanceLoanRecoverys.DeleteObject(delItem);
                    entSalaryAdvanceLoanRecovery.Remove(delItem);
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
                foreach (SalaryProcessingEmployeeDTL empDTL in entSalaryProcessingEmployeeDtls)
                {
                    if (empDTL.FK_EmployeeID != null)
                    {
                        empDTL.FK_SalaryProcessingHDRID = entSalaryProcessingHDR.id;
                        empDTL.ContextID = iContextID;
                        empDTL.LocationID = GlobalFunctions.LoginLocationID;
                        empDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalaryProcessingEmployeeDTLs.Where(x => x.id == empDTL.id).ToList().Count == 0)
                        {
                            db.SalaryProcessingEmployeeDTLs.AddObject(empDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(empDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Adding or Updating ComponentDTLs
                foreach (SalaryProcessingComponentDTL componentDTL in entSalaryProcessingComponentDtls)
                {
                    if (componentDTL.FK_SalaryProcessingEmployeeDTLID != null)
                    {
                        componentDTL.ContextID = iContextID;
                        componentDTL.LocationID = GlobalFunctions.LoginLocationID;
                        componentDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalaryProcessingComponentDTLs.Where(x => x.id == componentDTL.id).ToList().Count == 0)
                        {
                            db.SalaryProcessingComponentDTLs.AddObject(componentDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(componentDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Adding or Updating AdvanceLoanRecovery
                foreach (SalaryAdvanceLoanRecovery recDTL in entSalaryAdvanceLoanRecovery)
                {
                    if (recDTL.FK_SalaryProcessingEmployeeDTLID != null)
                    {
                        recDTL.ContextID = iContextID;
                        recDTL.LocationID = GlobalFunctions.LoginLocationID;
                        recDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        recDTL.FK_SalaryProcessingHDRID = entSalaryProcessingHDR.id;
                        if (db.SalaryAdvanceLoanRecoverys.Where(x => x.id == recDTL.id).ToList().Count == 0)
                        {
                            db.SalaryAdvanceLoanRecoverys.AddObject(recDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(recDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Adding or Updating of Analysis
                //foreach (BankVoucherAnalysisDTL anlysisdtl in entBankVoucherAnalysisDTLs)
                //{
                //    anlysisdtl.FK_BankVoucherHDRID = entSalaryProcessingHDR.id;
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
                //if (GlobalFunctions.blnDataSync) { GlobalFunctions.AddToDataSync(entSalaryProcessingHDR.id, "BP"); }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_SalaryProcessingVoucherNo"))
                    {
                        return SalaryProcessingView_atSaveClick(source, e);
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
        private void SalaryProcessingView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = db.SalaryProcessingHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                                        .Select(x => new { x.id, VoucherNo = x.VoucherNo, Period = x.TB_PRS_SalaryPeriod.PeriodName, PayrollManager = x.TB_ADM_Employee.Name }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool SalaryProcessingView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProcess = new { id = 0, VoucherNo = string.Empty, Period = string.Empty, PayrollManager = string.Empty };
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
        private bool SalaryProcessingView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                if (entSalaryProcessingEmployeeDtls.Where(x => x.FK_EmployeeID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); btnAdd.Focus(); return false; }
                if (cmbSalaryPeriod.SelectedValue == null) { errProvider.SetError(cmbSalaryPeriod, MessageKeys.MsgSelectSalaryPeriod); return false; }
                if (cmbPM.SelectedValue == null) { errProvider.SetError(cmbPM, MessageKeys.MsgSelectPayrollManager); cmbPM.Focus(); return false; }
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
        private bool SalaryProcessingView_atPrint(object source)
        {
            if (entSalaryProcessingHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Salary Processing", entSalaryProcessingHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool SalaryProcessingView_atDelete(object source, DeleteClickEventArgs e)
        {
            if (GlobalFunctions.blnVoucherCancelling)
            {
                entSalaryProcessingHDR.Cancelled = true;
                aniHelper.DeleteVoucher(entSalaryProcessingHDR.FK_VoucherHdrID, ref db);
                db.ObjectStateManager.ChangeObjectState(entSalaryProcessingHDR, System.Data.EntityState.Modified);
            }
            else
            {
                foreach (SalaryAdvanceLoanRecovery recDTL in entSalaryAdvanceLoanRecovery)
                {
                    if (recDTL.FK_SalaryProcessingEmployeeDTLID != null)
                    {
                        db.SalaryAdvanceLoanRecoverys.DeleteObject(recDTL);
                    }
                }

                foreach (SalaryProcessingComponentDTL comDTL in entSalaryProcessingComponentDtls)
                {
                    if (comDTL.FK_SalaryProcessingEmployeeDTLID != null)
                    {
                        db.SalaryProcessingComponentDTLs.DeleteObject(comDTL);
                    }
                }
                
                foreach (SalaryProcessingEmployeeDTL empDTL in entSalaryProcessingEmployeeDtls)
                {
                    if (empDTL.FK_EmployeeID != null)
                    {
                        db.SalaryProcessingEmployeeDTLs.DeleteObject(empDTL);
                    }
                }
                
                aniHelper.DeleteVoucher(entSalaryProcessingHDR.FK_VoucherHdrID, ref db);
                db.SalaryProcessingHDRs.DeleteObject(entSalaryProcessingHDR);
            }
            db.SaveChanges();
            NewClick();
            return true;
        }
        #endregion

        #region Control Events
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 1, dtProcessingDate.Value, 0, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtName.Text = frm.SelectedEmployeeName;
                    txtName.Tag = frm.SelectedEmployeeID;
                    txtName.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtName.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewPeriod_Click(object sender, EventArgs e)
        {
            SalaryPeriodView periodView = new SalaryPeriodView();
            periodView.FromOtherForm = true;

            if (periodView.ShowDialog() == DialogResult.OK)
            {
                if (periodView.NewSalaryPeriod != null)
                {
                    List<SalaryPeriod> salaryPeriods = (List<SalaryPeriod>)cmbSalaryPeriod.DataSource;
                    salaryPeriods.Add(periodView.NewSalaryPeriod);
                    cmbSalaryPeriod.DataSource = null;
                    cmbSalaryPeriod.DataSource = salaryPeriods;
                    cmbSalaryPeriod.DisplayMember = "PeriodName";
                    cmbSalaryPeriod.ValueMember = "id";
                    cmbSalaryPeriod.SelectedValue = periodView.NewSalaryPeriod.id;
                    cmbPM.Focus();
                }

            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSalaryPeriod.SelectedValue == null)
                {
                    errProvider.SetError(cmbSalaryPeriod, MessageKeys.MsgSelectSalaryPeriod);
                    return;
                }
                SqlParameter paramPeriodID = new SqlParameter("FK_PeriodID", cmbSalaryPeriod.SelectedValue.ToInt32());
                SqlParameter paramDepartmentID = new SqlParameter("FK_DepartmentID", cmbDepartment.SelectedValue.ToInt32());
                SqlParameter paramDesignationID = new SqlParameter("FK_DesignationID", cmbDesignation.SelectedValue.ToInt32());
                SqlParameter paramCategoryID = new SqlParameter("FK_CategoryID", cmbCategory.SelectedValue.ToInt32());
                SqlParameter paramEmployeeTypeID = new SqlParameter("FK_EmployeeTypeID", cmbEmployeeType.SelectedValue.ToInt32());
                SqlParameter paramEmployeeID = new SqlParameter("FK_EmployeeID", (txtName.Text =="" ? 0: txtName.Tag.ToInt32()));
                SqlParameter paramProcessingHdrID = new SqlParameter("ProcessingHdrID", entSalaryProcessingHDR.id.ToInt32());
                SqlParameter paramBranchID = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramPeriodID);
                sqlParameters.Add(paramDepartmentID);
                sqlParameters.Add(paramDesignationID);
                sqlParameters.Add(paramCategoryID);
                sqlParameters.Add(paramEmployeeTypeID);
                sqlParameters.Add(paramEmployeeID);
                sqlParameters.Add(paramProcessingHdrID);
                sqlParameters.Add(paramBranchID);
                DataSet dsProcess = new DataSet();
                dsProcess = sqlHelper.ExecuteProcedure("SP_ProcessSalary", sqlParameters);
                if (dsProcess.Tables.Count > 0)
                {
                    if (dsProcess.Tables[0].Rows.Count == 0)
                    {
                        atMessageBox.Show("Salary settings not found in the selected period.");
                    }
                    System.Text.StringBuilder sDuplicateEmpls = new System.Text.StringBuilder();
                    foreach (DataRow dr in dsProcess.Tables[0].Rows)
                    {
                        int empID = dr["EmployeeID"].ToInt32();
                        string empName = dr["EmployeeName"].ToString2();
                        if (IsNewEmployee(empID))
                        {
                            SalaryProcessingEmployeeDTL employeeDTL = new SalaryProcessingEmployeeDTL();
                            employeeDTL.id = -(entSalaryProcessingEmployeeDtls.Count() + 1);
                            employeeDTL.FK_EmployeeID = empID;
                            employeeDTL.EmployeeName = empName;
                            employeeDTL.TotalEarning = dr["TotalEarning"].ToString2().ToDecimal();
                            employeeDTL.TotalDeduction = dr["TotalDeduction"].ToString2().ToDecimal();
                            employeeDTL.NetPay = dr["NetPay"].ToString().ToDecimal();
                            entSalaryProcessingEmployeeDtls.Add(employeeDTL);

                            //SalaryComponentDtl
                            if (dsProcess.Tables.Count > 1)
                            {
                                DataView dvEmployeeComponetDTL = dsProcess.Tables[1].DefaultView;
                                dvEmployeeComponetDTL.RowFilter = "EmployeeID = " + empID;
                                foreach (DataRow drEmpComp in dvEmployeeComponetDTL.ToTable().Rows)
                                {
                                    SalaryProcessingComponentDTL componentDTL = new SalaryProcessingComponentDTL();
                                    componentDTL.FK_SalaryProcessingEmployeeDTLID = employeeDTL.id;
                                    componentDTL.EmployeeID = drEmpComp["EmployeeID"].ToInt32();
                                    componentDTL.ComponentTypeID = drEmpComp["ComponentTypeID"].ToInt32();
                                    componentDTL.FK_SalaryComponentID = drEmpComp["ComponentID"].ToInt32();
                                    componentDTL.ComponentName = drEmpComp["ComponentName"].ToString();
                                    componentDTL.ComponentValue = drEmpComp["Amount"].ToString().ToDecimal();
                                    entSalaryProcessingComponentDtls.Add(componentDTL);
                                    
                                }
                            }

                            //SalaryAdvanceLoanRecovery
                            if (dsProcess.Tables.Count > 2)
                            {
                                DataView dvAdvanceLoanRecovery = dsProcess.Tables[2].DefaultView;
                                dvAdvanceLoanRecovery.RowFilter = "EmployeeID = " + empID;
                                foreach (DataRow drAdvLoanRec in dvAdvanceLoanRecovery.ToTable().Rows)
                                {
                                    SalaryAdvanceLoanRecovery recovery = new SalaryAdvanceLoanRecovery();
                                    recovery.FK_SalaryProcessingEmployeeDTLID = employeeDTL.id;
                                    recovery.FK_SalaryAdvanceOrLoanHDRID = drAdvLoanRec["AdvanceorLoanHDRID"].ToInt32();
                                    recovery.RePaymentAmount = drAdvLoanRec["RepayAmount"].ToString2().ToDecimal();
                                    entSalaryAdvanceLoanRecovery.Add(recovery);
                                }
                            }


                        }
                        else
                        {
                            sDuplicateEmpls.Append(", " + empName);
                        }
                    }
                    if (sDuplicateEmpls.ToString() != "")
                        atMessageBox.Show(MessageKeys.MsgFollowingEmployeesAlreadyAdded_ + "\n\n" + sDuplicateEmpls.ToString().Substring(2));
                }

                FnBindGrid();
                CalcGrandTotal();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void dgvEmployeeDTL_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmployeeDTL.CurrentCell != null)
            {
                int iRow = dgvEmployeeDTL.CurrentCell.RowIndex;
                int iDtlID = dgvEmployeeDTL.Rows[iRow].Cells[col_id.Name].Value.ToInt32();
                string sEmpName = dgvEmployeeDTL.Rows[iRow].Cells[col_Employee.Name].Value.ToString2();
                FnBindComponentDTLGrids(iDtlID, sEmpName);
            }
        }
        private void dgvEmployeeDTL_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
;
            List<SalaryProcessingComponentDTL> deleteComps = new List<SalaryProcessingComponentDTL>();
            foreach (SalaryProcessingComponentDTL comDtl in entSalaryProcessingComponentDtls)
            {
                if (!entSalaryProcessingEmployeeDtls.Any(x => x.id == comDtl.FK_SalaryProcessingEmployeeDTLID))
                    deleteComps.Add(comDtl);
            }
            foreach (SalaryProcessingComponentDTL comDtl in deleteComps)
            {
                entSalaryProcessingComponentDtls.Remove(comDtl);
            }

            List<SalaryAdvanceLoanRecovery> deleteAdvanceLoan = new List<SalaryAdvanceLoanRecovery>();
            foreach (SalaryAdvanceLoanRecovery advDtl in entSalaryAdvanceLoanRecovery)
            {
                if (!entSalaryProcessingEmployeeDtls.Any(x => x.id == advDtl.FK_SalaryProcessingEmployeeDTLID))
                    deleteAdvanceLoan.Add(advDtl);
            }
            foreach (SalaryAdvanceLoanRecovery advDtl in deleteAdvanceLoan)
            {
                entSalaryAdvanceLoanRecovery.Remove(advDtl);
            }

            CalcGrandTotal();
        }
        private void dgvEmployeeDTL_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }
        #endregion
    }
}
