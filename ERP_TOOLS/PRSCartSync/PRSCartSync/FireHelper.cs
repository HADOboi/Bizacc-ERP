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
using Firebase.Storage;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using System.Data;
using System.IO;
using System.Data.Entity.SqlServer;
using System.Data.SqlClient;
using System.Data.Objects;
using System.Drawing;

namespace PRSCartSync
{
    public class FireHelper
    {
        #region Private Variables
        public static FirebaseClient _firebaseClient;
        public static DataSet dsItems;
        public static CompanyClass _company;
        public static string sConnectionString;
        public static HashSet<string> entOrderHashes;
        public static int iCurrencyID;
        public static string[] sArgs;
        public static int iDefaultDepo;
        #endregion
        #region public methods
        public static bool OpenDatabaseConnection()
        {
            if (Properties.Settings.Default.ServerName.Trim() == "") { return false; }
            if (Properties.Settings.Default.DataBaseName.Trim() == "") { return false; }
            try
            {
                GlobalFunctions.DbUserName = "atuser";
                GlobalFunctions.DbPassword = "at123";
                GlobalFunctions.ServerName = Properties.Settings.Default.ServerName;
                GlobalFunctions.DatabaseName = Properties.Settings.Default.DataBaseName;
                GlobalFunctions.GenerateEntityConnection();
                FireHelper.sConnectionString = @"Data Source=" + Properties.Settings.Default.ServerName + ";Initial Catalog=" + Properties.Settings.Default.DataBaseName + ";Persist Security Info=True;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword;
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        public static bool ValidateUI()
        {
            if (Properties.Settings.Default.CompanyID.Trim() == "")
            {
                return false;
            }

            if (Properties.Settings.Default.ServerName.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.DataBaseName.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.FirebasePath.Trim() == "")
            {
                return false;
            }
            if (Properties.Settings.Default.LoginBranchID == 0)
            {
                return false;
            }
            if (Properties.Settings.Default.FinancialPeriodID == 0)
            {
                return false;
            }
            return true;
        }
        public static void initCompanyDetails()
        {
            if (!ValidateUI()) { return; }
            _company = new CompanyClass();
            using (atACCContextEntities db = atContext.CreateContext())
            {
                Company entCompany = db.Companies.SingleOrDefault();
                if (entCompany != null)
                {
                    _company.CompanyName = entCompany.CompanyName;
                    _company.CompanyAddress = entCompany.Address1;
                    _company.CompanyID = Properties.Settings.Default.CompanyID;
                    iCurrencyID = entCompany.FK_Currency.ToInt32();
                }
                
            }
            using(SettingsDbEntities sdb=new SettingsDbEntities())
            {
                ANIDefaultSetting _entanidefaultsettings= sdb.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).SingleOrDefault();
                if(_entanidefaultsettings!=null)
                {
                    iDefaultDepo = _entanidefaultsettings.Value.ToInt32();
                }
            }
            
        }
        public static void initFirebase()
        {
            _firebaseClient = new FirebaseClient(Properties.Settings.Default.FirebasePath);
        }
        public static DateTime ConvertMilliSecondsToDateTime(string sMilliSeconds)
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(Convert.ToInt64(sMilliSeconds)).DateTime.ToLocalTime();
        }
        public static string ConvertDateTimeToMilliSeconds(DateTime dt)
        {
            var dateTimeOffset = new DateTimeOffset(dt.ToLocalTime());
            var unixDateTime = dateTimeOffset.ToUnixTimeSeconds();
            return unixDateTime.ToString();
        }
        public static void LoadHashes()
        {
            if (!ValidateUI()) { return; }
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "select PRSHashCodes from prsCartHashes order by PRSHashCodes asc ";
                    DataTable dt = new DataTable();
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.CommandTimeout = 0;
                    dt.Load(command.ExecuteReader());
                    entOrderHashes = new HashSet<string>();
                    entOrderHashes = dt.AsEnumerable().Select(x =>
                       x["PRSHashCodes"].ToString()
                    ).ToHashSet<string>();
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
        
        public static bool IsOrderHashChanged(OrderHDR  _order)
        {
            try
            {
                string sOrderHdrFields = _order.OrderID  +  _order.DeliveryDate + _order.CreatedTime + _order.OutletID + _order.UpdatedTime ;
                int iCurrentHash = sOrderHdrFields.GetHashCode();
                if (entOrderHashes.Where(x => x == sOrderHdrFields).Any())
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
        public static void UpdateOrderHash(OrderHDR _order)
        {
            string sOrderHdrFields = _order.OrderID + _order.DeliveryDate + _order.CreatedTime + _order.OutletID + _order.UpdatedTime;
            using (SqlConnection conn = new SqlConnection(sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "insert into prsCartHashes(PRSHashCodes,CreatedDate) values('" + sOrderHdrFields + "',getdate())";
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
        #endregion
        #region SyncOrder
        public static void StartSync()
        {
            if (Properties.Settings.Default.SyncOrders)
            {
                try
                {
                    SubscribeAddUpdateOrder();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public static void SubscribeAddUpdateOrder()
        {
            FirebaseClient _firebaseClient1 = new FirebaseClient(Properties.Settings.Default.FirebasePath);
            string sPath = "Companies/" + Properties.Settings.Default.CompanyID + "/PurchaseOrders/";
            var loc = _firebaseClient1
           .Child(sPath)
           .AsObservable<Object>()
           .Subscribe(eventReceived =>
           {
               // record was added or updated
               if (eventReceived.EventType == Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate)
               {
                   if (eventReceived.Object == null) { return; }
                   JObject jObject;
                       if (eventReceived.Object is Newtonsoft.Json.Linq.JObject)
                       {
                            jObject = (JObject)eventReceived.Object;
                            OrderHDR _orderHDR = jObject.ToObject<OrderHDR>();
                           if (_orderHDR != null)
                           {
                               if (IsOrderHashChanged(_orderHDR))
                               {
                                   string sKey = eventReceived.Key;
                                   try
                                   {
                                       AddorUpdateSalesOrder(_orderHDR);
                                       UpdateOrderHash(_orderHDR);
                                   }
                                   catch(Exception ex)
                                   {

                                   }
                               }
                           }
                       }
               }

           });
        }
        //public async static Task<string> GetOutLetNameByID(string sOutLetID)
        //{
        //    FirebaseClient _firebaseClient1 = new FirebaseClient(Properties.Settings.Default.FirebasePath);
        //    string sPath = "OUTLETS/" + sOutLetID + "/OutletName";
        //    string soutletname =await _firebaseClient1
        //   .Child(sPath)
        //   .OnceSingleAsync<string>();
        //    return soutletname;
        //}
        private static string CreateNewCustomer(string sOutletName,string sOutletID)
        {
            try
            {
                atACCContextEntities db2 = atContext.CreateContext();
                ANIHelper objHelper = new ANIHelper();
                Party _party = db2.Parties.Where(x => x.Name == sOutletName && x.PartyName2== sOutletID).FirstOrDefault();
                if (_party != null)
                {
                    return _party.FK_Account.ToString();
                }

                string spartyCode = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0, "");
                AccountLedger Ledger = objHelper.CreateAccount(ref db2, (int)EnContextID.ANI_Party, spartyCode, sOutletName, 25, iCurrencyID, 1); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                Party m_Party = new Party();
                PartyDTL m_PartyDTL = new PartyDTL();
                //** Main Details ** Table = TB_ADM_Party//
                m_Party.ContextID = (int)EnContextID.ANI_Party;
                m_Party.LocationID = GlobalFunctions.LoginLocationID;
                m_Party.LoginUserID = GlobalFunctions.LoginUserID;
                m_Party.Code = spartyCode;
                m_Party.Name = sOutletName;
                m_Party.PartyName2 = sOutletID;
                m_Party.FK_Account = Ledger.id;
                m_Party.Status = 1;
                m_Party.FK_CurrencyHDRID = iCurrencyID;
                m_Party.ExRate = 1;
                //** Contact Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ContextID = m_Party.ContextID;
                m_PartyDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_PartyDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_PartyDTL.ContactPerson = "";
                m_PartyDTL.Address1 = "";
                m_PartyDTL.Address2 = "";
                m_PartyDTL.Address3 = "";
                m_PartyDTL.City = "";
                m_PartyDTL.State = "";
                m_PartyDTL.Country = "";
                m_PartyDTL.PostalCode = "";
                m_PartyDTL.TelephoneNumber = sOutletID;
                m_PartyDTL.MobileNumber = "";
                m_PartyDTL.OBDate = DateTime.Now;
                m_PartyDTL.Email = "";
                int iDepoID = iDefaultDepo;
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
                m_PartyDTL.Tax2No = "";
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
                
                return Ledger.id.ToString();

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public static void AddorUpdateSalesOrder(OrderHDR _OrderHDR)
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
                        entSalesOrderHDR.FinancialPeriodID = Properties.Settings.Default.FinancialPeriodID;
                        entSalesOrderHDR.VoucherNo = GetSeqNo("", _OrderHDR.OutletID);
                        entSalesOrderHDR.VANSalesVoucherNo = _OrderHDR.OrderID;
                    }
                    else
                    {
                        blnNewRec = false;
                    }
                    entSalesOrderHDR.FK_DepoBranchID = iDefaultDepo;
                    entSalesOrderHDR.CardNumber =_OrderHDR.OutletName==null?"":_OrderHDR.OutletName;
                    entSalesOrderHDR.Remarks = entSalesOrderHDR.CardNumber;
                    entSalesOrderHDR.Note1 = _OrderHDR.OutletID;
                    entSalesOrderHDR.FinancialPeriodID = Properties.Settings.Default.FinancialPeriodID;
                    entSalesOrderHDR.FK_SalesmanID = null;
                    entSalesOrderHDR.Sanctioned = true;
                    entSalesOrderHDR.VoucherDate = ConvertMilliSecondsToDateTime(_OrderHDR.CreatedTime.ToString());
                    entSalesOrderHDR.DeliveryDate = ConvertMilliSecondsToDateTime(_OrderHDR.DeliveryDate.ToString());
                    string sPartyID = CreateNewCustomer(entSalesOrderHDR.CardNumber, _OrderHDR.OutletID);
                    if (sPartyID.Trim() != "")
                    {
                        entSalesOrderHDR.FK_CashAccountID = sPartyID.ToInt32();
                    }
                    else
                    {
                        entSalesOrderHDR.FK_CashAccountID=(int)ENAccountLedgers.CashAccount_10;
                    }
                    
                    entSalesOrderHDR.FK_SalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
                    entSalesOrderHDR.FK_CurrencyHdrID = iCurrencyID;
                    entSalesOrderHDR.ExRate = 1;
                    entSalesOrderHDR.DueDays = 0;
                    entSalesOrderHDR.PartysName = "";
                    entSalesOrderHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                    entSalesOrderHDR.Sanctioned = true;
                    entSalesOrderHDR.AddnlDiscountPerc = 0;
                    entSalesOrderHDR.AddnlDiscount = 0;
                    entSalesOrderHDR.AddnlRoundoff = 0;
                    entSalesOrderHDR.MobileNumber = "";
                    entSalesOrderHDR.CashReceivedAmount = 0;
                    ANIHelper _anihelper = new ANIHelper();
                    decimal dcmGrandTotal = 0;
                    //---------
                    foreach (var dtl in _OrderHDR.Items)
                    {
                        int _productID = db.Products.Where(x => x.Code == dtl.Value.ItemID).Select(X => X.id).SingleOrDefault();
                        dtl.Value.UnitID = GetUnitIDFromName(_productID, dtl.Value.Unit);
                        dsItems = new DataSet();
                        SqlHelper sqlHelper = new SqlHelper();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>();
                        SqlParameter _paramProductID = new SqlParameter("productid", SqlDbType.Int);
                        _paramProductID.Value = _productID; sqlParameters.Add(_paramProductID);
                        SqlParameter _paramUnitID = new SqlParameter("unitid", SqlDbType.Int);
                        _paramUnitID.Value = dtl.Value.UnitID.ToInt32(); sqlParameters.Add(_paramUnitID);
                        dsItems = sqlHelper.ExecuteProcedure("spGetDefaultRate", sqlParameters);
                        if (dsItems != null && dsItems.Tables[0].Rows.Count>0)
                        {
                            dtl.Value.dcmRate = dsItems.Tables[0].Rows[0]["SalesRate"].ToString().ToDecimal();
                            dtl.Value.dcmTotal = dtl.Value.dcmRate * dtl.Value.Quantity.ToDecimal();
                            dcmGrandTotal += dtl.Value.dcmTotal;
                        }
                    }
                    entSalesOrderHDR.GrandTotal = dcmGrandTotal;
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
                    foreach (var dtl in _OrderHDR.Items)
                    {
                        int _productID = db.Products.Where(x => x.Code == dtl.Value.ItemID).Select(X => X.id).SingleOrDefault();
                        bool blnNewItem = false;
                        SalesOrderDTL entSalesOrderDTL = db.SalesOrderDTLs.Where(x => x.ItemNote == dtl.Key && x.FK_SalesOrderHDRID==entSalesOrderHDR.id).SingleOrDefault();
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
                        entSalesOrderDTL.FK_ProductID = _productID;
                        entSalesOrderDTL.FK_UnitID = dtl.Value.UnitID;
                        entSalesOrderDTL.Rate = dtl.Value.dcmRate;
                        entSalesOrderDTL.Qty = dtl.Value.Quantity.ToDecimal();
                        entSalesOrderDTL.Amount = dtl.Value.dcmTotal;
                        entSalesOrderDTL.SlabDiscountPerc = 0;
                        entSalesOrderDTL.SlabDiscount = 0;
                        entSalesOrderDTL.AddnlDiscount = 0;
                        entSalesOrderDTL.VATPerc = 0;
                        entSalesOrderDTL.VATAmount = 0;
                        entSalesOrderDTL.CGSTPerc = 0;
                        entSalesOrderDTL.CGSTAmount = 0;
                        entSalesOrderDTL.SGSTPerc = 0;
                        entSalesOrderDTL.SGSTAmount = 0;
                        entSalesOrderDTL.IGSTPerc = 0;
                        entSalesOrderDTL.IGSTAmount = 0;
                        entSalesOrderDTL.InclusiveRate = dtl.Value.dcmRate;
                        entSalesOrderDTL.ExcisePerc = 0;
                        entSalesOrderDTL.ExciseAmount = 0;
                        entSalesOrderDTL.Tax1Perc = 0;
                        entSalesOrderDTL.Tax1Amount = 0;
                        entSalesOrderDTL.Tax2Perc = 0;
                        entSalesOrderDTL.Tax2Amount = 0;
                        entSalesOrderDTL.Tax3Perc = 0;
                        entSalesOrderDTL.Tax3Amount = 0;
                        entSalesOrderDTL.AddnlTaxPerc = 0;
                        entSalesOrderDTL.AddnlTaxAmount = 0;
                        entSalesOrderDTL.NetAmount = dtl.Value.dcmTotal;
                        entSalesOrderDTL.AddnlDiscPerc = 0;
                        Slab _gstslab = GetGSTSlabFromProduct(entSalesOrderDTL.FK_ProductID.Value);
                        Slab _vatSlab = GetVATSlabFromProduct(entSalesOrderDTL.FK_ProductID.Value);
                        Slab _cessSlab = GetAdditionalTaxFromProduct(entSalesOrderDTL.FK_ProductID.Value);
                        if (_cessSlab != null )
                        {
                            entSalesOrderDTL.AddnlTaxAmount = 0;
                            entSalesOrderDTL.AddnlTaxPerc = _cessSlab.Value;
                            entSalesOrderDTL.FK_AddnlTaxSlabID = _cessSlab.id;
                        }
                        else
                        {
                            entSalesOrderDTL.AddnlTaxAmount = 0;
                            entSalesOrderDTL.AddnlTaxPerc = 0;
                        }
                        if (_gstslab != null )
                        {
                            entSalesOrderDTL.CGSTPerc = _gstslab.Value / 2;
                            entSalesOrderDTL.CGSTAmount = 0;
                            entSalesOrderDTL.SGSTPerc = _gstslab.Value / 2;
                            entSalesOrderDTL.SGSTAmount = 0;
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
                        if (_vatSlab != null )
                        {
                            entSalesOrderDTL.VATPerc = _vatSlab.Value;
                            entSalesOrderDTL.VATAmount = 0;
                            entSalesOrderDTL.FK_VATSlabID = _vatSlab.id;
                        }
                        else
                        {
                            entSalesOrderDTL.VATPerc = 0;
                            entSalesOrderDTL.VATAmount = 0;
                        }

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
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int? GetUnitIDFromName(int iProductID, string sUnitName)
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static string GetSeqNo(string svno, string iDepoID)
        {
            try
            {
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalesOrder, (int)ENMVMTSalesType.None, iDepoID.ToInt32(), svno,Properties.Settings.Default.FinancialPeriodID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region Add Masters
        public async static Task StartSingleUpdate()
        {
            FireHelper.initFirebase();
            switch (sArgs[0].ToUpper())
            {
                case "ITEMS":
                    if (sArgs.Length == 3)
                    {
                        await FireHelper.AddItems(sArgs[1].ToInt32(), Properties.Settings.Default.UpdateImages);
                    }
                    await FireHelper.AddGroups();
                    break;
                case "CATEGORIES":
                    await FireHelper.AddCategories();
                    break;
                case "BILL":
                    await FireHelper.AddBill(sArgs[1].ToInt32());
                    break;
                
            }
        }
        private async static Task<string> DeleteOrder(string OrderID)
        {
            string sPath = "Companies/" + Properties.Settings.Default.CompanyID + "/PurchaseOrders/";
            await _firebaseClient
                .Child(sPath)
                .Child(OrderID)
                .DeleteAsync();
            return "";

        }
        public async static Task<string> AddBill(int iSalesHDRID)
        {
            SqlHelper sqlHelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            SqlParameter _paramProductID = new SqlParameter("salesid", SqlDbType.Int);
            _paramProductID.Value = iSalesHDRID;
            sqlParameters.Add(_paramProductID);
            DataSet dsSales = new DataSet();
            dsSales = sqlHelper.ExecuteProcedure("spPRSCartBillDetails", sqlParameters);
            string sOutletID = "",sBillID="";
            if(dsSales.Tables[0].Rows.Count>0)
            {
                DataRow drow = dsSales.Tables[0].Rows[0];
                sOutletID = drow["Note1"].ToString(); 
                sBillID = drow["SalesID"].ToString();
                BILLHDR _billHDR = new BILLHDR();
                _billHDR.CompanyID = Properties.Settings.Default.CompanyID;
                _billHDR.VoucherID = sBillID;
                _billHDR.VoucherNo = drow["VoucherNo"].ToString();
                _billHDR.VoucherDate = ConvertDateTimeToMilliSeconds((DateTime)drow["VoucherDate"]);
                _billHDR.GrandTotal = drow["GrandTotal"].ToString().ToDecimal().ToString("0.00");
                _billHDR.Remarks = drow["Remarks"].ToString();
                _billHDR.Items = new Dictionary<string, BILLDTL>();
                // Filling Items
                foreach (DataRow drowItems in dsSales.Tables[0].Rows)
                {
                    BILLDTL _billdtl = new BILLDTL();
                    _billdtl.DtlId = drowItems["dtlid"].ToString();
                    _billdtl.ItemID = drowItems["ItemID"].ToString();
                    _billdtl.ItemName = drowItems["ItemName"].ToString();
                    _billdtl.Qty = drowItems["Qty"].ToString().ToDecimal().ToString("0.00");
                    _billdtl.Unit = drowItems["Unit"].ToString();
                    _billdtl.SalesRate = drowItems["SalesRate"].ToString().ToDecimal().ToString("0.00");
                    _billdtl.Amount = drowItems["Amount"].ToString().ToDecimal().ToString("0.00");
                    _billdtl.Discount = drowItems["Discount"].ToString().ToDecimal().ToString("0.00");
                    _billdtl.NetAmount = drowItems["NetAmount"].ToString().ToDecimal().ToString("0.00");
                    _billHDR.Items.Add(_billdtl.DtlId, _billdtl);
                }
                var orders = dsSales.Tables[0].AsEnumerable().Select(x => x["VANSalesVoucherNo"].ToString())
                     .Distinct();
                _billHDR.PurchaseOrderIDs = new Dictionary<string, string>();
                foreach(string orderno in orders)
                {
                    if (orderno.Trim() != "")
                    {
                        _billHDR.PurchaseOrderIDs.Add(orderno, orderno);
                        await DeleteOrder(orderno);
                    }
                }
                await _firebaseClient
                 .Child("OUTLETS")
                 .Child(sOutletID)
                 .Child("Bills")
                 .Child(sBillID)
                .PatchAsync(_billHDR);
            }
            
            return "";
        }
        public async static Task<string> AddCategories()
        {
            Dictionary<string, string> dicCategories = new Dictionary<string, string>();
            using (atACCContextEntities db = atContext.CreateContext())
            {
                dicCategories = db.ProductGroups.OrderBy(x => x.Name.ToUpper())
                    .Select(x => x.Name.ToUpper())
                    .ToDictionary(x => x);
            }
            string sPath ="CATEGORIES";
            await _firebaseClient
             .Child(sPath)
             .PutAsync(dicCategories);
            return "";
        }       
        public async static Task<string> AddGroups()
        {
            Dictionary<string, string> dicGroups = new Dictionary<string, string>();
            using (atACCContextEntities db = atContext.CreateContext())
            {
                dicGroups = db.ProductVRLs.Where(x=>x.UserField1!="").Select(x=>x.UserField1.ToUpper()).Distinct()
                    .ToDictionary(x => x);
            }
            string sPath =  "Groups";
            await _firebaseClient
             .Child(sPath)
             .PutAsync(dicGroups);

            return "";
        }
        //public async static Task<string> AddOutets(int id)
        //{
        //    using (atACCContextEntities db = atContext.CreateContext())
        //    {
        //        OUTLETS _outlet = new OUTLETS();
        //        _outlet= (from br in db.Branches.AsEnumerable()
        //         where br.id==id && br.FK_BranchType == (int)ENMVBranchType.Depot
        //         select new OUTLETS
        //         {
        //             OutletName = br.Name,
        //             Location = br.Description,
        //             Status = br.Status == true ? "ACTIVE" : "INACTIVE",
        //             StockEdit = "YES",
        //             ID = br.id.ToString()
        //         }).SingleOrDefault();
        //        if(_outlet!=null)
        //        {
        //            string sPath = "OUTLETS";
        //            await _firebaseClient
        //             .Child(sPath)
        //             .Child(id.ToString())
        //             .PatchAsync(_outlet);
        //        }
        //    }
        //    return "";
        //}
        //public async static Task<string> AddOutlets()
        //{
        //    Dictionary<string, OUTLETS> dicGroups = new Dictionary<string, OUTLETS>();
        //    using (atACCContextEntities db = atContext.CreateContext())
        //    {
        //        List<OUTLETS> varOutlets = (from br in db.Branches.Where(x=>x.FK_BranchType==(int)ENMVBranchType.Depot).AsEnumerable()
        //                                    select new OUTLETS
        //                                    {
        //                                        OutletName=br.Name,
        //                                        Location=br.Description,
        //                                        Status=br.Status==true?"ACTIVE":"INACTIVE",
        //                                        StockEdit="YES",
        //                                        ID= br.id.ToString()
        //                                    }).ToList();
        //           foreach(OUTLETS _outlet in varOutlets)
        //           {
        //                dicGroups.Add(_outlet.ID, _outlet);
        //           }
        //    }
        //    string sPath = "OUTLETS";
        //    await _firebaseClient
        //     .Child(sPath)
        //     .PatchAsync(dicGroups);

        //    return "";
        //}
        public static void LoadItems()
        {
           dsItems = new DataSet();
            SqlHelper sqlHelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            SqlParameter _paramProductID = new SqlParameter("productid", SqlDbType.Int);
            _paramProductID.Value = 0;
            sqlParameters.Add(_paramProductID);
            dsItems = sqlHelper.ExecuteProcedure("spPRSCartItems", sqlParameters);
        }
        public async static Task AddNewItem(DataRow drow,bool blnUpdateImage)
        {
            FULLITEMS _item = new FULLITEMS();
            _item.AddedFrom = "Admin";
            _item.BulkItem = "NO";
            _item.Category = drow["Category"].ToString().ToUpper();
            _item.Discount = drow["Discount"].ToString().ToDecimal().ToString("0");
            _item.Group = drow["GroupName"].ToString();
            _item.HSNCode = drow["HSNCode"].ToString();
            _item.ItemDescription = drow["Description"].ToString();
            _item.ItemId = drow["ItemID"].ToString();
            _item.ItemName = drow["ItemName"].ToString();
            _item.ItemPrice = drow["ItemPrice"].ToString().ToDecimal().ToString("0.00");
            decimal dcmOfferPrice = 0;
            if (_item.Discount.ToDecimal() != 0)
            {
                dcmOfferPrice = _item.ItemPrice.ToDecimal() - (_item.ItemPrice.ToDecimal() * _item.Discount.ToDecimal() / 100);
            }
            _item.OfferPrice = dcmOfferPrice.ToString("0.00");
            _item.Unit = drow["Unit"].ToString();
            _item.SIunit = drow["SIUnit"].ToString();
            _item.SubCategory = drow["SubCategory"].ToString();
            _item.Family = drow["Family"].ToString();
            _item.Factor = drow["Factor"].ToString();
            _item.Quantity = drow["UserField6"].ToString();
            _item.UserField7 = drow["UserField7"].ToString();
            _item.UserField8 = drow["UserField8"].ToString();
            _item.UserField9 = drow["UserField9"].ToString();
            _item.UserField10 = drow["UserField10"].ToString();
            if (blnUpdateImage && drow["ProductImage"] != null)
            {
                try
                {
                    string imageName = _item.ItemId + ".png";
                    byte[] _productImage = (byte[])drow["ProductImage"];
                    Stream stream = new MemoryStream(ResizeImage(_productImage));
                    var task = new FirebaseStorage(Properties.Settings.Default.FirebaseStorage)
                     .Child("Images/Items")
                     .Child(imageName)
                     .PutAsync(stream);
                    var downloadUrl = await task;
                    _item.ItemImage = downloadUrl;
                }
                catch { }
            }
            _item.CreatedCompany = Properties.Settings.Default.CompanyID;
            _item.MaximumOrder = "0";
            _item.Point = 0;
            _item.Status = "Active";
            _item.SpecialOffer = "NO";
            _item.WeightBased = drow["IsWeighingScaleProduct"].ToString() == "1" ? "true" : "false";
            string sPath = "Items";
            await _firebaseClient
             .Child(sPath)
             .Child(_item.ItemId)
             .PatchAsync(_item);
        }
        public async static Task UpdateItem(DataRow drow, bool blnUpdateImage)
        {
            if (blnUpdateImage)
            {
                ITEMSWithImage _item = new ITEMSWithImage();
                _item.AddedFrom = "Admin";
                _item.BulkItem = "NO";
                _item.Category = drow["Category"].ToString().ToUpper();
                _item.Discount = drow["Discount"].ToString().ToDecimal().ToString("0");
                _item.Group = drow["GroupName"].ToString();
                _item.HSNCode = drow["HSNCode"].ToString();
                _item.ItemDescription = drow["Description"].ToString();
                _item.ItemId = drow["ItemID"].ToString();
                _item.ItemName = drow["ItemName"].ToString();
                _item.ItemPrice = drow["ItemPrice"].ToString().ToDecimal().ToString("0.00");
                _item.SIunit = drow["SIUnit"].ToString();
                _item.SubCategory = drow["SubCategory"].ToString();
                _item.Family = drow["Family"].ToString();
                _item.Factor = drow["Factor"].ToString();
                _item.Quantity = drow["UserField6"].ToString();
                _item.UserField7 = drow["UserField7"].ToString();
                _item.UserField8 = drow["UserField8"].ToString();
                _item.UserField9 = drow["UserField9"].ToString();
                _item.UserField10 = drow["UserField10"].ToString();
                decimal dcmOfferPrice = 0;
                if (_item.Discount.ToDecimal() != 0)
                {
                    dcmOfferPrice = _item.ItemPrice.ToDecimal() - (_item.ItemPrice.ToDecimal() * _item.Discount.ToDecimal() / 100);
                }
                _item.OfferPrice = dcmOfferPrice.ToString("0.00");
                _item.Unit = drow["Unit"].ToString();
                _item.WeightBased = drow["IsWeighingScaleProduct"].ToString() == "1" ? "true" : "false";
                if (blnUpdateImage && drow["ProductImage"] != null)
                {
                    try
                    {
                        string imageName = _item.ItemId + ".png";
                        byte[] _productImage = (byte[])drow["ProductImage"];
                        Stream stream = new MemoryStream(ResizeImage(_productImage));
                      //  Stream stream = new MemoryStream(_productImage);
                        var task = new FirebaseStorage(Properties.Settings.Default.FirebaseStorage)
                         .Child("Images/Items")
                         .Child(imageName)
                         .PutAsync(stream);
                        var downloadUrl = await task;
                        _item.ItemImage = downloadUrl;
                    }
                    catch { }
                }
                string sPath = "Items";
                await _firebaseClient
                 .Child(sPath)
                 .Child(_item.ItemId)
                 .PatchAsync(_item);
            }
            else
            {
                ITEMS _item = new ITEMS();
                _item.AddedFrom = "Admin";
                _item.BulkItem = "NO";
                _item.Category = drow["Category"].ToString().ToUpper();
                _item.Discount = drow["Discount"].ToString().ToDecimal().ToString("0");
                _item.Group = drow["GroupName"].ToString();
                _item.HSNCode = drow["HSNCode"].ToString();
                _item.ItemDescription = drow["Description"].ToString();
                _item.ItemId = drow["ItemID"].ToString();
                _item.ItemName = drow["ItemName"].ToString();
                _item.ItemPrice = drow["ItemPrice"].ToString().ToDecimal().ToString("0.00");
                _item.SIunit = drow["SIUnit"].ToString();
                _item.SubCategory = drow["SubCategory"].ToString();
                _item.Family = drow["Family"].ToString();
                _item.Factor = drow["Factor"].ToString();
                _item.Quantity = drow["UserField6"].ToString();
                _item.UserField7 = drow["UserField7"].ToString();
                _item.UserField8 = drow["UserField8"].ToString();
                _item.UserField9 = drow["UserField9"].ToString();
                _item.UserField10 = drow["UserField10"].ToString();
                decimal dcmOfferPrice = 0;
                if (_item.Discount.ToDecimal() != 0)
                {
                    dcmOfferPrice = _item.ItemPrice.ToDecimal() - (_item.ItemPrice.ToDecimal() * _item.Discount.ToDecimal() / 100);
                }
                _item.OfferPrice = dcmOfferPrice.ToString("0.00");
                _item.Unit = drow["Unit"].ToString();
                _item.WeightBased = drow["IsWeighingScaleProduct"].ToString() == "1" ? "true" : "false";
                
                string sPath = "Items";
                await _firebaseClient
                 .Child(sPath)
                 .Child(_item.ItemId)
                 .PatchAsync(_item);
            }
        }
        public async static Task<string> AddItems(int itemID,bool blnUpdateImage)
        {
            bool blnNew = sArgs[2].ToString().Trim() == "TRUE" ? true : false;
            SqlHelper sqlHelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            SqlParameter _paramProductID = new SqlParameter("productid", SqlDbType.Int);
            _paramProductID.Value = itemID;
            sqlParameters.Add(_paramProductID);
            DataSet _dsSingle = new DataSet();
            _dsSingle = sqlHelper.ExecuteProcedure("spPRSCartItems", sqlParameters);
            if(_dsSingle.Tables[0].Rows.Count>0)
            {
                DataRow drow = _dsSingle.Tables[0].Rows[0];
                if (blnNew)
                {
                   await AddNewItem(drow, blnUpdateImage);
                }
                else
                {
                   await UpdateItem(drow, blnUpdateImage);
                }

            }
            return "";
        }
        public async static Task<string> AddItems(bool blnUpdateImage)
        {
            foreach(DataRow drow in dsItems.Tables[0].Rows)
            {

                if (blnUpdateImage) 
                {
                    ITEMSWithImage _item = new ITEMSWithImage();
                    _item.AddedFrom = "Admin";
                    _item.BulkItem = "NO";
                    _item.Category = drow["Category"].ToString().ToUpper();
                    _item.Discount = drow["Discount"].ToString().ToDecimal().ToString("0");
                    _item.Group = drow["GroupName"].ToString();
                    _item.HSNCode = drow["HSNCode"].ToString();
                    _item.ItemDescription = drow["Description"].ToString();
                    _item.ItemId = drow["ItemID"].ToString();
                    _item.ItemName = drow["ItemName"].ToString();
                    _item.ItemPrice = drow["ItemPrice"].ToString().ToDecimal().ToString("0.00");
                    _item.WeightBased = drow["IsWeighingScaleProduct"].ToString() == "1" ? "true" : "false";
                    _item.SIunit = drow["SIUnit"].ToString();
                    _item.SubCategory = drow["SubCategory"].ToString();
                    _item.Family = drow["Family"].ToString();
                    _item.Factor = drow["Factor"].ToString();
                    _item.Quantity = drow["UserField6"].ToString();
                    _item.UserField7 = drow["UserField7"].ToString();
                    _item.UserField8 = drow["UserField8"].ToString();
                    _item.UserField9 = drow["UserField9"].ToString();
                    _item.UserField10 = drow["UserField10"].ToString();
                    decimal dcmOfferPrice = 0;
                    if (_item.Discount.ToDecimal() != 0)
                    {
                        dcmOfferPrice = _item.ItemPrice.ToDecimal() - (_item.ItemPrice.ToDecimal() * _item.Discount.ToDecimal() / 100);
                    }
                    _item.OfferPrice = dcmOfferPrice.ToString("0.00");
                    _item.Unit = drow["Unit"].ToString();
                    if (blnUpdateImage && drow["ProductImage"] != null)
                    {
                        try
                        {
                            string imageName = _item.ItemId + ".png";
                            byte[] _productImage = (byte[])drow["ProductImage"];
                            Stream stream = new MemoryStream(ResizeImage(_productImage));
                            var task = new FirebaseStorage(Properties.Settings.Default.FirebaseStorage)
                             .Child("Images/Items")
                             .Child(imageName)
                             .PutAsync(stream);
                            var downloadUrl = await task;
                            _item.ItemImage = downloadUrl;
                        }
                        catch { }
                    }
                    string sPath = "Items";
                    await _firebaseClient
                     .Child(sPath)
                     .Child(_item.ItemId)
                     .PatchAsync(_item);
                }
                else // Item With out image
                {
                    ITEMS _item = new ITEMS();
                    _item.AddedFrom = "Admin";
                    _item.BulkItem = "NO";
                    _item.Category = drow["Category"].ToString().ToUpper();
                    _item.Discount = drow["Discount"].ToString().ToDecimal().ToString("0");
                    _item.Group = drow["GroupName"].ToString();
                    _item.HSNCode = drow["HSNCode"].ToString();
                    _item.ItemDescription = drow["Description"].ToString();
                    _item.ItemId = drow["ItemID"].ToString();
                    _item.ItemName = drow["ItemName"].ToString();
                    _item.ItemPrice = drow["ItemPrice"].ToString().ToDecimal().ToString("0.00");
                    _item.WeightBased = drow["IsWeighingScaleProduct"].ToString() == "1" ? "true" : "false";
                    _item.SIunit = drow["SIUnit"].ToString();
                    _item.SubCategory = drow["SubCategory"].ToString();
                    _item.Family = drow["Family"].ToString();
                    _item.Factor = drow["Factor"].ToString();
                    _item.Quantity = drow["UserField6"].ToString();
                    _item.UserField7 = drow["UserField7"].ToString();
                    _item.UserField8 = drow["UserField8"].ToString();
                    _item.UserField9 = drow["UserField9"].ToString();
                    _item.UserField10 = drow["UserField10"].ToString();
                    decimal dcmOfferPrice = 0;
                    if (_item.Discount.ToDecimal() != 0)
                    {
                        dcmOfferPrice = _item.ItemPrice.ToDecimal() - (_item.ItemPrice.ToDecimal() * _item.Discount.ToDecimal() / 100);
                    }
                    _item.OfferPrice = dcmOfferPrice.ToString("0.00");
                    _item.Unit = drow["Unit"].ToString();
                    string sPath = "Items";
                    await _firebaseClient
                     .Child(sPath)
                     .Child(_item.ItemId)
                     .PatchAsync(_item);
                }


                
            }
          
            return "";
        }
        private static byte[] ResizeImage(byte[] _productImage)
        {
            // return _productImage;

            try
            {

                byte[] imagedata = null;
                Image prdImg = byteArrayToImage(_productImage);
                Bitmap bitmap = (Bitmap)prdImg;
                Size sourceSize = bitmap.Size;
                Size destSize = ResizeKeepAspect(sourceSize, 500, 500, false);
                Bitmap resizedBitmap = new Bitmap(bitmap, destSize);
                // resizedBitmap.SetResolution(resizedBitmap.HorizontalResolution / 3, resizedBitmap.VerticalResolution / 3);
                imagedata = imageToByteArray(resizedBitmap);
                return imagedata;
            }
            catch
            {
                return _productImage;
            }

        }
        public static byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            using (Bitmap bmp = new Bitmap(imageIn))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray();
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
        public static Size ResizeKeepAspect(Size src, int maxWidth, int maxHeight, bool enlarge = false)
        {
            maxWidth = enlarge ? maxWidth : Math.Min(maxWidth, src.Width);
            maxHeight = enlarge ? maxHeight : Math.Min(maxHeight, src.Height);

            decimal rnd = Math.Min(maxWidth / (decimal)src.Width, maxHeight / (decimal)src.Height);
            return new Size((int)Math.Round(src.Width * rnd), (int)Math.Round(src.Height * rnd));
        }
        public async static Task<string> InitializeItems(bool blnUpdateImage)
        {
            foreach (DataRow drow in dsItems.Tables[0].Rows)
            {
                FULLITEMS _item = new FULLITEMS();
                _item.AddedFrom = "Admin";
                _item.BulkItem = "YES";
                _item.Category = drow["Category"].ToString().ToUpper();
                _item.Discount = drow["Discount"].ToString().ToDecimal().ToString("0");
                _item.Group = drow["GroupName"].ToString();
                _item.HSNCode = drow["HSNCode"].ToString();
                _item.ItemDescription = drow["Description"].ToString();
                _item.ItemId = drow["ItemID"].ToString();
                _item.ItemName = drow["ItemName"].ToString();
                _item.ItemPrice = drow["ItemPrice"].ToString().ToDecimal().ToString("0.00");
                _item.SIunit = drow["SIUnit"].ToString();
                _item.SubCategory = drow["SubCategory"].ToString();
                _item.Family = drow["Family"].ToString();
                _item.Factor = drow["Factor"].ToString();
                _item.Quantity = drow["UserField6"].ToString();
                _item.UserField7 = drow["UserField7"].ToString();
                _item.UserField8 = drow["UserField8"].ToString();
                _item.UserField9 = drow["UserField9"].ToString();
                _item.UserField10 = drow["UserField10"].ToString();
                decimal dcmOfferPrice = 0;
                if (_item.Discount.ToDecimal() != 0)
                {
                    dcmOfferPrice = _item.ItemPrice.ToDecimal() - (_item.ItemPrice.ToDecimal() * _item.Discount.ToDecimal() / 100);
                }
                _item.OfferPrice = dcmOfferPrice.ToString("0.00");
                _item.Unit = drow["Unit"].ToString();
                if (blnUpdateImage && drow["ProductImage"] != null)
                {
                    try
                    {
                        string imageName = _item.ItemId + ".png";
                        byte[] _productImage = (byte[])drow["ProductImage"];
                        Stream stream = new MemoryStream(ResizeImage(_productImage));
                        var task = new FirebaseStorage(Properties.Settings.Default.FirebaseStorage)
                         .Child("Images/Items")
                         .Child(imageName)
                         .PutAsync(stream);
                        var downloadUrl = await task;
                        _item.ItemImage = downloadUrl;
                    }
                    catch { }
                }
                _item.CreatedCompany = Properties.Settings.Default.CompanyID;
                _item.MaximumOrder = "0";
                _item.Point = 0;
                _item.Status = "Active";
                _item.SpecialOffer = "NO";
                string sPath = "Items";
                await _firebaseClient
                 .Child(sPath)
                 .Child(_item.ItemId)
                 .PatchAsync(_item);


            }

            return "";
        }

        public async static Task<string> AddCompany()
        {
           
            string sPath = "Companies";
            await _firebaseClient
              .Child(sPath)
              .Child(_company.CompanyID)
              .PatchAsync(_company);
            return "";
        }
        #endregion

    }
}
