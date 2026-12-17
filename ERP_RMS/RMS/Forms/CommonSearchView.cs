using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class CommonSearchView : Form
    {
        public int iSelectedID { get; set; }
        public string sSelectedName { get; set; }
        public CommonSearchView(string col1Text,string col2Text,DataTable dt)
        {
            InitializeComponent();
            if(col1Text=="")
            {
                colcode.Visible = false;
            }
            colcode.HeaderText = col1Text;
            colName.HeaderText = col2Text;
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = dt;

        }
        private void SelectData()
        {
            if (dgdetails.CurrentRow == null) { return; }
            if (dgdetails.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv=(DataRowView)dgdetails.CurrentRow.DataBoundItem;
            if(dv!=null)
            {
                iSelectedID= dv.Row[0].ToString().ToInt32();
                sSelectedName= dv.Row[1].ToString();
                this.DialogResult = DialogResult.OK;
            }
        }
        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            DataTable Dt = dgdetails.DataSource as DataTable;
            Dt.DefaultView.RowFilter = " Name like '%" + txtsearch.Text.Trim().Replace(",", ",,").Replace("'", "''") + "%'";
        }

        private void dgdetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectData();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SelectData();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtsearch_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                SelectData();
                e.Handled = true;
            }
            else if(e.KeyCode==Keys.Up)
            {
                if(dgdetails.CurrentRow.Index>0)
                {
                    dgdetails.CurrentCell = dgdetails.Rows[dgdetails.CurrentRow.Index - 1].Cells[0];
                }
            }
            else if(e.KeyCode==Keys.Down)
            {
                if (dgdetails.CurrentRow.Index < dgdetails.Rows.Count-1)
                {
                    dgdetails.CurrentCell = dgdetails.Rows[dgdetails.CurrentRow.Index + 1].Cells[0];
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void CommonSearchView_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }
    }
}
