using ZatcaEaseOnboard.Properties;

namespace ZatcaEaseOnboard.Invoice
{
    public class AccountingCustomerParty
    {
        public string SCHEME = "NAT";
        public string SCHEMEID = "2345";
        public string STREETNAME = "baaounA";
        public string ADDITIONALSTREETNAME = "1213";
        public string BUILDINGNO = "2345";
        public string PLOTIDENTIFICATION = "2345";
        public string CITYSUBDIVISION = "fgffA";
        public string CITY = "2345";
        public string POSTALZONE = "23245";
        public string COUNTRYSUBENTITY = "ulhkA";
        public string COUNTRYCODE= "SA";
        public string REGISTRATIONNAME = "testA";
        public string COMPANY_ID="";

        public string XML_PARTYSCHEME = @"<cac:PartyTaxScheme>
                <cbc:CompanyID>{COMPANYID}</cbc:CompanyID>
                <cac:TaxScheme>
                    <cbc:ID>VAT</cbc:ID>
                </cac:TaxScheme>
            </cac:PartyTaxScheme>";
        public AccountingCustomerParty()
        {

        }

        public AccountingCustomerParty(string sCHEME,string sCHEMEID, string sTREETNAME, string aDDITIONALSTREETNAME, string bUILDINGNO, string pLOTIDENTIFICATION, string cITYSUBDIVISION, string cITY, string pOSTALZONE, string cOUNTRYSUBENTITY,string cOUNTRYCODE, string rEGISTRATIONNAME,string COMPANY_ID)
        {
            SCHEME = sCHEME;
            SCHEMEID = sCHEMEID;
            STREETNAME = sTREETNAME;
            ADDITIONALSTREETNAME = aDDITIONALSTREETNAME;
            BUILDINGNO = bUILDINGNO;
            PLOTIDENTIFICATION = pLOTIDENTIFICATION;
            CITYSUBDIVISION = cITYSUBDIVISION;
            CITY = cITY;
            POSTALZONE = pOSTALZONE;
            COUNTRYSUBENTITY = cOUNTRYSUBENTITY;
            COUNTRYCODE = cOUNTRYCODE;
            REGISTRATIONNAME = rEGISTRATIONNAME;
            this.COMPANY_ID= COMPANY_ID;
        }

        public string getAccountingCustomerPartyXML(bool isExport)
        {
            string template = Resources.AccountingCustomerParty;
            template = template.Replace("{PARTYTAXSCHEME}", isExport ? "" : XML_PARTYSCHEME);
            template = template.Replace("{COMPANYID}", COMPANY_ID);
            template = template.Replace("{SCHEME}", SCHEME);
            template = template.Replace("{SCHEMEID}", SCHEMEID);
            template = template.Replace("{STREETNAME}", STREETNAME);
            template = template.Replace("{ADDITIONALSTREETNAME}", ADDITIONALSTREETNAME);
            template = template.Replace("{BUILDINGNO}", BUILDINGNO);
            template = template.Replace("{PLOTIDENTIFICATION}", PLOTIDENTIFICATION);
            template = template.Replace("{CITY}", CITY);
            template = template.Replace("{POSTALZONE}", POSTALZONE);
            template = template.Replace("{COUNTRYSUBENTITY}", COUNTRYSUBENTITY);
            template = template.Replace("{COUNTRYCODE}", COUNTRYCODE);
            template = template.Replace("{REGISTRATIONNAME}", REGISTRATIONNAME);
            template = template.Replace("{CITYSUBDIVISION}", CITYSUBDIVISION);
            template = template.Replace("{COMPANYID}", COMPANY_ID);


            return template;
        }

    }
}
