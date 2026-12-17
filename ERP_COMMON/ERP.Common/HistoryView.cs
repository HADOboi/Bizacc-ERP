using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
// using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common.Classes;
using System.Data.SqlClient;
using atACCORM;

namespace atACC.Common
{
    public partial class HistoryView : FormBase
    {
        string sHistoryTable;
        int transactionID;
        DataTable dtHistory;
        public HistoryView(string _sHistoryTable,int _transactionID)
        {
            InitializeComponent();
            sHistoryTable = _sHistoryTable;
            transactionID = _transactionID;
            Populate();
        }
        private void Populate()
        {
            string sql = "";
            SqlHelper sqlhelper = new SqlHelper();
            dtHistory = new DataTable();
            using (SqlConnection conn = new SqlConnection(sqlhelper.getConnectionString()))
            {
                conn.Open();
                try
                {
                    string sActions = "",sUserCriteria="";
                    if (chkAdd.Checked) { sActions += ",'A'"; }
                    if (chkUpdate.Checked) { sActions += ",'U'"; }
                    if (chkDelete.Checked) { sActions += ",'D'"; }
                    if (sActions != "") { sActions= sActions.Remove(0, 1); }
                    if (chkAll.Checked)
                    {
                        sUserCriteria = "";
                    }
                    else
                    {
                        if (cmbUser.SelectedValue.ToString() == "") { errPrvdr.SetError(cmbUser, "User Must be Selected!"); return; }
                        sUserCriteria = " and LoginUserID=" + sUserCriteria;
                    }

                    sql = "select * from " + sHistoryTable + " where TransactionID=" + transactionID ;
                    sql += " and cAction in(" + sActions + ")" + sUserCriteria;

                    sql+=" order by id desc ";
                    SqlDataAdapter dad = new SqlDataAdapter(sql, conn);
                    dad.Fill(dtHistory);
                    dgHistory.DataSource = null;
                    dgHistory.DataSource = dtHistory;
                }
                catch (Exception ex)
                {
                    throw ex;
                   
                }

            }
        }
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            cmbUser.Enabled = !chkAdd.Checked;
        }

        private void chkAdd_CheckedChanged(object sender, EventArgs e)
        {
            Populate();
        }

        private void chkUpdate_CheckedChanged(object sender, EventArgs e)
        {
            Populate();
        }

        private void chkDelete_CheckedChanged(object sender, EventArgs e)
        {
            Populate();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Populate();
        }

        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            Populate();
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if(dgHistory.CurrentRow != null)
            {
                DataRowView dv = dgHistory.CurrentRow.DataBoundItem as DataRowView;
                if (dv != null && dv.Row.Table.Columns.Contains("FK_SalesType"))
                {
                    DateTime logDate = Convert.ToDateTime(dv.Row["CreatedDate"]);
                    int salesTypeID = Convert.ToInt32(dv.Row["FK_SalesType"]);
                    PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                    if (printInvoice.PrintOut("Sales Invoice", transactionID, salesTypeID, GlobalFunctions.blnPrintPreview, "", 0, "", logDate))
                    {                        
                    }
                }
            }
        }
    }
}
