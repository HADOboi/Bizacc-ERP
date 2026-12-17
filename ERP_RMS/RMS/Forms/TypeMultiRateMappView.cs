using RMS.Controls;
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
    public partial class TypeMultiRateMappView : Form
    {
        public TypeMultiRateMappView()
        {
            InitializeComponent();
        }
        private void PopulateAllMultiRate()
        {
            string sql = @"select mul.id,mul.RateName,mul.FK_KOTType,isnull(mv.Name,'') as KOTType from TB_ADM_MultiRate mul
                left join TB_ADM_MasterValue mv on mv.FK_MasterTypeID = 1085 and mv.id = mul.FK_KOTType
                 order by RateName asc  ";
            DataTable dtMultiRates = new DataTable();
            dtMultiRates= DbHelper.FillData(sql);
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = null;
            dgdetails.DataSource = dtMultiRates.DefaultView;
        }
        private void ClearAll()
        {
            txtkottype.Tag = "";
            txtkottype.Text = "";
            txtmultirate.Tag = "";
            txtmultirate.Text = "";
        }
        private void btnkottype_Click(object sender, EventArgs e)
        {
            string sql = @"select id, Name from TB_ADM_MasterValue where FK_MasterTypeID=" + (int)ENMasterTypeT4.KOTType + " order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtkottype.Text = frm.sSelectedName;
                txtkottype.Tag = frm.iSelectedID.ToString();
            }
        }

        private void btnMultirate_Click(object sender, EventArgs e)
        {
            //string sql = @"select select id,RateName from TB_ADM_MultiRate order by RateName asc ";
            //DataTable dt = new DataTable();
            //dt = DbHelper.FillData(sql);
            //CommonSearchView frm = new CommonSearchView("", "RateName", dt);
            //if (frm.ShowDialog() == DialogResult.OK)
            //{
            //    txtmultirate.Text = frm.sSelectedName;
            //    txtmultirate.Tag = frm.iSelectedID.ToString();
            //}

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtmultirate.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("MultiRate must be selected!");
                txtmultirate.Focus();
                return;
            }
            string sql = "";
            if (txtkottype.Text.Trim() == "")
            {
                sql = @"Update TB_ADM_MultiRate set FK_KOTType=null where id=" + txtmultirate.Tag.ToString().ToInt32();
                DbHelper.ExecuteNonQuery(sql);
            }
            else
            {
                sql = "select count(*) from TB_ADM_MultiRate where FK_KOTType=" + txtkottype.Tag.ToString().ToInt32() + " and id<>" + txtmultirate.Tag.ToString().ToInt32();
                string sResult = DbHelper.ExecuteScalar2(sql);
                if(sResult.ToInt32()!=0)
                {
                    AnimatedMsgBox.Show("You can't same kot type to multiple multirate!");
                    return;
                }
                sql = @"Update TB_ADM_MultiRate set FK_KOTType=" + txtkottype.Tag.ToString().ToInt32() + " where id=" + txtmultirate.Tag.ToString().ToInt32();
                DbHelper.ExecuteNonQuery(sql);
            }
            AnimatedMsgBox.Show("Updated...");
            ClearAll();
            PopulateAllMultiRate();
        }

        private void TypeMultiRateMappView_Load(object sender, EventArgs e)
        {
            PopulateAllMultiRate();
            ClearAll();
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void dgdetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgdetails.CurrentRow == null) { return; }
            if (dgdetails.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                txtkottype.Text = dv.Row["KOTType"].ToString();
                txtkottype.Tag = dv.Row["FK_KOTType"].ToString();
                txtmultirate.Text = dv.Row["RateName"].ToString();
                txtmultirate.Tag = dv.Row["id"].ToString();
            }
        }

        private void btnClearMultirate_Click(object sender, EventArgs e)
        {
            txtmultirate.Text = "";
            txtmultirate.Tag = "";
        }

        private void btnclearkottype_Click(object sender, EventArgs e)
        {
            txtkottype.Text = "";
            txtkottype.Tag = "";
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
