using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using atACC.Common;
using atACCORM;

namespace atACC.ANI.Transactions.SubForms
{
    public partial class DepotWiseStockControl : UserControl
    {
        public DepotWiseStockControl()
        {
            InitializeComponent();
            dgDepotStock.BackgroundColor = Color.White;
            lblCaption.Tag = lblCaption.Text;
        }
        
        public void ShowDepoWiseStock(IInventoryDTL2 invDtl, string sQtyFormat, SqlHelper sqlHelper)
        {
            if (!GlobalFunctions.blnShowDepotWiseStockInTransactions) { return; }
            if (invDtl != null)
            {
                int productID = (int)invDtl.FK_ProductID;
                string productName = invDtl.ProductName;
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", productID));

                DataTable dtDepoStock = sqlHelper.ExecuteProcedure("spDepoWiseStock", sqlParameters).Tables[0];
                this.Visible = true;
                dgDepotStock.AutoGenerateColumns = false;
                col_DS_Batch.Visible = GlobalFunctions.blnBatch;
                col_DS_Stock.DefaultCellStyle.Format = sQtyFormat;
                dgDepotStock.DataSource = null;
                dgDepotStock.DataSource = dtDepoStock;
                dgDepotStock.CurrentCell = null;
                lblCaption.Text = lblCaption.Tag + " - " + productName;
            }
        }
    }
}
