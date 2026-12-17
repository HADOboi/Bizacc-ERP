namespace Onboarding
{
    public class CSRTemplate
    {
        string template = @"[req]
prompt = no
utf8 = no
distinguished_name = my_req_dn_prompt
req_extensions = v3_req
[ v3_req ]
1.3.6.1.4.1.311.20.2 = ASN1:PRINTABLESTRING:SET_PRODUCTION_VALUE
subjectAltName=dirName:dir_sect
[ dir_sect ]
SN = SET_EGS_SERIAL_NUMBER
UID = SET_VAT_REGISTRATION_NUMBER
title = TITLE_TSCZ
registeredAddress = SET_BRANCH_LOCATION
businessCategory = SET_BRANCH_INDUSTRY
[my_req_dn_prompt]
commonName = SET_COMMON_NAME
organizationalUnitName = SET_BRANCH_NAME
organizationName = SET_TAXPAYER_NAME
countryName = SA_COUNTRY";

        private string _ProductionValue;
        private string _EGSSerialNumber;
        private string _VatRegistrationNumber;
        private string _TitleTSCZ;
        private string _BranchLocation;
        private string _BranchIndustry;
        private string _CommonName;
        private string _BranchName;
        private string _TaxPayerName;
        private string _Country;
        private bool _IsProduction=true;

       

        public CSRTemplate()
        {

        }

        public CSRTemplate(string productionValue, string eGSSerialNumber, string vatRegistrationNumber, string titleTSCZ, string branchLocation, string branchIndustry, string commonName, string branchName, string taxPayerName, string country, bool isProduction)
        {
            _ProductionValue = productionValue;
            _EGSSerialNumber = eGSSerialNumber;
            _VatRegistrationNumber = vatRegistrationNumber;
            _TitleTSCZ = titleTSCZ;
            _BranchLocation = branchLocation;
            _BranchIndustry = branchIndustry;
            _CommonName = commonName;
            _BranchName = branchName;
            _TaxPayerName = taxPayerName;
            _Country = country;
            _IsProduction = isProduction;
        }

        public string ProductionValue { get => _ProductionValue; set => _ProductionValue = value; }
        public string EGSSerialNumber { get => _EGSSerialNumber; set => _EGSSerialNumber = value; }
        public string VatRegistrationNumber { get => _VatRegistrationNumber; set => _VatRegistrationNumber = value; }
        public string TitleTSCZ { get => _TitleTSCZ; set => _TitleTSCZ = value; }
        public string BranchLocation { get => _BranchLocation; set => _BranchLocation = value; }
        public string BranchIndustry { get => _BranchIndustry; set => _BranchIndustry = value; }
        public string CommonName { get => _CommonName; set => _CommonName = value; }
        public string BranchName { get => _BranchName; set => _BranchName = value; }
        public string TaxPayerName { get => _TaxPayerName; set => _TaxPayerName = value; }
        public string Country { get => _Country; set => _Country = value; }
        public bool IsProduction { get => _IsProduction; set => _IsProduction = value; }
    }
}