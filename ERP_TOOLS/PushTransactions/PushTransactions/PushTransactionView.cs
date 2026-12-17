using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PushTransactions
{
    public partial class PushTransactionView : Form
    {

        #region Constructor
        public PushTransactionView()
        {
            InitializeComponent();
        }
        #endregion
        #region private methods
        public bool DownloadMasters()
        {
            string sConnectionString = @"Server=" + txtservername.Text + ";Integrated Security=False;User ID=atuser;Password=at123;database=" + txtDestinationDb.Text + ";";
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spDownloadMiniumumMasterDatas";
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 50);
                    _param.Value = "[" + txtSourceDb.Text + "].[dbo]";
                    command.Parameters.Add(_param);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }


        }
        private bool PushSalesData()
        {
            string sConnectionString= @"Server=" + txtservername.Text + ";Integrated Security=False;User ID=atuser;Password=at123;database=" + txtSourceDb.Text + ";";
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spPushTransaction";
                    command.CommandTimeout = 0;
                    SqlParameter _paramDatabase = new SqlParameter("DatabaseName", SqlDbType.VarChar, 50);
                    _paramDatabase.Value = "[" + txtDestinationDb.Text + "].[dbo]";
                    command.Parameters.Add(_paramDatabase);
                    SqlParameter _paramFromDate = new SqlParameter("FromDate", SqlDbType.DateTime);
                    _paramFromDate.Value = dtfrom.Value;
                    command.Parameters.Add(_paramFromDate);
                    SqlParameter _paramToDate = new SqlParameter("ToDate", SqlDbType.DateTime);
                    _paramToDate.Value = dtto.Value;
                    command.Parameters.Add(_paramToDate);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private bool PushPurchaseData()
        {
            string sConnectionString = @"Server=" + txtservername.Text + ";Integrated Security=False;User ID=atuser;Password=at123;database=" + txtSourceDb.Text + ";";
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spPushPurchaseInvoice";
                    command.CommandTimeout = 0;
                    SqlParameter _paramDatabase = new SqlParameter("DatabaseName", SqlDbType.VarChar, 50);
                    _paramDatabase.Value = "[" + txtDestinationDb.Text + "].[dbo]";
                    command.Parameters.Add(_paramDatabase);
                    SqlParameter _paramFromDate = new SqlParameter("FromDate", SqlDbType.DateTime);
                    _paramFromDate.Value = dtfrom.Value;
                    command.Parameters.Add(_paramFromDate);
                    SqlParameter _paramToDate = new SqlParameter("ToDate", SqlDbType.DateTime);
                    _paramToDate.Value = dtto.Value;
                    command.Parameters.Add(_paramToDate);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private bool PushSalesReturnData()
        {
            string sConnectionString = @"Server=" + txtservername.Text + ";Integrated Security=False;User ID=atuser;Password=at123;database=" + txtSourceDb.Text + ";";
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spPushSalesReturn";
                    command.CommandTimeout = 0;
                    SqlParameter _paramDatabase = new SqlParameter("DatabaseName", SqlDbType.VarChar, 50);
                    _paramDatabase.Value = "[" + txtDestinationDb.Text + "].[dbo]";
                    command.Parameters.Add(_paramDatabase);
                    SqlParameter _paramFromDate = new SqlParameter("FromDate", SqlDbType.DateTime);
                    _paramFromDate.Value = dtfrom.Value;
                    command.Parameters.Add(_paramFromDate);
                    SqlParameter _paramToDate = new SqlParameter("ToDate", SqlDbType.DateTime);
                    _paramToDate.Value = dtto.Value;
                    command.Parameters.Add(_paramToDate);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private bool PushPurchaseReturnData()
        {
            string sConnectionString = @"Server=" + txtservername.Text + ";Integrated Security=False;User ID=atuser;Password=at123;database=" + txtSourceDb.Text + ";";
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spPushPurchaseReturn";
                    command.CommandTimeout = 0;
                    SqlParameter _paramDatabase = new SqlParameter("DatabaseName", SqlDbType.VarChar, 50);
                    _paramDatabase.Value = "[" + txtDestinationDb.Text + "].[dbo]";
                    command.Parameters.Add(_paramDatabase);
                    SqlParameter _paramFromDate = new SqlParameter("FromDate", SqlDbType.DateTime);
                    _paramFromDate.Value = dtfrom.Value;
                    command.Parameters.Add(_paramFromDate);
                    SqlParameter _paramToDate = new SqlParameter("ToDate", SqlDbType.DateTime);
                    _paramToDate.Value = dtto.Value;
                    command.Parameters.Add(_paramToDate);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        #endregion
        #region Events
        private void PushTransactionView_Load(object sender, EventArgs e)
        {
            txtservername.Text = Properties.Settings.Default.ServerName;
            txtSourceDb.Text = Properties.Settings.Default.SourceDb;
            txtDestinationDb.Text = Properties.Settings.Default.DestinationDb;
            dtfrom.Value = DateTime.Now;
            dtto.Value = DateTime.Now;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ServerName = txtservername.Text;
            Properties.Settings.Default.SourceDb = txtSourceDb.Text;
            Properties.Settings.Default.DestinationDb = txtDestinationDb.Text;
            Properties.Settings.Default.Save();
            MessageBox.Show("Settings Saved!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(txtservername.Text.Trim()=="")
            {
                errPrvdr.SetError(txtservername, "Server Name must be selected!");
                txtservername.Focus();
                return;
            }
            if(txtSourceDb.Text.Trim()=="")
            {
                errPrvdr.SetError(txtSourceDb, "Source Database must be selected!");
                txtSourceDb.Focus();
                return;
            }
            if(txtDestinationDb.Text.Trim()=="")
            {
                errPrvdr.SetError(txtDestinationDb, "Destination Database must be selected!");
                txtDestinationDb.Focus();
                return;
            }
            try
            {
                if (PushSalesData())
                {
                    MessageBox.Show("Sales Data updated!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDownloadMasterData_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show(@"Are you sure to download master datas 
                from source database this will replace all master datas? ","Download Masters",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                try
                {
                    if (DownloadMasters())
                    {
                        MessageBox.Show("All master datas downloaded!");
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        #endregion

        private void btnUpdatePurchase_Click(object sender, EventArgs e)
        {
            if (txtservername.Text.Trim() == "")
            {
                errPrvdr.SetError(txtservername, "Server Name must be selected!");
                txtservername.Focus();
                return;
            }
            if (txtSourceDb.Text.Trim() == "")
            {
                errPrvdr.SetError(txtSourceDb, "Source Database must be selected!");
                txtSourceDb.Focus();
                return;
            }
            if (txtDestinationDb.Text.Trim() == "")
            {
                errPrvdr.SetError(txtDestinationDb, "Destination Database must be selected!");
                txtDestinationDb.Focus();
                return;
            }
            try
            {
                if (PushPurchaseData())
                {
                    MessageBox.Show("Purchase Data updated!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateSalesReturn_Click(object sender, EventArgs e)
        {
            if (txtservername.Text.Trim() == "")
            {
                errPrvdr.SetError(txtservername, "Server Name must be selected!");
                txtservername.Focus();
                return;
            }
            if (txtSourceDb.Text.Trim() == "")
            {
                errPrvdr.SetError(txtSourceDb, "Source Database must be selected!");
                txtSourceDb.Focus();
                return;
            }
            if (txtDestinationDb.Text.Trim() == "")
            {
                errPrvdr.SetError(txtDestinationDb, "Destination Database must be selected!");
                txtDestinationDb.Focus();
                return;
            }
            try
            {
                if (PushSalesReturnData())
                {
                    MessageBox.Show("Sales Return Data updated!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdatePurchaseRet_Click(object sender, EventArgs e)
        {
            if (txtservername.Text.Trim() == "")
            {
                errPrvdr.SetError(txtservername, "Server Name must be selected!");
                txtservername.Focus();
                return;
            }
            if (txtSourceDb.Text.Trim() == "")
            {
                errPrvdr.SetError(txtSourceDb, "Source Database must be selected!");
                txtSourceDb.Focus();
                return;
            }
            if (txtDestinationDb.Text.Trim() == "")
            {
                errPrvdr.SetError(txtDestinationDb, "Destination Database must be selected!");
                txtDestinationDb.Focus();
                return;
            }
            try
            {
                if (PushPurchaseReturnData())
                {
                    MessageBox.Show("Purchase Return Data updated!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
