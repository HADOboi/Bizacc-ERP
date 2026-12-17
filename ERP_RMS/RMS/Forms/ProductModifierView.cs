using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS;
using RMS.Controls;
using System.Data.SqlClient;
namespace RMS.Forms
{
    public partial class ProductModifierView : Form
    {
        public ProductModifierView()
        {
            InitializeComponent();
          
        }
        private void PopulateModifiers()
        {
            if (txtproduct.Tag == null || txtproduct.Tag.ToString() == "") { return; }
            string sql = "select ModifierName from TB_RMS_ProductModifiers where FK_ProductID=" + txtproduct.Tag.ToString().ToInt32();
            DataTable dtModifiers = new DataTable();
           dtModifiers= DbHelper.FillData(sql);
            dgdetails.DataSource = null;
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = dtModifiers;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnFindProduct_Click(object sender, EventArgs e)
        {
            string sql = @"select id,Name from TB_ADM_Product where Status=1 and MenuItem=1  order by Name asc";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtproduct.Text = frm.sSelectedName;
                txtproduct.Tag = frm.iSelectedID;
                PopulateModifiers();
                txtmodifier.Focus();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtproduct.Text.Trim() == "") { AnimatedMsgBox.Show("Product can't be blank!"); txtproduct.Focus(); return; }
                if (txtmodifier.Text.Trim() == "") { AnimatedMsgBox.Show("Modifier can't be blank!"); txtmodifier.Focus(); return; }

                string sql = @"insert into TB_RMS_ProductModifiers(FK_ProductID,ModifierName)
                        values(" + txtproduct.Tag.ToString().ToInt32() + ",'" + txtmodifier.Text + "' ) ";
                DbHelper.ExecuteNonQuery(sql);
                PopulateModifiers();
                txtmodifier.Text = "";
                txtmodifier.Focus();
            }
            catch (Exception ex)
            {
                AnimatedMsgBox.Show(ex.Message);
            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgdetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (dgdetails.CurrentRow == null) { return; }
                if (dgdetails.CurrentRow.DataBoundItem == null) { return; }
                DataRowView dv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
                if (dv.Row != null)
                {
                    string sql = "delete from TB_RMS_ProductModifiers where FK_ProductID=" + txtproduct.Tag.ToString().ToInt32();
                    sql += " and  ModifierName='" + dv.Row["ModifierName"].ToString() + "'";
                    DbHelper.ExecuteNonQuery(sql);
                    PopulateModifiers();
                    txtmodifier.Focus();
                }
            }
        }

        private void txtmodifier_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnAdd_Click(sender, e);
            }
        }

        private void ProductModifierView_Load(object sender, EventArgs e)
        {
            txtmodifier.Focus();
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
