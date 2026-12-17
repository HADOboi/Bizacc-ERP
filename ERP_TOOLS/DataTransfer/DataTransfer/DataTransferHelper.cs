using atACC.Common;
using atACC.CommonExtensions;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.EntityClient;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DataTransfer
{
    public class DataTransferHelper
    {
        #region public methods
        public static void initConnectionString()
        {
            Common.sServerConnectionString = @"Server=" + Properties.Settings.Default.ServerHost + ";Integrated Security=False;User ID=" + Properties.Settings.Default.serverusername + ";Password=" + Properties.Settings.Default.serverpassword + ";database=" + Properties.Settings.Default.ServerDatabase + ";";
            Common.sClientConnectionString = @"Server=" + Properties.Settings.Default.ClientHost + ";Integrated Security=False;User ID=" + Properties.Settings.Default.clientusername + ";Password=" + Properties.Settings.Default.clientpassword + ";database=" + Properties.Settings.Default.ClientDatabase + ";";            
        }
        public static bool ValidateSettings()
        {
            if (Properties.Settings.Default.ServerHost.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.ServerDatabase.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.ClientHost.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.ClientDatabase.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.serverusername.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.serverpassword.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.clientusername.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.clientpassword.Trim() == "")
            {
                return false;
            }
            if (Common.sClientConnectionString == "")
            {
                return false;
            }
            if (Common.sServerConnectionString == "")
            {
                return false;
            }
            return true;
        }
        public static bool TransferData(ENTransactions _trans)
        {
            if (!ValidateSettings())
            {
                MessageBox.Show("Save server and client settings before transfer!");
                return false;
            }
            string sProcedureName = "";
            switch (_trans)
            {
                case ENTransactions.SalesInvoice:
                    if (!Properties.Settings.Default.SalesInvoice) { return false; }
                    sProcedureName = "spTransferSalesInvoice";
                    break;
                case ENTransactions.SalesReturn:
                    if (!Properties.Settings.Default.SalesReturn) { return false; }
                    sProcedureName = "spTransferSalesReturn";
                    break;
                case ENTransactions.POS:
                    if (!Properties.Settings.Default.pos) { return false; }
                    sProcedureName = "spTransferPOS";
                    break;
                case ENTransactions.PurchaseInvoice:
                    if (!Properties.Settings.Default.PurchaseInvoice) { return false; }
                    sProcedureName = "spTransferPurchaseInvoice";
                    break;
                case ENTransactions.PurchaseReturn:
                    if (!Properties.Settings.Default.PurchaseReturn) { return false; }
                    sProcedureName = "spTransferPurchaseReturn";
                    break;
                case ENTransactions.StockTransfer:
                    if (!Properties.Settings.Default.StockTransfer) { return false; }
                    sProcedureName = "spTransferStockTransfer";
                    break;
                case ENTransactions.DeliveryNote:
                    if (!Properties.Settings.Default.DeliveryNote) { return false; }
                    sProcedureName = "spTransferDeliveryNote";
                    break;
                case ENTransactions.CashReceipt:
                    if (!Properties.Settings.Default.CashReceipt) { return false; }
                    sProcedureName = "spTransferCashReceipt";
                    break;
                case ENTransactions.CashPayment:
                    if (!Properties.Settings.Default.CashPayment) { return false; }
                    sProcedureName = "spTransferCashPayment";
                    break;
                case ENTransactions.BankReceipt:
                    if (!Properties.Settings.Default.CashReceipt) { return false; }
                    sProcedureName = "spTransferCashReceipt";
                    break;
                case ENTransactions.BankPayment:
                    if (!Properties.Settings.Default.CashPayment) { return false; }
                    sProcedureName = "spTransferCashPayment";
                    break;
            }
            if (sProcedureName == "") { return false; }
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = sProcedureName;
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 500);
                    _param.Value = "[" + Properties.Settings.Default.ServerHost + "].[" + Properties.Settings.Default.ServerDatabase + "].[dbo]";
                    command.Parameters.Add(_param);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public static bool GenerateLinkedServer()
        {
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spGenerateLinkServer";
                    command.CommandTimeout = 0;
                    SqlParameter _paramServer = new SqlParameter("serverName", SqlDbType.VarChar, 500);
                    _paramServer.Value = Properties.Settings.Default.ServerHost;
                    command.Parameters.Add(_paramServer);
                    
                    SqlParameter _paramlocaluser = new SqlParameter("localuser", SqlDbType.VarChar, 500);
                    _paramlocaluser.Value = Properties.Settings.Default.clientusername;
                    command.Parameters.Add(_paramlocaluser);
                    
                    SqlParameter _paramlocalpassword = new SqlParameter("localpassword", SqlDbType.VarChar, 500);
                    _paramlocalpassword.Value = Properties.Settings.Default.clientpassword;
                    command.Parameters.Add(_paramlocalpassword);

                    SqlParameter _paramremoteuser = new SqlParameter("remoteuser", SqlDbType.VarChar, 500);
                    _paramremoteuser.Value = Properties.Settings.Default.serverusername;
                    command.Parameters.Add(_paramremoteuser);

                    SqlParameter _paramremotePassword = new SqlParameter("remotePassword", SqlDbType.VarChar, 500);
                    _paramremotePassword.Value = Properties.Settings.Default.serverpassword;
                    command.Parameters.Add(_paramremotePassword);

                    command.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    throw;
                    
                }
                finally
                {
                    conn.Close();
                }

            }
        }
        public static bool DownloadMastersAndSettings()
        {
            if (!ValidateSettings())
            {
                MessageBox.Show("Save server and client settings before download!");
                return false;
            }
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spDownloadMasterDatas";
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 500);
                    _param.Value = "[" + Properties.Settings.Default.ServerHost + "].[" + Properties.Settings.Default.ServerDatabase + "].[dbo]";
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
        public static bool DownloadProducts()
        {
            if (!ValidateSettings())
            {
                MessageBox.Show("Save server and client settings before download!");
                return false;
            }
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spTransferProducts";
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 500);
                    _param.Value = "[" + Properties.Settings.Default.ServerHost + "].[" + Properties.Settings.Default.ServerDatabase + "].[dbo]";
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
        public static bool DownloadProductGroups()
        {
            if (!ValidateSettings())
            {
                MessageBox.Show("Save server and client settings before download!");
                return false;
            }
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spTransferProductGroups";
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 500);
                    _param.Value = "[" + Properties.Settings.Default.ServerHost + "].[" + Properties.Settings.Default.ServerDatabase + "].[dbo]";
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
        public static bool DownloadMasters()
        {
            if (!ValidateSettings())
            {
                MessageBox.Show("Save server and client settings before download!");
                return false;
            }
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spDownloadMiniumumMasterDatas";
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 500);
                    _param.Value = "[" + Properties.Settings.Default.ServerHost + "].[" + Properties.Settings.Default.ServerDatabase + "].[dbo]";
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
        public static bool DownloadInventory()
        {
            if (!ValidateSettings())
            {
                MessageBox.Show("Save server and client settings before download!");
                return false;
            }
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "spDownloadInventory";
                    command.CommandTimeout = 0;
                    SqlParameter _param = new SqlParameter("ServerName", SqlDbType.VarChar, 500);
                    _param.Value = "[" + Properties.Settings.Default.ServerHost + "].[" + Properties.Settings.Default.ServerDatabase + "].[dbo]";
                    command.Parameters.Add(_param);
                    command.Parameters.AddWithValue("NoofDays", Properties.Settings.Default.InventoryBeforeDays.ToInt32());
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
        public static string GetStatus(string sTransType)
        {
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    switch (sTransType)
                    {
                        case "POS":
                            command.CommandText = "select count(*) from TB_ANI_POSHDR where RecordStatus = 0";
                            break;
                        case "SI":
                            command.CommandText = "select count(*) from TB_ANI_SalesHDR where RecordStatus = 0";
                            break;
                        default:
                            break;
                    }
                    
                    command.CommandTimeout = 0;

                    return Convert.ToString(command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public static void GenerateEntityConnection(string sConnectionString)
        {

            string providerName = "System.Data.SqlClient";
            // Initialize the connection string builder for the
            // underlying provider.

            // Build the SqlConnection connection string.
            string providerString = sConnectionString;

            // Initialize the EntityConnectionStringBuilder.
            EntityConnectionStringBuilder entityBuilder =
                new EntityConnectionStringBuilder();

            //Set the provider name.
            entityBuilder.Provider = providerName;

            // Set the provider-specific connection string.
            entityBuilder.ProviderConnectionString = providerString;

            // Set the Metadata location.

            entityBuilder.Metadata = @"res://*/atACCModel.csdl|
                            res://*/atACCModel.ssdl|
                            res://*/atACCModel.msl";
            GlobalFunctions.entityConnectionString = ORMProperties.ConnectionString = entityBuilder.ConnectionString;

        }
        public static int GetSessionID(int? _userID, int? locationID, atACCContextEntities dbServer)
        {
            
            if (dbServer.Sessions.Where((Session x) => x.FK_LoginUserID == (int?)_userID && x.FK_MVStatus == (int?)506).Any())
            {
                return dbServer.Sessions.Where((Session x) => x.FK_LoginUserID == (int?)_userID && x.FK_MVStatus == (int?)506).SingleOrDefault().id;
            }

            decimal value = default(decimal);
            
            Session session = new Session();
            session.FK_LoginUserID = _userID;
            session.LocationID = locationID;
            session.DateFrom = DateTime.Now;
            session.FK_MVStatus = 506;
            session.OpeningCash = value;
            dbServer.Sessions.AddObject(session);            
            return session.id;
        }
        #endregion
    }
}
