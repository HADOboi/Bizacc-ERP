using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class PurchaseReturnAdjustmentView : FormBase
    {
        #region Private Variables

        List<PurchaseReturnAdjustment> entPurchaseReturnAdjustments;
        List<AccountLedger> entAccounts;
        List<MasterValue> entAddorLess;
        string NumberFormat;
        #endregion

        #region Constructor
        public PurchaseReturnAdjustmentView(List<PurchaseReturnAdjustment> _entPurchaseReturnAdjustments, string _NumberFormat,List<AccountLedger> _entAccounts,List<MasterValue> _entAddorLess)
        {
            InitializeComponent();
            entPurchaseReturnAdjustments = _entPurchaseReturnAdjustments;
            NumberFormat = _NumberFormat;
            lbltotal.Format = NumberFormat;
            entAccounts = _entAccounts;
            entAddorLess = _entAddorLess;
            PopulateCombos();
            BindGrid();
            CalcTotal();
            SelectLastRowOfGrid();
        }
        #endregion

        #region Private Methods
        private bool ValidateAdjustment()
        {
            try
            {
                foreach (DataGridViewRow drow in dgAdjustment.Rows)
                {
                    drow.ErrorText = string.Empty;
                    PurchaseReturnAdjustment PurchaseReturnAdjustment = (PurchaseReturnAdjustment)drow.DataBoundItem;
                    if (PurchaseReturnAdjustment != null)
                    {
                        if (PurchaseReturnAdjustment.FK_AccountID == null) { drow.ErrorText =MessageKeys.MsgAccountMustBeSelected; dgAdjustment.CurrentCell = drow.Cells[1]; return false; }
                        if (PurchaseReturnAdjustment.FK_MVAddorLess == null) { drow.ErrorText = MessageKeys.MsgAddorLessMustBeSelected; dgAdjustment.CurrentCell = drow.Cells[0]; return false; }
                        if (PurchaseReturnAdjustment.Value.ToDouble() == 0) { drow.ErrorText = MessageKeys.MsgValueMustBeEntered; dgAdjustment.CurrentCell = drow.Cells[2]; return false; }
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
                throw ex;
            }
        }
        private void PopulateCombos()
        {
            col_Account.DataSource = null;
            col_Account.DataSource = entAccounts;
            col_Account.DisplayMember = "LedgerName";
            col_Account.ValueMember = "id";

            col_AddorLess.DataSource = null;
            col_AddorLess.DataSource = entAddorLess;
            col_AddorLess.DisplayMember = "Name";
            col_AddorLess.ValueMember = "id";
        }
        private void BindGrid()
        {
            col_Value.DefaultCellStyle.Format = NumberFormat;
            dgAdjustment.AutoGenerateColumns = false;
            bindAdjustment.DataSource = null;
            bindAdjustment.DataSource = entPurchaseReturnAdjustments;
            dgAdjustment.DataSource = null;
            dgAdjustment.DataSource = bindAdjustment;
        }
       
        private void OkClick()
        {
            if (ValidateAdjustment())
            {
                this.DialogResult = DialogResult.OK;
            }
        }
        private void CancelClick()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                entPurchaseReturnAdjustments.Clear();
                BindGrid();
            }
        }
        private void CalcTotal()
        {
            decimal dblAdd=entPurchaseReturnAdjustments.Where(x=>x.FK_MVAddorLess==(int)ENMVAddorLess.Add).Sum(x=>x.Value).ToDecimal();
            decimal dblLess=entPurchaseReturnAdjustments.Where(x=>x.FK_MVAddorLess==(int)ENMVAddorLess.Less).Sum(x=>x.Value).ToDecimal();
            lbltotal.Value = dblAdd - dblLess;
        }
        private void SelectLastRowOfGrid()
        {
            if (dgAdjustment.Rows.Count > 1)
            {
                int rowindex = dgAdjustment.Rows.Count - 1;
                dgAdjustment.ClearSelection();
                dgAdjustment.Rows[rowindex].Cells[0].Selected = true;
                dgAdjustment.CurrentCell = dgAdjustment.Rows[rowindex].Cells[0];
                SendKeys.Send("{Tab}");
                SendKeys.Send("{Tab}");
                SendKeys.Send("{Tab}");
            }
            
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            OkClick();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelClick();
        }
        private void dgAdjustment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalcTotal();
        }
        private void dgAdjustment_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgAdjustment.CurrentRow.DataBoundItem != null)
            {
                dgAdjustment.CurrentRow.ErrorText = string.Empty;
                PurchaseReturnAdjustment PurchaseReturnAdj = (PurchaseReturnAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (dgAdjustment.CurrentCell.OwningColumn.Name == col_Value.Name)
                {
                    if (e.FormattedValue.ToString().ToDouble() == 0)
                    {
                        dgAdjustment.CurrentRow.ErrorText = MessageKeys.MsgValueMustBeEntered;
                        e.Cancel = true;
                    }
                }
            }
        }
        private void PurchaseReturnAdjustmentView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F6)
            {
                OkClick();
            }
        }
        private void dgAdjustment_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        private void PurchaseReturnAdjustmentView_FormClosing(object sender, FormClosingEventArgs e)
        {
            entPurchaseReturnAdjustments.RemoveAll(x => x.FK_MVAddorLess == null);
            entPurchaseReturnAdjustments.RemoveAll(x => x.FK_AccountID == null);
            entPurchaseReturnAdjustments.RemoveAll(x => x.Value == null);
            if (!ValidateAdjustment())
            {
                e.Cancel = true;
            }
            
            BindGrid();
        }
        private void bindAdjustment_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgAdjustment.Rows.Count == bindAdjustment.Count)
            {
                bindAdjustment.RemoveAt(bindAdjustment.Count - 1);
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
        private void dgAdjustment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcTotal();
        }
        #endregion
    }
}
