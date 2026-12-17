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
using System.IO;
using System.Diagnostics;

namespace atACC.ADM.Tools
{
    public partial class ReportDesignerView : FormBase
    {
        #region Constructor
        public ReportDesignerView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        List<Module> entModules;
        #endregion

        #region Form Events
        private void PopulateModules()
        {
            entModules = db.Modules.ToList();
            cmbModules.DisplayMember = "ModuleName";
            cmbModules.ValueMember = "id";
            cmbModules.DataSource = entModules;
        }
        private string GetReportPath(int iModuleID)
        {
            string sReportPath;
            switch(iModuleID)
            {
                case 1:
                    sReportPath = Application.StartupPath + "\\ANI.Reports";
                    break;
                case 2:
                    sReportPath = "";
                    break;
                case 3:
                    sReportPath = "";
                    break;
                case 8:
                    sReportPath = Application.StartupPath + "\\ADM.Reports";
                    break;
                default:
                    sReportPath = "";
                    break;
            }
            return sReportPath;
        }
        private void PopulateReports()
        {
            lstReports.Items.Clear();
            string sReportPath= GetReportPath(cmbModules.SelectedValue.ToString().ToInt32());
            if (sReportPath == "") { return; }
            string[] files = Directory.GetFiles(sReportPath, "*.rdlc",
                                         SearchOption.TopDirectoryOnly);
            foreach(string file in files)
            {
                lstReports.Items.Add(file);
            }
        }
        private void ReportDesignerView_Load(object sender, EventArgs e)
        {
            PopulateModules();

        }
        private void cmbModules_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateReports();
        }
        private void lstReports_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string sProgramFiles;
            if (IntPtr.Size == 8)
            {
                sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            }
            else
            {
                sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            }
            if(!File.Exists(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe"))
            {
                atMessageBox.Show(MessageKeys.MsgReportBuilderNotInstalledPleaseContactAdministrator);
                return;
            }
            Process.Start(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe","\"" + lstReports.SelectedItem.ToString() + "\"");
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
