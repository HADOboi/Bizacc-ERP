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

using atACCFramework;
using System.Data.SqlClient;
namespace atACC.Payroll
{
    public partial class ProcessingPaymentMappingView : FormBase
    {
        #region Private Variable
        DataTable dtHdr;
        int PartyOrCashID;
        string NumberFormat;
        DataTable dtDtl;
        SqlHelper sqlHelper;
        SalaryPaymentHDR entSalaryPaymentHdr;
        #endregion

        #region Constructor
        public ProcessingPaymentMappingView(SalaryPaymentHDR _entHdr, string _NumberFormat)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            sqlHelper = new SqlHelper();
            entSalaryPaymentHdr = _entHdr;
            PopulateVouchers();
            InitGrid();
            BindHdrGrid();
            BindDTLGrid();
            FilterDtlBasedONSelectedVouchers();
        }
        #endregion

        #region Public Properties
        public DataTable dtMappDTL { get; set; }
        public DataTable dtMappHDR { get; set; }
        #endregion

        #region Private Methods
        private void DeselectAll()
        {
            foreach (DataRow drow in dtDtl.Rows)
            {
                drow["Selected"] = 0;
            }
            dgEmployeeDtl.Refresh();
        }
        private void FilterDtlBasedONSelectedVouchers()
        {
          //  DeselectAll();
            bool blnFound = false;
            StringBuilder sFilter = new StringBuilder();
            sFilter.Length = 0;
            sFilter.Append("ProcessID in(");
            dtHdr.AcceptChanges();
            DataRow[] rows=dtHdr.Select("Selected=1");
            foreach (DataRow drow in rows)
            {
                sFilter.Append(drow["ProcessID"].ToString());
                sFilter.Append(",");
                blnFound = true;
            }
            sFilter.Remove(sFilter.Length - 1,1);
            sFilter.Append(")");
            if (blnFound)
            {
                dtDtl.DefaultView.RowFilter = sFilter.ToString();
            }
            else
            {
                dtDtl.DefaultView.RowFilter = "1=2";
            }
            
        }
        private void PopulateVouchers()
        {
            DataSet dsVouchers;
            dtHdr = new DataTable();
            dtDtl = new DataTable();
            SqlParameter paramHdrID = new SqlParameter("HdrID", entSalaryPaymentHdr.id);
            SqlParameter paramBranchID = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(paramHdrID);
            sqlParameters.Add(paramBranchID);
            dsVouchers = sqlHelper.ExecuteProcedure("SP_PaySalary", sqlParameters);
           dtHdr = dsVouchers.Tables[0];
           dtDtl = dsVouchers.Tables[1];
        }
        private void InitGrid()
        {
            colHdr_GrandTotal.DefaultCellStyle.Format = NumberFormat;
            colDtl_NetAmt.DefaultCellStyle.Format = NumberFormat;
            colDtl_Paid.DefaultCellStyle.Format = NumberFormat;
            colDtl_Balance.DefaultCellStyle.Format = NumberFormat;
            colDtl_PaymentAmt.DefaultCellStyle.Format = NumberFormat;
        }
        private void SelectAll(bool blnSelect)
        {
            foreach (DataRowView dv in dtDtl.DefaultView)
            {
                dv["Selected"] = blnSelect?1:0;
                
            }
            dtDtl.AcceptChanges();
            dgEmployeeDtl.Refresh();
        }
        private void BindHdrGrid()
        {
            dgVouchers.AutoGenerateColumns = false;
            dgVouchers.DataSource = null;
            bindHdr.DataSource = null;
            bindHdr.DataSource = dtHdr;
            dgVouchers.DataSource = bindHdr;

        }
        private void BindDTLGrid()
        {
            dgEmployeeDtl.AutoGenerateColumns = false;
            dgEmployeeDtl.DataSource = null;
            bindDtl.DataSource = null;
            bindDtl.DataSource = dtDtl;
            dgEmployeeDtl.DataSource = bindDtl;
        }

        private void UnSelectAll(int iSelectedRow)
        {
            foreach (DataGridViewRow item in dgVouchers.Rows)
            {
                if (item.Index != iSelectedRow)
                    item.Cells[colHdr_Select.Index].Value = false;
            }
            dgVouchers.EndEdit();
        }
        #endregion

        #region Form Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            dtMappDTL = new DataTable();
            dtMappDTL = dtDtl.Copy();
            dtMappHDR = dtHdr.Copy();
            this.DialogResult = DialogResult.OK;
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
        private void ProcessingPaymentMappingView_Load(object sender, EventArgs e)
        {

        }
        #endregion

        #region Grid Events
        private void dgEmployeeDtl_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgEmployeeDtl.CurrentCell.OwningColumn.Name == colDtl_PaymentAmt.Name)
            {
                DataGridViewTextBoxEditingControl txt = (DataGridViewTextBoxEditingControl)e.Control;
                txt.KeyPress += Txt_KeyPress;
            }
        }

        private void Txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            GlobalFunctions.AllowNumericCharOnly(sender, e);
        }
        private void dgProducts_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgEmployeeDtl.CurrentCell.OwningColumn.Name == colDtl_PaymentAmt.Name)
            {
                dgEmployeeDtl.CurrentRow.ErrorText = "";
                DataRowView dv = (DataRowView)dgEmployeeDtl.CurrentRow.DataBoundItem;
                if (e.FormattedValue.ToString().ToDecimal() > dv.Row[colDtl_Balance.DataPropertyName].ToString().ToDecimal())
                {
                    dgEmployeeDtl.CurrentRow.ErrorText = "Payment Amount Cannot be Greater than Balance Amount";
                    e.Cancel = true;
                }
            }
        }
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SelectAll(chkAll.Checked);
        }
        #region Grid Check Box
        private void dgVouchers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgVouchers.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void dgVouchers_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colHdr_Select.Index && e.RowIndex != -1)
            {                
                
                FilterDtlBasedONSelectedVouchers();
                DataRowView dataRow = (DataRowView)dgVouchers.Rows[e.RowIndex].DataBoundItem;
                if (dataRow[colHdr_Select.DataPropertyName].ToInt32() == 1)
                {
                    UnSelectAll(e.RowIndex);
                }
            }
        }
        private void dgVouchers_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == colHdr_Select.Index && e.RowIndex != -1)
            {
                dgVouchers.EndEdit();
               
            }
        }
        private void dgProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgEmployeeDtl.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void dgProducts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || e.ColumnIndex == -1) return;
            if(e.ColumnIndex == colDtl_PaymentAmt.Index)
            {
                //if (dgEmployeeDtl.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString2().ToDecimal() > 0)
                //{
                //    dgEmployeeDtl.Rows[e.RowIndex].Cells[colDtl_Select.Index].Value = 1;
                //}

                DataRowView rowView = (DataRowView)dgEmployeeDtl.Rows[e.RowIndex].DataBoundItem;
                if (rowView != null && rowView[colDtl_PaymentAmt.DataPropertyName].ToString().ToDecimal() > 0)
                {
                    rowView[colDtl_Select.DataPropertyName] = 1;
                }
            }
        }
        private void dgProducts_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == colDtl_Select.Index && e.RowIndex != -1)
            {
                dgEmployeeDtl.EndEdit();

            }
        }
        #endregion
        #endregion

        #region Control Events
        private void txtFilterHDR_TextChanged(object sender, EventArgs e)
        {
            StringBuilder sFilter=new StringBuilder();
            sFilter.Length=0;
            sFilter.Append("(");
            sFilter.Append("VoucherNo LIKE '%");
            sFilter.Append(txtFilterHDR.Text);
            sFilter.Append("%')");
            sFilter.Append(" OR ");
            sFilter.Append("(");
            sFilter.Append("HR LIKE '%");
            sFilter.Append(txtFilterHDR.Text);
            sFilter.Append("%')");
            
            dtHdr.DefaultView.RowFilter = sFilter.ToString();
        }
        private void txtFilterDTL_TextChanged(object sender, EventArgs e)
        {
            FilterDtlBasedONSelectedVouchers();

            StringBuilder sFilter = new StringBuilder();
            sFilter.Length = 0;
            sFilter.Append("(");
            sFilter.Append("EmployeeName LIKE '%");
            sFilter.Append(txtFilterDTL.Text);
            sFilter.Append("%')");            
            dtDtl.DefaultView.RowFilter += " AND " + sFilter.ToString();
        }
        #endregion

        
    }
}
