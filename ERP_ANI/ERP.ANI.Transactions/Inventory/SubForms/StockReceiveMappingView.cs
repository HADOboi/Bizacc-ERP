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
    public partial class StockReceiveMappingView : FormBase
    {
        #region Private Variable
		DataTable dtHdr;
        string NumberFormat;
        SqlHelper sqlHelper;
        StockReceiveHDR entStockReceiveHdr;
		atACCContextEntities _db;
        #endregion

        #region Constructor
        public StockReceiveMappingView(StockReceiveHDR _entStockReceive, string _NumberFormat, atACCContextEntities db)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            sqlHelper = new SqlHelper();
            entStockReceiveHdr = _entStockReceive;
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
        #endregion

        #region Private Methods
        
        
        private void PopulateVouchers()
        {

			DataSet dsVouchers = new DataSet();
			dtHdr = new DataTable();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("TransHdrID", entStockReceiveHdr.FK_StockTransferHDRID ?? 0));
            sqlParameters.Add(new SqlParameter("ToDepoID", entStockReceiveHdr.FK_ToDepoID ?? 0));
            dsVouchers = sqlHelper.ExecuteProcedure("sp_VouchersAgainstStockTransfer", sqlParameters);
			dtHdr = dsVouchers.Tables[0];
        }
        private void InitGrid()
        {
            col_GrandTotal.DefaultCellStyle.Format = NumberFormat;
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
        private void btnOK_Click(object sender, EventArgs e)
        {
			dtHdr.AcceptChanges();
			DataView dtSelected = dtHdr.DefaultView;
			dtSelected.RowFilter = "Selected=1";
			if(dtSelected.Count > 0)
			{
				SelectedHdrID = dtSelected[0]["id"].ToInt32();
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
            sFilter.Append("FromDepot LIKE '%");
            sFilter.Append(txtFilterHDR.Text);
            sFilter.Append("%')");
			sFilter.Append(" OR ");
			sFilter.Append("(");
			sFilter.Append("ToDepot LIKE '%");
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
