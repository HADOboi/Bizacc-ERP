using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Firebase.Database;
using Firebase.Database.Query;
using System.Reactive.Linq;
using Newtonsoft.Json.Linq;
using atACC.Common;
using atACC.CommonExtensions;

using atACCORM;
using LocalORM;
using System.IO;

namespace MobileSync
{
    public partial class MobileSync : Form
    {
        ToolStripMenuItem menuItemShow;
        public Point downPoint = Point.Empty;

        #region Constructor
        public MobileSync()
        {
            InitializeComponent();
        }
        #endregion
        #region private Methods
        private void ReloadSettings()
        {
            chkCompanyDetails.Checked = Properties.Settings.Default.CompanyDetails;
            chkusers.Checked = Properties.Settings.Default.Users;
            chkItemsAndStocks.Checked = Properties.Settings.Default.ItemsAndStocks;
            chkcustomers.Checked = Properties.Settings.Default.Customers;
            cmbFinancialPeriod.SelectedValue = Properties.Settings.Default.FinancialPeriodID;
            cmbLoginBranch.SelectedValue = Properties.Settings.Default.LoginBranchID;
            chkSyncOrders.Checked = Properties.Settings.Default.SyncOrders;
            chkSyncReceipt.Checked = Properties.Settings.Default.SyncReceipt;
            chkSyncSales.Checked = Properties.Settings.Default.SyncSales;
            txtDuration.Text = Properties.Settings.Default.ReportDuration.ToString();
            chkSyncReport.Checked = Properties.Settings.Default.SyncReportData;
            txtFirebaseStorage.Text = Properties.Settings.Default.FirebaseStorage;
            chkitemwiseDiscount.Checked = Properties.Settings.Default.ItemWiseDiscount;
            chkdisableprintbutton.Checked = Properties.Settings.Default.DisablePrintButton;
            chkReports.Checked = Properties.Settings.Default.Reports;
            if (Properties.Settings.Default.PrinterType==0)
            {
                rad4Inch2.Checked = false;
                rad3Inch.Checked = true;
                rad4InchPrinter.Checked = false;
                radA4.Checked = false;
            }
            else if(Properties.Settings.Default.PrinterType==1)
            {
                rad4Inch2.Checked = false;
                rad3Inch.Checked = false;
                rad4InchPrinter.Checked = true;
                radA4.Checked = false;
            }
            else if(Properties.Settings.Default.PrinterType==2)
            {
                rad4Inch2.Checked = false;
                rad3Inch.Checked = false;
                rad4InchPrinter.Checked = false;
                radA4.Checked = true;
            }
            else if(Properties.Settings.Default.PrinterType==3)
            {
                rad3Inch.Checked = false;
                rad4InchPrinter.Checked = false;
                radA4.Checked = false;
                rad4Inch2.Checked = true;
            }
            chkcreateNewCustomer.Checked = Properties.Settings.Default.CreateNewCustomer;
            // txtFirebasePath.Text = Properties.Settings.Default.FirebasePath;
            chkFreeIssue.Checked = Properties.Settings.Default.FreeIssue;
            chkSalesReturn.Checked = Properties.Settings.Default.SalesReturn;
            chkcodebasedbarcode.Checked = Properties.Settings.Default.CodeBasedBarcode;
            chkAskSyncDate.Checked = Properties.Settings.Default.AskSyncDateWhileOpening;
            
        }
        private void SaveSettings()
        {
            Properties.Settings.Default.CompanyDetails = chkCompanyDetails.Checked;
            Properties.Settings.Default.Users = chkusers.Checked;
            Properties.Settings.Default.ItemsAndStocks = chkItemsAndStocks.Checked;
            Properties.Settings.Default.Customers = chkcustomers.Checked;
            Properties.Settings.Default.SyncOrders = chkSyncOrders.Checked;
            Properties.Settings.Default.SyncSales = chkSyncSales.Checked;
            Properties.Settings.Default.SyncReceipt = chkSyncReceipt.Checked;
            Properties.Settings.Default.ReportDuration = txtDuration.Text.ToInt32();
            Properties.Settings.Default.SyncReportData = chkSyncReport.Checked;
            Properties.Settings.Default.Reports = chkReports.Checked;
            if (cmbLoginBranch.SelectedValue != null)
            {
                Properties.Settings.Default.LoginBranchID = cmbLoginBranch.SelectedValue.ToString().ToInt32();
            }
            if (cmbFinancialPeriod.SelectedValue != null)
            {
                Properties.Settings.Default.FinancialPeriodID = cmbFinancialPeriod.SelectedValue.ToString().ToInt32();
            }
            Properties.Settings.Default.FirebaseStorage = txtFirebaseStorage.Text;
            Properties.Settings.Default.FirebasePath = txtFirebasePath.Text;
            Properties.Settings.Default.ItemWiseDiscount = chkitemwiseDiscount.Checked;
            if(rad3Inch.Checked)
            {
                Properties.Settings.Default.PrinterType = 0;
            }
            else if(rad4InchPrinter.Checked)
            {
                Properties.Settings.Default.PrinterType = 1;
            }
            else if(radA4.Checked)
            {
                Properties.Settings.Default.PrinterType = 2;
            }
            else if(rad4Inch2.Checked)
            {
                Properties.Settings.Default.PrinterType = 3;
            }
            Properties.Settings.Default.DisablePrintButton = chkdisableprintbutton.Checked;
            Properties.Settings.Default.CreateNewCustomer = chkcreateNewCustomer.Checked;
            Properties.Settings.Default.FreeIssue = chkFreeIssue.Checked;
            Properties.Settings.Default.SalesReturn = chkSalesReturn.Checked;
            Properties.Settings.Default.CodeBasedBarcode = chkcodebasedbarcode.Checked;
            Properties.Settings.Default.AskSyncDateWhileOpening = chkAskSyncDate.Checked;
            Properties.Settings.Default.Save();
        }
        private void InitForm()
        {
            txtServerName.Text = FireHelper.sDefaultServerName;
            txtDatabaseName.Text = FireHelper.sDefaultDatabaseName;
            txtFirebaseCompany.Text = FireHelper.sFirebaseCompany;
            txtFirebasePath.Text = FireHelper.sFirebasePath;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                List<FinanPeriod> entFinancialPeriods = new List<FinanPeriod>();
                entFinancialPeriods = db.FinanPeriods.OrderBy(x => x.id).ToList();
                cmbFinancialPeriod.DisplayMember = "Name";
                cmbFinancialPeriod.ValueMember = "id";
                cmbFinancialPeriod.DataSource = entFinancialPeriods;
                List<Branch> entBranches = db.Branches.Where(x => x.isLoginBranch == true).OrderBy(x => x.Name).ToList();
                cmbLoginBranch.DataSource = entBranches;
                cmbLoginBranch.DisplayMember = "Name";
                cmbLoginBranch.ValueMember = "id";

                
            }
            
        }
        private void CreateContextMenu()
        {
            ContextMenuStrip menuStrip = new ContextMenuStrip();
             menuItemShow = new ToolStripMenuItem("Hide");
            menuItemShow.Click += MenuItemShow_Click; ;
            menuItemShow.Name = "Show";
            menuStrip.Items.Add(menuItemShow);
            ToolStripMenuItem menuItemExit = new ToolStripMenuItem("Exit");
            menuItemExit.Click += MenuItemExit_Click;
            menuItemExit.Name = "Exit";
            menuStrip.Items.Add(menuItemExit);
            notifyIcon1.ContextMenuStrip = menuStrip;
        }
        private void EnableControls(bool blnEnable)
        {
            foreach (Control item in panel1.Controls)
            {
                item.Enabled = blnEnable;
            }
            btnUpdateSettings.Enabled = blnEnable;
        }
        private void MenuItemShow_Click(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                menuItemShow.Text = "Show";
                this.Visible = false;
            }
            else
            {
                menuItemShow.Text = "Hide";
                this.Visible = true;
                this.WindowState = FormWindowState.Normal;
            }
        }
        private void MenuItemExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        #endregion
        #region Form Events
        private void MobileSync_Load(object sender, EventArgs e)
        {
            CreateContextMenu();
            InitForm();
            ReloadSettings();
            dtSyncDate.Value = FireHelper.dtSyncDate;
            String value = txtFirebaseCompany.Text;
            Char delimiter = '/';
            String[] substrings = value.Split(delimiter);
            foreach (var substring in substrings)
            lblAPIID.Text = substring;
            if(FireHelper.blnisRegistered)
            {
                grpSync.Enabled = true;
            }
            else
            {
                grpSync.Enabled = false;
                chkSyncOrders.Checked = false;
                chkSyncSales.Checked = false;
                chkSyncReceipt.Checked = false;
                chkSyncReport.Checked = false;
                
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {                
                if (txtServerName.Text == "" || txtDatabaseName.Text == "")
                {
                    MessageBox.Show("Default Server and Default Company Must be set on Settings!");
                    return;
                }
                if (txtFirebaseCompany.Text == "" || txtFirebasePath.Text == "")
                {
                    MessageBox.Show("Firebase Company and Firebase Path must be set!");
                    return;
                }
                if (cmbFinancialPeriod.SelectedValue == null)
                {
                    MessageBox.Show("Select Financial Period!");
                    return;
                }
                if (cmbLoginBranch.SelectedValue == null)
                {
                    MessageBox.Show("Select Login Branch!");
                    return;
                }

                lblStatus.Text = "Updating...";
                EnableControls(false);
                this.Cursor = Cursors.WaitCursor;

                string sResult = "";
                FireHelper.LoadStocks();
                FireHelper.LoadSalesTypes();
                if (chkusers.Checked)
                {
                    try
                    {
                        sResult += await FireHelper.AddAllUsers();
                        await FireHelper.AddAllDepos();
                        await FireHelper.AddSalesTypes();
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Exception on Users update.\n" + ex.Message);
                        UpdateLog(ex);
                        throw ex;
                    }
                }
                if (chkCompanyDetails.Checked)
                {
                    try
                    {
                        sResult += "," + await FireHelper.AddCompanyDetails();
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Exception on Company Update.\n" + ex.Message);
                        UpdateLog(ex);
                        throw ex;
                    }
                }
                if (chkItemsAndStocks.Checked)
                {
                    try
                    {
                        sResult += "," + await FireHelper.AddItems();
                        if(chkcodebasedbarcode.Checked)
                        {
                            await FireHelper.addItemBarcode();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Exception on Items Update.\n" + ex.Message);
                        UpdateLog(ex);
                        throw ex;
                    }
                }
                if (chkcustomers.Checked)
                {
                    try
                    {
                        sResult += "," + await FireHelper.AddCustomers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Exception on Customer Update.\n" + ex.Message);
                        UpdateLog(ex);
                        throw ex;
                    }
                }
                if (chkReports.Checked)
                {
                    try
                    {
                        sResult += await FireHelper.AddCategories();
                        sResult += await FireHelper.AddStocks();
                        sResult += await FireHelper.AddSalesReport();
                        sResult += await FireHelper.AddLedgers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Exception on Report Update.\n" + ex.Message);
                        UpdateLog(ex);
                        throw ex;
                    }
                }
                lblStatus.Text = "Updated Successfully.";
                this.Cursor = Cursors.Arrow;
                EnableControls(true);
            }
            catch (Exception ex)
            {
                atACCFramework.Common.ExceptionManager.Process(ex);
                EnableControls(false);
                lblStatus.Text = "";
                this.Cursor = Cursors.Arrow;
            }
        }
        private void UpdateLog(Exception newException)
        {
            DateTime dtCurrentTime = DateTime.Now;
            string sCurrentTime = dtCurrentTime.Year.ToString() + dtCurrentTime.Month.ToString() + dtCurrentTime.Day.ToString() + dtCurrentTime.Hour.ToString() + dtCurrentTime.Second.ToString();
            File.WriteAllText(Application.StartupPath + @"\ErrorLog" + sCurrentTime + ".txt", newException.Message);
            if (newException.InnerException != null)
            {
                File.WriteAllText(Application.StartupPath + @"\ErrorLogInnerException" + sCurrentTime + ".txt", newException.InnerException.Message);
            }
        }
        private void MobileSync_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }
        #endregion

        private void MobileSync_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                menuItemShow.Text = "Show";
                this.Visible = false;
            }
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            RegistrationView frm = new RegistrationView();
            frm.ShowDialog();
        }

        private void chkSyncReceipt_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SyncReceipt = chkSyncReceipt.Checked;
            Properties.Settings.Default.Save();
        }

        private void chkSyncSales_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SyncSales = chkSyncSales.Checked;
            Properties.Settings.Default.Save();
        }

        private void chkSyncOrders_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SyncOrders = chkSyncOrders.Checked;
            Properties.Settings.Default.Save();
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            SaveSettings();
            MessageBox.Show("Settings Saved", this.Text);
            MobileSync_Load(sender, e);            
        }

        private async void btnUpdateReportData_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "";
                this.Cursor = Cursors.WaitCursor;
                if (txtServerName.Text == "" || txtDatabaseName.Text == "")
                {
                    MessageBox.Show("Default Server and Default Company Must be set on Settings!");
                    return;
                }
                if (txtFirebaseCompany.Text == "" || txtFirebasePath.Text == "")
                {
                    MessageBox.Show("Firebase Company and Firebase Path must be set!");
                    return;
                }
                if (cmbFinancialPeriod.SelectedValue == null)
                {
                    MessageBox.Show("Select Financial Period!");
                    return;
                }
                if (cmbLoginBranch.SelectedValue == null)
                {
                    MessageBox.Show("Select Login Branch!");
                    return;
                }
                string sResult = "";
                await FireHelper.UpdateReports();
                lblStatus.Text = sResult + " Added to Mobile";


                this.Cursor = Cursors.Arrow;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                if(ex.InnerException!=null)
                {
                    MessageBox.Show(ex.InnerException.ToString());
                }
                UpdateLog(ex);
            }
         }

        private void txtDuration_KeyPress(object sender, KeyPressEventArgs e)
        {
            int n;
            bool _isNumber = int.TryParse(Char.ConvertFromUtf32(e.KeyChar), out n);
            if (_isNumber == false)
            {
                e.Handled = true;
            }
        }

        private void txtDuration_Validating(object sender, CancelEventArgs e)
        {
            errPrvdr.Clear();
            if (txtDuration.Text.ToInt32()<20)
            {
                errPrvdr.SetError(txtDuration, "Duration Can't be less than 20");
                e.Cancel = true;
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

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pnlMain_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }

        private void pnlMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }

        private void pnlMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }

        private void btnBarcodes_Click(object sender, EventArgs e)
        {
            BarcodePrintView frm = new BarcodePrintView();
            frm.ShowDialog();
        }

        private async void btnUpdateSettings_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSettings();
                this.Cursor = Cursors.WaitCursor;
                 await FireHelper.AddCompanyDetails();
                MessageBox.Show("Settings updated!");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception on Company Update " + ex.Message);
                UpdateLog(ex);
                throw ex;
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private async void btnUpdateImage_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Updating Images...";
                EnableControls(false);
                await FireHelper.addImages();
                lblStatus.Text = "";
                EnableControls(true);
                lblStatus.Text = "Images Updated Successfully.";
            }
            catch (Exception ex)
            {
                MessageBox.Show( ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
                lblStatus.Text = "";
                EnableControls(true);
            }
        }

        private void btnDeleteNode_Click(object sender, EventArgs e)
        {
            AdminVerificationView verif = new AdminVerificationView();
            if (verif.ShowDialog() == DialogResult.OK)
            {
                if (verif.blnisAdmin)
                {
                    DeleteNodeView frm = new DeleteNodeView();
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Invalid Password!");
                }
            }
        }

        private void MobileSync_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && e.Shift && e.KeyCode==Keys.F8)
            {
                btnDeleteNode.Visible = !btnDeleteNode.Visible;
                btnAddCountries.Visible = !btnAddCountries.Visible;
            }
        }

        private async void btnCountries_Click(object sender, EventArgs e)
        {
            await FireHelper.LoadCountries();
        }

    }
}
