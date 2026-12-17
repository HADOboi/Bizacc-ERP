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
using System.Globalization;

namespace atACC.Payroll
{
    public partial class AdvanceView : SearchFormBase2
    {
        #region Private Varibales
        private AdvanceorLoanHDR m_AdvanceView;
        private List<AdvanceorLoanHDR> m_AdvanceViews;
        private atACCContextEntities db;
        private CommonLibClasses objLib;
        private ToolTip tooltip;
        ANIHelper aniHelper;
        List<AdvanceorLoanPayment> entadvancePayments;
        AdvanceorLoanPayment entAdvancePayment;
        VoucherHDR entAdvancePaymentVoucherHDR;
        string m_NumberFormat;
        #endregion Private Varibales

        #region Constructors
        public AdvanceView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_AdvanceView);
        }
        #endregion Constructors

        #region Populate Events
        public void PopulateAdvance()
        {
            try
            {
                m_AdvanceViews = db.AdvanceorLoanHDRs.Where(x => x.FK_RepaymentType == (int)ENMVRePaymentType.Advance && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList(); ;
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
        private void DisableControls()
        {
            txtPaymentAmount.Enabled = false;
            txtRepaid.Enabled = false;
            txtBalance.Enabled = false;
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(txtAmount, MessageKeys.MsgEnterLoanAmount);
                tooltip.SetToolTip(txtNoOfInstallment, MessageKeys.MsgEnterNumberOfInstallmentRecovery);
                tooltip.SetToolTip(txtInstallmentAmount, MessageKeys.MsgEnterInstallmentAmount);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtAmount.Format = m_NumberFormat;
                txtRepaid.Format = m_NumberFormat;
                txtBalance.Format = m_NumberFormat;
                txtInstallmentAmount.Format = m_NumberFormat;
                txtPaymentAmount.Format = m_NumberFormat;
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
            objLib = new CommonLibClasses();
            m_AdvanceView = new AdvanceorLoanHDR();
            m_AdvanceViews = new List<AdvanceorLoanHDR>();
            gvSlab.AutoGenerateColumns = false;
            gvSlab.DataSource = null;
            txtName.Focus();
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Advance,0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void PostVoucher()
        {
            bool blnNewRecord;
            if (!NewRecord && m_AdvanceView.FK_VoucherHdrID != null && m_AdvanceView.FK_VoucherHdrID != 0)
            {
                entAdvancePaymentVoucherHDR = db.VoucherHDRs.Where(x => x.id == m_AdvanceView.FK_VoucherHdrID).SingleOrDefault();
                blnNewRecord = false;
            }
            else
            {
                entAdvancePaymentVoucherHDR = new VoucherHDR();
                blnNewRecord = true;
            }
            List<VoucherDTL> entVoucherDtlAdvance = new List<VoucherDTL>();

            int entEmployeeID = txtName.Tag.ToInt32();
            Employee entEmployee = db.Employees.Where(x => x.id == entEmployeeID).SingleOrDefault();
            int entEmployeeAccID = entEmployee.FK_Account.toInt32();
            int entPaymentAccountID = cmbPaymentAccount.SelectedValue.ToInt32();
            int iCurrencyID = GlobalFunctions.CompanyCurrencyID;
            decimal dcExRate = 1;
            decimal PaymentAmount = txtPaymentAmount.Value;

            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entAdvancePaymentVoucherHDR, iContextID, "", dtVoucherDate.Value
               , iCurrencyID, txtPaymentAmount.Value, txtVoucherNo.Text, "ADV-PAY");
            
            //Debit Amount to Employee Account
            aniHelper.AddVoucherDtl(entVoucherDtlAdvance, -1, entEmployeeAccID, cmbPaymentAccount.Text, dcExRate, (PaymentAmount * dcExRate), PaymentAmount, "", "");
            //Credit Amount to Cash/Bank Account
            aniHelper.AddVoucherDtl(entVoucherDtlAdvance, -1, entPaymentAccountID, txtName.Text, dcExRate, (PaymentAmount * dcExRate) * (-1), PaymentAmount * (-1), "", "");
            
            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            aniHelper.PostVoucher(blnNewRecord, entAdvancePaymentVoucherHDR, entVoucherDtlAdvance, ref db, false, entAnalysisDTLs);
        }
        #endregion Populate Events

        #region Form Events
        private void txtVoucherNo_Validated(object sender, EventArgs e)
        {
            try
            {
                AdvanceorLoanHDR advance = db.AdvanceorLoanHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text.Trim() && x.FK_RepaymentType == (int)ENMVRePaymentType.Advance).SingleOrDefault();
                if (advance != null && txtVoucherNo.IsTextChanged())
                {
                    ReLoadData(advance.id);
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
        private void txtNoOfInstallment_KeyDown(object sender, KeyEventArgs e)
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
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("Date", typeof(string));
                dt.Columns.Add("Amount", typeof(decimal));
                for (int i = 0; i < txtNoOfInstallment.Value; i++)
                {
                    DataRow DR = dt.NewRow();
                    DR["Date"] = Convert.ToString(dtRepaymentFrom.Value.AddMonths(i).ToShortDateString());
                    DR["Amount"] = txtInstallmentAmount.Value;
                    dt.Rows.Add(DR);
                }

                gvSlab.DataSource = dt;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void FnCalculateInstallmentAmount()
        {
            try
            {
                double p_LoanAmt = 0, r_IntRate = 0, n_Tenure = 0, EMI = 0;
                double.TryParse(txtAmount.Text, out p_LoanAmt);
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
        public void FnCalculateBalance()
        {
            try
            {
                double l_InsAmount = 0, l_NoOfRecovery = 0, l_TotalAmnt = 0, l_Amount = 0, l_Repaid = 0, l_Balance = 0, l_IntrestAmnt = 0;
                double.TryParse(txtInstallmentAmount.Text, out l_InsAmount);
                double.TryParse(txtNoOfInstallment.Text, out l_NoOfRecovery);
                double.TryParse(txtAmount.Text, out l_Amount);
                double.TryParse(txtRepaid.Text, out l_Repaid);
                if (l_InsAmount > 0)
                {
                    l_TotalAmnt = l_InsAmount * l_NoOfRecovery;
                    l_IntrestAmnt = l_TotalAmnt - l_Amount;
                    l_Balance = l_TotalAmnt - l_Repaid;
                }
                txtRepaid.Value = l_Repaid.ToDecimal();
                txtBalance.Value = l_Balance.ToDecimal();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dtRepaymentFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                FnCalculateInstallmentAmount();
                FnCalculateBalance();
                if (txtNoOfInstallment.Value > 0)
                {
                    FnFillGrid();
                }
            }
            catch 
            {

            }
        }
        private void txtNoOfInstallment_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtPaymentAmount.Value = txtAmount.Value;
                FnCalculateInstallmentAmount();
                FnCalculateBalance();
                if (Convert.ToInt32(txtNoOfInstallment.Text) > 0)
                    FnFillGrid();
            }
            catch { }
        }
        private void dtVoucherDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                    txtName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
        private void cmbPaymentMode_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulatePaymentAccounts();
        }
        #endregion Form Events

        #region Framework events
        private void AdvanceView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_AdvanceView = new AdvanceorLoanHDR();
                entadvancePayments = new List<AdvanceorLoanPayment>();
                entAdvancePayment = new AdvanceorLoanPayment();
                aniHelper = new ANIHelper();
                LoadSettings();
                GetSeqNo("");
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void AdvanceView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateAdvance();
                PopualatePaymentMode();
                DisableControls();
                dtRepaymentFrom.Value = DateTime.Now;
                GetSeqNo("");
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    pnlflow.Location = new Point(120, 0);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }
        private void AdvanceView_atNewClick(object source)
        {
            try
            {
                m_AdvanceView = new AdvanceorLoanHDR();
                entadvancePayments = new List<AdvanceorLoanPayment>();
                entAdvancePayment = new AdvanceorLoanPayment();
                db = atContext.CreateContext();
                txtName.Focus();
                FnClearAll();
                ShowToolTip();
                PopulateAdvance();
                PopualatePaymentMode();
                LoadSettings();
                DisableControls();
                GetSeqNo(txtVoucherNo.Text);
                dtRepaymentFrom.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
            }
        }
        private bool AdvanceView_atValidate(object source)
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
                if (txtNoOfInstallment.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtNoOfInstallment, MessageKeys.MsgEnterNumberOfInstallmentRecovery);
                    txtNoOfInstallment.Focus();
                    return false;
                }
                //if (dtRepaymentFrom.Value.Date < dtVoucherDate.Value.Date)
                //{
                //    errProvider.SetError(dtRepaymentFrom, MessageKeys.MsgRepaymentStartDateCannotBeLessThanVoucherDate);
                //    dtRepaymentFrom.Focus();
                //    return false;
                //}
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool AdvanceView_atSaveClick(object source, SaveClickEventArgs e)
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
                    m_AdvanceView = new AdvanceorLoanHDR();
                }
                m_AdvanceView.ContextID = iContextID;
                m_AdvanceView.LocationID = GlobalFunctions.LoginLocationID;
                m_AdvanceView.LoginUserID = GlobalFunctions.LoginUserID;
                m_AdvanceView.VoucherNo = txtVoucherNo.Text;
                m_AdvanceView.VoucherDate = Convert.ToDateTime(dtVoucherDate.Value);
                m_AdvanceView.FK_RepaymentType = (int)ENMVRePaymentType.Advance;
                m_AdvanceView.FK_EmployeeID = txtName.Tag.ToInt32();
                m_AdvanceView.Amount = txtAmount.Value;
                m_AdvanceView.NoofInstallmentForRecovery = txtNoOfInstallment.Value.ToInt32();
                m_AdvanceView.InstallmentAmount = txtInstallmentAmount.Value;
                m_AdvanceView.RePaid = txtRepaid.Value;
                m_AdvanceView.Balance = txtBalance.Value;
                m_AdvanceView.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                m_AdvanceView.Sanctioned = true;
                m_AdvanceView.Cancelled = false;
                m_AdvanceView.RepayStartDate = dtRepaymentFrom.Value;
                m_AdvanceView.FK_VoucherHdrID = entAdvancePaymentVoucherHDR.id;
                if (NewRecord)
                {
                    db.AdvanceorLoanHDRs.AddObject(m_AdvanceView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_AdvanceView, EntityState.Modified);
                }
                #endregion

                #region Adding or Updating Payments
                if (NewRecord)
                {
                    entAdvancePayment = new AdvanceorLoanPayment();
                }
                entAdvancePayment.ContextID = iContextID;
                entAdvancePayment.LocationID = GlobalFunctions.LoginLocationID;
                entAdvancePayment.LoginUserID = GlobalFunctions.LoginUserID;
                entAdvancePayment.FK_AdvanceorLoanPaymentHDRID = m_AdvanceView.id;
                entAdvancePayment.FK_PaymentMode = cmbPaymentMode.SelectedValue.ToInt32();
                entAdvancePayment.FK_BankorCashAccountID = cmbPaymentAccount.SelectedValue.ToInt32();
                entAdvancePayment.PaymentAmount = txtPaymentAmount.Value;
                if (NewRecord)
                {
                    db.AdvanceorLoanPayments.AddObject(entAdvancePayment);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entAdvancePayment, System.Data.EntityState.Modified);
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
        private bool AdvanceView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateAdvance();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void AdvanceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
                e.SearchEntityList = m_AdvanceViews.Where(x => x.FK_RepaymentType == (int)ENMVRePaymentType.Advance).Select(x => new { x.id,VoucherNo = x.VoucherNo, VoucherDate = x.VoucherDate.Value.ToString(sysFormat), EmployeeName = x.TB_ADM_Employee.Name ,GrandTotal = x.Amount.ToString(m_NumberFormat) }).OrderByDescending(x => x.id);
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
                m_AdvanceView = db.AdvanceorLoanHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_AdvanceView != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == m_AdvanceView.FK_EmployeeID).FirstOrDefault();
                   
                    txtVoucherNo.Text = m_AdvanceView.VoucherNo.ToString();
                    dtVoucherDate.Value = m_AdvanceView.VoucherDate.ToDateTime();
                    txtName.Tag = employee.id;
                    txtName.Text = employee.Name;
                    txtAmount.Value = m_AdvanceView.Amount.Value;
                    txtNoOfInstallment.Value = m_AdvanceView.NoofInstallmentForRecovery.Value.ToInt32();
                    txtInstallmentAmount.Value = m_AdvanceView.InstallmentAmount.Value;
                    //txtRepaid.Value = m_AdvanceView.RePaid.Value;
                    txtRepaid.Value = db.SalaryAdvanceLoanRecoverys
                                        .Where(x => x.FK_SalaryAdvanceOrLoanHDRID == id)
                                        .Sum(x => x.RePaymentAmount).ToDecimal();

                    //txtBalance.Value = m_AdvanceView.Balance.Value;
                    FnCalculateBalance();
                    dtRepaymentFrom.Value = m_AdvanceView.RepayStartDate.Value;
                    if (m_AdvanceView.Cancelled.toBool())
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

                entAdvancePayment = db.AdvanceorLoanPayments.Where(x => x.FK_AdvanceorLoanPaymentHDRID == m_AdvanceView.id).FirstOrDefault();
                if (entAdvancePayment != null)
                {
                    cmbPaymentMode.SelectedValue = entAdvancePayment.FK_PaymentMode.toInt32();
                    cmbPaymentAccount.SelectedValue = entAdvancePayment.FK_BankorCashAccountID.toInt32();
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
        private bool AdvanceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vAdvance = new { id = 0, VoucherNo = string.Empty, VoucherDate = string.Empty, EmployeeName = string.Empty, GrandTotal = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vAdvance).id);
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
        private void AdvanceView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool AdvanceView_atPrint(object source)
        {
            if (m_AdvanceView.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Advance", m_AdvanceView.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool AdvanceView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    m_AdvanceView.Cancelled = true;
                    aniHelper.DeleteVoucher(m_AdvanceView.FK_VoucherHdrID, ref db);
                    db.ObjectStateManager.ChangeObjectState(m_AdvanceView, System.Data.EntityState.Modified);
                }
                else 
                {
                    aniHelper.DeleteVoucher(m_AdvanceView.FK_VoucherHdrID, ref db);
                    db.AdvanceorLoanPayments.DeleteObject(entAdvancePayment);
                    db.AdvanceorLoanHDRs.DeleteObject(m_AdvanceView);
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
        private void AdvanceView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateAdvance();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion 
    }
}