using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.Common;

using Microsoft.SqlServer.Management.Smo;
namespace atACC.ANI.Settings
{
    public partial class frmSelectCompany : FormBase
    {
        #region Private Variables

        #endregion

        #region Constructor
        public frmSelectCompany(string sServerName,string sDatabaseName)
        {
            InitializeComponent();
            cmbServer.Text = sServerName;
            PopulateCompanies();
            lstCompanies.SelectedItem = sDatabaseName;
        }
        #endregion

        #region Public Properties
        public string sDefaultServerName { get; set; }
        public string sDefaultDbName { get; set; }
        #endregion

        #region Private Methods
        private void PopulateCompanies()
        {
            try
            {
                if (cmbServer.Text.Trim() == "") 
                {
                    errorprvdr.SetError(cmbServer, MessageKeys.MsgServerNameMustBeSelected);
                    return; 
                }
				string connectionString = "Data Source=" + cmbServer.Text + "; Integrated Security=FALSE;User Id=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword;
                lstCompanies.Items.Clear();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT name from sys.databases", con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                if (isValidCompany(dr[0].ToString()))
                                lstCompanies.Items.Add(dr[0].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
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
        private bool SelectCompany()
        {
            try
            {
                errorprvdr.Clear();
                if (cmbServer.Text.Trim() == "")
                {
                    errorprvdr.SetError(cmbServer, MessageKeys.MsgServerNameMustBeSelected);
                    return false;
                }
                if (lstCompanies.SelectedItem == null)
                {
                    errorprvdr.SetError(lstCompanies, MessageKeys.MsgPleaseSelectACompany);
                    return false;
                }
                sDefaultServerName=cmbServer.Text;
                sDefaultDbName = lstCompanies.SelectedItem.ToString();
                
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
                cmbServer.Items.Clear();
                DataTable dtServers = SmoApplication.EnumAvailableSqlServers(true);
                foreach (DataRow drow in dtServers.Rows)
                {
                    cmbServer.Items.Add(drow["Name"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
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
                    PopulateCompanies();
                    this.Cursor = Cursors.Arrow;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void lstCompanies_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (!SelectCompany()) { return; }
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SelectCompany()) { return; }
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void frmOpenCompany_Load(object sender, EventArgs e)
        {
          
        }
        private void btnPopulateInstances_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                PopulateSqlServers();
                this.Cursor = Cursors.Arrow ;
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
                this.Cursor = Cursors.Arrow;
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
