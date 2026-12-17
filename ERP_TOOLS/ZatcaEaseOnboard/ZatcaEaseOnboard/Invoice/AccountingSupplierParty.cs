using ZatcaEaseOnboard.Properties;

namespace ZatcaEaseOnboard.Invoice
{
    public class AccountingSupplierParty
    {
        public string SCHEMEID = "CRN";
        public string SCHEMEIDNO = "310175397400003";
        public string STREETNAME = "testA";
        public string BUILDINGNO = "3433";
        public string PLOTIDENTIFICATION = "1213";
        public string CITYSUBDIVISION = "fgffA";
        public string CITYNAME = "RiyadhA";
        public string POSTALZONE = "12345";
        public string COUNTRYSUBENTITY = "test";
        public string COMPANYID = "310175397400003";
        public string REGISTRATIONNAME = "United Gulf Aircraft Fueling Company";

        public AccountingSupplierParty()
        {
        }

        public AccountingSupplierParty(string sCHEMEIDNO, string sTREETNAME, string bUILDINGNO, string pLOTIDENTIFICATION, string cITYSUBDIVISION, string cITYNAME, string pOSTALZONE, string cOUNTRYSUBENTITY, string cOMPANYID, string rEGISTRATIONNAME)
        {
            SCHEMEIDNO = sCHEMEIDNO;
            STREETNAME = sTREETNAME;
            BUILDINGNO = bUILDINGNO;
            PLOTIDENTIFICATION = pLOTIDENTIFICATION;
            CITYSUBDIVISION = cITYSUBDIVISION;
            CITYNAME = cITYNAME;
            POSTALZONE = pOSTALZONE;
            COUNTRYSUBENTITY = cOUNTRYSUBENTITY;
            COMPANYID = cOMPANYID;
            REGISTRATIONNAME = rEGISTRATIONNAME;
        }

        public string getAccountingSupplierPartyXML()
        {
            string template = Resources.AccountingSupplierParty;
            template = template.Replace("{SCHEMEID}", SCHEMEID);
            template = template.Replace("{SCHEMEIDNO}", SCHEMEIDNO);
            template = template.Replace("{STREETNAME}", STREETNAME);
            template = template.Replace("{BUILDINGNO}", BUILDINGNO);
            template = template.Replace("{PLOTIDENTIFICATION}", PLOTIDENTIFICATION);
            template = template.Replace("{CITYSUBDIVISION}", CITYSUBDIVISION);
            template = template.Replace("{CITYNAME}", CITYNAME);
            template = template.Replace("{POSTALZONE}", POSTALZONE);
            template = template.Replace("{COUNTRYSUBENTITY}", COUNTRYSUBENTITY);
            template = template.Replace("{COMPANYID}", COMPANYID);
            template = template.Replace("{REGISTRATIONNAME}", REGISTRATIONNAME);

            return template;
        }
    }
}
