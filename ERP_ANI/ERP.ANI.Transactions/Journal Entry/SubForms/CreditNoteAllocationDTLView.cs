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
    public partial class CreditNoteAllocationDTLView : FormBase
    {
        #region Private Variable
        string NumberFormat;
        
        List<CreditNoteAllocationDTL> entCreditNoteAllocationDTLs;
        List<CreditNoteDTL> creditNoteDtls;
       
        #endregion
        #region Constructor
		public CreditNoteAllocationDTLView(ref List<CreditNoteAllocationDTL> _entCreditNoteAllocationDtls, List<CreditNoteDTL> _CreditNoteDtls, string _NumberFormat)
        {
            InitializeComponent();
            creditNoteDtls = _CreditNoteDtls;
            entCreditNoteAllocationDTLs = _entCreditNoteAllocationDtls;
            NumberFormat = _NumberFormat;
            InitGridColumns();
            BindGrid();
            dgDetails.ClearSelection();
        }
        #endregion
        #region Private Methods
        private void CalcTotals()
        {
            try
            {
                if (entCreditNoteAllocationDTLs == null) { return; }
                lbltotalPayment.Value = entCreditNoteAllocationDTLs.Sum(x => x.Allocation).ToDecimal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void InitGridColumns()
        {
			GlobalFunctions.ApplyNumericCellStyle(NumberFormat, col_Amount, col_ReturnAmount, col_Balance, col_CreditorDebitNote
				, col_Discount, col_Paid, col_Allocation);
            col_Discount.Visible = GlobalFunctions.blnDiscountinReceiptAndPayment;
			//col_Product.Visible = GlobalFunctions.blnGST;
        }
        
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            bindAllocation.DataSource = null;
            dgDetails.DataSource = null;
            bindAllocation.DataSource = entCreditNoteAllocationDTLs;
            dgDetails.DataSource = bindAllocation;
            CalcTotals();

        }
        private bool ValidateUI()
        {
            try
            {
                foreach (DataGridViewRow grow in dgDetails.Rows)
                {
					CreditNoteAllocationDTL creditNoteAllocationDtl = (CreditNoteAllocationDTL)grow.DataBoundItem;
                    if (creditNoteAllocationDtl != null)
                    {
                        
                        if (creditNoteAllocationDtl.Allocation > creditNoteAllocationDtl.Balance )
                        {
                            grow.ErrorText = MessageKeys.MsgInvalidAllocationAmount;
                            dgDetails.CurrentCell = grow.Cells[col_Allocation.Name];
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
        #endregion
        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void CreditNoteAllocationDTLView_FormClosing(object sender, FormClosingEventArgs e)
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
        #endregion
        #region Grid Events
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Allocation.Name)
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
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CreditNoteAllocationDTL dtl = (CreditNoteAllocationDTL)dgDetails.CurrentRow.DataBoundItem;
            if (dtl != null && dtl.Selected == true)
            {
                dtl.Allocation = dtl.Balance;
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
        #region Form Events-2
        private void CreditNoteAllocationDTLView_Load(object sender, EventArgs e)
        {
            dgDetails.ClearSelection();
            if (col_Product.Visible)
            {
				dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Product.Name];
            }
            else
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Allocation.Name];
            }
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

        #endregion

        private void btnSearch_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow grow in dgDetails.Rows)
            {
                CreditNoteAllocationDTL cashAllocationDtl = (CreditNoteAllocationDTL)grow.DataBoundItem;
                if (cashAllocationDtl != null && (cashAllocationDtl.VoucherNo.ToUpper() == txtsearch.Text.ToUpper()))
                {
                    dgDetails.CurrentCell = grow.Cells[col_Allocation.Name];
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
