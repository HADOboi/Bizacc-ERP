using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Firebase.Database.Query;
using System.Reactive.Linq;
using Firebase.Database;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json.Linq;
using atACCORM;
using atACCFramework;
using atACC.Common;
using atACC.CommonMessages;
using System.Data.Entity;
using atACC.CommonExtensions;
using System.IO;
using System.Windows.Forms;
using System.IO.Packaging;
using atACCFramework.Common;
using System.Data.OleDb;
using System.Drawing;

namespace PDTUpdate
{
    public class FireHelper
    {
        #region Private Variables
        public static string sFirebasepath = "https://stockreader-cd38f-default-rtdb.firebaseio.com";
        public static string sconnectionstring = "";
        public static string sServerName { get; set; }
        public static string sDatabaseName { get; set; }
        public static string sUserName { get; set; }
        public static string sUserPassword { get; set; }
        public static string sConnectionID { get; set; }
        static VoucherHDR entVoucherHdr;
        static DataTable dtExOpeningStock;
        static OpeningStockHDR _openingStockHdr;
        #endregion
        #region Private Methods
        public static void LoadSettings()
        {
            sServerName = Properties.Settings.Default.ServerName;
            sDatabaseName = Properties.Settings.Default.DatabaseName;
            sConnectionID = Properties.Settings.Default.ConnectionID;

            sUserName = "atuser";
            sUserPassword = "at123";

            sconnectionstring = @"Data Source=" + sServerName + ";Initial Catalog=" + sDatabaseName + ";Persist Security Info=True;User ID=" + sUserName + ";Password=" + sUserPassword;
        }
        public static void ReplaceInValidChars()
        {
            using (SqlConnection conn = new SqlConnection(sconnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    Cursor.Current = Cursors.WaitCursor;

                    ReplaceChar(cmd, " ");
                    ReplaceChar(cmd, ".");
                    ReplaceChar(cmd, "[");
                    ReplaceChar(cmd, "]");
                    ReplaceChar(cmd, ",");
                    ReplaceChar(cmd, "#");
                    ReplaceChar(cmd, "$");
                    ReplaceChar(cmd, "/");
                    ReplaceCharNo(cmd, 9);
                    ReplaceCharNo(cmd, 13);
                    ReplaceCharNo(cmd, 10);

                    Cursor.Current = Cursors.Default;
                    MessageBox.Show("Updated Successfully", "PDT Update");
                }
                catch (Exception ex)
                {
                    Cursor.Current = Cursors.Default;
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private static void ReplaceChar(SqlCommand cmd, string sChar)
        {
            //DataTable dt = new DataTable();
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //cmd.CommandText = "select  REPLACE(code,'" + sChar + "','-') from TB_ADM_Product group by REPLACE(code,'" + sChar + "','-') having count(*) > 1";
            //cmd.CommandText = "select Code from tb_adm_product where REPLACE(code,'" + sChar + "','-') in ('"+ cmd.ExecuteScalar().ToString2() +"')";
            //da.Fill(dt);
            //if(dt.Rows.Count >0)
            //{
            //    string sMsg = "Code will be duplicate if replace `" + sChar + "` with `-` for following: \n";
            //    for (int i = 0; i< dt.Rows.Count; i++) sMsg += "\n" + dt.Rows[i][0].ToString();
            //    MessageBox.Show(sMsg, "PDT Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //dt = new DataTable();
            //cmd.CommandText = "select  REPLACE(InterNationalBarcode,'" + sChar + "','-') from TB_ADM_Product group by REPLACE(InterNationalBarcode,'" + sChar + "','-') having count(*) > 1";
            //cmd.CommandText = "select InterNationalBarcode from tb_adm_product where REPLACE(InterNationalBarcode,'" + sChar + "','-') in ('" + cmd.ExecuteScalar().ToString2() + "')";
            //da.Fill(dt);
            //if (dt.Rows.Count > 0)
            //{
            //    string sMsg = "InterNationalBarcode will be duplicate if replace `" + sChar + "` with `-` for following: \n";
            //    for (int i = 0; i < dt.Rows.Count; i++) sMsg += "\n" + dt.Rows[i][0].ToString();
            //    MessageBox.Show(sMsg, "PDT Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //dt = new DataTable();
            //cmd.CommandText = "select REPLACE(UnitBarcode,'" + sChar + "','-') from TB_ADM_ProductRates group by REPLACE(UnitBarcode,'" + sChar + "','-') having count(*) > 1";
            //cmd.CommandText = "select UnitBarcode from TB_ADM_ProductRates where REPLACE(UnitBarcode,'" + sChar + "','-') in ('" + cmd.ExecuteScalar().ToString2() + "')";
            //da.Fill(dt);
            //if (dt.Rows.Count > 0)
            //{
            //    string sMsg = "UnitBarcode will be duplicate if replace `" + sChar + "` with `-` for following: \n";
            //    for (int i = 0; i < dt.Rows.Count; i++) sMsg += "\n" + dt.Rows[i][0].ToString();
            //    MessageBox.Show(sMsg, "PDT Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}


            cmd.CommandText = "update TB_ADM_Product set Code = REPLACE(code,'" + sChar + "','_')";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "update TB_ADM_Product set InterNationalBarcode = REPLACE(InterNationalBarcode,'" + sChar + "','_')";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "update TB_ADM_ProductRates set UnitBarcode = REPLACE(UnitBarcode,'" + sChar + "','_') where unitbarcode is not null";
            cmd.ExecuteNonQuery();
        }
        private static void ReplaceCharNo(SqlCommand cmd, int iNo)
        {
            

            cmd.CommandText = "update TB_ADM_Product set Code = REPLACE(code,CHAR(" + iNo + "),'_')";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "update TB_ADM_Product set InterNationalBarcode = REPLACE(InterNationalBarcode,CHAR(" + iNo + "),'_')";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "update TB_ADM_ProductRates set UnitBarcode = REPLACE(UnitBarcode,CHAR(" + iNo + "),'_') where unitbarcode is not null";
            cmd.ExecuteNonQuery();
        }
        public async static Task<bool> UpdateCompany()
        {
            try
            {
                if (sServerName.Trim() == "") { throw new Exception("Server Name can't be blank!"); }
                if (sDatabaseName.Trim() == "") { throw new Exception("Database Name can't be blank!"); }
                if (sConnectionID.Trim() == "") { throw new Exception("Connection ID can't be blank!"); }
                string sql = @"select cmp.CompanyName,Address1,Address2,
                cur.Name,Symbol,isnull(CurrencySymbolUnicode,'') as CurUniCode from TB_ADM_Currencyhdr cur
                inner join TB_ADM_Company cmp on cur.id=cmp.FK_Currency ";
                DataTable dtCompany = new DataTable();
                using (SqlConnection conn = new SqlConnection(sconnectionstring))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = sql;
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtCompany);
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
                if (dtCompany.Rows.Count <= 0) { return false; }

                Company _company = new Company();
                _company.CompanyName = dtCompany.Rows[0]["CompanyName"].ToString();
                _company.Address1 = dtCompany.Rows[0]["Address1"].ToString();
                _company.Address2 = dtCompany.Rows[0]["Address2"].ToString();
                _company.CurrencyName = dtCompany.Rows[0]["Name"].ToString();
                _company.Symbol = dtCompany.Rows[0]["Symbol"].ToString();
                _company.CurrencyUniCode = dtCompany.Rows[0]["CurUniCode"].ToString();

                FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
                string sPath = "StockReader/" + FireHelper.sConnectionID + "/Company";
                await _firebaseClient
                       .Child(sPath)
                       .PutAsync(_company);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<bool> UpdateDepos()
        {
            try
            {
                if (sServerName.Trim() == "") { throw new Exception("Server Name can't be blank!"); }
                if (sDatabaseName.Trim() == "") { throw new Exception("Database Name can't be blank!"); }
                if (sConnectionID.Trim() == "") { throw new Exception("Connection ID can't be blank!"); }
                DataTable dtDepo = new DataTable();
                using (SqlConnection conn = new SqlConnection(sconnectionstring))
                {
                    conn.Open();
                    try
                    {
                        string sql = "select id,Code,Name from TB_ADM_Branch where Status=1 and FK_BranchType=295";
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = sql;
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtDepo);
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
                if (dtDepo.Rows.Count <= 0) { return false; }
                Dictionary<string, Depo> entDepos = new Dictionary<string, Depo>();
                foreach (DataRow drow in dtDepo.Rows)
                {
                    Depo _depo = new Depo();
                    _depo.id = drow["id"].ToString().ToInt32();
                    _depo.Code = drow["Code"].ToString();
                    _depo.Name = drow["Name"].ToString();
                    entDepos.Add(_depo.id.ToString(), _depo);
                }
                FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
                string sPath = "StockReader/" + FireHelper.sConnectionID + "/Depos";
                await _firebaseClient
                       .Child(sPath)
                       .PutAsync(entDepos);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async static Task<bool> UpdateInternationalBarcodes()
        {
            if (sServerName.Trim() == "") { throw new Exception("Server Name can't be blank!"); }
            if (sDatabaseName.Trim() == "") { throw new Exception("Database Name can't be blank!"); }
            if (sConnectionID.Trim() == "") { throw new Exception("Connection ID can't be blank!"); }
            DataTable dtbarcodes = new DataTable();
            using (SqlConnection conn = new SqlConnection(sconnectionstring))
            {
                conn.Open();
                try
                {
                    string sql = "select internationalbarcode,Code from TB_ADM_Product where isnull(internationalbarcode,'')<>'' order by internationalbarcode asc";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = sql;
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(dtbarcodes);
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
            if (dtbarcodes.Rows.Count <= 0) { return false; }
            var duplicates = dtbarcodes.AsEnumerable().GroupBy(r => r[0]).Where(gr => gr.Count() > 1);
            if (duplicates.Any())
            {
                Clipboard.SetText(duplicates.First().Key.ToString());
                throw new Exception("Duplicate International Barcode found for " + duplicates.First().Key);
            }
            Dictionary<string, InternationalBarcode> entBarcodes = new Dictionary<string, InternationalBarcode>();
            foreach (DataRow drow in dtbarcodes.Rows)
            {
                InternationalBarcode _barcode = new InternationalBarcode();
                _barcode.Barcode = drow["internationalbarcode"].ToString();
                _barcode.Code = drow["Code"].ToString();

                entBarcodes.Add(_barcode.Barcode, _barcode);
            }
            FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
            string sPath = "StockReader/" + FireHelper.sConnectionID + "/InternationalBarcode";
            await _firebaseClient
                   .Child(sPath)
                   .PutAsync(entBarcodes);
            return true;

        }
        public async static Task<bool> UpdateItems()
        {
            try
            {
                if (sServerName.Trim() == "") { throw new Exception("Server Name can't be blank!"); }
                if (sDatabaseName.Trim() == "") { throw new Exception("Database Name can't be blank!"); }
                if (sConnectionID.Trim() == "") { throw new Exception("Connection ID can't be blank!"); }
                DataTable dtStock = new DataTable();
                using (SqlConnection conn = new SqlConnection(sconnectionstring))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "spGetPDTStock";
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtStock);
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
                if (dtStock.Rows.Count <= 0) { return false; }
                Dictionary<string, StockItem> entStocks = new Dictionary<string, StockItem>();
                foreach (DataRow drow in dtStock.Rows)
                {
                    StockItem _stockItem = new StockItem();
                    _stockItem.id = drow["id"].ToString().ToInt32();
                    _stockItem.Code = drow["Barcode"].ToString().Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim();
                    _stockItem.Name = drow["Name"].ToString().Replace("[", "").Replace("]", "").Replace(",", "").Replace(".", "").Replace("#", "").Replace("$", "").Replace("/", "").Trim();
                    _stockItem.PurchaseRate = drow["PurchaseRate"].ToString().ToDecimal();
                    _stockItem.SalesRate = drow["SalesRate"].ToString().ToDecimal();
                    _stockItem.Stock = drow["Stock"].ToString().ToDecimal();
                    _stockItem.Unit = drow["Unit"].ToString();
                    if (entStocks.ContainsKey(_stockItem.Code))
                    {
                        Clipboard.SetText(_stockItem.Code);
                        throw new Exception("Duplicate code found : " + drow["Barcode"].ToString());
                    }
                    entStocks.Add(_stockItem.Code, _stockItem);
                }
                FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
                string sPath = "StockReader/" + FireHelper.sConnectionID + "/Stocks";
                await _firebaseClient
                       .Child(sPath)
                       .PutAsync(entStocks);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async static Task<bool> DeleteItems()
        {
            try
            {


                FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
                string sPath = "StockReader/" + FireHelper.sConnectionID;
                await _firebaseClient
                       .Child(sPath)
                       .DeleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void SubscribeStockReading(PDTUpdateView frm)
        {
            FirebaseClient _firebaseClient1 = new FirebaseClient(sFirebasepath);
            string sPath = "StockReader" + "/" + FireHelper.sConnectionID + "/Readings/";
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

                   try
                   {
                       
                       JObject jObject = (JObject)eventReceived.Object;
                       if (jObject != null)
                       {
                           StockReading _StockReadings = jObject.ToObject<StockReading>();
                           if (_StockReadings != null && _StockReadings.Status.Trim() == "1")
                           {
                               
                               if (Properties.Settings.Default.AsOpeningStock)
                               {
                                   if (SavePDTOpeningStock(_StockReadings))
                                   {
                                       DeleteReading(sKey);
                                   }
                               }
                               else
                               {
                                   if (SavePDTStockAdjustment(_StockReadings))
                                   {
                                       DeleteReading(sKey);
                                   }
                               }

                               //frm.lblstatus.Text = "Saved Product " + _StockReadings.ProductName + "  - Qty " + _StockReadings.Qty;
                               //frm.lblstatus.ForeColor = Color.Green;
                               //frm.lblstatus.Refresh();
                           }
                       }
                   }
                   catch (InvalidCastException ex)
                   {

                   }
                   catch (Exception ex)
                   {
                       ExceptionManager.Process(ex);
                       //frm.lblstatus.Text = ex.Message;
                       //frm.lblstatus.ForeColor = Color.Red;
                       //frm.lblstatus.Refresh();

                   }

               }

           });
        }
        private static bool DeleteReading(string sKey)
        {
            FirebaseClient _firebaseClient1 = new FirebaseClient(sFirebasepath);
            string sPath = "StockReader" + "/" + FireHelper.sConnectionID + "/Readings/";
            var res = _firebaseClient1
              .Child(sPath)
              .Child(sKey)
              .DeleteAsync();
            return true;
        }
        public static int? getDepoIDFromName(string sDepoName)
        {
            atACCContextEntities db1 = atContext.CreateContext();
            return db1.Branches.Where(X => X.Name == sDepoName).Select(X => X.id).FirstOrDefault();
        }
        private static int? getGroupIDFromProductID(int _id)
        {
            atACCContextEntities db1 = atContext.CreateContext();
            return db1.Products.Where(x => x.id == _id).Select(x => x.FK_ProductGroupID).SingleOrDefault();
        }
        private static string getCodeFromProductID(int _id)
        {
            atACCContextEntities db1 = atContext.CreateContext();
            return db1.Products.Where(x => x.id == _id).Select(x => x.Code).SingleOrDefault();
        }
        #endregion
        #region Exess
        private static string GetSeqNoExcess(string svno, int iDepoID)
        {
            int iInventoryTypeID = 0;

            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Excess, iInventoryTypeID, iDepoID, svno);
        }
        private static bool GenerateExcess(StockReading _stockReading, ref atACCContextEntities db, ref ExcessHDR entExcessHDR, ref List<ExcessDTL> entExcessDTLs)
        {
            ANIHelper aniHelper = new ANIHelper();

            if (_stockReading.dcmDifference > 0)
            {
                entExcessHDR = new ExcessHDR();
                entExcessHDR.Sanctioned = true;
                entExcessHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
                entExcessHDR.LocationID = GlobalFunctions.LoginLocationID;
                entExcessHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entExcessHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entExcessHDR.VoucherDate = DateTime.Now;
                entExcessHDR.VoucherNo = GetSeqNoExcess("", _stockReading.iDepoID.ToInt32());
                entExcessHDR.Remarks = "";
                entExcessHDR.FK_DepoBranchID = _stockReading.iDepoID;
                entExcessHDR.GrandTotal = 0;
                db.ExcessHDRs.AddObject(entExcessHDR);
                entExcessDTLs = new List<ExcessDTL>();
                if (_stockReading.ProductID != null && _stockReading.dcmDifference != 0)
                {
                    if (_stockReading.dcmDifference > 0) // Excess
                    {
                        ExcessDTL _newExessDtl = new ExcessDTL();
                        _newExessDtl.FK_ExcessHDRID = entExcessHDR.id;
                        _newExessDtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                        _newExessDtl.LocationID = GlobalFunctions.LoginLocationID;
                        _newExessDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        _newExessDtl.FK_ProductID = _stockReading.ProductID.ToInt32();
                        _newExessDtl.FK_BatchID = null;
                        _newExessDtl.UserType1 = "";
                        _newExessDtl.UserType2 = "";
                        _newExessDtl.UserType3 = "";
                        _newExessDtl.UserType4 = "";
                        int? iBaseUnitID = getBaseUnitID(_newExessDtl.FK_ProductID.ToInt32());
                        if (iBaseUnitID.ToInt32() != 0)
                        {
                            _newExessDtl.FK_UnitID = iBaseUnitID;
                        }
                        _newExessDtl.Qty = _stockReading.dcmDifference;
                        _newExessDtl.Rate = aniHelper.SelectRateFromProduct(_newExessDtl, db, ENMVMTTransactionType.Purchase, null);
                        _newExessDtl.InclusiveRate = _newExessDtl.Rate;
                        _newExessDtl.Amount = _newExessDtl.Rate * _newExessDtl.Qty;
                        _newExessDtl.GrossAmount = _newExessDtl.Amount;
                        if (_newExessDtl.FK_RateID == 0)
                        {
                            _newExessDtl.FK_RateID = null;
                        }
                        if (_newExessDtl.FK_BatchID == 0)
                        {
                            _newExessDtl.FK_BatchID = null;
                        }
                        entExcessDTLs.Add(_newExessDtl);
                        db.ExcessDTLs.AddObject(_newExessDtl);
                        aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Excess, entExcessHDR, _newExessDtl);

                    }
                }

            }
            return true;
        }
        private static bool GenerateExcessHDR(int? iDepoID, ref ExcessHDR entExcessHDR, DateTime dtVoucherDate)
        {
            entExcessHDR.Sanctioned = true;
            entExcessHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
            entExcessHDR.LocationID = GlobalFunctions.LoginLocationID;
            entExcessHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entExcessHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entExcessHDR.VoucherDate = dtVoucherDate;
            entExcessHDR.VoucherNo = GetSeqNoExcess("", iDepoID.ToInt32());
            entExcessHDR.Remarks = "";
            entExcessHDR.FK_DepoBranchID = iDepoID;
            entExcessHDR.GrandTotal = 0;
            
            return true;
        }
        private static bool GenerateExcessDTL(int ProductID, decimal dcmDifference, ref atACCContextEntities db, ref ExcessHDR entExcessHDR, ref List<ExcessDTL> entExcessDTLs)
        {
            ANIHelper aniHelper = new ANIHelper();

            if (ProductID != 0 && dcmDifference > 0) // Excess
            {
                ExcessDTL _newExessDtl = new ExcessDTL();
                _newExessDtl.FK_ExcessHDRID = entExcessHDR.id;
                _newExessDtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                _newExessDtl.LocationID = GlobalFunctions.LoginLocationID;
                _newExessDtl.LoginUserID = GlobalFunctions.LoginUserID;
                _newExessDtl.FK_ProductID = ProductID.ToInt32();
                _newExessDtl.FK_BatchID = null;
                int? iBaseUnitID = getBaseUnitID(_newExessDtl.FK_ProductID.ToInt32());
                if (iBaseUnitID.ToInt32() != 0)
                {
                    _newExessDtl.FK_UnitID = iBaseUnitID;
                }
                _newExessDtl.Qty = dcmDifference;
                _newExessDtl.Rate = aniHelper.SelectRateFromProduct(_newExessDtl, db, ENMVMTTransactionType.Purchase, null);
                _newExessDtl.InclusiveRate = _newExessDtl.Rate;
                _newExessDtl.Amount = _newExessDtl.Rate * _newExessDtl.Qty;
                _newExessDtl.GrossAmount = _newExessDtl.Amount;
                if (_newExessDtl.FK_RateID == 0)
                {
                    _newExessDtl.FK_RateID = null;
                }
                if (_newExessDtl.FK_BatchID == 0)
                {
                    _newExessDtl.FK_BatchID = null;
                }
                entExcessDTLs.Add(_newExessDtl);
                
            }
            return true;
        }
        private static bool AddExcessToProductRates(ref atACCContextEntities db, ref ExcessHDR entExcessHDR, ref List<ExcessDTL> entExcessDTLs)
        {
            ANIHelper aniHelper = new ANIHelper();
            #region Add Excess
            int i = 1;
            foreach (ExcessDTL excessDtl in entExcessDTLs)
            {
                if (excessDtl.FK_ProductID != null)
                {
                    IInventoryDTL2 inventoryDtl = (IInventoryDTL2)excessDtl;
                    entExcessHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
                    aniHelper.CreateNewBarcode(i++, ref db, entExcessHDR, inventoryDtl, ENMVMTTransactionType.Excess);
                }
            }
            #endregion

            return true;
        }
        #endregion
        #region Shortage
        private static string GetSeqNoShortage(string svno, int iDepoID)
        {
            int iInventoryTypeID = 0;
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Shortage, iInventoryTypeID, iDepoID, svno);
        }
        private static bool GenerateShortage(StockReading _stockreading, ref atACCContextEntities db, ref ShortageHDR entShortageHDR, ref List<ShortageDTL> entShortageDTLs)
        {
            ANIHelper aniHelper = new ANIHelper();
            if (_stockreading.ProductID != null && _stockreading.dcmDifference < 0)
            {
                entShortageHDR = new ShortageHDR();
                entShortageHDR.VoucherNo = GetSeqNoShortage("", _stockreading.iDepoID.ToInt32());
                entShortageHDR.Sanctioned = true;
                entShortageHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
                entShortageHDR.LocationID = GlobalFunctions.LoginLocationID;
                entShortageHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entShortageHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entShortageHDR.VoucherDate = DateTime.Now;
                entShortageHDR.Remarks = "";
                entShortageHDR.FK_DepoBranchID = _stockreading.iDepoID;
                entShortageHDR.GrandTotal = 0;
                if (_stockreading.FK_ShortageID == null)
                {
                    db.ShortageHDRs.AddObject(entShortageHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entShortageHDR, System.Data.EntityState.Modified);
                }
                entShortageDTLs = new List<ShortageDTL>();
                if (_stockreading.ProductID != null && _stockreading.dcmDifference != 0)
                {
                    if (_stockreading.dcmDifference < 0) // Shortage
                    {
                        ShortageDTL _newShortageDtl = new ShortageDTL();
                        _newShortageDtl.FK_ShortageHDRID = entShortageHDR.id;
                        _newShortageDtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                        _newShortageDtl.LocationID = GlobalFunctions.LoginLocationID;
                        _newShortageDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        _newShortageDtl.FK_ProductID = _stockreading.ProductID.ToInt32();
                        _newShortageDtl.FK_BatchID = null;
                        _newShortageDtl.UserType1 = "";
                        _newShortageDtl.UserType2 = "";
                        _newShortageDtl.UserType3 = "";
                        _newShortageDtl.UserType4 = "";
                        int? iBaseUnitID = getBaseUnitID(_newShortageDtl.FK_ProductID.ToInt32());
                        if (iBaseUnitID.ToInt32() != 0)
                        {
                            _newShortageDtl.FK_UnitID = iBaseUnitID;
                        }
                        _newShortageDtl.Qty = _stockreading.dcmDifference * -1;
                        _newShortageDtl.Rate = aniHelper.SelectRateFromProduct(_newShortageDtl, db, ENMVMTTransactionType.Purchase, null);
                        _newShortageDtl.InclusiveRate = _newShortageDtl.Rate;
                        _newShortageDtl.Amount = _newShortageDtl.Rate * _newShortageDtl.Qty;
                        _newShortageDtl.GrossAmount = _newShortageDtl.Amount;
                        if (_newShortageDtl.FK_RateID == 0)
                        {
                            _newShortageDtl.FK_RateID = null;
                        }
                        if (_newShortageDtl.FK_BatchID == 0)
                        {
                            _newShortageDtl.FK_BatchID = null;
                        }
                        entShortageDTLs.Add(_newShortageDtl);
                        db.ShortageDTLs.AddObject(_newShortageDtl);
                        aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Shortage, entShortageHDR, _newShortageDtl);

                    }
                }
            }
            return true;
        }
        private static bool GenerateShortageHDR(int? iDepoID, ref ShortageHDR entShortageHDR, DateTime dtVoucherDate)
        {
            entShortageHDR.VoucherNo = GetSeqNoShortage("", iDepoID.ToInt32());
            entShortageHDR.Sanctioned = true;
            entShortageHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
            entShortageHDR.LocationID = GlobalFunctions.LoginLocationID;
            entShortageHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entShortageHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entShortageHDR.VoucherDate = dtVoucherDate;
            entShortageHDR.Remarks = "";
            entShortageHDR.FK_DepoBranchID = iDepoID;
            entShortageHDR.GrandTotal = 0;
            
            return true;
        }
        private static bool GenerateShortageDTL(int ProductID, decimal dcmDifference, ref atACCContextEntities db, ref ShortageHDR entShortageHDR, ref List<ShortageDTL> entShortageDTLs)
        {
            ANIHelper aniHelper = new ANIHelper();
            if (ProductID != 0 && dcmDifference < 0) // Shortage
            {
                ShortageDTL _newShortageDtl = new ShortageDTL();
                _newShortageDtl.FK_ShortageHDRID = entShortageHDR.id;
                _newShortageDtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                _newShortageDtl.LocationID = GlobalFunctions.LoginLocationID;
                _newShortageDtl.LoginUserID = GlobalFunctions.LoginUserID;
                _newShortageDtl.FK_ProductID = ProductID.ToInt32();
                _newShortageDtl.FK_BatchID = null;
                int? iBaseUnitID = getBaseUnitID(_newShortageDtl.FK_ProductID.ToInt32());
                if (iBaseUnitID.ToInt32() != 0)
                {
                    _newShortageDtl.FK_UnitID = iBaseUnitID;
                }
                _newShortageDtl.Qty = dcmDifference * -1;
                _newShortageDtl.Rate = aniHelper.SelectRateFromProduct(_newShortageDtl, db, ENMVMTTransactionType.Purchase, null);
                _newShortageDtl.InclusiveRate = _newShortageDtl.Rate;
                _newShortageDtl.Amount = _newShortageDtl.Rate * _newShortageDtl.Qty;
                _newShortageDtl.GrossAmount = _newShortageDtl.Amount;
                if (_newShortageDtl.FK_RateID == 0)
                {
                    _newShortageDtl.FK_RateID = null;
                }
                if (_newShortageDtl.FK_BatchID == 0)
                {
                    _newShortageDtl.FK_BatchID = null;
                }
                entShortageDTLs.Add(_newShortageDtl);
                
            }
            return true;
        }
        private static bool AddShortageToProductRates(ref atACCContextEntities db, ref ShortageHDR entShortageHDR, ref List<ShortageDTL> entShortageDTLs)
        {
            ANIHelper aniHelper = new ANIHelper();
            #region Add Shortage
            int i = 1;
            foreach (ShortageDTL shortageDtl in entShortageDTLs)
            {
                if (shortageDtl.FK_ProductID != null)
                {
                    IInventoryDTL2 inventoryDtl = (IInventoryDTL2)shortageDtl;
                    entShortageHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
                    aniHelper.CreateNewBarcode(i++, ref db, entShortageHDR, inventoryDtl, ENMVMTTransactionType.Shortage);
                }
            }
            #endregion
            return true;
        }
        #endregion
        #region StockAdjustment
        private static int GetMaxVno()
        {
            atACCContextEntities db1 = atContext.CreateContext();
            List<string> _vouchers = db1.StockUpdationHDRs.Select(x => x.VoucherNo).ToList();
            if (_vouchers.Count > 0)
            {
                return _vouchers.Max(x => x.ToInt32()) + 1;
            }
            else
            {
                return 1;
            }
        }
        private static decimal getCFFromUnit(int iproductID, string sUnit)
        {
            atACCContextEntities db1 = atContext.CreateContext();
            var result = db1.ProductUnits.Where(x => x.FK_ProductID == iproductID && x.Name == sUnit).Select(x => x.CF).FirstOrDefault();
            return (result.ToDecimal() == 0 ? 1 : result.ToDecimal());
        }
        private static int? getBaseUnitID(int iproductID)
        {
            atACCContextEntities db1 = atContext.CreateContext();
            var result = db1.ProductUnits.Where(x => x.FK_ProductID == iproductID && x.isBaseUnit == 1).Select(x => x.id).FirstOrDefault();
            return result;
        }
        private static bool SaveStockAdjustment(StockReading _stockReading)
        {
            if (_stockReading.ProductID == null || _stockReading.ProductID.Trim() == "") { return false; }
            int? iDepoId = getDepoIDFromName(_stockReading.Location);
            if (iDepoId == null)
            {
                return false;
            }
            ANIHelper anihelper = new ANIHelper();
            _stockReading.iDepoID = iDepoId;
            _stockReading.ActualStock = anihelper.GetStock(_stockReading.ProductID.ToInt32(), _stockReading.iDepoID.ToInt32());
            decimal dcmCF = 0;
            if (_stockReading.Unit.Trim() != "")
            {
                dcmCF = getCFFromUnit(_stockReading.ProductID.ToInt32(), _stockReading.Unit);
            }
            else
            {
                dcmCF = 1;
            }
            _stockReading.Qty = (_stockReading.Qty.ToDecimal() * dcmCF).ToString();
            _stockReading.dcmDifference = _stockReading.Qty.ToDecimal() - _stockReading.ActualStock;
            if (_stockReading.dcmDifference == 0) { return true; }
            ExcessHDR entExcessHDR = null;
            ShortageHDR entShortageHDR = null;
            List<ExcessDTL> entExcessDTLs = null;
            List<ShortageDTL> entShortageDTLs = null;
            atACCContextEntities db = atContext.CreateContext();
            StockUpdationHDR entStockUpdationHdr;
            entStockUpdationHdr = db.StockUpdationHDRs.Where(x => x.PDTVoucherNo == _stockReading.id).SingleOrDefault();
            if (entStockUpdationHdr != null)
            {
                return false;
            }
            else
            {
                entStockUpdationHdr = new StockUpdationHDR();

            }
            entStockUpdationHdr.VoucherNo = GetMaxVno().ToString();
            entStockUpdationHdr.VoucherDate = DateTime.Now;
            entStockUpdationHdr.LocationID = GlobalFunctions.LoginLocationID;
            entStockUpdationHdr.LoginUserID = GlobalFunctions.LoginUserID;
            entStockUpdationHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entStockUpdationHdr.FK_DepoID = iDepoId.ToInt32();
            entStockUpdationHdr.FK_GroupID = getGroupIDFromProductID(_stockReading.ProductID.ToInt32());
            entStockUpdationHdr.ContextID = (int)EnContextID.ANI_StockAdjustment;
            entStockUpdationHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            GenerateExcess(_stockReading, ref db, ref entExcessHDR, ref entExcessDTLs);
            GenerateShortage(_stockReading, ref db, ref entShortageHDR, ref entShortageDTLs);
            if (entExcessDTLs != null)
            {
                entStockUpdationHdr.FK_ExessID = (entExcessDTLs.Count > 0) ? (int?)entExcessHDR.id : null;
            }
            if (entShortageDTLs != null)
            {
                entStockUpdationHdr.FK_ShortageID = (entShortageDTLs.Count > 0) ? (int?)entShortageHDR.id : null;
            }
            db.StockUpdationHDRs.AddObject(entStockUpdationHdr);
            List<StockUpdationDTL> entStockUpdationDTLs = new List<StockUpdationDTL>();
            StockUpdationDTL _stockdtl = new StockUpdationDTL();
            _stockdtl.FK_ProductID = _stockReading.ProductID.ToInt32();
            _stockdtl.FK_BatchID = null;
            _stockdtl.ActualStock = _stockReading.ActualStock;
            _stockdtl.Difference = _stockReading.dcmDifference;
            _stockdtl.FK_StockUpdationHDRID = entStockUpdationHdr.id;
            _stockdtl.PhysicalStock = _stockReading.Qty.ToDecimal();
            _stockdtl.UserType1 = "";
            _stockdtl.UserType2 = "";

            _stockdtl.UserType3 = "";
            _stockdtl.UserType4 = "";
            _stockdtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
            entStockUpdationDTLs.Add(_stockdtl);
            db.StockUpdationDTLs.AddObject(_stockdtl);
            db.SaveChanges();
            if (entExcessHDR != null)
            {
                AddExcessToProductRates(ref db, ref entExcessHDR, ref entExcessDTLs);
            }
            if (entShortageHDR != null)
            {
                AddShortageToProductRates(ref db, ref entShortageHDR, ref entShortageDTLs);
            }
            db.SaveChanges();
            return true;
        }


        #endregion
        #region PDT Opening Stock
        private static string GetSeqNoOpeningStock()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.OpeningStock, 0, 0, "");
        }
        private static int? getBatchIDFromName(atACCContextEntities db, string sBatchName, int iProductID)
        {
            ProductBatch pbatch = db.ProductBatches.Where(x => x.BatchName == sBatchName && x.FK_ProductID == iProductID).FirstOrDefault();
            if (pbatch != null)
            {
                return pbatch.id;
            }
            else
            {
                return null;
            }
        }
        private static int? getUnitIDFromName(atACCContextEntities db, string sUnit, int iProductID)
        {
            if (db == null)
            {
                SqlHelper sqlHelper = new SqlHelper();
                int? iUnitID = sqlHelper.ExecuteScalar("select id from TB_ADM_ProductUnits where FK_ProductID = " + iProductID + " and Name = '" + sUnit + "'").ToInt32();
                return iUnitID == 0 ? null : iUnitID;
            }
            else
            {
                ProductUnit punit = db.ProductUnits.Where(x => x.Name == sUnit && x.FK_ProductID == iProductID).FirstOrDefault();
                if (punit != null)
                {
                    return punit.id;
                }
                else
                {
                    return null;
                }
            }
        }
        private static int? getMultiRateIDFromName(atACCContextEntities db, string sRateName)
        {
            MultiRate prate = db.MultiRates.Where(x => x.RateName == sRateName).FirstOrDefault();
            if (prate != null)
            {
                return prate.id;
            }
            else
            {
                return null;
            }
        }
        public static void fnCreatePDTOpeningStocks(ReadingsView frm,  DateTime dtVoucherDate, int iCurrentDepo)
        {
            try
            {
                frm.Cursor = Cursors.WaitCursor;
                frm.pbar.Visible = frm.lblstatus.Visible = true;
                SqlHelper sqlHelper = new SqlHelper();
                ANIHelper aniHelper = new ANIHelper();

                {
                    string sql = " SELECT [FK_DepoID],[FK_ProductID],[FK_BatchID],[FK_UnitID],Min([Rate]) Rate,Sum([Qty]) Qty,Sum(Amount) Amount  " +
                        " FROM [TB_ANI_PDTOpeningStock] where OpeningStockVoucherNo = ''  and ("+ iCurrentDepo + " = 0 or "+ iCurrentDepo + " = FK_DepoID) " +
                        "group by [FK_DepoID],[FK_ProductID],[FK_BatchID],[FK_UnitID] ";
                    dtExOpeningStock = sqlHelper.FillData(sql);
                    int iProductid;
                    int? iBatchID, iUnitID, iMultiRateID;
                    string sBatchName, sUnitName, sMultiRateName;
                    List<string> Depos = dtExOpeningStock.AsEnumerable().Select(x => x["FK_DepoID"].ToString()).Distinct().ToList();
                    foreach (string depo in Depos)
                    {
                        List<DataRow> entCurrentOpeningStocks = dtExOpeningStock.AsEnumerable().Where(x => x["FK_DepoID"].ToString() == depo).ToList();
                        double i = 0;
                        double dcCount = entCurrentOpeningStocks.Count;
                        frm.pbar.Minimum = 0;
                        frm.pbar.Maximum = dcCount.ToInt32();
                        frm.pbar.Visible = true;
                        atACCContextEntities db = atContext.CreateContext();
                        int? iDepoID = Convert.ToInt32(depo);
                        if (iDepoID == null || iDepoID == 0) { continue; }
                        string sVocherNo = GetSeqNoOpeningStock();
                        _openingStockHdr = new OpeningStockHDR();
                        _openingStockHdr.VoucherNo = sVocherNo;
                        _openingStockHdr.FK_DepoBranchID = iDepoID;
                        _openingStockHdr.VoucherDate = dtVoucherDate;
                        _openingStockHdr.Remarks = "PDT";
                        _openingStockHdr.LocationID = GlobalFunctions.LoginLocationID;
                        _openingStockHdr.LoginUserID = GlobalFunctions.LoginUserID;
                        _openingStockHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                        #region Voucher Posting
                        _openingStockHdr.Sanctioned = true;
                        PostVoucher(ref db, dtVoucherDate);
                        _openingStockHdr.FK_VoucherHdrID = entVoucherHdr.id;
                        #endregion
                        db.OpeningStockHDRs.AddObject(_openingStockHdr);
                        List<OpeningStockDTL> entOpeningStockDTL = new List<OpeningStockDTL>();
                        foreach (DataRow drow in entCurrentOpeningStocks)
                        {
                            if (drow["FK_ProductID"].ToString() == "") { continue; }
                            if (drow["Qty"].ToString() == "") { continue; }

                            iProductid = drow["FK_ProductID"].ToInt32();
                            if (iProductid == 0) { continue; }

                            iBatchID = null;
                            iUnitID = drow["FK_UnitID"] == DBNull.Value ? null : (int?)drow["FK_UnitID"].ToInt32();
                            iMultiRateID = null;
                            OpeningStockDTL openingDtl = new OpeningStockDTL();
                            openingDtl.FK_OpeningStockHDRID = _openingStockHdr.id;
                            openingDtl.FK_ProductID = iProductid;
                            openingDtl.FK_BatchID = iBatchID;
                            openingDtl.FK_RateID = iMultiRateID;
                            openingDtl.FK_UnitID = iUnitID;

                            openingDtl.Qty = drow["Qty"].ToString().ToDecimal();
                            openingDtl.Rate = drow["Rate"].ToString().ToDecimal();
                            openingDtl.Amount = drow["Amount"].ToString().ToDecimal();
                            openingDtl.GrossAmount = openingDtl.Amount;
                            entOpeningStockDTL.Add(openingDtl);
                            db.OpeningStockDTLs.AddObject(openingDtl);
                            aniHelper.SaveInventory(ref db, ENMVMTTransactionType.OpeningStock, _openingStockHdr, openingDtl);

                            List<PDTOpeningStock> OSs = db.PDTOpeningStocks.Where(x => x.OpeningStockVoucherNo == "" && x.FK_DepoID == iDepoID).ToList();
                            foreach (PDTOpeningStock stock in OSs)
                            {
                                stock.OpeningStockVoucherNo = _openingStockHdr.VoucherNo;
                            }

                            i++;
                            frm.lblstatus.Text = Math.Round((i / dcCount) * 100.00, 0).ToString() + "%";
                            frm.pbar.Value = (i).ToInt32();
                        }

                        db.SaveChanges();
                        #region Add To Product Rates
                        db = atContext.CreateContext();
                        frm.pbar.Minimum = 0;
                        frm.pbar.Maximum = entOpeningStockDTL.Count;
                        frm.pbar.Value = 1;
                        double dblLength = entOpeningStockDTL.Count;
                        int iCounter = 0;
                        foreach (OpeningStockDTL openingStockdtl in entOpeningStockDTL)
                        {
                            if (openingStockdtl.FK_ProductID != null)
                            {
                                IInventoryDTL2 inventoryDtl = (IInventoryDTL2)openingStockdtl;
                                _openingStockHdr.ContextID = (int)EnContextID.ADM_ImportView;
                                aniHelper.CreateNewBarcode(iCounter + 1, ref db, _openingStockHdr, inventoryDtl, ENMVMTTransactionType.OpeningStock);
                            }
                            iCounter++;
                            frm.lblstatus.Text = Math.Round((iCounter / dcCount) * 100.00, 0).ToString() + "%";
                            frm.pbar.Value = (iCounter).ToInt32();
                        }
                        db.SaveChanges();
                        #endregion

                    }
                }
                frm.Cursor = Cursors.Arrow;
                frm.pbar.Visible = frm.lblstatus.Visible = false;
                atMessageBox.Show("Opening Stock Created");

            }
            catch (Exception ex)
            {
                frm.Cursor = Cursors.Arrow;
                frm.pbar.Visible = frm.lblstatus.Visible = false;
                ExceptionManager.Process(ex);
            }
        }
        #region AccountPosting
        private static void PostVoucher(ref atACCContextEntities db, DateTime dtVoucherDate)
        {
            ANIHelper anihelper = new ANIHelper();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            decimal dcmGrandTotal = dtExOpeningStock.AsEnumerable()
                .Where(x => x["FK_ProductID"].ToString() != "")
                .Sum(x => x["Qty"].ToString().ToDecimal() * x["Rate"].ToString().ToDecimal());
            // VoucherHdr Entry
            anihelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ADM_ImportView, "", dtVoucherDate
                , GlobalFunctions.CompanyCurrencyID, dcmGrandTotal, _openingStockHdr.VoucherNo, "OS");
            anihelper.AddVoucherDtl(entVoucherDtls, 0, GlobalFunctions.accOpeningStock, "Opening Stock", 1, (dcmGrandTotal), dcmGrandTotal, "", "");
            anihelper.PostVoucher(true, entVoucherHdr, entVoucherDtls, ref db, true, null);

        }
        #endregion
        private static bool SavePDTOpeningStock(StockReading _stockReading)
        {
            if (_stockReading.ProductID == null || _stockReading.ProductID.Trim() == "") { return false; }
            int? iDepoId = getDepoIDFromName(_stockReading.Location);
            if (iDepoId == null)
            {
                return false;
            }
            SqlHelper sqlhelper = new SqlHelper();
            ANIHelper aNIHelper = new ANIHelper();

            if (sqlhelper.ExecuteScalar("select count(*) from TB_ANI_PDTOpeningStock where PDTVoucherNo ='" + _stockReading.id + "'").ToInt32() > 0) return false;

            int? iProductID = _stockReading.ProductID.ToInt32();
            int? iUnitID = getUnitIDFromName(null, _stockReading.Unit, _stockReading.ProductID.ToInt32());
            ProductRates pRate = aNIHelper.SelectRateFromProduct(iProductID, null, null, iUnitID).FirstOrDefault();
            if (pRate == null) pRate = new ProductRates() { PurchaseRate = 0 };
            string sql = @"INSERT INTO [dbo].[TB_ANI_PDTOpeningStock]
                           ([CreatedDate]
                           ,[PDTVoucherNo]
                           ,[OpeningStockVoucherNo]
                           ,[FK_DepoID]
                           ,[FK_ProductID]
                           ,[FK_BatchID]
                           ,[FK_UnitID]
                           ,[Rate]
                           ,[Qty]
                           ,[Amount])
                     VALUES
                           (getdate()
                           ," + _stockReading.id + @"
                           ,''
                           ," + iDepoId + @"
                           ," + iProductID + @"
                           ,NULL
                           ," + (iUnitID == null ? "NULL" : iUnitID.ToString()) + @"
                           ," + pRate.PurchaseRate + @"
                           ," + _stockReading.Qty.ToDecimal() + @"
                           ," + (_stockReading.Qty.ToDecimal() * pRate.PurchaseRate) + ")";
            sqlhelper.ExecuteNonQuery(sql);
            return true;
        }
        #endregion
        #region PDT StockAdjustment
        private static bool SavePDTStockAdjustment(StockReading _stockReading)
        {
            if (_stockReading.ProductID == null || _stockReading.ProductID.Trim() == "") { return false; }
            int? iDepoId = getDepoIDFromName(_stockReading.Location);
            if (iDepoId == null)
            {
                return false;
            }

            SqlHelper sqlhelper = new SqlHelper();
            ANIHelper aNIHelper = new ANIHelper();

            if (sqlhelper.ExecuteScalar("select count(*) from TB_ANI_PDTStockUpdation where PDTVoucherNo ='" + _stockReading.id + "'").ToInt32() > 0) return false;
            
            int? iProductID = _stockReading.ProductID.ToInt32();
            int? iUnitID = getUnitIDFromName(null, _stockReading.Unit, _stockReading.ProductID.ToInt32());
            ProductRates pRate = aNIHelper.SelectRateFromProduct(iProductID, null, null, iUnitID).FirstOrDefault();
            if (pRate == null) pRate = new ProductRates() { PurchaseRate = 0 };
            string sql = @"INSERT INTO [dbo].[TB_ANI_PDTStockUpdation]
                           ([CreatedDate]
                           ,[PDTVoucherNo]
                           ,[StockUpdationVoucherNo]
                           ,[FK_DepoID]
                           ,[FK_ProductID]
                           ,[FK_BatchID]
                           ,[FK_UnitID]
                           ,[Rate]
                           ,[Qty]
                           ,[Amount])
                     VALUES
                           (getdate()
                           ,"+ _stockReading.id + @"
                           ,''
                           ," + iDepoId + @"
                           ," + iProductID + @"
                           ,NULL
                           ," + (iUnitID == null ? "NULL" : iUnitID.ToString()) + @"
                           ," + pRate.PurchaseRate + @"
                           ," + _stockReading.Qty.ToDecimal() + @"
                           ," + (_stockReading.Qty.ToDecimal() * pRate.PurchaseRate) + ")";
            sqlhelper.ExecuteNonQuery(sql);
            return true;
        }
        public static void fnCreatePDTStockUpdation(ReadingsView frm, DateTime dtVoucherDate, int iCurrentDepo, bool blnSetRemainZero)
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                ANIHelper aniHelper = new ANIHelper();

                if (blnSetRemainZero) 
                { 
                    if(atMessageBox.Show("Are you sure to update remaining products stock to zero?",MessageBoxButtons.YesNo) == DialogResult.No)
                    { return; }

                    string sql = "select distinct FK_DepoID from TB_ANI_PDTStockUpdation where StockUpdationVoucherNo = '' and ("+ iCurrentDepo + " = 0 or "+ iCurrentDepo + " = FK_DepoID)";
                    DataTable dtDepos = sqlHelper.FillData(sql);
                    foreach (DataRow dr in dtDepos.Rows)
                    {
                        sql = @"INSERT INTO [dbo].[TB_ANI_PDTStockUpdation]
                               ([CreatedDate]
                               ,[StockUpdationVoucherNo]
                               ,[FK_DepoID]
                               ,[FK_ProductID]
                               ,[Rate]
                               ,[Qty]
                               ,[Amount])
                         select
                               '"+ dtVoucherDate.ToString("yyyyMMdd") + @"'
                               ,''
                               ,"+ dr["FK_DepoID"].ToInt32() + @"
                               ,p.id
                               ,0
                               ,0
                               ,0
                               from TB_ADM_Product p 
                                left join TB_ANI_PDTStockUpdation pdt on p.id = pdt.FK_ProductID and pdt.StockUpdationVoucherNo = '' and pdt.FK_DepoID = " + dr["FK_DepoID"].ToInt32() + @"
                                where pdt.id is null";
                        sqlHelper.ExecuteNonQuery(sql);
                        
                    }

                }
                frm.Cursor = Cursors.WaitCursor;
                frm.pbar.Visible = frm.lblstatus.Visible = true;
                

                {
                    string sql = " SELECT [FK_DepoID],[FK_ProductID],[FK_BatchID],[FK_UnitID],Min([Rate]) Rate,Sum([Qty]) Qty,Sum(Amount) Amount  FROM [TB_ANI_PDTStockUpdation] " +
                        " where StockUpdationVoucherNo = ''  and ("+ iCurrentDepo + " = 0 or "+ iCurrentDepo + " = FK_DepoID)" +
                        " group by [FK_DepoID],[FK_ProductID],[FK_BatchID],[FK_UnitID] ";
                    dtExOpeningStock = sqlHelper.FillData(sql);
                    int iProductid;
                    decimal dcmDifference, dcmActualStock, dcmQty, dcmCF;
                    List<string> Depos = dtExOpeningStock.AsEnumerable().Select(x => x["FK_DepoID"].ToString()).Distinct().ToList();
                    foreach (string depo in Depos)
                    {
                        List<DataRow> entCurrentStockUpdations = dtExOpeningStock.AsEnumerable().Where(x => x["FK_DepoID"].ToString() == depo).ToList();
                        double i = 0;
                        double dcCount = entCurrentStockUpdations.Count;
                        frm.pbar.Minimum = 0;
                        frm.pbar.Maximum = dcCount.ToInt32();
                        frm.pbar.Visible = true;

                        atACCContextEntities db = atContext.CreateContext();
                        int? iDepoID = Convert.ToInt32(depo);
                        if (iDepoID == null || iDepoID == 0) { atMessageBox.Show("Invalid Depo " + depo); continue; }


                        StockUpdationHDR entStockUpdationHdr = new StockUpdationHDR();
                        List<StockUpdationDTL> entStockUpdationDTLs = new List<StockUpdationDTL>();
                        List<ExcessDTL> entExcessDTLs = new List<ExcessDTL>();
                        List<ShortageDTL> entShortageDTLs = new List<ShortageDTL>();
                        ExcessHDR entExcessHDR = new ExcessHDR();
                        ShortageHDR entShortageHDR = new ShortageHDR();

                        entStockUpdationHdr.VoucherNo = GetMaxVno().ToString();
                        entStockUpdationHdr.VoucherDate = dtVoucherDate;
                        entStockUpdationHdr.LocationID = GlobalFunctions.LoginLocationID;
                        entStockUpdationHdr.LoginUserID = GlobalFunctions.LoginUserID;
                        entStockUpdationHdr.LocationID = GlobalFunctions.CurrentFiscalPeriodID;
                        entStockUpdationHdr.FK_DepoID = iDepoID;
                        entStockUpdationHdr.FK_GroupID = null;
                        entStockUpdationHdr.ContextID = (int)EnContextID.ANI_StockAdjustment;
                        entStockUpdationHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;

                        GenerateExcessHDR(iDepoID, ref entExcessHDR, dtVoucherDate);
                        GenerateShortageHDR(iDepoID, ref entShortageHDR, dtVoucherDate);

                        foreach (DataRow drow in entCurrentStockUpdations)
                        {
                            i++;
                            frm.lblstatus.Text = Math.Round((i / dcCount) * 100.00, 0).ToString() + "%";
                            frm.pbar.Value = (i).ToInt32();
                            frm.pbar.Refresh();
                            frm.lblstatus.Refresh();

                            if (drow["FK_ProductID"].ToString() == "") { atMessageBox.Show("Invalid ProductID at row " + i); continue; }
                            if (drow["Qty"].ToString() == "") { atMessageBox.Show("Invalid Qty at row " + i); continue; }
                            iProductid = drow["FK_ProductID"].ToInt32();
                            if (iProductid == 0) { atMessageBox.Show("Invalid ProductID at row " + i); continue; }

                            if (drow["FK_ProductID"].ToInt32() != 0 && drow["FK_UnitID"].ToInt32() != 0)
                            {
                                dcmCF = aniHelper.GetUnitCF(db, iProductid, drow["FK_UnitID"].ToInt32());
                            }
                            else
                            {
                                dcmCF = 1;
                            }
                            dcmQty = drow["Qty"].ToString().ToDecimal() * dcmCF;
                            dcmActualStock = sqlHelper.ExecuteScalar
                                (@"select sum(isnull(Stock,0)) as Stock 
                                    from TB_ANI_Inventory 
                                    where FK_ProductID = "+ iProductid + " and FK_DepoID = "+ iDepoID + " and convert(date,InvDate) <='"+ dtVoucherDate.ToString("yyyyMMdd") +"'").ToDecimal();
                            dcmDifference = dcmQty - dcmActualStock;
                            if (dcmDifference == 0) { continue; };

                            GenerateExcessDTL(iProductid, dcmDifference, ref db, ref entExcessHDR, ref entExcessDTLs);
                            GenerateShortageDTL(iProductid, dcmDifference, ref db, ref entShortageHDR, ref entShortageDTLs);

                            StockUpdationDTL _stockdtl = new StockUpdationDTL();
                            _stockdtl.FK_ProductID = iProductid;
                            _stockdtl.FK_BatchID = null;
                            _stockdtl.ActualStock = dcmActualStock;
                            _stockdtl.Difference = dcmDifference;
                            _stockdtl.FK_StockUpdationHDRID = entStockUpdationHdr.id;
                            _stockdtl.PhysicalStock = dcmQty;
                            _stockdtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                            entStockUpdationDTLs.Add(_stockdtl);
                            


                            

                            
                        }

                        
                        
                        
                        if (entExcessDTLs.Count > 0)
                        {
                            db.ExcessHDRs.AddObject(entExcessHDR);
                            entStockUpdationHdr.FK_ExessID = entExcessHDR.id;
                            foreach (ExcessDTL _newExessDtl in entExcessDTLs)
                            {
                                _newExessDtl.FK_ExcessHDRID = entExcessHDR.id;
                                db.ExcessDTLs.AddObject(_newExessDtl);
                                aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Excess, entExcessHDR, _newExessDtl);
                            }
                        }
                        if (entShortageDTLs.Count > 0)
                        {
                            db.ShortageHDRs.AddObject(entShortageHDR);
                            entStockUpdationHdr.FK_ShortageID = entShortageHDR.id;
                            foreach (ShortageDTL _newShortageDtl in entShortageDTLs)
                            {
                                _newShortageDtl.FK_ShortageHDRID = entShortageHDR.id;
                                db.ShortageDTLs.AddObject(_newShortageDtl);
                                aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Shortage, entShortageHDR, _newShortageDtl);
                            }
                        }

                        db.StockUpdationHDRs.AddObject(entStockUpdationHdr);
                        foreach (StockUpdationDTL _stockdtl in entStockUpdationDTLs)
                        {
                            _stockdtl.FK_StockUpdationHDRID = entStockUpdationHdr.id;
                            db.StockUpdationDTLs.AddObject(_stockdtl);
                        }

                        List<PDTStockUpdation> OSs = db.PDTStockUpdations.Where(x => x.StockUpdationVoucherNo == "" && x.FK_DepoID == iDepoID).ToList();
                        foreach (PDTStockUpdation stock in OSs)
                        {
                            stock.StockUpdationVoucherNo = entStockUpdationHdr.VoucherNo;
                        }

                        db.SaveChanges();
                        #region Add To Product Rates
                        db = atContext.CreateContext();
                        if (entExcessDTLs.Count > 0)
                        {
                            AddExcessToProductRates(ref db, ref entExcessHDR, ref entExcessDTLs);
                        }
                        if (entShortageDTLs.Count > 0)
                        {
                            AddShortageToProductRates(ref db, ref entShortageHDR, ref entShortageDTLs);
                        }
                        db.SaveChanges();
                        #endregion

                    }
                }
                frm.Cursor = Cursors.Arrow;
                frm.pbar.Visible = frm.lblstatus.Visible = false;
                atMessageBox.Show("Stock Adjustment Created");

            }
            catch (Exception ex)
            {
                frm.Cursor = Cursors.Arrow;
                frm.pbar.Visible = frm.lblstatus.Visible = false;
                ExceptionManager.Process(ex);
            }
        }
        #endregion
    }
}
