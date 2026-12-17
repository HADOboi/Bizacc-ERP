using atACC.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.ADM.Tools
{
    public partial class ServiceContractReminderView : UserControl
    {
        public ServiceContractReminderView()
        {
            InitializeComponent();

            foreach (DataGridViewColumn col in dgDetails.Columns)
            {
                col.HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
            }
        }

        public void fnPopulateServiceContractReminder()
        {
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("@FromDate", DateTime.Now.Date));
            sqlParameters.Add(new SqlParameter("@ToDate", DateTime.Now.Date.AddMonths(3)));
            ds = _sqlhelper.ExecuteProcedure("SPServiceContractReport", sqlParameters);
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
            
        }

        private void AMCReminderView_Load(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }
    }
}
