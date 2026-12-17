using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using LocalORM;
using atACC.CommonExtensions;
using System.IO;
using System.IO.Compression;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using System.Xml.Serialization;
using atACCFramework.Common;
using Ionic.Zip;
using static System.Net.WebRequestMethods;
using File = System.IO.File;

namespace atACC.AutoBackupProcess
{
    public partial class BackUpView : FormBase
    {
        string sFileName = "";
        #region  Constructor
        public BackUpView()
        {
            InitializeComponent();
            GlobalFunctions._oemData = ReadOEMData();
            if (GlobalFunctions._oemData != null)
            {
                this.Icon = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.IConData).ToIcon();
            }
            lblStatus.Text = "Taking Backup";
        }
        #endregion

        #region Control Evennts
        private static OEM ReadOEMData()
        {
            string sFileName = Application.StartupPath + @"\\OEMData.dll";
            if (!File.Exists(sFileName))
            {
                atMessageBox.Show("Sensitive file missing!");
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(OEM));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            OEM _oem;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _oem = (OEM)serializer.Deserialize(fs);
                fs.Close();
            }
            return _oem;
        }
        static void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
        {

        }

        static void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
        {

        }
        #endregion

        #region Private Methods
        private void BackUpDatabase(string sfileName, string sServerName, string sDatabaseName)
        {
            try
            {
                if (sServerName.Trim() == "")
                {
                    throw new Exception(MessageKeys.MsgServerNameMustBeProvided);
                }
                if (sDatabaseName.Trim() == "")
                {
                    throw new Exception(MessageKeys.MsgDatabaseNameMustBeProvided);
                }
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
        private void BackUpAllDatabases(string sServerName)
        {
            DeleteOldBackups();
            if (sServerName.Trim() == "")
            {
                throw new Exception(MessageKeys.MsgServerNameMustBeProvided);
            }
            
            Server DbServer = new Server(new ServerConnection(sServerName, GlobalFunctions.DbUserName, GlobalFunctions.DbPassword));
            pbar.Maximum = DbServer.Databases.Count;
            pbar.Value = 0;
            foreach (Database db in DbServer.Databases)
            {
                pbar.Value++;
                pbar.Refresh();

                // Skip system databases
                if (db.IsSystemObject) continue;
                if (!db.Tables.Contains("TB_ADM_Company")) continue;
                try
                {
                    Backup backup = new Backup
                    {
                        Action = BackupActionType.Database,
                        Database = db.Name,
                        Initialize = true,
                        CompressionOption = BackupCompressionOptions.Off
                    };
                    string fileName = Path.Combine(
                        GlobalFunctions.sAutoBackupPath,
                        $"{db.Name} {DateTime.Now:yyyy-MM-dd HHmm}.bak"
                    );

                    BackupDeviceItem device = new BackupDeviceItem(fileName, DeviceType.File);
                    backup.Devices.Add(device);

                    lblStatus.Text = $"Backing up: {db.Name}";

                    backup.SqlBackup(DbServer);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error backing up {db.Name}: {ex.Message}");
                }


            }
            Close();

        }
        private void DeleteOldBackups()
        {
            lblStatus.Text = "Deleting old Backups...";
            string[] files = Directory.GetFiles(GlobalFunctions.sAutoBackupPath);
            pbar.Maximum = files.Length;
            pbar.Value = 0;
            foreach (var item in files)
            {
                pbar.Value++;
                pbar.Refresh();

                FileInfo fi = new FileInfo(item);
                if (fi.CreationTime < DateTime.Today.AddDays(GlobalFunctions.iBackupLimit * -1))
                    File.Delete(item);
            }
        }
        void dbBackup_Complete(object sender, ServerMessageEventArgs e)
        {
            if (e.Error != null)
            {
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Text = e.Error.Message;
                    if(GlobalFunctions.sAutoBackupLocalPath != "" && GlobalFunctions.sAutoBackupLocalPath != GlobalFunctions.sAutoBackupPath)
                    {
                        string sLocalFileName = GlobalFunctions.sAutoBackupLocalPath + sFileName.Substring(GlobalFunctions.sAutoBackupPath.Length);
                        if (HasWritePermission(sLocalFileName))
                        {
                            lblStatus.Text = "Compressing"; lblStatus.Refresh();this.Refresh();
                            using (ZipFile zip = new ZipFile())
                            {
                                zip.AddFile(sFileName, "");
                                zip.Save(sFileName.Substring(0, sFileName.Length - 4) + ".zip");
                                
                            }
                            lblStatus.Text = "Copying"; lblStatus.Refresh(); this.Refresh();
                            System.IO.File.Copy(sFileName.Substring(0, sFileName.Length - 4) + ".zip", sLocalFileName.Substring(0, sLocalFileName.Length - 4) + ".zip");
                            System.IO.File.Delete(sFileName.Substring(0, sFileName.Length - 4) + ".zip");
                        }
                        else
                        {
                            atMessageBox.Show(MessageKeys.MsgYouDoNotHaveWritePermissionOnThisDrive);
                        }
                    }
                    this.Close();
                });

            }
        }

        void dbBackup_PercentComplete(object sender, PercentCompleteEventArgs e)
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
        private void UpgradeDb_Load(object sender, EventArgs e)
        {

        }
        public static bool HasWritePermission(string tempfilepath)
        {
            try
            {
                System.IO.File.Create(tempfilepath + "temp.txt").Close();
                System.IO.File.Delete(tempfilepath + "temp.txt");
            }
            catch (System.UnauthorizedAccessException ex)
            {
                return false;
            }
            return true;
        }
        private void UpgradeDb_Shown(object sender, EventArgs e)
        {
            
            if (GlobalFunctions.sAutoBackupPath != "")
            {
                if(Common.IsBackupAllCompanies)
                {
                    BackUpAllDatabases(GlobalFunctions.ServerName);
                    return;
                }
                sFileName = GlobalFunctions.sAutoBackupPath + "\\" + GlobalFunctions.DatabaseName + " " + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss-fff") + ".bak";
                if (!Directory.Exists(GlobalFunctions.sAutoBackupPath))
                {
                    atMessageBox.Show(MessageKeys.MsgInvalidBackupPath);
                    return;
                }
                if ((GlobalFunctions.blnBackupWhileLogin && Common.CurrentAction == ENActionType.Login) || (GlobalFunctions.blnBackupWhileLogoff && Common.CurrentAction == ENActionType.Logoff))
                {
                    if (HasWritePermission(sFileName))
                    {
                        BackUpDatabase(sFileName, GlobalFunctions.ServerName, GlobalFunctions.DatabaseName);
                    }
                    else
                    {
                        atMessageBox.Show(MessageKeys.MsgYouDoNotHaveWritePermissionOnThisDrive);
                    }
                }
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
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
