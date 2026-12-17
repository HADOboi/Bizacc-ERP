using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using atACC.Payroll.SubForms;
using System.Drawing;

namespace atACC.Payroll
{
    public partial class LoanView : SearchFormBase2
    {
        #region Private Varibales
        private AdvanceorLoanHDR m_LoanView;
        private List<AdvanceorLoanHDR> m_LoanViews;
        private atACCContextEntities db;
        private CommonLibClasses objLib;
        private ToolTip tooltip;
        ANIHelper aniHelper;
        List<AdvanceorLoanPayment> entloanPayments;
        AdvanceorLoanPayment entloanPayment;
        VoucherHDR entloanPaymentVoucherHDR;
        string m_NumberFormat;
        #endregion Private Varibales

        #region Constructors
        public LoanView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_LoanView);
        }
        #endregion Constructors

        #region Populate Events
        public void PopulateLoan()
        {
            try
            {
                m_LoanViews = db.AdvanceorLoanHDRs.Where(x => x.FK_RepaymentType == (int)ENMVRePaymentType.Loan && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopualatePaymentMode()
        {
            try
            {
                List<MasterValue> entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.PaymentMode).ToList();
                cmbPaymentMode.DataSource = entPaymentModes;
                cmbPaymentMode.DisplayMember = "Description";
                cmbPaymentMode.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulatePaymentAccounts()
        {
            try
            {
                if (cmbPaymentMode.SelectedValue.ToInt32() == (int)ENMVPaymentMode.Cash)
                {
                    List<AccountLedger> entPaymentAccounts = aniHelper.GetAccountLedgers((int)ENAccountGroups.CashinHand).ToList();
                    cmbPaymentAccount.DataSource = entPaymentAccounts.ToList();
                    cmbPaymentAccount.DisplayMember = "LedgerName";
                    cmbPaymentAccount.ValueMember = "id";
                }
                if (cmbPaymentMode.SelectedValue.ToInt32() == (int)ENMVPaymentMode.Bank)
                {
                    List<AccountLedger> entPaymentAccounts = aniHelper.GetAccountLedgers((int)ENAccountGroups.Banks).ToList();
                    cmbPaymentAccount.DataSource = entPaymentAccounts.ToList();
                    cmbPaymentAccount.DisplayMember = "LedgerName";
                    cmbPaymentAccount.ValueMember = "id";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName , MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(txtAmount, MessageKeys.MsgEnterLoanAmount);
                tooltip.SetToolTip(txtInterestRate, MessageKeys.MsgEnterInterestRate);
                tooltip.SetToolTip(txtNoOfInstallment, MessageKeys.MsgEnterNumberOfInstallmentRecovery);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DisableControls()
        {
            txtPaymentAmount.Enabled = false;
            txtRepaid.Enabled = false;
            txtBalance.Enabled = false;
        }
        private void LoadSettings()
        {
            try
            {
                string m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtAmount.Format = m_NumberFormat;
                txtInterestRate.Format = m_NumberFormat;
                txtInterestAmount.Format = m_NumberFormat;
                txtTotalAmount.Format = m_NumberFormat;
                txtRepaid.Format = m_NumberFormat;
                txtBalance.Format = m_NumberFormat;
                txtInstallmentAmount.Format = m_NumberFormat;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
                lblCancelledStatus.Visible = false;
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                SaveButton.Visible = EditButton.Visible = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            try
            {

                objLib = new CommonLibClasses();
                m_LoanView = new AdvanceorLoanHDR();
                m_LoanViews = new List<AdvanceorLoanHDR>();
                gvSlab.AutoGenerateColumns = false;
                gvSlab.DataSource = null;
                txtName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Loan, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void PostVoucher()
        {
            bool blnNewRecord;
            if (!NewRecord && m_LoanView.FK_VoucherHdrID != null && m_LoanView.FK_VoucherHdrID != 0)
            {
                entloanPaymentVoucherHDR = db.VoucherHDRs.Where(x => x.id == m_LoanView.FK_VoucherHdrID).SingleOrDefault();
                blnNewRecord = false;
            }
            else
            {
                entloanPaymentVoucherHDR = new VoucherHDR();
                blnNewRecord = true;
            }
            List<VoucherDTL> entVoucherDtlloan = new List<VoucherDTL>();

            int entEmployeeID = txtName.Tag.ToInt32();
            Employee entemployee = db.Employees.Where(x => x.id == entEmployeeID).SingleOrDefault();
            int entEmployeeAccID = entemployee.FK_Account.toInt32();
            int entPaymentAccountID = cmbPaymentAccount.SelectedValue.ToInt32();
            int iCurrencyID = GlobalFunctions.CompanyCurrencyID;
            decimal dcExRate = 1;
            decimal PaymentAmount = txtPaymentAmount.Value;

            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entloanPaymentVoucherHDR, iContextID, "", dtVoucherDate.Value
               , iCurrencyID, txtPaymentAmount.Value, txtVoucherNo.Text, "LON-PAY");

            //Debit Amount to Employee Account
            aniHelper.AddVoucherDtl(entVoucherDtlloan, -1, entEmployeeAccID, cmbPaymentAccount.Text, dcExRate, (PaymentAmount * dcExRate), PaymentAmount, "", "");
            //Credit Amount to Cash/Bank Account
            aniHelper.AddVoucherDtl(entVoucherDtlloan, -1, entPaymentAccountID, txtName.Text, dcExRate, (PaymentAmount * dcExRate) * (-1), PaymentAmount * (-1), "", "");

            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            aniHelper.PostVoucher(blnNewRecord, entloanPaymentVoucherHDR, entVoucherDtlloan, ref db, false, entAnalysisDTLs);
        }
        #endregion

        #region Form Events
        private void txtVoucherNo_Validated(object sender, EventArgs e)
        {
            try
            {
                AdvanceorLoanHDR loan = db.AdvanceorLoanHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text.Trim() && x.FK_RepaymentType == (int)ENMVRePaymentType.Loan).SingleOrDefault();
                if (loan != null && txtVoucherNo.IsTextChanged())
                {
                    ReLoadData(loan.id);
                    onPopulate();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 1, dtVoucherDate.Value, 0,0);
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
        private void txtBalance_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        public void FnFillGrid()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Amount", typeof(decimal));
            for (int i = 0; i < Convert.ToInt32(txtNoOfInstallment.Value); i++)
            {
                DataRow DR = dt.NewRow();
                DR["Date"] = Convert.ToString(dtRepaymentFrom.Value.AddMonths(i).ToShortDateString());
                DR["Amount"] = Convert.ToDecimal(txtInstallmentAmount.Value);
                dt.Rows.Add(DR);
            }
            gvSlab.DataSource = dt;
        }
        public void FnCalculateInstallmentAmount()
        {
            try
            {
                double p_LoanAmt = 0, r_IntRate = 0, n_Tenure = 0, EMI = 0;
                double.TryParse(txtAmount.Text, out p_LoanAmt);
                double.TryParse(txtInterestRate.Text, out r_IntRate);
                double.TryParse(txtNoOfInstallment.Text, out n_Tenure);
                if (r_IntRate <= 0 && p_LoanAmt > 0 && n_Tenure > 0)
                {
                    EMI = p_LoanAmt / n_Tenure;
                }
                else if (r_IntRate > 0 && p_LoanAmt > 0 && n_Tenure > 0)
                {
                    r_IntRate /= (12 * 100);
                    EMI = p_LoanAmt * r_IntRate * (double)Math.Pow(1 + r_IntRate, n_Tenure) / (Math.Pow((1 + r_IntRate), n_Tenure) - 1);
                }
                txtInstallmentAmount.Value = EMI.ToDecimal();
            }
            catch { }
        }
        public void FnCalculate()
        {
            decimal l_InsAmount = 0, l_NoOfRecovery = 0, l_TotalAmnt = 0, l_Amount = 0, l_Repaid = 0, l_Balance = 0, l_IntrestAmnt = 0;
            decimal.TryParse(txtInstallmentAmount.Text, out l_InsAmount);
            decimal.TryParse(txtNoOfInstallment.Text, out l_NoOfRecovery);
            decimal.TryParse(txtAmount.Text, out l_Amount);

            if (l_InsAmount > 0)
            {
                l_TotalAmnt = l_InsAmount * l_NoOfRecovery;
                l_IntrestAmnt = l_TotalAmnt - l_Amount;
                l_Repaid = 0;
                l_Balance = l_TotalAmnt - l_Repaid;
            }

            txtTotalAmount.Value = l_TotalAmnt;
            txtInterestAmount.Value = l_IntrestAmnt;
            txtRepaid.Value = l_Repaid;
            txtBalance.Value = l_Balance;
        }
        private void txtNoOfInstallment_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtPaymentAmount.Value = txtAmount.Value;
                FnCalculateInstallmentAmount();
                FnCalculate();
                if (txtNoOfInstallment.Text.ToInt32() > 0)
                    FnFillGrid();
            }
            catch { }
        }
        private void dtVoucherDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtName.Focus();
        }
        private void cmbPaymentMode_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulatePaymentAccounts();
        }
        #endregion Form Events

        #region Framework events
        private void LoanView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_LoanView = new AdvanceorLoanHDR();
                entloanPayments = new List<AdvanceorLoanPayment>();
                entloanPayment = new AdvanceorLoanPayment();
                aniHelper = new ANIHelper();
                LoadSettings();
                GetSeqNo(txtVoucherNo.Text);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void LoanView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateLoan();
                PopualatePaymentMode();
                DisableControls();
                dtRepaymentFrom.Value = DateTime.Now;
                GetSeqNo(txtVoucherNo.Text);
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    pnlflow.Location = new Point(120, 0);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void LoanView_atNewClick(object source)
        {
            try
            {
                m_LoanView = new AdvanceorLoanHDR();
                entloanPayments = new List<AdvanceorLoanPayment>();
                entloanPayment = new AdvanceorLoanPayment();
                db = atContext.CreateContext();
                txtName.Focus();
                FnClearAll();
                ShowToolTip();
                PopulateLoan();
                PopualatePaymentMode();
                LoadSettings();
                DisableControls();
                dtRepaymentFrom.Value = DateTime.Now;
                GetSeqNo(txtVoucherNo.Text);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool LoanView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberCannotBeBlank);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgEnterEmployeeName);
                    txtName.Focus();
                    return false;
                }
                if (txtAmount.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtAmount, MessageKeys.MsgAmountMustBeEntered);
                    txtAmount.Focus();
                    return false;
                }
                if (txtInterestRate.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtInterestRate, MessageKeys.MsgInterestRateMustBeEntered);
                    txtInterestRate.Focus();
                    return false;
                }
                if (txtNoOfInstallment.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtNoOfInstallment, MessageKeys.MsgNumberOfInstallmentForRecoveryMustBeEntered);
                    txtNoOfInstallment.Focus();
                    return false;
                }
                if (dtRepaymentFrom.Value < dtVoucherDate.Value)
                {
                    errProvider.SetError(dtRepaymentFrom, MessageKeys.MsgRepaymentStartDateCannotBeLessThanVoucherDate);
                    dtRepaymentFrom.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool LoanView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }

                PostVoucher();

                #region SaveAdvanceHdr
                if (NewRecord)
                {
                    m_LoanView = new AdvanceorLoanHDR();
                }
                m_LoanView.ContextID = iContextID;
                m_LoanView.LocationID = GlobalFunctions.LoginLocationID;
                m_LoanView.LoginUserID = GlobalFunctions.LoginUserID;
                m_LoanView.VoucherNo = txtVoucherNo.Text;
                m_LoanView.VoucherDate = Convert.ToDateTime(dtVoucherDate.Value);
                m_LoanView.FK_RepaymentType = (int)ENMVRePaymentType.Loan;
                m_LoanView.FK_EmployeeID = txtName.Tag.ToInt32();
                m_LoanView.Amount = txtAmount.Value;
                m_LoanView.InterestRate = txtInterestRate.Value;
                m_LoanView.NoofInstallmentForRecovery = txtNoOfInstallment.Value.ToInt32();
                m_LoanView.InstallmentAmount = txtInstallmentAmount.Value;
                m_LoanView.InterestAmount = txtInterestAmount.Value;
                m_LoanView.TotalAmount = txtTotalAmount.Value;
                m_LoanView.RePaid = txtRepaid.Value;
                m_LoanView.Balance = txtBalance.Value;
                m_LoanView.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                m_LoanView.Sanctioned = true;
                m_LoanView.Cancelled = false;
                m_LoanView.RepayStartDate = dtRepaymentFrom.Value;
                m_LoanView.FK_VoucherHdrID = entloanPaymentVoucherHDR.id;
                if (NewRecord)
                {
                    db.AdvanceorLoanHDRs.AddObject(m_LoanView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_LoanView, EntityState.Modified);
                }
                #endregion

                #region Adding or Updating Payments
                if (NewRecord)
                {
                    entloanPayment = new AdvanceorLoanPayment();
                }
                entloanPayment.ContextID = iContextID;
                entloanPayment.LocationID = GlobalFunctions.LoginLocationID;
                entloanPayment.LoginUserID = GlobalFunctions.LoginUserID;
                entloanPayment.FK_AdvanceorLoanPaymentHDRID = m_LoanView.id;
                entloanPayment.FK_PaymentMode = cmbPaymentMode.SelectedValue.ToInt32();
                entloanPayment.FK_BankorCashAccountID = cmbPaymentAccount.SelectedValue.ToInt32();
                entloanPayment.PaymentAmount = txtPaymentAmount.Value;
                if (NewRecord)
                {
                    db.AdvanceorLoanPayments.AddObject(entloanPayment);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entloanPayment, System.Data.EntityState.Modified);
                }
                #endregion

                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
        }
        private bool LoanView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateLoan();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void LoanView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_LoanViews.Where(x => x.FK_RepaymentType == (int)ENMVRePaymentType.Loan).Select(x => new { x.id, VoucherNo = x.VoucherNo, EmployeeName = x.TB_ADM_Employee.Name, GrandTotal = x.Amount.ToString(m_NumberFormat) }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                m_LoanView = db.AdvanceorLoanHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_LoanView != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == m_LoanView.FK_EmployeeID).FirstOrDefault();

                    txtVoucherNo.Text = m_LoanView.VoucherNo.ToString();
                    dtVoucherDate.Value = m_LoanView.VoucherDate.ToDateTime();
                    txtName.Tag = employee.id;
                    txtName.Text = employee.Name;
                    txtAmount.Value = m_LoanView.Amount.Value;
                    txtInterestRate.Value = m_LoanView.InterestRate.Value;
                    txtNoOfInstallment.Value = m_LoanView.NoofInstallmentForRecovery.Value.ToInt32();
                    txtInstallmentAmount.Value = m_LoanView.InstallmentAmount.Value;
                    txtInterestAmount.Value = m_LoanView.InterestAmount.Value;
                    txtTotalAmount.Value = m_LoanView.TotalAmount.Value;
                    txtRepaid.Value = m_LoanView.RePaid.Value;
                    txtBalance.Value = m_LoanView.Balance.Value;

                    if (m_LoanView.Cancelled.toBool())
                    {
                        lblCancelledStatus.Text = MessageKeys.MsgCancelledVoucher;
                        lblCancelledStatus.Visible = true;
                        EditButton.Visible = SaveButton.Visible = false;
                    }
                    else
                    {
                        lblCancelledStatus.Text = "";
                        lblCancelledStatus.Visible = false;
                        EditButton.Visible = SaveButton.Visible = true;
                    }
                }

                entloanPayment = db.AdvanceorLoanPayments.Where(x => x.FK_AdvanceorLoanPaymentHDRID == m_LoanView.id).FirstOrDefault();
                if (entloanPayment != null)
                {
                    cmbPaymentMode.SelectedValue = entloanPayment.FK_PaymentMode.toInt32();
                    cmbPaymentAccount.SelectedValue = entloanPayment.FK_BankorCashAccountID.toInt32();
                }
                if (txtNoOfInstallment.Value > 0)
                {
                    FnFillGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool LoanView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vLoan = new { id = 0, VoucherNo = string.Empty, EmployeeName = string.Empty, GrandTotal = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vLoan).id);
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
        private void LoanView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                DisableControls();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool LoanView_atPrint(object source)
        {
            try
            {
                if (m_LoanView.id == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                printInvoice.PrintOut("Payroll Loan", m_LoanView.id, 0, GlobalFunctions.blnPrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool LoanView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    m_LoanView.Cancelled = true;
                    aniHelper.DeleteVoucher(m_LoanView.FK_VoucherHdrID, ref db);
                    db.ObjectStateManager.ChangeObjectState(m_LoanView, System.Data.EntityState.Modified);
                }
                else
                {
                    aniHelper.DeleteVoucher(m_LoanView.FK_VoucherHdrID, ref db);
                    db.AdvanceorLoanPayments.DeleteObject(entloanPayment);
                    db.AdvanceorLoanHDRs.DeleteObject(m_LoanView);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void LoanView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateLoan();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion Framework events
    }
}