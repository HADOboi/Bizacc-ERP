using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Windows.Forms;
using atACCORM;
using System.IO;
using System.Drawing;
using System.Drawing.Design;
using atACC.Common;
using atACC.CommonExtensions;
using LocalORM;
using atACC.CommonMessages;
using atACCFramework.Common;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Data;
using System.Xml.Serialization;
using System.Data.SqlServerCe;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using MySql.Data.MySqlClient;
using atACCFramework;

namespace atACC.UI.UIClasses
{
   public class UICommon:IUICommon
   {
       #region "Public Variables"
       public static atMDI frmMdi;
       public static NewDashboardView frmNewDashboard;
       public static Icon _currentICon;
       public static bool isLogined = false;
        public static bool IsNewCompany = false;
        public static readonly Color ColorDash = Color.FromArgb(27, 33, 51);
       public static readonly Color ColorDashButtonHover = Color.FromArgb(68, 85, 130);
       public static readonly Color ColorDashButtonClick = Color.FromArgb(77, 94, 145);
       public static DashboardState CurrentDashboardState;
        public static List<TabPage> PreviousPages = new List<TabPage>();
        public static bool IsUpgradeForCompany = false;
        public static string ProductID;
        #endregion
        #region Public Methods
        public static void CheckRegistraionBlock()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
                {
                    conn.Open();
                    try
                    {
                        RegistrationHelper regHelper = new RegistrationHelper();
                        string sqlSelect = "";
                        sqlSelect = "select ProductID from regblocklist where IsBlock = 1 and ProductID='" + ProductID + "'";
                        DataTable dtBlock = regHelper.GetData(sqlSelect, conn);
                        if (dtBlock.Rows.Count > 0)
                        {
                            using (SettingsDbEntities sdb = new SettingsDbEntities())
                            {
                                foreach (Registration item in sdb.Registrations.ToList())
                                {
                                    if (!item.RegistrationNo.Contains("==="))
                                        item.RegistrationNo += "===";
                                }
                                sdb.SaveChanges();
                            }
                        }

                        sqlSelect = "select ProductID from regblocklist where IsBlock = 0 and ProductID='" + ProductID + "'";
                        DataTable dtUnBlock = regHelper.GetData(sqlSelect, conn);
                        if (dtUnBlock.Rows.Count > 0)
                        {
                            using (SettingsDbEntities sdb = new SettingsDbEntities())
                            {
                                foreach (Registration item in sdb.Registrations.ToList())
                                {
                                    item.RegistrationNo = item.RegistrationNo.Replace("===", "");
                                }
                                sdb.SaveChanges();
                            }
                        }
                        sqlSelect = "delete from regblocklist where IsBlock = 0 and ProductID='" + ProductID + "'";
                        regHelper.ExecuteNonQuery(sqlSelect, conn);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            catch 
            {


            }
        }
        public static bool ValidateDemo()
       {
           
           using (SettingsDbEntities setDb = new SettingsDbEntities())
           {
               if (setDb.Installations.ToList().Count <= 0) // New Installation
               {
                   Installation Newinst = new Installation();
                   Newinst.InstallationDate = DateTime.Now;
                   setDb.Installations.AddObject(Newinst);
                   setDb.SaveChanges();
               }
               else
               {
                   Installation existingInst = setDb.Installations.SingleOrDefault();
                   if ((DateTime.Now.Date-existingInst.InstallationDate.ToDateTime().Date).Days > 15)
                   {
                       MessageBox.Show(MessageKeys.MsgEvaluationPeriodIsOver, MessageKeys.MsgApplicationName);
                       return false;
                   }   
               }
           }
           return true;
       }
        public static int GetDemoRemainingDays()
        {
            using (SettingsDbEntities setDb = new SettingsDbEntities())
            {
                if (setDb.Installations.ToList().Count <= 0) // New Installation
                {
                    return 15;
                }
                else
                {
                    Installation existingInst = setDb.Installations.SingleOrDefault();
                    int iDays = 15 - (DateTime.Now.Date - existingInst.InstallationDate.ToDateTime().Date).Days;
                    return iDays < 0 ? 0 : iDays;
                }
            }
        }
        public static OEM ReadOEMData()
       {
           string sFileName = Application.StartupPath + (GlobalFunctions.POSMode ? @"\\OEMDataPOS.dll" : @"\\OEMData.dll");
           if (!File.Exists(sFileName))
           {

               MessageBox.Show("Sensitive file missing!");
               return null;
           }
           XmlSerializer serializer = new XmlSerializer(typeof(OEM));
           serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
           serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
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

       static void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
       {
           
       }

       static void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
       {
           
       }
       public static byte[] imageToByteArray(System.Drawing.Image imageIn)
       {
           MemoryStream ms = new MemoryStream();
           imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
           return ms.ToArray();
       }
        public static void EncryptAllUserPasswords()
        {
            atACCContextEntities db = atContext.CreateContext();
            List<LoginUser> users = db.LoginUsers.Where(x => x.Password.Length < 15).ToList();
            if (users.Count > 0)
            {
                foreach (LoginUser user in users)
                {
                    user.Password = PasswordEncryption.Encrypt(user.Password);
                }
                db.SaveChanges();
            }
        }
       public void ShowCompanyLogo()
       {
           atACCContextEntities db = atContext.CreateContext();
           Company _company = db.Companies.SingleOrDefault();
           DashboardSingleton.Instance.picCompanyLogo.Image = null;
           DashboardSingleton.Instance.picCompanyLogo.Visible = false;
           if (_company.CompanyLogo != null)
           {
               DashboardSingleton.Instance.picCompanyLogo.Image = ANIHelper.byteArrayToImage(_company.CompanyLogo);
               DashboardSingleton.Instance.picCompanyLogo.Visible = true;
           }
       }
       public  void ShowLoginEmployeeImage()
       {
           DashboardSingleton.Instance.picLogin.Image = null;
           atACCContextEntities db = atContext.CreateContext();
           Employee employee = (from emp in db.Employees
                                join user in db.LoginUsers on emp.id equals user.FK_EmployeeID
                                where user.id == GlobalFunctions.LoginUserID
                                select emp).FirstOrDefault();
           if (employee != null)
           {
               int iEmployeeID = employee.id;
               DashboardSingleton.Instance.lnkEmployeeName.Text = "Hello " + employee.Name;
               DashboardSingleton.Instance.lnkEmployeeName.Tag = employee.id;
               EmployeeDTL empDtl = db.EmployeeDTLs.Where(x => x.FK_EmployeeID == iEmployeeID).FirstOrDefault();
               if (empDtl != null && empDtl.EmployeeImage != null)
               {
                   DashboardSingleton.Instance.picLogin.Image = ANIHelper.byteArrayToImage(empDtl.EmployeeImage);
               }
               else
               {
                   DashboardSingleton.Instance.picLogin.Image = null;
               }
           }
           else
           {
               DashboardSingleton.Instance.picLogin.Image = null;
           }

           DashboardSingleton.Instance.picLogin.Refresh();
       }
         
        private static int GetAppVersionSum()
        {
            FileVersionInfo fileVersionInfo = System.Diagnostics.FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
            GlobalFunctions.BuildVersion = fileVersionInfo.FileMajorPart.ToString() + "." + fileVersionInfo.FileMinorPart.ToString()
                + "." + fileVersionInfo.FileBuildPart.ToString() + "." + fileVersionInfo.FilePrivatePart.ToString();
            string sMajour = fileVersionInfo.FileMajorPart.ToString();
            string sMinor = fileVersionInfo.FileMinorPart.ToString();
            string sBuildNumber = fileVersionInfo.FileBuildPart.ToString();
            string sPrivateNumber = fileVersionInfo.FilePrivatePart.ToString();
            return (sMajour + sMinor + sBuildNumber + sPrivateNumber).ToInt32();
        }
       public static bool isUpgradeRequired(bool windowsAuthenticationMode)
       {
            return IsCompanyUpgradeRequired(windowsAuthenticationMode) ||
                 IsLocalUpgradeRequired();
       }
        public static bool IsCompanyUpgradeRequired(bool windowsAuthenticationMode)
        {
            try
            {
                // 19.0.1001
                int iAppVersionSum = GetAppVersionSum();
                ApplyDatabaseVersion(windowsAuthenticationMode);
                string sMajourDb = GlobalFunctions.DatabaseVersion.Substring(0, 2);
                string sMinorDb = GlobalFunctions.DatabaseVersion.Substring(3, 1);
                string sRivisionDb = GlobalFunctions.DatabaseVersion.Substring(5, 4);
                string sFileVerDb = GlobalFunctions.DatabaseVersion.Substring(10, 1);
                int iDbVersionSum = (sMajourDb + sMinorDb + sRivisionDb + sFileVerDb).ToInt32();
                if (iAppVersionSum < iDbVersionSum)
                {
                    throw new Exception("Application Version: " + GlobalFunctions.BuildVersion + " Less Than Database Version:" + GlobalFunctions.DatabaseVersion);
                }
                IsUpgradeForCompany = iAppVersionSum > iDbVersionSum;
                return iAppVersionSum > iDbVersionSum;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                throw ex;
            }
        }
        public static bool IsLocalUpgradeRequired()
        {
            try
            {
                int iAppVersionSum = GetAppVersionSum();
                using (SqlCeConnection con = new SqlCeConnection(@"Data Source =" + Application.StartupPath + @"\SettingsDb.sdf; Password = atl@123"))
                {
                    con.Open();
                    try
                    {
                        string Query = "select Version from tblVersion";                        
                        using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                        {
                            GlobalFunctions.SettingsDbVersion = cmd.ExecuteScalar().ToString2();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("The specified table does not exist."))
                        {
                            return true;
                        }
                        else
                        {
                            ExceptionManager.Process(ex);
                            return false;
                        }
                    }
                    finally
                    {
                        con.Close();
                    }
                    if (GlobalFunctions.SettingsDbVersion != string.Empty)
                    {
                        if (GlobalFunctions.SettingsDbVersion.Length == "19.0.1000".Length)
                            GlobalFunctions.SettingsDbVersion += ".0";
                        string sMajourDb = GlobalFunctions.SettingsDbVersion.Substring(0, 2);
                        string sMinorDb = GlobalFunctions.SettingsDbVersion.Substring(3, 1);
                        string sRivisionDb = GlobalFunctions.SettingsDbVersion.Substring(5, 4);
                        string sFileVerDb = GlobalFunctions.SettingsDbVersion.Substring(10, 1);
                        int iDbVersionSum = (sMajourDb + sMinorDb + sRivisionDb + sFileVerDb).ToInt32();
                        return iAppVersionSum > iDbVersionSum;
                    }
                    else
                    {
                        return true;
                    }                    
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                return false;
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
       public static Image byteArrayToImage(byte[] byteArrayIn)
       {
           if (byteArrayIn == null) { return null; }         
           MemoryStream ms = new MemoryStream(byteArrayIn);
           Image returnImage = Image.FromStream(ms);
           return returnImage;
       }
       public static void fnActivateForm(string AssemblyName, string ClassName,MenuDetail md)
       {
           try
           {
               
               Assembly assembly;
               if (AssemblyName == "ERP.UI")
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".exe");
               }
               else
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".dll");
               }
               Type type = assembly.GetType(ClassName);
               Form form = (Form)Activator.CreateInstance(type);
               form.Icon = UICommon._currentICon;
               if (form is ISearchFormBase)
               {
                   ((ISearchFormBase)form).iContextID = md.id;
               }
               form.MdiParent = UICommon.frmMdi;
               
               switch (GlobalFunctions.LanguageCulture.ToString2())
               {
                   case "":
                       form.Text = md.MenuCaption;
                       break;
                   case "en-US":
                       form.Text = md.MenuCaption;
                       break;
                   case "ar-QA":
                       form.Text = md.CaptionArabic == null ? md.MenuCaption : md.CaptionArabic;
                       break;
                   case "fr-FR":
                       form.Text = md.CaptionFrench == null ? md.MenuCaption : md.CaptionFrench;
                       break;
                   case "ml-IN":
                       form.Text = md.CaptionMalayalam == null ? md.MenuCaption : md.CaptionMalayalam;
                       break;
                   case "hi-IN":
                       form.Text = md.CaptionHindi == null ? md.MenuCaption : md.CaptionHindi;
                       break;
                   case "es-ES":
                       form.Text = md.CaptionSpanish == null ? md.MenuCaption : md.CaptionSpanish;
                       break;
                   case "si-LK":
                       form.Text = md.CaptionSinhala == null ? md.MenuCaption : md.CaptionSinhala;
                       break;
               }
               
               form.Show();
               form.StartPosition = FormStartPosition.CenterScreen;
               
           }
           catch (Exception ex)
           {
                ExceptionManager.Process(ex);
            }
       }
       public static void fnActivateForm(string AssemblyName, string ClassName)
       {
           try
           {
               Assembly assembly;
               if (AssemblyName == "ERP.UI")
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".exe");
               }
               else
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".dll");
               }
               Type type = assembly.GetType(ClassName);
               Form form = (Form)Activator.CreateInstance(type);
               form.Icon = UICommon._currentICon;
               form.MdiParent = UICommon.frmMdi;
               form.Show();
               form.StartPosition = FormStartPosition.CenterScreen;

           }
           catch (Exception ex)
           {
                ExceptionManager.Process(ex);
            }
       }
       public static void UpgradeView(bool isWindowsAuthentication)
       {
            //Get AssemblyInfo Description
            string sOEMFileName = "";
            Type type = typeof(AssemblyDescriptionAttribute);
            Assembly execAssembly = Assembly.GetExecutingAssembly();
            if (AssemblyDescriptionAttribute.IsDefined(execAssembly, type))
            {
                AssemblyDescriptionAttribute a = (AssemblyDescriptionAttribute)AssemblyDescriptionAttribute.GetCustomAttribute(execAssembly, type);
                sOEMFileName = a.Description;
            }
           Process process = new Process();
           process.StartInfo.FileName = "UpgradeHelper.exe";
           string sArguments = @GlobalFunctions.ServerName + " \"" + GlobalFunctions.DatabaseName + "\" " + isWindowsAuthentication + " \"" + sOEMFileName + "\"";
           process.StartInfo.Arguments = sArguments;
           process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
           process.Start();
           process.WaitForExit();
       }
      
       public static void AutoBackup(bool isLogin)
       {
           int iLogin=isLogin?0:1;
           Process process = new Process();
           process.StartInfo.FileName = "ERP.AutoBackupProcess.exe";
           string sArguments = @GlobalFunctions.ServerName + " \"" + GlobalFunctions.DatabaseName + "\" " + iLogin ;
           process.StartInfo.Arguments = sArguments;
           process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
           process.Start();
           process.WaitForExit();
       }
       public static void fnActivateProcess(string ClassName, MenuDetail md)
       {
           Process process = new Process();
           process.StartInfo.FileName = ClassName;
           string sArguments = @GlobalFunctions.ServerName + " \"" + GlobalFunctions.DatabaseName + "\" " + GlobalFunctions.LoginLocationID + " " + GlobalFunctions.CurrentFiscalPeriodID + " " + GlobalFunctions.LoginUserID + " " + GlobalFunctions.CompanyCurrencyID;
           process.StartInfo.Arguments = sArguments;
           process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
           process.Start();
           
       }
       public static void fnActivateDialog(string AssemblyName, string ClassName,MenuDetail md)
       {
           try
           {
               if (ClassName.Contains("AboutUSView"))
               {
                   ClassName = "ERP.UI.AboutUSView";
                   AssemblyName = "ERP.UI";
               }
               Assembly assembly;
               if (AssemblyName == "ERP.UI")
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".exe");
               }
               else
               { 
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".dll");
               }
               Type type = assembly.GetType(ClassName);
               Form form = (Form)Activator.CreateInstance(type);
               form.Icon = UICommon._currentICon;
               if (form is ISearchFormBase)
               {
                   ((ISearchFormBase)form).iContextID = md.id;
               }
               switch (GlobalFunctions.LanguageCulture.ToString2())
               {
                   case "":
                       form.Text = md.MenuCaption;
                       break;
                   case "en-US":
                       form.Text = md.MenuCaption;
                       break;
                   case "ar-QA":
                       form.Text = md.CaptionArabic == null ? md.MenuCaption : md.CaptionArabic;
                       break;
                   case "fr-FR":
                       form.Text = md.CaptionFrench == null ? md.MenuCaption : md.CaptionFrench;
                       break;
                   case "ml-IN":
                       form.Text = md.CaptionMalayalam == null ? md.MenuCaption : md.CaptionMalayalam;
                       break;
                   case "hi-IN":
                       form.Text = md.CaptionHindi == null ? md.MenuCaption : md.CaptionHindi;
                       break;
                   case "es-ES":
                       form.Text = md.CaptionSpanish == null ? md.MenuCaption : md.CaptionSpanish;
                       break;
                   case "si-LK":
                       form.Text = md.CaptionSinhala == null ? md.MenuCaption : md.CaptionSinhala;
                       break;
               }
               //form.MdiParent = Common.frmMdi;
               form.StartPosition = FormStartPosition.CenterScreen;
               form.ShowDialog();


           }
           catch (Exception ex)
           {
                ExceptionManager.Process(ex);
            }
       }
       public static void fnActivateDialog(string AssemblyName, string ClassName)
       {
           try
           {
               Assembly assembly;
               if (ClassName.Contains("AboutUSView"))
               {
                   ClassName = "ERP.UI.AboutUSView";
                   AssemblyName = "ERP.UI";
               }
               if (AssemblyName == "ERP.UI")
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".exe");
               }
               else
               {
                   assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".dll");
               }
               Type type = assembly.GetType(ClassName);
               Form form = (Form)Activator.CreateInstance(type);
               form.Icon = UICommon._currentICon;
               //form.MdiParent = Common.frmMdi;
               form.StartPosition = FormStartPosition.CenterScreen;
               form.ShowDialog();


           }
           catch (Exception ex)
           {
               ExceptionManager.Publish(ex);
               MessageBox.Show("On Development");
           }
       }
        public static string GetVersionFormat(string sVersion)
        {
            return sVersion.Substring(5, 6);
        }
        public static bool IsPOSMode()
        {
            return GlobalFunctions.POSMode;
        }
        #endregion
    }

}
