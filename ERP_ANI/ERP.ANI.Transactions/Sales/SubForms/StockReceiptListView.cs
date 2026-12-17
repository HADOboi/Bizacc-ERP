using atACCORM;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;

namespace atACC.ANI.Transactions.Sales.SubForms
{
    public partial class StockReceiptListView : FormBase
    {
        private DataTable dtStockTransferHDR;
        public int iSelectedID { get; set; }
        int DepotID = 0;
        public StockReceiptListView(string _sNumberFormat, int _sDepotID)
        {
            InitializeComponent();
            dtFrom.Value = DateTime.Now;
            dtTo.Value = DateTime.Now;
            col_GrandTotal.DefaultCellStyle.Format = _sNumberFormat;
            DepotID = _sDepotID;
            PopulateStockTransferList();
            BindGrid();
        }
        private void BindGrid()
        {
            dgVouchers.AutoGenerateColumns = false;
            dgVouchers.DataSource = null;
            dgVouchers.DataSource = dtStockTransferHDR.DefaultView;
        }
        private void PopulateStockTransferList()
        {
            string sql = @"select id,VoucherNo,VoucherDate,GrandTotal,Remarks,0 AS Selected from TB_ANI_StockReceiveHDR
            where convert(date,voucherDate) between  Convert(date,@FromDate) and  Convert(date,@ToDate) and FK_ToDepoID = @DepotID
           order by id desc ";
            SqlHelper sqlHelper = new SqlHelper();
            using(SqlConnection conn=new SqlConnection(sqlHelper.getConnectionString()))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql;
                    SqlParameter _parmFromDate = new SqlParameter("FromDate", SqlDbType.DateTime);
                    _parmFromDate.Value = dtFrom.Value;
                    cmd.Parameters.Add(_parmFromDate);
                    SqlParameter _parmToDate = new SqlParameter("ToDate", SqlDbType.DateTime);
                    _parmToDate.Value = dtTo.Value;
                    cmd.Parameters.Add(_parmToDate);
                    SqlParameter _parmDepot = new SqlParameter("DepotID", SqlDbType.Int);
                    _parmDepot.Value = DepotID;
                    cmd.Parameters.Add(_parmDepot);
                    dtStockTransferHDR = new DataTable();
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(dtStockTransferHDR);
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }

        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateStockTransferList();
            BindGrid();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            DataRow drow=dtStockTransferHDR.AsEnumerable().Where(x => x["Selected"].ToString().ToInt32() == 1).FirstOrDefault();
            if(drow!=null)
            {
                iSelectedID = drow["id"].ToString().ToInt32();
            }
            else
            {
                iSelectedID = 0;
            }
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            iSelectedID = 0;
            this.DialogResult = DialogResult.Cancel;
        }
        private void dgVouchers_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgVouchers.CurrentCell.OwningColumn.Name == col_Select.Name)
            {
                if (dgVouchers.CurrentRow == null) { return; }
                if (dgVouchers.CurrentRow.DataBoundItem == null) { return; }
                DataRowView dv = (DataRowView)dgVouchers.CurrentRow.DataBoundItem;
                if (dv != null)
                {
                    int _id = dv.Row["id"].ToString().ToInt32();
                    var rows = dtStockTransferHDR.AsEnumerable().Where(x =>
                        x["id"].ToString().ToInt32() != _id).ToList();
                    foreach(DataRow drow in rows)
                    {
                        drow["Selected"] = 0;
                    }
                    dgVouchers.Refresh();
                }
            }
        }
    }
}
