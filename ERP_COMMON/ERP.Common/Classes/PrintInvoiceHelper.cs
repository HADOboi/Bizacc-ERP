using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.Common;
using atACC.CommonMessages;
using atACCFramework;
using atACCORM;
using atACC.CommonExtensions;
using LocalORM;
using System.Data;
using System.Data.SqlClient;
using atACCFramework.ReportBases;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Printing;
using DotmatrixPrint;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing.Printing;
using System.Net;
using System.Drawing.Imaging;
using ZXing;
using ZXing.QrCode;
using atACCFramework.Common;
using RtfPipe;
using System.Web.Services.Description;

namespace atACC.Common
{
   public class PrintInvoiceHelper
    {
       atACCContextEntities db;
       SettingsDbEntities sdb;
       SqlHelper sqlhelper;
       public static Dictionary<string, ReportDocument> LoadedReports;
        
        public PrintInvoiceHelper()
       {
           sqlhelper=new SqlHelper();
           sdb = new SettingsDbEntities();
           db = atContext.CreateContext();
            if (LoadedReports == null)
                LoadedReports = new Dictionary<string, ReportDocument>();
       }
       public bool SetPrintFormat(string sTransactionType, int iSaleOrPurchaseType)
       {
            int iFormatID = 0;
            if (GlobalFunctions.blnFormatSelectionInPrint)
            {
                if (HaveMultipleFormat(sTransactionType, iSaleOrPurchaseType) > 1)
                {
                    SelectFormatView frm = new SelectFormatView();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        iFormatID = frm.iSelectedFormatID;
                    }
                    else 
                    {
                        return true;
                    }
                }
            }
            InvoiceDesigner invoiceDesigner = GetCurrentFileFormat(sTransactionType, iSaleOrPurchaseType, iFormatID);
            string  sPrintFormat = setFormat(invoiceDesigner, sTransactionType, iSaleOrPurchaseType, iFormatID);
            return true;
       }
        private string GenerateQrCode(string sQrCode,string sVNo)
        {
            try
            {
                string sPath = Application.StartupPath + "\\QrCode";
                if (!Directory.Exists(sPath))
                {
                    Directory.CreateDirectory(sPath);
                }
                sPath = sPath + "\\" + sVNo + ".jpg";
                if (GlobalFunctions.blnEInvoicingPhase2 && File.Exists(sPath))
                {
                    return sPath;
                }
                QrCodeEncodingOptions options = new QrCodeEncodingOptions
                {
                    DisableECI = true,
                    CharacterSet = "UTF-8",
                    Width = 500,
                    Height = 500,
                };
                var writer = new BarcodeWriter();
                writer.Format = BarcodeFormat.QR_CODE;
                writer.Options = options;

                var qr = new ZXing.BarcodeWriter();
                qr.Options = options;
                qr.Format = ZXing.BarcodeFormat.QR_CODE;
                System.Drawing.Image img = new System.Drawing.Bitmap(qr.Write(sQrCode));
                
                
                img.Save(sPath, ImageFormat.Jpeg);                
                return sPath;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        private string GenerateBarCode(string sQrCode, string sVNo)
        {
            try
            {
                QrCodeEncodingOptions options = new QrCodeEncodingOptions
                {
                    DisableECI = true,
                    CharacterSet = "UTF-8",
                    Width = 500,
                    Height = 100,
                };
                var writer = new BarcodeWriter();
                writer.Format = BarcodeFormat.CODE_128;
                writer.Options = options;

                var qr = new ZXing.BarcodeWriter();
                qr.Options = options;
                qr.Format = ZXing.BarcodeFormat.CODE_128;
                System.Drawing.Image img = new System.Drawing.Bitmap(qr.Write(sQrCode));

                string sPath = Application.StartupPath + "\\BarCode";
                if (!Directory.Exists(sPath))
                {
                    Directory.CreateDirectory(sPath);
                }
                sPath = sPath + "\\" + sVNo + ".jpg";
                img.Save(sPath, ImageFormat.Jpeg);
                return sPath;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        public static byte[] HexStringToHex(string inputHex)
        {
            var resultantArray = new byte[inputHex.Length / 2];
            for (var i = 0; i < resultantArray.Length; i++)
            {
                resultantArray[i] = System.Convert.ToByte(inputHex.Substring(i * 2, 2), 16);
            }
            return resultantArray;
        }
        public static string Base64Encode(string str)
        {
            return System.Convert.ToBase64String(HexStringToHex(str));
        }
        private string GetTLV(int Tag, string sValue)
        {
            StringBuilder sb = new StringBuilder();
            byte[] bytValue = Encoding.UTF8.GetBytes(sValue);

            sb.Append(Tag.ToString("x2"));
            sb.Append(bytValue.Length.ToString("x2"));
            sb.Append(BitConverter.ToString(bytValue).ToLower().Replace("-", ""));
            return sb.ToString();
        }
        public static void ClearCache()
        {
            LoadedReports.Clear();
            atMessageBox.Show("Done");
        }
        public bool PrintOut(string sTransactionType, int iHdrid, int iSaleOrPurchaseType,bool blnPrintPreview,string sExportFileName="",int iDtlId = 0, string sPartyLedgerName = "", DateTime? logDate = null)
       {
            try
            {
                int iFormatID = 0;
                string sPrintFormat;
                string sProcedureName = GetProcedureName(sTransactionType);
                if (GlobalFunctions.blnFormatSelectionInPrint)
                {
                    if (HaveMultipleFormat(sTransactionType, iSaleOrPurchaseType) > 1)
                    {
                        SelectFormatView frm = new SelectFormatView(sPartyLedgerName);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            iFormatID = frm.iSelectedFormatID;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                InvoiceDesigner invoiceDesigner = GetCurrentFileFormat(sTransactionType, iSaleOrPurchaseType, iFormatID);
                #region Validations
                if (invoiceDesigner == null)
                {
                    if (sTransactionType == "POS Hold")
                    {
                        invoiceDesigner = GetCurrentFileFormat("POS", iSaleOrPurchaseType, iFormatID); // set POS format
                        if (invoiceDesigner != null)
                        {
                            UpdatePrintFormat(null, invoiceDesigner.FormatPath, sTransactionType, iSaleOrPurchaseType, iFormatID, invoiceDesigner.PrinterName);
                            invoiceDesigner = GetCurrentFileFormat(sTransactionType, iSaleOrPurchaseType, iFormatID);
                        }
                    }
                    if (invoiceDesigner == null)
                    {
                        invoiceDesigner = GetDefaultFileFormat(sTransactionType);
                    }
                    if (invoiceDesigner == null)
                    {
                        if (MessageBox.Show("Print Format Not Set do you want to set it Now!", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            sPrintFormat = setFormat(invoiceDesigner, sTransactionType, iSaleOrPurchaseType, iFormatID);
                            invoiceDesigner = GetCurrentFileFormat(sTransactionType, iSaleOrPurchaseType, iFormatID);
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                sPrintFormat = invoiceDesigner.FormatPath;

                if (sPrintFormat == "")
                {
                    if (MessageBox.Show("Print Format Not Set do you want to set it Now!", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        sPrintFormat = setFormat(invoiceDesigner, sTransactionType, iSaleOrPurchaseType, iFormatID);
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }

                if (!File.Exists(sPrintFormat))
                {
                    MessageBox.Show("Print File Not Found!");
                    return false;
                }
                #endregion
                int iFooterTable = 0;
                if (invoiceDesigner.ReportType == (int)ENReportType.RDLC)
                {
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", iHdrid));
                    if (iDtlId > 0)
                    {
                        if(sTransactionType == "Sales Agent Job")
                            sqlParameters.Add(new SqlParameter("AgentID", iDtlId));
                        else
                            sqlParameters.Add(new SqlParameter("DTLID", iDtlId));
                    }
                    if(logDate != null)
                        sqlParameters.Add(new SqlParameter("LogDate", logDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure(sProcedureName, sqlParameters);
                    
                    if(GlobalFunctions.blnNotesInRichTextFormat)
                    {
                        if (ds.Tables[0].Columns.Contains("HNotes") && ds.Tables[0].Rows[0]["HNotes"] != DBNull.Value)
                        {
                            ds.Tables[0].Rows[0]["HNotes"] = Rtf.ToHtml(ds.Tables[0].Rows[0]["HNotes"].ToString());
                        }
                    }
                    List<atReportParameter> entReportParameters = new List<atReportParameter>();
                    entReportParameters.Add(new atReportParameter("Address2", GlobalFunctions.sCompanyAddress2));
                    entReportParameters.Add(new atReportParameter("Address3", GlobalFunctions.sCompanyAddress3));
                    entReportParameters.Add(new atReportParameter("City", GlobalFunctions.sCompanyCity));
                    entReportParameters.Add(new atReportParameter("State", GlobalFunctions.sCompanyState));
                    entReportParameters.Add(new atReportParameter("Country", GlobalFunctions.sCompanyCountry));
                    entReportParameters.Add(new atReportParameter("PostalCode", GlobalFunctions.sCompanyPostalCode));
                    entReportParameters.Add(new atReportParameter("Telephone", GlobalFunctions.sCompanyTelephone));
                    entReportParameters.Add(new atReportParameter("Mobile", GlobalFunctions.sCompanyMobile));
                    entReportParameters.Add(new atReportParameter("Fax", GlobalFunctions.sCompanyFax));
                    entReportParameters.Add(new atReportParameter("Email", GlobalFunctions.sCompanyEmail));
                    entReportParameters.Add(new atReportParameter("WebSite", GlobalFunctions.sCompanyWebSite));
                    entReportParameters.Add(new atReportParameter("GSTNumber", GlobalFunctions.sCompanyGSTNumber));
                    entReportParameters.Add(new atReportParameter("VATNumber", GlobalFunctions.sCompanyVATNumber));
                    entReportParameters.Add(new atReportParameter("Tax1Number", GlobalFunctions.sCompanyTax1Number));
                    entReportParameters.Add(new atReportParameter("Tax2Number", GlobalFunctions.sCompanyTax2Number));
                    entReportParameters.Add(new atReportParameter("Tax3Number", GlobalFunctions.sCompanyTax3Number));

                    string sPartyName;
                    string sVoucherNo = "HVoucherNo";
                    
                    switch (sTransactionType)
                    {
                        case "Sales Invoice":
                        case "Sales Return":
                        case "POS":
                        case "Sales Order":
                        case "Sales Estimation":
                        case "Service Sales Invoice":
                        case "Service Sales Order":
                            sPartyName = ds.Tables[0].Rows[0]["HPartyName"].ToString();
                            break;
                        case "Purchase Invoice":
                        case "Purchase Return":
                        case "Purchase Order":
                        case "Purchase Estimation":
                        case "Serivce Purchase Invoice":
                        case "Service Purchase Order":
                            sPartyName = ds.Tables[0].Rows[0]["HSupplierName"].ToString();
                            break;
                        case "Debit Note":
                        case "Credit Note":
                            sPartyName = ds.Tables[0].Rows[0]["HSupplierOrPartyName"].ToString();
                            iFooterTable = 2;
                            break;
                        case "Production Receipt":
                        case "Production Order":
                            sVoucherNo = "VoucherNo";
                            sPartyName = "";
                            break;
                        default:
                            sPartyName = "";
                            break;
                    }
                    if (sPartyName != "")
                    {
                        if (GlobalFunctions.blnGenerateQRCodeWhilePrintingSalesInvoice)
                        {
                            
                            string sVNO = ds.Tables[0].Rows[0]["HVoucherNo"].ToString();
                            string sVoucherDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["HVoucherDate"]).ToString("yyyy-MM-ddTHH:mm:ssZ");
                            string sGrandTotal = ds.Tables[iFooterTable].Rows[0]["FGrandTotal"].ToString().ToDecimal().ToString("0.00");
                            string sVATTotal = ds.Tables[iFooterTable].Rows[0]["FVATAmount"].ToString().ToDecimal().ToString("0.00");

                            StringBuilder sb = new StringBuilder();
                            if (GlobalFunctions.blnBranchWiseQRCode)
                                sb.Append(GetTLV(1, GlobalFunctions.sLoginLocation));
                            else
                                sb.Append(GetTLV(1, GlobalFunctions.sCompanyName));
                            sb.Append(GetTLV(2, GlobalFunctions.sCompanyVATNumber));
                            sb.Append(GetTLV(3, sVoucherDate));
                            sb.Append(GetTLV(4, sGrandTotal));
                            sb.Append(GetTLV(5, sVATTotal));
                            string scode = System.Convert.ToBase64String(HexStringToHex(sb.ToString()));

                            string sQrPath = GenerateQrCode(scode, sTransactionType.Replace(" ", "") + " - " + sVNO);
                            if(GlobalFunctions.blnEInvoicingPhase2)
                            {
                                EInvoiceHDR ehdr = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == sVNO);
                                if(ehdr != null && ehdr.InvoiceSubType == "0100000" && ehdr.ACstate != "CLEARED")
                                {
                                    sQrPath = "";
                                }
                            }
                            entReportParameters.Add(new atReportParameter("QRPath", @"File://" + sQrPath));

                        }
                        else
                        {
                            entReportParameters.Add(new atReportParameter("QRPath", @"File://"));                        
                        }
                    }
                    
                    string sBRValue = ds.Tables[0].Columns.Contains(sVoucherNo) ? ds.Tables[0].Rows[0][sVoucherNo].ToString() : "";
                    string sBRPath = GenerateBarCode(sBRValue, sTransactionType.Replace(" ", "") + " - " + sBRValue);
                    entReportParameters.Add(new atReportParameter("BRPath", @"File://" + sBRPath));

                    
                    if (ds.Tables[iFooterTable].Columns.Contains("FAmountInArabic"))
                    {
                        string sGrandTotal = ds.Tables[iFooterTable].Rows[0]["FGrandTotal"].ToString().ToDecimal().ToString(GlobalFunctions.getFormatString(GlobalFunctions.CompanyNoofDecimals));
                        string sAmountInArabic = NumberToWords.GetWords(sGrandTotal, true, "OMR", (NumberToWords.Language)1);
                        foreach (DataRow dr in ds.Tables[iFooterTable].Rows)
                        {
                            dr["FAmountInArabic"] = sAmountInArabic;
                        }
                    }

                    PrinterSettings printersetting = new System.Drawing.Printing.PrinterSettings();

                    if (GlobalFunctions.blnPOSForRestaurants && sTransactionType == "POS Hold")
                    {
                        //Group wise printing
                        DataSet dsAll = ds.Copy();
                        foreach (var item in sdb.GroupWisePrinters)
                        {
                            if ((item.PrinterName ?? MessageKeys.MsgDefault) != MessageKeys.MsgDefault)
                                printersetting.PrinterName = item.PrinterName;
                            else if (invoiceDesigner.PrinterName != null && invoiceDesigner.PrinterName.Trim() != "")
                                printersetting.PrinterName = invoiceDesigner.PrinterName;

                            ds.Tables.Remove(ds.Tables["Table1"]);
                            List<DataRow> dataRows = dsAll.Tables["Table1"].AsEnumerable()
                                .Where(x => (int)x["GroupID"] == item.GroupID).ToList();
                            if (dataRows.Count == 0) continue;
                            DataTable dataTable = dataRows.CopyToDataTable();
                            dataTable.TableName = "Table1";
                            ds.Tables.Add(dataTable);
                            PrintRDLC(sTransactionType, ds, invoiceDesigner, sPrintFormat, blnPrintPreview, sExportFileName, entReportParameters, printersetting);
                        }
                    }
                    else
                    {
                        if (invoiceDesigner.PrinterName != null && invoiceDesigner.PrinterName.Trim() != "")
                        {
                            printersetting.PrinterName = invoiceDesigner.PrinterName;
                        }
                        PrintRDLC(sTransactionType, ds, invoiceDesigner, sPrintFormat, blnPrintPreview, sExportFileName, entReportParameters, printersetting);
                    }
                }
                else if (invoiceDesigner.ReportType == (int)ENReportType.Dotmatrix)
                {

                    LinePrint linePrint = new LinePrint();
                    if (sTransactionType == MessageKeys.MsgSalesInvoice)
                    {
                        linePrint.DotMatrixPrintSales(invoiceDesigner.PrinterName, iHdrid);
                        // linePrint.DotMatrixPrintSales2(invoiceDesigner.PrinterName, iHdrid);

                    }
                    else if (sTransactionType == MessageKeys.MsgPurchaseInvoice)
                    {
                        linePrint.DotMatrixPrintPurchase(invoiceDesigner.PrinterName, iHdrid);
                    }

                    // Company company = new Company();
                    // company = db.Companies.FirstOrDefault();
                    // SalesHDR salesHDR = new SalesHDR();
                    // salesHDR = db.SalesHDRs.Where(x => x.id ==iHdrid).FirstOrDefault();
                    // Customer customer = new Customer();
                    // AccountLedger accountLedger = new AccountLedger();
                    // Party party = new Party();
                    // PartyDTL partyDTL = new PartyDTL();
                    // accountLedger = db.AccountLedgers.Where(x => x.id == salesHDR.FK_CashAccountID).FirstOrDefault();
                    // party = db.Parties.Where(x => x.FK_Account == accountLedger.id).FirstOrDefault();
                    // partyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == party.id).FirstOrDefault();
                    // customer.Id = party.id;
                    // customer.Name = party.Name;
                    // customer.Address1 = partyDTL.Address1;
                    // customer.Address2 = partyDTL.Address2;
                    // customer.Address3 = partyDTL.Address3;
                    // customer.City = partyDTL.City;
                    // customer.PostalCode = partyDTL.PostalCode;
                    // customer.TelephoneNumber = partyDTL.TelephoneNumber;
                    // customer.MobileNumber = partyDTL.MobileNumber;
                    // customer.Email = partyDTL.Email;
                    // customer.State = partyDTL.State;
                    // customer.Country = partyDTL.Country;
                    // customer.Tax1No = partyDTL.Tax1No;
                    // customer.Tax2No = partyDTL.Tax2No;
                    // customer.Tax3No = partyDTL.Tax3No;
                    // List<SalesDTL> salesDTLs = new List<SalesDTL>();
                    // salesDTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == salesHDR.id).ToList();
                    // List<SalesAdjustment> salesAdjustments = new List<SalesAdjustment>();
                    // salesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == salesHDR.id).ToList();

                    //PrintSettings printSettings = new PrintSettings();
                    //printSettings.MethodToPrint(invoiceDesigner.FormatPath, company, salesHDR, customer, salesDTLs.Cast<object>().ToList(), salesAdjustments.Cast<object>().ToList());
                }
                else if (invoiceDesigner.ReportType == (int)ENReportType.CrystalReport)
                {
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", iHdrid));
                    if (logDate != null)
                        sqlParameters.Add(new SqlParameter("LogDate", logDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure(sProcedureName, sqlParameters);

                    switch (sTransactionType)
                    {
 
                        case "Debit Note":
                        case "Credit Note":
                            iFooterTable = 2;
                            break;     
                        default:
                            break;
                    }
                    if (ds.Tables[iFooterTable].Columns.Contains("FAmountInArabic"))
                    {
                        decimal dcGrandTotal = ds.Tables[iFooterTable].Rows[0]["FGrandTotal"].ToString().ToDecimal();
                        string sAmountInArabic = NumberToWords.GetWords(dcGrandTotal.ToString(GlobalFunctions.getFormatString(GlobalFunctions.CompanyNoofDecimals)), true, "OMR", (NumberToWords.Language)1);
                        foreach (DataRow dr in ds.Tables[iFooterTable].Rows)
                        {
                            dr["FAmountInArabic"] = sAmountInArabic;
                        }
                    }
                    
                    System.Drawing.Printing.PrinterSettings printersetting = new System.Drawing.Printing.PrinterSettings();
                    if (invoiceDesigner.PrinterName != null && invoiceDesigner.PrinterName.Trim() != "")
                    {
                        printersetting.PrinterName = invoiceDesigner.PrinterName;

                    }

                    #region QRCode
                    string sPartyName;
                    string sQRPath = "";

                    switch (sTransactionType)
                    {
                        case "Sales Invoice":
                        case "Sales Return":
                        case "POS":
                        case "Sales Order":
                        case "Sales Estimation":
                        case "Service Sales Invoice":
                        case "Service Sales Order":
                            sPartyName = ds.Tables[0].Rows[0]["HPartyName"].ToString();
                            break;
                        case "Purchase Invoice":
                        case "Purchase Return":
                        case "Purchase Order":
                        case "Purchase Estimation":
                        case "Serivce Purchase Invoice":
                        case "Service Purchase Order":
                            sPartyName = ds.Tables[0].Rows[0]["HSupplierName"].ToString();
                            break;
                        case "Debit Note":
                        case "Credit Note":
                            sPartyName = ds.Tables[0].Rows[0]["HSupplierOrPartyName"].ToString();
                            iFooterTable = 2;
                            break;
                        case "Production Receipt":
                        case "Production Order":
                            sPartyName = "";
                            break;
                        default:
                            sPartyName = "";
                            break;
                    }
                    if (sPartyName != "")
                    {
                        if (GlobalFunctions.blnGenerateQRCodeWhilePrintingSalesInvoice)
                        {

                            string sVNO = ds.Tables[0].Rows[0]["HVoucherNo"].ToString();
                            string sVoucherDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["HVoucherDate"]).ToString("yyyy-MM-ddTHH:mm:ssZ");
                            string sGrandTotal = ds.Tables[iFooterTable].Rows[0]["FGrandTotal"].ToString().ToDecimal().ToString("0.00");
                            string sVATTotal = ds.Tables[iFooterTable].Rows[0]["FVATAmount"].ToString().ToDecimal().ToString("0.00");

                            StringBuilder sb = new StringBuilder();
                            if (GlobalFunctions.blnBranchWiseQRCode)
                                sb.Append(GetTLV(1, GlobalFunctions.sLoginLocation));
                            else
                                sb.Append(GetTLV(1, GlobalFunctions.sCompanyName));
                            sb.Append(GetTLV(2, GlobalFunctions.sCompanyVATNumber));
                            sb.Append(GetTLV(3, sVoucherDate));
                            sb.Append(GetTLV(4, sGrandTotal));
                            sb.Append(GetTLV(5, sVATTotal));
                            string scode = System.Convert.ToBase64String(HexStringToHex(sb.ToString()));

                            sQRPath = GenerateQrCode(scode, sTransactionType.Replace(" ", "") + " - " + sVNO);
                            if (GlobalFunctions.blnEInvoicingPhase2)
                            {
                                EInvoiceHDR ehdr = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == sVNO);
                                if (ehdr != null && ehdr.InvoiceSubType == "0100000" && ehdr.ACstate != "CLEARED")
                                {
                                    sQRPath = "";
                                }
                            }                            
                            
                        }
                        
                    }
                    #endregion

                    PrintCrystalReport(sTransactionType, ds, printersetting, blnPrintPreview, invoiceDesigner.FormatPath, invoiceDesigner.TransactionTypeName, sQRPath);
                }
                return true;
            }
            catch(Exception ex)
            {
                ExceptionManager.Process(ex);
                return false;
            }
       }
        private ReportDocument GetLoadedReportDoc(string sReportPath)
        {
            if(LoadedReports.ContainsKey(sReportPath))
            {
                return LoadedReports[sReportPath];
            }    
            else
            {
                ReportDocument rptdoc = new ReportDocument();
                rptdoc.Load(sReportPath);
                LoadedReports.Add(sReportPath, rptdoc);
                return rptdoc;
            }
        }
        public void PrintCrystalReport(string sTransactionType, DataSet _DataSource, PrinterSettings _printerSettings, bool blnPrintPreview, string sReportPath,string sCaption, string sQRPath)
        {
            try
            {
                if (_DataSource == null) { throw new Exception(MessageKeys.MsgDataSourcePropertyCannotBeNull); }
                if (sReportPath == "") { throw new Exception(MessageKeys.MsgInvalidReportPath); }
                if (File.Exists(sReportPath) == false) { throw new Exception(MessageKeys.MsgReportFileNotFound); }
                ReportDocument rptdoc = GetLoadedReportDoc(sReportPath);
                //dtTables.WriteXml(Application.StartupPath + @"\Reports\" + sReportName + ".xml", XmlWriteMode.WriteSchema);
                //rptdoc.Load(sReportPath);  Mooved to GetLoadedReportDoc
                int i = 0;
                foreach (DataTable dt in _DataSource.Tables)
                {
                    rptdoc.Database.Tables[dt.TableName].SetDataSource(dt);
                    i++;
                }

                //rptdoc.VerifyDatabase();
                rptdoc.SetParameterValue("CompanyName", GlobalFunctions.sCompanyName);
                rptdoc.SetParameterValue("Address", GlobalFunctions.sCompanyAddress);
                rptdoc.SetParameterValue("Address2", GlobalFunctions.sCompanyAddress2);
                rptdoc.SetParameterValue("Address3", GlobalFunctions.sCompanyAddress3);
                rptdoc.SetParameterValue("City", GlobalFunctions.sCompanyCity);
                rptdoc.SetParameterValue("State", GlobalFunctions.sCompanyState);
                rptdoc.SetParameterValue("Country", GlobalFunctions.sCompanyCountry);
                rptdoc.SetParameterValue("PostalCode", GlobalFunctions.sCompanyPostalCode);
                rptdoc.SetParameterValue("Telephone", GlobalFunctions.sCompanyTelephone);
                rptdoc.SetParameterValue("Mobile", GlobalFunctions.sCompanyMobile);
                rptdoc.SetParameterValue("Fax", GlobalFunctions.sCompanyFax);
                rptdoc.SetParameterValue("Email", GlobalFunctions.sCompanyEmail);
                rptdoc.SetParameterValue("WebSite", GlobalFunctions.sCompanyWebSite);
                rptdoc.SetParameterValue("GSTNumber", GlobalFunctions.sCompanyGSTNumber);
                rptdoc.SetParameterValue("VATNumber", GlobalFunctions.sCompanyVATNumber);
                rptdoc.SetParameterValue("Tax1Number", GlobalFunctions.sCompanyTax1Number);
                rptdoc.SetParameterValue("Tax2Number", GlobalFunctions.sCompanyTax2Number);
                rptdoc.SetParameterValue("Tax3Number", GlobalFunctions.sCompanyTax3Number);
                if (sQRPath != "")
                {
                    bool isPresent = rptdoc.DataDefinition.ParameterFields
                        .Cast<ParameterFieldDefinition>()
                        .Any(p => p.Name == "QRPath");
                    if(isPresent)
                        rptdoc.SetParameterValue("QRPath", sQRPath);
                }
                if (blnPrintPreview)
                {
                    frmreport _frmRpt = new frmreport();
                    _frmRpt.Text = sCaption;
                    _frmRpt.rptdoc = rptdoc;
                    if (sTransactionType != "POS")
                    {
                        atACC.UI.NewDash.CreateNewPage(_frmRpt);
                    }
                    else
                    {
                        _frmRpt.ShowDialog();
                    }
                }
                else
                {
                    _printerSettings.DefaultPageSettings.Landscape = false;
                    rptdoc.PrintToPrinter(_printerSettings, _printerSettings.DefaultPageSettings, false);


                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void PrintRDLC(string sTransactionType, DataSet ds, InvoiceDesigner invoiceDesigner, string sPrintFormat, bool blnPrintPreview, string sExportFileName , List<atReportParameter> entReportParameters, PrinterSettings printersetting)
        {
            try
            {
                if (blnPrintPreview)
                {
                    atReportViewer rptV = new atReportViewer();
                    rptV.frmReportBase = null;
                    if (sExportFileName != "")
                    {
                        rptV.Hide();
                    }
                    rptV.Text = invoiceDesigner.TransactionTypeName;
                    if(GlobalFunctions.blnEInvoicingPhase2 && (sTransactionType == "Sales Invoice" || sTransactionType == "Sales Return" || sTransactionType == "POS"))
                    {
                        rptV.VoucherNo = ds.Tables[0].Rows[0]["HVoucherNo"].ToString();
                    }
                    rptV.ShowReport(sPrintFormat, ds, entReportParameters);
                    if (sExportFileName != "")
                    {
                        Byte[] mybytes = rptV.rptVwr.LocalReport.Render("PDF");
                        using (FileStream fs = File.Create(sExportFileName))
                        {
                            fs.Write(mybytes, 0, mybytes.Length);
                        }

                        rptV.Close();
                    }
                    if (sExportFileName == "")
                    {
                        if (sTransactionType == "POS" || sTransactionType == "POS Hold")
                            rptV.ShowDialog();
                        else
                            atACC.UI.NewDash.CreateNewPage(rptV);
                    }
                }
                else
                {
                    if (GlobalFunctions.blnShowPrintDialog)
                    {
                        atReportViewer rptV = new atReportViewer();
                        rptV.blnFromTransactions = true;
                        rptV.frmReportBase = null;
                        rptV.Visible = false;
                        rptV._printersett = printersetting;

                        rptV.ShowReport(sPrintFormat, ds, entReportParameters);


                    }
                    else
                    {
                        if (atLocalSettings.Default.ReverseSkipLines > 0)
                        {
                            LinePrint linePrint = new LinePrint();
                            linePrint.ReversePrint(atLocalSettings.Default.ReverseSkipLines);
                        }
                        DirectReportPrint rdlprint = new DirectReportPrint();
                        rdlprint.PrintReport(sPrintFormat, printersetting, ds, entReportParameters);
                    }
                }
            }
            catch(Exception ex) { throw ex; }
        }
        private string setFormat(InvoiceDesigner invoiceDesigner,string sTransactionType,int iSaleOrPurchaseType,int _iformatid)
       {
           OpenFileDialog openDlg = new OpenFileDialog();
           openDlg.InitialDirectory = @"D:\";
           openDlg.Title = "Browse Report Files";
           openDlg.CheckFileExists = true;
           openDlg.CheckPathExists = true;
           openDlg.DefaultExt = "rdlc";
           openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
           openDlg.FilterIndex = 2;
           openDlg.RestoreDirectory = true;
           openDlg.ReadOnlyChecked = true;
           openDlg.ShowReadOnly = true;
           if (openDlg.ShowDialog() == DialogResult.OK)
           {
               UpdatePrintFormat(invoiceDesigner, openDlg.FileName, sTransactionType, iSaleOrPurchaseType, _iformatid);
               return openDlg.FileName;
           }
           else
           {
               return "";
           }
       }
       private void UpdatePrintFormat(InvoiceDesigner _invoiceDesigner, string sFileName, string sTransactionType,int iSaleOrPurchaseType,int _iformatid, string sPrinterName="")
       {
           InvoiceDesigner invoiceDesigner;
           if (_invoiceDesigner == null)  // in case of New Format
           {
               invoiceDesigner = new InvoiceDesigner();
               invoiceDesigner.id = getMax();
           }
           else
           {
               invoiceDesigner = _invoiceDesigner;
           }
           invoiceDesigner.TransactionTypeName = sTransactionType;
           invoiceDesigner.SalesOrPurchaseType = iSaleOrPurchaseType;
           invoiceDesigner.ReportType = 0;
           invoiceDesigner.FormatPath = sFileName;
           invoiceDesigner.FormatID = _iformatid;
            invoiceDesigner.DbName = GlobalFunctions.DatabaseName;
            if (sPrinterName != "") invoiceDesigner.PrinterName = sPrinterName;
           if (invoiceDesigner.PrinterName == null) // Set Default Printer Name in Case of Printer Name is null
           {
               PrinterSettings printerName = new PrinterSettings();
               invoiceDesigner.PrinterName = printerName.PrinterName;
           }
           if (_invoiceDesigner == null)  // in case of New Format
           {
               sdb.InvoiceDesigners.AddObject(invoiceDesigner);
           }
           else
           {
               sdb.ObjectStateManager.ChangeObjectState(invoiceDesigner, EntityState.Modified);
           }

           sdb.SaveChanges();


       }
       private int getMax()
       {
           int iMax = 0;
           if (sdb.InvoiceDesigners.ToList().Count > 0)
           {
               iMax = sdb.InvoiceDesigners.Max(x => x.id);
           }
           return iMax + 1;
       }
       private string GetProcedureName(string sTransactionTypeName)
       {
           InvoiceDesignForm designForm = db.InvoiceDesignForms.Where(x => x.TransactionName == sTransactionTypeName).SingleOrDefault();
           return  designForm.ProcedureName;

       }
       private InvoiceDesigner GetCurrentFileFormat(string sTransactionTypeName, int iSaleOrPurchaseType,int _iFormatID)
       {
            return sdb.InvoiceDesigners.Where(x => (x.TransactionTypeName == sTransactionTypeName && x.SalesOrPurchaseType == iSaleOrPurchaseType
                && x.FormatID == _iFormatID
                && x.DbName == GlobalFunctions.DatabaseName
                )).Select(x => x).FirstOrDefault();
            //return sdb.InvoiceDesigners.Where(x => (x.TransactionTypeName == sTransactionTypeName && x.SalesOrPurchaseType == iSaleOrPurchaseType && x.ReportType == 0)).Select(x => x).SingleOrDefault();
        }
        private InvoiceDesigner GetDefaultFileFormat(string sTransactionName)
        {
            InvoiceDesignForm invoiceDesignerForm = db.InvoiceDesignForms.Where(x => x.TransactionName == sTransactionName).SingleOrDefault();
            if (invoiceDesignerForm == null)
            {
                atMessageBox.Show(MessageKeys.MsgInvoiceEntryNotFoundInMasterTablePleaseContactYourAdministrator);
                return null;
            }
            if (invoiceDesignerForm.MasFileRDLC == "")
            {
                atMessageBox.Show(MessageKeys.MsgMasterFileNameNotSetInMasterTablePleaseContactYourAdministrator);
                return null;
            }
            if (invoiceDesignerForm.TransactionType == 1 || invoiceDesignerForm.TransactionType == 2)
            {
                return new InvoiceDesigner
                {
                    ReportType = (int)ENReportType.RDLC,
                    FormatPath = Application.StartupPath + "\\ANI.PrintFormats\\MasFormats\\" + invoiceDesignerForm.MasFileRDLC
                };
            }
            else
            {
                return null;
            }
            
        }
        private int HaveMultipleFormat(string sTransactionTypeName, int iSaleOrPurchaseType)
        {
            return sdb.InvoiceDesigners.Where(x => (x.TransactionTypeName == sTransactionTypeName && x.SalesOrPurchaseType == iSaleOrPurchaseType
               )).Select(x=>x.id).Count();

        }

    }
}
