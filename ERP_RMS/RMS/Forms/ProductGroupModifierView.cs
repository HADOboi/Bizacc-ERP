using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace RMS.Forms
{
    public partial class ProductGroupModifierView : Form
    {
        public ProductGroupModifierView()
        {
            InitializeComponent();
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnFindProductgroup_Click(object sender, EventArgs e)
        {
            string sql = @"select id,Name from TB_ADM_ProductGroup  order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtproductgroup.Text = frm.sSelectedName;
                txtproductgroup.Tag = frm.iSelectedID;
                txtmodifier.Focus();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtproductgroup.Tag==null)
            {
                MessageBox.Show("Product group must be selected!");
                return;
            }
            if (string.IsNullOrEmpty(txtproductgroup.Text))
            {
                MessageBox.Show("Product group must be selected!");
                return;
            }
            if (string.IsNullOrEmpty(txtmodifier.Text))
            {
                MessageBox.Show("Modifier name must be entered!");
                return;
            }
            int iGroupID = txtproductgroup.Tag.ToString().ToInt32();
            using(SqlConnection conn=new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    string sql = @"delete from  TB_RMS_ProductModifiers where FK_ProductID
                    in(select id from TB_ADM_Product where FK_ProductGroupID=" + iGroupID +  @")
                    and ModifierName='" + txtmodifier.Text + "'";
                    DbHelper.ExecuteNonQuery(sql, _trans);

                    sql = @"insert into TB_RMS_ProductModifiers(FK_ProductID,ModifierName)
                    select id,'" + txtmodifier.Text + "' as modifiers from TB_ADM_Product WHERE FK_ProductGroupID=" + iGroupID;
                    DbHelper.ExecuteNonQuery(sql, _trans);

                    _trans.Commit();
                    MessageBox.Show("Modifier added!");
                }
                catch(Exception ex)
                {
                    _trans.Rollback();
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}
