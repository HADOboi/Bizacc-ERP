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
    public partial class PasswordView : Form
    {
        string susername;
        int iUserID;
        public PasswordView(int _iuserid, string _username)
        {
            InitializeComponent();
            susername = _username;
            iUserID = _iuserid;
            lbluser.Text = _username;
            txtfinancialperiod.Tag = Properties.Settings.Default.LastFiscalPeriodID;
            txtfinancialperiod.Text = Common.getFinancialPeriodNameFromID(txtfinancialperiod.Tag.ToString().ToInt32());
            txtbranch.Tag = Properties.Settings.Default.LastBranchID;
            txtbranch.Text = Common.getBranchNameFromID(txtbranch.Tag.ToString().ToInt32());
            txtpassword.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtpassword.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Password can't be blank!");
                txtpassword.Focus();
                return;
            }
            if(txtfinancialperiod.Text=="")
            {
                AnimatedMsgBox.Show("Financial period must be selected!");
                txtpassword.Focus();
                return;
            }
            if(txtbranch.Text=="")
            {
                AnimatedMsgBox.Show("Branch must be selected!");
                txtpassword.Focus();
                return;
            }
            string sql = "select password from TB_ADM_LoginUser where id=" + iUserID;
            string sActualPassword= DbHelper.ExecuteScalar2(sql);
            if(sActualPassword.ToLower()==txtpassword.Text.ToLower())
            {
                Common.iCurrentBranchID = txtbranch.Tag.ToString().ToInt32();
                Common.iCurrentFinancialPeriodID = txtfinancialperiod.Tag.ToString().ToInt32();
                Common.sCurrentBranchName = txtbranch.Text;
                Common.sCurrentFinancialPeriodName = txtfinancialperiod.Text;
                Properties.Settings.Default.LastFiscalPeriodID = Common.iCurrentFinancialPeriodID;
                Properties.Settings.Default.LastBranchID = Common.iCurrentBranchID;
                Properties.Settings.Default.Save();
                
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                AnimatedMsgBox.Show("Invalid Password!");
                this.DialogResult = DialogResult.Cancel;
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }

        private void btnfinancialperiodsearch_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_FinanPeriod order by id desc ";
            DataTable dt = new DataTable();
            dt= DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name",dt);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                txtfinancialperiod.Text = frm.sSelectedName;
                txtfinancialperiod.Tag = frm.iSelectedID;
            }
            txtpassword.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnbranchsearch_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name,Code from TB_ADM_Branch where FK_BranchType!=" + (int)ENMVBranchType.Depot  + " order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("Code", "Branch Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtbranch.Text = frm.sSelectedName;
                txtbranch.Tag = frm.iSelectedID;
            }
            txtpassword.Focus();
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
