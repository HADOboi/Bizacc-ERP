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
using System.IO;
using System.Data.SqlClient;
namespace atACC.ADM.Tools
{
    public partial class RestoreDatabaseView : FormBase
    {
        int iElapsedSec = 0;
        #region private Variables
        Restore dbRestore;
        Server DbServer;
        #endregion

        #region Constructor
        public RestoreDatabaseView()
        {
            InitializeComponent();
            lblStatus.Text = "";
        }
        #endregion

        #region Private Methods
        private void CloseDbConnections(string serverName, string databaseName)
        {
            try
            {
                Server CurrentSrv = new Server(new ServerConnection(serverName, GlobalFunctions.DbUserName, GlobalFunctions.DbPassword));
                Database database = new Database(CurrentSrv, databaseName);
                database.Refresh();
                CurrentSrv.KillAllProcesses(databaseName);
                database.DatabaseOptions.UserAccess = DatabaseUserAccess.Single;
                database.Alter(TerminationClause.RollbackTransactionsImmediately);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void RestoreDatabase(string serverName, string databaseName)
        {
            pbar.Value = 0;
            pbar.Visible = lblPercentage.Visible = true;
            try
            {
                CloseDbConnections(serverName,databaseName);
                DbServer = new Server(new ServerConnection(serverName, GlobalFunctions.DbUserName, GlobalFunctions.DbPassword));
                dbRestore = new Restore();
                iElapsedSec = 0;
                timer.Enabled = true;
                dbRestore.Devices.AddDevice(txtFilename.Text, DeviceType.File);

                RelocateFile DataFile = new RelocateFile();
                string MDF = dbRestore.ReadFileList(DbServer).Rows[0][1].ToString();
                DataFile.LogicalFileName = dbRestore.ReadFileList(DbServer).Rows[0][0].ToString();
                DataFile.PhysicalFileName = DbServer.Databases[databaseName].FileGroups[0].Files[0].FileName;

                RelocateFile LogFile = new RelocateFile();
                string LDF = dbRestore.ReadFileList(DbServer).Rows[1][1].ToString();
                LogFile.LogicalFileName =  dbRestore.ReadFileList(DbServer).Rows[1][0].ToString();
                LogFile.PhysicalFileName = DbServer.Databases[databaseName].LogFiles[0].FileName;


                dbRestore.RelocateFiles.Add(DataFile);
                dbRestore.RelocateFiles.Add(LogFile);
                dbRestore.Action = RestoreActionType.Database;
                dbRestore.Database = databaseName;
                dbRestore.NoRecovery = false;
                dbRestore.ReplaceDatabase = true;
                dbRestore.PercentComplete += dbRestore_PercentComplete;
                dbRestore.Complete += dbRestore_Complete;
                dbRestore.SqlRestoreAsync(DbServer);

            }
            catch (SmoException ex)
            {
                throw new SmoException(ex.Message, ex.InnerException);
            }
            catch (IOException ex)
            {
                throw new IOException(ex.Message, ex.InnerException);
            }
        }
        private void EnableButtons()
        {
            btnCancel.Invoke((MethodInvoker)delegate
            {
                btnCancel.Enabled = true;
            });
            btnOK.Invoke((MethodInvoker)delegate
            {
                btnOK.Enabled = true;
            });
        }
        private void DisableButtons()
        {
            btnOK.Enabled = false; btnCancel.Enabled = false;
        }
        private bool VerifyIsAdmin()
        {
            AdminVerificationView frmAdm = new AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK) { }
            return frmAdm.blnSuccess;
        }
        #endregion

        #region Restore Events
        void dbRestore_Complete(object sender, ServerMessageEventArgs e)
        {
            if (e.Error != null)
            {
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Text = e.Error.Message;
                });
                GlobalFunctions.GenerateEntityConnection();
                EnableButtons();
                atMessageBox.Show(MessageKeys.MsgBackupRestored);
                this.Invoke((MethodInvoker)delegate
                {
                    this.Close();
                });
            }
        }
        void dbRestore_PercentComplete(object sender, PercentCompleteEventArgs e)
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
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!VerifyIsAdmin()) { return; }
            
            try
            {
                if (txtFilename.Text == "")
                    btnBrowse_Click(sender, e);
                if (txtFilename.Text.Trim() == "")
                {
                    errprvdr.SetError(txtFilename,MessageKeys.MsgRestorePathCannotBeBlank); return;
                }
                if (GlobalFunctions.ServerName.Trim() == "")
                {
                    throw new Exception(MessageKeys.MsgServerNameCannotBeBlank);
                }
                if (GlobalFunctions.DatabaseName.Trim() == "")
                {
                    throw new Exception(MessageKeys.MsgDatabaseNameCannotBlank);
                }
                if (GlobalFunctions.DatabaseName.Trim() == "atACCNetProject")
                {
                    throw new Exception(MessageKeys.MsgCannotRestoreToMasterCompany);
                }
                DisableButtons();
                RestoreDatabase(GlobalFunctions.ServerName, GlobalFunctions.DatabaseName);
            }
            catch (Exception ex)
            {
                EnableButtons();
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            opnFileDlg.Filter = "Sql BackUp(*.bak)|*.bak";
            if (opnFileDlg.ShowDialog() == DialogResult.OK)
            {
                txtFilename.Text = opnFileDlg.FileName;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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
            if (iElapsedSec > 20)
            {
                timer.Enabled = false;
                int iPerc = 0;
                pbar.Invoke((MethodInvoker)delegate
                {
                    iPerc = pbar.Value;
                });
                if (iPerc == 0)
                {
                    string sDirName = txtFilename.Text.Substring(0, txtFilename.Text.LastIndexOf('\\') + 1);
                    atMessageBox.Show("Restore was not able to start. Please check the SQL Server version and the path '" + sDirName + "' has permission.", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    this.Invoke((MethodInvoker)delegate
                    {
                        pnlFooter.Enabled = true;
                    });
                }
            }
        }
    }
}
