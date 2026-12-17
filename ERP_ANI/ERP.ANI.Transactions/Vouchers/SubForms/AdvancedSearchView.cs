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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACCFramework.UserControls;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    public partial class AdvancedSearchView : FormBase
    {
        int iReceiptOrPayment;
        string NumberFormat;
        public int SelectedID { get; set; }
        public AdvancedSearchView(int _ireceiptorPayment, string _NumberFormat)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            iReceiptOrPayment = _ireceiptorPayment;
            colAmount.DefaultCellStyle.Format = NumberFormat;
            ShowSearch();
        }
        private void ShowSearch()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataSet dsResult = new DataSet();
            List<SqlParameter> sqlPrameters = new List<SqlParameter>();
            sqlPrameters.Add(new SqlParameter("SearchText", txtSearch.Text));
            sqlPrameters.Add(new SqlParameter("VoucherType", iReceiptOrPayment));
            dsResult = sqlHelper.ExecuteProcedure("SpSearchBankVoucher", sqlPrameters);
            dgDetails.DataSource = null;
            bindgrid.DataSource = null;
            dgDetails.AutoGenerateColumns = false;
            bindgrid.DataSource=dsResult.Tables[0];
            dgDetails.DataSource = bindgrid;


        }
      

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (dgDetails.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv =(DataRowView)dgDetails.CurrentRow.DataBoundItem;
            if (dv != null)
            {
              SelectedID=dv.Row["id"].ToString().ToInt32();
                this.DialogResult = DialogResult.OK;
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowSearch();
        }

        private void dgDetails_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            btnOK_Click(sender, e);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgDetails.CurrentCell == null) { return; }
            int rpos = dgDetails.CurrentCell.RowIndex;
            int cpos = dgDetails.CurrentCell.ColumnIndex;
            switch (e.KeyCode)
            {
                case Keys.Return:
                    btnOK_Click(sender, e);
                    break;
                case Keys.Up:
                     rpos--;
                     if (rpos >= 0) dgDetails.CurrentCell = dgDetails.Rows[rpos].Cells[cpos];
                    e.Handled = true;
                    break;
                case Keys.Down:
                  rpos++;
                  if (rpos < dgDetails.Rows.Count) dgDetails.CurrentCell = dgDetails.Rows[rpos].Cells[cpos];
                    e.Handled = true;
                    break;
            }
        }

        private void AdvancedSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
     
    }
}
