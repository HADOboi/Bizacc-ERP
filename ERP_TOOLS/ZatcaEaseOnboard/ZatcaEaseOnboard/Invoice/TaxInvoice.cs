using Newtonsoft.Json.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

using ZatcaEaseOnboard.Properties;
using ZatcaEaseOnboard.Invoice;

namespace ZatcaEaseOnboard.Invoice
{
    public class TaxInvoice
    {
        private const string _TxtCashParty = @"<cac:AccountingCustomerParty>
                                                                    <cac:Party>
                                                                        <cac:PartyLegalEntity>
                                                                            <cbc:RegistrationName>Walk-in Customer</cbc:RegistrationName>
                                                                        </cac:PartyLegalEntity>
                                                                    </cac:Party>
                                                                </cac:AccountingCustomerParty>";
        public Profile Profile = new Profile();
        public AccountingCustomerParty AccountingCustomerParty = new AccountingCustomerParty();
        public AccountingSupplierParty AccountingSupplierParty = new AccountingSupplierParty();
        public InvoiceLine InvoiceLine = new InvoiceLine();
        public DateTime ActualDeliveryDate;
        public DateTime LatestDeliveryDate;
        public string PaymentCode;
        public bool IsExport;
        private bool initinv = false;
        private string privatekey = "";
        private string certificate = "";
        public void init(DateTime ActualDeliveryDate, DateTime LatestDeliveryDat, string PaymentCode)
        {
            this.ActualDeliveryDate = ActualDeliveryDate;
            this.LatestDeliveryDate = LatestDeliveryDat;
            this.PaymentCode = PaymentCode;
           
            this.initinv = true;

        }
        public string getSignedTaxInvoiceXML()
        {
            if (initinv)
            {
                Profile.QRCode = getInvoiceQR();
               
                string InvoiceHASH = this.getInvoiceHash();
                string template = Resources.SignedTaxInvoice;                
                template = template.Replace("{UBLEXTENSIONS}","");
                template = template.Replace("{PROFILE}", Profile.getProfileXML());
                template = template.Replace("{ASPARTY}", AccountingSupplierParty.getAccountingSupplierPartyXML());
                if(AccountingCustomerParty != null)
                    template = template.Replace("{ACPARTY}", AccountingCustomerParty.getAccountingCustomerPartyXML(IsExport));
                else
                    template = template.Replace("{ACPARTY}", _TxtCashParty);
                template = template.Replace("{TAX}", InvoiceLine.getTaxXML(ActualDeliveryDate, LatestDeliveryDate, PaymentCode, IsExport));
                template = template.Replace("{INVOICELINES}", InvoiceLine.getInvoiceLinesXML(IsExport));

                //template = Regex.Replace(template, @"^\s+$[\r\n]*", string.Empty, RegexOptions.Multiline);
                //template = Utils.ZatcaXMLCleaner.GetFormattedZatcaXML(template);
                return template.Replace("\r", "");
            }
            else
            {
                Console.WriteLine("Please Execute INIT() Function");
            }
            return "";
        }
        public string getTaxInvoiceXML()
        {
            if (initinv)
            {

                string template = Resources.Invoice;
                template = template.Replace("{PROFILE}", Profile.getProfileXML());
                template = template.Replace("{ASPARTY}", AccountingSupplierParty.getAccountingSupplierPartyXML());
                template = template.Replace("{ACPARTY}", AccountingCustomerParty.getAccountingCustomerPartyXML(IsExport));
                template = template.Replace("{TAX}", InvoiceLine.getTaxXML(ActualDeliveryDate, LatestDeliveryDate, PaymentCode, IsExport));
                template = template.Replace("{INVOICELINES}", InvoiceLine.getInvoiceLinesXML(IsExport));
                template = Regex.Replace(template, @"^\s+$[\r\n]*", string.Empty, RegexOptions.Multiline);
                return template.Replace("\r", "");
            }
            else
            {
                Console.WriteLine("Please Execute INIT() Function");
            }
            return "";

        }
        public string getCleanTaxInvoiceForHashing()
        {
            string xml = this.getTaxInvoiceXML();
            XmlDocument doc = new XmlDocument();
            doc.PreserveWhitespace = true;
            doc.LoadXml(xml);


            var nsmgr = createNsMgrForDocument(doc);





            nsmgr.PushScope();
            XmlNodeList nodes = doc.SelectNodes("*[local-name()='Invoice']//*[local-name()='UBLExtensions']", nsmgr);
            foreach (XmlNode node in nodes)
            {
                node.ParentNode.RemoveChild(node);
            }

            nodes = doc.SelectNodes("*[local-name()='Invoice']//*[local-name()='AdditionalDocumentReference'][cbc:ID[normalize-space(text()) = 'QR']]", nsmgr);
            foreach (XmlNode node in nodes)
            {
                node.ParentNode.RemoveChild(node);
            }
            nodes = doc.SelectNodes("*[local-name()='Invoice']//*[local-name()='Signature']", nsmgr);
            foreach (XmlNode node in nodes)
            {
                node.ParentNode.RemoveChild(node);
            }
            MemoryStream memory = new MemoryStream();
            XmlWriter writer = new XmlTextWriter(memory, Encoding.UTF8);
            doc.WriteContentTo(writer);
            writer.Flush();
            writer.Close();
            memory.Flush();
            string inv = Encoding.UTF8.GetString(memory.ToArray());



            inv = RemoveEmptyLinesForHash(Regex.Replace(inv, @"^\s+$[\r\n]*", string.Empty, RegexOptions.Multiline));

            //File.WriteAllText("clean.xml", Regex.Replace(inv, @"^\s+$[\r\n]*", string.Empty, RegexOptions.Multiline));

            return Regex.Replace(inv, @"^\s+$[\r\n]*", string.Empty, RegexOptions.Multiline);

        }
        public string RemoveEmptyLinesForHash(string input)
        {
            string[] lines = input.Split(new string[] { "\n" }, StringSplitOptions.None);
            string rtn = string.Empty;
            for (int i = 0; i < lines.Length; i++)
            {
                string cleaned = lines[i].Replace("\n", "").Replace("\r", "");
                if (!cleaned.Trim().Contains("<?xml version=\"1.0\" encoding=\"UTF-8\"?>"))
                {
                    if (cleaned.Trim() != string.Empty)
                    {

                        if (i < lines.Length - 1)
                        {
                            rtn += lines[i] + Environment.NewLine;

                        }
                        else
                        {
                            rtn += lines[i];
                        }
                    }
                }
            }
            return rtn;
        }
        public string getInvoiceHash()
        {
            return "";
        }
        public string getInvoiceQR()
        {
            return "";

        }
        private XmlNamespaceManager createNsMgrForDocument(XmlDocument sourceDocument)
        {
            XmlNamespaceManager nsMgr = new XmlNamespaceManager(sourceDocument.NameTable);

            foreach (XmlAttribute attr in sourceDocument.SelectSingleNode("/*").Attributes)
            {
                if (attr.Prefix == "xmlns")
                {
                    nsMgr.AddNamespace(attr.LocalName, attr.Value);
                }
            }

            return nsMgr;
        }

    }
}
