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
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.UI.UIClasses;
using atACC.Common;
using LocalORM;
using System.Data.SqlClient;

namespace atACC.UI
{
    public partial class SqlPasswordSettingView : FormBase
    {

        public SqlPasswordSettingView()
        {
            InitializeComponent();
        }
        private void btnSqlAuthentication_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalFunctions.ServerName == "")
                {
                    atMessageBox.Show("Server Name Can't be blank!");
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                String str;
                using (SqlConnection myConn = new SqlConnection("Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=master;"))
                {

                    try
                    {
                        str = @" EXEC xp_instance_regwrite N'HKEY_LOCAL_MACHINE', N'Software\Microsoft\MSSQLServer\MSSQLServer', N'LoginMode', REG_DWORD, 2 ";
                        ExecuteSql(str, myConn);
                        atMessageBox.Show("Authentication Mode applied you must restart the sql service ");
                    }
                    catch { }

                }



                this.Cursor = Cursors.Arrow;
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtCurrentUserName.Text.Trim() == string.Empty)
            {
                atMessageBox.Show(MessageKeys.MsgCurrenetUserNameMustBeEntered);
                txtCurrentUserName.Focus();
            }
            else if (txtCurrentPassword.Text.Trim() == string.Empty)
            {
                atMessageBox.Show(MessageKeys.MsgCurrentPasswordMustBeEntered);
                txtCurrentPassword.Focus();
            }
            else if (txtUserName.Text.Trim() == string.Empty)
            {
                atMessageBox.Show(MessageKeys.MsgUsernameMustBeEntered);
                txtUserName.Focus();
            }
            else if (txtPassword.Text.Trim() == string.Empty)
            {
                atMessageBox.Show(MessageKeys.MsgPasswordMustBeEntered);
                txtPassword.Focus();
            }
            else
            {
                using (SettingsDbEntities sdb = new SettingsDbEntities())
                {
                    ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
                    //if (!(serverDetail.ServerUserName == "atuser" && serverDetail.ServerPassword == "at123"))
                    //{
                    //}
                    if ((serverDetail.ServerUserName != txtCurrentUserName.Text || serverDetail.ServerPassword != txtCurrentPassword.Text))
                    {
                        errPvdr.SetError(txtCurrentUserName, "Invalid User Name or Password!");
                        return;
                    }
                    serverDetail.ServerUserName = txtUserName.Text;
                    serverDetail.ServerPassword = txtPassword.Text;
                    sdb.ObjectStateManager.ChangeObjectState(serverDetail, EntityState.Modified);
                    sdb.SaveChanges();
                    GlobalFunctions.DbUserName = serverDetail.ServerUserName;
                    GlobalFunctions.DbPassword = serverDetail.ServerPassword;
                }
                MessageBox.Show("Sql User Name and Password has been changed!", MessageKeys.MsgApplicationName);
                this.DialogResult = DialogResult.OK;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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

        private void ExecuteSql(string str, SqlConnection myConn)
        {
            SqlCommand myCommand = new SqlCommand(str, myConn);
            try
            {
                myConn.Open();
                myCommand.CommandTimeout = 0;
                myCommand.ExecuteNonQuery();                
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State == ConnectionState.Open)
                {
                    myConn.Close();
                }
            }
        }

        private void btnServerType_Click(object sender, EventArgs e)
        {
            DatabaseTypeView view = new DatabaseTypeView();
            view.ShowDialog();
        }

        private void btnDBManager_Click(object sender, EventArgs e)
        {
            DatabaseManagerView manager = new DatabaseManagerView();
            manager.ShowDialog();
        }

        private void SqlPasswordSettingView_Load(object sender, EventArgs e)
        {
            //DatabaseManagerView manager = new DatabaseManagerView();
            //manager.TopLevel = false;
            //manager.FormBorderStyle = FormBorderStyle.None;
            //manager.Dock = DockStyle.Fill;
            //manager.Show();
            //pnlManager.Controls.Add(manager);

        }
    }
}
