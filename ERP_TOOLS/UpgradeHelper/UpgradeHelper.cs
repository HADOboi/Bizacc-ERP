using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.Common;
using atACCFramework.Common;
using atACC.CommonMessages;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using System.IO;
using System.Reflection;
using atACCORM;
using System.Diagnostics;
using System.Data.SqlClient;
using atACC.CommonExtensions;
using System.Data;
using System.Windows;
using System.Windows.Forms;
using System.Data.SqlServerCe;
using System.Xml.Serialization;
using atACC.UI;
namespace atACC.Tools
{
    public class UpgradeHelper
    {
        public static bool windowsAuthenticationMode = false;
        static string sLocalConnection = @"Data Source=" + Application.StartupPath + "\\SettingsDb.sdf; Password = atl@123";
        public static string sOEMFileName = "";
        #region private Methods
        private static bool ExecuteLocalDbScript(string sFilePath)
        {
            string sConnectionstring = "Data Source=" + Application.StartupPath + "\\SettingsDb.sdf;Password=atl@123;Persist Security Info=True";
            using (SqlCeConnection conn = new SqlCeConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    string script = null;
                    script = File.ReadAllText(sFilePath);
                    string[] ScriptSplitter = script.Split(new string[] { "GO\r\n", "go\r\n", "Go\r\n", "gO\r\n" }, StringSplitOptions.None);
                    foreach (string str in ScriptSplitter)
                    {
                        try
                        {
                            SqlCeCommand cmd = new SqlCeCommand();
                            cmd.Connection = conn;
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            //ExceptionManager.Publish(ex);
                        }
                        finally
                        {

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
            return true;
        }
        private static bool ExecuteScriptsFromFile(string sFilePath)
        {
            string sConnectionstring = "";
            if (windowsAuthenticationMode)
            {
                sConnectionstring = GlobalFunctions.sWindowsAuthenticationConnectionString;
            }
            else
            {
                sConnectionstring = GlobalFunctions.sSqlAuthenticationConnectionString;
            }
            if (File.Exists(sFilePath))
            {
                string script = null;
                script = File.ReadAllText(sFilePath);
             //   string[] ScriptSplitter = script.Split(new string[] { "GO\r\n","go\r\n","Go\r\n","gO\r\n" }, StringSplitOptions.None);
                using (SqlConnection con = new SqlConnection(sConnectionstring))
                {
                    con.Open();
                    try
                    {
                        Server db = new Server(new ServerConnection(con));
                        db.ConnectionContext.ExecuteNonQuery(script);
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show(ex.Message, sFilePath);
                        //if(ex.InnerException != null)
                        //{
                        //    MessageBox.Show(ex.InnerException.Message, sFilePath);
                        //}
                        if(ex.Message != "An exception occurred while executing a Transact-SQL statement or batch.")
                        {                            
                            ExceptionManager.Publish(ex);
                        }   
                    }
                    finally
                    {
                        con.Close();
                    }

                    //foreach (string str in ScriptSplitter)
                    //{
                    //    using (SqlCommand command = con.CreateCommand())
                    //    {
                    //        try
                    //        {
                                
                    //            command.CommandText = str;
                    //            command.CommandTimeout = 0;
                    //            command.ExecuteNonQuery();

                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            ExceptionManager.Publish(ex);
                    //        }
                    //        finally
                    //        {
                                
                    //        }
                    //    }

                    //}
                    //con.Close();
                }
            }
            return true;
        }
        private static bool IsUpgradeWorking()
        {
            string sConnectionstring = "";
            string sFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Upgrade\1901004_000_TestUpgrade.sql";
            if (windowsAuthenticationMode)
            {
                sConnectionstring = GlobalFunctions.sWindowsAuthenticationConnectionString;
            }
            else
            {
                sConnectionstring = GlobalFunctions.sSqlAuthenticationConnectionString;
            }
            if (File.Exists(sFilePath))
            {
                string script = null;
                script = File.ReadAllText(sFilePath);
                //   string[] ScriptSplitter = script.Split(new string[] { "GO\r\n","go\r\n","Go\r\n","gO\r\n" }, StringSplitOptions.None);
                using (SqlConnection con = new SqlConnection(sConnectionstring))
                {
                    con.Open();
                    try
                    {
                        Server db = new Server(new ServerConnection(con));
                        db.ConnectionContext.ExecuteNonQuery(script);
                    }
                    catch (Exception ex)
                    {
                        if(ex.InnerException != null && ex.InnerException.Message.Contains("database is read-only"))
                            atMessageBox.Show(@"Access denied to database file.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else
                            atMessageBox.Show(@"Database upgrade failed. Please go to 'Setup' > 'Other File' > 'For Upgrade' > '32Bit'/'64Bit', First install 'SQLSysClrTypes' and then 'SharedManagementObjects'.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ExceptionManager.Publish(ex);
                        return false;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
            return true;
        }
        private static bool IsLocalUpgradeWorking()
        {
            string sFilePath = AppDomain.CurrentDomain.BaseDirectory + @"LocalDbUpgrade\1901008_000_TestUpgrade.sql";
            string sConnectionstring = "Data Source=" + Application.StartupPath + "\\SettingsDb.sdf;Password=atl@123;Persist Security Info=True";
            using (SqlCeConnection conn = new SqlCeConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    string script = null;
                    script = File.ReadAllText(sFilePath);
                    string[] ScriptSplitter = script.Split(new string[] { "GO\r\n", "go\r\n", "Go\r\n", "gO\r\n" }, StringSplitOptions.None);
                    foreach (string str in ScriptSplitter)
                    {
                        try
                        {
                            SqlCeCommand cmd = new SqlCeCommand();
                            cmd.Connection = conn;
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            atMessageBox.Show("Database upgrade failed. Please go to 'Setup' > 'Other File' > 'For Upgrade' > '32Bit'/'64Bit', First install 'SQLSysClrTypes' and then 'SharedManagementObjects'.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            ExceptionManager.Publish(ex);
                            return false;
                        }
                        finally
                        {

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
            return true;
        }
        
        private static string GetLocalDatabaseVersion()
        {            
            string sVersion = "";
            try
            {
                using (SqlCeConnection con = new SqlCeConnection(sLocalConnection))
                {
                    con.Open();
                    try
                    {
                        string Query = "select Version from tblVersion";                        
                        using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                        {
                            sVersion = cmd.ExecuteScalar().ToString2();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("The specified table does not exist."))
                        {
                            CreateLocalDatabseVersionTable();
                            return "";
                        }
                        else
                        {
                            ExceptionManager.Publish(ex);
                            return "";
                        }
                    }
                    finally
                    {
                        con.Close();
                    }
                    return sVersion;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                return "";
            }
        }
        private static void CreateLocalDatabseVersionTable()
        {
            using (SqlCeConnection con = new SqlCeConnection(sLocalConnection))
            {
                con.Open();
                try
                {
                    string Query = @"Create table tblVersion
                                        (
                                        Version nvarchar(100) null
                                        )";
                    using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    Query = @"Insert into tblVersion values ('')";
                    using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                catch(Exception ex)
                {
                    ExceptionManager.Publish(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private static void UpdateVersionToDatabase()
        {
            string sConnectionstring = "";
            if (windowsAuthenticationMode)
            {
                sConnectionstring = GlobalFunctions.sWindowsAuthenticationConnectionString;
            }
            else
            {
                sConnectionstring = GlobalFunctions.sSqlAuthenticationConnectionString;
            }
            using (SqlConnection con = new SqlConnection(sConnectionstring))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "update TB_ADM_Company set Version='" + GlobalFunctions.BuildVersion + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private static void UpdateVersionToLocalDatabase()
        {
            string sConnection = @"Data Source=" + Application.StartupPath + "\\SettingsDb.sdf; Password = atl@123";
            
            using (SqlCeConnection con = new SqlCeConnection(sConnection))
            {
                con.Open();
                try
                {
                    SqlCeCommand cmd = new SqlCeCommand();
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "update tblVersion set Version='" + GlobalFunctions.BuildVersion + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private static void ApplyDatabaseVersion(bool windowsAuthenticationMode)
        {
            string sConnectionstring = "";
            if (windowsAuthenticationMode)
            {
                sConnectionstring = GlobalFunctions.sWindowsAuthenticationConnectionString;
            }
            else
            {
                sConnectionstring = GlobalFunctions.sSqlAuthenticationConnectionString;
            }
            using (SqlConnection con = new SqlConnection(sConnectionstring))
            {
                con.Open();
                try
                {
                    SqlDataAdapter dad = new SqlDataAdapter("select Version from TB_ADM_Company ", con);
                    DataTable dtCompany = new DataTable();
                    dad.Fill(dtCompany);
                    if (dtCompany.Rows.Count > 0)
                    {
                        GlobalFunctions.DatabaseVersion = dtCompany.Rows[0]["Version"].ToString();
                    }
                    else
                    {
                        GlobalFunctions.DatabaseVersion = "";
                    }
                    if (GlobalFunctions.DatabaseVersion.Length == "19.0.1000".Length)
                        GlobalFunctions.DatabaseVersion += ".0";
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private static int GetDatabaseVersionSum()
        {
            string sMajourDb = GlobalFunctions.DatabaseVersion.Substring(0, 2);
            string sMinorDb = GlobalFunctions.DatabaseVersion.Substring(3, 1);
            string sRivisionDb = GlobalFunctions.DatabaseVersion.Substring(5, 4);
            return (sMajourDb + sMinorDb + sRivisionDb).ToInt32();
        }
        private static int GetLocalDatabaseVersionSum()
        {
            string sMajourDb = GlobalFunctions.SettingsDbVersion.Substring(0, 2);
            string sMinorDb = GlobalFunctions.SettingsDbVersion.Substring(3, 1);
            string sRivisionDb = GlobalFunctions.SettingsDbVersion.Substring(5, 4);
            return (sMajourDb + sMinorDb + sRivisionDb).ToInt32();
        }
        #endregion

        #region Public Methods
        public static bool UpgradeDatabase(UpgradeDb frm)
        {
            try
            {                
                if (UI.UIClasses.UICommon.IsCompanyUpgradeRequired(windowsAuthenticationMode))
                {
                    if (GlobalFunctions.DatabaseVersion == "19.0.1001.0")
                    {
                        frm.Close();
                    }

                    if (!IsUpgradeWorking()) { return false; }

                    int iDbVersionSum = GetDatabaseVersionSum();
                    string sDirectoryPath = AppDomain.CurrentDomain.BaseDirectory + @"Upgrade";
                    DirectoryInfo d = new DirectoryInfo(sDirectoryPath);
                    FileInfo[] Files = d.GetFiles("*.sql"); //Getting Sql files
                    
                    int counter = 1;
                    double dblPercentage;
                    frm.pbar.Minimum = 0;
                    frm.pbar.Maximum = Files.Count();
                    frm.lblPercentage.Text = "0%";
                    double dblLength = Files.Count();
                    foreach (FileInfo file in Files.OrderBy(x => x.Name))
                    {
                        Application.DoEvents();
                        int iFileVersionNumber = file.Name.Substring(0, 7).ToInt32(); // 1901004
                        if (iFileVersionNumber >= iDbVersionSum)
                        {
                            ExecuteScriptsFromFile(file.FullName);
                        }
                        frm.pbar.Value = counter;
                        dblPercentage = (counter / dblLength) * 100.00;
                        frm.lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        frm.lblPercentage.Refresh();
                        counter++;
                    }

                    //Get Scripts from Folders in Upgrade Folder - Added For Hotel Manag.
                    DirectoryInfo[] sd = d.GetDirectories();
                    foreach (DirectoryInfo directoryInfo in sd)
                    {
                        FileInfo[] SubFiles = directoryInfo.GetFiles("*.sql"); //Getting Sql files
                        counter = 1;
                        frm.pbar.Minimum = 0;
                        frm.pbar.Maximum = SubFiles.Count();
                        frm.lblPercentage.Text = "0%";
                        dblLength = SubFiles.Count();
                        foreach (FileInfo file in SubFiles.OrderBy(x => x.Name))
                        {
                            Application.DoEvents();
                            ExecuteScriptsFromFile(file.FullName);
                            frm.pbar.Value = counter;
                            dblPercentage = (counter / dblLength) * 100.00;
                            frm.lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                            frm.lblPercentage.Refresh();
                            counter++;
                        }
                    }

                    UpdateVersionToDatabase();
                }

                if (UI.UIClasses.UICommon.IsLocalUpgradeRequired())
                {
                    // Local Db Upgrade
                    if (!IsLocalUpgradeWorking()) { return false; }

                    int iDbVersionSum = GetLocalDatabaseVersionSum();
                    string sLocalDbDirectoryPath = AppDomain.CurrentDomain.BaseDirectory + @"LocalDbUpgrade";
                    DirectoryInfo ld = new DirectoryInfo(sLocalDbDirectoryPath);
                    FileInfo[] LocalDbFiles = ld.GetFiles("*.sql");
                    
                    int counter = 1;
                    frm.pbar.Minimum = 0;
                    frm.pbar.Maximum = LocalDbFiles.Count();
                    frm.lblPercentage.Text = "0%";
                    double dblLength = LocalDbFiles.Count();
                    double dblPercentage;
                    foreach (FileInfo file in LocalDbFiles.OrderBy(x => x.Name))
                    {
                        Application.DoEvents();
                        int iFileVersionNumber = file.Name.Substring(0, 7).ToInt32(); // 1901004
                        if (iFileVersionNumber >= iDbVersionSum)
                        {
                            ExecuteLocalDbScript(file.FullName);
                        }
                        frm.pbar.Value = counter;
                        dblPercentage = (counter / dblLength) * 100.00;
                        frm.lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        frm.lblPercentage.Refresh();
                        counter++;
                    }

                    UpdateVersionToLocalDatabase();
                }
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static OEM ReadOEMData()
        {
            string sFileName = Application.StartupPath + @"\\OEMData"+ UpgradeHelper.sOEMFileName + ".dll";
            if (!File.Exists(sFileName))
            {

                MessageBox.Show("Sensitive file missing!\n" + sFileName);
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(OEM));
            serializer.UnknownNode += new XmlNodeEventHandler((sender, e) => { });
            serializer.UnknownAttribute += new XmlAttributeEventHandler((sender, e) => { });
            // Declare an object variable of the type to be deserialized.
            OEM _oem;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _oem = (OEM)serializer.Deserialize(fs);
                fs.Close();
            }
            return _oem;
        }
        #endregion

    }
}
