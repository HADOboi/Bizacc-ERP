using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using atACCFramework;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using Microsoft.SqlServer.Management.Smo;
using LocalORM;
using System.Globalization;
using atACC.UI.UIClasses;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using atACCORM;

namespace atACC.UI
{
    public partial class frmOpenCompany : FormBase
    {
        #region Private Variables
        bool blnDisableEvent = false;
        #endregion
        #region Private Methods
        
        private void PopulateCompanies()
        {
            try
            {
                if (cmbServer.Text.Trim() == "") 
                {
                    errorprvdr.SetError(cmbServer,MessageKeys.MsgServerNameMustBeProvided);
                    return; 
                }
                lblStatus.Text = "Searching for Companies in Server...";
                lblStatus.Refresh();
                string connectionString = "Data Source=" + cmbServer.Text + "; Integrated Security=FALSE;User Id=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword;
                lstCompanies.Items.Clear();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT name from sys.databases order by name asc ", con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                if (isValidCompany(dr[0].ToString()) && isApplicationCompany(dr[0].ToString()))
                                {
                                    lstCompanies.Items.Add(dr[0].ToString());
                                }
                            }
                        }
                    }
                }
                if (lstCompanies.Items.Count > 0)
                {
                    lstCompanies.SelectedIndex = 0;
                    lblStatus.Text = lstCompanies.Items.Count + (lstCompanies.Items.Count <= 1 ? " Company" : " Companies");
                }
                else
                {
                    lblStatus.Text = "No Company";
                }
                lblStatus.Refresh();
                pnlFooter.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
                lblStatus.Text = string.Empty;
            }
        }
        private bool isValidCompany(string sCompanyName)
        {
            switch (sCompanyName)
            {
                case "master":
                    return false;
                case "tempdb":
                    return false;
                case "model":
                    return false;
                case "msdb":
                    return false;
                default:
                    return true;
            }
            
        }
        private bool isApplicationCompany(string sCompanyName)
        {
            string connectionString = @"Server=" + cmbServer.Text + ";Integrated Security=False;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword + ";database=" + sCompanyName  + ";";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch{}
                try
                {
                    
                    using (SqlCommand cmd = new SqlCommand("select name from sys.tables where  type='U' and name='TB_ADM_Company'", conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                return true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }

            return false;
        }
        private bool SelectCompany()
        {
            try
            {
                errorprvdr.Clear();
                
                if (GlobalFunctions.IsLocalDB)
                {
                    GlobalFunctions.ServerName = "(LocalDb)\\MSSQLLocalDB";
                    GlobalFunctions.DatabaseName = "LocalDb";
                    string sStartPath = Application.StartupPath.Last() == '\\' ? Application.StartupPath : Application.StartupPath + "\\";
                    GlobalFunctions.sWindowsAuthenticationConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + sStartPath + "Data\\ERPDb.mdf;Integrated Security=True";
                    GlobalFunctions.sSqlAuthenticationConnectionString = GlobalFunctions.sWindowsAuthenticationConnectionString;
                }
                else
                {
                    if (cmbServer.Text.Trim() == "")
                    {
                        errorprvdr.SetError(cmbServer, MessageKeys.MsgServerNameMustBeSelected);
                        return false;
                    }
                    if (lstCompanies.SelectedItem == null)
                    {
                        //errorprvdr.SetError(lstCompanies, "Please Select a Company!");
                        MessageBox.Show(MessageKeys.MsgPleaseSelectACompany);
                        return false;
                    }

                    GlobalFunctions.ServerName = cmbServer.Text;
                    GlobalFunctions.DatabaseName = lstCompanies.SelectedItem.ToString();
                    GlobalFunctions.sWindowsAuthenticationConnectionString = "Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + GlobalFunctions.DatabaseName + ";";
                    GlobalFunctions.sSqlAuthenticationConnectionString = @"Server=" + GlobalFunctions.ServerName + ";Integrated Security=False;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword + ";database=" + GlobalFunctions.DatabaseName + ";";
                }
                if (UICommon.isUpgradeRequired(false))
                {
                    if(UICommon.IsUpgradeForCompany)
                        if (atMessageBox.Show("Database Version is less than Application Version, Do you want to upgrade now?\n\nDatabase Version : \t    " + UICommon.GetVersionFormat(GlobalFunctions.DatabaseVersion) +"\nApplication Version: \t    " + UICommon.GetVersionFormat(GlobalFunctions.BuildVersion), MessageBoxButtons.YesNo) == DialogResult.No)
                            return false;
                    UICommon.UpgradeView(false);
                }
                if (GlobalFunctions.DatabaseVersion == "19.0.1001")
                {
                    MessageBox.Show("Upgrade not available for 19.0.1001 ", MessageKeys.MsgApplicationName);
                    return false;
                }
                GlobalFunctions.GenerateEntityConnection();

                if (UICommon.IsUpgradeForCompany)
                    UICommon.EncryptAllUserPasswords();

                using (SettingsDbEntities sdb = new SettingsDbEntities())
                {
                    ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
                    serverDetail.DefaultServer = cmbServer.Text;
                    sdb.ObjectStateManager.ChangeObjectState(serverDetail, EntityState.Modified);
                    sdb.SaveChanges();
                }
                
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateSqlServers()
        {
            try
            {
                blnDisableEvent = true;
                lblStatus.Text = "Searching for Available Servers...";
                lblStatus.Refresh();
                cmbServer.Items.Clear();
                DataTable dtServers = SmoApplication.EnumAvailableSqlServers(true);
                foreach (DataRow drow in dtServers.Rows)
                {
                    cmbServer.Items.Add(drow["Name"].ToString());
                }
                lblStatus.Text = cmbServer.Items.Count + " Server(s)";
                lblStatus.Refresh();
                blnDisableEvent = false;
            }
            catch (Exception ex)
            {
                lblStatus.Text = string.Empty;
                throw ex;
            }
        }
        private void CreateUser()
        {
            try
            {
                string sPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string sqlConnectionString = "Server=" + cmbServer.Text + ";Integrated security=SSPI;database=master;";
                string script = File.ReadAllText(sPath + "\\UserCreation.sql");
                // split script on GO command
                IEnumerable<string> commandStrings = Regex.Split(script, @"^\s*GO\s*$",
                                         RegexOptions.Multiline | RegexOptions.IgnoreCase);
                using (SqlConnection conn = new SqlConnection(sqlConnectionString))
                {
                    conn.Open();
                    try
                    {
                        foreach (string commandString in commandStrings)
                        {
                            if (commandString.Trim() != "")
                            {
                                using (var command = new SqlCommand(commandString, conn))
                                {
                                    try
                                    {
                                        command.ExecuteNonQuery();
                                    }
                                    catch (Exception)
                                    {

                                    }
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {

                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            catch { }
        }
        #endregion
        #region Constructor
        public frmOpenCompany()
        {
            if (GlobalFunctions.LanguageCulture == null)
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions.LanguageCulture);
            }
            InitializeComponent();
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
                cmbServer.Text = serverDetail.DefaultServer;
                GlobalFunctions.IsLocalDB = serverDetail.islocaldb ?? false;
            }
            lblStatus.Text = string.Empty;
            if(!GlobalFunctions.IsLocalDB && GlobalFunctions.POSMode && cmbServer.Text =="")
            {
                DatabaseTypeView view = new DatabaseTypeView();
                view.ShowDialog();
            }
        }
        #endregion
        #region private Events
        private void cmbServer_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Return)
                {
                    this.Cursor = Cursors.WaitCursor;
                    CreateUser();
                    PopulateCompanies();
                    this.Cursor = Cursors.Arrow;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void lstCompanies_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (!SelectCompany()) { this.Cursor = Cursors.Arrow; return; }
                this.Cursor = Cursors.Arrow;
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                this.Hide();
                if (!SelectCompany()) { this.Cursor = Cursors.Arrow; this.Show(); return; }
                this.Cursor = Cursors.Arrow;
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void frmOpenCompany_Load(object sender, EventArgs e)
        {
            if(GlobalFunctions.IsLocalDB)
            {
                btnOpen_Click(sender, e);
            }
        }
        private void btnPopulateInstances_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                PopulateSqlServers();
                if (cmbServer.Items.Count == 1)
                {
                    cmbServer.SelectedIndex = 0;
                    CreateUser();
                    PopulateCompanies();
                    lstCompanies.Focus();
                }
                else if (cmbServer.Items.Count > 1)
                {
                    cmbServer.Focus();
                    cmbServer.DroppedDown = true;
                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void btnCreateNewCompany_Click(object sender, EventArgs e)
        {
            if (cmbServer.Text.ToString() == string.Empty)
            {
                atMessageBox.Show(MessageKeys.MsgServerNameCannotBeBlank);
                return;
            }
            this.Hide();
            frmNewCompany frmNew = new frmNewCompany();
            if (frmNew.ShowDialog() == DialogResult.OK)
            {
                this.Show();
                this.Cursor = Cursors.WaitCursor;
                PopulateCompanies();
                foreach (var item in lstCompanies.Items)
                {
                    if(item.ToString2() == GlobalFunctions.DatabaseName)
                    {
                        lstCompanies.SelectedItem = item;
                        btnOpen_Click(sender, e);
                        break;
                    }
                }
                this.Cursor = Cursors.Arrow;
            }
            else
            {
                this.Show();
            }
        }
        private void lstCompanies_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void cmbServer_SelectedIndexChanged(object sender, EventArgs e)
        {
            GlobalFunctions.ServerName = cmbServer.Text;
            if (!blnDisableEvent)
            {
                this.Cursor = Cursors.WaitCursor;
                pnlFooter.Enabled = false;
                CreateUser();
                PopulateCompanies();
                this.Cursor = Cursors.Arrow;
            }
        }
        private void cmbServer_TextChanged(object sender, EventArgs e)
        {
            GlobalFunctions.ServerName = cmbServer.Text;
        }
        #endregion

        private void btnChangeSqlAuthentication_Click(object sender, EventArgs e)
        {

            //GlobalFunctions.ServerName = cmbServer.Text;
            //GlobalFunctions.DatabaseName = lstCompanies.SelectedItem.ToString2();
            //if(ORMProperties.ConnectionString == null)
            //{
            //    atMessageBox.Show("Please log in once and try again");
            //    return;
            //}
            //AdminVerificationView verificationView = new AdminVerificationView();
            //if (verificationView.ShowDialog() == DialogResult.OK)
            //{
            //    if (verificationView.blnSuccess)
            //    {
            SqlPasswordSettingView frm = new SqlPasswordSettingView();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {

                    }
            //    }
            //}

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

        private void frmOpenCompany_Shown(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();
            Application.DoEvents();
            if (cmbServer.Text.Trim() == string.Empty)
            {
                //PopulateSqlServers();
                //if (cmbServer.Items.Count == 1)
                //{
                //    cmbServer.SelectedIndex = 0;
                //    CreateUser();
                //    PopulateCompanies();
                //    lstCompanies.Focus();
                //}
                //else if(cmbServer.Items.Count > 1)
                //{                    
                //    cmbServer.Focus();
                //    cmbServer.DroppedDown = true;
                //}
            }
            else
            {
                PopulateCompanies();
                lstCompanies.Focus();
            }
            this.Cursor = Cursors.Arrow;
            
        }

        private void frmOpenCompany_Paint(object sender, PaintEventArgs e)
        {
            this.RoundCorner(50);
        }
    }
}
