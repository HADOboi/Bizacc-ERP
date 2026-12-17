using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACC.Common;
using atACC.Common.Classes;
using System.Data.SqlClient;
using atACC.CommonExtensions;
using atACCORM;
using System.Data.SqlClient;
using System.Data;

namespace atACC.Common
{
    public class SerialHelper
    {
        public static void isDuplicateSerialNumberInCurrentVoucher(List<GridData> invList,ENMVMTTransactionType _transType)
        {
            string sErrorMsg = "";
            List<SerialList> _serialNumbers = new List<SerialList>();
            atACCContextEntities db = atContext.CreateContext();
            bool isNonInventory = _transType == ENMVMTTransactionType.SalesEstimation ||
                _transType == ENMVMTTransactionType.SalesOrder ||
                _transType == ENMVMTTransactionType.PurchaseEstimation ||
                _transType == ENMVMTTransactionType.PurchaseOrder;                

            foreach (GridData _serClass in invList)
            {
                if (_serClass.FK_ProductID != null)
                {
                    if (_serClass.FQty == null)
                    { _serClass.FQty = 0; }

                    bool? blnIsSerialized=db.Products.Where(x => x.id == _serClass.FK_ProductID).Select(x=>x.Serialized).SingleOrDefault();
                    if (blnIsSerialized == null) { continue; }
                    if (blnIsSerialized == false) { continue; }
                    if (_serClass.SerialNumbers == null && isNonInventory) { continue; }
                    if (_serClass.SerialNumbers == "" && isNonInventory) { continue; }
                    if (_serClass.SerialNumbers == null) 
                    {
                        throw new Exception("Must enter serial numbers for serialized products!");
                    }
                    if (_serClass.SerialNumbers == "")
                    {
                        throw new Exception("Must enter serial numbers for serialized products!");
                    }
                    if(_serClass.Qty==null)
                    {
                        throw new Exception("Must enter qty for serialized products!");
                    }
                    if (_serClass.Qty.ToDecimal() + _serClass.FQty.ToDecimal() == 0)
                    {
                        throw new Exception("Qty can't be zero for serialized products!");
                    }
                    var srows = _serClass.SerialNumbers.Split('|');
                    
                    if (srows.Length != _serClass.Qty + _serClass.FQty)
                    {
                        throw new Exception("Serial number count and qty must be equal!");
                    }
                    foreach (string row in srows)
                    {
                        var scolumns = row.Split(',');
                        if (scolumns.Length > 0)
                        {
                            if(scolumns[0].Trim()==scolumns[1].Trim())
                            {
                                throw new Exception(" Primary " + scolumns[0] + " and secondary serial number " + scolumns[1] + " must be different ");
                            }
                            if (scolumns[0] != "")
                            {
                                SerialList lst = new SerialList();
                                lst.ProductName = _serClass.ProductName;
                                lst.SerialNumber = scolumns[0];
                                _serialNumbers.Add(lst);

                            }
                            if (scolumns[1] != "")
                            {
                                SerialList lst = new SerialList();
                                lst.ProductName = _serClass.ProductName;
                                lst.SerialNumber = scolumns[1];
                                _serialNumbers.Add(lst);
                            }
                         //   fnValidateSerialNumberSingle(scolumns[0], scolumns[1], _transType, _serClass.TransactionID, _serClass.TransactionDTLID, _serClass.FK_ProductID);
                        }
                    }
                }
            }
            var duplicateKeys = _serialNumbers.GroupBy(x => x.SerialNumber)
                        .Where(group => group.Count() > 1)
                        .Select(group => group.Key);
           
            if(duplicateKeys.Any())
            {
                foreach(var _slist in duplicateKeys)
                {
                    SerialList sr=_serialNumbers.Where(x => x.SerialNumber == _slist).FirstOrDefault();
                    if (sr != null)
                    {
                        sErrorMsg += " Product Name " + sr.ProductName + " Serial Number " + sr.SerialNumber + "\n";
                    }
                }
            }
            if(sErrorMsg.Trim()!="")
            {
                throw new Exception(" Duplicate serial number in current transaction " + sErrorMsg);
            }

        }
        public static bool isSerialNoBarcode(string sBarcode,ENMVMTTransactionType _transType,out string serialstring,out int? iproductID)
        {
            serialstring = "";
            string slno1, slno2;
            slno1 = "";slno2 = "";
            iproductID = null;
            if (GlobalFunctions.blnSerialNumberBarcodeReading == false)
            {
                return false;
            }
            bool blnReturn = false;
            iproductID = getProductIDFromSerialNumber1(sBarcode);
            if(iproductID==null)
            {
                if (GlobalFunctions.blnAlternateSerialNumber)
                {
                    iproductID = getProductIDFromSerialNumber2(sBarcode);
                    if (iproductID != null)
                    {
                        slno2 = sBarcode;
                        slno1 = getFirstSerialNumberFromSecond(slno2);
                        serialstring = slno1 + "," + slno2;
                        blnReturn= true;
                    }
                    else
                    {
                        blnReturn= false;
                    }
                }
                else
                {
                    blnReturn= false;
                }
            }
            else
            {
                slno1 = sBarcode;
                if (GlobalFunctions.blnAlternateSerialNumber)
                {
                    slno2 = getSecondSerialNumberFromFirst(slno1);
                }
                serialstring = slno1 + "," + slno2;
                blnReturn= true;
            }
            if(blnReturn)
            {
                try
                {
                    SerialHelper.fnValidateSerialNumberSingle(slno1, slno2, _transType, 0, 0, iproductID);
                }
                catch(Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                    blnReturn = false;
                }
            }
            return blnReturn;
        }
        public static int? getProductIDFromSerialNumber1(string slno1)
        {
            SqlHelper _sqlhelper = new SqlHelper();
            string sql = "select Top 1 FK_ProductID from TB_ANI_SerialTracking where SerialNo1='" + slno1 + "'";
            string sresult= _sqlhelper.ExecuteScalar(sql);
            if(sresult!="")
            {
                return sresult.ToInt32();
            }
            else
            {
                return null;
            }
        }
        public static int? getProductIDFromSerialNumber2(string slno2)
        {
            SqlHelper _sqlhelper = new SqlHelper();
            string sql = "select Top 1 FK_ProductID from TB_ANI_SerialTracking where SerialNo2='" + slno2 + "'";
            string sresult = _sqlhelper.ExecuteScalar(sql);
            if (sresult != "")
            {
                return sresult.ToInt32();
            }
            else
            {
                return null;
            }
        }
        public static void fnValidateSerialNumberSingle(string serialNumber1,string serialNumber2, ENMVMTTransactionType transType, int iTransactionID,int iTransactionDTLID,int? iProductID)
        {
            if(serialNumber1==serialNumber2)
            {
                new Exception("Serial Number must be unique!");
            }
            string sql = "";
            string s11, s21, s12, s22;
            s11 = "";s12 = "";s21 = "";s22 = "";
            SqlHelper _sqlHelper = new SqlHelper();
            #region Checking for pair matching
            sql = "select top 1 concat(SerialNo1,SerialNo2) slnpair from TB_ANI_SerialTracking where SerialNo1='" + serialNumber1 + "'";
            s11= _sqlHelper.ExecuteScalar(sql);
            sql = "select top 1 concat(SerialNo1,SerialNo2) slnpair from TB_ANI_SerialTracking where SerialNo2='" + serialNumber1 + "'";
            s21 = _sqlHelper.ExecuteScalar(sql);
            if (serialNumber2 != "")
            {
                sql = "select top 1 concat(SerialNo1,SerialNo2) slnpair from TB_ANI_SerialTracking where SerialNo1='" + serialNumber2 + "'";
                s12 = _sqlHelper.ExecuteScalar(sql);
                sql = "select top 1 concat(SerialNo1,SerialNo2) slnpair from TB_ANI_SerialTracking where SerialNo2='" + serialNumber2 + "'";
                s22 = _sqlHelper.ExecuteScalar(sql);
            }
            string sResult = s11 + s21 + s12 + s22;
            if(sResult!="")
            {
                if(s11!="")
                {
                    int? SerialProductID= getProductIDFromSerialNumber1(serialNumber1);
                    if(SerialProductID != iProductID)
                    {
                        atACCContextEntities db1 = atContext.CreateContext();
                        var _product = db1.Products.Where(x => x.id == SerialProductID).Select(x => new
                        {
                            ProductName = x.Name,
                        }).SingleOrDefault();
                        if (_product != null)
                        {
                            throw new Exception("Serial number not matching with the selected product! The matching product is " + _product.ProductName);
                        }
                    }
                    string sno2 = getSecondSerialNumberFromFirst(serialNumber1);
                    if (sno2 != "" && sno2 != serialNumber2)
                    {
                        throw new Exception("Primary and secondary serial number pairs are not matching! " + sno2);
                    }
                }
                if(s12!="")
                {
                    throw new Exception("Primary and secondary serial number pairs are not matching! " + serialNumber2);
                }
                if(s21!="")
                {
                    int? SerialProductID = getProductIDFromSerialNumber2(serialNumber1);
                    if (SerialProductID != iProductID)
                    {
                        atACCContextEntities db1 = atContext.CreateContext();
                        var _product = db1.Products.Where(x => x.id == SerialProductID).Select(x => new
                        {
                            ProductName = x.Name,
                        }).SingleOrDefault();
                        if (_product != null)
                        {
                            throw new Exception("Serial Number Product Not matching on previous records! Product Name " + _product.ProductName);
                        }
                    }
                    throw new Exception("Primary and secondary serial number pairs are not matching! " + serialNumber1);
                }
                if(s22!="")
                {
                    int? SerialProductID = getProductIDFromSerialNumber2(serialNumber2);
                    if (SerialProductID != iProductID)
                    {
                        atACCContextEntities db1 = atContext.CreateContext();
                        var _product = db1.Products.Where(x => x.id == SerialProductID).Select(x => new
                        {
                            ProductName = x.Name,
                        }).SingleOrDefault();
                        if (_product != null)
                        {
                            throw new Exception("Serial Number Product Not matching on previous records! Product Name " + _product.ProductName);
                        }
                    }
                    string sno1 = getFirstSerialNumberFromSecond(serialNumber2);
                    if (sno1 != "" && sno1 != serialNumber1)
                    {
                        throw new Exception("Primary and secondary serial number pairs are not matching! " + sno1);
                    }

                }
            }
            #endregion
            bool isExist = false;
            string sValue1 = "";
            string sValue2 = "";
            string sexclude = ((int)transType).ToString() + iTransactionID.ToString() + iTransactionDTLID;
            sql = @"select sum(isnull(Input,0)) from TB_ANI_SerialTracking where 
            CONCAT(FK_TransactionTypeID,FK_TransactionID,FK_TransactionDTLID)!='" + sexclude + "'";
            sql += " and  SerialNo1='" + serialNumber1 + "'" ;
            sValue1= _sqlHelper.ExecuteScalar(sql);
            sql = @"select sum(isnull(Input,0)) from TB_ANI_SerialTracking where 
            CONCAT(FK_TransactionTypeID,FK_TransactionID,FK_TransactionDTLID)!='" + sexclude + "'";
            sql += " and  SerialNo2='" + serialNumber1 + "'";
            sValue2 = _sqlHelper.ExecuteScalar(sql);
            isExist = (sValue1 == "1" || sValue2 == "1");
            int? iInput = 1;
            switch (transType)
            {
                case ENMVMTTransactionType.OpeningStock:
                    iInput = 1;
                    break;
                case ENMVMTTransactionType.Purchase:
                    iInput = 1;
                    break;
                case ENMVMTTransactionType.Excess:
                    iInput = 1;
                    break;
                case ENMVMTTransactionType.StockReceive:
                    iInput = 1;
                    break;
                case ENMVMTTransactionType.MaterialReceipt:
                    iInput = 1;
                    break;
                case ENMVMTTransactionType.SalesReturn:
                    iInput = 1;
                    break;
                case ENMVMTTransactionType.POS:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.Sales:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.CounterSales:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.FloorSales:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.Shortage:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.Damage:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.StockTransfer:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.DeliveryNote:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.PurchaseReturn:
                    iInput = -1;
                    break;
                case ENMVMTTransactionType.PurchaseEstimation:
                    iInput = null;
                    break;
                case ENMVMTTransactionType.PurchaseOrder:
                    iInput = null;
                    break;
                case ENMVMTTransactionType.SalesEstimation:
                    iInput = null;
                    break;
                case ENMVMTTransactionType.SalesOrder:
                    iInput = null;
                    break;
            }
            if (iInput == 1)
            {
                if (isExist && !GlobalFunctions.blnSkipValidationofSerialNumberInput)
                {
                  throw  new Exception("Serial Number Already exist!");
                }
            }
            else if (iInput == -1)
            {
                if (!isExist && !GlobalFunctions.blnSkipValidationofSerialNumberOutPut)
                {
                    throw new Exception("Serial Number Not Exists!");
                }
            }
        }

        public static bool isFirstSerialNumber(string serialNumber)
        {
            SqlHelper _sqlHelper = new SqlHelper();
            string sql = "select Top 1 SerialNo2 from TB_ANI_SerialTracking where SerialNo1='" + serialNumber + "'";
            string sResult = _sqlHelper.ExecuteScalar(sql);
            if(sResult!="")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool isSecondSerialNumber(string serialNumber)
        {
            SqlHelper _sqlHelper = new SqlHelper();
            string sql = "select Top 1 SerialNo2 from TB_ANI_SerialTracking where SerialNo2='" + serialNumber + "'";
            string sResult = _sqlHelper.ExecuteScalar(sql);
            if (sResult != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string getSecondSerialNumberFromFirst(string serialNumber1)
        {
            SqlHelper _sqlHelper = new SqlHelper();
            using (SqlConnection conn = new SqlConnection(_sqlHelper.getConnectionString()))
            {
                conn.Open();
                try
                {
                    string sql = "select Top 1 SerialNo2 from TB_ANI_SerialTracking where SerialNo1='" + serialNumber1 + "'";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    object objres = cmd.ExecuteScalar();
                    if (objres != null)
                    {
                        return objres.ToString();
                    }
                    else
                    {
                        return "";
                    }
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
        public static string getFirstSerialNumberFromSecond(string serialNumber2)
        {
            SqlHelper _sqlHelper = new SqlHelper();
            using (SqlConnection conn = new SqlConnection(_sqlHelper.getConnectionString()))
            {
                conn.Open();
                try
                {
                    string sql = "select Top 1 SerialNo1 from TB_ANI_SerialTracking where SerialNo2='" + serialNumber2 + "'";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    object objres = cmd.ExecuteScalar();
                    if (objres != null)
                    {
                        return objres.ToString();
                    }
                    else
                    {
                        return "";
                    }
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
        public static void SaveSerialNos(ref atACCContextEntities db, ENMVMTTransactionType _transType,IInventoryHDR _inventoryHDR, IInventoryDTL2 _inventoryDTL2, ENMVMTTransactionType? _fromTransType = null)
        {
            if (!GlobalFunctions.blnSerialNumberTracking) { return; }
            var blnserialized= db.Products.Where(x => x.id == _inventoryDTL2.FK_ProductID).Select(X => X.Serialized).SingleOrDefault();
            if (!blnserialized.toBool()) { return; }
            //List<SerialTracking> entTrackings = db.SerialTrackings.Where(x => x.FK_TransactionTypeID == (int)_transType
            //  && x.FK_TransactionID == _inventoryHDR.id && x.FK_TransactionDTLID == _inventoryDTL2.id
            //).ToList();
            //// Delete Existing
            //foreach(SerialTracking _tracking in entTrackings)
            //{
            //    db.DeleteObject(_tracking);
            //}
            Int16? iInput = 0;
            if (_inventoryDTL2.SerialNumbers != null && _inventoryDTL2.SerialNumbers.Trim() != "")
            {
                var srows = _inventoryDTL2.SerialNumbers.Split('|');
                foreach (string row in srows)
                {
                    var scolumns = row.Split(',');
                    if (scolumns.Length > 0)
                    {
                        if (scolumns[0].Trim() != "")
                        {
                            SerialTracking _newSerial = new SerialTracking();
                            _newSerial.FK_TransactionTypeID = (int)_transType;
                            _newSerial.FK_TransactionID = _inventoryHDR.id;
                            _newSerial.VoucherNo = _inventoryHDR.VoucherNo;
                            _newSerial.VoucherDate = _inventoryHDR.VoucherDate;
                            _newSerial.FK_TransactionDTLID = _inventoryDTL2.id;
                            _newSerial.FK_ProductID = _inventoryDTL2.FK_ProductID;
                            _newSerial.FK_DepoID = _inventoryHDR.FK_DepoBranchID;
                            _newSerial.FK_BatchID = _inventoryDTL2.FK_BatchID;
                            _newSerial.SerialNo1 = scolumns[0];
                            _newSerial.SerialNo2 = (scolumns[1]==null?"": scolumns[1]);
                            if (_fromTransType == null) // Not already posted
                            {
                                switch (_transType)
                                {
                                    case ENMVMTTransactionType.OpeningStock:
                                        iInput = 1;
                                        break;
                                    case ENMVMTTransactionType.Purchase:
                                        iInput = 1;
                                        break;
                                    case ENMVMTTransactionType.Excess:
                                        iInput = 1;
                                        break;
                                    case ENMVMTTransactionType.StockReceive:
                                        iInput = 1;
                                        break;
                                    case ENMVMTTransactionType.MaterialReceipt:
                                        iInput = 1;
                                        break;
                                    case ENMVMTTransactionType.SalesReturn:
                                        iInput = 1;
                                        break;
                                    case ENMVMTTransactionType.POS:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.Sales:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.CounterSales:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.FloorSales:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.Shortage:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.Damage:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.StockTransfer:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.DeliveryNote:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.PurchaseReturn:
                                        iInput = -1;
                                        break;
                                    case ENMVMTTransactionType.PurchaseEstimation:
                                        iInput = null;
                                        break;
                                    case ENMVMTTransactionType.PurchaseOrder:
                                        iInput = null;
                                        break;
                                    case ENMVMTTransactionType.SalesEstimation:
                                        iInput = null;
                                        break;
                                    case ENMVMTTransactionType.SalesOrder:
                                        iInput = null;
                                        break;
                                }
                            }
                            _newSerial.Input = iInput;
                            db.SerialTrackings.AddObject(_newSerial);
                        }
                    }
                }
            }
        }
        public static string GetSerialNos(ENMVMTTransactionType _transType,int? ProductID, int? iTransactionID,int? iTransactionDTLID)
        {
            string serialstr = "";
            if (!GlobalFunctions.blnSerialNumberTracking) { return ""; }
            using (atACCContextEntities db = atContext.CreateContext())
            {
                var blnserialized = db.Products.Where(x => x.id == ProductID).Select(X => X.Serialized).SingleOrDefault();
                if (!blnserialized.toBool()) { return ""; }
                List<SerialTracking> entserialTrackings = db.SerialTrackings.Where(x => x.FK_TransactionTypeID == (int)_transType
                  && x.FK_TransactionID == iTransactionID
                  && x.FK_TransactionDTLID == iTransactionDTLID
                  ).OrderBy(x => x.id).ToList();
                foreach (SerialTracking _tracking in entserialTrackings)
                {
                    serialstr += _tracking.SerialNo1 + "," + _tracking.SerialNo2 + "|";
                }
                if (serialstr.Length > 0)
                {
                    serialstr = serialstr.Substring(0, serialstr.Length - 1);
                }
            }
            return serialstr;
        }
        public static void DeleteSerialNos(ref atACCContextEntities db, ENMVMTTransactionType _transType,int? TransactionID)
        {
            if (!GlobalFunctions.blnSerialNumberTracking) { return; }
            List<SerialTracking> entSerialTrackings = new List<SerialTracking>();
            entSerialTrackings = db.SerialTrackings.Where(x => x.FK_TransactionTypeID == (int)_transType
              && x.FK_TransactionID == TransactionID
            ).ToList();
            foreach(SerialTracking _tracking in entSerialTrackings)
            {
                db.DeleteObject(_tracking);
            }
        }
    }
   
}
