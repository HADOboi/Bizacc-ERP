using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
namespace atACC.ADM.Tools
{
    public partial class UserBranchMappingView : FormBase
    {
        #region Private Variable
        List<LoginUser> entLoginUsers;
        atACCContextEntities db;
        SqlHelper _sqlhelper;
        CommonLibClasses objLib;
        DataTable dtUserBranch;
        #endregion
        #region Construcotr
        public UserBranchMappingView()
        {
            InitializeComponent();
          
        }
        #endregion
        #region Private Methods
        private void PopulateCombos()
        {
            entLoginUsers = db.LoginUsers.Where(x => x.FK_RoleID != (int)ENUserRole.Administrators && x.FK_RoleID != (int)ENUserRole.PowerUsers).OrderBy(x => x.UserName).ToList();
            objLib.fnFillCombo(ref cmbuser, entLoginUsers, "UserName", "id");
            if(entLoginUsers.Count == 0)
            {
                atMessageBox.Show("No user found.");
                Close();
            }
        }
        private void FillData()
        {
            if (cmbuser.SelectedValue == null) { return; }
            int iUserID = cmbuser.SelectedValue.ToString().ToInt32();
            string sql = @"select br.id,mapp.FK_UserID
                ,br.Code,br.Name,case when mapp.id is null then 0 else 1 end as sel
                from TB_ADM_Branch br
                left join TB_ADM_UserBranchMapping mapp on br.id=mapp.FK_BranchID and mapp.FK_UserID=" + iUserID;
            sql += " where br.FK_BranchType in(" + (int)ENMVBranchType.HeadOffice + "," + (int)ENMVBranchType.LocalBranch + ")";
            sql += " order by br.Name asc ";
            dtUserBranch = _sqlhelper.FillData(sql);

        }
        private void BindGrid()
        {
            dgUserBranch.AutoGenerateColumns = false;
            dgUserBranch.DataSource = dtUserBranch.DefaultView;
        }
        #endregion

        private void UserBranchMappingView_Load(object sender, EventArgs e)
        {
            db = atContext.CreateContext();
            _sqlhelper = new SqlHelper();
            objLib = new CommonLibClasses();
            PopulateCombos();
            FillData();
            BindGrid();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cmbuser.SelectedValue == null)
            {
                errPrvdr.SetError(cmbuser, "User Must be selected!");
                cmbuser.Focus();
                return;
            }
            int iuserid = cmbuser.SelectedValue.ToString().ToInt32();
            List<DataRow> selectedRows = dtUserBranch.AsEnumerable().Where(x => x["sel"].ToString() == "1").ToList();
            string sql = "delete from TB_ADM_UserBranchMapping where FK_UserID=" + iuserid;
            _sqlhelper.ExecuteNonQuery(sql);
            foreach (DataRow drow in selectedRows)
            {
                sql = @"insert into TB_ADM_UserBranchMapping(FK_UserID, FK_BranchID)
                        values(" + iuserid + "," + drow["id"].ToString().ToInt32() + ")";

                _sqlhelper.ExecuteNonQuery(sql);
            }

            MessageBox.Show("User Branch Mapping Saved!");
        }
        private void SelectAll(bool blnSelect)
        {
            foreach (DataRow drow in dtUserBranch.DefaultView.Table.Rows)
            {
                drow["sel"] = blnSelect ? "1" : "0";
            }
            dgUserBranch.Refresh();

        }
        private void cmbuser_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillData();
            BindGrid();
        }

        private void chkall_CheckedChanged(object sender, EventArgs e)
        {
            SelectAll(chkall.Checked);
        }

        private void atPanel2_Paint(object sender, PaintEventArgs e)
        {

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
    }
}
