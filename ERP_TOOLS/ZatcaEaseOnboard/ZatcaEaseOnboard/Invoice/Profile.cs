using ZatcaEaseOnboard.Properties;

namespace ZatcaEaseOnboard.Invoice
{
    public class Profile
    {
        public string PROFILEID;
        public string UUID;
        public DateTime ISSUEDATE;
        public DateTime ISSUETIME;
        public string PIH;
        public string INVOICETYPECODE;
        public string INVOICESUBTYPECODE;
        public string QRCode;
        public String INVOICE_REFERENCE="";

        public Profile(string pROFILEID, string uUID, DateTime iSSUEDATE, DateTime iSSUETIME, string pIH)
        {
            PROFILEID = pROFILEID;
            UUID = uUID;
            ISSUEDATE = iSSUEDATE;
            ISSUETIME = iSSUETIME;
            PIH = pIH;
        }

        public Profile()
        {
        }

        public string getProfileXML()
        {
            string qrtemplate = Resources.QRCode;
            qrtemplate = qrtemplate.Replace("{QRCODE}", this.QRCode);

            string template = Resources.Profile;
            template = template.Replace("{PROFILEID}", PROFILEID);
            template = template.Replace("{UUID}", UUID);
            template = template.Replace("{ISSUEDATE}", ISSUEDATE.ToString("yyyy-MM-dd"));
            template = template.Replace("{ISSUETIME}", ISSUETIME.ToString("hh:mm:ss").Replace(".", ":"));
            template = template.Replace("{PIH}", PIH);
            template = template.Replace("{INVOICETYPECODE}", INVOICETYPECODE);
            template = template.Replace("{INVOICESUBTYPECODE}", INVOICESUBTYPECODE);
            template = template.Replace("{QRTAG}", qrtemplate);
            if(INVOICE_REFERENCE.Trim().Length > 0)
            {
               
                template = template.Replace("{INV-REF}", System.Environment.NewLine+ "    " + Resources.InvoiceReference);
                template = template.Replace("{INVOICE REFERENCE}", INVOICE_REFERENCE);
            }
            else
            {
                template = template.Replace("{INV-REF}", "");
            }
            


            return template;
        }
    }
}
