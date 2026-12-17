using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS.Controls
{
    public partial class ServiceProvidersView : Form
    {
        DataTable dtParty;
        public ServiceProvidersView()
        {
            InitializeComponent();
            PopulateServiceProviders();
            txtsearch.Focus();
        }
        private void PopulateServiceProviders()
        {
            string sql = @"select id,FK_Account,Code,Name,isnull(ServiceProvider,0) as ServiceProvider  from TB_ADM_Party 
            order by Name asc";
            dtParty = DbHelper.FillData(sql);
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = dtParty.DefaultView;
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            dtParty.DefaultView.RowFilter = "(Name like '%" + txtsearch.Text + "%' or Code Like '%" + txtsearch.Text + "%')";

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string sql = "";
            foreach(DataRow drow in dtParty.Rows)
            {
                if (drow.RowState == DataRowState.Modified)
                {
                    sql = "update TB_ADM_Party set ServiceProvider=" + (drow["ServiceProvider"].ToString() == "True" ? 1 : 0)
                        + " where id=" + drow["id"].ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql);
                }
            }
            AnimatedMsgBox.Show("Updated....");
            this.DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
