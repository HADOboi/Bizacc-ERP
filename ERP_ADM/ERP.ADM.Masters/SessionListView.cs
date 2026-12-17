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
using System.Text.RegularExpressions;
namespace atACC.ADM.Masters
{
    public partial class SessionListView : FormBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<LoginUser> entLoginUsers;
        public int SelectedSessionID { get; set; }
        public int SelectedUserID { get; set; }
        #endregion

        #region Form Events
        public SessionListView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
           LoginUser _loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (_loginUser.FK_RoleID == (int)ENUserRole.Administrators)
            {
                entLoginUsers = db.LoginUsers
                    .Where(x => x.FK_RoleID != (int)ENUserRole.PowerUsers)
                    .OrderBy(x => x.UserName).ToList();
            }
            else if (_loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
            {
                entLoginUsers = db.LoginUsers
                    .OrderBy(x => x.UserName).ToList();
            }
            else
            {
                entLoginUsers = db.LoginUsers
                    .Where(x => (x.FK_RoleID != (int)ENUserRole.PowerUsers)
                        && (x.FK_RoleID != (int)ENUserRole.Administrators)
                        && (x.FK_RoleID != (int)ENUserRole.BuiltinAdmin))
                    .OrderBy(x => x.UserName).ToList();
            }
            cmbUser.DisplayMember = "UserName";
            cmbUser.ValueMember = "id";
            cmbUser.DataSource = entLoginUsers;

        }
        private void fnPopulateSessions()
        {
            int iUserID=cmbUser.SelectedValue.ToInt32();
            var _session = (from sm in db.Sessions.Where(x => x.FK_LoginUserID == iUserID)
                            join usr in db.LoginUsers on
                            sm.FK_LoginUserID equals usr.id
                            select new SessionClass
                            {
                                Id=sm.id,
                                UserID=(int)sm.FK_LoginUserID,
                                UserName=usr.UserName,
                                DtDateFrom=sm.DateFrom,
                                DtDateTo=sm.DateTo,
                                SStatus=db.MasterValues.Where(x=>x.id==sm.FK_MVStatus).FirstOrDefault().Name,
                                ClosedBy = sm.FK_ClosedBy==null?"":db.LoginUsers.Where(x => x.id == sm.FK_ClosedBy).FirstOrDefault().UserName
                            }
                         ).ToList();
            dgSessions.AutoGenerateColumns = false;
            dgSessions.DataSource = null;
            dgSessions.DataSource = _session;
        }
        private void pnlButtons_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            fnPopulateSessions();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dgSessions.CurrentRow == null)
            {
                atMessageBox.Show(MessageKeys.MsgSessionMustBeChosen);
                return;
            }
            SessionClass _sessionclass=(SessionClass)dgSessions.CurrentRow.DataBoundItem;
            if (_sessionclass == null)
            {
                atMessageBox.Show(MessageKeys.MsgSessionMustBeChosen);
                return;
            }
            SelectedSessionID = _sessionclass.Id;
            SelectedUserID = _sessionclass.UserID;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SelectedSessionID = 0;
            this.DialogResult = DialogResult.Cancel;
        }

        private void dgSessions_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgSessions_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

        }

        private void dgSessions_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            btnOK_Click(sender, e);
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
        #endregion
    }
}
