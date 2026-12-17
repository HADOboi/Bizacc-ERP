using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using System.Data.SqlClient;
using atACCORM;

namespace atACC.ADM.Tools
{
    public partial class BatchExpiryView : UserControl
    {
        public string m_NumberFormat;
        public bool IsEmpty { get; set; }
        public DataTable DataSource { get; set; }
        public BatchExpiryView()
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            colstock.DefaultCellStyle.Format = m_NumberFormat;
            foreach (DataGridViewColumn col in dgDetails.Columns)
            {
                col.HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
            }
        }
        public void fnPopulateBatchExpiry()
        {
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("NoofDays ", GlobalFunctions.iBatchExpiryDays));
            sqlParameters.Add(new SqlParameter("BranchID ", GlobalFunctions.LoginLocationID));
            ds = _sqlhelper.ExecuteProcedure("SPBatchReminder", sqlParameters);
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = DataSource = ds.Tables[0];
            IsEmpty = dgDetails.Rows.Count == 0;
        }

        private void BatchExpiryView_Load(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }
    }
}
