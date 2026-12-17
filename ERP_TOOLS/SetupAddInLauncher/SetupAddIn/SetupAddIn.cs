using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

namespace SetupAddIn
{
    public partial class SetupAddIn : Form
    {
        string sAppName;
        string sCompName;
        public SetupAddIn(string sHead1, string sHead2)
        {
            InitializeComponent();
            sAppName = sHead1 + " " + sHead2;
            sCompName = sHead1;
            lblBizacc.Text = sHead1 + " " + sHead2 + " Additional Components";
            lblWelcome.Text = "Welcome to the Installation Wizard for " + lblBizacc.Text ;
            lblWarning.Text = "Setup helps you install  " + lblBizacc.Text + ". To continue click Next.";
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static void SetAccessControl(string sPath)
        {
            try
            {
                string strCmdText = "/C ICACLS \"" + sPath + "\" /GRANT Users:F /T";

                using (System.Diagnostics.Process process = new System.Diagnostics.Process())
                {
                    System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
                    startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                    startInfo.FileName = "cmd.exe";
                    startInfo.Arguments = strCmdText;
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }

            }
            catch { }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                progressBar.Visible = true;
                progressBar.Maximum = 100;
                progressBar.Value = 10;
                progressBar.Refresh();
                btnNext.Enabled = btnCancel.Enabled = false;
                lblWelcome.Text = "Installing " + lblBizacc.Text;
                lblWarning.Text = "Please Wait . . .";
                //Set Folder Permission
                {
                    string sPath = @"C:\Program Files (x86)\BIZACC ERP";
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files\BIZACC ERP";
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files (x86)\BIZACC POS";
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files\BIZACC POS";
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files (x86)\" + sAppName;
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files\" + sAppName;
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files (x86)\" + sCompName;
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);

                    sPath = @"C:\Program Files\" + sCompName;
                    if (Directory.Exists(sPath))
                        SetAccessControl(sPath);
                }

                progressBar.Value = 25;
                progressBar.Refresh();

                //Install Report Builder
                string sProgramFiles;
                if (IntPtr.Size == 8)
                {
                    sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                }
                else
                {
                    sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                }
                if (!File.Exists(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe"))
                {
                    Process process = new Process();
                    ProcessStartInfo startInfo = new ProcessStartInfo(Application.StartupPath + "\\ReportBuilder.msi", "/passive");
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }

                progressBar.Value = 50;
                progressBar.Refresh();

                //Instal  SqlLocalDB
                sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                if (!File.Exists(sProgramFiles + "\\Microsoft SQL Server\\130\\LocalDB\\Binn\\sqlservr.exe"))
                {
                    sProgramFiles = sProgramFiles.Replace(" (x86)", "");
                    if (!File.Exists(sProgramFiles + "\\Microsoft SQL Server\\130\\LocalDB\\Binn\\sqlservr.exe"))
                    {
                        if (File.Exists(Application.StartupPath + "\\SqlLocalDB.msi"))
                        {
                            Process process = new Process();
                            ProcessStartInfo startInfo = new ProcessStartInfo(Application.StartupPath + "\\SqlLocalDB.msi", "/qn IACCEPTSQLLOCALDBLICENSETERMS=YES");
                            process.StartInfo = startInfo;
                            process.Start();
                            process.WaitForExit();
                        }
                    }
                }

                progressBar.Value = 75;
                progressBar.Refresh();

                //Install Upgrade files
                bool is64bit = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432"));
                sProgramFiles = Application.StartupPath + (is64bit ? "\\Upgrade\\64Bit" : "\\Upgrade\\32Bit");

                {
                    Process process = new Process();
                    ProcessStartInfo startInfo = new ProcessStartInfo(sProgramFiles + "\\SQLSysClrTypes.msi", "/qn IACCEPTSQLLOCALDBLICENSETERMS=YES");
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }
                {
                    Process process = new Process();
                    ProcessStartInfo startInfo = new ProcessStartInfo(sProgramFiles + "\\SharedManagementObjects.msi", "/qn IACCEPTSQLLOCALDBLICENSETERMS=YES");
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }
                progressBar.Value = 100;
                progressBar.Refresh();

                if(sAppName.Contains("ERP"))
                {
                    string sFile = Application.StartupPath.Replace("\\SetupAddIns", "") + "\\LiveUpdater.exe";
                    Process process = new Process();
                    ProcessStartInfo startInfo = new ProcessStartInfo(sFile, "1");
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }
                
                btnCancel.Text = "&Close";
                lblWelcome.Text = "Installation Complete";
                lblWarning.Text = lblBizacc.Text +" have been successfully installed.";
                btnNext.Visible = progressBar.Visible = false;
                btnCancel.Enabled = btnCancel.Visible = true;
                btnCancel.Location = btnNext.Location;
            }
            catch (Exception)
            {

            }

            
        }

    }
}
