using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class GroupPrinterMappingView : Form
    {
        DataTable dtGroupMapping;
        public GroupPrinterMappingView()
        {
            InitializeComponent();
            
        }
        private void ClearAll()
        {
            txtprintername.Text = "";
            txtprintername.Tag = "";
            txtgroupName.Text = "";
            txtgroupName.Tag = "";
            txtprintername2.Text = "";
            txtprintername2.Tag = "";

        }
        private void PopulateAllGroups()
        {
            string sql = @"select id, Name ,PrinterName,PrinterName2 from TB_ADM_ProductGroup order by Name asc ";
            dtGroupMapping = new DataTable();
            dtGroupMapping = DbHelper.FillData(sql);
            dgdetails.DataSource = null;
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = dtGroupMapping;
        }
        private void btnFindGroup_Click(object sender, EventArgs e)
        {
            string sql = @"select id, Name from TB_ADM_ProductGroup order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtgroupName.Text = frm.sSelectedName;
                txtgroupName.Tag = frm.iSelectedID.ToString();
            }
        }

        private void btnFindPrinter_Click(object sender, EventArgs e)
        {
            DataTable Dt = new DataTable();
            DataColumn dcID = new DataColumn("Id");
            DataColumn dcName = new DataColumn("Name");
            Dt.Columns.Add(dcID); Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["Id"] = printer;
                newRow["Name"] = printer;
                Dt.Rows.Add(newRow);
            }
            CommonSearchView frm = new CommonSearchView("","Printer Name", Dt);
            if (frm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtprintername.Tag = frm.sSelectedName;
                txtprintername.Text = frm.sSelectedName;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(txtgroupName.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Group name must be selected!");
                txtgroupName.Focus();
                return;
            }
            
            string sql = @"Update TB_ADM_ProductGroup set PrinterName='" + txtprintername.Text + "',PrinterName2='"  + txtprintername2.Text + @"'
                where id=" + txtgroupName.Tag.ToString().ToInt32();
            DbHelper.ExecuteNonQuery(sql);
            AnimatedMsgBox.Show("Updated...");
            ClearAll();
            PopulateAllGroups();
        }

        private void GroupPrinterMappingView_Load(object sender, EventArgs e)
        {
            ClearAll();
            PopulateAllGroups();
        }

        private void btnClearGroup_Click(object sender, EventArgs e)
        {
            txtgroupName.Tag = "";
            txtgroupName.Text = "";

        }

        private void btnClearPrinter_Click(object sender, EventArgs e)
        {
            txtprintername.Text = "";
            txtprintername.Tag = "";

        }

        private void dgdetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgdetails.CurrentRow == null) { return; }
            if (dgdetails.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
            if(dv!=null)
            {
                txtgroupName.Text= dv.Row["Name"].ToString();
                txtgroupName.Tag = dv.Row["id"].ToString();
                txtprintername.Text = dv.Row["PrinterName"].ToString();
                txtprintername.Tag = dv.Row["PrinterName"].ToString();
                txtprintername2.Text = dv.Row["PrinterName2"].ToString();
                txtprintername2.Tag = dv.Row["PrinterName2"].ToString();
            }
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void btnFindPrinter2_Click(object sender, EventArgs e)
        {
            DataTable Dt = new DataTable();
            DataColumn dcID = new DataColumn("Id");
            DataColumn dcName = new DataColumn("Name");
            Dt.Columns.Add(dcID); Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["Id"] = printer;
                newRow["Name"] = printer;
                Dt.Rows.Add(newRow);
            }
            CommonSearchView frm = new CommonSearchView("", "Printer Name", Dt);
            if (frm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtprintername2.Tag = frm.sSelectedName;
                txtprintername2.Text = frm.sSelectedName;
            }
        }

        private void btnClearPrinter2_Click(object sender, EventArgs e)
        {
            txtprintername2.Text = "";
            txtprintername2.Tag = "";
        }
    }
}
