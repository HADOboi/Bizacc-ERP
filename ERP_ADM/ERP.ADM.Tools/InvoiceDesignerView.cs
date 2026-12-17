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
using System.IO;
using System.Xml;
using LocalORM;
using System.Diagnostics;
using DotmatrixPrint;
namespace atACC.ADM.Tools
{
    public partial class InvoiceDesignerView : FormBase
    {
        
        #region Constructor
        public InvoiceDesignerView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            sdb = new SettingsDbEntities();
            lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = false;
            aniHelper = new ANIHelper();
            lblFormatCap.Visible = GlobalFunctions.blnFormatSelectionInPrint;
            cmbFormat.Visible = GlobalFunctions.blnFormatSelectionInPrint;
            cmbFormat.SelectedIndex = 0;
        }
        public InvoiceDesignerView(int _ModuleID)
        {
            InitializeComponent();
            ModuleID = _ModuleID;
            db = atContext.CreateContext();
            sdb = new SettingsDbEntities();
            lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = false;
            aniHelper = new ANIHelper();
            lblFormatCap.Visible = GlobalFunctions.blnFormatSelectionInPrint;
            cmbFormat.Visible = GlobalFunctions.blnFormatSelectionInPrint;
            cmbFormat.SelectedIndex = 0;
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        SettingsDbEntities sdb;
        ANIHelper aniHelper;
        List<InvoiceDesignForm> entInvoiceDesignForms;
        List<MasterValue> entSaleOrPurchaseTypes;
        InvoiceDesigner entInvoiceDesigner;
        CommonLibClasses objLib = new CommonLibClasses();
        Process process;
        int ModuleID =0;
        bool PayrollManagement;
        bool ServiceManagement;
        bool HotelManagement;
        bool ProductionManagement;
        enum ENModuleID
        {
            AccountingandInventory = 1,
            PayrollManagement = 2,
            ServiceManagement = 3,
            HotelManagement = 4,
            ProductionManagement =5
        }
        List<InvoiceDesignForm> entAccountingInventoryInvoice;
        List<InvoiceDesignForm> entPayrollInvoice;
        List<InvoiceDesignForm> entServiceInvoice;
        List<InvoiceDesignForm> entHotelInvoice;
        List<InvoiceDesignForm> entProductionInvoice;

        #endregion

        #region Populate Events
        private void PopulateModuleList()
        {
            var items = new[] {
                      new { Text = "All", ID = "0" },
                      new { Text = "Accounting and Inventory", ID = "1" },
                      new { Text = "Payroll Management", ID = "2" },
                      new { Text = "Service Management", ID = "3" },
                      new { Text = "Hotel Management", ID = "4" },
                      new { Text = "Production Management", ID = "5" },
                       };
            var newitems = items.Where(x => (PayrollManagement == true || x.ID != "2") &&
                                            (ServiceManagement == true || x.ID != "3") &&
                                            (HotelManagement == true || x.ID != "4") &&
                                            (ProductionManagement == true || x.ID != "5")).ToList();

            cmbModules.DisplayMember = "Text";
            cmbModules.ValueMember = "ID";
            cmbModules.DataSource = newitems.ToList();

            if (ModuleID == 0)
            {
                cmbModules.SelectedIndex = cmbModules.FindStringExact("All"); 
            }
            if(ModuleID == 1)
            {
                cmbModules.SelectedIndex = cmbModules.FindStringExact("Accounting and Inventory"); 
            }
            if (ModuleID == 2)
            {
                cmbModules.SelectedIndex = cmbModules.FindStringExact("Payroll Management");
            }
            if (ModuleID == 3)
            {
                cmbModules.SelectedIndex = cmbModules.FindStringExact("Service Management");
            }
            if (ModuleID == 4)
            {
                cmbModules.SelectedIndex = cmbModules.FindStringExact("Hotel Management");
            }
            if (ModuleID == 5)
            {
                cmbModules.SelectedIndex = cmbModules.FindStringExact("Production Management");
            }
        }
        
        private ENModuleID GetModuleFromPrintFormatName(string sName)
        {     
            if (entAccountingInventoryInvoice.Any(x => x.TransactionName == sName))
                return ENModuleID.AccountingandInventory;
            else if (entPayrollInvoice.Any(x => x.TransactionName == sName))
                return ENModuleID.PayrollManagement;
            else if (entServiceInvoice.Any(x => x.TransactionName == sName))
                return ENModuleID.ServiceManagement;
            else if (entHotelInvoice.Any(x => x.TransactionName == sName))
                return ENModuleID.HotelManagement;
            else if (entProductionInvoice.Any(x => x.TransactionName == sName))
                return ENModuleID.ProductionManagement;
            else
                return ENModuleID.AccountingandInventory;
        }

        private void LoadModulewiseInvoices()
        {
            entAccountingInventoryInvoice = db.InvoiceDesignForms.Where(x => x.id <= 35 || x.id == 64 || x.id == 65 || x.id == 66 || x.id == 76 || x.id == 77).OrderBy(x => x.TransactionName).ToList();
            entPayrollInvoice = db.InvoiceDesignForms.Where(x => x.id >= 36 && x.id <= 45).OrderBy(x => x.TransactionName).ToList();
            entServiceInvoice = db.InvoiceDesignForms.Where(x => x.id >= 46 && x.id <= 48).OrderBy(x => x.TransactionName).ToList();
            entHotelInvoice = db.InvoiceDesignForms.Where(x => x.id >= 49 && x.id <= 60).OrderBy(x => x.TransactionName).ToList();
            entProductionInvoice = db.InvoiceDesignForms.Where(x => x.id >= 62 && x.id <= 63).OrderBy(x => x.TransactionName).ToList();
        }

        private void populateEntities()
        {
            try
            {
                if (cmbModules.SelectedValue == null) return;
                if (cmbModules.SelectedValue == "0")
                {
                    entInvoiceDesignForms = entAccountingInventoryInvoice;
                    if (PayrollManagement == true)
                    {
                        entInvoiceDesignForms = entInvoiceDesignForms.Union(entPayrollInvoice).ToList();
                    }
                    if (ServiceManagement == true)
                    {
                        entInvoiceDesignForms = entInvoiceDesignForms.Union(entServiceInvoice).ToList();
                    }
                    if (HotelManagement == true)
                    {
                        entInvoiceDesignForms = entInvoiceDesignForms.Union(entHotelInvoice).ToList();
                    }
                }
                if (cmbModules.SelectedValue == "1")
                {
                    entInvoiceDesignForms = entAccountingInventoryInvoice;
                }
                if (cmbModules.SelectedValue == "2")
                {
                    entInvoiceDesignForms = entPayrollInvoice;
                }
                if (cmbModules.SelectedValue == "3")
                {
                    entInvoiceDesignForms = entServiceInvoice;
                }
                if (cmbModules.SelectedValue == "4")
                {
                    entInvoiceDesignForms = entHotelInvoice;
                }
                if (cmbModules.SelectedValue == "5")
                {
                    entInvoiceDesignForms = entProductionInvoice;
                }
                entInvoiceDesignForms = entInvoiceDesignForms.OrderBy(x => x.TransactionName).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTypeValues()
        {
            try
            {
                string selectedTransaction = lstTransactionType.SelectedItem.ToString2();
                string strTransactionType = db.InvoiceDesignForms.Where(x => x.TransactionName == selectedTransaction).Select(x => x.TransactionType).SingleOrDefault().ToString2();
                if (strTransactionType == "1")
                {
                    lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = true;
                    //entSaleOrPurchaseTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPurchaseType)).ToList();
                    entSaleOrPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
                    objLib.fnFillCombo(ref cmbSalesOrPurchaseType, entSaleOrPurchaseTypes, "Description", "id");
                    cmbSalesOrPurchaseType.SelectedValue = (int)ENMVMTPurchaseType.None;
                }
                else if (strTransactionType == "2")
                {
                    lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = true;
                    //entSaleOrPurchaseTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSalesType)).ToList();
                    entSaleOrPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
                    objLib.fnFillCombo(ref cmbSalesOrPurchaseType, entSaleOrPurchaseTypes, "Description", "id");
                    cmbSalesOrPurchaseType.SelectedValue = (int)ENMVMTSalesType.None;
                }
                else if (strTransactionType == "3")
                {
                    lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = true;
                    //entSaleOrPurchaseTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.MTReceiptType)).ToList();
                    entSaleOrPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTReceiptType);
                    objLib.fnFillCombo(ref cmbSalesOrPurchaseType, entSaleOrPurchaseTypes, "Description", "id");
                    cmbSalesOrPurchaseType.SelectedValue = (int)ENMVMTReceiptType.None;
                }
                else if (strTransactionType == "4")
                {
                    lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = true;
                    //entSaleOrPurchaseTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPaymentType)).ToList();
                    entSaleOrPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPaymentType);
                    objLib.fnFillCombo(ref cmbSalesOrPurchaseType, entSaleOrPurchaseTypes, "Description", "id");
                    cmbSalesOrPurchaseType.SelectedValue = (int)ENMVMTPaymentType.None;
                }
                else if (strTransactionType == "0")
                {
                    lblTypeWise.Visible = cmbSalesOrPurchaseType.Visible = false;
                }
                try
                {
                    ReloadDetails();
                }
                catch  { }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateList()
        {
            try
            {
                lstTransactionType.Items.Clear();
                foreach (InvoiceDesignForm designForm in entInvoiceDesignForms)
                {
                    lstTransactionType.Items.Add(designForm.TransactionName);
                }
				if(lstTransactionType.Items.Count > 0) { lstTransactionType.SelectedIndex = 0; }
            }
           catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateTypes()
        {
            try
            {
                cmbSalesOrPurchaseType.DataSource = entSaleOrPurchaseTypes;
                cmbSalesOrPurchaseType.DisplayMember = "Description";
                cmbSalesOrPurchaseType.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateReportTypes()
        {
            try
            {
                CmbReportTypewise.Items.Add("RDLC");
                CmbReportTypewise.Items.Add("Crystal Report");
                if (GlobalFunctions.blnEnableDotmatrixInvoicePrinting)
                {
                    CmbReportTypewise.Items.Add("Dotmatrix");
                }
                CmbReportTypewise.SelectedIndex = 0;
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Private Methods
        private void PopulatePrinter()
        {
            DataTable Dt = new DataTable();
            DataColumn dcName = new DataColumn("Name");
            Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["Name"] = printer;
                Dt.Rows.Add(newRow);
            }
            cmbPrinter.DataSource = null;
            cmbPrinter.DisplayMember = "Name";
            cmbPrinter.ValueMember = "Name";
            cmbPrinter.DataSource = Dt;

        }
        private void PopulateFormatNames()
        {
            List<PrintFormatName> formats = sdb.PrintFormatNames.ToList();
            cmbFormat.Items.Clear();
            cmbFormat.DataSource = formats;
            cmbFormat.DisplayMember = "FormatName";
            cmbFormat.ValueMember = "id";
        }
        private InvoiceDesigner GetCurrentFileFormat()
        {
            string strTransactionType = lstTransactionType.SelectedItem.ToString2();
            int iSaleOrPurchaseType = cmbSalesOrPurchaseType.SelectedValue.ToString2().ToInt32();
            if(!cmbSalesOrPurchaseType.Visible)
            {
                iSaleOrPurchaseType = 0;
            }
            int iReportType = CmbReportTypewise.Text == "RDLC" ? 0 : (CmbReportTypewise.Text == "Dotmatrix" ? 1 : 2);
            int iFormatID = cmbFormat.SelectedIndex;
            return sdb.InvoiceDesigners.Where(x => (x.TransactionTypeName == strTransactionType
            && x.SalesOrPurchaseType == iSaleOrPurchaseType && x.ReportType == iReportType
            && x.FormatID==iFormatID
            && x.DbName==GlobalFunctions.DatabaseName
            )).Select(x => x).SingleOrDefault();

        }
        private List<InvoiceDesigner> GetCurrentFileFormats()
        {
            string strTransactionType = lstTransactionType.SelectedItem.ToString2();            
            return sdb.InvoiceDesigners.Where(x => (x.TransactionTypeName == strTransactionType                        
            && x.DbName == GlobalFunctions.DatabaseName
            )).Select(x => x).ToList();
        }
        private int getMax()
        {
            int iMax = 0;
            if (sdb.InvoiceDesigners.ToList().Count > 0)
            {
                iMax = sdb.InvoiceDesigners.Max(x => x.id);
            }
            return iMax + 1;
        }
        private void RemoveCurrentFormat()
        {
            try
            {
                List<InvoiceDesigner> CurrentFormats = GetCurrentFileFormats();
                if (CurrentFormats != null)
                {
                    foreach (InvoiceDesigner CurrentFormat in CurrentFormats)
                    {
                        sdb.InvoiceDesigners.DeleteObject(CurrentFormat);
                    }                    
                    sdb.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgCurrentFormatRemoved);
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void UpdateCurrentFormat(string FileName)
        {
            if (cmbSalesOrPurchaseType.Visible)
            {
                if (cmbSalesOrPurchaseType.SelectedValue == null)
                {
                    errPrvdr.SetError(cmbSalesOrPurchaseType, MessageKeys.MsgSalesOrPurchaseTypeMustBeSelected);
                    return;
                }
            }
			if(cmbPrinter.SelectedValue == null && cmbPrinter.Text != "")
            {
                errPrvdr.SetError(cmbPrinter, MessageKeys.MsgPrinterMustBeSelected);
                return;
            }
            InvoiceDesigner CurrentFormat = GetCurrentFileFormat();
            InvoiceDesigner invoiceDesigner;
            if (CurrentFormat == null)  // in case of New Format
            {
                invoiceDesigner = new InvoiceDesigner();
                invoiceDesigner.id = getMax();
            }
            else
            {
                invoiceDesigner = CurrentFormat;
            }
            invoiceDesigner.PrinterName = cmbPrinter.Text;
            invoiceDesigner.TransactionTypeName = lstTransactionType.SelectedItem.ToString2();
            if (cmbSalesOrPurchaseType.Visible)
            {
                invoiceDesigner.SalesOrPurchaseType = cmbSalesOrPurchaseType.SelectedValue.ToString2().ToInt32();
            }
            else
            {
                invoiceDesigner.SalesOrPurchaseType = 0;
            }
            invoiceDesigner.ReportType = CmbReportTypewise.Text=="RDLC"?0:(CmbReportTypewise.Text == "Dotmatrix" ?1:2);
            invoiceDesigner.FormatPath = FileName;
            invoiceDesigner.FormatID = cmbFormat.SelectedIndex;
            invoiceDesigner.DbName = GlobalFunctions.DatabaseName;
            if (CurrentFormat == null)  // in case of New Format
            {
                sdb.InvoiceDesigners.AddObject(invoiceDesigner);
            }
            else
            {
                sdb.ObjectStateManager.ChangeObjectState(invoiceDesigner, EntityState.Modified);
            }

            sdb.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgUpdated);

        }
        private void ReloadDetails()
        {
            InvoiceDesigner entDesign = GetCurrentFileFormat();
			lblReportPath.Text = "";
			if(entDesign == null) { return; }
            lblReportPath.Text = entDesign == null ? "" : entDesign.FormatPath;
            cmbPrinter.SelectedValue = entDesign.PrinterName == null ? "" : entDesign.PrinterName;
        }
    #endregion

        #region Form Events
        private void GraphicalDesignerView_Load(object sender, EventArgs e)
        {
            sdb = new SettingsDbEntities();
            PayrollManagement = db.Modules.Where(x => x.id == 3).FirstOrDefault().status.toBool();
            ServiceManagement = db.Modules.Where(x => x.id == 4).FirstOrDefault().status.toBool();
            HotelManagement = db.Modules.Where(x => x.id == 9).FirstOrDefault().status.toBool();
            ProductionManagement = db.Modules.Where(x => x.id == 10).FirstOrDefault().status.toBool();
            LoadModulewiseInvoices();
            populateEntities(); 
            PopulateModuleList();
            
            if (ModuleID != 0)
            {
                cmbModules.Enabled = false;
            }
            PopulatePrinter();
            PopulateFormatNames();
            PopulateList();
            PopulateReportTypes();
            PopulateTypes();
       }
        private void cmbModules_SelectedValueChanged(object sender, EventArgs e)
        {
            
        }
        private void cmbModules_SelectedIndexChanged(object sender, EventArgs e)
        {
            populateEntities();
            PopulateList();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSetFormat_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg. Title = MessageKeys.MsgBrowseReportFiles;
            openDlg. CheckFileExists = true;
            openDlg.CheckPathExists=true;
            if (CmbReportTypewise.Text == "RDLC")
            {
                openDlg.DefaultExt = "rdlc";
                openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            }
            else if (CmbReportTypewise.Text == "Dotmatrix")
            {
                openDlg.DefaultExt = "xml";
                openDlg.Filter = "rdlc files (*.xml)|*.xml";
            }
            else
            {
                openDlg.DefaultExt = "rpt";
                openDlg.Filter = "Print Format files (*.rpt)|*.rpt";
            }
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                lblReportPath.Text = openDlg.FileName;
                UpdateCurrentFormat(lblReportPath.Text);
            }  
        }
        private bool OpenReportFile(string sFileName,bool blnWaitForExit)
        {
           process  = new Process();
            if (blnWaitForExit)
            {
                process.Exited -= new EventHandler(process_Exited);
                process.Exited += new EventHandler(process_Exited);
            }
            if (CmbReportTypewise.Text == "RDLC")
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
                if (!File.Exists(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe"))
                {
                    atMessageBox.Show(MessageKeys.MsgReportBuilderNotInstalledPleaseContactAdministrator);
                    return false;
                }
                ProcessStartInfo startInfo = new ProcessStartInfo(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe", "\"" + sFileName + "\"");
                process.StartInfo = startInfo;
                process.Start();
                process.WaitForExit();
                lblReportPath.Text = sFileName;
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToSetThisFormatAsDefaultFormat, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return false;
                }
                UpdateCurrentFormat(lblReportPath.Text);
            }
            else
            {
                ProcessStartInfo startInfo = new ProcessStartInfo(sFileName);
                process.StartInfo = startInfo;
                process.Start();
                process.WaitForExit();
                lblReportPath.Text = sFileName;
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToSetThisFormatAsDefaultFormat, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return false;
                }
                UpdateCurrentFormat(lblReportPath.Text);
            }
            return true;
        }

        void process_Exited(object sender, EventArgs e)
        {
            if (lblReportPath.Text == "") { return; }
            if (atMessageBox.Show(MessageKeys.MsgDoYouWantToSetThisFormatAsDefaultFormat, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            UpdateCurrentFormat(lblReportPath.Text);
        }
        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = MessageKeys.MsgCreateNewReport;
            if (CmbReportTypewise.Text == "RDLC")
            {
                saveDlg.DefaultExt = "rdlc";
                saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
                saveDlg.FilterIndex = 2;
                saveDlg.RestoreDirectory = true;
                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    string sTransactionName = lstTransactionType.SelectedItem.ToString2();
                    InvoiceDesignForm invoiceDesignerForm = db.InvoiceDesignForms.Where(x => x.TransactionName == sTransactionName).SingleOrDefault();
                    if (invoiceDesignerForm == null)
                    {
                        atMessageBox.Show(MessageKeys.MsgInvoiceEntryNotFoundInMasterTablePleaseContactYourAdministrator);
                        return;
                    }
                    if (invoiceDesignerForm.MasFileRDLC == "")
                    {
                        atMessageBox.Show(MessageKeys.MsgMasterFileNameNotSetInMasterTablePleaseContactYourAdministrator);
                        return;
                    }
                    string sMasFilePath = "";
                    ENModuleID module = GetModuleFromPrintFormatName(sTransactionName);
                    switch (module)
                    {
                        case ENModuleID.AccountingandInventory:
                            sMasFilePath = Application.StartupPath + "\\ANI.PrintFormats\\MasFormats\\" + invoiceDesignerForm.MasFileRDLC;
                            break;
                        case ENModuleID.PayrollManagement:
                            sMasFilePath = Application.StartupPath + "\\PRS.PrintFormats\\" + invoiceDesignerForm.MasFileRDLC;
                            break;
                        case ENModuleID.ServiceManagement:
                            sMasFilePath = Application.StartupPath + "\\SRV.PrintFormats\\" + invoiceDesignerForm.MasFileRDLC;
                            break;
                        case ENModuleID.HotelManagement:
                            sMasFilePath = Application.StartupPath + "\\HTL.PrintFormats\\RDLC\\" + invoiceDesignerForm.MasFileRDLC;
                            break;
                        case ENModuleID.ProductionManagement:
                            sMasFilePath = Application.StartupPath + "\\PRD.PrintFormats\\RDLC\\" + invoiceDesignerForm.MasFileRDLC;
                            break;
                        default:
                            break;
                    }
                    
                    File.Copy(sMasFilePath, saveDlg.FileName);
                    if (!OpenReportFile(saveDlg.FileName, true))
                    {
                        return;
                    }
                }
            }
            else if (CmbReportTypewise.Text== "Dotmatrix")
            {
               DotmatrixDesignView frm = new DotmatrixDesignView();
               frm.Show();
            }
            else
            {
                saveDlg.DefaultExt = "rpt";
                saveDlg.Filter = "rpt files (*.rpt)|*.rpt";
                saveDlg.FilterIndex = 2;
                saveDlg.RestoreDirectory = true;
                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    string sTransactionName = lstTransactionType.SelectedItem.ToString2();
                    InvoiceDesignForm invoiceDesignerForm = db.InvoiceDesignForms.Where(x => x.TransactionName == sTransactionName).SingleOrDefault();
                    if (invoiceDesignerForm == null)
                    {
                        atMessageBox.Show(MessageKeys.MsgInvoiceEntryNotFoundInMasterTablePleaseContactYourAdministrator);
                        return;
                    }
                    if (invoiceDesignerForm.MasFileRDLC == "")
                    {
                        atMessageBox.Show(MessageKeys.MsgMasterFileNameNotSetInMasterTablePleaseContactYourAdministrator);
                        return;
                    }
                    string sMasFilePath = Application.StartupPath + "\\ANI.PrintFormats\\MasFormatsCrystal\\" + invoiceDesignerForm.MasFileCrystal;
                    ENModuleID module = GetModuleFromPrintFormatName(sTransactionName);
                    switch (module)
                    {
                        case ENModuleID.AccountingandInventory:
                            sMasFilePath = Application.StartupPath + "\\ANI.PrintFormats\\MasFormatsCrystal\\" + invoiceDesignerForm.MasFileCrystal;
                            break;
                        case ENModuleID.PayrollManagement:
                            sMasFilePath = Application.StartupPath + "\\PRS.PrintFormats\\" + invoiceDesignerForm.MasFileCrystal;
                            break;
                        case ENModuleID.ServiceManagement:
                            sMasFilePath = Application.StartupPath + "\\SRV.PrintFormats\\" + invoiceDesignerForm.MasFileCrystal;
                            break;
                        case ENModuleID.HotelManagement:
                            sMasFilePath = Application.StartupPath + "\\HTL.PrintFormats\\Crystal Report\\" + invoiceDesignerForm.MasFileCrystal;
                            break;
                        case ENModuleID.ProductionManagement:
                            sMasFilePath = Application.StartupPath + "\\PRD.PrintFormats\\Crystal Report\\" + invoiceDesignerForm.MasFileCrystal;
                            break;
                        default:
                            break;
                    }
                    File.Copy(sMasFilePath, saveDlg.FileName);
                    if (!OpenReportFile(saveDlg.FileName, true))
                    {
                        return;
                    }
                }
            }
            
        }
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.InitialDirectory = @"D:\";
            opnDlg. Title = "Browse Report Files";
            opnDlg. CheckFileExists = true;
            opnDlg.CheckPathExists=true;
            if (CmbReportTypewise.Text == "RDLC")
            {
                opnDlg.DefaultExt = "rdlc";
                opnDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
                opnDlg.FilterIndex = 2;
                opnDlg.RestoreDirectory = true;
                opnDlg.ReadOnlyChecked = true;
                opnDlg.ShowReadOnly = true;
                if (opnDlg.ShowDialog() == DialogResult.OK)
                {
                    lblReportPath.Text = opnDlg.FileName;
                    OpenReportFile(lblReportPath.Text, true);
                }
            }
            else if (CmbReportTypewise.Text == "Dotmatrix")
            {
                opnDlg.DefaultExt = "xml";
                opnDlg.Filter = "Print Format files (*.xml)|*.xml";

                opnDlg.FilterIndex = 2;
                opnDlg.RestoreDirectory = true;
                opnDlg.ReadOnlyChecked = true;
                opnDlg.ShowReadOnly = true;
                if (opnDlg.ShowDialog() == DialogResult.OK)
                {
                    lblReportPath.Text = opnDlg.FileName;
                }
            }
            else
            {
                opnDlg.DefaultExt = "rpt";
                opnDlg.Filter = "rpt files (*.rpt)|*.rpt";
                opnDlg.FilterIndex = 2;
                opnDlg.RestoreDirectory = true;
                opnDlg.ReadOnlyChecked = true;
                opnDlg.ShowReadOnly = true;
                if (opnDlg.ShowDialog() == DialogResult.OK)
                {
                    lblReportPath.Text = opnDlg.FileName;
                    OpenReportFile(lblReportPath.Text, true);
                }
            }
             
        }
        private void lstTransactionType_MouseClick(object sender, MouseEventArgs e)
        {

        }
        private void CmbTypewise_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ReloadDetails();
            }
            catch { }
        }
        private void lstTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateTypeValues();
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            UpdateCurrentFormat(lblReportPath.Text);
        }
        private void lblReportPath_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenReportFile(lblReportPath.Text,true);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor = Color.DarkGray;
        }
        private void cmbFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ReloadDetails();
            }
            catch { }
        }
        private void CmbReportTypewise_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ReloadDetails();
            }
            catch { }
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveCurrentFormat();
            try
            {
                ReloadDetails();
            }
            catch { }
        }
        #endregion

        private void btnClearCache_Click(object sender, EventArgs e)
        {
            PrintInvoiceHelper.ClearCache();
        }
    }
}
