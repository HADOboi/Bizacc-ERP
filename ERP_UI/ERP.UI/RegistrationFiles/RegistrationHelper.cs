using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Data;
using atACC.Common;
using System.Management;
using LocalORM;
using AtCryptoGraphy2;
using System.Data.Objects;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.Common;
using System.Net.NetworkInformation;
using System.Diagnostics;
using atACC.UI.UIClasses;
using atACCORM;
using System.Net.Mail;
using System.Net;

namespace atACC.UI
{
    public class RegistrationHelper
    {
        #region Public Variables
        //public static string sRegistrationConnectionString = "server=217.21.84.103;User Id=u540452635_user;Password=bIzrep#25##;database=u540452635_registration;max pool size=250;Connection Timeout=300;SslMode=None;";
        public static string sRegistrationConnectionString = "server=srv674.hstgr.io;User Id=u540452635_user;Password=bIzrep#25##;database=u540452635_registration;Pooling=false;";
        #endregion

        #region Public Methods
        public int ExecuteNonQuery(string sql, MySqlConnection conn)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandTimeout = 0;
                cmd.Connection = conn;
                cmd.CommandText = sql;
                cmd.CommandType = System.Data.CommandType.Text;
                
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public  string CreateRandomPassword(int PasswordLength)
        {
            string _allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
            Random randNum = new Random();
            char[] chars = new char[PasswordLength];
            int allowedCharCount = _allowedChars.Length;
            for (int i = 0; i < PasswordLength; i++)
            {
                chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
            }
            return new string(chars);
        }
        public int ExecuteNonQuery(string sql, MySqlTransaction trans)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandTimeout = 0;
                cmd.Connection = trans.Connection;
                cmd.Transaction = trans;
                cmd.CommandText = sql;
                cmd.CommandType = System.Data.CommandType.Text;
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetData(string sql, MySqlConnection conn)
        {
            try
            {
                return GetDataTable(sql, conn);
                //DataTable dt = new DataTable();
                //MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                //dad.Fill(dt);
                //return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable GetDataTable(string query, MySqlConnection conn)
        {
            var dt = new DataTable();

            using (var cmd = new MySqlCommand(query, conn))
            {
                using (var reader = cmd.ExecuteReader())
                {

                    // Build schema manually
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
                    }

                    // Load rows one by one
                    while (reader.Read())
                    {
                        object[] values = new object[reader.FieldCount];
                        reader.GetValues(values);
                        dt.Rows.Add(values);
                    }
                    reader.Close();
                }
            }
            return dt;
        }
        public string GetEditionName(ENEditions enEdition)
        {
            switch (enEdition)
            {
                case ENEditions.BasicEdition:
                    return "Standard Edition";
                case ENEditions.StandardEdition:
                    return "Premium Edition";
                case ENEditions.PremiumEdition:
                    return "Premium Plus Edition";
                case ENEditions.POSStandardEdition:
                    return "POS Standard Edition";
                default:
                    return "";
            }
        }
        public List<Edition> GetEditions()
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                List<Edition> entEditions;
                if (GlobalFunctions.POSMode)
                {
                    entEditions = sdb.Editions.Where(x => x.id > 3).ToList();
                }
                else
                {
                    entEditions = sdb.Editions.Where(x=> x.id <=3).ToList();
                    entEditions.ForEach(x =>
                    {
                        if (x.Name.Contains("Basic"))
                            x.Name = x.Name.Replace("Basic", "Standard");
                        else if (x.Name.Contains("Standard"))
                            x.Name = x.Name.Replace("Standard", "Premium");
                        else if (x.Name.Contains("Premium"))
                            x.Name = x.Name.Replace("Premium", "Premium Plus");
                    });
                }
                return entEditions;

            }
        }
        public string GetUUID(bool isRetry = false)
        {
            try
            {
                ManagementObjectCollection instances = new ManagementClass("Win32_ComputerSystemProduct").GetInstances();
                string str = "";
                foreach (ManagementObject obj2 in instances)
                {
                    str = obj2["UUID"].ToString().Substring(1, 25);
                    obj2.Dispose();
                }
                return str;
            }
            catch (Exception ex)
            {
                
                if(!isRetry)
                {
                    ResetWMIRepository();
                    return GetUUID(true);
                }
                else
                {
                    atMessageBox.Show("Error while getting system id. Open CMD as administrator, execute below command and try again." +
                        "\nwinmgmt /resetrepository");
                    Application.Exit();
                }
                
                return "";// DefaultProductID;
            }
        }
        private void ResetWMIRepository()
        {
            try
            {
                // Create a new process to execute the command
                Process process = new Process();
                process.StartInfo.FileName = "cmd.exe";
                process.StartInfo.Arguments = "/c winmgmt /resetrepository"; // The command to execute
                process.StartInfo.Verb = "runas"; // Request administrative privileges
                process.StartInfo.CreateNoWindow = true; // Don't show a console window
                process.StartInfo.UseShellExecute = true; // Required for "runas"
                process.Start();

                // Wait for the process to complete
                process.WaitForExit();

                //if (process.ExitCode == 0)
                //{
                //    MessageBox.Show("WMI repository reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
                //else
                //{
                //    MessageBox.Show($"Failed to reset WMI repository. Exit code: {process.ExitCode}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public bool isRegistered()
        {
#if DEBUG
            return true;
#endif
            string sProductID = UICommon.ProductID = GetUUID();
            AtCryptoGraphy2.AtCryptoGraphy2 _crypto=new AtCryptoGraphy2.AtCryptoGraphy2();
            SettingsDbEntities sdb = new SettingsDbEntities();
            List<Registration> entRegistration = sdb.Registrations.ToList();

         var _registrations=entRegistration.Where(x => (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                    && x.FK_Edition==(int)ENEditions.BasicEdition && !GlobalFunctions.POSMode
                    && _crypto.IsKeyOK(x.RegistrationNo,sProductID,(int)ENEditionKeys.BasicEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                    && x.FK_Edition == (int)ENEditions.StandardEdition && !GlobalFunctions.POSMode
                    && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.StandardEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                    && x.FK_Edition == (int)ENEditions.PremiumEdition && !GlobalFunctions.POSMode
                    && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.PlatinumEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                    && x.FK_Edition == (int)ENEditions.POSStandardEdition && GlobalFunctions.POSMode
                    && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.POSStandardEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                    && x.FK_Edition == (int)ENEditions.BasicEdition && !GlobalFunctions.POSMode
                    && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date<=DateTime.Now.Date
                    && _crypto.IsKeyOK(x.RegistrationNo,sProductID+x.RandomPassword,(int)ENEditionKeys.BasicEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                    && x.FK_Edition == (int)ENEditions.StandardEdition && !GlobalFunctions.POSMode
                    && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                    && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.StandardEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                    && x.FK_Edition == (int)ENEditions.PremiumEdition && !GlobalFunctions.POSMode
                    && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                    && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.PlatinumEdition)
                    )
                    ||
                    (
                    x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                    && x.FK_Edition == (int)ENEditions.POSStandardEdition && GlobalFunctions.POSMode
                    && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                    && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.POSStandardEdition)
                    )
                    ).OrderByDescending(x=>x.id).ToList();
            //foreach (var item in entRegistration)
            //{
            //    MessageBox.Show(item.SubscriptionEndDate.Value.ToString());
            //}
         if (_registrations.Count > 0)
            {
                if (_registrations != null)
                {
                    GlobalFunctions.iCurrentRegistrationMode = (int)_registrations.First().FK_RegistrationMode;
                    GlobalFunctions.iCurrentEdition = (int)_registrations.First().FK_Edition;
                    //GlobalFunctions.boolIsClientSystem = _registrations.First().isClient ?? false;
                }
                return true;
            }
            else
            {
                InsertInvalidRegistration(sProductID, _crypto);
                GlobalFunctions.iCurrentRegistrationMode =(int)ENRegistrationModes.Demo;
                return false;
            }
        }
        public bool isClientRegistered()
        {
            if (!GlobalFunctions.boolIsClientSystem) return true;

            SqlHelper sqlHelper = new SqlHelper();
            AtCryptoGraphy2.AtCryptoGraphy2 _cryptography = new AtCryptoGraphy2.AtCryptoGraphy2();
            string sServerName = sqlHelper.ExecuteScalar("select @@servername");
            string sClientId = GetUUID() + "@" + sServerName;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                ClientSystem client = db.ClientSystems.FirstOrDefault(x => x.ClientId == sClientId);
                if(client != null)
                {
                    if(client.ClientSign != null && _cryptography.IsKeyOK(client.ClientSign, sClientId, (int)ENEditionKeys.ClientSystem))
                    {
                        return true;
                    }
                    atMessageBox.Show("This client system link request is pending on the server.");
                    return false;
                }
                if(atMessageBox.Show("This client system is not linked to the server. Do you want to send a link request now?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    client = new ClientSystem
                    {
                        CreatedDate = DateTime.Now,
                        ClientName = Environment.MachineName,
                        ClientId = sClientId,
                    };
                    db.ClientSystems.AddObject(client);
                    db.SaveChanges();
                    atMessageBox.Show("Link request sent to the server. Please approve it on the server.");
                }
                return false;
            }
        }
        public void SendMail(string subject, string body, string tomailid, string attachment = "")
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(GetFromMailId());
                mail.To.Add(tomailid);


                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = false;
                if(attachment != "")
                {
                    mail.Attachments.Add(new Attachment(attachment));
                }
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = GetCredentials();
                smtp.Send(mail);


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sending Mail");
            }
        }
        public void SendMail(string subject, string body)
        {
            SendMail(subject, body, "erpbizacc@gmail.com");

        }
        private string GetFromMailId()
        {
            //if (MessageKeys.MsgApplicationName.Contains("MAXYRA"))
            //    return "maxyraerp@gmail.com";
            //else
            //    return "bizaccerpa@gmail.com";
            return "erpbizacc@gmail.com";
        }
        private NetworkCredential GetCredentials()
        {
            //if (MessageKeys.MsgApplicationName.Contains("MAXYRA"))
            //    return new NetworkCredential("maxyraerp@gmail.com", "grhdpmsiqtqkwlab");
            //else
            //    return new NetworkCredential("bizaccerpa@gmail.com", "vfaautsmpxibvbrb");
            return new NetworkCredential("erpbizacc@gmail.com", "lamwtnxuqliyjmbh");
        }
        #endregion
        private void InsertInvalidRegistration(string sProductID, AtCryptoGraphy2.AtCryptoGraphy2 _crypto)
        {
            SettingsDbEntities sdb = new SettingsDbEntities();
            List<Registration> entRegistration = sdb.Registrations.ToList();

            var _registrations = entRegistration.Where(x =>                        
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                       && x.FK_Edition == (int)ENEditions.POSStandardEdition && !GlobalFunctions.POSMode
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.POSStandardEdition)
                       )                       
                       ||
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                       && x.FK_Edition == (int)ENEditions.POSStandardEdition && !GlobalFunctions.POSMode
                       && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.POSStandardEdition)
                       )
                       ).OrderByDescending(x => x.id).ToList();
            if (_registrations.Count > 0)
            {
                Registration reg = _registrations.FirstOrDefault();
                using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
                {
                    conn.Open();
                    try
                    {
                        string sCustName = "", sCustCity = "";
                        DataTable dt = GetData("SELECT * FROM regnoregister WHERE cdkey = '" + reg.CDKey + "' AND IFNULL(RandomPassword,'') = '" + (reg.RandomPassword ?? "") + "'", conn);
                        if (dt.Rows.Count > 0)
                        {
                            sCustName = dt.Rows[0]["CustName"].ToString();
                            sCustCity = dt.Rows[0]["City"].ToString();
                        }
                        ExecuteNonQuery("insert into reginvalid values (NOW(),'"
                            + reg.RegistrationDate.Value.ToString("yyyyMMdd")
                            + "', '" + reg.CDKey
                            + "', '" + reg.ProductID
                            + "', '" + sCustName
                            + "','" + reg.RegistrationNo
                            + "','" + sCustCity + "')", conn);

                        reg.RegistrationNo = "000" + reg.RegistrationNo;
                        if (reg.SubscriptionEndDate != null) 
                            reg.SubscriptionEndDate = DateTime.Now.Date;
                        sdb.SaveChanges();
                    }
                    catch
                    {

                    }
                    finally
                    {
                        conn.Close();
                    }
                }

            }
            
        }
    }
    
}
