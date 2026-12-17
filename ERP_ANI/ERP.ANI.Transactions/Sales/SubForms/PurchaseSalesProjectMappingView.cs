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
    public partial class PurchaseSalesProjectMappingView : FormBase
    {
        #region Private Variable
        DataTable dtHdr;
        int ProjectID;
        string NumberFormat;
        DataTable dtDtl;
        SqlHelper sqlHelper;
        SalesHDR _entSalesHdr;
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
        bool onLoad;
        #endregion
        #region Constructor
        public PurchaseSalesProjectMappingView(SalesHDR entSalesHdr, string _NumberFormat, int _ProjectID, DataTable _dtOldMappHDR, DataTable _dtOldMappDTL)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            sqlHelper = new SqlHelper();
            ProjectID = _ProjectID;
            _entSalesHdr = entSalesHdr;
            dtOldMappDTL = _dtOldMappDTL;
            dtOldMappHDR = _dtOldMappHDR;
            onLoad = true;
            PopulateProjects();
            PopulateVouchers();
            InitGrid();
            RestoreSelection();
            BindHdrGrid();
            BindDTLGrid();
            FilterDtlBasedONSelectedVouchers();
            onLoad = false;
        }
        #endregion
        #region Public Properties
        public DataTable dtMappDTL { get; set; }
        public DataTable dtMappHDR { get; set; }
        public int iProjectID { get; set; }
        #endregion
        #region Private Methods
        private void DeselectAll()
        {
            foreach (DataRow drow in dtDtl.Rows)
            {
                drow["Selected"] = 0;
            }
            dgProducts.Refresh();
        }
        private void FilterDtlBasedONSelectedVouchers()
        {
            DeselectAll();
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
            SelectAll(true);
        }
        private void PopulateVouchers()
        {
            DataSet dsVouchers = new DataSet();
            dtHdr = new DataTable();
            dtDtl = new DataTable();
            SqlParameter paramHdrID = new SqlParameter("HdrID", _entSalesHdr.id);
            SqlParameter paramPartyOrCashID = new SqlParameter("ProjectID", cmbProject.SelectedValue.ToInt32());
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(paramHdrID);
            sqlParameters.Add(paramPartyOrCashID);
            dsVouchers = sqlHelper.ExecuteProcedure("sp_PISalesProject", sqlParameters);
           dtHdr = dsVouchers.Tables[0];
           dtDtl = dsVouchers.Tables[1];
        }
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
            col_CurrentRate.DefaultCellStyle.Format = NumberFormat;
            col_Unit.Visible = GlobalFunctions.blnUnit;
            col_FQty.Visible = GlobalFunctions.blnFreeIssues;
            col_CurrentFreeQty.Visible = GlobalFunctions.blnFreeIssues;
        }
        private void SelectAll(bool blnSelect)
        {
            foreach (DataRowView dv in dtDtl.DefaultView)
            {
                dv["Selected"] = blnSelect?1:0;
                dv[col_CurrentQty.DataPropertyName] = dv[col_Qty.DataPropertyName].ToString().ToDecimal();
                if (GlobalFunctions.blnFreeIssues)
                {
                    dv[col_CurrentFreeQty.DataPropertyName] = dv[col_FQty.DataPropertyName].ToString().ToDecimal();
                }
            }
            dtDtl.AcceptChanges();
            dgProducts.Refresh();
        }
        private void SelectAllHDR(bool blnSelect)
        {
            foreach (DataRowView dv in dtHdr.DefaultView)
            {
                dv["Selected"] = blnSelect ? 1 : 0;
            }
            dtHdr.AcceptChanges();
            dgVouchers.Refresh();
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
                        drNew["CurrentRate"] = drOld["CurrentRate"];
                        drNew[col_CurrentFreeQty.DataPropertyName] = drOld[col_CurrentFreeQty.DataPropertyName];
                    }
                }
            }
        }
        private void PopulateProjects()
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                cmbProject.DataSource = db.MasterValues.Where(x=> x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects).ToList();
                cmbProject.DisplayMember = "Name";
                cmbProject.ValueMember = "id";
                if (ProjectID > 0)
                    cmbProject.SelectedValue = ProjectID;
                else
                    cmbProject.SelectedIndex = -1;
            }
        }
        #endregion
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            dtMappDTL = new DataTable();
            dtMappDTL = dtDtl.Copy();
            dtMappHDR = dtHdr.Copy();
            iProjectID = cmbProject.SelectedValue.ToInt32();
            this.DialogResult = DialogResult.OK;
        }
        #region Grid Events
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
        private void dgProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgProducts.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void dgProducts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == col_productSelect.Index && e.RowIndex != -1)
            {
                dtDtl.AcceptChanges();
                DataRowView dv = (DataRowView)dgProducts.CurrentRow.DataBoundItem;
                if (dv.Row[col_productSelect.DataPropertyName].ToString() == "1")
                {
                    dv.Row[col_CurrentQty.DataPropertyName] = dv.Row[col_Qty.DataPropertyName].ToString().ToDecimal();
                    if (GlobalFunctions.blnFreeIssues)
                    {
                        dv.Row[col_CurrentFreeQty.DataPropertyName] = dv.Row[col_FQty.DataPropertyName].ToString().ToDecimal();
                    }
                }

            }
        }
        private void dgProducts_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == col_productSelect.Index && e.RowIndex != -1)
            {
                dgProducts.EndEdit();

            }
        }
        #endregion
        #endregion
        #region Control Events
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
            sFilter.Append(" OR ");
            sFilter.Append("(");
            sFilter.Append("PartysVno LIKE '%");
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

        private void cmbProject_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!onLoad)
            {
                PopulateVouchers();
                BindHdrGrid();
                BindDTLGrid();
                FilterDtlBasedONSelectedVouchers();
            }
        }

        private void chkAllHeader_CheckedChanged(object sender, EventArgs e)
        {
            SelectAllHDR(chkAllHeader.Checked);
            FilterDtlBasedONSelectedVouchers();
        }
        #endregion


    }
}
