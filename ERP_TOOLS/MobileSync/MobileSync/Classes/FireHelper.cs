using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using atACC.Common;
using atACC.CommonExtensions;
using atACCORM;
using LocalORM;
using Firebase.Database;
using Firebase.Database.Query;
using System.Reactive.Linq;
using Newtonsoft.Json.Linq;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using System.Management;
using System.Data.Objects;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.IO;
using Firebase.Storage;
using System.Net;
using System.Net.Cache;
using System.Diagnostics;
namespace MobileSync
{
    public class FireHelper
    {
        #region Public  Variables
        public static bool blnisRegistered = false;
        public static string sFbInitialPath = @"Companies";
        public static string sDefaultServerName { get; set; }
        public static string sDefaultDatabaseName { get; set; }
        public static string sUserName { get; set; }
        public static string sUserPassword { get; set; }
        public static string sConnectionString { get; set; }
        public static string sFirebasePath { get; set; }
        public static string apkname { get; set; }
        public static string sFirebaseCompany { get; set; }
        public static string sFirebaseSecret { get; set; }
        public static string sCompanyName { get; set; }
        public static string sCompanyAddress { get; set; }
        public static string sCurrencyUnicode { get; set; }
        public static string sGSTNo { get; set; }
        public static string sTRNo { get; set; }
        public static DateTime dtSyncDate { get; set; }
        
        public static string sCompanyMobileNumber { get; set; }
        public static int iCurrencyID;
        public static List<User> entUsers;
        public static FirebaseClient _firebaseClient;
        public static string[] sArgs;
        public static string sMessage;
        public static HashSet<string> entOrderHashes;
        public static HashSet<string> entSalesHashes;
        public static HashSet<Int64> entOrderDeleteHashes;
        public static bool StartReportUpdate = false;
        
        public static bool blnMobileIntegration { get; set; }
        public static List<SalesPayment> entSalesPayments;
        public static bool blnSanctioningRequiredSales;
        public static bool blnSanctioningRequiredSalesOrder;
        public static bool blnSanctioningRequiredCashReceipt;
        public static bool blnSanctioningRequiredBankReceipt;
        public static bool blnEnableGST;
        public static VoucherHDR entVoucherHdr;
        public static VoucherHDR entVoucherHdrPayment;
        public static bool blnPartyUnderCashInHand = false;
        public static int iNoofUsers;
        public static DateTime dtsubEndDate;
        public static Company _company;
        public static MobileRegistration CurrentMobRegistration;
        public static List<ANIDefaultSetting> entDefaultSettings;
        public static Employee currentEmployee;
        public static int iCurrentDepoID;
        public static string sCurrentDepoName;
        public static List<Branch> entDepos;
        public static List<MasterValue> entSalesTypes;
        public static DataTable dtStocks;
        public static List<string> lstCatogories;
        public static int iNoofDecimals { get; set; }
        public static DateTime ConvertMilliSecondsToDateTime(string sMilliSeconds)
        {
            //TimeSpan timeSpan= TimeSpan.FromMilliseconds(Convert.ToDouble(sMilliSeconds));
            //return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(sMilliSeconds)
             return DateTimeOffset.FromUnixTimeMilliseconds(Convert.ToInt64(sMilliSeconds)).DateTime.ToLocalTime();
        }
        #endregion
        #region Public Methods
        public static string GetUUID()
        {
            try
            {
                ManagementObjectCollection instances = new ManagementClass("Win32_ComputerSystemProduct").GetInstances();
                string str = "";
                foreach (ManagementObject obj2 in instances)
                {
                    str = obj2["UUID"].ToString();
                    obj2.Dispose();
                }
                return str.Substring(1, 25);
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static void LoadLocalDefaultSettings()
        {
            try
            {
                using (SettingsDbEntities sdb = new SettingsDbEntities())
                {
                    ServerDetail objServer = sdb.ServerDetails.FirstOrDefault();
                    if (objServer != null)
                    {
                        sDefaultServerName = objServer.DefaultServer;
                        sDefaultDatabaseName = objServer.DefaultDatabase;
                        sUserName = objServer.ServerUserName;
                        sUserPassword = objServer.ServerPassword;
                        sConnectionString = @"Data Source=" + sDefaultServerName + ";Initial Catalog=" + sDefaultDatabaseName + ";Persist Security Info=True;User ID=" + sUserName + ";Password=" + sUserPassword;
                        GlobalFunctions.ANIDefaultSettings = sdb.ANIDefaultSettings.OrderBy(x => x.id).ToList();
                        CurrentMobRegistration = sdb.MobileRegistrations.OrderByDescending(x => x.SubscriptionEndDays).FirstOrDefault();
                        if (CurrentMobRegistration != null)
                        {
                            iNoofUsers = CurrentMobRegistration.NoofUsers.toInt32();
                            dtsubEndDate = CurrentMobRegistration.SubscriptionEndDays.ToDateTime();
                        }
                        
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error on Local Default Settings" + ex.Message);
                throw ex;
                
            }

        }
        public static void LoadCompanyDetails()
        {
            try
            {
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    _company = db.Companies.FirstOrDefault();
                    if (_company != null)
                    {
                        sFirebasePath = _company.FirebasePath;
                        apkname = _company.FirebaseCompany;
                        sFirebaseCompany = sFbInitialPath + "/" + _company.FirebaseCompany;
                        sFirebaseSecret = "igQCzjxyhYZ0LLxvxgZw4I3LUuC7BoDwQtr00Hme"; //"CsE04E5ey0TslrshyI7NdcGYf48BSzcDtkjfZ7T3";
                        sCompanyName = _company.CompanyName;
                        sGSTNo = _company.GSTNumber;
                        sTRNo = _company.Tax1Number;
                        sCompanyAddress = _company.Address1;
                        sCompanyMobileNumber = _company.Mobile;
                        iCurrencyID = _company.FK_Currency.ToInt32();
                        iNoofDecimals = _company.NoofDecimals.ToInt32();
                        GlobalFunctions.iCompanyCountryID = _company.FK_Country;
                        CurrencyHDR currencyHDR = db.CurrencyHDRs.Where(x => x.id == iCurrencyID).SingleOrDefault();
                        if (currencyHDR != null && currencyHDR.CurrencySymbolUnicode != null)
                        {
                            sCurrencyUnicode = currencyHDR.CurrencySymbolUnicode;
                        }
                    }
                    GlobalFunctions.ANISettings = db.ANISetings.OrderBy(x => x.id).ToList();
                    blnMobileIntegration = GlobalFunctions.ANISettings.Where(x => x.id == (int)ENANISettings.MobileIntegration).SingleOrDefault().Value.toBool();
                    blnSanctioningRequiredSales = GlobalFunctions.ANISettings.Where(x => x.id == (int)ENANISettings.SanctioningRequiredInSalesInvoice).SingleOrDefault().Value.toBool();
                    blnSanctioningRequiredSalesOrder = GlobalFunctions.ANISettings.Where(x => x.id == (int)ENANISettings.SanctioningRequiredInSalesOrder).SingleOrDefault().Value.toBool();
                    blnSanctioningRequiredBankReceipt = GlobalFunctions.ANISettings.Where(x => x.id == (int)ENANISettings.SanctioningRequiredInBankVoucher).SingleOrDefault().Value.toBool();
                    blnSanctioningRequiredCashReceipt = GlobalFunctions.ANISettings.Where(x => x.id == (int)ENANISettings.SanctioningRequiredInCashVoucher).SingleOrDefault().Value.toBool();
                    blnEnableGST = GlobalFunctions.ANISettings.Where(x => x.id == (int)ENANISettings.EnableGST).SingleOrDefault().Value.toBool();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void initFirebase()
        {
            _firebaseClient = new FirebaseClient(sFirebasePath);
        }
        public static void LoadHashes()
        {
            using(SqlConnection conn=new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "select OrderHashCodes from tblOrderHash order by OrderHashCodes asc ";
                    DataTable dt = new DataTable();
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    dt.Load(command.ExecuteReader());
                    entOrderHashes = new HashSet<string>();
                    entOrderHashes =dt.AsEnumerable().Select(x => x["OrderHashCodes"].ToString()).ToHashSet();
                    sql = "select SalesHashCodes from tblSalesHash order by SalesHashCodes asc ";
                    DataTable dtSales = new DataTable();
                    command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    dtSales.Load(command.ExecuteReader());
                    entSalesHashes = new HashSet<string>();
                    entSalesHashes= dtSales.AsEnumerable().Select(x => x["SalesHashCodes"].ToString()).ToHashSet();
                    sql = "select OrderHashCodes from tblOrderDeletedHash order by OrderHashCodes asc ";
                    DataTable dtDeleteOrder = new DataTable();
                    command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    dtDeleteOrder.Load(command.ExecuteReader());
                    entOrderDeleteHashes = new HashSet<Int64>();
                    entOrderDeleteHashes = dtDeleteOrder.AsEnumerable().Select(x => Convert.ToInt64(x["OrderHashCodes"].ToString())).ToHashSet();

                }
                catch(Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        public static void PostDatatoFTP(ProductVRL productVRL)
        {
            try
            {
                string imageName = productVRL.FK_ProductID.ToString() + ".png";
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://atlanta-it.com" + @"\" + apkname + @"\" + imageName);
                request.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.CacheIfAvailable);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential("atlantai", "Atlant@2018");
                MemoryStream stream = new MemoryStream(productVRL.ProductImage);
                byte[] fileContents = stream.ToArray();  //Encoding.UTF8.GetBytes()
                request.ContentLength = fileContents.Length;
                Stream requestStream = request.GetRequestStream();
                requestStream.Write(fileContents, 0, fileContents.Length);
                requestStream.Close();
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                //Console.WriteLine("Upload File Complete, status {0}", response.StatusDescription);

                response.Close();
            }
            catch (WebException e)
            {
                Console.WriteLine(e.Message.ToString());
                String status = ((FtpWebResponse)e.Response).StatusDescription;
                Console.WriteLine(status);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
            }
        }
        public static void LoadUsers()
        {
            entUsers = new List<User>();
            atACCContextEntities db = atContext.CreateContext();
            entUsers = (from emp in db.Employees
                                   join dtl in db.EmployeeDTLs on emp.id equals dtl.FK_EmployeeID
                                   join dp in db.Branches on emp.FK_DepotID equals dp.id into dpGr
                                   from subst in dpGr.DefaultIfEmpty()
                        where emp.mobileLogin == true
               select new User
               {
                   GenerateInvoicePrivilege = (emp.SalesReport == true ? "Enabled" : "Disable"),
                   ID = dtl.Mobile,
                   Name = emp.Name.Replace("[","").Replace("]","").Replace(",", "").Replace(".","").Replace("#","").Replace("$","").Replace("/",""),
                   RatePrivilege =  (emp.RateEdit ==true? "Enabled": "Disable"),
                   ReceiptCalendarPrivilege = (emp.DateEdit == true ? "Enabled" : "Disable"),
                   ReceiptPortalPrivilege = (emp.Receipt == true ? "Enabled" : "Disable"),
                   SalesReportPrivilege = (emp.SalesReport == true ? "Enabled" : "Disable"),
                   StockVisibiltyPrivilege = (emp.StockVisiblity == true ? "Enabled" : "Disable"),
                   HidePurchaseRate = (emp.HidePurchaseRate == true ? "Enabled" : "Disable"),
                            VanNO = subst.Name ?? String.Empty,
                   RefID = (int)emp.FK_DepotID,
                   UserType=emp.FK_MobilePrevilage==(int)ENMVMobileprivilege.All?"All":
                   (emp.FK_MobilePrevilage == (int)ENMVMobileprivilege.Transaction? "Transaction":"MISReport"),
                   empID=emp.id,
                   SalesManWiseParty=emp.SalesManWiseCustomers== true?"Enabled":"Disabled",
                   ArabicPrint=emp.ArabicPrint==true? "Enabled" : "Disabled",
                   ImageSelection = emp.ImageSelection == true ? "Enabled" : "Disabled",
                   SalesRateLessThanPurchaseRate = emp.SalesRateLessThanPurchaseRate == true ? "Enabled" : "Disabled",
                   BlockNegativeStock = emp.blockNegativeStock == true ? "Enabled" : "Disabled",
                   BlockSalesRateLessThanMinimumSalesRate = emp.BlockSalesRateLessThanMinimumSalesRate == true ? "Enabled" : "Disabled",
                   HideCashReceived=emp.HideCashReceived==true?"Enabled": "Disabled",
                   HideCardReceived = emp.HideCardReceived == true ? "Enabled" : "Disabled",
                   HideRoundoff = emp.HideRoundoff == true ? "Enabled" : "Disabled",
                   HideTotalStock = emp.HideTotalStock==true ? "Enabled":"Disabled"
               }
               ).Take(10).ToList(); 

        }
        public static void LoadDepos()
        {
            entDepos = new List<Branch>();
            using (atACCContextEntities db = atContext.CreateContext())
            {
                entDepos = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();

            }
        }
        public static void LoadStocks()
        {
            dtStocks = new DataTable();
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "SPGetAllStock";
                    cmd.CommandType = CommandType.StoredProcedure;

                    dtStocks.Load(cmd.ExecuteReader());

                }
                catch (Exception ex)
                {
                    atACCFramework.Common.ExceptionManager.Process(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        #endregion
        #region AddMasters Methods
        public async static Task<string> AddAllDepos()
        {
            try
            {
                LoadDepos();
                Dictionary<string, string> depoPairs = new Dictionary<string, string>();
                foreach (Branch _br in entDepos)
                {
                    depoPairs.Add(_br.Name, _br.Name);
                }
                string sPath = FireHelper.sFirebaseCompany + "/VANLIST";
                _firebaseClient = new FirebaseClient(sFirebasePath);
                await _firebaseClient
              .Child(sPath)
              .PutAsync(depoPairs);
                return "";
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<string> LoadCountries()
        {
            try
            {
                List<MasterValue> masterValues = new List<MasterValue>();
                masterValues.Add(new MasterValue() { Name = "+91", Description = "India" });
                masterValues.Add(new MasterValue() { Name = "+234", Description = "Nigeria" });
                masterValues.Add(new MasterValue() { Name = "+94", Description = "Sri Lanka" });
                masterValues.Add(new MasterValue() { Name = "+965", Description = "Kuwait" });
                masterValues.Add(new MasterValue() { Name = "+966", Description = "Saudi Arabia" });
                masterValues.Add(new MasterValue() { Name = "+968", Description = "Oman" });
                masterValues.Add(new MasterValue() { Name = "+971", Description = "UAE" });
                masterValues.Add(new MasterValue() { Name = "+973", Description = "Bahrain" });
                masterValues.Add(new MasterValue() { Name = "+974", Description = "Qatar" });
                Dictionary<string, string> depoPairs = new Dictionary<string, string>();
                foreach (MasterValue _br in masterValues)
                {
                    depoPairs.Add(_br.Description, _br.Name );
                }
                string sPath = "/CountryCodes";
                _firebaseClient = new FirebaseClient(sFirebasePath);
                await _firebaseClient
              .Child(sPath)
              .PutAsync(depoPairs);
                return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<string> DeleteNode(string sPath)
        {
            FirebaseClient _delClient = new FirebaseClient(sFirebasePath);
            await _delClient
             .Child(sPath)
            .DeleteAsync();
            return "";
        }
        public async static Task<string> AddAllUsers()
        {
            try
            {
                LoadUsers();
                Dictionary<string, User> keyValueUser = new Dictionary<string, User>();
                foreach (User _usr in entUsers)
                {
                    keyValueUser.Add(_usr.ID, _usr);
                }
                string sPath = FireHelper.sFirebaseCompany + "/USERS";
                _firebaseClient = new FirebaseClient(sFirebasePath);
                await _firebaseClient
                .Child(sPath)
                .PutAsync(keyValueUser);
                return "Users";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<string> AddCustomers()
        {
            List<Customers> entCustomers = new List<Customers>();
            DataTable dtCustomers = new DataTable();
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "spCustomerBalances";
                    cmd.CommandType = CommandType.StoredProcedure;
                    dtCustomers.Load(cmd.ExecuteReader());
                }
                catch (Exception ex)
                {
                    atACCFramework.Common.ExceptionManager.Process(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            entCustomers= dtCustomers.AsEnumerable().Select(
                x => new Customers
                {
                    CustomerID = x["id"].ToString(),
                    Name = x["Name"].ToString(),
                    ArabicName = x["ArabicName"].ToString(),
                    GSTNO= x["GSTNO"].ToString(),
                    VATNO = x["VATNO"].ToString(),
                    Balance = x["Balance"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", ""),
                    MobileNumber= x["PartyMobile"].ToString(),
                    Address = x["Address"].ToString(),
                    TRNNO= x["VATNO"].ToString(),
                    EmployeeMobile = x["EmployeeMobile"].ToString(),
                    CustomerCode = x["Code"].ToString()
                }
                ).ToList();
            Dictionary<string, Customers> keyValueUser = new Dictionary<string, Customers>();
            foreach (Customers _customer in entCustomers)
            {
                keyValueUser.Add(_customer.CustomerID, _customer);
            }
            string sPath = FireHelper.sFirebaseCompany + "/Customers";
            _firebaseClient = new FirebaseClient(sFirebasePath);
            await _firebaseClient
              .Child(sPath)
              .PutAsync(keyValueUser);
            return "All Customers";
        }
        public static void LoadSalesTypes()
        {
            ANIHelper _anihelper = new ANIHelper();
            atACCContextEntities db = atContext.CreateContext();
            entSalesTypes = _anihelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            
        }
        public async static Task<string> AddSalesTypes()
        {
            var _salesTypes = entSalesTypes.Select(x =>
            new SalesTypes
            {
                ID=x.id.ToString(),
                Name=x.Name
            }
            );
            Dictionary<string, SalesTypes> keyValueUser = new Dictionary<string, SalesTypes>();
            foreach (SalesTypes _stype in _salesTypes)
            {
                if(_stype.ID.ToInt32()!=(int)ENMVMTSalesType.GSTInterStateB2B && _stype.ID.ToInt32()!=(int)ENMVMTSalesType.GSTInterStateB2C)
                {
                    if (_stype.ID.ToInt32() == (int)ENMVMTSalesType.GSTIntraStateB2B
                        || _stype.ID.ToInt32() == (int)ENMVMTSalesType.GSTIntraStateB2C)
                    {
                        if (blnEnableGST)
                        {
                            keyValueUser.Add(_stype.ID, _stype);
                        }
                    }
                    else
                    {
                        keyValueUser.Add(_stype.ID, _stype);
                    }
                }
                
            }
            string sPath = FireHelper.sFirebaseCompany + "/SalesTypes";
            _firebaseClient = new FirebaseClient(sFirebasePath);
            await _firebaseClient
              .Child(sPath)
              .PutAsync(keyValueUser);
            return "All Sales Types";
        }
        public async static void AddItemsAfterSales(List<int> iProducts)
        {
            foreach(int iProductid in iProducts)
            {
                await AddItem(iProductid);
            }
        }
        public async static void UpdateAllReports()
        {
          //  await FireHelper.UpdateReports();   
        }
        public static Slab GetGSTSlabFromProduct(int iProductID)
        {
            Slab _slab;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                _slab = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales
                         && prdSlab.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST
                         select slab).FirstOrDefault();
            }
            return _slab;
        }
        public static Slab GetVATSlabFromProduct(int iProductID)
        {
            Slab _slab;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                _slab = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales
                         && prdSlab.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT
                         select slab).FirstOrDefault();
            }
            return _slab;
        }
        public static Slab GetAdditionalTaxFromProduct(int iProductID)
        {
            Slab _slab;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                _slab = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales
                         && prdSlab.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.AdditionalTax
                         select slab).FirstOrDefault();
            }
            return _slab;
        }
        public async static Task<string> AddSalesReport()
        {
            DataTable dtSales = new DataTable();
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "SPGetAllSales";
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter _paramFiscal = new SqlParameter("FiscalID",SqlDbType.Int);
                    _paramFiscal.Value = Properties.Settings.Default.FinancialPeriodID;
                    cmd.Parameters.Add(_paramFiscal);
                    dtSales.Load(cmd.ExecuteReader());
                }
                catch (Exception ex)
                {
                    atACCFramework.Common.ExceptionManager.Process(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            try
            {
                if (dtSales.Rows.Count > 0)
                {
                    Dictionary<string, Dictionary<string, SalesData>> allSales = new Dictionary<string, Dictionary<string, SalesData>>();
                    var varDaySale = dtSales.AsEnumerable()
                        .GroupBy(x => x["VoucherDate"].ToString().toDateTime().Date)
                        .Select(y => new
                        {
                            DateNode = y.Key
                        }).ToList();
                    foreach (var dn in varDaySale)
                    {
                        string sDayString = dn.DateNode.Year.ToString() + "-" + dn.DateNode.Month.ToString() + "-" + dn.DateNode.Day.ToString();
                        var curSale = dtSales.AsEnumerable()
                             .Where(x => x["VoucherDate"].ToString().toDateTime().Date == dn.DateNode.Date)
                             .ToList();
                        Dictionary<string, SalesData> _salesDatas = new Dictionary<string, SalesData>();
                        foreach (DataRow drow in curSale)
                        {
                            SalesData _salesData = new SalesData();
                            _salesData.Date = drow["VoucherDate"].ToString().toDateTime().ToShortDateString();
                            _salesData.PartyName = drow["LedgerName"].ToString();
                            _salesData.GrandAmount = drow["GrandTotal"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _salesData.Paid = drow["Paid"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _salesData.Balance = drow["Balance"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _salesDatas.Add(drow["VoucherNo"].ToString(), _salesData);

                        }
                        allSales.Add(sDayString, _salesDatas);
                    }
                    string sPath = FireHelper.sFirebaseCompany + "/SalesReport";
                    await _firebaseClient
                     .Child(sPath)
                     .PutAsync(allSales);

                }
                return "SalesReport";
            }
            catch
            {
                throw;
            }
        }
        public async static Task<string> AddLedgers()
        {
            try
            {

                DataTable dtLedgers = new DataTable();
                using (SqlConnection conn = new SqlConnection(sConnectionString))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "SPGetAllLedger";
                        cmd.CommandType = CommandType.StoredProcedure;
                        dtLedgers.Load(cmd.ExecuteReader());

                    }
                    catch (Exception ex)
                    {
                        atACCFramework.Common.ExceptionManager.Process(ex);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }

                if (dtLedgers.Rows.Count > 0)
                {
                    List<string> LedGroups = dtLedgers.AsEnumerable().Select(x => x["GroupName"].ToString()).Distinct().ToList();
                    Dictionary<string, Object> GroupDictonary = new Dictionary<string, object>();
                    foreach (string sGroupName in LedGroups)
                    {
                        decimal dcmGroupBalance = dtLedgers.AsEnumerable().Where(x => x["GroupName"].ToString() == sGroupName)
                              .Select(x => x["Balance"].ToString().ToDecimal()).Sum();
                        List<string> sParties = dtLedgers.AsEnumerable()
                            .Where(x => x["GroupName"].ToString() == sGroupName)
                            .Select(x => x["LedgerName"].ToString()).Distinct().ToList();
                        Dictionary<string, Object> _partyDictionary = new Dictionary<string, object>();
                        foreach (string sParty in sParties)
                        {
                            decimal dcmPartyBalance = dtLedgers.AsEnumerable().Where(x => x["GroupName"].ToString() == sGroupName
                            && x["LedgerName"].ToString() == sParty
                            ).Select(x => x["Balance"].ToString().ToDecimal()).Sum();
                            var varDaySale = dtLedgers.AsEnumerable()
                                .Where(x => x["GroupName"].ToString() == sGroupName
                            && x["LedgerName"].ToString() == sParty
                            )
                              .GroupBy(x => x["VoucherDate"].ToString().toDateTime().Date)
                              .Select(y => new
                              {
                                  DateNode = y.Key
                              }).ToList();
                            Dictionary<string, Object> dailyDictionary = new Dictionary<string, object>();
                            foreach (var dn in varDaySale)
                            {
                                string sDayString = dn.DateNode.Year.ToString() + "-" + dn.DateNode.Month.ToString() + "-" + dn.DateNode.Day.ToString();
                                decimal dcmDailyBalance = dtLedgers.AsEnumerable().Where(x => x["GroupName"].ToString() == sGroupName
                                    && x["LedgerName"].ToString() == sParty
                                    && x["VoucherDate"].ToString().toDateTime().Date == dn.DateNode.Date
                                    ).Select(x => x["Balance"].ToString().ToDecimal()).Sum();
                                decimal dcmClosingBalance = dtLedgers.AsEnumerable().Where(x => x["GroupName"].ToString() == sGroupName
                                     && x["LedgerName"].ToString() == sParty
                                     && x["VoucherDate"].ToString().toDateTime().Date <= dn.DateNode.Date
                                    ).Select(x => x["Balance"].ToString().ToDecimal()).Sum();


                                var curLedgers = dtLedgers.AsEnumerable()
                                    .Where(x => x["GroupName"].ToString() == sGroupName
                                        && x["LedgerName"].ToString() == sParty
                                      )
                                     .Where(x => x["VoucherDate"].ToString().toDateTime().Date == dn.DateNode.Date)
                                     .ToList();
                                Dictionary<string, LedgerData> ledGerDictionary = new Dictionary<string, LedgerData>();
                                foreach (DataRow drow in curLedgers)
                                {
                                    LedgerData _ledData = new LedgerData();
                                    string sID = drow["id"].ToString();
                                    _ledData.Date = drow["VoucherDate"].ToString().toDateTime().ToShortDateString();
                                    _ledData.Voucher = drow["VoucherNo"].ToString();
                                    _ledData.Debit = drow["Debit"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                                    _ledData.Credit = drow["Credit"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                                    _ledData.Balance = drow["Balance"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                                    _ledData.Particulars = drow["Narration"].ToString();
                                    ledGerDictionary.Add(sID, _ledData);
                                }
                                DayLedData dayLedData = new DayLedData();
                                dayLedData.TotalBalance = dcmDailyBalance.ToString("N" + iNoofDecimals).Replace(",", "");
                                dayLedData.ClosingBalance = dcmClosingBalance.ToString("N" + iNoofDecimals).Replace(",", "");
                                dayLedData.Data = ledGerDictionary;
                                dailyDictionary.Add(sDayString, dayLedData);
                            }
                            PartyLedData partyLedData = new PartyLedData();
                            partyLedData.TotalBalance = dcmPartyBalance.ToString("N" + iNoofDecimals).Replace(",", "");
                            partyLedData.Data = dailyDictionary;
                            _partyDictionary.Add(sParty, partyLedData);
                        }
                        GroupLedData _groupData = new GroupLedData();
                        _groupData.TotalBalance = dcmGroupBalance.ToString("N" + iNoofDecimals).Replace(",", "");
                        _groupData.Data = _partyDictionary;
                        GroupDictonary.Add(sGroupName, _groupData);
                    }
                    string sPath = FireHelper.sFirebaseCompany + "/Accounts";
                    await _firebaseClient
                     .Child(sPath)
                     .PutAsync(GroupDictonary);
                }
                return "All Ledgers";
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<string> AddCategories()
        {
            try
            {
                Dictionary<string, string> dicCategories = new Dictionary<string, string>();
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    dicCategories = db.ProductGroups.OrderBy(x => x.Name)
                        .Select(x => x.Name.Replace("[", "").Replace("]", "")
                        .Replace(",", "").Replace(".", "")
                        .Replace("#", "").Replace("$", "").Replace("/", ""))
                        .ToDictionary(x => x);
                }
                string sPath = FireHelper.sFirebaseCompany + "/CategoryList";
                await _firebaseClient
                 .Child(sPath)
                 .PutAsync(dicCategories);

                return "";
            }
            catch
            {
                throw;
            }
        }
        public async static Task<string> AddStocks()
        {
            LoadStocks();
            try
            {
                if (dtStocks.Rows.Count > 0)
                {
                    Dictionary<string, Stocks> entStocks = new Dictionary<string, Stocks>();
                    List<int> _productids = dtStocks.AsEnumerable().Select(x => x["id"].ToString().ToInt32()).Distinct().ToList();
                    foreach (int id in _productids)
                    {
                        List<DataRow> drows = dtStocks.AsEnumerable().Where(x => x["id"].ToString().ToInt32() == id).ToList();
                        if (drows.Count > 0)
                        {
                            Stocks _stocks = new Stocks();
                            _stocks.ItemID = id.ToString();
                            _stocks.ItemName = drows.FirstOrDefault()["Name"].ToString();
                            _stocks.Category = drows.FirstOrDefault()["GroupName"].ToString();
                            _stocks.PurchaseRate = drows.FirstOrDefault()["PurchaseRate"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _stocks.SaleRate = drows.FirstOrDefault()["SalesRate"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _stocks.Stock = new Dictionary<string, string>();
                            foreach (DataRow drow in drows)
                            {
                                _stocks.Stock.Add(drow["Depot"].ToString(), drow["Stock"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", ""));
                            }
                            _stocks.Stock.Add("All", drows.Sum(x => x["Stock"].ToString().ToDecimal()).ToString("N" + iNoofDecimals).Replace(",", ""));
                            entStocks.Add(id.ToString(), _stocks);
                        }
                    }
                    string sPath = FireHelper.sFirebaseCompany + "/Stocks";
                    await _firebaseClient
                     .Child(sPath)
                     .PutAsync(entStocks);
                }
                return "Stocks";
            }
            catch
            {
                throw;
            }
        }
        public async static Task<string> addImages()
        {
            atACCContextEntities db = atContext.CreateContext();
            Dictionary<string, Items> entItems = new Dictionary<string, Items>();
            var products = db.Products.Where(x => x.Status == 1).OrderBy(x => x.id).ToList();
            foreach (Product _product in products)
            {
                var productVRL = db.ProductVRLs.Where(x => x.FK_ProductID == _product.id).SingleOrDefault();
                if (productVRL != null && productVRL.ProductImage != null)
                {
                    try
                    {
                        string imageName = _product.id.ToString() + ".png";
                        Stream stream = new MemoryStream(productVRL.ProductImage);
                        var task = new FirebaseStorage(Properties.Settings.Default.FirebaseStorage)
                         .Child(apkname)
                         .Child(imageName)
                         .PutAsync(stream);
                        var downloadUrl = await task;
                        ItemImage _item = new ItemImage();
                        _item.ImageUrl = downloadUrl;

                        string sPath = FireHelper.sFirebaseCompany + "/Items";
                        _firebaseClient = new FirebaseClient(sFirebasePath);
                        await _firebaseClient
                         .Child(sPath)
                         .Child(_product.id.ToString())
                         .PatchAsync(_item);

                    }
                    catch(Exception ex)
                    {

                    }
                }
            }
           
            return "All Images";
        }
        public async static Task<string> addItemBarcode()
        {
            try
            {
                DataTable dtItemBarcode = new DataTable();
                using (SqlConnection conn = new SqlConnection(sConnectionString))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "spGetProductBarcodeList";
                        cmd.CommandType = CommandType.StoredProcedure;

                        dtItemBarcode.Load(cmd.ExecuteReader());

                    }
                    catch (Exception ex)
                    {
                        atACCFramework.Common.ExceptionManager.Process(ex);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
                Dictionary<string, ItemBarcode> entItemBarcodes = new Dictionary<string, ItemBarcode>();
                foreach (DataRow drow in dtItemBarcode.Rows)
                {
                    ItemBarcode _itemBarcode = new ItemBarcode();
                    _itemBarcode.ItemId = drow["id"].ToString();
                    _itemBarcode.Code = drow["Code"].ToString();
                    _itemBarcode.Unit = drow["Unit"].ToString();
                    entItemBarcodes.Add(_itemBarcode.Code, _itemBarcode);
                }
                string sPath = FireHelper.sFirebaseCompany + "/ItemBarcode";
                _firebaseClient = new FirebaseClient(sFirebasePath);
                await _firebaseClient
                 .Child(sPath)
                 .PatchAsync(entItemBarcodes);

                return "";
            }
            catch(Exception ex)
            {
                return "";
            }
        }
        public async static Task<string> AddItems()
        {
            try
            {
                LoadUsers();
                atACCContextEntities db = atContext.CreateContext();
                Dictionary<string, Items> entItems = new Dictionary<string, Items>();
                var products = db.Products.Where(x => x.Status == 1).OrderBy(x => x.id).ToList();
                string sBaseUnit = "";
                foreach (Product _product in products)
                {
                    Items _item = new Items();
                    _item.Code = _product.Code.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim();
                    _item.ItemName = _product.Name.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim();
                    _item.Description = _product.Description.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "");
                    _item.ItemID = _product.id.ToString();
                    var productVRL = db.ProductVRLs.Where(x => x.FK_ProductID == _product.id).SingleOrDefault();
                    Slab _gstslab = new Slab();
                    _gstslab = GetGSTSlabFromProduct(_product.id);
                    if (_gstslab != null)
                    {
                        _item.GST = _gstslab.Value.ToString("N" + iNoofDecimals).Replace(",", "");
                        _item.GSTInclusive = _gstslab.isInclusive.ToInt32() == 1 ? "Enabled" : "Disabled";
                    }
                    else
                    {
                        _item.GST = "0";
                        _item.GSTInclusive = "Disabled";
                    }
                    Slab _vatSlab = new Slab();
                    _vatSlab = GetVATSlabFromProduct(_product.id);
                    if (_vatSlab != null)
                    {
                        _item.VAT = _vatSlab.Value.ToString("N" + iNoofDecimals).Replace(",", "");
                        _item.VATInclusive = _vatSlab.isInclusive.ToInt32() == 1 ? "Enabled" : "Disabled";
                    }
                    else
                    {
                        _item.VAT = "0";
                        _item.VATInclusive = "Disabled";
                    }
                    Slab _AdditionalTaxSlab = new Slab();
                    _AdditionalTaxSlab = GetAdditionalTaxFromProduct(_product.id);
                    if (_AdditionalTaxSlab != null)
                    {
                        _item.AdditionalTax = _AdditionalTaxSlab.Value.ToString("N" + iNoofDecimals).Replace(",", "");
                        _item.AdditionalTaxInclusive = _AdditionalTaxSlab.isInclusive.ToInt32() == 1 ? "Enabled" : "Disabled";
                    }
                    else
                    {
                        _item.AdditionalTax = "0";
                        _item.AdditionalTaxInclusive = "Disabled";
                    }
                    _item.TotalStock = dtStocks.AsEnumerable().Where(x => x["id"].ToString() == _product.id.ToString()).Sum(x => x["Stock"].ToString().ToDecimal()).ToString("N" + iNoofDecimals).Replace(",","");
                    Dictionary<string, Unit> _RateAndStock = new Dictionary<string, Unit>();
                    var _units = db.ProductUnits.Where(x => x.FK_ProductID == _product.id)
                        .OrderByDescending(x => x.isBaseUnit)
                        .ToList();
                    if (_units.Count == 0)
                    {
                        Unit _unit = new Unit();
                        ProductRates prate = new ProductRates();
                        _item.SaleUnit = "Default";
                        _item.SalesStock = _item.TotalStock;
                        prate = db.ProductRates.Where(x => x.FK_ProductID == _product.id
                            && x.FK_UnitID == null && x.isDefault == true
                            ).FirstOrDefault();
                        if (prate != null)
                        {
                            _unit.Rate = prate.SalesRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _unit.PurchaseRate = prate.PurchaseRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _unit.MinimumSalesRate = prate.MinimumSalesRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                        }
                        Dictionary<string, string> _stocks = new Dictionary<string, string>();
                        foreach (User _usr in entUsers.Where(x => x.UserType == "All" || x.UserType == "Transaction").ToList())
                        {
                            ANIHelper _anihelper = new ANIHelper();
                            decimal dcmStock = _anihelper.GetStock(_item.ItemID.ToInt32(), _usr.RefID);
                            _stocks.Add(_usr.VanNO.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim(), dcmStock.ToString("N" + iNoofDecimals).Replace(",", ""));
                        }
                        _unit.Stock = _stocks;
                        _RateAndStock.Add("Default", _unit);
                    }
                    foreach (ProductUnit pu in _units)
                    {

                        Unit _unit = new Unit();

                        ProductRates prate = new ProductRates();
                        if (pu.isBaseUnit == 1)
                        {
                            prate = db.ProductRates.Where(x => x.FK_ProductID == _product.id
                            && x.FK_UnitID == null && x.isDefault == true
                            ).FirstOrDefault();
                            sBaseUnit = pu.Name.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim();
                            _item.MinimumSalesRate = prate.MinimumSalesRate.ToString("N" + iNoofDecimals).Replace(",", "");
                        }
                        else
                        {
                            prate = db.ProductRates.Where(x => x.FK_ProductID == _product.id
                             && x.FK_UnitID == pu.id && x.isDefault == true
                             ).FirstOrDefault();
                        }
                        if (productVRL.FK_DefaultSalesUnit != null && productVRL.FK_DefaultSalesUnit == pu.id)
                        {
                            _item.SaleUnit = pu.Name.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim(); ;
                            _item.SalesStock = (_item.TotalStock.ToDouble() / (pu.CF.ToDouble() == 0 ? 1 : pu.CF.ToDouble())).ToString("N" + iNoofDecimals).Replace(",", "");
                        }

                        if (prate != null)
                        {
                            _unit.Rate = prate.SalesRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _unit.PurchaseRate = prate.PurchaseRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                            _unit.MinimumSalesRate = (_item.MinimumSalesRate.ToDecimal() * pu.CF).ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                        }
                        Dictionary<string, string> _stocks = new Dictionary<string, string>();
                        foreach (User _usr in entUsers.Where(x => x.UserType == "All" || x.UserType == "Transaction").ToList())
                        {
                            ANIHelper _anihelper = new ANIHelper();
                            decimal dcmStock = _anihelper.GetStock(_item.ItemID.ToInt32(), _usr.RefID);
                            if (pu.CF != 0)
                            {
                                dcmStock = dcmStock / pu.CF.ToDecimal();
                            }
                            _stocks.Add(_usr.VanNO.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim(), dcmStock.ToString("N" + iNoofDecimals).Replace(",", ""));
                        }

                        _unit.Stock = _stocks;
                        _RateAndStock.Add(pu.Name.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim(), _unit);
                    }
                    if (_item.SaleUnit == "")
                    {
                        _item.SaleUnit = sBaseUnit;
                        _item.SalesStock = _item.TotalStock;
                    }
                    _item.RateAndStock = _RateAndStock;

                    entItems.Add(_product.id.ToString(), _item);
                }
                string sPath = FireHelper.sFirebaseCompany + "/Items";
                _firebaseClient = new FirebaseClient(sFirebasePath);
                await _firebaseClient
                 .Child(sPath)
                 .PatchAsync(entItems);
                return "All Items";
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<string> AddCompanyDetails()
        {
            Details _details = new Details();
            _details.CompanyName = FireHelper.sCompanyName.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "");
            _details.Address = FireHelper.sCompanyAddress.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "");
            _details.PhoneNumber = FireHelper.sCompanyMobileNumber;
            _details.SubEndDate = dtsubEndDate.ToString("yyyyMMdd");
            _details.DecimalPoint = iNoofDecimals.ToString();
            _details.LastUpdate = DateTime.Now.ToString();
            _details.CurrencyIcon = sCurrencyUnicode;
            _details.GSTNO = sGSTNo;
            _details.TRNNO = sTRNo;
            _details.ItemWiseDiscount = (Properties.Settings.Default.ItemWiseDiscount == true ? "Enabled" : "Disabled");
            _details.PrinterType = Properties.Settings.Default.PrinterType.ToString();
            _details.DisablePrinterButton= (Properties.Settings.Default.DisablePrintButton == true ? "Enabled" : "Disabled");
            _details.CreateNewCustomer = (Properties.Settings.Default.CreateNewCustomer == true ? "Enabled" : "Disabled");
            _details.FreeIssue = (Properties.Settings.Default.FreeIssue ? "Enabled" : "Disabled");
            _details.SalesReturn = (Properties.Settings.Default.SalesReturn ? "Enabled" : "Disabled");
            _details.CodeBasedBarcode = (Properties.Settings.Default.CodeBasedBarcode ? "Enabled" : "Disabled");
            
            string sPath = FireHelper.sFirebaseCompany + "/Details";
            _firebaseClient = new FirebaseClient(sFirebasePath);
            await _firebaseClient
           .Child(sPath)
           .PutAsync(_details);
            return "Company Details";
        }
        #endregion
        #region Single Update
        public async static Task<string> UpdateReports()
        {
            try
            {
                string sResult = "";
                if (Properties.Settings.Default.CompanyDetails)
                {
                    sResult += await FireHelper.AddCompanyDetails();
                }
                sResult += await FireHelper.AddCategories();
                sResult += await FireHelper.AddStocks();
                sResult += await FireHelper.AddSalesReport();
                
                 sResult += await FireHelper.AddLedgers();
                sResult += await FireHelper.AddItems();
               
                return sResult;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public async static Task StartSingleUpdate()
        {
            try
            {
                switch (sArgs[0].ToUpper())
                {
                    case "CUSTOMERS":
                        if (Properties.Settings.Default.Customers)
                        {
                            await FireHelper.AddCustomer(sArgs[1].ToString().ToInt32());
                        }
                        break;
                    case "ITEMS":
                        if (Properties.Settings.Default.ItemsAndStocks)
                        {
                            await FireHelper.AddItem(sArgs[1].ToString().ToInt32());
                        }
                        break;
                    case "USERS":
                        if (Properties.Settings.Default.Users)
                        {
                            await FireHelper.AddUser(sArgs[1]);
                        }
                        break;
                    case "DELORDER":
                        await FireHelper.DeleteOrderFromFirebase(sArgs[1].ToInt32());
                        break;
                    case "ALLITEMS":
                        if (Properties.Settings.Default.ItemsAndStocks)
                        {
                            await FireHelper.AddItems();
                            if (Properties.Settings.Default.CodeBasedBarcode)
                            {
                                await FireHelper.addItemBarcode();
                            }
                        }
                        break;
                    case "ALLUSERS":
                        if (Properties.Settings.Default.Users)
                        {
                            await FireHelper.AddAllUsers();
                            await FireHelper.AddAllDepos();
                        }
                        break;
                    case "REPORT":
                    //    await UpdateReports();
                        break;
                    case "DELCUST":
                        if (Properties.Settings.Default.Customers)
                        {
                            await DeleteNewCustomer(sArgs[1].ToString());
                        }
                        break;


                }
            }
            catch
            {

            }
           
        }
        public static void AddToFireBase(string sMasterString, string sId)
        {
            Process process = new Process();
            process.StartInfo.FileName = "MobileSync.exe";
            string sArguments = sMasterString + " \"" + sId;
            process.StartInfo.Arguments = sArguments;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public async static Task<string> AddCustomer(int iCustomerID)
        {
            try
            {
                atACCContextEntities db = atContext.CreateContext();
                DataTable dtCustomers = new DataTable();
                using (SqlConnection conn = new SqlConnection(sConnectionString))
                {
                    conn.Open();
                    try
                    {
                        
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "spCustomerBalances";
                        cmd.CommandType = CommandType.StoredProcedure;
                        dtCustomers.Load(cmd.ExecuteReader());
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
                Customers _customers = dtCustomers.AsEnumerable().Select(
                    x => new Customers
                    {
                        CustomerID = x["id"].ToString(),
                        Name = x["Name"].ToString(),
                        ArabicName = x["ArabicName"].ToString(),
                        GSTNO= x["GSTNO"].ToString(),
                        VATNO = x["VATNO"].ToString(),
                        Balance = x["Balance"].ToString().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", ""),
                        MobileNumber = x["PartyMobile"].ToString(),
                        Address = x["Address"].ToString(),
                        TRNNO = x["VATNO"].ToString(),
                        EmployeeMobile= x["EmployeeMobile"].ToString(),
                        CustomerCode = x["Code"].ToString()
                    }
                    ).ToList().Where(y=>y.CustomerID== iCustomerID.ToString()).SingleOrDefault();

                string sPath = FireHelper.sFirebaseCompany + "/Customers";
                await _firebaseClient
                  .Child(sPath)
                  .Child(iCustomerID.ToString())
                  .PutAsync(_customers);
                return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async static Task DeleteNewCustomer(string sID)
        {
            string sPath = FireHelper.sFirebaseCompany + "/Order/";
            await _firebaseClient
                .Child(sPath)
                .Child("NEWCUSTOMER")
                .Child(sID)
                .DeleteAsync();
        }
        public async static Task DeleteOrderFromFirebase(int iOrderID)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                var salesOrder = (from ord in db2.SalesOrderHDRs
                                  join dp in db2.Branches on ord.FK_DepoBranchID equals dp.id
                                  where ord.id == iOrderID
                                  select new
                                  {
                                      VanSalesNo = ord.VANSalesVoucherNo,
                                      DepoName = dp.Name
                                  }).SingleOrDefault();

                if (salesOrder == null) { return; }

                string sPath = FireHelper.sFirebaseCompany + "/Order";
                await _firebaseClient
                    .Child(sPath)
                    .Child(salesOrder.DepoName)
                    .Child(salesOrder.VanSalesNo)
                    .DeleteAsync();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public async static Task AddUser(string sMobileNo)
        {
            try
            {
                User user = new User();
                atACCContextEntities db = atContext.CreateContext();
                user = (from emp in db.Employees
                        join dtl in db.EmployeeDTLs on emp.id equals dtl.FK_EmployeeID
                        where emp.mobileLogin == true
                        && dtl.Mobile == sMobileNo
                        select new User
                        {
                            GenerateInvoicePrivilege = "Disable",
                            ID = dtl.Mobile,
                            Name = emp.Name,
                            RatePrivilege = (emp.RateEdit == true ? "Enabled" : "Disable"),
                            ReceiptCalendarPrivilege = (emp.DateEdit == true ? "Enabled" : "Disable"),
                            ReceiptPortalPrivilege = (emp.Receipt == true ? "Enabled" : "Disable"),
                            SalesReportPrivilege = (emp.SalesReport == true ? "Enabled" : "Disable"),
                            StockVisibiltyPrivilege = (emp.StockVisiblity == true ? "Enabled" : "Disable"),
                            HidePurchaseRate = (emp.HidePurchaseRate == true ? "Enabled" : "Disable"),

                            VanNO = emp.TB_ADM_Branch1.Name == null ? "" : emp.TB_ADM_Branch.Name,
                            RefID = (int)emp.FK_DepotID,
                            UserType = emp.FK_MobilePrevilage == (int)ENMVMobileprivilege.All ? "All" :
                            (emp.FK_MobilePrevilage == (int)ENMVMobileprivilege.Transaction ? "Transaction" : "MISReport"),
                            empID = emp.id,
                            SalesManWiseParty = emp.SalesManWiseCustomers == true ? "Enabled" : "Disabled",
                            ArabicPrint = emp.ArabicPrint == true ? "Enabled" : "Disabled",
                            ImageSelection = emp.ImageSelection == true ? "Enabled" : "Disabled",
                            SalesRateLessThanPurchaseRate = emp.SalesRateLessThanPurchaseRate == true ? "Enabled" : "Disabled",
                            BlockNegativeStock = emp.blockNegativeStock == true ? "Enabled" : "Disabled",
                            BlockSalesRateLessThanMinimumSalesRate = emp.BlockSalesRateLessThanMinimumSalesRate == true ? "Enabled" : "Disabled",
                            HideCashReceived = emp.HideCashReceived == true ? "Enabled" : "Disabled",
                            HideCardReceived = emp.HideCardReceived == true ? "Enabled" : "Disabled",
                            HideRoundoff = emp.HideRoundoff == true ? "Enabled" : "Disabled",
                            HideTotalStock = emp.HideTotalStock == true ? "Enabled" : "Disabled"
                        }
                   ).SingleOrDefault();
                string sPath = FireHelper.sFirebaseCompany + "/USERS";
                await _firebaseClient
                .Child(sPath)
                .Child(sMobileNo)
                .PutAsync(user);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            
        }
        public async static Task AddItem(int iproductID)
        {
            try
            {
                atACCContextEntities db = atContext.CreateContext();
                Product _product = db.Products.Where(x => x.Status == 1 && x.id == iproductID && x.Status == 1).SingleOrDefault();
                string sBaseUnit = "";
                if (_product == null) { return; }
                Items _item = new Items();
                _item.Code = _product.Code.Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim();
                _item.ItemName = _product.Name.Trim();
                _item.Description = _product.Description;
                _item.ItemID = _product.id.ToString();
                var productVRL = db.ProductVRLs.Where(x => x.FK_ProductID == _product.id).SingleOrDefault();

                Slab _gstslab = new Slab();
                _gstslab = GetGSTSlabFromProduct(_product.id);
                if (_gstslab != null)
                {
                    _item.GST = _gstslab.Value.ToString("N" + iNoofDecimals).Replace(",", "");
                    _item.GSTInclusive = _gstslab.isInclusive.ToInt32() == 1 ? "Enabled" : "Disabled";
                }
                else
                {
                    _item.GST = "0";
                    _item.GSTInclusive = "Disabled";
                }
                Slab _vatSlab = new Slab();
                _vatSlab = GetVATSlabFromProduct(_product.id);
                if (_vatSlab != null)
                {
                    _item.VAT = _vatSlab.Value.ToString("N" + iNoofDecimals).Replace(",", "");
                    _item.VATInclusive = _vatSlab.isInclusive.ToInt32() == 1 ? "Enabled" : "Disabled";
                }
                else
                {
                    _item.VAT = "0";
                    _item.VATInclusive = "Disabled";
                }
                Slab _AdditionalTaxSlab = new Slab();
                _AdditionalTaxSlab = GetAdditionalTaxFromProduct(_product.id);
                if (_AdditionalTaxSlab != null)
                {
                    _item.AdditionalTax = _AdditionalTaxSlab.Value.ToString("N" + iNoofDecimals).Replace(",", "");
                    _item.AdditionalTaxInclusive = _AdditionalTaxSlab.isInclusive.ToInt32() == 1 ? "Enabled" : "Disabled";
                }
                else
                {
                    _item.AdditionalTax = "0";
                    _item.AdditionalTaxInclusive = "Disabled";
                }
                _item.TotalStock = dtStocks.AsEnumerable().Where(x => x["id"].ToString() == _product.id.ToString()).Sum(x => x["Stock"].ToString().ToDecimal()).ToString("N" + iNoofDecimals).Replace(",", "");
                Dictionary<string, Unit> _RateAndStock = new Dictionary<string, Unit>();
                var _units = db.ProductUnits.Where(x => x.FK_ProductID == _product.id)
                    .OrderByDescending(x => x.isBaseUnit)
                    .ToList();
                if (_units.Count == 0)
                {
                    Unit _unit = new Unit();
                    ProductRates prate = new ProductRates();
                    _item.SaleUnit = "Default";
                    _item.SalesStock = _item.TotalStock;
                    prate = db.ProductRates.Where(x => x.FK_ProductID == _product.id
                            && x.FK_UnitID == null && x.isDefault == true
                            ).FirstOrDefault();
                    if (prate != null)
                    {
                        _unit.Rate = prate.SalesRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                        _unit.PurchaseRate = prate.PurchaseRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                        _unit.MinimumSalesRate = prate.MinimumSalesRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                    }
                    Dictionary<string, string> _stocks = new Dictionary<string, string>();
                    foreach (User _usr in entUsers.Where(x => x.UserType == "All" || x.UserType == "Transaction").ToList())
                    {
                        ANIHelper _anihelper = new ANIHelper();
                        decimal dcmStock = _anihelper.GetStock(_item.ItemID.ToInt32(), _usr.RefID);
                        _stocks.Add(_usr.VanNO, dcmStock.ToString("N" + iNoofDecimals).Replace(",", ""));
                    }
                    _unit.Stock = _stocks;
                    _RateAndStock.Add("Default", _unit);

                }
                foreach (ProductUnit pu in _units)
                {

                    Unit _unit = new Unit();

                    ProductRates prate = new ProductRates();
                    if (pu.isBaseUnit == 1)
                    {
                        prate = db.ProductRates.Where(x => x.FK_ProductID == _product.id
                        && x.FK_UnitID == null && x.isDefault == true
                        ).FirstOrDefault();
                        sBaseUnit = pu.Name;
                        _item.MinimumSalesRate = prate.MinimumSalesRate.ToString("N" + iNoofDecimals).Replace(",", "");
                    }
                    else
                    {
                        prate = db.ProductRates.Where(x => x.FK_ProductID == _product.id
                         && x.FK_UnitID == pu.id && x.isDefault == true
                         ).FirstOrDefault();
                    }
                    if (productVRL.FK_DefaultSalesUnit != null && productVRL.FK_DefaultSalesUnit == pu.id)
                    {
                        _item.SaleUnit = pu.Name;
                        _item.SalesStock = (_item.TotalStock.ToDouble() / (pu.CF.ToDouble() == 0 ? 1 : pu.CF.ToDouble())).ToString("N" + iNoofDecimals).Replace(",", "");
                    }

                    if (prate != null)
                    {
                        _unit.Rate = prate.SalesRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                        _unit.PurchaseRate = prate.PurchaseRate.ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                        _unit.MinimumSalesRate = (_item.MinimumSalesRate.ToDecimal() * pu.CF).ToString2().ToDecimal().ToString("N" + iNoofDecimals).Replace(",", "");
                    }
                    Dictionary<string, string> _stocks = new Dictionary<string, string>();
                    foreach (User _usr in entUsers.Where(x => x.UserType == "All" || x.UserType == "Transaction").ToList())
                    {
                        ANIHelper _anihelper = new ANIHelper();
                        decimal dcmStock = _anihelper.GetStock(_item.ItemID.ToInt32(), _usr.RefID);
                        if (pu.CF != 0)
                        {
                            dcmStock = dcmStock / pu.CF.ToDecimal();
                        }
                        _stocks.Add(_usr.VanNO, dcmStock.ToString("N" + iNoofDecimals).Replace(",", ""));
                    }

                    _unit.Stock = _stocks;
                    _RateAndStock.Add(pu.Name, _unit);
                }
                if (_item.SaleUnit == "")
                {
                    _item.SaleUnit = sBaseUnit;
                    _item.SalesStock = _item.TotalStock;
                }
                _item.RateAndStock = _RateAndStock;
                string sPath = FireHelper.sFirebaseCompany + "/Items";
                await _firebaseClient
                 .Child(sPath)
                 .Child(_product.id.ToString())
                 .PutAsync(_item);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region Syncing
        public  static void StartSync()
        {
            if (Properties.Settings.Default.FinancialPeriodID == 0) { return; }
            if (Properties.Settings.Default.LoginBranchID == 0) { return; }
            if (Properties.Settings.Default.SyncOrders)
            {
                try
                {
                    SubscribeAddUpdateOrder();
                   // SubscribeDeleteOrder();
                }
                catch(Exception ex)
                {
                    throw ex;
                }
            }
            if(Properties.Settings.Default.SyncSales || Properties.Settings.Default.SyncReceipt)
            {
                try
                {
                    SubscribeAddUpdateSalesInvoice();
                }
                catch(Exception ex)
                {
                    throw ex;
                }
            }
            
           
        }

        #region Sales Order
       
        public static void SubscribeDeleteOrder()
        {
            FirebaseClient _firebaseClient1 = new FirebaseClient(sFirebasePath);
            string sPath = FireHelper.sFirebaseCompany + "/DeletedOrder/";
            var loc = _firebaseClient1
           .Child(sPath)
           .AsObservable<Object>()
           .Subscribe(eventReceived =>
           {
               // check to see what type of FirebaseEvent was detected by the subscription
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.Delete)
               {
                   // Implimented in Seperate subscription
               }
               // record was added or updated
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate)
               {
                   
                   string sKey = eventReceived.Key;
                    
                           if (IsOrderAlreadyDeleted(sKey))
                           {
                               DeleteSalesOrder(sKey);
                               UpdateOrderDeleteStatus(sKey);
                           }
                    
                   
               }

           });
            
        }
        public static void DeleteSalesOrder(string sKey)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                SalesOrderHDR salesOrderHDR = db.SalesOrderHDRs.Where(x => x.VANSalesVoucherNo == sKey).SingleOrDefault();
                if (salesOrderHDR != null)
                {
                    List<SalesOrderDTL> salesOrderDTLs = db.SalesOrderDTLs.Where(X => X.FK_SalesOrderHDRID == salesOrderHDR.id).ToList();
                    foreach (SalesOrderDTL _dtl in salesOrderDTLs)
                    {
                        db.DeleteObject(_dtl);
                    }
                    db.DeleteObject(salesOrderHDR);
                    db.SaveChanges();
                }
            }
        }
        
        public  static void SubscribeAddUpdateOrder()
        {
            FirebaseClient _firebaseClient1 = new FirebaseClient(sFirebasePath);
            string sPath = FireHelper.sFirebaseCompany + "/Order/";
            var loc = _firebaseClient1
           .Child(sPath)
           .AsObservable<Object>()
           .Subscribe(eventReceived =>
           {
               // check to see what type of FirebaseEvent was detected by the subscription
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.Delete)
               {
                  // Implimented in Seperate subscription
               }
               // record was added or updated
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate)
               {

                   string sKey = eventReceived.Key;
                   
                   if (sKey.Contains("NEWCUSTOMER"))
                   {
                       JObject jObject = (JObject)eventReceived.Object;
                       Dictionary<string, NewCustomer> customers;
                       customers = jObject.ToObject<Dictionary<string, NewCustomer>>();
                       foreach (var _customer in customers)
                       {
                           CreateNewCustomer(_customer.Value);
                       }
                   }
                   else
                   {
                       JObject jObject = (JObject)eventReceived.Object;
                       if (jObject != null)
                       {
                           Dictionary<string, OrderHDR> Orders;
                           Orders = jObject.ToObject<Dictionary<string, OrderHDR>>();
                           foreach (var _order in Orders)
                           {
                               if (IsOrderHashChanged(_order))
                               {
                                   iCurrentDepoID = getDepoID(sKey);
                                   sCurrentDepoName = sKey;
                                   if (iCurrentDepoID == 0) { continue; }
                                   using (atACCContextEntities db1 = atContext.CreateContext())
                                   {
                                       currentEmployee = db1.Employees.Where(x =>  x.FK_DepotID == iCurrentDepoID && x.mobileLogin == true).SingleOrDefault();
                                   }
                                   if (_order.Value.Items != null)
                                   {
                                       if (_order.Value.Status != null && _order.Value.Status == "Confirmed")
                                       {
                                           if (AddorUpdateSalesOrder(_order.Value, sKey))
                                           {
                                               UpdateOrderHash(_order);
                                           }
                                       }
                                   }
                               }
                           }
                       }
                   }
               }

           });
        }
        public static bool IsOrderAlreadyDeleted(string sKey)
        {
            try
            {
                if (entOrderDeleteHashes.Where(x => x ==Convert.ToInt64(sKey)).Any())
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void UpdateOrderDeleteStatus(string sKey)
        {
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "insert into tblOrderDeletedHash values(" + sKey + ")";
                    DataTable dt = new DataTable();
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    command.ExecuteNonQuery();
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
            entOrderDeleteHashes.Add(Convert.ToInt64(sKey));
        }
        public static bool IsOrderHashChanged(KeyValuePair<string,OrderHDR> _order)
        {
            try
            {
                string sOrderHdrFields = _order.Key + _order.Value.DeliveryDate + _order.Value.Amount + _order.Value.UpdatedBy + _order.Value.UpdatedTime;
                if (entOrderHashes.Where(x => x == sOrderHdrFields).Any())
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void UpdateOrderHash(KeyValuePair<string, OrderHDR> _order)
        {
            string sOrderHdrFields = _order.Key + _order.Value.DeliveryDate + _order.Value.Amount + _order.Value.UpdatedBy + _order.Value.UpdatedTime;
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "insert into tblOrderHash(OrderHashCodes,CreateDate) values('" + sOrderHdrFields + "',getdate())";
                    DataTable dt = new DataTable();
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    command.ExecuteNonQuery();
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
            entOrderHashes.Add(sOrderHdrFields);
        }
        private static int getSalesTypeFromName(string sName)
        {
             MasterValue mvType= entSalesTypes.Where(x => x.Name == sName).SingleOrDefault();
            if(mvType!=null)
            {
                return mvType.id;
            }
            else
            {
                return (int)ENMVMTSalesType.None;
            }
        }
        private static string CreateNewCustomer(NewCustomer _newCustomer)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ANIHelper objHelper = new ANIHelper();
                Party _party= db2.Parties.Where(x => x.Name == _newCustomer.CustomerName).FirstOrDefault();
                if(_party!=null)
                {
                    FireHelper.AddToFireBase("CUSTOMERS", _party.FK_Account.ToString());
                    FireHelper.AddToFireBase("DELCUST", _newCustomer.ID);
                    return _party.FK_Account.ToString();
                }

                string spartyCode = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0, "");
                AccountLedger Ledger = objHelper.CreateAccount(ref db2, (int)EnContextID.ANI_Party, spartyCode, _newCustomer.CustomerName , 25, iCurrencyID, 1); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                Party m_Party = new Party();
                PartyDTL m_PartyDTL = new PartyDTL();
                //** Main Details ** Table = TB_ADM_Party//
                m_Party.ContextID = (int)EnContextID.ANI_Party;
                m_Party.LocationID = GlobalFunctions.LoginLocationID;
                m_Party.LoginUserID = GlobalFunctions.LoginUserID;
                m_Party.Code = spartyCode;
                m_Party.Name = _newCustomer.CustomerName;
                m_Party.FK_Account = Ledger.id;
                m_Party.Status = 1;
                m_Party.FK_CurrencyHDRID = iCurrencyID;
                m_Party.ExRate = 1;
                //** Contact Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ContextID = m_Party.ContextID;
                m_PartyDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_PartyDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_PartyDTL.ContactPerson = "";
                m_PartyDTL.Address1 = _newCustomer.Address;
                m_PartyDTL.Address2 = "";
                m_PartyDTL.Address3 = "";
                m_PartyDTL.City = "";
                m_PartyDTL.State = "";
                m_PartyDTL.Country = "";
                m_PartyDTL.PostalCode = "";
                m_PartyDTL.TelephoneNumber = "";
                m_PartyDTL.MobileNumber = _newCustomer.PhoneNumber;
                m_PartyDTL.OBDate = DateTime.Now;
                m_PartyDTL.Email = "";


                int iDepoID = getDepoID(_newCustomer.VehicleNo);
                int iEmployeeID = db2.Employees.Where(x => x.FK_DepotID == iDepoID).Select(x => x.id).FirstOrDefault();
                if (iEmployeeID != 0)
                {
                    m_PartyDTL.FK_EmployeeSalesRep = iEmployeeID;
                }

                m_PartyDTL.OpeningBalance = 0;
                m_PartyDTL.CreditLimit = 0;
                m_PartyDTL.DueDays = 0;
                m_PartyDTL.DayLimit = 0;
                m_PartyDTL.MinimumBalance = 0;
                m_PartyDTL.DiscountPercentage = 0;

                //** Shipping Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ShippingContactPerson = "";
                m_PartyDTL.ShippingAddress1 = "";
                m_PartyDTL.ShippingAddress2 = "";
                m_PartyDTL.ShippingAddress3 = "";
                m_PartyDTL.ShippingPhoneNumber = "";
                m_PartyDTL.ShippingRemarks = "";
                m_PartyDTL.FK_MVCustomerType = null;
                m_PartyDTL.Tax1No = "";
                m_PartyDTL.Tax2No = _newCustomer.TRNNumber;
                m_PartyDTL.Tax3No = "";
                

                //** Other Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.BankName = "";
                m_PartyDTL.BankAccountName = "";
                m_PartyDTL.BankAccountNo = "";
                m_PartyDTL.IFSCCode = "";
                m_PartyDTL.UserField1 = "";
                m_PartyDTL.UserField2 = "";
                m_PartyDTL.userField3 = "";
                m_PartyDTL.userfield4 = "";
                m_PartyDTL.PartyGroup = "";
                m_PartyDTL.FK_PartyID = m_Party.id;
                db2.Parties.AddObject(m_Party);
                db2.PartyDTLs.AddObject(m_PartyDTL);
                db2.SaveChanges();
                FireHelper.AddToFireBase("CUSTOMERS", Ledger.id.ToString());
                FireHelper.AddToFireBase("DELCUST", _newCustomer.ID);
                return Ledger.id.ToString();

            }
            catch(Exception ex)
            {
                File.WriteAllText(Application.StartupPath + "\\MobileLog_NewCustomer.txt", ex.Message);
                if (ex.InnerException != null)
                {
                    File.WriteAllText(Application.StartupPath + "\\MobileLog_NewCustomer_Inner.txt", ex.InnerException.Message);
                }
                return "";
            }
        }
        public static bool AddorUpdateSalesOrder(OrderHDR _OrderHDR,string sVANNo)
        {
            try
            {
                SalesOrderHDR entSalesOrderHDR;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    bool blnNewRec = false;

                    entSalesOrderHDR = db.SalesOrderHDRs.Where(x => x.VANSalesVoucherNo == _OrderHDR.OrderID).SingleOrDefault();
                    if (entSalesOrderHDR == null) // NewOrder
                    {
                        blnNewRec = true;
                        entSalesOrderHDR = new SalesOrderHDR();
                        entSalesOrderHDR.LocationID = Properties.Settings.Default.LoginBranchID;
                        entSalesOrderHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                        if (_OrderHDR.SalesType != null && _OrderHDR.SalesType.Trim() != "")
                        {
                            entSalesOrderHDR.FK_SalesType = getSalesTypeFromName(_OrderHDR.SalesType);
                        }
                        else
                        {
                            entSalesOrderHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                        }
                        entSalesOrderHDR.VoucherNo = GetSeqNo("", sVANNo, entSalesOrderHDR.FK_SalesType.ToInt32());
                        entSalesOrderHDR.VANSalesVoucherNo = _OrderHDR.OrderID;
                        entSalesOrderHDR.FK_DepoBranchID = iCurrentDepoID;
                      
                    }
                    else
                    {
                        blnNewRec = false;
                        if (_OrderHDR.SalesType != null && _OrderHDR.SalesType.Trim() != "")
                        {
                            entSalesOrderHDR.FK_SalesType = getSalesTypeFromName(_OrderHDR.SalesType);
                        }
                        else
                        {
                            entSalesOrderHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                        }
                    }
                    
                    entSalesOrderHDR.FK_CashAccountID = _OrderHDR.CustomerID.ToInt32();
                    entSalesOrderHDR.FK_SalesmanID = currentEmployee.id;
                    if (!blnSanctioningRequiredSalesOrder)
                    {
                        entSalesOrderHDR.Sanctioned = true;
                    }
                    else
                    {
                        entSalesOrderHDR.Sanctioned = false;
                    }
                    entSalesOrderHDR.VoucherDate = ConvertMilliSecondsToDateTime(_OrderHDR.OrderingDate);
                    entSalesOrderHDR.DeliveryDate = ConvertMilliSecondsToDateTime(_OrderHDR.DeliveryDate);
                    entSalesOrderHDR.FK_SalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
                    entSalesOrderHDR.FK_CurrencyHdrID = iCurrencyID;
                    entSalesOrderHDR.ExRate = 1;
                    entSalesOrderHDR.DueDays = 0;
                    entSalesOrderHDR.PartysName = _OrderHDR.CustomerName;
                    entSalesOrderHDR.Remarks = _OrderHDR.RefNo==null?"":_OrderHDR.RefNo;

                    entSalesOrderHDR.Sanctioned = true;
                    entSalesOrderHDR.AddnlDiscountPerc = 0;
                    entSalesOrderHDR.AddnlDiscount = 0;
                    entSalesOrderHDR.GrandTotal = _OrderHDR.Amount.ToDecimal();
                    entSalesOrderHDR.AddnlRoundoff = 0;
                    entSalesOrderHDR.MobileNumber = "";
                    entSalesOrderHDR.CardNumber = "";
                    entSalesOrderHDR.CashReceivedAmount = 0;
                    if (blnNewRec)
                    {
                        db.SalesOrderHDRs.AddObject(entSalesOrderHDR);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entSalesOrderHDR, System.Data.EntityState.Modified);
                    }
                    // Delete Old Orders
                    #region Removing Deleted Items
                    List<SalesOrderDTL> entOldSalesOrderDTLs = db.SalesOrderDTLs.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
                    foreach (var deletedItem in entOldSalesOrderDTLs)
                    {
                        if (!_OrderHDR.Items.Keys.Where(x => x == deletedItem.ItemNote).Any())
                        {
                            db.SalesOrderDTLs.DeleteObject(deletedItem);
                        }
                    }
                    #endregion
                    //---------
                    foreach (var dtl in _OrderHDR.Items)
                    {
                        bool blnNewItem = false;
                        SalesOrderDTL entSalesOrderDTL = db.SalesOrderDTLs.Where(x => x.ItemNote == dtl.Key && x.FK_SalesOrderHDRID== entSalesOrderHDR.id).SingleOrDefault();
                        if (entSalesOrderDTL == null)
                        {
                            blnNewItem = true;
                            entSalesOrderDTL = new SalesOrderDTL();
                            entSalesOrderDTL.ItemNote = dtl.Key;
                        }
                        else
                        {
                            blnNewItem = false;
                        }
                        entSalesOrderDTL.LocationID = Properties.Settings.Default.LoginBranchID;
                        entSalesOrderDTL.FK_SalesOrderHDRID = entSalesOrderHDR.id;
                        entSalesOrderDTL.FK_ProductID = dtl.Value.ItemID.ToInt32();
                        entSalesOrderDTL.FK_UnitID = GetUnitIDFromName(dtl.Value.ItemID.ToInt32(), dtl.Value.Unit);
                        if(dtl.Value.Rate.ToDecimal()==0)
                        {
                            ANIHelper _anihelper = new ANIHelper();
                           ProductRates _prate= _anihelper.GetDefaultRate(db, entSalesOrderDTL.FK_ProductID.ToInt32(), null, entSalesOrderDTL.FK_UnitID, null);
                            if(_prate!=null)
                            {
                                entSalesOrderDTL.Rate = _prate.SalesRate;
                            }
                            entSalesOrderDTL.FreeQty = dtl.Value.Qty.ToDecimal();
                            entSalesOrderDTL.Qty = 0;
                            entSalesOrderDTL.Amount = 0;
                            entSalesOrderDTL.NetAmount = 0;

                        }
                        else
                        {
                            entSalesOrderDTL.Rate = dtl.Value.Rate.ToDecimal();
                            entSalesOrderDTL.Qty = dtl.Value.Qty.ToDecimal();
                            entSalesOrderDTL.FreeQty = 0;
                            entSalesOrderDTL.Amount = dtl.Value.Total.ToDecimal();
                            entSalesOrderDTL.NetAmount = dtl.Value.Total.ToDecimal();
                        }
                        entSalesOrderDTL.TaxableAmount = entSalesOrderDTL.Amount;
                        entSalesOrderDTL.SpcialDiscount = dtl.Value.DiscAmount.ToDecimal();
                        entSalesOrderDTL.DiscountPerc = dtl.Value.DiscPercentage.ToDecimal();
                        entSalesOrderDTL.SlabDiscountPerc = 0;
                        entSalesOrderDTL.SlabDiscount = 0;
                        entSalesOrderDTL.AddnlDiscount = 0;
                        if (dtl.Value.InclusiveRate.ToDecimal() != 0)
                        {
                            entSalesOrderDTL.InclusiveRate = dtl.Value.InclusiveRate.ToDecimal();
                        }
                        else
                        {
                            entSalesOrderDTL.InclusiveRate = dtl.Value.Rate.ToDecimal();
                        }
                        Slab _gstslab = GetGSTSlabFromProduct(entSalesOrderDTL.FK_ProductID.Value);
                        Slab _vatSlab = GetVATSlabFromProduct(entSalesOrderDTL.FK_ProductID.Value);
                        Slab _cessSlab = GetAdditionalTaxFromProduct(entSalesOrderDTL.FK_ProductID.Value);
                        if (_cessSlab != null && dtl.Value.CESSAmount.ToDecimal() != 0)
                        {
                            entSalesOrderDTL.AddnlTaxAmount = dtl.Value.CESSAmount.ToDecimal();
                            entSalesOrderDTL.AddnlTaxPerc = _cessSlab.Value;
                            entSalesOrderDTL.FK_AddnlTaxSlabID = _cessSlab.id;
                        }
                        else
                        {
                            entSalesOrderDTL.AddnlTaxAmount = 0;
                            entSalesOrderDTL.AddnlTaxPerc = 0;
                        }
                        if (_gstslab != null && dtl.Value.GSTAmount.ToDecimal() != 0)
                        {
                            entSalesOrderDTL.CGSTPerc = _gstslab.Value / 2;
                            entSalesOrderDTL.CGSTAmount = (dtl.Value.GSTAmount.ToDecimal() / 2);
                            entSalesOrderDTL.SGSTPerc = _gstslab.Value / 2;
                            entSalesOrderDTL.SGSTAmount = entSalesOrderDTL.CGSTAmount;
                            entSalesOrderDTL.FK_GSTSlabID = _gstslab.id;
                        }
                        else
                        {
                            entSalesOrderDTL.CGSTPerc = 0;
                            entSalesOrderDTL.CGSTAmount = 0;
                            entSalesOrderDTL.SGSTPerc = 0;
                            entSalesOrderDTL.SGSTAmount = 0;
                            entSalesOrderDTL.IGSTPerc = 0;
                            entSalesOrderDTL.IGSTAmount = 0;
                        }
                        if (_vatSlab != null && dtl.Value.VATAmount.ToDecimal() != 0)
                        {
                            entSalesOrderDTL.VATPerc = _vatSlab.Value;
                            entSalesOrderDTL.VATAmount = dtl.Value.VATAmount.ToDecimal();
                            entSalesOrderDTL.FK_VATSlabID = _vatSlab.id;
                        }
                        else
                        {
                            entSalesOrderDTL.VATPerc = 0;
                            entSalesOrderDTL.VATAmount = 0;
                        }

                        entSalesOrderDTL.ExcisePerc = 0;
                        entSalesOrderDTL.ExciseAmount = 0;
                        entSalesOrderDTL.Tax1Perc = 0;
                        entSalesOrderDTL.Tax1Amount = 0;
                        entSalesOrderDTL.Tax2Perc = 0;
                        entSalesOrderDTL.Tax2Amount = 0;
                        entSalesOrderDTL.Tax3Perc = 0;
                        entSalesOrderDTL.Tax3Amount = 0;
                        
                        entSalesOrderDTL.AddnlDiscPerc = 0;
                        if (blnNewItem)
                        {
                            db.SalesOrderDTLs.AddObject(entSalesOrderDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(entSalesOrderDTL, System.Data.EntityState.Modified);
                        }

                    }
                    db.SaveChanges();
                    return true;
                }
            }
            catch(Exception ex)
            {
                File.WriteAllText(Application.StartupPath + "\\MobileLog.txt", ex.Message);
                return false;
            }
        }
        public static int? GetUnitIDFromName(int iProductID,string sUnitName)
        {
            try
            {
                atACCContextEntities db = atContext.CreateContext();
                ProductUnit pu = db.ProductUnits.Where(x => x.FK_ProductID == iProductID
                 && x.Name == sUnitName
                ).FirstOrDefault();
                if (pu != null)
                {
                    return pu.id;
                }
                else
                {
                    return null;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private static string GetSeqNo(string svno,string sVanNo,int iSalesType)
        {
            try
            {
                int iDepoID = entUsers.Where(x => x.VanNO == sVanNo).SingleOrDefault().RefID;
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalesOrder, iSalesType, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
     
        public static int getDepoID(string sVANNo)
        {
            try
            {
                return entUsers.Where(x => x.VanNO == sVANNo).SingleOrDefault().RefID;
            }
            catch
            {
                return 0;
            }
        }
        public static void DeleteSalesOrder(int _orderID)
        {
            try
            {
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    SalesOrderHDR entSalesOrderHDR = db.SalesOrderHDRs.Where(x => x.id == _orderID).SingleOrDefault();
                    List<SalesOrderDTL> entsalesOrderDTLs = db.SalesOrderDTLs.Where(x => x.FK_SalesOrderHDRID == _orderID).ToList();
                    foreach (SalesOrderDTL _orderDTL in entsalesOrderDTLs)
                    {
                        db.DeleteObject(_orderDTL);
                    }
                    db.DeleteObject(entSalesOrderHDR);
                    db.SaveChanges();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static IEnumerable<DateTime> EachDay(DateTime from, DateTime thru)
        {
            for (var day = from.Date; day.Date <= thru.Date; day = day.AddDays(1))
                yield return day;
        }
        #endregion
        #region Sales Invoice
        public static void SubscribeAddUpdateSalesInvoice()
        {
            try
            {
                string sDay = FireHelper.dtSyncDate.Year.ToString() + "-" + FireHelper.dtSyncDate.Month.ToString() + "-" + FireHelper.dtSyncDate.Day.ToString();
                FirebaseClient _firebaseClient1 = new FirebaseClient(sFirebasePath);
                string sPath = FireHelper.sFirebaseCompany + "/Bills/" + sDay + "/";
                var loc = _firebaseClient1
               .Child(sPath)
               .AsObservable<Object>()
               .Subscribe(eventReceived =>
               {
               // check to see what type of FirebaseEvent was detected by the subscription
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.Delete)
               {
                   // Implimented in Seperate subscription
               }
               // record was added or updated
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate)
                   {
                       string sVANNo = eventReceived.Key;
                       if (eventReceived.Object != null)
                       {
                           JObject _jobject = (JObject)eventReceived.Object;
                           if (_jobject == null) { return; }
                           Dictionary<string, BillHDR> _bills = _jobject.ToObject<Dictionary<string, BillHDR>>();
                               foreach (var bill in _bills)
                               {
                                   if (bill.Value.Items==null) // Cash Receipt
                                   {
                                       if (Properties.Settings.Default.SyncReceipt)
                                       {
                                           if (IsSalesHashChanged(bill))
                                           {
                                               string sKey = eventReceived.Key;
                                               iCurrentDepoID = getDepoID(sKey);
                                               sCurrentDepoName = sKey;
                                               if (iCurrentDepoID == 0) { continue; }
                                               using (atACCContextEntities db = atContext.CreateContext())
                                               {
                                                   currentEmployee = db.Employees.Where(x => x.FK_DepotID == iCurrentDepoID && x.mobileLogin==true).SingleOrDefault();
                                               }
                                               if (bill.Value.CashReceived.ToDecimal() > 0)
                                               {
                                                   AddorUpdateCashReceipt(bill.Value, sVANNo);
                                               }
                                               if(bill.Value.CardReceived.ToDecimal()>0)
                                               {
                                                   AddorUpdateBankReceipt(bill.Value, sVANNo);
                                               }
                                               UpdateSalesHash(bill);
                                           }
                                       }
                                   }
                                   else  // Sales Bill
                                   {
                                       if (Properties.Settings.Default.SyncSales)
                                       {
                                           if (IsSalesHashChanged(bill))
                                           {
                                               if (bill.Value.Items == null) { continue; }
                                               string sKey = eventReceived.Key;
                                               iCurrentDepoID = getDepoID(sKey);
                                               if (iCurrentDepoID == 0) { continue; }
                                               using (atACCContextEntities db = atContext.CreateContext())
                                               {
                                                   currentEmployee = db.Employees.Where(x => x.FK_DepotID == iCurrentDepoID).SingleOrDefault();
                                               }
                                               if (AddorUpdateSalesInvoice(bill.Value, sVANNo))
                                               {
                                                   UpdateSalesHash(bill);
                                               }
                                           }
                                       }
                                   }
                               }
                           
                       }
                   }

               });
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
       
        public static bool AddorUpdateSalesInvoice(BillHDR _billHdr,string sVANNo)
        {
            try
            {
                SalesHDR entSalesHDR;
                ANIHelper aniHelper = new ANIHelper();
                atACCContextEntities db = atContext.CreateContext();
                bool blnNewRec = false;
                entSalesHDR = db.SalesHDRs.Where(x => x.VANSalesVoucherNo == _billHdr.OrderID).SingleOrDefault();
                
                if (entSalesHDR == null) // NewOrder
                {
                    blnNewRec = true;
                    entSalesHDR = new SalesHDR();
                    entSalesHDR.LocationID = Properties.Settings.Default.LoginBranchID;
                    entSalesHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    if (_billHdr.SalesType != null && _billHdr.SalesType.Trim() != "")
                    {
                        entSalesHDR.FK_SalesType = getSalesTypeFromName(_billHdr.SalesType);
                    }
                    else
                    {
                        entSalesHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                    }
                    entSalesHDR.VoucherNo = GetSeqNoSales("", sVANNo, entSalesHDR.FK_SalesType.ToInt32());
                    entSalesHDR.VANSalesVoucherNo = _billHdr.OrderID;
                    entSalesHDR.FK_DepoBranchID = getDepoID(sVANNo);
                    entSalesHDR.Sanctioned = true;
                    entSalesHDR.ContextID = (int)EnContextID.ANI_Sales;
                  
                }
                else
                {
                    blnNewRec = false;
                    if (_billHdr.SalesType != null && _billHdr.SalesType.Trim() != "")
                    {
                        entSalesHDR.FK_SalesType = getSalesTypeFromName(_billHdr.SalesType);
                    }
                    else
                    {
                        entSalesHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                    }
                }
                if (entSalesHDR.FK_SalesType == (int)ENMVMTSalesType.NonTax)
                {
                    _billHdr.TotalVAT = "";
                    _billHdr.TotalCESS = "";
                    _billHdr.TotalGST = "";
                    
                }
                    Employee employee = db.Employees.Where(x => x.FK_DepotID == entSalesHDR.FK_DepoBranchID).SingleOrDefault();
                if (employee != null)
                {
                    entSalesHDR.FK_SalesmanID = employee.id;
                }
                SalesHDRDataAssigning(_billHdr, entSalesHDR, sVANNo);
                blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(_billHdr.CustomerID.ToInt32());
                entSalesPayments = new List<SalesPayment>();
                if (_billHdr.CashReceived.ToDecimal() > 0 && !blnPartyUnderCashInHand)
                {
                    SalesPayment _cashPay = new SalesPayment();
                    
                    _cashPay.FK_AccountID = (employee.FK_CashAccountID!= null? employee.FK_CashAccountID:(int)ENAccountLedgers.CashAccount_10);
                    _cashPay.FK_SalesHDRID = entSalesHDR.id;
                    _cashPay.LocationID = Properties.Settings.Default.LoginBranchID;
                    _cashPay.Payment = _billHdr.CashReceived.ToDecimal();
                    _cashPay.isCash = true;
                    entSalesPayments.Add(_cashPay);
                }
                if (_billHdr.CardReceived.ToDecimal() > 0)
                {
                    SalesPayment _cardPay = new SalesPayment();
                    _cardPay.FK_AccountID = employee.FK_BankAccountID;
                    _cardPay.FK_SalesHDRID = entSalesHDR.id;
                    _cardPay.LocationID = Properties.Settings.Default.LoginBranchID;
                    _cardPay.isCash = false;
                    _cardPay.InstrumentNo = "111";
                    _cardPay.InstrumentStatus = null;
                    _cardPay.Payment = _billHdr.CardReceived.ToDecimal();
                    _cardPay.FK_MVInstrumentTypeID = (int)ENMVInstrumentType.CreditCard;
                    _cardPay.FK_MVCardType = (int)ENMVCardTypes.MasterCard;
                    entSalesPayments.Add(_cardPay);
                }
                #region Voucher Posting
                if (!blnSanctioningRequiredSales)
                {
                    entSalesHDR.Sanctioned = true;
                    PostVoucher(blnNewRec, ref db, entSalesHDR, _billHdr);
                    entSalesHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    if (entSalesPayments.Count() > 0)
                    {
                        entSalesHDR.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
                    }
                }
                else
                {
                    entSalesHDR.Sanctioned = false;
                }
                #endregion
                if (blnNewRec)
                {
                    db.SalesHDRs.AddObject(entSalesHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesHDR, System.Data.EntityState.Modified);
                }
                // Delete all Payments
                #region Removing Deleted Items
                List<SalesPayment> entOldPayments = db.SalesPayments.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                foreach (var deletePay in entOldPayments)
                {
                    db.SalesPayments.DeleteObject(deletePay);
                }
                #endregion
                #region Adding or Updating Payments
                foreach (SalesPayment salesPayment in entSalesPayments)
                {
                    if (salesPayment.Payment != 0)
                    {
                        salesPayment.FK_SalesHDRID = entSalesHDR.id;
                        if (salesPayment.FK_MVInstrumentTypeID == 0)
                        {
                            salesPayment.FK_MVInstrumentTypeID = null;
                        }
                        if (db.SalesPayments.Where(x => x.id == salesPayment.id).ToList().Count == 0)
                        {
                            db.SalesPayments.AddObject(salesPayment);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(salesPayment, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                // Delete Old Bill Item
                #region Removing Deleted Items
                List<SalesDTL> entDeletedItems = new List<SalesDTL>();
                List<SalesDTL> entOldSalesDTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                foreach (var deletedItem in entOldSalesDTLs)
                {
                    if (!_billHdr.Items.Keys.Where(x => x == deletedItem.ItemNote).Any())
                    {
                        entDeletedItems.Add(deletedItem);
                        db.SalesDTLs.DeleteObject(deletedItem);
                    }
                }
                #endregion
                //---------
                List<SalesDTL> entSalesDTLS = new List<SalesDTL>();
                List<int> iProductIDs = new List<int>();
                foreach (var dtl in _billHdr.Items)
                {
                    bool blnNewItem = false;
                    SalesDTL entSalesDTL = db.SalesDTLs.Where(x => x.ItemNote == dtl.Key && x.FK_SalesHDRID== entSalesHDR.id).SingleOrDefault();
                    if (entSalesDTL == null)
                    {
                        blnNewItem = true;
                        entSalesDTL = new SalesDTL();
                        entSalesDTL.ItemNote = dtl.Key;
                    }
                    else
                    {
                        blnNewItem = false;
                    }
                    entSalesDTL.LocationID = Properties.Settings.Default.LoginBranchID;
                    entSalesDTL.FK_SalesHDRID = entSalesHDR.id;
                    entSalesDTL.FK_ProductID = dtl.Value.ItemID.ToInt32();
                    entSalesDTL.FK_UnitID = GetUnitIDFromName(dtl.Value.ItemID.ToInt32(), dtl.Value.Unit);
                    if (dtl.Value.Rate.ToDecimal() == 0)
                    {
                        ANIHelper _anihelper = new ANIHelper();
                        ProductRates _prate = _anihelper.GetDefaultRate(db, entSalesDTL.FK_ProductID.ToInt32(), null, entSalesDTL.FK_UnitID, null);
                        if (_prate != null)
                        {
                            entSalesDTL.Rate = _prate.SalesRate;
                        }
                        entSalesDTL.FreeQty = dtl.Value.Qty.ToDecimal();
                        entSalesDTL.Qty = 0;
                        entSalesDTL.Amount = 0;
                        entSalesDTL.NetAmount = 0;

                    }
                    else
                    {
                        entSalesDTL.Rate = dtl.Value.Rate.ToDecimal();
                        entSalesDTL.Qty = dtl.Value.Qty.ToDecimal();
                        entSalesDTL.FreeQty = 0;
                        entSalesDTL.Amount = entSalesDTL.Rate * entSalesDTL.Qty;
                        entSalesDTL.NetAmount = dtl.Value.Total.ToDecimal();
                    }
                    entSalesDTL.TaxableAmount = entSalesDTL.Amount;
                    entSalesDTL.SlabDiscountPerc = 0;
                    entSalesDTL.SlabDiscount = 0;
                    entSalesDTL.AddnlDiscount = 0;
                    entSalesDTL.SpcialDiscount = dtl.Value.DiscAmount.ToDecimal();
                    entSalesDTL.DiscountPerc = dtl.Value.DiscPercentage.ToDecimal();
                    if (dtl.Value.InclusiveRate.ToDecimal() != 0)
                    {
                        entSalesDTL.InclusiveRate = dtl.Value.InclusiveRate.ToDecimal();
                    }
                    else
                    {
                        entSalesDTL.InclusiveRate = dtl.Value.Rate.ToDecimal();
                    }

                    Slab _gstslab, _vatSlab, _cessSlab;
                    if (entSalesHDR.FK_SalesType == (int)ENMVMTSalesType.NonTax)
                    {
                        _gstslab = null;
                        _vatSlab = null;
                        _cessSlab = null;
                    }
                    else
                    {
                        _gstslab = GetGSTSlabFromProduct(entSalesDTL.FK_ProductID.Value);
                        _vatSlab = GetVATSlabFromProduct(entSalesDTL.FK_ProductID.Value);
                        _cessSlab = GetAdditionalTaxFromProduct(entSalesDTL.FK_ProductID.Value);
                    }
                    if ( _cessSlab !=null && dtl.Value.CESSAmount.ToDecimal()!=0)
                    {
                        entSalesDTL.AddnlTaxAmount = dtl.Value.CESSAmount.ToDecimal();
                        entSalesDTL.AddnlTaxPerc = _cessSlab.Value;
                        entSalesDTL.FK_AddnlTaxSlabID = _cessSlab.id;
                    }
                    else
                    {
                        entSalesDTL.AddnlTaxAmount = 0;
                        entSalesDTL.AddnlTaxPerc = 0;
                    }
                    if (_gstslab != null && dtl.Value.GSTAmount.ToDecimal()!=0)
                    {   
                        entSalesDTL.CGSTPerc = _gstslab.Value / 2;
                        entSalesDTL.CGSTAmount = (dtl.Value.GSTAmount.ToDecimal() / 2);
                        entSalesDTL.SGSTPerc = _gstslab.Value / 2;
                        entSalesDTL.SGSTAmount = entSalesDTL.CGSTAmount;
                        entSalesDTL.FK_GSTSlabID = _gstslab.id;
                    }
                    else
                    {
                        entSalesDTL.CGSTPerc = 0;
                        entSalesDTL.CGSTAmount = 0;
                        entSalesDTL.SGSTPerc = 0;
                        entSalesDTL.SGSTAmount = 0;
                        entSalesDTL.IGSTPerc = 0;
                        entSalesDTL.IGSTAmount = 0;
                    }
                    if (_vatSlab != null && dtl.Value.VATAmount.ToDecimal() != 0)
                    {
                        entSalesDTL.VATPerc = _vatSlab.Value;
                        entSalesDTL.VATAmount = dtl.Value.VATAmount.ToDecimal();
                        entSalesDTL.FK_VATSlabID = _vatSlab.id;
                    }
                    else
                    {
                        entSalesDTL.VATPerc = 0;
                        entSalesDTL.VATAmount = 0;
                    }
                    entSalesDTL.ExcisePerc = 0;
                    entSalesDTL.ExciseAmount = 0;
                    entSalesDTL.Tax1Perc = 0;
                    entSalesDTL.Tax1Amount = 0;
                    entSalesDTL.Tax2Perc = 0;
                    entSalesDTL.Tax2Amount = 0;
                    entSalesDTL.Tax3Perc = 0;
                    entSalesDTL.Tax3Amount = 0;
                    entSalesDTL.NetAmount = dtl.Value.Total.ToDecimal();
                    entSalesDTL.AddnlDiscPerc = 0;
                    if (blnNewItem)
                    {
                        db.SalesDTLs.AddObject(entSalesDTL);
                        aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Sales, entSalesHDR, entSalesDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entSalesDTL, System.Data.EntityState.Modified);
                        aniHelper.UpdateInventory(ref db, ENMVMTTransactionType.Sales, entSalesHDR, entSalesDTL);
                    }
                    entSalesDTLS.Add(entSalesDTL);
                    iProductIDs.Add(entSalesDTL.FK_ProductID.ToInt32());
                }
                db.SaveChanges();
                aniHelper.UpdatePartyBalanceInTransactionHDR(ENMVMTTransactionType.Sales, entSalesHDR.id);
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!blnNewRec)
                {
                    aniHelper.RevertPreviousQty(ref db, (int)EnContextID.ANI_Sales, entSalesHDR.id, ENMVMTTransactionType.Sales);
                    foreach (var deletedItem in entDeletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, (int)EnContextID.ANI_Sales, entSalesHDR.id, deletedItem.id, ENMVMTTransactionType.Sales);
                    }
                }
                int i = 1;
                foreach (SalesDTL SalesDTL in entSalesDTLS)
                {
                    if (SalesDTL.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)SalesDTL;
                        aniHelper.CreateNewBarcode(i, ref db, entSalesHDR, inventoryDtl, ENMVMTTransactionType.Sales);
                    }
                    i++;
                }
                db.SaveChanges();
                FireHelper.AddToFireBase("CUSTOMERS", entSalesHDR.FK_CashAccountID.ToString());
                AddItemsAfterSales(iProductIDs);
                UpdateAllReports();
                return true;
                #endregion

            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.StartupPath + "\\MobileLog.txt", ex.Message);
                if (ex.InnerException != null)
                {
                    File.WriteAllText(Application.StartupPath + "\\MobileLog.txt", ex.InnerException.Message);
                    MessageBox.Show(ex.InnerException.Message, "Mobile Sync");
                }
                else
                {
                    File.WriteAllText(Application.StartupPath + "\\MobileLog.txt", ex.Message);
                    MessageBox.Show(ex.Message, "Mobile Sync");
                }
                return false;
            }
        }
        private static void SalesHDRDataAssigning(BillHDR _billHdr,SalesHDR entSalesHDR,string sVANNo)
        {
            try
            {
                // entSalesHDR.VoucherNo = GetSeqNoSales("", sVANNo, entSalesHDR.FK_SalesType.ToInt32());
                if (_billHdr.VoucherDate == null || _billHdr.VoucherDate.Trim() == "")
                {
                    entSalesHDR.VoucherDate = DateTime.Now;
                }
                else
                {
                    entSalesHDR.VoucherDate = ConvertMilliSecondsToDateTime(_billHdr.VoucherDate);
                }
                entSalesHDR.DeliveryDate = ConvertMilliSecondsToDateTime(_billHdr.DeliveryDate);
                entSalesHDR.FK_DepoBranchID = getDepoID(sVANNo);
                entSalesHDR.GrandTotal = _billHdr.BillAmount.ToDecimal() + _billHdr.RoundOff.ToDecimal();
                entSalesHDR.AddnlRoundoff = _billHdr.RoundOff.ToDecimal();
                entSalesHDR.FK_CashAccountID = _billHdr.CustomerID.ToInt32();
               
                entSalesHDR.FK_SalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
                entSalesHDR.FK_CurrencyHdrID = iCurrencyID;
                entSalesHDR.ExRate = 1;
                entSalesHDR.DueDays = 0;
                entSalesHDR.PartysName = _billHdr.CustomerName;
                entSalesHDR.AddnlDiscount = 0;
                entSalesHDR.AddnlDiscountPerc = 0;
                entSalesHDR.MobileNumber = "";
                entSalesHDR.CardNumber = "";
                entSalesHDR.Remarks = _billHdr.RefNo == null ? "" : _billHdr.RefNo;
                
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private static void PostVoucher(bool NewRecord,ref atACCContextEntities db,SalesHDR entSalesHDR,BillHDR _billHdr)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                
                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                bool blnNewRecord;
                if (NewRecord)
                {
                    entVoucherHdr = new VoucherHDR();
                    entVoucherHdrPayment = new VoucherHDR();
                    blnNewRecord = true;
                }
                else
                {
                    if (entSalesHDR.FK_VoucherHdrID != null && entSalesHDR.FK_VoucherHdrID != 0)
                    {
                        entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalesHDR.FK_VoucherHdrID).SingleOrDefault();
                        blnNewRecord = false;
                    }
                    else
                    {
                        entVoucherHdr = new VoucherHDR();
                        blnNewRecord = true;
                    }

                }
                
                
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                int CashorPartyAccountID = _billHdr.CustomerID.ToInt32();
                int iSalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
                //int iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
                //int iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
                //int iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
                int iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
                 int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
                 int iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
                 int iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
                //int iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
                int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
                //int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
                int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
                AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
                decimal dcTotalRoundoff = _billHdr.RoundOff.ToDecimal() * -1;
                decimal dcmGrandTotal = _billHdr.BillAmount.ToDecimal() - dcTotalRoundoff;
                decimal dcExRate = 1;
                bool isOtherPaymentFound = entSalesPayments.Where(x => x.isCash == false).Any();
                decimal dcmPartyAmount, dcmOtherPaymentSum;
                if (blnPartyUnderCashInHand && isOtherPaymentFound)
                {
                    dcmOtherPaymentSum = entSalesPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                    dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
                }
                else
                {
                    dcmPartyAmount = dcmGrandTotal;
                }

                decimal dcmTotalDiscount = 0;
                if (Properties.Settings.Default.ItemWiseDiscount)
                {
                    dcmTotalDiscount= _billHdr.Items.Sum(x => x.Value.DiscAmount.ToDecimal());
                }
                decimal dcmTotalGST=0,dcmCGST=0,dcmSGST=0;
                decimal dcmVAT = 0,dcmAdditionalTax=0;
                dcmVAT = _billHdr.TotalVAT.ToDecimal();
                dcmTotalGST = _billHdr.TotalGST.ToDecimal();
                dcmAdditionalTax = _billHdr.TotalCESS.ToDecimal();
                dcmCGST = dcmTotalGST / 2;
                dcmSGST = dcmTotalGST / 2;
                
                
                int iContextID = (int)EnContextID.ANI_Sales;
                decimal dcmGrossAmount = dcmGrandTotal + dcTotalRoundoff -(dcmCGST+dcmSGST+dcmVAT);
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entSalesHDR.VoucherDate.ToDateTime()
                    , iCurrencyID, dcmGrandTotal, entSalesHDR.VoucherNo, "SI");
                // Debit Bill Amount to Party or Cash Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate), dcmPartyAmount,"","");
                //Debit Gross Amount to Sales Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, _billHdr.CustomerName, dcExRate, (dcmGrossAmount * dcExRate) * (-1), dcmGrossAmount * (-1),"","");
                //Debit CGST
                if (dcmCGST != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, _billHdr.CustomerName, dcExRate, (dcmCGST * dcExRate) * (-1), dcmCGST * (-1),"","");
                //Debit SGST
                if (dcmSGST != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, _billHdr.CustomerName, dcExRate, (dcmSGST * dcExRate) * (-1), dcmSGST * (-1),"","");
                if (dcmVAT != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, _billHdr.CustomerName, dcExRate, (dcmVAT * dcExRate) * (-1), dcmVAT * (-1),"","");
                if (dcmAdditionalTax != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, _billHdr.CustomerName, dcExRate, (dcmAdditionalTax * dcExRate) * (-1), dcmAdditionalTax * (-1), "", "");
                // Credit Total Discount 
                if (dcmTotalDiscount != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, _billHdr.CustomerName, dcExRate, (dcmTotalDiscount * dcExRate), dcmTotalDiscount, "", "");
                // Round off Posting
                if (dcTotalRoundoff != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, _billHdr.CustomerName, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff,"","");

                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false,null);

                #region Payment Posting
                if (entSalesHDR.FK_PaymentVoucherHDRID != null && entSalesHDR.FK_PaymentVoucherHDRID != 0)
                {
                    aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
                }
                entVoucherHdrPayment = new VoucherHDR();
                List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
                if (entSalesPayments.Count() > 0) // Payment Found
                {
                    if (entVoucherHdrPayment.id == 0)
                    {
                        entVoucherHdrPayment.id = -1;
                    }
                    //Voucher Hdr Entry
                    aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", entSalesHDR.VoucherDate.ToDateTime()
                        , iCurrencyID, dcmGrandTotal, entSalesHDR.VoucherNo, "SI-PAY");

                }

                foreach (SalesPayment payment in entSalesPayments)
                {
                    #region isCash
                    if (payment.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Debit to Cash Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, _billHdr.CustomerName, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(),"","");
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1),"","");
                        }
                    }
                    #endregion
                    #region Non Cash
                    else if (currentEmployee.FK_BankAccountID != 0)
                    {
                        int iSelectedBankAccount = payment.FK_AccountID == null ? currentEmployee.FK_BankAccountID.ToInt32() : (int)payment.FK_AccountID;
                        string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                        if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            // Debit to Credit Card Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(),"","");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1),"","");
                            }

                            //Debit to Bank Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(),"","");
                            //Credit From Credit Card Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1),"","");
                        }

                    }
                    #endregion
                }
                if (entVoucherDtlsPayment.Count > 0)
                {
                    aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false,null);
                }
                #endregion
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private static string GetSeqNoSales(string svno, string sVanNo,int iSalesType)
        {
            try
            {
                int iDepoID = entUsers.Where(x => x.VanNO == sVanNo).SingleOrDefault().RefID;
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Sales, iSalesType, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static bool IsSalesHashChanged(KeyValuePair<string, BillHDR> _sales)
        {
            try
            {
                string sQty = _sales.Value.Qty == null ? "" : _sales.Value.Qty.ToString();
                string sSalesHdrFields = sQty + _sales.Value.DeliveryDate +  _sales.Key + _sales.Value.CashReceived + _sales.Value.CardReceived + _sales.Value.BillAmount + _sales.Value.UpdatedBy + _sales.Value.UpdatedTime;
                if (entSalesHashes.Where(x => x == sSalesHdrFields).Any())
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static void UpdateSalesHash(KeyValuePair<string, BillHDR> _sales)
        {
            string sQty = _sales.Value.Qty == null ? "" : _sales.Value.Qty.ToString();
            string sSalesHdrFields = sQty + _sales.Value.DeliveryDate + _sales.Key + _sales.Value.CashReceived + _sales.Value.CardReceived + _sales.Value.BillAmount + _sales.Value.UpdatedBy + _sales.Value.UpdatedTime;
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "insert into tblSalesHash(SalesHashCodes,CreateDate) values('" + sSalesHdrFields + "',getdate())";
                    DataTable dt = new DataTable();
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    command.ExecuteNonQuery();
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
            entSalesHashes.Add(sSalesHdrFields);
        }
        #endregion
        #region Cash Receipt
        public static void AddorUpdateCashReceipt(BillHDR _billHdr, string sVANNo)
        {
            try
            {
                CashHDR entcashHDR;
                ANIHelper aniHelper = new ANIHelper();
                atACCContextEntities db = atContext.CreateContext();
                bool blnNewRec = false;
                entcashHDR = db.CashHDRs.Where(x => x.MobileVNo == _billHdr.OrderID).SingleOrDefault();
                if (entcashHDR == null) // NewOrder
                {
                    blnNewRec = true;
                    entcashHDR = new CashHDR();
                    entcashHDR.LocationID = Properties.Settings.Default.LoginBranchID;
                    entcashHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    entcashHDR.VoucherNo = GetSeqNoCashReceipt("", sVANNo);
                    entcashHDR.MobileVNo = _billHdr.OrderID;
                    entcashHDR.Comments = "";
                    entcashHDR.Sanctioned = true;
                    entcashHDR.ContextID = (int)EnContextID.ANI_CashReceiptView;
                    
                }
                else
                {
                    blnNewRec = false;
                }
                entcashHDR.Comments = _billHdr.RefNo==null?"":_billHdr.RefNo;
                entcashHDR.FK_CashierID = currentEmployee.id;
                entcashHDR.FK_CashAccountID = currentEmployee.FK_CashAccountID;
                entcashHDR.FK_CurrencyHDRID = iCurrencyID;
                entcashHDR.ExRate = 1;
                entcashHDR.FK_MVMode = (int)ENMVMTVoucherMode.Receipt;
                entcashHDR.FK_MVReceiptType = (int)ENMVMTReceiptType.None;
                entcashHDR.VoucherDate = ConvertMilliSecondsToDateTime(_billHdr.VoucherDate);
                entcashHDR.GrandTotal = _billHdr.CashReceived.ToDecimal();
                #region Voucher Posting
                if (!blnSanctioningRequiredCashReceipt)
                {
                    entcashHDR.Sanctioned = true;
                    PostVoucherReceipt(blnNewRec, _billHdr, entcashHDR, ref db);
                    entcashHDR.FK_VoucherHdrID = entVoucherHdr.id;
                }
                else
                {
                    entcashHDR.Sanctioned = false;
                }
                #endregion
                if (blnNewRec)
                {
                    db.CashHDRs.AddObject(entcashHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entcashHDR, System.Data.EntityState.Modified);
                }
                CashDTL entCashDTL;
                if (blnNewRec)
                {
                    entCashDTL = new CashDTL();
                }
                else
                {
                    entCashDTL = db.CashDTLs.Where(x => x.FK_CashHDRID == entcashHDR.id).FirstOrDefault();
                }
                if (entCashDTL != null)
                {
                    entCashDTL.LocationID = Properties.Settings.Default.LoginBranchID;
                    entCashDTL.FK_CashHDRID = entcashHDR.id;
                    entCashDTL.Amount = _billHdr.CashReceived.ToDecimal();
                    entCashDTL.CGSTAmount = 0;
                    entCashDTL.CGSTPercentage = 0;
                    entCashDTL.Discount = 0;
                    entCashDTL.FK_AccountID = _billHdr.CustomerID.ToString().ToInt32();
                    entCashDTL.InclusiveAmount = entCashDTL.Amount;
                    entCashDTL.FK_CashHDRID = entcashHDR.id;
                    entCashDTL.IGSTAmount = 0;
                    entCashDTL.IGSTPercentage = 0;
                    entCashDTL.NetAmount = entCashDTL.Amount;
                    entCashDTL.SGSTAmount = 0;
                    entCashDTL.SGSTPercentage = 0;
                    entCashDTL.ContextID = (int)EnContextID.ANI_CashReceiptView;
                    entCashDTL.TAX1Amount = 0;
                    entCashDTL.TAX1Percentage = 0;
                    entCashDTL.TAX2Amount = 0;
                    entCashDTL.TAX2Percentage = 0;
                    entCashDTL.TAX3Amount = 0;
                    entCashDTL.TAX3Percentage = 0;
                    entCashDTL.VATAmount = 0;
                    entCashDTL.VATPercentage = 0;
                    
                    if (blnNewRec)
                    {
                        db.CashDTLs.AddObject(entCashDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entCashDTL, System.Data.EntityState.Modified);
                    }
                }
                db.SaveChanges();
                
                FireHelper.AddToFireBase("CUSTOMERS", _billHdr.CustomerID.ToString());
                UpdateAllReports();
            }
            catch(Exception ex)
            {
                File.WriteAllText(Application.StartupPath + "\\MobileLog.txt", ex.Message);
            }
        }
        public static void AddorUpdateBankReceipt(BillHDR _billHdr, string sVANNo)
        {
            try
            {
                BankVoucherHDR entbankHDR;
                ANIHelper aniHelper = new ANIHelper();
                atACCContextEntities db = atContext.CreateContext();
                bool blnNewRec = false;
                entbankHDR = db.BankVoucherHDRs.Where(x => x.MobileVNo == _billHdr.OrderID).SingleOrDefault();
                if (entbankHDR == null) // NewOrder
                {
                    blnNewRec = true;
                    entbankHDR = new BankVoucherHDR();
                    entbankHDR.LocationID = Properties.Settings.Default.LoginBranchID;
                    entbankHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    entbankHDR.VoucherNo = GetSeqNoBankReceipt("", sVANNo);
                    entbankHDR.MobileVNo = _billHdr.OrderID;
                    entbankHDR.Comments = "";
                    entbankHDR.Sanctioned = true;
                    entbankHDR.ContextID = (int)EnContextID.ANI_BankReceiptView;
                }
                else
                {
                    blnNewRec = false;
                }
                entbankHDR.Comments = _billHdr.RefNo == null ? "" : _billHdr.RefNo;
                entbankHDR.FK_CashierID = currentEmployee.id;
                entbankHDR.FK_BankAccountID = currentEmployee.FK_BankAccountID;
                entbankHDR.FK_CurrencyHDRID = iCurrencyID;
                entbankHDR.ExRate = 1;
                entbankHDR.FK_MVMode = (int)ENMVMTVoucherMode.Receipt;
                entbankHDR.FK_MVReceiptType = (int)ENMVMTReceiptType.None;
                entbankHDR.VoucherDate =ConvertMilliSecondsToDateTime(_billHdr.VoucherDate);
                entbankHDR.GrandTotal = _billHdr.CardReceived.ToDecimal();
                #region Voucher Posting
                if (!blnSanctioningRequiredBankReceipt)
                {
                    entbankHDR.Sanctioned = true;
                    PostVoucherBankReceipt(blnNewRec, _billHdr, entbankHDR, ref db);
                    entbankHDR.FK_VoucherHdrID = entVoucherHdr.id;
                }
                else
                {
                    entbankHDR.Sanctioned = false;
                }
                #endregion
                if (blnNewRec)
                {
                    db.BankVoucherHDRs.AddObject(entbankHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entbankHDR, System.Data.EntityState.Modified);
                }
                BankVoucherDTL entBankDTL;
                if (blnNewRec)
                {
                    entBankDTL = new BankVoucherDTL();
                }
                else
                {
                    entBankDTL = db.BankVoucherDTLs.Where(x => x.FK_BankVoucherHDRID == entbankHDR.id).FirstOrDefault();
                }
                if (entBankDTL != null)
                {
                    entBankDTL.LocationID = Properties.Settings.Default.LoginBranchID;
                    entBankDTL.FK_BankVoucherHDRID = entbankHDR.id;
                    entBankDTL.Amount = _billHdr.CardReceived.ToDecimal();
                    entBankDTL.FK_MVInstrumentType =(int)ENMVInstrumentType.CreditCard;
                    entBankDTL.FK_MVCardType = (int)ENMVCardTypes.MasterCard;
                    entBankDTL.InstrumentNo = "111";
                    entBankDTL.InstrumentStatus =(int)ENMVInstrumentStatus.Submitted;
                    entBankDTL.CGSTAmount = 0;
                    entBankDTL.CGSTPercentage = 0;
                    entBankDTL.Discount = 0;
                    entBankDTL.FK_AccountID = _billHdr.CustomerID.ToString().ToInt32();
                    entBankDTL.InclusiveAmount = entBankDTL.Amount;
                    entBankDTL.IGSTAmount = 0;
                    entBankDTL.IGSTPercentage = 0;
                    entBankDTL.NetAmount = entBankDTL.Amount;
                    entBankDTL.SGSTAmount = 0;
                    entBankDTL.SGSTPercentage = 0;
                    entBankDTL.ContextID = (int)EnContextID.ANI_BankReceiptView;
                    entBankDTL.TAX1Amount = 0;
                    entBankDTL.TAX1Percentage = 0;
                    entBankDTL.TAX2Amount = 0;
                    entBankDTL.TAX2Percentage = 0;
                    entBankDTL.TAX3Amount = 0;
                    entBankDTL.TAX3Percentage = 0;
                    entBankDTL.VATAmount = 0;
                    entBankDTL.VATPercentage = 0;
                    if (blnNewRec)
                    {
                        db.BankVoucherDTLs.AddObject(entBankDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entBankDTL, System.Data.EntityState.Modified);
                    }
                }
                db.SaveChanges();
                FireHelper.AddToFireBase("CUSTOMERS", _billHdr.CustomerID.ToString());
                UpdateAllReports();
            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.StartupPath + "\\MobileLog.txt", ex.Message);
            }
        }
        private static string GetSeqNoCashReceipt(string svno, string sVanNo)
        {
            try
            {
                int iDepoID = entUsers.Where(x => x.VanNO == sVanNo).SingleOrDefault().RefID;
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CashReceipt, (int)ENMVMTReceiptType.None, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private static string GetSeqNoBankReceipt(string svno, string sVanNo)
        {
            try
            {
                int iDepoID = entUsers.Where(x => x.VanNO == sVanNo).SingleOrDefault().RefID;
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.BankReceipt, (int)ENMVMTReceiptType.None, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static void PostVoucherReceipt(bool NewRecord,BillHDR _billHdr,CashHDR entCashHdr,ref atACCContextEntities db)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                bool blnNewRecord;
                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                if (NewRecord)
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
                else
                {
                    if (entCashHdr.FK_VoucherHdrID != null && entCashHdr.FK_VoucherHdrID != 0)
                    {
                        entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entCashHdr.FK_VoucherHdrID).SingleOrDefault();
                        blnNewRecord = false;
                    }
                    else
                    {
                        entVoucherHdr = new VoucherHDR();
                        blnNewRecord = true;
                    }
                }
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                int iCashAccountID = entCashHdr.FK_CashAccountID.ToInt32();
                decimal dcmGrandTotal = entCashHdr.GrandTotal.ToDecimal();
                decimal dcExRate = 1;
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ANI_CashReceiptView, "", entCashHdr.VoucherDate.ToDateTime()
                    , iCurrencyID, entCashHdr.GrandTotal.ToDecimal(), entCashHdr.VoucherNo, "CR");
                if (_billHdr.CustomerID != null)
                {
                    string sNarration = _billHdr.CustomerName;
                    // Debit Amount to Cash Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCashAccountID, sNarration, dcExRate, (_billHdr.CashReceived.ToDecimal() * dcExRate), _billHdr.CashReceived.ToDecimal(),"","");
                    //Credit Gross Amount to Grid Account (Party Account)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, _billHdr.CustomerID.ToInt32(), "Cash Account", dcExRate, (_billHdr.CashReceived.ToDecimal() * dcExRate) * (-1), _billHdr.CashReceived.ToDecimal() * (-1),"","");
                }
                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db,null);
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        private static void PostVoucherBankReceipt(bool NewRecord, BillHDR _billHdr, BankVoucherHDR entBankVoucherHdr, ref atACCContextEntities db)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                bool blnNewRecord;
                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                if (NewRecord)
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
                else
                {
                    if (entBankVoucherHdr.FK_VoucherHdrID != null && entBankVoucherHdr.FK_VoucherHdrID != 0)
                    {
                        entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entBankVoucherHdr.FK_VoucherHdrID).SingleOrDefault();
                        blnNewRecord = false;
                    }
                    else
                    {
                        entVoucherHdr = new VoucherHDR();
                        blnNewRecord = true;
                    }
                }
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                int iBankAccountID = entBankVoucherHdr.FK_BankAccountID.ToInt32();
                decimal dcmGrandTotal = entBankVoucherHdr.GrandTotal.ToDecimal();
                decimal dcExRate = 1;
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ANI_BankReceiptView, "", entBankVoucherHdr.VoucherDate.ToDateTime()
                    , iCurrencyID, entBankVoucherHdr.GrandTotal.ToDecimal(), entBankVoucherHdr.VoucherNo, "BR");
                if (_billHdr.CustomerID != null)
                {
                    string sNarration = _billHdr.CustomerName;
                    // Debit Amount to Bank Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iBankAccountID, sNarration, dcExRate, (_billHdr.CardReceived.ToDecimal() * dcExRate), _billHdr.CardReceived.ToDecimal(),"","");
                    //Credit Gross Amount to Grid Account (Party Account)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, _billHdr.CustomerID.ToInt32(), "Bank Account", dcExRate, (_billHdr.CardReceived.ToDecimal() * dcExRate) * (-1), _billHdr.CardReceived.ToDecimal() * (-1),"","");
                }
                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db,null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

    }
}
