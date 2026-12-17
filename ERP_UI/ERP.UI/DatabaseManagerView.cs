using atACC.Common;
using Microsoft.SqlServer.Management.Smo.Agent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACCFramework.Common;
using LocalORM;
using System.Runtime.Remoting.Contexts;
using System.Data.SqlServerCe;
using atACC.UI.SubForms;

namespace atACC.UI
{
    public partial class DatabaseManagerView : Form
    {

        public DatabaseManagerView()
        {
            InitializeComponent();
            GlobalFunctions.sWindowsAuthenticationConnectionString = "Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + GlobalFunctions.DatabaseName + ";";
            GlobalFunctions.sSqlAuthenticationConnectionString = @"Server=" + GlobalFunctions.ServerName + ";Integrated Security=False;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword + ";database=" + GlobalFunctions.DatabaseName + ";";
            GlobalFunctions.GenerateEntityConnection();
            lblCompany.Text =  GlobalFunctions.DatabaseName;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                int iAffected = sqlHelper.ExecuteNonQuery(txtSql.Text);
                atMessageBox.Show("Query executed successfully.\n" + iAffected + " rows affected.");
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message,MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTrans_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show("Are you sure to delete all transactions", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            if (atMessageBox.Show("This will delete all your transactions and it cannot be undone, continue", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.ExecuteProcedure("spDeleteAllTransactions");
            MessageBox.Show("Done");
        }

        private void btnDegrade_Click(object sender, EventArgs e)
        {
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.ExecuteNonQuery("update TB_ADM_Company set version = '19.0.1050.0'");

            var cs = "Data Source=" + Application.StartupPath + "\\SettingsDb.sdf; Password = atl@123"; ;
            using (SqlCeConnection con = new SqlCeConnection(cs))
            {
                using (SqlCeCommand cmd = new SqlCeCommand("update tblVersion Set version = '19.0.1050.0' ", con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            atMessageBox.Show("Done, Please reopen the application.");
            Application.Exit();
        }

        private void btnLocalDegrade_Click(object sender, EventArgs e)
        {
            var cs = "Data Source=" + Application.StartupPath + "\\SettingsDb.sdf; Password = atl@123"; ;
            using (SqlCeConnection con = new SqlCeConnection(cs))
            {
                using (SqlCeCommand cmd = new SqlCeCommand("update tblVersion Set version = '19.0.1050.0' ", con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            MessageBox.Show("Done");
        }

        private void btnUpdateFY_Click(object sender, EventArgs e)
        {
            new FinancialPeriodUpdateView().ShowDialog();
            Close();
        }
    }
}
