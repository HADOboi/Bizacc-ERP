using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using atACC.CommonExtensions;
using atACCFramework.Common;
using System.Management;
using LocalORM;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using BarcodePrint;
namespace atACC.Common
{
    public class BarcodeHelper
    {
        #region Private Variables
        private static List<MasterValue> entBarcodeFields;
        private int _Account;
        private string _LedCode = "";
        #endregion

        #region Barcode Methods
        public string GetPrinterShareName(string sPrinterName)
        {

            try
            {
                ManagementScope oManagementScope = new ManagementScope(ManagementPath.DefaultPath);
                oManagementScope.Connect();
                SelectQuery oSelectQuery = new SelectQuery();
                oSelectQuery.QueryString = @"SELECT * FROM Win32_Printer WHERE Name = '" + sPrinterName.Replace("\\", "\\\\") + "'";
                ManagementObjectSearcher oObjectSearcher = new ManagementObjectSearcher(oManagementScope, @oSelectQuery);
                ManagementObjectCollection oObjectCollection = oObjectSearcher.Get();
                foreach (ManagementObject oItem in oObjectCollection)
                {
                    if (Convert.ToBoolean(oItem["Shared"]))
                    {
                        if (!Convert.ToBoolean(oItem["Network"]))
                        {
                            return "\\\\" + oItem["SystemName"] + "\\" + oItem["ShareName"].ToString();
                        }
                        else
                        {
                            return oItem["SystemName"] + "\\" + oItem["ShareName"].ToString();
                        }

                    }
                    else
                    {
                        return sPrinterName;
                    }
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        public bool isInternationalBarcode(ref atACCContextEntities db, string sBarcode, out int iProductID)
        {
            Product _product = db.Products.Where(x => x.InterNationalBarcode.ToUpper() == sBarcode.ToUpper()).FirstOrDefault();
            if (_product != null)
            {
                iProductID = _product.id;
                return true;
            }
            else
            {
                iProductID = 0;
                return false;
            }

        }
        public bool PrintBarcode(ref atACCContextEntities db, IEnumerable<InventoryDTL2> entinventoryDTL, int iTransactionID, ENMVBarcodeTransactions _transactionType)
        {
            try
            {
                ANIHelper _anihelper = new ANIHelper();
                BarcodeSetting barcodeSetting = new BarcodeSetting();
                SettingsDbEntities sdb = new SettingsDbEntities();
                entBarcodeFields = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BarcodeFields).ToList();
                if (sdb.BarcodeSettings.Where(x => x.TransactionID == (int)_transactionType).Any())
                {
                    barcodeSetting = sdb.BarcodeSettings.Where(x => x.TransactionID == (int)_transactionType).SingleOrDefault();
                }
                else
                {
                    throw new Exception("Barcode Format Not Set!");
                }
                if(!File.Exists(barcodeSetting.PRNFileName))
                {
                    throw new Exception("Barcode Format not Found.\n\n" + barcodeSetting.PRNFileName);
                }
                if (barcodeSetting.isInternal.toBool())
                {

                    InternalBarcodePrint(ref db, entinventoryDTL, barcodeSetting, iTransactionID, _transactionType);
                }
                else
                {
                    ExternalBarcodePrint(ref db, entinventoryDTL, barcodeSetting, iTransactionID, _transactionType);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void InternalBarcodePrint(ref atACCContextEntities db, IEnumerable<InventoryDTL2> entinventoryDTL, BarcodeSetting barcodeSetting, int iTransactionID, ENMVBarcodeTransactions _transactionType)
        {

            if (_transactionType == ENMVBarcodeTransactions.PurchaseInvoice && iTransactionID != 0)
            {
                _Account = db.PurchaseHDRs.Where(x => x.id == iTransactionID).SingleOrDefault().FK_CashAccountID.ToInt32();
                _LedCode = db.AccountLedgers.Where(x => x.id == _Account).SingleOrDefault().LedgerCode;
            }
            else if (_transactionType == ENMVBarcodeTransactions.MaterialReceipt && iTransactionID != 0)
            {
                _Account = db.MaterialReceiptHDRs.Where(x => x.id == iTransactionID).SingleOrDefault().FK_CashAccountID.ToInt32();
                _LedCode = db.AccountLedgers.Where(x => x.id == _Account).SingleOrDefault().LedgerCode;
            }
            else
            {
                _LedCode = "";
            }

            ANIHelper _anihelper = new ANIHelper();
            string NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            string sPRNFileName = barcodeSetting.PRNFileName;
            List<BarcodeData> entBarcodeDatas = new List<BarcodeData>();
            BarcodeData _BarcodeData;
            int islno = 1;

            foreach (InventoryDTL2 purchaseDTL in entinventoryDTL)
            {
                if (purchaseDTL.FK_ProductID == null)
                    continue;

                int iProductRateID = 0;
                Product p = db.Products.Where(x => x.id == purchaseDTL.FK_ProductID).SingleOrDefault();
                ProductVRL pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID).SingleOrDefault();
                if (iTransactionID == 0)
                {
                    ProductRates productRate = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value, purchaseDTL.FK_BatchID, purchaseDTL.FK_UnitID, purchaseDTL.FK_RateID);
                    if (productRate != null)
                    {
                        iProductRateID = productRate.id;
                    }
                    else
                    {
                        productRate = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value);
                        if (productRate != null)
                        {
                            iProductRateID = productRate.id;
                        }
                    }
                }
                else
                {
                    ENMVMTTransactionType tranType = _anihelper.GetTransactionTypeFromBarcodeTransactionType(_transactionType);
                    BarcodeTransaction barcodeTrans = db.BarcodeTransactions.Where(x =>
                        x.FK_TransactionTypeID == (int)tranType
                        && x.FK_TransactionID == iTransactionID
                        && x.FK_TransactionDTLID == purchaseDTL.id).FirstOrDefault();

                    if (barcodeTrans != null)
                    {
                        iProductRateID = barcodeTrans.FK_ProductRateID.toInt32();
                    }
                }
                ProductRates productRateForMRP = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value, purchaseDTL.FK_BatchID, purchaseDTL.FK_UnitID, purchaseDTL.FK_RateID);
                if (productRateForMRP == null)
                {
                    productRateForMRP = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value);
                }



                ProductRates prate = db.ProductRates.Where(x => x.id == iProductRateID).SingleOrDefault();
                ProductBatch pbatch = db.ProductBatches.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID && x.id == purchaseDTL.FK_BatchID).SingleOrDefault();
                ProductUnit punit = db.ProductUnits.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID && x.id == purchaseDTL.FK_UnitID).SingleOrDefault();
                ProductGroup pgroup = db.ProductGroups.Where(x => x.id == p.FK_ProductGroupID).SingleOrDefault();
                MultiRate multirate = db.MultiRates.Where(x => x.id == purchaseDTL.FK_RateID).SingleOrDefault();
                _BarcodeData = new BarcodeData();
                _BarcodeData.Product_Code = p.Code;
                _BarcodeData.Product_Name = p.Name;
                _BarcodeData.Sl_No = islno;
                _BarcodeData.Group_Name = pgroup.Name;
                _BarcodeData.Ledger_Code = _LedCode;
                //_BarcodeData.Price_Code= _anihelper.getPriceCodeFromRate(purchaseDTL.Rate.ToString(NumberFormat));
                _BarcodeData.Product_Description = p.Description;
                _BarcodeData.Inclusive_Rate = purchaseDTL.InclusiveRate.ToDecimal();
                _BarcodeData.Quantity = purchaseDTL.StickerQty == null ? purchaseDTL.Qty.ToDecimal() : purchaseDTL.StickerQty.ToDecimal();
                if (prate != null && (GlobalFunctions.blnRateWiseBarcodeReading || GlobalFunctions.blnBatchSelection))
                {
                    _BarcodeData.Purchase_Rate = prate.PurchaseRate.ToDecimal();
                    _BarcodeData.Sales_Rate = prate.SalesRate.ToDecimal();
                    if (productRateForMRP != null)
                    {
                        _BarcodeData.MRP = productRateForMRP.MRPRate.ToDecimal();
                    }
                    _BarcodeData.Barcode = prate.id.ToString2();
                    _BarcodeData.Price_Code = _anihelper.getPriceCodeFromRate(prate.PurchaseRate.ToDecimal().ToString(NumberFormat));
                }
                else
                {
                    ProductRates prateBatch = db.ProductRates.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID
                          && x.FK_BatchID == purchaseDTL.FK_BatchID && x.FK_UnitID == null && x.FK_RateID == null && x.isDefault == true).FirstOrDefault();
                    ProductRates prateUnit = db.ProductRates.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID
                        && x.FK_UnitID == purchaseDTL.FK_UnitID && x.FK_BatchID == null && x.FK_RateID == null && x.isDefault == true).FirstOrDefault();
                    if (prateBatch != null && GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch)
                    {
                        _BarcodeData.Batch_Barecode = prateBatch.BatchBarcode.ToString2();
                        _BarcodeData.Purchase_Rate = prateBatch.PurchaseRate.ToDecimal();
                        _BarcodeData.Sales_Rate = prateBatch.SalesRate.ToDecimal();
                        _BarcodeData.MRP = prateBatch.MRPRate.ToDecimal();
                        _BarcodeData.Price_Code = _anihelper.getPriceCodeFromRate(prateBatch.PurchaseRate.ToDecimal().ToString(NumberFormat));
                        _BarcodeData.Barcode = _BarcodeData.Batch_Barecode.Trim() == "" ? p.Code.ToString2() : _BarcodeData.Batch_Barecode.Trim();
                    }
                    else if (prateUnit != null)
                    {
                        if (prateUnit.UnitBarcode == null)
                        {
                            if (punit != null && punit.isBaseUnit == 1)
                            {
                                _BarcodeData.Unit_Barcode = p.Code.ToString2();
                            }
                            else
                            {
                                _BarcodeData.Unit_Barcode = "";
                            }
                        }
                        else
                        {
                            _BarcodeData.Unit_Barcode = (prateUnit.UnitBarcode.ToString2().Trim() == "" ? p.Code.ToString2() : prateUnit.UnitBarcode.ToString2());
                        }
                        _BarcodeData.Barcode = _BarcodeData.Unit_Barcode;
                        _BarcodeData.Purchase_Rate = prateUnit.PurchaseRate.ToDecimal();
                        _BarcodeData.Sales_Rate = prateUnit.SalesRate.ToDecimal();
                        _BarcodeData.MRP = prateUnit.MRPRate.ToDecimal();
                        _BarcodeData.Price_Code = _anihelper.getPriceCodeFromRate(prateUnit.PurchaseRate.ToDecimal().ToString(NumberFormat));
                    }
                    else if (prate != null)
                    {
                        _BarcodeData.Purchase_Rate = prate.PurchaseRate.ToDecimal();
                        _BarcodeData.Sales_Rate = prate.SalesRate.ToDecimal();
                        if (productRateForMRP != null)
                        {
                            _BarcodeData.MRP = productRateForMRP.MRPRate.ToDecimal();
                        }
                        else
                        {
                            _BarcodeData.MRP = prate.MRPRate.ToDecimal();
                        }
                        _BarcodeData.Price_Code = _anihelper.getPriceCodeFromRate(prate.PurchaseRate.ToDecimal().ToString(NumberFormat));
                        _BarcodeData.Unit_Barcode = p.Code.ToString2();
                        _BarcodeData.Batch_Barecode = p.Code.ToString2();
                        _BarcodeData.Barcode = p.Code.ToString2();
                    }
                    else
                    {
                        _BarcodeData.Purchase_Rate = 0;
                        _BarcodeData.Sales_Rate = 0;
                        _BarcodeData.MRP = 0;
                        _BarcodeData.Price_Code = "";
                        _BarcodeData.Barcode = "";
                        _BarcodeData.Batch_Barecode = "";
                        _BarcodeData.Unit_Barcode = p.Code.ToString2();
                    }
                }
                if(!GlobalFunctions.blnInclusiveRateInSales)
                {
                    _BarcodeData.Inclusive_Rate = _anihelper.GetInclusiveRateFromRate(p.id, _BarcodeData.Sales_Rate);
                }
                if (punit != null)
                {
                    _BarcodeData.Unit = punit.Name;
                }
                else
                {
                    _BarcodeData.Unit = "";
                }
                if (pbatch == null && purchaseDTL.ManufDate != null && GlobalFunctions.blnShowManufAndExpiryDateInBarcodePrinter)
                {
                    pbatch = new ProductBatch()
                    {
                        BatchName = "",
                        ManufDate = purchaseDTL.ManufDate,
                        ExpiryDate = purchaseDTL.ExpiryDate
                    };
                }
                if (pbatch != null)
                {
                    string sManufDate = pbatch.ManufDate.ToDateTime().ToString("dd/MM/yy");
                    string sExpiryDate = pbatch.ExpiryDate.ToDateTime().ToString("dd/MM/yy");
                    _BarcodeData.Mfg_Date = sManufDate;
                    _BarcodeData.Exparing_Date = sExpiryDate;
                    _BarcodeData.Batch = pbatch.BatchName;
                }
                else
                {
                    _BarcodeData.Mfg_Date = "";
                    _BarcodeData.Exparing_Date = "";
                    _BarcodeData.Batch = "";
                }
                if (pvrl != null)
                {
                    _BarcodeData.UserField_1 = pvrl.UserField1;
                    _BarcodeData.UserField_2 = pvrl.UserField2;
                    _BarcodeData.UserField_3 = pvrl.UserField3;
                    _BarcodeData.UserField_4 = pvrl.UserField4;
                }
                else
                {
                    _BarcodeData.UserField_1 = "";
                    _BarcodeData.UserField_2 = "";
                    _BarcodeData.UserField_3 = "";
                    _BarcodeData.UserField_4 = "";
                }
                if (multirate != null)
                { _BarcodeData.MultiRate_Name = multirate.RateName; }
                else { _BarcodeData.MultiRate_Name = ""; }
                islno++;
                entBarcodeDatas.Add(_BarcodeData);
            }
            ProductBarcode prb = new ProductBarcode(GlobalFunctions.CompanyNoofDecimals);
            InputBoxView inp = new InputBoxView("Starting Position", "Enter Starting Position of Barcode Label", "0");
            if (inp.ShowDialog() == DialogResult.OK)
            {
                prb.printBarcode(entBarcodeDatas, sPRNFileName, inp.ReturnValue.ToInt32());
            }
        }
        private void ExternalBarcodePrint(ref atACCContextEntities db, IEnumerable<InventoryDTL2> entinventoryDTL, BarcodeSetting barcodeSetting, int iTransactionID, ENMVBarcodeTransactions _transactionType)
        {
            ANIHelper _anihelper = new ANIHelper();
            string NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            string sPRNFileName = barcodeSetting.PRNFileName;
            StreamReader Wr = new StreamReader(sPRNFileName);
            byte[] bt = ReadAllBytes(Wr.BaseStream);
            Wr.Close();
            string PRNFileData = ByteArrayToString(bt);
            string PRNFileData_0 = PRNFileData;
            string PRNFileData_5 = PRNFileData;
            string PRNFileData_8 = PRNFileData;
            string PRNFileData_12 = PRNFileData;
            string PRNFileData_13 = PRNFileData;
            string sEANCode_8 = "10000007";
            string sEANCode_12 = "100000000007";
            string sEANCode_13 = "1000000000009";
            string sEANCode = "";
            string sPRNFileName_5 = barcodeSetting.PRNFileName.Replace(".prn", "#5.prn");
            if(File.Exists(sPRNFileName_5))
            {
                Wr = new StreamReader(sPRNFileName_5);
                bt = ReadAllBytes(Wr.BaseStream);
                Wr.Close();
                PRNFileData_5 = ByteArrayToString(bt);
            }

            string sPRNFileName_8 = barcodeSetting.PRNFileName.Replace(".prn", "#8.prn");
            if (File.Exists(sPRNFileName_8))
            {
                Wr = new StreamReader(sPRNFileName_8);
                bt = ReadAllBytes(Wr.BaseStream);
                Wr.Close();
                PRNFileData_8 = ByteArrayToString(bt);
            }
            string sPRNFileName_12 = barcodeSetting.PRNFileName.Replace(".prn", "#12.prn");
            if (File.Exists(sPRNFileName_12))
            {
                Wr = new StreamReader(sPRNFileName_12);
                bt = ReadAllBytes(Wr.BaseStream);
                Wr.Close();
                PRNFileData_12 = ByteArrayToString(bt);
            }
            string sPRNFileName_13 = barcodeSetting.PRNFileName.Replace(".prn", "#13.prn");
            if (File.Exists(sPRNFileName_13))
            {
                Wr = new StreamReader(sPRNFileName_13);
                bt = ReadAllBytes(Wr.BaseStream);
                Wr.Close();
                PRNFileData_13 = ByteArrayToString(bt);
            }

            StringBuilder prnReplacedData = new StringBuilder();
            prnReplacedData.Length = 0;
            string tmpData = "";
            bool boolPrintData = false;
            int j = 1;
            int iStickerCount = 1;
            string scolnumber = "";
            if (sPRNFileName.Contains("_"))
            {
                scolnumber = sPRNFileName.Substring(sPRNFileName.Length - 5, 1);
            }
            string sColChar = "";
            int iReminder = 0;
            foreach (InventoryDTL2 purchaseDTL in entinventoryDTL)
            {
                if (purchaseDTL.FK_ProductID != null)
                {
                    int iProductRateID = 0;
                    Product p = db.Products.Where(x => x.id == purchaseDTL.FK_ProductID).SingleOrDefault();
                    ProductVRL pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID).SingleOrDefault();
                    if (iTransactionID == 0)
                    {
                        ProductRates productRate = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value, purchaseDTL.FK_BatchID, purchaseDTL.FK_UnitID, purchaseDTL.FK_RateID);
                        if (productRate != null)
                        {
                            iProductRateID = productRate.id;
                        }
                    }
                    else
                    {
                        ENMVMTTransactionType tranType = _anihelper.GetTransactionTypeFromBarcodeTransactionType(_transactionType);
                        BarcodeTransaction barcodeTrans = db.BarcodeTransactions.Where(x =>
                            x.FK_TransactionTypeID == (int)tranType
                            && x.FK_TransactionID == iTransactionID
                            && x.FK_TransactionDTLID == purchaseDTL.id).FirstOrDefault();

                        if (barcodeTrans != null)
                        {
                            iProductRateID = barcodeTrans.FK_ProductRateID.toInt32();
                        }
                    }
                    ProductRates prate = db.ProductRates.Where(x => x.id == iProductRateID).SingleOrDefault();
                    ProductBatch pbatch = db.ProductBatches.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID && x.id == purchaseDTL.FK_BatchID).SingleOrDefault();
                    ProductUnit punit = db.ProductUnits.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID && x.id == purchaseDTL.FK_UnitID).SingleOrDefault();
                    ProductGroup pgroup = db.ProductGroups.Where(x => x.id == p.FK_ProductGroupID).SingleOrDefault();
                    MultiRate multirate = db.MultiRates.Where(x => x.id == purchaseDTL.FK_RateID).SingleOrDefault();
                    ProductRates prateUnit = db.ProductRates.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID
                                && x.FK_UnitID == purchaseDTL.FK_UnitID && x.FK_BatchID == null && x.FK_RateID == null && x.isDefault == true).FirstOrDefault();
                    ProductRates prateBatch = db.ProductRates.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID
                          && x.FK_BatchID == purchaseDTL.FK_BatchID && x.FK_UnitID == null && x.FK_RateID == null && x.isDefault == true).FirstOrDefault();
                    purchaseDTL.StickerQty = purchaseDTL.StickerQty == null ? purchaseDTL.Qty : purchaseDTL.StickerQty;
                    

                    //Addln Units
                    List<ProductUnit> productunits = db.ProductUnits.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID).OrderBy(x => x.id).ToList();
                    int AdditionalUnitNumber = 0;
                    ProductUnit m_BaseUnit = null;
                    ProductUnit m_AdditionalUnit1 = null;
                    ProductUnit m_AdditionalUnit2 = null;
                    ProductUnit m_AdditionalUnit3 = null;
                    ProductUnit m_AdditionalUnit4 = null;
                    ProductRates m_BaseUnitProductRate = null;
                    ProductRates m_UnitProductRate1 = null;
                    ProductRates m_UnitProductRate2 = null;
                    ProductRates m_UnitProductRate3 = null;
                    ProductRates m_UnitProductRate4 = null;
                    List<ProductRates> m_ProductRates;

                    foreach (ProductUnit pu in productunits)
                    {
                        if ((pu.isBaseUnit ?? 0) == 1)
                        {
                            m_BaseUnit = pu;
                        }
                        else
                        {
                            AdditionalUnitNumber++;
                            if (AdditionalUnitNumber == 1)  //AddlUnit1
                            {
                                m_AdditionalUnit1 = pu;
                            }
                            else if (AdditionalUnitNumber == 2) //AddlUnit2
                            {
                                m_AdditionalUnit2 = pu;
                            }
                            else if (AdditionalUnitNumber == 3) //AddlUnit3
                            {
                                m_AdditionalUnit3 = pu;
                            }
                            else if (AdditionalUnitNumber == 4) //AddlUnit4
                            {
                                m_AdditionalUnit4 = pu;
                            }
                        }
                    }


                    m_ProductRates = db.ProductRates.Where(x => x.FK_ProductID == purchaseDTL.FK_ProductID && x.isDefault == true).ToList();
                    //Base Unit Rate
                    if (m_BaseUnit != null)
                    {
                        m_BaseUnitProductRate = m_ProductRates.Where(x => (x.FK_UnitID == m_BaseUnit.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    }

                    //Unitwise Rate1
                    if (m_AdditionalUnit1 != null)
                    {
                        m_UnitProductRate1 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit1.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    }

                    //Unitwise Rate2
                    if (m_AdditionalUnit2 != null)
                    {
                        m_UnitProductRate2 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit2.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    }

                    //Unitwise Rate3
                    if (m_AdditionalUnit3 != null)
                    {
                        m_UnitProductRate3 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit3.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    }

                    //Unitwise Rate4
                    if (m_AdditionalUnit4 != null)
                    {
                        m_UnitProductRate4 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit4.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    }

                    string[] sArr = new string[0];
                    if (GlobalFunctions.blnSerialNumberTracking && purchaseDTL.SerialNumbers != null && purchaseDTL.SerialNumbers != "")
                    {
                        sArr = purchaseDTL.SerialNumbers.Split('|');
                    }

                    string barcode = GetBarcode(p, prateUnit, prateBatch);
                    int barcodeLength = barcode.Length;
                    if (barcodeLength == 13)
                    {
                        PRNFileData = PRNFileData_13;
                        sEANCode = sEANCode_13;
                    }
                    else if(barcodeLength == 12)
                    {
                        PRNFileData = PRNFileData_12;
                        sEANCode = sEANCode_12;
                    }
                    else if (barcodeLength == 8)
                    {
                        PRNFileData = PRNFileData_8;
                        sEANCode = sEANCode_8;
                    }
                    else if (barcodeLength > 5)
                        PRNFileData = PRNFileData_5;
                    else
                        PRNFileData = PRNFileData_0;

                    for (int i = 0; i < purchaseDTL.StickerQty; i++)
                    {
                        if (scolnumber != "")
                        {
                            iReminder = iStickerCount % scolnumber.ToInt32();
                            if (iReminder == 0)
                            {
                                sColChar = "2";
                            }
                            else
                            {
                                sColChar = "1";
                                tmpData = PRNFileData;
                            }

                        }
                        else
                        {
                            sColChar = "";
                            tmpData = PRNFileData;
                        }
                        iStickerCount++;
                        // Replace Additional Field

                        tmpData = tmpData.Replace("@Code@" + sColChar, p.Code);
                        tmpData = tmpData.Replace("@ProductCode@" + sColChar, p.Code);
                        tmpData = tmpData.Replace("@ProductName@" + sColChar, p.Name);
                        tmpData = tmpData.Replace("@ProductID@" + sColChar, p.id.ToString());
                        tmpData = tmpData.Replace("@InternationalBarcode@" + sColChar, p.InterNationalBarcode);
                        tmpData = tmpData.Replace("@ItemNote@" + sColChar, purchaseDTL.ItemNote);

                        if(sEANCode != "")
                            tmpData = tmpData.Replace(sEANCode.Substring(0, barcodeLength - 1), barcode.Substring(0, barcodeLength - 1));
                        if (purchaseDTL.TextilesBarcode != null)
                        {
                            tmpData = tmpData.Replace("@TexBarcode@" + sColChar, purchaseDTL.TextilesBarcode);
                            tmpData = tmpData.Replace("@SalesQty@" + sColChar, purchaseDTL.SalesQty.ToString(NumberFormat));
                            tmpData = tmpData.Replace("@SalesRate@" + sColChar, purchaseDTL.SalesRate.ToString(NumberFormat));
                            tmpData = tmpData.Replace("@SalesAmount@" + sColChar, purchaseDTL.SalesAmount.ToString(NumberFormat));
                        }
                        if (GlobalFunctions.blnSerialNumberTracking && sArr.Length > 0 && i < purchaseDTL.Qty)
                        {
                            if (i < sArr.Length)
                            {
                                string[] srno = sArr[i].Split(',');
                                if (srno[0] != "")
                                {
                                    tmpData = tmpData.Replace("@SerialNumber1@" + sColChar, srno[0]);
                                }
                                if (GlobalFunctions.blnAlternateSerialNumber && srno.Length > 1)
                                {
                                    if (srno[1] != "")
                                    {
                                        tmpData = tmpData.Replace("@SerialNumber2@" + sColChar, srno[1]);
                                    }
                                }
                            }
                        }
                        tmpData = tmpData.Replace("@SlNo@", j.ToString());
                        tmpData = tmpData.Replace("@GroupName@" + sColChar, pgroup.Name);
                        //tmpData = tmpData.Replace("@PriceCode@", _anihelper.getPriceCodeFromRate(purchaseDTL.Rate.ToString(NumberFormat)));
                        tmpData = tmpData.Replace("@PDesc@" + sColChar, p.Description);
                        if (GlobalFunctions.blnInclusiveRateInSales)
                        {
                            tmpData = tmpData.Replace("@InclusiveRate@" + sColChar, purchaseDTL.InclusiveRate.ToDecimal().ToString(NumberFormat));
                        }
                        if (prate != null && GlobalFunctions.blnRateWiseBarcodeReading)
                        {
                            tmpData = tmpData.Replace("@PRate@" + sColChar, prate.PurchaseRate.ToString(NumberFormat));
                            tmpData = tmpData.Replace("@SRate@" + sColChar, prate.SalesRate.ToDecimal().ToString(NumberFormat));
                            if (!GlobalFunctions.blnInclusiveRateInSales)
                            {
                                tmpData = tmpData.Replace("@InclusiveRate@" + sColChar, _anihelper.GetInclusiveRateFromRate(p.id, prate.SalesRate.ToDecimal()).ToString(NumberFormat));
                            }
                            if (prate.MRPRate != null)
                            {
                                tmpData = tmpData.Replace("@MRP@" + sColChar, prate.MRPRate.ToDecimal().ToString(NumberFormat));
                            }
                            else
                            {
                                ProductRates MRPRate = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value, purchaseDTL.FK_BatchID, purchaseDTL.FK_UnitID, purchaseDTL.FK_RateID);
                                tmpData = tmpData.Replace("@MRP@" + sColChar, MRPRate.MRPRate.ToDecimal().ToString(NumberFormat));
                            }
                            tmpData = tmpData.Replace("@PriceCode@" + sColChar, _anihelper.getPriceCodeFromRate(prate.PurchaseRate.ToString(NumberFormat)));
                            tmpData = tmpData.Replace("@Barcode@" + sColChar, prate.id.ToString2());
                        }
                        else
                        {
                            
                            if (prateBatch != null)
                            {
                                tmpData = tmpData.Replace("@BatchBarcode@" + sColChar, prateBatch.BatchBarcode.ToString2());                                
                            }
                            if (prateBatch != null && GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch)
                            {
                                tmpData = tmpData.Replace("@PRate@" + sColChar, prateBatch.PurchaseRate.ToString(NumberFormat));
                                tmpData = tmpData.Replace("@SRate@" + sColChar, prateBatch.SalesRate.ToDecimal().ToString(NumberFormat));
                                if (!GlobalFunctions.blnInclusiveRateInSales)
                                {
                                    tmpData = tmpData.Replace("@InclusiveRate@" + sColChar, _anihelper.GetInclusiveRateFromRate(p.id, prateBatch.SalesRate.ToDecimal()).ToString(NumberFormat));
                                }
                                tmpData = tmpData.Replace("@MRP@" + sColChar, prateBatch.MRPRate.ToDecimal().ToString(NumberFormat));
                                tmpData = tmpData.Replace("@PriceCode@" + sColChar, _anihelper.getPriceCodeFromRate(prateBatch.PurchaseRate.ToString(NumberFormat)));
                                
                            }
                            else if (prateUnit != null)
                            {
                                tmpData = tmpData.Replace("@PRate@" + sColChar, prateUnit.PurchaseRate.ToString(NumberFormat));
                                tmpData = tmpData.Replace("@SRate@" + sColChar, prateUnit.SalesRate.ToDecimal().ToString(NumberFormat));
                                if (!GlobalFunctions.blnInclusiveRateInSales)
                                {
                                    tmpData = tmpData.Replace("@InclusiveRate@" + sColChar, _anihelper.GetInclusiveRateFromRate(p.id, prateUnit.SalesRate.ToDecimal()).ToString(NumberFormat));
                                }
                                tmpData = tmpData.Replace("@MRP@" + sColChar, prateUnit.MRPRate.ToDecimal().ToString(NumberFormat));
                                tmpData = tmpData.Replace("@PriceCode@" + sColChar, _anihelper.getPriceCodeFromRate(prateUnit.PurchaseRate.ToString(NumberFormat)));
                                string sUnitBarcode = "";
                                if (prateUnit.UnitBarcode == null)
                                {
                                    if (punit != null && punit.isBaseUnit == 1)
                                    {
                                        if (!string.IsNullOrEmpty(p.InterNationalBarcode))
                                            sUnitBarcode = p.InterNationalBarcode;
                                        else
                                            sUnitBarcode = p.Code;
                                    }
                                    else
                                    {
                                        sUnitBarcode = "";
                                    }
                                }
                                else
                                {
                                    sUnitBarcode = prateUnit.UnitBarcode.ToString2();
                                }
                                tmpData = tmpData.Replace("@UnitBarcode@" + sColChar, sUnitBarcode);
                                
                            }
                            else if (prate != null)
                            {
                                tmpData = tmpData.Replace("@PRate@" + sColChar, prate.PurchaseRate.ToString(NumberFormat));
                                tmpData = tmpData.Replace("@SRate@" + sColChar, prate.SalesRate.ToDecimal().ToString(NumberFormat));
                                if (!GlobalFunctions.blnInclusiveRateInSales)
                                {
                                    tmpData = tmpData.Replace("@InclusiveRate@" + sColChar, _anihelper.GetInclusiveRateFromRate(p.id, prate.SalesRate.ToDecimal()).ToString(NumberFormat));
                                }
                                if (prate.MRPRate != null)
                                {
                                    tmpData = tmpData.Replace("@MRP@" + sColChar, prate.MRPRate.ToDecimal().ToString(NumberFormat));
                                }
                                else
                                {
                                    ProductRates MRPRate = _anihelper.GetDefaultRate(db, purchaseDTL.FK_ProductID.Value, purchaseDTL.FK_BatchID, purchaseDTL.FK_UnitID, purchaseDTL.FK_RateID);
                                    tmpData = tmpData.Replace("@MRP@" + sColChar, MRPRate.MRPRate.ToDecimal().ToString(NumberFormat));
                                }
                                tmpData = tmpData.Replace("@PriceCode@" + sColChar, _anihelper.getPriceCodeFromRate(prate.PurchaseRate.ToString(NumberFormat)));
                                tmpData = tmpData.Replace("@Barcode@" + sColChar, p.Code);
                                tmpData = tmpData.Replace("@BatchBarcode@" + sColChar, p.Code);
                                tmpData = tmpData.Replace("@UnitBarcode@" + sColChar, p.Code);
                                
                            }
                            else
                            {
                                tmpData = tmpData.Replace("@PRate@" + sColChar, "");
                                tmpData = tmpData.Replace("@SRate@" + sColChar, "");
                                if (!GlobalFunctions.blnInclusiveRateInSales)
                                {
                                    tmpData = tmpData.Replace("@InclusiveRate@" + sColChar, "");
                                }
                                tmpData = tmpData.Replace("@MRP@" + sColChar, "");
                                tmpData = tmpData.Replace("@PriceCode@" + sColChar, "");
                                tmpData = tmpData.Replace("@Barcode@" + sColChar, "");
                                tmpData = tmpData.Replace("@BatchBarcode@" + sColChar, "");
                                tmpData = tmpData.Replace("@UnitBarcode@" + sColChar, p.Code);                                
                            }
                        }
                        if (punit != null)
                        {
                            tmpData = tmpData.Replace("@Unit@" + sColChar, punit.Name);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit@" + sColChar, "");
                        }
                        #region Base Unit
                        //Base Unit
                        if (m_BaseUnit != null)
                        {
                            tmpData = tmpData.Replace("@BaseUnit@" + sColChar, m_BaseUnit.Name);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@BaseUnit@" + sColChar, "");
                        }
                        if (m_BaseUnitProductRate != null)
                        {
                            tmpData = tmpData.Replace("@BaseUnitPRate@" + sColChar, m_BaseUnitProductRate.PurchaseRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@BaseUnitSRate@" + sColChar, m_BaseUnitProductRate.SalesRate.ToDecimal().ToString(NumberFormat));
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@BaseUnitPRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@BaseUnitSRate@" + sColChar, "");
                        }
                        #endregion
                        #region AddionalUnits
                        //Unit 1
                        if (m_AdditionalUnit1 != null)
                        {
                            tmpData = tmpData.Replace("@Unit1Name@" + sColChar, m_AdditionalUnit1.Name);
                            tmpData = tmpData.Replace("@Unit1RevCF@" + sColChar, m_AdditionalUnit1.RevCF.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit1CF@" + sColChar, m_AdditionalUnit1.CF.ToDecimal().ToString(NumberFormat));
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit1Name@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit1RevCF@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit1CF@" + sColChar, "");
                        }
                        if (m_UnitProductRate1 != null)
                        {
                            tmpData = tmpData.Replace("@Unit1PRate@" + sColChar, m_UnitProductRate1.PurchaseRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit1SRate@" + sColChar, m_UnitProductRate1.SalesRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit1Barcode@" + sColChar, m_UnitProductRate1.UnitBarcode);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit1PRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit1SRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit1Barcode@" + sColChar, "");
                        }
                        //Unit2
                        if (m_AdditionalUnit2 != null)
                        {
                            tmpData = tmpData.Replace("@Unit2Name@" + sColChar, m_AdditionalUnit2.Name);
                            tmpData = tmpData.Replace("@Unit2RevCF@" + sColChar, m_AdditionalUnit2.RevCF.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit2CF@" + sColChar, m_AdditionalUnit2.CF.ToDecimal().ToString(NumberFormat));
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit2Name@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit2RevCF@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit2CF@" + sColChar, "");
                        }
                        if (m_UnitProductRate2 != null)
                        {
                            tmpData = tmpData.Replace("@Unit2PRate@" + sColChar, m_UnitProductRate2.PurchaseRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit2SRate@" + sColChar, m_UnitProductRate2.SalesRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit2Barcode@" + sColChar, m_UnitProductRate2.UnitBarcode);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit2PRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit2SRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit2Barcode@" + sColChar, "");
                        }
                        //Unit3
                        if (m_AdditionalUnit3 != null)
                        {
                            tmpData = tmpData.Replace("@Unit3Name@" + sColChar, m_AdditionalUnit3.Name);
                            tmpData = tmpData.Replace("@Unit3RevCF@" + sColChar, m_AdditionalUnit3.RevCF.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit3CF@" + sColChar, m_AdditionalUnit3.CF.ToDecimal().ToString(NumberFormat));
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit3Name@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit3RevCF@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit3CF@" + sColChar, "");
                        }
                        if (m_UnitProductRate3 != null)
                        {
                            tmpData = tmpData.Replace("@Unit3PRate@" + sColChar, m_UnitProductRate3.PurchaseRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit3SRate@" + sColChar, m_UnitProductRate3.SalesRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit3Barcode@" + sColChar, m_UnitProductRate3.UnitBarcode);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit3PRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit3SRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit3Barcode@" + sColChar, "");
                        }
                        //Unit4
                        if (m_AdditionalUnit4 != null)
                        {
                            tmpData = tmpData.Replace("@Unit4Name@" + sColChar, m_AdditionalUnit4.Name);
                            tmpData = tmpData.Replace("@Unit4RevCF@" + sColChar, m_AdditionalUnit4.RevCF.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit4CF@" + sColChar, m_AdditionalUnit4.CF.ToDecimal().ToString(NumberFormat));
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit4Name@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit4RevCF@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit4CF@" + sColChar, "");
                        }
                        if (m_UnitProductRate4 != null)
                        {
                            tmpData = tmpData.Replace("@Unit4PRate@" + sColChar, m_UnitProductRate4.PurchaseRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit4SRate@" + sColChar, m_UnitProductRate4.SalesRate.ToDecimal().ToString(NumberFormat));
                            tmpData = tmpData.Replace("@Unit4Barcode@" + sColChar, m_UnitProductRate4.UnitBarcode);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@Unit4PRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit4SRate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Unit4Barcode@" + sColChar, "");
                        }
                        #endregion
                        if (pbatch == null && purchaseDTL.ManufDate != null && GlobalFunctions.blnShowManufAndExpiryDateInBarcodePrinter)
                        {
                            pbatch = new ProductBatch()
                            {
                                BatchName = "",
                                ManufDate = purchaseDTL.ManufDate,
                                ExpiryDate = purchaseDTL.ExpiryDate
                            };
                        }
                        if (pbatch != null)
                        {
                            string sManufDate = pbatch.ManufDate.ToDateTime().ToString("dd/MM/yy");
                            string sExpiryDate = pbatch.ExpiryDate.ToDateTime().ToString("dd/MM/yy");
                            tmpData = tmpData.Replace("@ManufDate@" + sColChar, sManufDate);
                            tmpData = tmpData.Replace("@ExpiryDate@" + sColChar, sExpiryDate);
                            tmpData = tmpData.Replace("@Batch@" + sColChar, pbatch.BatchName);
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@ManufDate@" + sColChar, "");
                            tmpData = tmpData.Replace("@ExpiryDate@" + sColChar, "");
                            tmpData = tmpData.Replace("@Batch@" + sColChar, "");
                        }

                        if (pvrl != null)
                        {
                            tmpData = tmpData.Replace("@UserField1@" + sColChar, pvrl.UserField1);
                            tmpData = tmpData.Replace("@UserField2@" + sColChar, pvrl.UserField2);
                            tmpData = tmpData.Replace("@UserField3@" + sColChar, pvrl.UserField3);
                            tmpData = tmpData.Replace("@UserField4@" + sColChar, pvrl.UserField4);
                            tmpData = tmpData.Replace("@PLUNo@" + sColChar, (pvrl.PLUNO ?? 0).ToString());
                        }
                        else
                        {
                            tmpData = tmpData.Replace("@UserField1@" + sColChar, "");
                            tmpData = tmpData.Replace("@UserField2@" + sColChar, "");
                            tmpData = tmpData.Replace("@UserField3@" + sColChar, "");
                            tmpData = tmpData.Replace("@UserField4@" + sColChar, "");
                        }
                        if (multirate != null) { tmpData = tmpData.Replace("@MultiRateName@" + sColChar, multirate.RateName); }
                        else { tmpData = tmpData.Replace("@MultiRateName@" + sColChar, ""); }

                        if (scolnumber != "")
                        {
                            if (iReminder == 0)
                            {
                                prnReplacedData.Append(tmpData + "\r\n");
                            }
                        }
                        else
                        {
                            prnReplacedData.Append(tmpData + "\r\n");
                        }
                        boolPrintData = true;
                    }
                    j++;
                }
            }
            if (scolnumber != "")
            {
                if (iReminder == 1)
                {
                    prnReplacedData.Append(tmpData + "\r\n");
                }
            }
            if (boolPrintData)
            {
                string path = Path.GetTempFileName();
                StreamWriter wr = new StreamWriter(path);
                wr.Write(prnReplacedData.ToString());
                wr.Close();
                TextPrinter.SendFileToPrinter(barcodeSetting.PrinterName, path);
                try
                {
                    wr = new StreamWriter(Application.StartupPath + "\\tmp.prn");
                    wr.Write(prnReplacedData.ToString());
                    wr.Close();
                }
                catch
                {

                }
            }
        }
        private string GetBarcode(Product p, ProductRates unitRate, ProductRates batchRate)
        {
            if (batchRate != null && batchRate.BatchBarcode.ToString2().Length > 0)
                return batchRate.BatchBarcode.ToString2();
            else if (unitRate != null && unitRate.UnitBarcode.ToString2().Length > 0)
                return unitRate.UnitBarcode.ToString2();
            else if (!string.IsNullOrEmpty(p.InterNationalBarcode))
                return p.InterNationalBarcode;
            else
                return p.Code;
        }
        public byte[] ReadAllBytes(Stream stream)
        {
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }
        public string ByteArrayToString(byte[] ba)
        {
            return System.Text.Encoding.Default.GetString(ba);
        }
        #endregion
    }
}
