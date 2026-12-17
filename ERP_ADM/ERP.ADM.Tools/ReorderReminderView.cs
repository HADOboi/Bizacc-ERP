using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCORM;
using System.Data.SqlClient;
using atACC.CommonMessages;
using atACC.CommonExtensions;

namespace atACC.ADM.Tools
{
    public partial class ReorderReminderView : UserControl
    {
        public string m_NumberFormat;
        bool _onLoad = true;
        public ReorderReminderView()
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            foreach (DataGridViewColumn col in dgDetails.Columns)
            {
                col.HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
            }
            colMaximum.DefaultCellStyle.Format = colMinimum.DefaultCellStyle.Format =
                colReorder.DefaultCellStyle.Format = colstock.DefaultCellStyle.Format = m_NumberFormat;
            colUnit.Visible = GlobalFunctions.blnUnit;
            colBatch.Visible = GlobalFunctions.blnBatch;
            PopulateCombo();
            _onLoad = false;
        }
        private void PopulateCombo()
        {

            atACCContextEntities db = atContext.CreateContext();
            cmbGroup.DataSource = db.ProductGroups.OrderBy(x => x.Name).ToList();
            cmbGroup.DisplayMember = "Name";
            cmbGroup.ValueMember = "id";
            cmbGroup.SelectedValue = 1;
        }
        public void fnPopulateReorder()
        {
            DataSet ds;
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("Asondate", DateTime.Now),
                        
                        new SqlParameter("Depot", '0'),
                        new SqlParameter("Branch", GlobalFunctions.LoginLocationID),
                        new SqlParameter("Batch",'1'),
                        new SqlParameter("GroupID",cmbGroup.SelectedValue.ToInt32())
                    };
            ds = _sqlhelper.ExecuteProcedure("SPReorderReminder", sqlParameters);

            dgDetails.AutoGenerateColumns = false;
            ds.Tables[0].Columns.Add("slno");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ds.Tables[0].Rows[i]["slno"] = i + 1;
            }
            dgDetails.DataSource = ds.Tables[0];

        }

        private void cmbGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                fnPopulateReorder();
            }
        }
    }
}
