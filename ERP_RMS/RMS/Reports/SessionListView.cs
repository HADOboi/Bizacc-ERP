using RMS.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Forms;
using RMS;
using RMS.Controls;
namespace RMS.Reports
{
    public partial class SessionListView : Form
    {
        public SessionListView()
        {
            InitializeComponent();
        }
        public int SelectedSessionID { get; set; }
        public int SelectedUserID { get; set; }
        private void PopulateSessions()
        {
            if (btnUser.Tag == null) { return; }
            string sql = @"select sm.id
            ,sm.FK_LoginUserID
            ,usr.UserName
            ,sm.DateFrom
            ,sm.DateTo
            ,mv.Name as SStatus
            ,isnull(closeby.UserName,'') as ClosedBy
             from TB_ADM_Session sm
            inner join TB_ADM_LoginUser usr on sm.FK_LoginUserID=usr.id
            left join TB_ADM_MasterValue mv on mv.id=sm.FK_MVStatus
            left join TB_ADM_LoginUser closeby on closeby.id=sm.FK_ClosedBy
            where sm.FK_LoginUserID=" + btnUser.Tag.ToString().ToInt32();
            DataTable dtSessions = new DataTable();
            dtSessions = DbHelper.FillData(sql);
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = null;
            dgdetails.DataSource = dtSessions;
        }
        private void btnUser_Click(object sender, EventArgs e)
        {
            string sql = "select id,UserName as Name from TB_ADM_LOGINUSER where id not in(" + (int)ENLoginUser.Administrator + "," + (int)ENLoginUser.PowerUser + ") order by id asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnUser.Text = frm.sSelectedName;
                btnUser.Tag = frm.iSelectedID;
                PopulateSessions();
            }
        }

        private void btnok_Click(object sender, EventArgs e)
        {
            if (dgdetails.CurrentRow == null)
            {
                AnimatedMsgBox.Show("Please select session!");
                return;
            }
            DataRowView drowv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
            if (drowv == null)
            {
                AnimatedMsgBox.Show("Please select session!");
                return;
            }
            SelectedSessionID = drowv.Row["id"].ToString().ToInt32();
            SelectedUserID = drowv.Row["FK_LoginUserID"].ToString().ToInt32();
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SelectedSessionID = 0;
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgdetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            btnok_Click(sender, e);
        }
    }
}
