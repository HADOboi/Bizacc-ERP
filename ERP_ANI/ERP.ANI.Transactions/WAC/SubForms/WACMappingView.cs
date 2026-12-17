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
namespace atACC.ANI.Transactions.WAC
{
    public partial class WACMappingView : FormBase
    {
        #region Private Variable
        DataTable dtHdr;
        DataTable dtDtl;
        string NumberFormat;
        SqlHelper sqlHelper;
        WacHDR wacHdr;
        ENMVMTTransactionType TransType;
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
        #endregion
        #region Constructor
        public WACMappingView(string _numberFormat, ENMVMTTransactionType _transType, WacHDR _wacHdr, DataTable _dtOldMappHDR, DataTable _dtOldMappDTL)
        {
            InitializeComponent();
            dgVouchers.sGridID = "4A1FE725-654B-4037-8049-D5D38B61AE48";
            NumberFormat = _numberFormat;
            TransType = _transType;
            sqlHelper = new SqlHelper();
            wacHdr = _wacHdr;
            dtOldMappDTL = _dtOldMappDTL;
            dtOldMappHDR = _dtOldMappHDR;
            PopulateVouchers();
            RestoreSelection();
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
        #region Private Method
        private void InitGrid()
        {
            col_Qty.DefaultCellStyle.Format = NumberFormat;
            col_Rate.DefaultCellStyle.Format = NumberFormat;
            col_NetAmount.DefaultCellStyle.Format = NumberFormat;
            col_GrandTotal.DefaultCellStyle.Format = NumberFormat;
            col_Amount.DefaultCellStyle.Format = NumberFormat;
            col_Rate.DefaultCellStyle.Format = NumberFormat;
            col_CurrentQty.DefaultCellStyle.Format = NumberFormat;
            col_FQty.DefaultCellStyle.Format = NumberFormat;
            col_CurrentFreeQty.DefaultCellStyle.Format = NumberFormat;
            col_Unit.Visible = GlobalFunctions.blnUnit;
            col_FQty.Visible = GlobalFunctions.blnFreeReceipts;
            col_CurrentFreeQty.Visible = GlobalFunctions.blnFreeReceipts;
        }
        private void RestoreSelection()
        {
            if (dtOldMappHDR.Rows.Count > 0)
            {
                List<DataRow> oldHdrList = dtOldMappHDR.Select("Selected=1").ToList();
                foreach (DataRow drOld in oldHdrList)
                {
                    DataRow drNew = dtHdr.Select("id=" + drOld["id"]).ToList().SingleOrDefault();
                    if (drNew != null)
                    {
                        drNew["Selected"] = 1;
                    }
                }
            }
            if (dtOldMappDTL.Rows.Count > 0)
            {
                List<DataRow> oldDtlList = dtOldMappDTL.Select("Selected=1").ToList();
                foreach (DataRow drOld in oldDtlList)
                {
                    DataRow drNew = dtDtl.Select("dtlid=" + drOld["dtlid"]).ToList().SingleOrDefault();
                    if (drNew != null)
                    {
                        drNew["Selected"] = 1;
                        drNew["CurrentQty"] = drOld["CurrentQty"];
                        drNew[col_CurrentFreeQty.DataPropertyName] = drOld[col_CurrentFreeQty.DataPropertyName];
                    }
                }
            }
        }
        private void UnSelectAll(int iSelectedRow)
        {
            foreach (DataGridViewRow item in dgVouchers.Rows)
            {
                if (item.Index != iSelectedRow)
                    item.Cells[col_Select.Index].Value = false;
            }
            dgVouchers.EndEdit();
        }
        private void PopulateVouchers()
        {
            DataSet dsVouchers = new DataSet();
            dtHdr = new DataTable();
            if (TransType== ENMVMTTransactionType.Purchase)
            {
                SqlParameter paramHdrID = new SqlParameter("WACHdrID ", wacHdr.id);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramHdrID);
                dsVouchers = sqlHelper.ExecuteProcedure("sp_WACPurchaseInvoice", sqlParameters);
            }
            else
            {
                SqlParameter paramHdrID = new SqlParameter("WACHdrID ", wacHdr.id);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramHdrID);
                dsVouchers = sqlHelper.ExecuteProcedure("sp_WACMaterialReceipt", sqlParameters);
            }
            dtHdr = dsVouchers.Tables[0];
            dtDtl = dsVouchers.Tables[1];
        }
        private void SelectAll(bool blnSelect)
        {
            foreach (DataRowView dv in dtDtl.DefaultView)
            {
                dv["Selected"] = blnSelect ? 1 : 0;
                dv[col_CurrentQty.DataPropertyName] = dv[col_Qty.DataPropertyName].ToString().ToDecimal();
                if (GlobalFunctions.blnFreeReceipts)
                {
                    dv[col_CurrentFreeQty.DataPropertyName] = dv[col_FQty.DataPropertyName].ToString().ToDecimal();
                }
            }
            dtDtl.AcceptChanges();
            dgProducts.Refresh();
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
            dgProducts.AutoGenerateColumns = false;
            dgProducts.DataSource = null;
            bindDtl.DataSource = null;
            bindDtl.DataSource = dtDtl;
            dgProducts.DataSource = bindDtl;
        }
        private void FilterDtlBasedONSelectedVouchers()
        {
            //  DeselectAll();
            bool blnFound = false;
            StringBuilder sFilter = new StringBuilder();
            sFilter.Length = 0;
            sFilter.Append("hdrid in(");
            dtHdr.AcceptChanges();
            DataRow[] rows = dtHdr.Select("Selected=1");
            foreach (DataRow drow in rows)
            {
                sFilter.Append(drow["id"].ToString());
                sFilter.Append(",");
                blnFound = true;
            }
            sFilter.Remove(sFilter.Length - 1, 1);
            sFilter.Append(")");
            if (blnFound)
            {
                sFilter.Append(" AND ((");
                sFilter.Append("PCode LIKE '%");
                sFilter.Append(txtFilterDTL.Text);
                sFilter.Append("%')");
                sFilter.Append(" OR ");
                sFilter.Append("(");
                sFilter.Append("PName LIKE '%");
                sFilter.Append(txtFilterDTL.Text);
                sFilter.Append("%'))");
                dtDtl.DefaultView.RowFilter = sFilter.ToString();
            }
            else
            {
                sFilter = new StringBuilder();
                sFilter.Length = 0;
                sFilter.Append("  1 = 2 AND ((");
                sFilter.Append("PCode LIKE '%");
                sFilter.Append(txtFilterDTL.Text);
                sFilter.Append("%')");
                sFilter.Append(" OR ");
                sFilter.Append("(");
                sFilter.Append("PName LIKE '%");
                sFilter.Append(txtFilterDTL.Text);
                sFilter.Append("%'))");
                dtDtl.DefaultView.RowFilter = sFilter.ToString();
            }
        }
        #endregion
        #region Grid Check Box
        private void dgVouchers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgVouchers.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void dgVouchers_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == col_Select.Index && e.RowIndex != -1)
            {
                FilterDtlBasedONSelectedVouchers();
            }
        }
        private void dgVouchers_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == col_Select.Index && e.RowIndex != -1)
            {
                dgVouchers.EndEdit();

            }
        }
        #endregion
        #region Form Event
        private void dgVouchers_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgVouchers.SelectedRows.Count > 0)
            {
                dgVouchers.SelectedRows[0].Cells[col_Select.Index].Value = true;
                UnSelectAll(dgVouchers.SelectedRows[0].Index);
                btnOK_Click(sender, e);
            }
        }
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SelectAll(chkAll.Checked);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            dtHdr.AcceptChanges();
            dtDtl.AcceptChanges();

            dtMappDTL = new DataTable();
            dtMappDTL = dtDtl.Copy();
            dtMappHDR = dtHdr.Copy();
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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
        private void txtFilterHDR_TextChanged(object sender, EventArgs e)
        {
            StringBuilder sFilter = new StringBuilder();
            sFilter.Length = 0;
            sFilter.Append("(");
            sFilter.Append("VoucherNo LIKE '%");
            sFilter.Append(txtFilterHDR.Text);
            sFilter.Append("%')");
            sFilter.Append(" OR ");
            sFilter.Append("(");
            sFilter.Append("PartysName LIKE '%");
            sFilter.Append(txtFilterHDR.Text);
            sFilter.Append("%')");
            dtHdr.DefaultView.RowFilter = sFilter.ToString();
        }
        private void txtFilterDTL_TextChanged(object sender, EventArgs e)
        {
            StringBuilder sFilter = new StringBuilder();
            sFilter.Length = 0;
            sFilter.Append("(");
            sFilter.Append("PCode LIKE '%");
            sFilter.Append(txtFilterDTL.Text);
            sFilter.Append("%')");
            sFilter.Append(" OR ");
            sFilter.Append("(");
            sFilter.Append("PName LIKE '%");
            sFilter.Append(txtFilterDTL.Text);
            sFilter.Append("%')");
            dtDtl.DefaultView.RowFilter = sFilter.ToString();
        }

        #endregion
        #region Grid Dtl
        private void dgProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgProducts.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgProducts_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == col_productSelect.Index && e.RowIndex != -1)
            {
                dgProducts.EndEdit();

            }
        }

        private void dgProducts_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgProducts.CurrentCell.OwningColumn.Name == col_CurrentQty.Name)
            {
                dgProducts.CurrentRow.ErrorText = "";
                DataRowView dv = (DataRowView)dgProducts.CurrentRow.DataBoundItem;
                if (e.FormattedValue.ToString().ToDecimal() > dv.Row[col_Qty.DataPropertyName].ToString().ToDecimal())
                {
                    dgProducts.CurrentRow.ErrorText = MessageKeys.MsgReturnQtyCannotbeGreaterThanActualQty;
                    e.Cancel = true;
                }
            }
            else if (dgProducts.CurrentCell.OwningColumn.Name == col_CurrentFreeQty.Name)
            {
                dgProducts.CurrentRow.ErrorText = "";
                DataRowView dv = (DataRowView)dgProducts.CurrentRow.DataBoundItem;
                if (e.FormattedValue.ToString().ToDecimal() > dv.Row[col_FQty.DataPropertyName].ToString().ToDecimal())
                {
                    dgProducts.CurrentRow.ErrorText = "Current F.Qty Can't be Greater Than Balance F.Qty!";
                    e.Cancel = true;
                }
            }
        }

        private void dgProducts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == col_productSelect.Index && e.RowIndex != -1)
            {
                dtDtl.AcceptChanges();
                DataRowView dv = (DataRowView)dgProducts.CurrentRow.DataBoundItem;
                if (dv.Row[col_productSelect.DataPropertyName].ToString() == "1")
                {
                    if(dv.Row[col_CurrentQty.DataPropertyName].ToString().ToDecimal() == 0)
                        dv.Row[col_CurrentQty.DataPropertyName] = dv.Row[col_Qty.DataPropertyName].ToString().ToDecimal();
                    if (GlobalFunctions.blnFreeReceipts)
                    {
                        if(dv.Row[col_CurrentFreeQty.DataPropertyName].ToString().ToDecimal() == 0)
                        dv.Row[col_CurrentFreeQty.DataPropertyName] = dv.Row[col_FQty.DataPropertyName].ToString().ToDecimal();
                    }
                }

            }
        }

        #endregion

        private void dgProducts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == col_CurrentQty.Index || e.ColumnIndex == col_CurrentFreeQty.Index)
            {
                if (dgProducts.CurrentCell.Value.ToString2().ToDecimal() != 0)
                {
                    DataRowView dv = (DataRowView)dgProducts.CurrentRow.DataBoundItem;
                    dv.Row[col_productSelect.DataPropertyName] = "1";
                    dtDtl.AcceptChanges();
                }
            }
        }
    }
}
