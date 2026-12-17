using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework;
using System.Data.SqlClient;
using RMS.Controls;



namespace RMS.Forms
{
    public partial class AdminVerificationView : Form
    {
        #region Private Variables
        #endregion

        #region Public Properties
        public bool blnSuccess { get; set; }
        #endregion

        #region Private Events
        public AdminVerificationView()
        {
            InitializeComponent();
            blnSuccess = false;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtUserName.Text.Trim()=="")
            {
                errPrvdr.SetError(txtUserName, "User name must be entered!");
                txtUserName.Focus();
                return;
            }
            if (txtPassword.Text.Trim() == "") 
            {
                errPrvdr.SetError(txtPassword, "Password must be entered!");
                txtPassword.Focus();
                return;
            }
            string sql = @"select top 1 id,Password from TB_ADM_LoginUser where ((FK_RoleID=" + (int)ENUserRole.Administrators + @"
             or FK_RoleID=" + (int)ENUserRole.BuiltinAdmin + @" or FK_RoleID=" + (int)ENUserRole.PowerUsers + @")  or issupervisor=1)
            and UserName='" + txtUserName.Text + "'";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            if (dt.Rows.Count>0)
            {
                if (dt.Rows[0]["Password"].ToString().ToUpper() == txtPassword.Text.ToUpper())
                {
                    blnSuccess = true;
                }
                else
                {
                    blnSuccess = false;
                    MessageBox.Show("Admin verificaation failed!");
                }
            }
            else
            {
                MessageBox.Show("Admin verificaation failed!");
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
                e.Handled = true;
            }
        }

      

       

        #endregion
    }
}
