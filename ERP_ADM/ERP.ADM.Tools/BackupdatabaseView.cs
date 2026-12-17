using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using atACC.Common;
using atACCFramework;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
namespace atACC.ADM.Tools
{
    public partial class BackupdatabaseView : FormBase
    {
        int iElapsedSec = 0;
        #region Constructor
        public BackupdatabaseView()
        {
            InitializeComponent();
            lblStatus.Text = "";
        }
        #endregion

        #region Private Methods
        private void BackUpDatabase(string sfileName,string sServerName,string sDatabaseName)
        {
            try
            {
                if (sServerName.Trim() == "") 
                {
                    throw new Exception(MessageKeys.MsgServerNameMustBeSelected);
                }
                if (sDatabaseName.Trim() == "")
                {
                    throw new Exception(MessageKeys.MsgDatabaseNameMustBeProvided);
                }
                iElapsedSec = 0;
                timer.Enabled = true;

                Server DbServer = new Server(new ServerConnection(sServerName, GlobalFunctions.DbUserName, GlobalFunctions.DbPassword));
                Backup dbBackup = new Backup() { Action = BackupActionType.Database, Database = sDatabaseName };
                dbBackup.Devices.AddDevice(sfileName, DeviceType.File);
                dbBackup.Initialize = true;
                dbBackup.PercentComplete += new PercentCompleteEventHandler(dbBackup_PercentComplete);
                dbBackup.Complete += new ServerMessageEventHandler(dbBackup_Complete);
                dbBackup.SqlBackupAsync(DbServer);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        void dbBackup_Complete(object sender, ServerMessageEventArgs e)
        {
            try
            {
                if (e.Error != null)
                {
                    lblStatus.Invoke((MethodInvoker)delegate
                    {
                        lblStatus.Text = e.Error.Message;
                    });
                    if (lblPercentage.Text == "100%")
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            pnlFooter.Enabled = true;
                        });
                        atMessageBox.Show(MessageKeys.MsgBackupCompletedSuccessfully);
                        this.Invoke((MethodInvoker)delegate
                        {
                            this.Close();
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        void dbBackup_PercentComplete(object sender, PercentCompleteEventArgs e)
        {
            try
            {
                pbar.Invoke((MethodInvoker)delegate
                   {
                       pbar.Value = e.Percent;
                       pbar.Update();
                   });
                lblPercentage.Invoke((MethodInvoker)delegate
                {
                    lblPercentage.Text = e.Percent.ToString() + "%";
                });
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Private Events
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            svFileDlg.Filter = "Sql Backup (*.bak)|*.bak";
            svFileDlg.FileName = GlobalFunctions.DatabaseName + " " + DateTime.Now.ToString("yyyy-MM-dd HHmm") + ".bak";
            if (svFileDlg.ShowDialog() == DialogResult.OK)
            {
                txtFilename.Text = svFileDlg.FileName;
            }

        }
        public static bool HasWritePermission(string tempfilepath)
        {
            try
            {
                System.IO.File.Create(tempfilepath).Close();
                System.IO.File.Delete(tempfilepath);
            }
            catch (System.UnauthorizedAccessException ex)
            {

                return false;
            }

            return true;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtFilename.Text == "")
                    btnBrowse_Click(sender, e);
                pbar.Visible = lblPercentage.Visible = true;
                pnlFooter.Enabled = false;
                if (HasWritePermission(txtFilename.Text))
                {
                    BackUpDatabase(txtFilename.Text, GlobalFunctions.ServerName, GlobalFunctions.DatabaseName);
                }
                else
                {
                    pnlFooter.Enabled = true;
                    atMessageBox.Show(MessageKeys.MsgYouDoNotHaveWritePermissionOnThisDrive);
                }
                
            }
            catch (Exception ex)
            {
                pnlFooter.Enabled = true;
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
            }
            catch (Exception)
            {
                throw;
            }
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

        private void timer_Tick(object sender, EventArgs e)
        {
            iElapsedSec++;
            if(iElapsedSec > 20 )
            {
                timer.Enabled = false;
                int iPerc = 0;
                pbar.Invoke((MethodInvoker)delegate
                {
                    iPerc = pbar.Value;
                });
                if(iPerc == 0)
                {
                    string sDirName = txtFilename.Text.Substring(0, txtFilename.Text.LastIndexOf('\\') + 1);
                    atMessageBox.Show("Backup was not able to start. Please check the SQL Server version and the path '" + sDirName + "' has permission.", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    this.Invoke((MethodInvoker)delegate
                    {
                        pnlFooter.Enabled = true;
                    });
                }
            }
        }
    }
}
