using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using atACCORM;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
namespace PRSCartSync
{
    public partial class PRSCartMain : Form
    {
        ToolStripMenuItem menuItemShow;
        #region Constructor
        public PRSCartMain()
        {
            InitializeComponent();
        }
        #endregion
        #region Private Methods
        private void PopulateCombos()
        {
            if (Properties.Settings.Default.ServerName.Trim()=="") { return; }
            if (Properties.Settings.Default.DataBaseName.Trim()== "") { return; }
            try
            {
                atACCContextEntities db = atContext.CreateContext();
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
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void populateAllDatabases()
        {
            if (txtServerName.Text.Trim() == "") { errPrvdr.SetError(cmbDatabases, "Server name must be entered!");return; }
            DataTable dtDatabases = new DataTable();
            string sql = @"SELECT [name] FROM master.dbo.sysdatabases WHERE dbid > 4 ";
            using (SqlConnection con = new SqlConnection(@"Server=" + txtServerName.Text + ";Integrated security=SSPI;database=master;"))
            {
                con.Open();
                try
                {
                    SqlDataAdapter dad = new SqlDataAdapter(sql, con);
                    dad.Fill(dtDatabases);
                    cmbDatabases.DataSource = dtDatabases;
                    cmbDatabases.DisplayMember = "name";
                    cmbDatabases.ValueMember = "name";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private void SaveSettings()
        {
            Properties.Settings.Default.ServerName = txtServerName.Text;
            Properties.Settings.Default.DataBaseName = cmbDatabases.Text;
            Properties.Settings.Default.FirebasePath = txtFirebasePath.Text;
            Properties.Settings.Default.FirebaseStorage = txtFirebaseStorage.Text;
            Properties.Settings.Default.Items = chkitems.Checked;
            Properties.Settings.Default.CompanyID = txtCompanyID.Text;
            Properties.Settings.Default.UpdateImages = chkImages.Checked;
            if (cmbFinancialPeriod.SelectedValue != null)
            {
                Properties.Settings.Default.FinancialPeriodID = cmbFinancialPeriod.SelectedValue.ToString().ToInt32();
            }
            if (cmbLoginBranch.SelectedValue != null)
            {
                Properties.Settings.Default.LoginBranchID = cmbLoginBranch.SelectedValue.ToString().ToInt32();
            }
            Properties.Settings.Default.SyncOrders = chkSyncOrder.Checked;
            Properties.Settings.Default.Save();
        }
        private void ReloadSettings()
        {
            txtServerName.Text = Properties.Settings.Default.ServerName;
            cmbDatabases.Text = Properties.Settings.Default.DataBaseName;
            txtFirebasePath.Text = Properties.Settings.Default.FirebasePath;
            txtFirebaseStorage.Text = Properties.Settings.Default.FirebaseStorage;
            chkitems.Checked = Properties.Settings.Default.Items;
            txtCompanyID.Text = Properties.Settings.Default.CompanyID;
            chkImages.Checked = Properties.Settings.Default.UpdateImages;
            try
            {
                cmbFinancialPeriod.SelectedValue = Properties.Settings.Default.FinancialPeriodID;
                cmbLoginBranch.SelectedValue = Properties.Settings.Default.LoginBranchID;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            chkSyncOrder.Checked = Properties.Settings.Default.SyncOrders;
        }
        private bool ValidateUI()
        {
            if (Properties.Settings.Default.CompanyID.Trim() == "")
            {
                errPrvdr.SetError(txtCompanyID, "CompanyID can't be blank!");
                return false;
            }

            if (Properties.Settings.Default.ServerName.Trim() == "")
            {
                errPrvdr.SetError(cmbDatabases, "Server name must be entered!");
                return false;
            }
            if (Properties.Settings.Default.DataBaseName.Trim() == "")
            {
                errPrvdr.SetError(txtServerName, "Database must be selected!");
                return false;
            }
            if (Properties.Settings.Default.FirebasePath.Trim() == "")
            {
                errPrvdr.SetError(txtFirebasePath, "Firebase path must be entered!");
                return false;
            }
            if (Properties.Settings.Default.LoginBranchID == 0)
            {
                errPrvdr.SetError(cmbLoginBranch, "Login branch must be selected!");
                return false;
            }
            if (Properties.Settings.Default.FinancialPeriodID == 0)
            {
                errPrvdr.SetError(cmbFinancialPeriod, "Financial period must be selected!");
                return false;
            }
            return true;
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
        #endregion
        #region events
        private void btnFill_Click(object sender, EventArgs e)
        {
            populateAllDatabases();
        }
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            SaveSettings();
            if (MessageBox.Show("Settings Saved, please restart Mobile Sync exe to take effect") == DialogResult.OK)
            {
                this.Close();
            }
        }
        private void PRSCartMain_Load(object sender, EventArgs e)
        {
            CreateContextMenu();
            ReloadSettings();
            PopulateCombos();
            try
            {
                cmbFinancialPeriod.SelectedValue = Properties.Settings.Default.FinancialPeriodID;
                cmbLoginBranch.SelectedValue = Properties.Settings.Default.LoginBranchID;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void txtServerName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                SendKeys.Send("{Tab}");
            }
        }
        private void cmbDatabases_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
             
                SendKeys.Send("{Tab}");
            }
        }

        private void txtFirebasePath_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SendKeys.Send("{Tab}");
            }
        }
        private void txtFirebaseStorage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SendKeys.Send("{Tab}");
            }
        }
        private void txtFirebaseCompany_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SendKeys.Send("{Tab}");
            }
        }
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            AdminVerficationView frmAdm = new AdminVerficationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (!frmAdm.blnSucess)
                {
                    return;
                }
            }
            else
            {
                return;
            }
            if (!ValidateUI()) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                FireHelper.initFirebase();
                if (chkitems.Checked)
                {
                    await FireHelper.AddCategories();
                    await FireHelper.AddGroups();
                    FireHelper.LoadItems();
                    await FireHelper.AddItems(chkImages.Checked);
                }
                MessageBox.Show("Datas Updated...");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }
        private async void btnInitialize_Click(object sender, EventArgs e)
        {
            AdminVerficationView frmAdm = new AdminVerficationView();
            if(frmAdm.ShowDialog()==DialogResult.OK)
            {
                if(!frmAdm.blnSucess)
                {
                    return;
                }
            }
            else
            {
                return;
            }
            if (!ValidateUI()) { return; }
            try
            {
                if(MessageBox.Show("Are you sure to initialize database!","PRSCart",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.No)
                {
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                FireHelper.initFirebase();
                if (chkitems.Checked)
                {
                    FireHelper.LoadItems();
                    await FireHelper.InitializeItems(chkImages.Checked);
                    await FireHelper.AddCompany();
                    await FireHelper.AddCategories();
                    await FireHelper.AddGroups();
                }
                MessageBox.Show("Datas Initialized...");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }
        #endregion

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnAddCompany_Click(object sender, EventArgs e)
        {
            AdminVerficationView frmAdm = new AdminVerficationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (!frmAdm.blnSucess)
                {
                    return;
                }
            }
            else
            {
                return;
            }
            this.Cursor = Cursors.WaitCursor;
            FireHelper.initFirebase();
            await FireHelper.AddCompany();
            this.Cursor = Cursors.Arrow;
            MessageBox.Show("New Company Created!");
        }
    }
}
