using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.Common;
using atACCORM;
using Firebase.Database;

namespace PDTUpdate
{
    public partial class PDTUpdateView : Form
    {
        ToolStripMenuItem menuItemShow;
        public PDTUpdateView()
        {
            InitializeComponent();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                bool isError = false;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    SaveSettings();
                    FireHelper.LoadSettings();
                    if (!await FireHelper.UpdateItems())
                    {
                        MessageBox.Show("No  Records!");
                        isError = true;
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    File.WriteAllText(Application.StartupPath + "ErrorOnUpdateItems.txt",ex.Message);
                    isError = true;
                }
                try
                {
                    await FireHelper.UpdateCompany();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    File.WriteAllText(Application.StartupPath + "ErrorOnUpdateCompany.txt", ex.Message);
                    isError = true;
                }
                try
                {
                    await FireHelper.UpdateDepos();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    File.WriteAllText(Application.StartupPath + "ErrorOnUpdateDepos.txt", ex.Message);
                    isError = true;
                }
                try
                {
                    await FireHelper.UpdateInternationalBarcodes();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    File.WriteAllText(Application.StartupPath + "ErrorOnUpdateInternationalBarcode.txt", ex.Message);
                    isError = true;

                }
                if (!isError)
                {
                    MessageBox.Show("All items updated to server!", lblCaption.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Cursor = Cursors.Default;
            }
            catch(Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }
            
        }
        private void SaveSettings()
        {
            Properties.Settings.Default.ServerName = txtservername.Text;
            Properties.Settings.Default.DatabaseName = txtdatabasename.Text;
            Properties.Settings.Default.ConnectionID = txtconnectionid.Text;
            Properties.Settings.Default.AutoupdateStock = chkautoupdateStock.Checked;
            Properties.Settings.Default.AsOpeningStock = rdoAsOpeningStock.Checked;
            if (cmbFinancialPeriod.SelectedValue != null)
            {
                Properties.Settings.Default.FinancialPeriodID = cmbFinancialPeriod.SelectedValue.ToString().ToInt32();
            }
            if (cmbLoginBranch.SelectedValue != null)
            {
                Properties.Settings.Default.LoginBranchID = cmbLoginBranch.SelectedValue.ToString().ToInt32();
            }
            Properties.Settings.Default.Save();
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveSettings();
            FireHelper.LoadSettings();
            MessageBox.Show("Settings saved successfully.\nApplication will close now, please open again.", lblCaption.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();

            
        }

        private void PDTUpdateView_Load(object sender, EventArgs e)
        {
            

        }
        private void populateCombos()
        {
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
        private bool OpenConnection()
        {
            lblstatus.Text = "Connection Failed!";
            lblstatus.ForeColor = Color.Red;
            if(Properties.Settings.Default.ServerName.Trim()=="" || Properties.Settings.Default.DatabaseName.Trim()=="")
            {
                return false;
            }

            GlobalFunctions.DbUserName = "atuser";
            GlobalFunctions.DbPassword = "at123";
            GlobalFunctions.ServerName = Properties.Settings.Default.ServerName;
            GlobalFunctions.DatabaseName = Properties.Settings.Default.DatabaseName;
            
            atACC.CommonMessages.MessageKeys.MsgApplicationName = "PDTUPDATE";
            // MessageBox.Show(GlobalFunctions.DbUserName + "-" + GlobalFunctions.DbPassword + "-" + GlobalFunctions.ServerName + "-" + GlobalFunctions.DatabaseName);
            try
            {
                GlobalFunctions.GenerateEntityConnection();
                lblstatus.Text = "Connection Success...";
                lblstatus.ForeColor = Color.SeaGreen;
                
               
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.Message + " Error On Open Entity Connection");
                
                 Application.Exit();
            }
            return true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            try
            {
                FireHelper.ReplaceInValidChars();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to clear all data", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
                bool isError = false;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    SaveSettings();
                    FireHelper.LoadSettings();
                    if (!await FireHelper.DeleteItems())
                    {
                        MessageBox.Show("No  Records!");
                        isError = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    File.WriteAllText(Application.StartupPath + "ErrorOnUpdateItems.txt", ex.Message);
                    isError = true;
                }
                
                if (!isError)
                {
                    MessageBox.Show("All items Cleared!", lblCaption.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }
        }



        private void chkautoupdateStock_CheckedChanged(object sender, EventArgs e)
        {
            rdoAsOpeningStock.Enabled = rdoAsStockAdjustment.Enabled = chkautoupdateStock.Checked;
        }

        private void btnReadings_Click(object sender, EventArgs e)
        {
            ReadingsView view = new ReadingsView() {  Icon = this.Icon};
            view.ShowDialog();
        }

        private void PDTUpdateView_Shown(object sender, EventArgs e)
        {
            var exists = System.Diagnostics.Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1;
            if (exists)
            {
                MessageBox.Show("Apllication already running", "PDT Update");
                Close();
            }
            Cursor = Cursors.WaitCursor;
            try
            {

                FireHelper.LoadSettings();
                pnlFooter.Enabled = false;
                txtservername.Text = FireHelper.sServerName;
                txtdatabasename.Text = FireHelper.sDatabaseName;
                txtconnectionid.Text = FireHelper.sConnectionID;
                chkautoupdateStock.Checked = Properties.Settings.Default.AutoupdateStock;
                rdoAsOpeningStock.Checked = Properties.Settings.Default.AsOpeningStock;
                rdoAsStockAdjustment.Checked = !rdoAsOpeningStock.Checked;
                CreateContextMenu();
                if (OpenConnection())
                {
                    populateCombos();

                    cmbLoginBranch.SelectedValue = Properties.Settings.Default.LoginBranchID;
                    cmbFinancialPeriod.SelectedValue = Properties.Settings.Default.FinancialPeriodID;

                    if (Properties.Settings.Default.AutoupdateStock)
                    {
                        if (Properties.Settings.Default.FinancialPeriodID == 0) { return; }
                        if (Properties.Settings.Default.LoginBranchID == 0) { return; }
                        GlobalFunctions.LoginLocationID = Properties.Settings.Default.LoginBranchID;
                        GlobalFunctions.CurrentFiscalPeriodID = Properties.Settings.Default.FinancialPeriodID;
                        GlobalFunctions.LoginUserID = (int)ENLoginUser.Admin;
                        GlobalFunctions.LoginSessionID = (new ANIHelper()).GetSessionID(GlobalFunctions.LoginUserID);
                        GlobalFunctions.entCurrentLocations = GlobalFunctions2.entCurrentLocations = (new ANIHelper()).GetBranchIDs(GlobalFunctions.LoginLocationID);
                        GlobalFunctions.fnLoadANISettings();
                        FireHelper.SubscribeStockReading(this);
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
                pnlFooter.Enabled = true;
            }
        }



        
    }
    
}
