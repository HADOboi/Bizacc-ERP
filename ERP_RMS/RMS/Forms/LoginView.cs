using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class LoginView : Form
    {
        public LoginView()
        {
            InitializeComponent();
        }
        public int iSelectedUserID { get; set; }
        public string selectedUserName { get; set; }
        private void PopulateUsers()
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                string sql = "select id,UserName,isnull(FK_EmployeeID,0) as FK_EmployeeID from TB_ADM_LOGINUSER where status=1 and id<>2 order by id asc ";
                SqlDataAdapter dad = new SqlDataAdapter(sql, conn);
                DataTable dtUsers = new DataTable();
                dad.Fill(dtUsers);
                flwUsers.Controls.Clear();
                foreach (DataRow drow in dtUsers.Rows)
                {
                    POSButtonTouch btn = new POSButtonTouch();
                    btn.Text = drow["UserName"].ToString();
                    btn.Size = new Size(Properties.Settings.Default.WaiterWidth, Properties.Settings.Default.WaiterHeight);
                    btn.ForeColor = Properties.Settings.Default.WaiterForeColor;
                    btn.Cursor = Cursors.Hand;
                    btn.RoundedRadius = 0;
                    btn.BackColor = Properties.Settings.Default.WaiterBackColor;
                    btn.Margin = new Padding(15, 15, 0, 0);
                    btn.Font = Properties.Settings.Default.WaiterFont;
                    btn.lblproduct.Font = Properties.Settings.Default.WaiterFont;
                    btn.Tag = drow["id"].ToString();
                    int _empid = drow["FK_EmployeeID"].ToString().ToInt32();

                    sql = "select EmployeeImage from TB_ADM_EmployeeDTL where FK_EmployeeID=" + _empid;
                    object objImg = DbHelper.ExecuteScalar(sql);

                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btn.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btn.picimg.BackgroundImage = null;
                    }
                    btn.Clicked += (sndd, ee) =>
                    {
                        iSelectedUserID = btn.Tag.ToString().ToInt32();
                        selectedUserName = btn.Text;
                        PasswordView frm = new PasswordView(iSelectedUserID, selectedUserName);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            this.DialogResult = DialogResult.OK;
                        }
                    };
                    flwUsers.Controls.Add(btn);

                }
                flwUsers.Refresh();

                
            }
        }
        private void LoginView_Load(object sender, EventArgs e)
        {
            PopulateUsers();
            txtfinancialperiod.Tag = Properties.Settings.Default.LastFiscalPeriodID;
            txtfinancialperiod.Text = Common.getFinancialPeriodNameFromID(txtfinancialperiod.Tag.ToString().ToInt32());
            txtbranch.Tag = Properties.Settings.Default.LastBranchID;
            txtbranch.Text = Common.getBranchNameFromID(txtbranch.Tag.ToString().ToInt32());
            txtpinnumber.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtpinnumber.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("Pin Number can't be blank!");
                txtpinnumber.Focus();
                return;
            }
            if (txtfinancialperiod.Text == "")
            {
                AnimatedMsgBox.Show("Financial period must be selected!");
                txtpinnumber.Focus();
                return;
            }
            if (txtbranch.Text == "")
            {
                AnimatedMsgBox.Show("Branch must be selected!");
                txtpinnumber.Focus();
                return;
            }
            if(txtpinnumber.Text.ToString().ToDecimal()==0)
            {
                AnimatedMsgBox.Show("Invalid Pin Number!");
                txtpinnumber.Focus();
                return;

            }

            string sql = @" select id,UserName from TB_ADM_LoginUser where status=1 and PINNumber = '" + txtpinnumber.Text.Trim() + "'";
            DataTable dtUser = new DataTable();
            dtUser= DbHelper.FillData(sql);
            if (dtUser.Rows.Count > 0)
            {

                iSelectedUserID = dtUser.Rows[0]["id"].ToString().ToInt32();
                selectedUserName = dtUser.Rows[0]["UserName"].ToString();
                Common.iCurrentBranchID = txtbranch.Tag.ToString().ToInt32();
                Common.iCurrentFinancialPeriodID = txtfinancialperiod.Tag.ToString().ToInt32();
                Common.sCurrentBranchName = txtbranch.Text;
                Common.sCurrentFinancialPeriodName = txtfinancialperiod.Text;
                Properties.Settings.Default.LastFiscalPeriodID = Common.iCurrentFinancialPeriodID;
                Properties.Settings.Default.LastBranchID = Common.iCurrentBranchID;
                Properties.Settings.Default.Save();
                Common.LoadUserSetting();
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                AnimatedMsgBox.Show("Invalid Pin Number!");
                txtpinnumber.Focus();
            }


        }

        private void btnfinancialperiodsearch_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_FinanPeriod order by id desc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtfinancialperiod.Text = frm.sSelectedName;
                txtfinancialperiod.Tag = frm.iSelectedID;
            }
            txtpinnumber.Focus();
        }

        private void btnbranchsearch_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name,Code from TB_ADM_Branch where FK_BranchType!=" + (int)ENMVBranchType.Depot + " order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("Code", "Branch Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtbranch.Text = frm.sSelectedName;
                txtbranch.Tag = frm.iSelectedID;
            }
            txtpinnumber.Focus();
        }

        private void txtpinnumber_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
