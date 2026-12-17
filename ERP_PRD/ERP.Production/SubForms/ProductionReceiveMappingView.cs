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
using atACC.ProductionORM;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
//using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
//using System.Data.Entity.Validation;
//using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
namespace atACC.Production.SubForms
{
    public partial class ProductionReceiptMappingView : FormBase
    {
        #region Private Variable
		DataTable dtHdr;
        string NumberFormat;
        SqlHelper2 sqlHelper;
        ProductionReceiptHDR entProductionReceiptHdr;
		atACCContextEntities2 _db;
        string sQtyFormat;
        #endregion

        #region Constructor
        public ProductionReceiptMappingView(ProductionReceiptHDR _entProductionReceipt, string _NumberFormat, string _sQtyFormat, atACCContextEntities2 db)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            sQtyFormat = _sQtyFormat;
            sqlHelper = new SqlHelper2();
            entProductionReceiptHdr = _entProductionReceipt;
			_db = db;
            PopulateVouchers();
            InitGrid();
            BindHdrGrid();
			//BindDTLGrid();
			//FilterDtlBasedONSelectedVouchers();
        }
        #endregion

        #region Public Properties
        public int SelectedHdrID { get; set; }
        public decimal SelectedQty { get; set; }
        #endregion

        #region Private Methods


        private void PopulateVouchers()
        {

			DataSet dsVouchers = new DataSet();
			dtHdr = new DataTable();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("ProductionReceiptHdrID", entProductionReceiptHdr.id));            
            dsVouchers = sqlHelper.ExecuteProcedure("sp_VouchersAgainstProductionOrder", sqlParameters);
			dtHdr = dsVouchers.Tables[0];
        }
        private void InitGrid()
        {
            col_Balance.DefaultCellStyle.Format = sQtyFormat;
            col_Qty.DefaultCellStyle.Format = sQtyFormat;
        }
        
        private void BindHdrGrid()
        {
            dgVouchers.AutoGenerateColumns = false;
            dgVouchers.DataSource = null;
            bindHdr.DataSource = null;
            bindHdr.DataSource = dtHdr;
            dgVouchers.DataSource = bindHdr;

        }

		private void UnSelectAll(int iSelectedRow)
		{
			foreach(DataGridViewRow item in dgVouchers.Rows)
			{
				if(item.Index != iSelectedRow)
					item.Cells[col_Select.Index].Value = false;
			}
			dgVouchers.EndEdit();
		}
        #endregion

        #region Grid Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void dgVouchers_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgVouchers.CurrentCell.OwningColumn.Name == col_Qty.Name) 
            {
                dgVouchers.CurrentRow.ErrorText = "";
                DataRowView dv = (DataRowView)dgVouchers.CurrentRow.DataBoundItem;
                if (e.FormattedValue.ToString().ToDecimal() <= 0 )
                {
                    dgVouchers.CurrentRow.ErrorText = MessageKeys.MsgQuantityMustBeGreaterThanZero;
                    e.Cancel = true;
                }
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
			dtHdr.AcceptChanges();
			DataView dtSelected = dtHdr.DefaultView;
			dtSelected.RowFilter = "Selected=1";
			if(dtSelected.Count > 0)
			{
				SelectedHdrID = dtSelected[0]["id"].ToInt32();
                SelectedQty = dtSelected[0]["Qty"].ToString2().ToDecimal();
                this.DialogResult = DialogResult.OK;
			}
			else
			{
				this.DialogResult = DialogResult.Cancel;
			}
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
				if(Convert.ToBoolean(dgVouchers.Rows[e.RowIndex].Cells[e.ColumnIndex].Value))
				{
					UnSelectAll(e.RowIndex);
				}
                dtHdr.AcceptChanges();
                DataRowView dv = (DataRowView)dgVouchers.CurrentRow.DataBoundItem;
                if (dv.Row[col_Select.DataPropertyName].ToString() == "1")
                {
                    dv.Row[col_Qty.DataPropertyName] = dv.Row[col_Balance.DataPropertyName].ToString().ToDecimal();
                }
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
            sFilter.Append("VoucherNo LIKE '%");
            sFilter.Append(txtFilterHDR.Text);
            sFilter.Append("%')");
			sFilter.Append(" OR ");
			sFilter.Append("(");
			sFilter.Append("VoucherNo LIKE '%");
			sFilter.Append(txtFilterHDR.Text);
			sFilter.Append("%')");

			dtHdr.DefaultView.RowFilter = sFilter.ToString();
        }
        
        #endregion

        #region Form Events
        private void dgVouchers_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if(dgVouchers.SelectedRows.Count > 0)
			{
				dgVouchers.SelectedRows[0].Cells[col_Select.Index].Value = true;
				UnSelectAll(dgVouchers.SelectedRows[0].Index);
				btnOK_Click(sender, e);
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
    }
}
