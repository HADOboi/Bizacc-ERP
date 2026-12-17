using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using LocalORM;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACC.Common;
namespace atACC.ADM.Tools
{
    public partial class AutoBackUpView : FormBase
    {
        #region Constructor
        public AutoBackUpView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void AutoBackUpView_Load(object sender, EventArgs e)
        {
            try
            {
                SettingsDbEntities sdb = new SettingsDbEntities();
                AutoBackup bkp = sdb.AutoBackups.FirstOrDefault();
                if (bkp != null)
                {
                    txtFilePath.Text = bkp.BackupPath;
                    txtLocalFilePath.Text = bkp.LocalBackupPath;
                    txtBackupLimit.Value = (decimal)bkp.BackupLimit;
                    chkbackuplogin.Checked = bkp.BackupWhileLogin.toBool();
                    chkbackuplogoff.Checked = bkp.BackupWhileLogoff.toBool();
                    chkhideAutoBackupWindow.Checked = bkp.HideBackupWindow.toBool();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog dlg = new FolderBrowserDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = dlg.SelectedPath;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnLocalBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog dlg = new FolderBrowserDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtLocalFilePath.Text = dlg.SelectedPath;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                AutoBackup bkp;
                bool blnNewRow = false;
                using (SettingsDbEntities sdb = new SettingsDbEntities())
                {
                    try
                    {
                        if (!sdb.AutoBackups.Any())
                        {
                            bkp = new AutoBackup();
                            blnNewRow = true;
                        }
                        else
                        {
                            blnNewRow = false;
                            bkp = sdb.AutoBackups.SingleOrDefault();
                        }
                        bkp.BackupPath = txtFilePath.Text;
                        bkp.LocalBackupPath = txtLocalFilePath.Text;
                        bkp.BackupLimit = (int)txtBackupLimit.Value;
                        bkp.BackupWhileLogin = chkbackuplogin.Checked;
                        bkp.BackupWhileLogoff = chkbackuplogoff.Checked;
                        bkp.HideBackupWindow = chkhideAutoBackupWindow.Checked;
                        if (blnNewRow)
                        {
                            sdb.AutoBackups.AddObject(bkp);
                        }
                        else
                        {
                            sdb.ObjectStateManager.ChangeObjectState(bkp, EntityState.Modified);
                        }
                        sdb.SaveChanges();
                        atMessageBox.Show(MessageKeys.MsgAutoBackupSettingsSaved);
                        GlobalFunctions.LoadAutoBackupSettings();
                        this.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        ExceptionManager.Publish(ex);
                        atMessageBox.Show(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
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

        
    }
}
