using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Invoice;
using ZXing;
using ZXing.QrCode;
using static System.Net.Mime.MediaTypeNames;
using System.Collections.Generic;
using Org.BouncyCastle.Utilities.Bzip2;
using java.util;
using java.rmi.server;

namespace ZatcaEaseOnboard
{
    public class ZatcaSigner
    {
        private string GenerateQrCode(string sQrCode, string sVNo)
        {
            try
            {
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

                string sPath = Environment.CurrentDirectory + "\\QrCode";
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
        
        public void UpdateInvoiceLogAndStatus(string log, string status, string VoucherNo)
        {
            DBManager db = new DBManager();
            if (log.Length > 8000) log = log.Substring(0, 8000);
            if (status.Length > 100) status = status.Substring(0, 100);
            db.ExecuteUpdate("update TB_ANI_EInvoiceHDR set OutLog='" + Base64.Base64Encode(log) + "' , ACstate='" + status + "' where VoucherNo='" + VoucherNo + "'");
        }
        

        public void UpdateInvoiceFields(string InvoiceHash, string PInvoiceHash, string Qrc, string UUID, 
            string binaryToken, string secret, string VoucherNo)
        {
            DBManager db = new DBManager();
            db.ExecuteUpdate("update TB_ANI_EInvoiceHDR set InvHash='" + InvoiceHash +
                "', PIH='" + PInvoiceHash +
                "', QRC='" + Qrc +
                "', UUID='" + UUID +
                //"', SignedInvoice=N'" + Base64.Base64Encode(signedInvoice) +
                "', BinaryToken='" + binaryToken +
                "', SecretKey='" + secret +
                "' where VoucherNo='" + VoucherNo + "' ");
            
        }


        public string getInvoiceHashFromXML(XmlDocument doc)
        {
            string xml = doc.OuterXml;

            string[] splits = xml.Split("<ds:DigestValue>");
            for (int i = 0; i < splits.Length; i++)
            {
                string[] sp = splits[i].Split("</ds:DigestValue>");
                if (sp.Length > 1)
                {
                    return (sp[0]);
                }

            }
            return "";
        }
        private string GetPIH(DBManager db, string sId)
        {
            string res = "";
            int iTryCount = 0;
            do
            {
                res = db.ExecuteScalar("select top 1 isnull(InvHash,'-1') from tb_ani_einvoicehdr where id < " + sId +
                    " order by id desc");
                if (res == "") // No record
                {
                    res = "URx2IseW59l5DDemlSb9qdUf+Le50n1uWFa6XPz9fAE=";
                }
                else if (res == "-1") // null
                {
                    res = "";
                    Thread.Sleep(200);
                }
                iTryCount++;
            } while (res == "" && iTryCount < 1000);
            return res;
        }
        private string GetCountryCode(string sName)
        {
            return (sName?.Trim().ToUpperInvariant()) switch
            {
                "SAUDI ARABIA" => "SA",
                "UNITED ARAB EMIRATES" => "AE",
                "INDIA" => "IN",
                "UNITED STATES" => "US",
                "UNITED KINGDOM" => "GB",
                "GERMANY" => "DE",
                "FRANCE" => "FR",
                "ITALY" => "IT",
                "SPAIN" => "ES",
                "NETHERLANDS" => "NL",
                "BELGIUM" => "BE",
                "SWITZERLAND" => "CH",
                "AUSTRIA" => "AT",
                "CANADA" => "CA",
                "AUSTRALIA" => "AU",
                "NEW ZEALAND" => "NZ",
                "CHINA" => "CN",
                "JAPAN" => "JP",
                "SOUTH KOREA" => "KR",
                "SINGAPORE" => "SG",
                "MALAYSIA" => "MY",
                "THAILAND" => "TH",
                "INDONESIA" => "ID",
                "PAKISTAN" => "PK",
                "BANGLADESH" => "BD",
                "SRI LANKA" => "LK",
                "NEPAL" => "NP",
                "QATAR" => "QA",
                "KUWAIT" => "KW",
                "BAHRAIN" => "BH",
                "OMAN" => "OM",
                "EGYPT" => "EG",
                "JORDAN" => "JO",
                "LEBANON" => "LB",
                "TURKEY" => "TR",
                "SOUTH AFRICA" => "ZA",
                "BRAZIL" => "BR",
                "MEXICO" => "MX",
                "RUSSIA" => "RU",
                _ => "",
            };
        }
        private string NormalizeXml(string xml)
        {
            // Load XML into XmlDocument
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.PreserveWhitespace = true; // Preserve whitespace
            xmlDoc.LoadXml(xml);

            // Normalize by re-saving in a consistent format
            using (var stringWriter = new System.IO.StringWriter())
            using (var xmlTextWriter = new XmlTextWriter(stringWriter))
            {
                xmlTextWriter.Formatting = Formatting.None; // No extra whitespace/indents
                xmlDoc.WriteTo(xmlTextWriter);
                return stringWriter.ToString();
            }
        }
        public async Task SignInvoice(string VoucherNo, bool isXmlOnly = false)
        {
            if (true)//(AppSettings.ZatcaFace.Trim().Equals("2"))
            {
                JObject standard_egs = JObject.Parse(File.ReadAllText(Environment.CurrentDirectory + "\\ZATCA\\standard_egs.json"));
                JObject simplified_egs = JObject.Parse(File.ReadAllText(Environment.CurrentDirectory + "\\ZATCA\\simplified_egs.json"));

                string uuid = Guid.NewGuid().ToString();
                string PreviousInvoiceHash = "";
                DateTime dtime = DateTime.Now;
                string certificate_content = "";
                string binarytoken = string.Empty;
                string private_key = "";
                string secret = "";
                //set constr

                DBManager db = new DBManager();
                DataTable dHDRtable = db.ExecuteSelection("select * from TB_ANI_EInvoiceHDR where VoucherNo='" + VoucherNo + "'");
                DataTable dDTLtable = db.ExecuteSelection("select * from TB_ANI_EInvoiceDTL where VoucherNo='" + VoucherNo + "'");
                string sCRNo = db.ExecuteScalar("select GSTNumber from TB_ADM_Company");
                string sPaymentCode = "30";

                if (dHDRtable.Rows.Count != 0)
                {
                    string InvoiceType = dHDRtable.Rows[0]["InvoiceType"].ToString();
                    string InvoiceSubType = dHDRtable.Rows[0]["InvoiceSubType"].ToString();
                    dtime = DateTime.Parse(dHDRtable.Rows[0]["VoucherDate"].ToString());
                    PreviousInvoiceHash = dHDRtable.Rows[0]["PIH"].ToString();
                    if(isXmlOnly) 
                        uuid = dHDRtable.Rows[0]["UUID"].ToString();

                    if (InvoiceSubType.Trim().StartsWith("01"))
                    {
                        //tax invoice                        

                        certificate_content = Base64.Base64Decode(standard_egs["PROFUCTION_BINARY_TOKEN"].ToString().Trim());
                        private_key = standard_egs["PRIVATE_KEY"].ToString().Replace("-----BEGIN EC PRIVATE KEY-----", "").Replace("\n", "").Replace("\r", "").Replace("-----END EC PRIVATE KEY-----", ""); ;
                        secret = standard_egs["PRODUCTION_SECRET"].ToString();
                        binarytoken = Base64.Base64Decode(standard_egs["PROFUCTION_BINARY_TOKEN"].ToString().Trim());
                        ZatcaEaseOnboard.PrivateKey = standard_egs["PRIVATE_KEY"].ToString();
                        ZatcaEaseOnboard.PublicKey = standard_egs["PUBLIC_KEY"].ToString();
                    }
                    else
                    {
                        //simplified
                        certificate_content = Base64.Base64Decode(simplified_egs["PROFUCTION_BINARY_TOKEN"].ToString().Trim());
                        private_key = simplified_egs["PRIVATE_KEY"].ToString().Replace("-----BEGIN EC PRIVATE KEY-----", "").Replace("\n", "").Replace("\r", "").Replace("-----END EC PRIVATE KEY-----", "");
                        secret = simplified_egs["PRODUCTION_SECRET"].ToString();
                        binarytoken = Base64.Base64Decode(simplified_egs["PROFUCTION_BINARY_TOKEN"].ToString().Trim());
                        ZatcaEaseOnboard.PrivateKey = simplified_egs["PRIVATE_KEY"].ToString();
                        ZatcaEaseOnboard.PublicKey = simplified_egs["PUBLIC_KEY"].ToString();
                    }

                    if (InvoiceType.Trim().Equals("388"))
                    {
                        //preare invoice
                        //step1 populate items
                        InvoiceLine il = new InvoiceLine();
                        for (int i = 0; i < dDTLtable.Rows.Count; i++)
                        {
                            il.addItem(dDTLtable.Rows[i]["ProductName"].ToString().Trim(), 
                                double.Parse(dDTLtable.Rows[i]["Rate"].ToString().Trim()), 
                                double.Parse(dDTLtable.Rows[i]["Qty"].ToString().Trim()), 
                                double.Parse(dDTLtable.Rows[i]["Discount"].ToString().Trim()),
                                double.Parse(dDTLtable.Rows[i]["Vat"].ToString().Trim()),
                                double.Parse(dDTLtable.Rows[i]["Net"].ToString().Trim())
                                );
                        }
                        //End Populate items
                        //work with profile section
                        Profile prf = new Profile();
                        prf.PROFILEID = dHDRtable.Rows[0]["VoucherNo"].ToString().Trim();
                        prf.INVOICETYPECODE = dHDRtable.Rows[0]["InvoiceType"].ToString().Trim();
                        prf.INVOICESUBTYPECODE = dHDRtable.Rows[0]["InvoiceSubType"].ToString().Trim();
                        prf.ISSUEDATE = dtime;
                        prf.ISSUETIME = dtime;
                        prf.UUID = uuid;
                        prf.PIH = PreviousInvoiceHash;
                        //end Profile
                        //work with Accounting Supplier Party
                        AccountingSupplierParty asParty = new AccountingSupplierParty();
                        asParty.SCHEMEID = "CRN";
                        asParty.SCHEMEIDNO = sCRNo;
                        asParty.BUILDINGNO = dHDRtable.Rows[0]["SellerBuildingNo"].ToString().Trim();
                        asParty.CITYNAME = dHDRtable.Rows[0]["SellerCityName"].ToString().Trim();
                        asParty.CITYSUBDIVISION = dHDRtable.Rows[0]["SellerCitySubDivisionName"].ToString().Trim();
                        asParty.COMPANYID = dHDRtable.Rows[0]["SellerVATNo"].ToString().Trim();
                        asParty.COUNTRYSUBENTITY = dHDRtable.Rows[0]["SellerCountrySubentity"].ToString().Trim();
                        asParty.PLOTIDENTIFICATION = dHDRtable.Rows[0]["SellerPlotIdentification"].ToString().Trim();
                        asParty.POSTALZONE = dHDRtable.Rows[0]["SellerPostalZone"].ToString().Trim();
                        asParty.REGISTRATIONNAME = dHDRtable.Rows[0]["SellerRegistrationName"].ToString().Trim();
                        asParty.STREETNAME = dHDRtable.Rows[0]["SellerStreetName"].ToString().Trim();
                        //end 
                        //work with accounting Customer Party
                        AccountingCustomerParty acParty = null;
                        if (InvoiceSubType.Trim().StartsWith("01"))
                        {
                            acParty = new AccountingCustomerParty();
                            acParty.CITY = dHDRtable.Rows[0]["BuyerCityName"].ToString().Trim();
                            acParty.ADDITIONALSTREETNAME = dHDRtable.Rows[0]["BuyerAddStreetName"].ToString().Trim();
                            acParty.BUILDINGNO = dHDRtable.Rows[0]["BuyerBuildingNo"].ToString().Trim();
                            acParty.CITYSUBDIVISION = dHDRtable.Rows[0]["BuyerDistrictName"].ToString().Trim();
                            acParty.COUNTRYSUBENTITY = dHDRtable.Rows[0]["BuyerCitySubDivisionName"].ToString().Trim();
                            acParty.COUNTRYCODE = GetCountryCode(dHDRtable.Rows[0]["BuyerCountryName"].ToString().Trim());
                            acParty.PLOTIDENTIFICATION = dHDRtable.Rows[0]["BuyerPlotIdentification"].ToString().Trim();
                            acParty.POSTALZONE = dHDRtable.Rows[0]["BuyerPostalZone"].ToString().Trim();
                            acParty.REGISTRATIONNAME = dHDRtable.Rows[0]["BuyerContactName"].ToString().Trim();
                            acParty.SCHEME = "CRN";
                            acParty.SCHEMEID = "";
                            acParty.STREETNAME = dHDRtable.Rows[0]["BuyerStreetName"].ToString().Trim();
                            acParty.COMPANY_ID = dHDRtable.Rows[0]["BuyerVATNo"].ToString().Trim();
                        }
                        //end
                        TaxInvoice inv = new TaxInvoice();
                        inv.InvoiceLine = il;
                        inv.AccountingSupplierParty = asParty;
                        if (acParty != null)
                            inv.AccountingCustomerParty = acParty;
                        else if(!isXmlOnly)
                            inv.AccountingCustomerParty = null;
                        inv.Profile = prf;
                        inv.IsExport = prf.INVOICESUBTYPECODE == "0100100";
                        inv.init(dtime, dtime, sPaymentCode);
                        string xml = inv.getSignedTaxInvoiceXML();

                        XmlDocument invoice = new XmlDocument();
                        try
                        {                            
                            invoice.LoadXml(xml);                            
                        }
                        catch(Exception ex)
                        {
                            throw new Exception(ex.Message, new Exception(xml));
                        }

                        SignResult result = ZatcaEaseOnboard.SignDocument(invoice, certificate_content, private_key);
                        XmlDocument SignedInvoice = new XmlDocument();
                        if (result.IsValid)
                        {
                            //SignedInvoice = result.SignedEInvoice;
                            SignedInvoice.PreserveWhitespace = true;
                            result.SignedEInvoice.PreserveWhitespace = true;
                            SignedInvoice.LoadXml(result.SignedEInvoice.OuterXml);

                            //Save Signed Invoice File In Application Path
                            if (!Directory.Exists("INVOICES"))
                            {
                                Directory.CreateDirectory("INVOICES");
                            }
                            if (File.Exists("INVOICES/" + VoucherNo + ".xml"))
                            {
                                File.Delete("INVOICES/" + VoucherNo + ".xml");
                            }
                            File.WriteAllText("INVOICES/" + VoucherNo + ".xml", result.SignedEInvoice.OuterXml);

                            QRResult invoice_qr = ZatcaEaseOnboard.GenerateEInvoiceQRCode(SignedInvoice);
                            //invoice_qr.SaveQRToFile("INVOICES/" + VoucherNo + ".qr");
                            //QRCodeGenerator.GetQrCodeImage(invoice_qr.QR).Save("INVOICES/" + VoucherNo + ".jpg", ImageFormat.Jpeg);
                            GenerateQrCode(invoice_qr.QR, "SalesInvoice - " +  VoucherNo);
                            GenerateQrCode(invoice_qr.QR, "POS - " + VoucherNo);

                            if (!isXmlOnly)
                            {
                                HashResult invoice_hash = ZatcaEaseOnboard.GenerateEInvoiceHashing(SignedInvoice);

                                //File.WriteAllText("INVOICES/" + VoucherNo + ".hash", invoice_hash.Hash);
                                UpdateInvoiceFields(invoice_hash.Hash, PreviousInvoiceHash, invoice_qr.QR, uuid, binarytoken, secret, VoucherNo);
                            }
                        }
                        else
                        {
                            if (certificate_content == "")
                                throw new Exception("certificate_content is blank");

                            else if (private_key == "")
                                throw new Exception("private_key is blank");

                            else if (secret == "")
                                throw new Exception("secret is blank");

                            else if (binarytoken == "")
                                throw new Exception("binarytoken is blank");

                            else if (ZatcaEaseOnboard.PrivateKey == "")
                                throw new Exception("ZatcaEaseOnboard.PrivateKey is blank");

                            else if (ZatcaEaseOnboard.PublicKey == "")
                                throw new Exception("ZatcaEaseOnboard.PublicKey is blank");

                            else
                                throw new Exception(result.ErrorMessage);
                        }



                    }
                    
                    else if (InvoiceType.Trim().Equals("381"))
                    {
                        //preare Credit Note
                        //step1 populate items
                        
                        InvoiceLine il = new InvoiceLine();
                        for (int i = 0; i < dHDRtable.Rows.Count; i++)
                        {
                            il.addItem(dDTLtable.Rows[i]["ProductName"].ToString().Trim(),
                                double.Parse(dDTLtable.Rows[i]["Rate"].ToString().Trim()),
                                double.Parse(dDTLtable.Rows[i]["Qty"].ToString().Trim()),
                                double.Parse(dDTLtable.Rows[i]["Discount"].ToString().Trim()),
                                double.Parse(dDTLtable.Rows[i]["Vat"].ToString().Trim()),
                                double.Parse(dDTLtable.Rows[i]["Net"].ToString().Trim())
                                );
                        }
                        il.InstructionNote = "Customer Rejected The goods";
                        //End Populate items
                        //work with profile section
                        Profile prf = new Profile();
                        prf.PROFILEID = dHDRtable.Rows[0]["VoucherNo"].ToString().Trim();
                        prf.INVOICETYPECODE = dHDRtable.Rows[0]["InvoiceType"].ToString().Trim();
                        prf.INVOICESUBTYPECODE = dHDRtable.Rows[0]["InvoiceSubType"].ToString().Trim();
                        prf.ISSUEDATE = dtime;
                        prf.ISSUETIME = dtime;
                        prf.UUID = uuid;
                        prf.PIH = PreviousInvoiceHash;
                        prf.INVOICE_REFERENCE = dHDRtable.Rows[0]["RefVoucherNo"].ToString().Trim();
                        //end Profile
                        //work with Accounting Supplier Party
                        AccountingSupplierParty asParty = new AccountingSupplierParty();
                        asParty.SCHEMEID = "CRN";
                        asParty.SCHEMEIDNO = sCRNo;
                        asParty.BUILDINGNO = dHDRtable.Rows[0]["SellerBuildingNo"].ToString().Trim();
                        asParty.CITYNAME = dHDRtable.Rows[0]["SellerCityName"].ToString().Trim();
                        asParty.CITYSUBDIVISION = dHDRtable.Rows[0]["SellerCitySubDivisionName"].ToString().Trim();
                        asParty.COMPANYID = dHDRtable.Rows[0]["SellerVATNo"].ToString().Trim();
                        asParty.COUNTRYSUBENTITY = dHDRtable.Rows[0]["SellerCountrySubentity"].ToString().Trim();
                        asParty.PLOTIDENTIFICATION = dHDRtable.Rows[0]["SellerPlotIdentification"].ToString().Trim();
                        asParty.POSTALZONE = dHDRtable.Rows[0]["SellerPostalZone"].ToString().Trim();
                        asParty.REGISTRATIONNAME = dHDRtable.Rows[0]["SellerRegistrationName"].ToString().Trim();
                        asParty.STREETNAME = dHDRtable.Rows[0]["SellerStreetName"].ToString().Trim();
                        //end 
                        //work with accounting Customer Party
                        AccountingCustomerParty acParty = null;
                        if (InvoiceSubType.Trim().StartsWith("01"))
                        {
                            acParty = new AccountingCustomerParty();
                            acParty.CITY = dHDRtable.Rows[0]["BuyerCityName"].ToString().Trim();
                            acParty.ADDITIONALSTREETNAME = dHDRtable.Rows[0]["BuyerAddStreetName"].ToString().Trim();
                            acParty.BUILDINGNO = dHDRtable.Rows[0]["BuyerBuildingNo"].ToString().Trim();
                            acParty.CITYSUBDIVISION = dHDRtable.Rows[0]["BuyerDistrictName"].ToString().Trim();
                            acParty.COUNTRYSUBENTITY = dHDRtable.Rows[0]["BuyerStreetName"].ToString().Trim();
                            acParty.PLOTIDENTIFICATION = dHDRtable.Rows[0]["BuyerPlotIdentification"].ToString().Trim();
                            acParty.POSTALZONE = dHDRtable.Rows[0]["BuyerPostalZone"].ToString().Trim();
                            acParty.REGISTRATIONNAME = dHDRtable.Rows[0]["BuyerContactName"].ToString().Trim();
                            acParty.SCHEME = "CRN";
                            acParty.SCHEMEID = "";
                            acParty.STREETNAME = dHDRtable.Rows[0]["BuyerStreetName"].ToString().Trim();
                            acParty.COMPANY_ID = dHDRtable.Rows[0]["BuyerVATNo"].ToString().Trim();
                        }
                        //end
                        TaxInvoice inv = new TaxInvoice();
                        inv.InvoiceLine = il;
                        inv.AccountingSupplierParty = asParty;
                        if(acParty != null) 
                            inv.AccountingCustomerParty = acParty;
                        else if (!isXmlOnly)
                            inv.AccountingCustomerParty = null;
                        inv.Profile = prf;
                        inv.IsExport = prf.INVOICESUBTYPECODE == "0100100";
                        inv.init(dtime, dtime, dHDRtable.Rows[0]["PaymentMeansCode"].ToString().Trim());
                        string xml = inv.getSignedTaxInvoiceXML();
                        
                        XmlDocument invoice = new XmlDocument();
                        invoice.LoadXml(xml);

                        SignResult result = ZatcaEaseOnboard.SignDocument(invoice, certificate_content, private_key);
                        XmlDocument SignedInvoice = new XmlDocument();
                        if (result.IsValid)
                        {
                            //SignedInvoice = result.SignedEInvoice;
                            SignedInvoice.PreserveWhitespace = true;
                            result.SignedEInvoice.PreserveWhitespace = true;
                            SignedInvoice.LoadXml(result.SignedEInvoice.OuterXml);

                            //Save Signed Invoice File In Application Path
                            if (!Directory.Exists("INVOICES"))
                            {
                                Directory.CreateDirectory("INVOICES");
                            }
                            if (File.Exists("INVOICES/" + VoucherNo + ".xml"))
                            {
                                File.Delete("INVOICES/" + VoucherNo + ".xml");
                            }
                           
                            File.WriteAllText("INVOICES/" + VoucherNo + ".xml", result.SignedEInvoice.OuterXml);

                            
                            QRResult invoice_qr = ZatcaEaseOnboard.GenerateEInvoiceQRCode(SignedInvoice);
                            //invoice_qr.SaveQRToFile("INVOICES/" + VoucherNo + ".qr");
                            //QrcodeGenerator.GetQrCodeImage(invoice_qr.QR).Save("INVOICES/" + VoucherNo + ".jpg", ImageFormat.Jpeg);
                            GenerateQrCode(invoice_qr.QR, "SalesReturn - " + VoucherNo);

                            if (!isXmlOnly)
                            {
                                HashResult invoice_hash = ZatcaEaseOnboard.GenerateEInvoiceHashing(SignedInvoice);

                                //File.WriteAllText("INVOICES/" + VoucherNo + ".hash", invoice_hash.Hash);
                                UpdateInvoiceFields(invoice_hash.Hash, PreviousInvoiceHash, invoice_qr.QR, uuid, binarytoken, secret, VoucherNo);
                            }
                        }
                        else
                        {
                            if (certificate_content == "")
                                throw new Exception("certificate_content is blank");

                            else if (private_key == "")
                                throw new Exception("private_key is blank");

                            else if (secret == "")
                                throw new Exception("secret is blank");

                            else if (binarytoken == "")
                                throw new Exception("binarytoken is blank");

                            else if (ZatcaEaseOnboard.PrivateKey == "")
                                throw new Exception("ZatcaEaseOnboard.PrivateKey is blank");

                            else if (ZatcaEaseOnboard.PublicKey == "")
                                throw new Exception("ZatcaEaseOnboard.PublicKey is blank");

                            else
                                throw new Exception(result.ErrorMessage);
                        }

                    }
                    else if (InvoiceType.Trim().Equals("383"))
                    {
                        //    //preare Debit Note
                        //    //step1 populate items
                        //    InvoiceLine il = new InvoiceLine();
                        //    for (int i = 0; i < dHDRtable.Rows.Count; i++)
                        //    {
                        //        il.addItem(dDTLtable.Rows[i]["ProductName"].ToString().Trim(),
                        //            double.Parse(dDTLtable.Rows[i]["Rate"].ToString().Trim()),
                        //            double.Parse(dDTLtable.Rows[i]["Qty"].ToString().Trim()),
                        //            double.Parse(dDTLtable.Rows[i]["Discount"].ToString().Trim()),
                        //            double.Parse(dDTLtable.Rows[i]["Vat"].ToString().Trim()),
                        //            double.Parse(dDTLtable.Rows[i]["Net"].ToString().Trim())
                        //            );
                        //    }
                        //    il.InstructionNote = "Unwanted goods";
                        //    //End Populate items
                        //    //work with profile section
                        //    Profile prf = new Profile();
                        //    prf.PROFILEID = dHDRtable.Rows[0]["VoucherNo"].ToString().Trim();
                        //    prf.INVOICETYPECODE = dHDRtable.Rows[0]["InvoiceType"].ToString().Trim();
                        //    prf.INVOICESUBTYPECODE = dHDRtable.Rows[0]["InvoiceSubType"].ToString().Trim();
                        //    prf.ISSUEDATE = dtime;
                        //    prf.ISSUETIME = dtime;
                        //    prf.UUID = uuid;
                        //    prf.PIH = PreviousInvoiceHash;
                        //    prf.INVOICE_REFERENCE = dHDRtable.Rows[0]["LF"].ToString().Trim();
                        //    //end Profile
                        //    //work with Accounting Supplier Party
                        //    AccountingSupplierParty asParty = new AccountingSupplierParty();
                        //    asParty.SCHEMEID = "CRN";
                        //    asParty.SCHEMEIDNO = sCRNo;
                        //    asParty.BUILDINGNO = dHDRtable.Rows[0]["SellerBuildingNo"].ToString().Trim();
                        //    asParty.CITYNAME = dHDRtable.Rows[0]["SellerCityName"].ToString().Trim();
                        //    asParty.CITYSUBDIVISION = dHDRtable.Rows[0]["SellerCitySubDivisionName"].ToString().Trim();
                        //    asParty.COMPANYID = dHDRtable.Rows[0]["SellerVATNo"].ToString().Trim();
                        //    asParty.COUNTRYSUBENTITY = dHDRtable.Rows[0]["SellerCountrySubentity"].ToString().Trim();
                        //    asParty.PLOTIDENTIFICATION = dHDRtable.Rows[0]["SellerPlotIdentification"].ToString().Trim();
                        //    asParty.POSTALZONE = dHDRtable.Rows[0]["SellerPostalZone"].ToString().Trim();
                        //    asParty.REGISTRATIONNAME = dHDRtable.Rows[0]["SellerRegistrationName"].ToString().Trim();
                        //    asParty.STREETNAME = dHDRtable.Rows[0]["SellerStreetName"].ToString().Trim();
                        //    //end 
                        //    //work with accounting Customer Party
                        //    AccountingCustomerParty acParty = null;
                        //    if (InvoiceSubType.Trim().StartsWith("01"))
                        //    {
                        //        acParty = new AccountingCustomerParty();
                        //        acParty.CITY = dHDRtable.Rows[0]["BuyerCityName"].ToString().Trim();
                        //        acParty.ADDITIONALSTREETNAME = dHDRtable.Rows[0]["BuyerAddStreetName"].ToString().Trim();
                        //        acParty.BUILDINGNO = dHDRtable.Rows[0]["BuyerBuildingNo"].ToString().Trim();
                        //        acParty.CITYSUBDIVISION = dHDRtable.Rows[0]["BuyerCitySubDivisionName"].ToString().Trim();
                        //        acParty.COUNTRYSUBENTITY = dHDRtable.Rows[0]["BuyerDistrictName"].ToString().Trim();
                        //        acParty.COUNTRYCODE = GetCountryCode(dHDRtable.Rows[0]["BuyerCountryName"].ToString().Trim());
                        //        acParty.PLOTIDENTIFICATION = dHDRtable.Rows[0]["BuyerPlotIdentification"].ToString().Trim();
                        //        acParty.POSTALZONE = dHDRtable.Rows[0]["BuyerPostalZone"].ToString().Trim();
                        //        acParty.REGISTRATIONNAME = dHDRtable.Rows[0]["BuyerContactName"].ToString().Trim();
                        //        //acParty.SCHEME = "CRN";
                        //        //acParty.SCHEMEID = dHDRtable.Rows[0]["BuyerVATNo"].ToString().Trim();
                        //        acParty.STREETNAME = dHDRtable.Rows[0]["BuyerStreetName"].ToString().Trim();
                        //        acParty.COMPANY_ID = dHDRtable.Rows[0]["BuyerVATNo"].ToString().Trim();
                        //    }
                        //    //end
                        //    TaxInvoice inv = new TaxInvoice();
                        //    inv.InvoiceLine = il;
                        //    inv.AccountingSupplierParty = asParty;
                        //    if (acParty != null) inv.AccountingCustomerParty = acParty;
                        //    inv.Profile = prf;
                        //    inv.init(dtime, dtime, sPaymentCode);

                        //    string xml = inv.getSignedTaxInvoiceXML();
                        //    XmlDocument invoice = new XmlDocument();
                        //    invoice.LoadXml(xml);

                        //    SignResult result = ZatcaEaseOnboard.SignDocument(invoice, certificate_content, private_key);
                        //    XmlDocument SignedInvoice = null;
                        //    if (result.IsValid)
                        //    {
                        //        SignedInvoice = result.SignedEInvoice;




                        //        //Save Signed Invoice File In Application Path
                        //        if (!Directory.Exists("INVOICES"))
                        //        {
                        //            Directory.CreateDirectory("INVOICES");
                        //        }
                        //        if (File.Exists("INVOICES/" + VoucherNo + ".xml"))
                        //        {
                        //            File.Delete("INVOICES/" + VoucherNo + ".xml");
                        //        }
                        //        File.WriteAllText("INVOICES/" + VoucherNo + ".xml", result.SignedEInvoice.OuterXml);


                        //        QRResult invoice_qr = ZatcaEaseOnboard.GenerateEInvoiceQRCode(SignedInvoice);
                        //        //invoice_qr.SaveQRToFile("INVOICES/" + VoucherNo + ".qr");

                        //        //QrcodeGenerator.GetQrCodeImage(invoice_qr.QR).Save("INVOICES/" + VoucherNo + ".jpg", ImageFormat.Jpeg);
                        //        GenerateQrCode(invoice_qr.QR, VoucherNo);
                        //        HashResult invoice_hash = ZatcaEaseOnboard.GenerateEInvoiceHashing(SignedInvoice);

                        //        //File.WriteAllText("INVOICES/" + VoucherNo + ".hash", invoice_hash.Hash);
                        //        UpdateInvoiceFields(invoice_hash.Hash, PreviousInvoiceHash, invoice_qr.QR, uuid, VoucherNo);



                        //        ZatcaEgsOperations egsOperations = new ZatcaEgsOperations();
                        //        if (InvoiceSubType.Trim().StartsWith("01"))
                        //        {
                        //            //tax invoice
                        //            ApiEvents evt = new ApiEvents();
                        //            evt.Complete += Standard_Complete;
                        //            evt.Error += Standard_Error;
                        //            await egsOperations.ClearInvoiceAsync(SignedInvoice, invoice_hash.Hash, uuid, VoucherNo, binarytoken, secret, evt);
                        //        }
                        //        else
                        //        {
                        //            //simplified 
                        //            ApiEvents evt = new ApiEvents();
                        //            evt.Complete += Simplified_Complete;
                        //            evt.Error += Simplified_Error;
                        //            await egsOperations.ReportInvoiceAsync(SignedInvoice, invoice_hash.Hash, uuid, VoucherNo, binarytoken, secret, evt);
                        //        }


                        //    }

                    }
                }
                else
                {

                }
            }

        }
        public async Task SubmitInvoice(string VoucherNo)
        {
            DBManager db = new DBManager();
            DataTable dHDRtable = db.ExecuteSelection("select InvoiceSubType, isnull(InvHash,'') InvHash, UUID, BinaryToken, SecretKey from TB_ANI_EInvoiceHDR where VoucherNo='" + VoucherNo + "'");
            if(dHDRtable.Rows.Count> 0)
            {
                string sInvoiceSubType = dHDRtable.Rows[0]["InvoiceSubType"].ToString();
                string sXmlFile = "INVOICES/" + VoucherNo + ".xml";
                if (!File.Exists(sXmlFile))
                    await SignInvoice(VoucherNo, true);
                string sSignedInvoice = File.ReadAllText(sXmlFile);
                XmlDocument SignedInvoice = new XmlDocument();
                SignedInvoice.PreserveWhitespace = true;
                SignedInvoice.LoadXml(NormalizeXml(sSignedInvoice));
                string sInvoiceHash = dHDRtable.Rows[0]["InvHash"].ToString();
                string sUUID = dHDRtable.Rows[0]["UUID"].ToString();
                string binaryToken = dHDRtable.Rows[0]["BinaryToken"].ToString();
                string sectertKey = dHDRtable.Rows[0]["SecretKey"].ToString();

                if (sInvoiceHash != "")
                {
                    ZatcaEgsOperations egsOperations = new ZatcaEgsOperations();
                    if (sInvoiceSubType.Trim().StartsWith("01"))
                    {
                        //tax invoice
                        ApiEvents evt = new ApiEvents();
                        evt.Complete += Standard_Complete;
                        evt.Error += Standard_Error;
                        await egsOperations.ClearInvoiceAsync(SignedInvoice, sInvoiceHash, sUUID, VoucherNo, binaryToken, sectertKey, evt);
                    }
                    else
                    {
                        //simplified 
                        ApiEvents evt = new ApiEvents();
                        evt.Complete += Simplified_Complete;
                        evt.Error += Simplified_Error;
                        await egsOperations.ReportInvoiceAsync(SignedInvoice, sInvoiceHash, sUUID, VoucherNo, binaryToken, sectertKey, evt);
                    }
                }
            }
            



        }


        private void SimplifiedPR_Error(object? sender, EventArgs e)
        {
            ApiEventArgs ee = (ApiEventArgs)e;
            UpdateInvoiceLogAndStatus("ERROR", ee.Ex.Message, ee.VoucherNo);
            // MessageBox.Show(ee.Error);
        }

        private void SimplifiedPR_Complete(object? sender, EventArgs e)
        {
            ApiEventArgs ee = (ApiEventArgs)e;
            File.WriteAllText("INVOICES/" + ee.VoucherNo + ".json", ee.Data);
            try
            {
                JObject job = JObject.Parse(ee.Data);
                if (job["reportingStatus"].ToString().Trim().Equals("REPORTED"))
                {                   
                    UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["reportingStatus"].ToString().Trim(), ee.VoucherNo);
                }
                else
                {
                    try
                    {
                        UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["reportingStatus"].ToString().Trim(), ee.VoucherNo);
                    }
                    catch (Exception ex)
                    {

                        UpdateInvoiceLogAndStatus("ERROR", ee.Data, ee.VoucherNo);
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateInvoiceLogAndStatus(ex.Message.ToString(), "ERROR", ee.VoucherNo);
            }
        }

        private void StandardPR_Error(object? sender, EventArgs e)
        {
            ApiEventArgs ee = (ApiEventArgs)e;
            UpdateInvoiceLogAndStatus("ERROR", ee.Ex.Message, ee.VoucherNo);
            //MessageBox.Show(ee.Error);
        }

        private void StandardPR_Complete(object? sender, EventArgs e)
        {
            ApiEventArgs ee = (ApiEventArgs)e;
            File.WriteAllText("INVOICES/" + ee.VoucherNo + ".json", ee.Data);
            try
            {
                JObject job = JObject.Parse(ee.Data);
                if (job["clearanceStatus"].ToString().Trim().Equals("CLEARED"))
                {                    
                    UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["clearanceStatus"].ToString().Trim(), ee.VoucherNo);
                    //save cleared invoice
                    File.WriteAllText("INVOICES/" + ee.VoucherNo + ".xml", Base64.Base64Decode(job["clearedInvoice"].ToString().Trim()));
                }
                else
                {
                    try
                    {
                        UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["clearanceStatus"].ToString().Trim(), ee.VoucherNo);
                    }
                    catch (Exception ex)
                    {

                        UpdateInvoiceLogAndStatus("ERROR", ee.Data, ee.VoucherNo);
                    }
                }

            }
            catch (Exception ex)
            {
                UpdateInvoiceLogAndStatus(ex.Message.ToString(), "ERROR", ee.VoucherNo);
            }
        }

        private void Simplified_Error(object? sender, EventArgs e)
        {
            ApiEventArgs ee = (ApiEventArgs)e;
            UpdateInvoiceLogAndStatus("ERROR", ee.Ex.Message, ee.VoucherNo);
            // MessageBox.Show(ee.Error);
        }

        private void Simplified_Complete(object? sender, EventArgs e)
        {

            ApiEventArgs ee = (ApiEventArgs)e;
            File.WriteAllText("INVOICES/" + ee.VoucherNo + ".json", ee.Data);
            try
            {
                JObject job = JObject.Parse(ee.Data);
                if (job["reportingStatus"].ToString().Trim().Equals("REPORTED"))
                {
                    UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["reportingStatus"].ToString().Trim(), ee.VoucherNo);
                }
                else
                {
                    try
                    {
                        if(job["validationResults"].ToString().Contains("System busy, Please try again."))
                            UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), "NOT SUBMITTED", ee.VoucherNo);
                        else
                            UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["reportingStatus"].ToString().Trim(), ee.VoucherNo);
                    }
                    catch (Exception ex)
                    {

                        UpdateInvoiceLogAndStatus("ERROR", ee.Data, ee.VoucherNo);
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateInvoiceLogAndStatus(ex.Message.ToString(), "ERROR", ee.VoucherNo);
            }

        }

        private void Standard_Error(object? sender, EventArgs e)
        {
            ApiEventArgs ee = (ApiEventArgs)e;
            UpdateInvoiceLogAndStatus("ERROR", ee.Ex.Message, ee.VoucherNo);
            //MessageBox.Show(ee.Error);
        }

        private void Standard_Complete(object? sender, EventArgs e)
        {

            ApiEventArgs ee = (ApiEventArgs)e;
            File.WriteAllText("INVOICES/" + ee.VoucherNo + ".json", ee.Data);
            try
            {
                JObject job = JObject.Parse(ee.Data);
                if (job["clearanceStatus"].ToString().Trim().Equals("CLEARED"))
                {
                    UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["clearanceStatus"].ToString().Trim(), ee.VoucherNo);
                    //save cleared invoice
                    File.WriteAllText("INVOICES/" + ee.VoucherNo + ".xml", Base64.Base64Decode(job["clearedInvoice"].ToString().Trim()));
                }
                else
                {
                    try
                    {
                        if (job["validationResults"].ToString().Contains("System busy, Please try again."))
                            UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), "NOT SUBMITTED", ee.VoucherNo);
                        else
                            UpdateInvoiceLogAndStatus(job["validationResults"].ToString(), job["clearanceStatus"].ToString().Trim(), ee.VoucherNo);
                    }
                    catch (Exception ex)
                    {

                        UpdateInvoiceLogAndStatus("ERROR", ee.Data, ee.VoucherNo);
                    }
                }

            }
            catch (Exception ex)
            {
                UpdateInvoiceLogAndStatus(ex.Message.ToString(), "ERROR", ee.VoucherNo);
            }

        }




    }
}
