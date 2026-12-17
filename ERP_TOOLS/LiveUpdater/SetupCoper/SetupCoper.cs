using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Ionic.Zip;

namespace SetupCoper
{
    public partial class SetupCoper : Form
    {
        public SetupCoper()
        {
            InitializeComponent();
            lblFrom.Text = Properties.Settings.Default.FromPath;
            lblTo.Text = Properties.Settings.Default.ToPath;
            lblMsg.Text = "";
        }

        private void btnFrom_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog obj = new FolderBrowserDialog();
            if (obj.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lblFrom.Text = obj.SelectedPath;
                Properties.Settings.Default.FromPath = lblFrom.Text;
                Properties.Settings.Default.Save();
            }
        }

        private void btnTo_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog obj = new FolderBrowserDialog();
            if (obj.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lblTo.Text = obj.SelectedPath;
                Properties.Settings.Default.ToPath = lblTo.Text;
                Properties.Settings.Default.Save();
            }
        }
        private void DeleteInnerDirectory(string sPath)
        {
            string[] dirs = Directory.GetDirectories(sPath);
            foreach (var item in dirs)
            {
                DeleteInnerDirectory(item);
                Directory.Delete(item);
            }
        }
        private void SetMsg(string sMsg)
        {
            lblMsg.Text = sMsg;
            lblMsg.Refresh();
        }
        private void UpdateDefaultReports(string sPath)
        {
            UpdateRDLCVersion(sPath);
            List<string> fromFiles = Directory.GetFiles(sPath ,"*", SearchOption.TopDirectoryOnly).ToList();
            foreach (var fitem in fromFiles)
            {
                string newFilePath = sPath + "\\Default\\" + fitem.Substring((sPath).Length);
                File.Copy(fitem, newFilePath, true);
            }
        }
        private void btnCopy_Click(object sender, EventArgs e)
        {
            
            string sToPath = lblTo.Text + "\\Setup Files";
            string sNewUpgraderFile = lblFrom.Text + "\\LiveUpdater-new.exe";
            string sOldUpgraderFile = lblFrom.Text + "\\LiveUpdater.exe";
            if (File.Exists(sNewUpgraderFile)) File.Delete(sNewUpgraderFile);
            System.IO.File.Copy(sOldUpgraderFile, sNewUpgraderFile);

            //UpdateDefaultReports
            UpdateDefaultReports(lblFrom.Text + @"\ADM.Masters.Reports");
            UpdateDefaultReports(lblFrom.Text + @"\ADM.Reports");
            UpdateDefaultReports(lblFrom.Text + @"\ANI.PrintFormats\MasFormats");
            UpdateDefaultReports(lblFrom.Text + @"\ANI.PrintFormats\MasFormatsCrystal");
            UpdateDefaultReports(lblFrom.Text + @"\ANI.Reports");
            UpdateDefaultReports(lblFrom.Text + @"\HTL.PrintFormats\Crystal Report");
            UpdateDefaultReports(lblFrom.Text + @"\HTL.PrintFormats\RDLC");
            UpdateDefaultReports(lblFrom.Text + @"\HTL.Reports");
            UpdateDefaultReports(lblFrom.Text + @"\PRD.PrintFormats\Crystal Report");
            UpdateDefaultReports(lblFrom.Text + @"\PRD.PrintFormats\RDLC");
            UpdateDefaultReports(lblFrom.Text + @"\PRD.Reports");
            UpdateDefaultReports(lblFrom.Text + @"\PRS.PrintFormats");
            UpdateDefaultReports(lblFrom.Text + @"\PRS.Reports");
            UpdateDefaultReports(lblFrom.Text + @"\SRV.PrintFormats");
            UpdateDefaultReports(lblFrom.Text + @"\SRV.Reports");

            //Create Directory
            if (!Directory.Exists(sToPath)) Directory.CreateDirectory(sToPath);
            List<string> ExcludeDirs = GetExcludeDirList();
            List<string> ExcludeFils = GetExcludeFiles();
            List<string> dirs = Directory.EnumerateDirectories(lblFrom.Text, "*", SearchOption.AllDirectories).ToList();
            dirs.Add(lblFrom.Text);
            foreach (var item in dirs)
            {
                if (!ExcludeDirs.Contains(item))
                {
                    SetMsg("Copying Folder " + item);
                    Directory.CreateDirectory(sToPath + "\\" + item.Substring(lblFrom.Text.Length));
                    string[] files = Directory.GetFiles(item, "*", SearchOption.TopDirectoryOnly);
                    foreach (var file in files)
                    {
                        if(item != lblFrom.Text || !ExcludeFils.Contains(file))
                            File.Copy(file, sToPath + "\\" + file.Substring(lblFrom.Text.Length));
                        SetMsg("Copying File " + file);
                    }
                }
            }


            //StringBuilder sbDir = new StringBuilder();
            //IEnumerable<string> dirList = Directory.EnumerateFiles(lblFrom.Text, "*", SearchOption.TopDirectoryOnly).OrderBy(x => x);
            //foreach (var item in dirList)
            //{
            //    sbDir.Append("selDirs.Add(@\"" + item + "\");" + "\n");
            //}
            //string dirNames = sbDir.ToString();
            //List<string> selDirs = new List<string>();
            //selDirs.Add("");

            SetMsg("Compressing");
            string sFileName = sToPath + ".zip";
            if(File.Exists(sFileName)) File.Delete(sFileName);
            using (ZipFile zip = new ZipFile())
            {
                zip.AddDirectory(sToPath, "");
                zip.Save(sFileName.Substring(0, sFileName.Length - 4) + ".zip");

            }

            //Delete
            SetMsg("Deleting files");

            
            string[] fils = Directory.GetFiles(sToPath, "*", SearchOption.AllDirectories);
            foreach (var fil in fils)
            {
                File.Delete(fil);
            }

            SetMsg("Deleting Folders");
            DeleteInnerDirectory(sToPath);
            Directory.Delete(sToPath);
            SetMsg("");

            System.Collections.Specialized.StringCollection strFile = new System.Collections.Specialized.StringCollection();
            strFile.Add(sFileName.Substring(0, sFileName.Length - 4) + ".zip");
            Clipboard.SetFileDropList(strFile);
            MessageBox.Show("Done", "Setup");
            this.Close();
        }

        private List<string> GetExcludeDirList()
        {
            List<string> selDirs = new List<string>();
            selDirs.Add(@"X:\ADM.Masters.Reports");
            selDirs.Add(@"X:\ADM.Reports");
            selDirs.Add(@"X:\ANI.PrintFormats\MasFormats");
            selDirs.Add(@"X:\ANI.PrintFormats\MasFormatsCrystal");
            selDirs.Add(@"X:\ANI.Reports");
            selDirs.Add(@"X:\ar-LB");
            selDirs.Add(@"X:\ar-YE");
            selDirs.Add(@"X:\BarCode");
            selDirs.Add(@"X:\Data");
            selDirs.Add(@"X:\Data Sync");
            selDirs.Add(@"X:\DataSets");
            selDirs.Add(@"X:\de");
            selDirs.Add(@"X:\ErrorLog");
            selDirs.Add(@"X:\Emails");
            //selDirs.Add(@"X:\en");
            selDirs.Add(@"X:\es");
            selDirs.Add(@"X:\es-ES");
            selDirs.Add(@"X:\fr-FR");
            
            selDirs.Add(@"X:\Fonts");
            selDirs.Add(@"X:\fr");
            selDirs.Add(@"X:\HTL.PrintFormats\Crystal Report");
            selDirs.Add(@"X:\HTL.PrintFormats\RDLC");
            selDirs.Add(@"X:\HTL.Reports");
            selDirs.Add(@"X:\hi-IN");
            selDirs.Add(@"X:\INVOICES");
            selDirs.Add(@"X:\hu");
            selDirs.Add(@"X:\it");
            selDirs.Add(@"X:\ja");
            selDirs.Add(@"X:\ml-IN");
            selDirs.Add(@"X:\NepaliDateData");
            selDirs.Add(@"X:\PRD.PrintFormats\Crystal Report");
            selDirs.Add(@"X:\PRD.PrintFormats\RDLC");
            selDirs.Add(@"X:\PRD.Reports");
            selDirs.Add(@"X:\PRS.PrintFormats");
            selDirs.Add(@"X:\PRS.Reports");
            selDirs.Add(@"X:\pt");
            selDirs.Add(@"X:\QrCode");
            selDirs.Add(@"X:\Report Builder 2.0");
            selDirs.Add(@"X:\ReportBases");
            selDirs.Add(@"X:\RMS.Reports");
            selDirs.Add(@"X:\ru");
            selDirs.Add(@"X:\sk");
            selDirs.Add(@"X:\si-LK");
            selDirs.Add(@"X:\SetupAddIns");
            selDirs.Add(@"X:\SetupAddIns\Upgrade");
            selDirs.Add(@"X:\SetupAddIns\Upgrade\32Bit");
            selDirs.Add(@"X:\SetupAddIns\Upgrade\64Bit");
            selDirs.Add(@"X:\SqlServerTypes");
            selDirs.Add(@"X:\SqlServerTypes\x64");
            selDirs.Add(@"X:\SqlServerTypes\x86");
            selDirs.Add(@"X:\SRV.PrintFormats");
            selDirs.Add(@"X:\SRV.Reports");
            selDirs.Add(@"X:\sv");
            selDirs.Add(@"X:\Temp");
            selDirs.Add(@"X:\tr");
            selDirs.Add(@"X:\x64");
            selDirs.Add(@"X:\x86");
            selDirs.Add(@"X:\zh-cn");
            selDirs.Add(@"X:\zh-tw");


            return selDirs;
        }
        private List<string> GetExcludeFiles()
        {
            List<string> selDirs = new List<string>();
            selDirs.Add(@"X:\axent.ico");
            selDirs.Add(@"X:\ADEPTSDATA.ico");
            selDirs.Add(@"X:\AeroWizard.dll");
            selDirs.Add(@"X:\AeroWizard.xml");
            selDirs.Add(@"X:\app.config");
            selDirs.Add(@"X:\Aspose.Cells.dll");
            selDirs.Add(@"X:\atACC.Tools.exe");
            selDirs.Add(@"X:\atACC.Tools.pdb");
            selDirs.Add(@"X:\AtCryptoGraphy2.dll");
            selDirs.Add(@"X:\AtCryptoGraphy2.pdb");
            selDirs.Add(@"X:\AtCryptoGraphy2.xml");
            selDirs.Add(@"X:\AtCryptoGraphy2_old.DLL");
            selDirs.Add(@"X:\BarcodePrint.pdb");
            selDirs.Add(@"X:\bizacc.ico");
            selDirs.Add(@"X:\Certificate.rdlc");
            selDirs.Add(@"X:\CertificateSub.rdlc");

            selDirs.Add(@"X:\CommonExtensions.pdb");
            selDirs.Add(@"X:\CrystalDecisions.CrystalReports.Engine.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.ClientDoc.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.CommLayer.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.CommonControls.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.CommonObjectModel.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.Controllers.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.CubeDefModel.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.DataDefModel.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.DataSetConversion.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.ObjectFactory.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.Prompting.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.ReportDefModel.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportAppServer.XmlSerialize.dll");
            selDirs.Add(@"X:\CrystalDecisions.ReportSource.dll");
            selDirs.Add(@"X:\CrystalDecisions.Shared.dll");
            selDirs.Add(@"X:\CrystalDecisions.Windows.Forms.dll");
            selDirs.Add(@"X:\CrystalDecisions.Shared.xml");
            selDirs.Add(@"X:\CrystalDecisions.ReportSource.xml");

            selDirs.Add(@"X:\DataTransfer.pdb");
            selDirs.Add(@"X:\datatransicon.ico");
            selDirs.Add(@"X:\datapos.ico");
            selDirs.Add(@"X:\DATAEX.ico");

            selDirs.Add(@"X:\DB Corrector.pdb");
            selDirs.Add(@"X:\DB Corrector.vshost.exe");
            selDirs.Add(@"X:\DB Corrector.vshost.exe.config");
            selDirs.Add(@"X:\DB Corrector.vshost.exe.manifest");
            selDirs.Add(@"X:\DotmatrixPrint.dll");
            selDirs.Add(@"X:\DotNetZip.dll");
            selDirs.Add(@"X:\DotNetZip.pdb");
            selDirs.Add(@"X:\DotNetZip.xml");
            selDirs.Add(@"X:\DPIcon.ico");

            selDirs.Add(@"X:\Emgu.CV.dll");
            selDirs.Add(@"X:\Emgu.CV.UI.dll");
            selDirs.Add(@"X:\Emgu.CV.UI.xml");
            selDirs.Add(@"X:\Emgu.CV.World.DLL");
            selDirs.Add(@"X:\Emgu.CV.World.xml");
            selDirs.Add(@"X:\Emgu.CV.xml");
            selDirs.Add(@"X:\Emgu.Util.dll");
            selDirs.Add(@"X:\Emgu.Util.xml");
            selDirs.Add(@"X:\EntityFramework.DLL");
            selDirs.Add(@"X:\EntityFramework.SqlServer.dll");
            selDirs.Add(@"X:\EntityFramework.SqlServer.xml");
            selDirs.Add(@"X:\EntityFramework.xml");
            selDirs.Add(@"X:\EPPlus.dll");
            selDirs.Add(@"X:\EPPlus.xml");

            selDirs.Add(@"X:\ERP.ADM.Masters.pdb");

            selDirs.Add(@"X:\ERP.ADM.Reports.pdb");

            selDirs.Add(@"X:\ERP.ADM.Tools.pdb");

            selDirs.Add(@"X:\ERP.ANI.Masters.pdb");

            selDirs.Add(@"X:\ERP.ANI.Reports.pdb");

            selDirs.Add(@"X:\ERP.ANI.Settings.pdb");

            selDirs.Add(@"X:\ERP.ANI.Transactions.pdb");

            selDirs.Add(@"X:\ERP.AutoBackupProcess.pdb");
            selDirs.Add(@"X:\ERP.AutoBackupProcess.exe");
            selDirs.Add(@"X:\ERP.AutoBackupProcess.exe.config");

            selDirs.Add(@"X:\ERP.Common.pdb");
            selDirs.Add(@"X:\ERP.CRM.Masters.pdb");
            selDirs.Add(@"X:\ERP.CRM.ORM.pdb");
            selDirs.Add(@"X:\ERP.CRM.Reports.pdb");
            selDirs.Add(@"X:\ERP.CRM.Tasks.pdb");
            selDirs.Add(@"X:\ERP.CRM.Transactions.pdb");
            selDirs.Add(@"X:\ERP.CRM.UI.pdb");

            selDirs.Add(@"X:\ERP.CommonMessages.pdb");


            selDirs.Add(@"X:\ERP.HTL.Masters.pdb");

            selDirs.Add(@"X:\ERP.HTL.ORM.pdb");

            selDirs.Add(@"X:\ERP.HTL.Reports.pdb");

            selDirs.Add(@"X:\ERP.HTL.Transactions.pdb");

            selDirs.Add(@"X:\ERP.HTL.UI.pdb");
            selDirs.Add(@"X:\ERP.HTL.UI.vshost.exe");
            selDirs.Add(@"X:\ERP.HTL.UI.vshost.exe.config");
            selDirs.Add(@"X:\ERP.HTL.UI.vshost.exe.manifest");

            selDirs.Add(@"X:\ERP.Payroll.pdb");

            selDirs.Add(@"X:\ERP.Production.pdb");

            selDirs.Add(@"X:\ERP.ProductionORM.pdb");

            selDirs.Add(@"X:\ERP.ServiceManagement.pdb");
            selDirs.Add(@"X:\ERP.Tools.exe");
            selDirs.Add(@"X:\ERP.UI.Branch.exe.config");

            selDirs.Add(@"X:\ERP.UI.pdb");
            selDirs.Add(@"X:\ERP.UI.vshost.exe");
            selDirs.Add(@"X:\ERP.UI.vshost.exe.config");
            selDirs.Add(@"X:\ERP.UI.vshost.exe.manifest");

            selDirs.Add(@"X:\ERP.POS.UI.pdb");
            selDirs.Add(@"X:\ERP.POS.UI.vshost.exe");
            selDirs.Add(@"X:\ERP.POS.UI.vshost.exe.config");
            selDirs.Add(@"X:\ERP.POS.UI.vshost.exe.manifest");

            selDirs.Add(@"X:\ERPFramework.pdb");

            selDirs.Add(@"X:\ERPFramework.UserControls.pdb");

            selDirs.Add(@"X:\ERPInstaller.dll");

            selDirs.Add(@"X:\ERPORM.pdb");

            selDirs.Add(@"X:\EwayBill.pdb");
            selDirs.Add(@"X:\Firebase.dll");
            selDirs.Add(@"X:\Firebase.Storage.dll");
            selDirs.Add(@"X:\Firebase.xml");
            selDirs.Add(@"X:\FirebaseTest.exe");
            selDirs.Add(@"X:\FirebaseTest.exe.config");
            selDirs.Add(@"X:\FireSharp.Serialization.JsonNet.dll");
            selDirs.Add(@"X:\Flash.ocx");
            selDirs.Add(@"X:\FlashControlV71.dll");
            selDirs.Add(@"X:\Greensoft.TlvLib.dll");
            selDirs.Add(@"X:\GSTR1_Excel_Workbook_Template_V1.6.xlsx");
            selDirs.Add(@"X:\GSTR3B_Excel_Utility_V4.1.xlsm");

            selDirs.Add(@"X:\GSTReturn.pdb");

            selDirs.Add(@"X:\Import.pdb");
            selDirs.Add(@"X:\Import.vshost.exe");
            selDirs.Add(@"X:\Import.vshost.exe.config");
            selDirs.Add(@"X:\Import.vshost.exe.manifest");
            selDirs.Add(@"X:\InstallUtil.vshost.exe");
            selDirs.Add(@"X:\InstallUtil.vshost.exe.manifest");
            selDirs.Add(@"X:\Interop.WIA.dll");
            selDirs.Add(@"X:\LiteDB.dll");
            selDirs.Add(@"X:\LiteDB.xml");
            selDirs.Add(@"X:\Lanoviz.ico");

            selDirs.Add(@"X:\LocalORM.pdb");
            selDirs.Add(@"X:\log4net.dll");
            selDirs.Add(@"X:\MasScript.sql");
            selDirs.Add(@"X:\Microsoft.Office.Interop.Excel.dll");
            selDirs.Add(@"X:\Microsoft.ReportViewer.Common.dll");
            selDirs.Add(@"X:\Microsoft.ReportViewer.DataVisualization.dll");
            selDirs.Add(@"X:\Microsoft.ReportViewer.ProcessingObjectModel.dll");
            selDirs.Add(@"X:\Microsoft.ReportViewer.WinForms.dll");
            selDirs.Add(@"X:\Microsoft.ReportViewer.WinForms.xml");
            selDirs.Add(@"X:\microsoft.sqlserver.batchparser.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.BatchParserClient.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.ConnectionInfo.DLL");
            selDirs.Add(@"X:\Microsoft.SqlServer.ConnectionInfoExtended.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.Diagnostics.STrace.DLL");
            selDirs.Add(@"X:\Microsoft.SqlServer.Dmf.Common.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.Management.Sdk.Sfc.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.RegSvrEnum.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.ServiceBrokerEnum.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.Smo.DLL");
            selDirs.Add(@"X:\Microsoft.SqlServer.SmoExtended.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.SqlClrProvider.DLL");
            selDirs.Add(@"X:\Microsoft.SqlServer.SqlEnum.dll");
            selDirs.Add(@"X:\Microsoft.SqlServer.SqlTDiagM.DLL");
            selDirs.Add(@"X:\Microsoft.SqlServer.Types.dll");
            selDirs.Add(@"X:\Microsoft.Threading.Tasks.dll");
            selDirs.Add(@"X:\Microsoft.Threading.Tasks.Extensions.Desktop.dll");
            selDirs.Add(@"X:\Microsoft.Threading.Tasks.Extensions.Desktop.xml");
            selDirs.Add(@"X:\Microsoft.Threading.Tasks.Extensions.dll");
            selDirs.Add(@"X:\Microsoft.Threading.Tasks.Extensions.xml");
            selDirs.Add(@"X:\Microsoft.Threading.Tasks.xml");
            selDirs.Add(@"X:\Microsoft.Vbe.Interop.dll");
            selDirs.Add(@"X:\Microsoft.VisualStudio.HostingProcess.Utilities.Sync.dll");
            selDirs.Add(@"X:\MobileLog.txt");
            selDirs.Add(@"X:\Maxyra.ico");

            selDirs.Add(@"X:\MobileSync.pdb");
            selDirs.Add(@"X:\MySql.Data.DLL");
            selDirs.Add(@"X:\netstandard.dll");
            //selDirs.Add(@"X:\Newtonsoft.Json.dll");
            //selDirs.Add(@"X:\Newtonsoft.Json.pdb");
            //selDirs.Add(@"X:\Newtonsoft.Json.xml");
            selDirs.Add(@"X:\OEM.ico");
            selDirs.Add(@"X:\OEMData.dll");
            selDirs.Add(@"X:\OEMDatan.dll");
            selDirs.Add(@"X:\OEMDataPOS.dll");
            selDirs.Add(@"X:\OEMDataBZ.dll");
            selDirs.Add(@"X:\OEMDataAX.dll");
            selDirs.Add(@"X:\OEMDataDT.dll");
            selDirs.Add(@"X:\OEMDataPOS_BI.dll");
            selDirs.Add(@"X:\OEMImage.dll");
            selDirs.Add(@"X:\OEMImage.pdb");
            selDirs.Add(@"X:\office.dll");
            selDirs.Add(@"X:\PaytmChecksum.DLL");

            selDirs.Add(@"X:\PDTUpdate.pdb");

            selDirs.Add(@"X:\POSCorrector.pdb");
            selDirs.Add(@"X:\POSCorrector.vshost.exe");
            selDirs.Add(@"X:\POSCorrector.vshost.exe.config");
            selDirs.Add(@"X:\POSCorrector.vshost.exe.manifest");
            selDirs.Add(@"X:\PRSCartSync.exe");
            selDirs.Add(@"X:\PRSCartSync.exe.config");
            selDirs.Add(@"X:\PRSCartSync.pdb");

            selDirs.Add(@"X:\RMS.pdb");
            selDirs.Add(@"X:\RMS.vshost.exe.config");
            selDirs.Add(@"X:\RMS.vshost.exe.manifest");
            selDirs.Add(@"X:\Release Note.pdf");
            selDirs.Add(@"X:\Release Note Copy.pdf");

            selDirs.Add(@"X:\SettingsDb.sdf");
            selDirs.Add(@"X:\ShockwaveFlashObjects.dll");
            selDirs.Add(@"X:\stdole.dll");
            selDirs.Add(@"X:\StockCounter.exe");
            selDirs.Add(@"X:\StockCounter.exe.config");
            selDirs.Add(@"X:\StockRec.exe");
            selDirs.Add(@"X:\StockRec.pdb");
            selDirs.Add(@"X:\StockRec.vshost.exe");
            selDirs.Add(@"X:\StockRec.vshost.exe.manifest");
            selDirs.Add(@"X:\StockRec.exe.config");
            selDirs.Add(@"X:\StockRec.vshost.exe.config");
            selDirs.Add(@"X:\Syncfusion.Licensing.dll");
            selDirs.Add(@"X:\SQLMaker.exe");
            selDirs.Add(@"X:\SQLMaker.pdb");
            selDirs.Add(@"X:\System.Collections.dll");
            selDirs.Add(@"X:\System.Data.Common.dll");
            selDirs.Add(@"X:\System.Data.SqlServerCe.DLL");
            selDirs.Add(@"X:\System.Diagnostics.Debug.dll");
            selDirs.Add(@"X:\System.Diagnostics.DiagnosticSource.dll");
            selDirs.Add(@"X:\System.Diagnostics.DiagnosticSource.xml");
            selDirs.Add(@"X:\System.Diagnostics.StackTrace.dll");
            selDirs.Add(@"X:\System.Diagnostics.Tracing.dll");
            selDirs.Add(@"X:\System.Globalization.Extensions.dll");
            selDirs.Add(@"X:\System.IO.Compression.dll");
            selDirs.Add(@"X:\System.IO.Compression.FileSystem.dll");
            selDirs.Add(@"X:\System.IO.dll");
            selDirs.Add(@"X:\System.Management.dll");
            selDirs.Add(@"X:\System.Net.Http.dll");
            selDirs.Add(@"X:\System.Net.Http.Extensions.dll");
            selDirs.Add(@"X:\System.Net.Http.Extensions.xml");
            selDirs.Add(@"X:\System.Net.Http.Primitives.dll");
            selDirs.Add(@"X:\System.Net.Http.Primitives.xml");
            selDirs.Add(@"X:\System.Net.Primitives.dll");
            selDirs.Add(@"X:\System.Net.Sockets.dll");
            selDirs.Add(@"X:\System.Reactive.dll");
            selDirs.Add(@"X:\System.Reactive.xml");
            selDirs.Add(@"X:\System.Runtime.dll");
            selDirs.Add(@"X:\System.Runtime.Extensions.dll");
            selDirs.Add(@"X:\System.Runtime.InteropServices.dll");
            selDirs.Add(@"X:\System.Runtime.InteropServices.RuntimeInformation.dll");
            selDirs.Add(@"X:\System.Runtime.Serialization.Primitives.dll");
            selDirs.Add(@"X:\System.Runtime.Serialization.Xml.dll");
            selDirs.Add(@"X:\System.Security.Cryptography.Algorithms.dll");
            selDirs.Add(@"X:\System.Security.SecureString.dll");
            selDirs.Add(@"X:\System.Threading.Overlapped.dll");
            selDirs.Add(@"X:\System.Threading.Tasks.dll");
            selDirs.Add(@"X:\System.ValueTuple.dll");
            selDirs.Add(@"X:\System.Xml.XPath.XDocument.dll");
            selDirs.Add(@"X:\tmp.prn");
            selDirs.Add(@"X:\UIRun.exe");
            selDirs.Add(@"X:\UpdateAccount.exe");
            selDirs.Add(@"X:\UpdateAccount.exe.config");

            selDirs.Add(@"X:\UpgradeHelper.pdb");
            selDirs.Add(@"X:\UpgradeHelper.vshost.exe");
            selDirs.Add(@"X:\UpgradeHelper.vshost.exe.config");
            selDirs.Add(@"X:\UpgradeHelper.vshost.exe.manifest");
            selDirs.Add(@"X:\Upgrader.exe");
            selDirs.Add(@"X:\Upgrader.exe.config");
            selDirs.Add(@"X:\Upgrader.pdb");
            selDirs.Add(@"X:\Upgrade_Old.zip");
            selDirs.Add(@"X:\UserCreation.sql");
            selDirs.Add(@"X:\Vyavahar.ico");
            selDirs.Add(@"X:\wiaaut.dll");
            selDirs.Add(@"X:\ZedGraph.DLL");
            selDirs.Add(@"X:\ZedGraph.xml");
            selDirs.Add(@"X:\zkemkeeper.dll");
            selDirs.Add(@"X:\zxing.dll");
            selDirs.Add(@"X:\zxing.presentation.dll");
            selDirs.Add(@"X:\zxing.presentation.xml");
            selDirs.Add(@"X:\zxing.xml");
            selDirs.Add(@"X:\LiveUpdater.exe");
            selDirs.Add(@"X:\LiveUpdater-new.exe");
            selDirs.Add(@"X:\update.ico");
            selDirs.Add(@"X:\SqlLocalDB.exe");
            return selDirs;

        }
        private void UpdateRDLCVersion(string sFolder)
        {
            string[] files = Directory.GetFiles(sFolder, "*.rdlc");
            int iCount = 0;
            foreach (var file in files)
            {
                string sData = File.ReadAllText(file);

                int iFromIndex = sData.IndexOf("<ReportParametersLayout>");
                int iToIndex = sData.IndexOf("</ReportParametersLayout>");
                string sRemove = "";
                if (iFromIndex != -1)
                {
                    sRemove = sData.Substring(iFromIndex, iToIndex - iFromIndex + "</ReportParametersLayout>".Length);
                    sData = sData.Replace(sRemove, "");
                    sData = sData.Replace("<Report xmlns=\"http://schemas.microsoft.com/sqlserver/reporting/2016/01/reportdefinition\" xmlns:rd=\"http://schemas.microsoft.com/SQLServer/reporting/reportdesigner\">", "<Report xmlns:rd=\"http://schemas.microsoft.com/SQLServer/reporting/reportdesigner\" xmlns=\"http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition\">");
                    sData = sData.Replace("<ReportSections>", "");
                    sData = sData.Replace("<ReportSection>", "");
                    sData = sData.Replace("</ReportSections>", "");
                    sData = sData.Replace("</ReportSection>", "");
                    File.WriteAllText(file, sData);
                    iCount++;
                }

            }
            //MessageBox.Show(iCount + " Reports Updated", Text);
        }
    }
}
