using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using atACCORM;
using atACC.CommonExtensions;

namespace atACC.ADM.Tools
{
    public partial class AdminVerificationView : FormBase
    {
        #region Private Variables
        atACCContextEntities db;

        #endregion

        #region Public Properties
        public bool blnSuccess { get; set; }
        #endregion

        #region Private Events
        public AdminVerificationView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            blnSuccess = false;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtUserName.Text.Trim()=="")
            {
                errPrvdr.SetError(txtUserName, MessageKeys.MsgUsernameMustBeEntered);
                txtUserName.Focus();
                return;
            }
            if (txtPassword.Text.Trim() == "") 
            {
                errPrvdr.SetError(txtPassword, MessageKeys.MsgPasswordMustBeEntered);
                txtPassword.Focus();
                return;
            }
            LoginUser user = db.LoginUsers.Where(x => (x.FK_RoleID==(int)ENUserRole.Administrators
                || x.FK_RoleID ==(int)ENUserRole.BuiltinAdmin || x.FK_RoleID==(int)ENUserRole.PowerUsers
                || x.issupervisor==true
                ) && x.UserName.ToUpper()==txtUserName.Text.ToUpper()
                ).FirstOrDefault();
            if (user != null)
            {
                if (PasswordEncryption.Decrypt(user.Password).ToUpper() == txtPassword.Text.ToUpper())
                {
                    blnSuccess = true;
                }
                else
                {
                    blnSuccess = false;
                    atMessageBox.Show(MessageKeys.MsgAdminVerificationFailed);
                }
            }
            else
            {
                atMessageBox.Show(MessageKeys.MsgAdminVerificationFailed);
            }
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            blnSuccess = false;
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            blnSuccess = false;
            this.DialogResult = DialogResult.Cancel;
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
