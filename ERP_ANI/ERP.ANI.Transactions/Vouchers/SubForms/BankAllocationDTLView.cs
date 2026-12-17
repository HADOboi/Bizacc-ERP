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
    public partial class BankAllocationDTLView : FormBase
    {
        #region Private Variable
        string NumberFormat;
        
        List<BankVoucherAllocationDTL> entBankVoucherAllocationDTLs;
        BankVoucherDTL BankVoucherDTL;
        bool isGroupWise;
        bool blnIsPay;
        #endregion

        #region Constructor
        public BankAllocationDTLView(bool _blnIsPay, ref List<BankVoucherAllocationDTL> _entBankVoucherAllocationDTLs, BankVoucherDTL _BankVoucherDTL, string _NumberFormat, bool _isGroupWise)
        {
            InitializeComponent();
            BankVoucherDTL = _BankVoucherDTL;
            entBankVoucherAllocationDTLs = _entBankVoucherAllocationDTLs;
            NumberFormat = _NumberFormat;
            isGroupWise = _isGroupWise;
            blnIsPay = _blnIsPay;
            InitGridColumns();
            BindGrid();
            txtAllocateAmount.Value = lbltotalPayment.Value;
            dgDetails.ClearSelection();
            if (col_Discount.Visible)
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Discount.Name];
            }
            else
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Payment.Name];
            }
            dgDetails.Focus();
            
        }
        #endregion

        #region Private Methods
        private void InitGridColumns()
        {
            col_Amount.DefaultCellStyle.Format = NumberFormat;
            col_Balance.DefaultCellStyle.Format = NumberFormat;
            col_CreditorDebitNote.DefaultCellStyle.Format = NumberFormat;
            col_Discount.DefaultCellStyle.Format = NumberFormat;
            col_Paid.DefaultCellStyle.Format = NumberFormat;
            col_Payment.DefaultCellStyle.Format = NumberFormat;
            col_PreDiscount.DefaultCellStyle.Format = NumberFormat;
			col_ReturnAmount.DefaultCellStyle.Format = NumberFormat;
            col_Discount.Visible = GlobalFunctions.blnDiscountinReceiptAndPayment;
            txtAllocateAmount.Format = NumberFormat;
            colPartyVNo.Visible = GlobalFunctions.blnPartyVNoInCashPaymentAndBankPayment;
            colAccount.Visible = isGroupWise;
            colPartyVNo.Visible = GlobalFunctions.blnPartyVNoInCashPaymentAndBankPayment && blnIsPay;
        }
        
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            bindAllocation.DataSource = null;
            dgDetails.DataSource = null;
            bindAllocation.DataSource = entBankVoucherAllocationDTLs.Where(x=>isGroupWise || x.FK_BankVoucherDTLID==BankVoucherDTL.id);
            dgDetails.DataSource = bindAllocation;
            CalcTotals();


        }
        private bool ValidateUI()
        {
            try
            {
                foreach (DataGridViewRow grow in dgDetails.Rows)
                {
                    BankVoucherAllocationDTL bankVoucherAllocationDTL = (BankVoucherAllocationDTL)grow.DataBoundItem;
                    if (bankVoucherAllocationDTL != null)
                    {
                        int iNeg = bankVoucherAllocationDTL.Amount > 0 ? 1 : -1;
                        if (col_Discount.Visible && bankVoucherAllocationDTL.Discount * iNeg > bankVoucherAllocationDTL.Balance * iNeg)
                        {
                            grow.ErrorText = MessageKeys.MsgDiscountMustBeLessThanBalanceAmount;
                            dgDetails.CurrentCell = grow.Cells[col_Discount.Name];
                            return false;
                        }
                        if (bankVoucherAllocationDTL.Payment * iNeg > (bankVoucherAllocationDTL.Balance * iNeg - bankVoucherAllocationDTL.Discount * iNeg))
                        {
                            grow.ErrorText = MessageKeys.MsgInvalidPaymentAmount;
                            dgDetails.CurrentCell = grow.Cells[col_Payment.Name];
                            return false;
                        }

                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CalcTotals()
        {
            try
            {
                if (entBankVoucherAllocationDTLs == null) { return; }
                if (entBankVoucherAllocationDTLs.Where(x => isGroupWise || x.FK_BankVoucherDTLID == BankVoucherDTL.id ).Any())
                {
                    lbltotalPayment.Value = entBankVoucherAllocationDTLs.Where(x => isGroupWise || x.FK_BankVoucherDTLID == BankVoucherDTL.id).Sum(x => x.Payment).ToDecimal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region Form Events
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Payment.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                }
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void BankVoucherAllocationDTLView_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (!ValidateUI())
                {
                    e.Cancel = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
        private void BankVoucherAllocationDTLView_Load(object sender, EventArgs e)
        {
            dgDetails.ClearSelection();
            if (col_Discount.Visible)
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Discount.Name];
            }
            else
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Payment.Name];
            }
            if (!isGroupWise && entBankVoucherAllocationDTLs.Any(x => x.FK_BankVoucherDTLID == BankVoucherDTL.id))
                lblHeading.Text += ":   " + entBankVoucherAllocationDTLs.Where(x => x.FK_BankVoucherDTLID == BankVoucherDTL.id).Select(x => x.AccountName).FirstOrDefault();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnAllocate_Click(object sender, EventArgs e)
        {
            if (txtAllocateAmount.Value <= 0)
            {
                errPrvdr.SetError(txtAllocateAmount, "Allocate amount must be graiter than zero !");
                return;
            }
            if (dgDetails.Rows.Count <= 0)
            {
                MessageBox.Show("No Records!");
                return;
            }
            decimal dcmAllocateAmount = txtAllocateAmount.Value;
            foreach (DataGridViewRow grow in dgDetails.Rows)
            {
                BankVoucherAllocationDTL bankAllocationDtl = (BankVoucherAllocationDTL)grow.DataBoundItem;
                if (bankAllocationDtl != null)
                {
                    bankAllocationDtl.Payment = 0;
                    if (dcmAllocateAmount > 0)
                    {
                        if (bankAllocationDtl.Balance.ToDecimal() != bankAllocationDtl.Balance.ToRoundNo())
                        {
                            bankAllocationDtl.Discount += bankAllocationDtl.Balance.ToDecimal() - bankAllocationDtl.Balance.ToRoundNo();
                        }
                        decimal dcmBalance = bankAllocationDtl.Balance.ToDecimal() - bankAllocationDtl.Discount.ToDecimal();
                        if (dcmBalance <= 0) { continue; }
                        
                        if (dcmAllocateAmount > dcmBalance)
                        {
                            bankAllocationDtl.Payment = dcmBalance;
                            dcmAllocateAmount = dcmAllocateAmount - dcmBalance;
                        }
                        else
                        {
                            bankAllocationDtl.Payment = dcmAllocateAmount;
                            dcmAllocateAmount = 0;
                        }
                    }
                }
            }
            dgDetails.Refresh();
            CalcTotals();
        }
        #endregion

        #region Grid Events
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn == col_Select)
            {
                BankVoucherAllocationDTL dtl = (BankVoucherAllocationDTL)dgDetails.CurrentRow.DataBoundItem;
                if (dtl != null && dtl.Selected == true)
                {
                    if (dtl.Balance.ToDecimal() != dtl.Balance.ToRoundNo())
                    {
                        dtl.Discount += dtl.Balance.ToDecimal() - dtl.Balance.ToRoundNo();
                    }
                    dtl.Payment = dtl.Balance - dtl.Discount;
                    
                }
            }
            CalcTotals();
        }
        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == col_Select.Index)
            {
                dgDetails.EndEdit();
            }
        }
        #endregion

        private void btnSearch_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow grow in dgDetails.Rows)
            {
                BankVoucherAllocationDTL cashAllocationDtl = (BankVoucherAllocationDTL)grow.DataBoundItem;
                if (cashAllocationDtl != null && cashAllocationDtl.VoucherNo.ToUpper().Contains(txtsearch.Text.ToUpper()))
                {
                    dgDetails.CurrentCell = grow.Cells[col_Payment.Name];
                    return;
                }
            }
        }

        private void txtsearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnSearch_Click(sender, e);
            }
        }

        
    }
}
