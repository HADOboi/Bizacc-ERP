using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ZatcaEInvoicing
{
    public class CsrGenerationDto
    {
        public string CommonName { get; set; }

        public string SerialNumber { get; set; }

        public string OrganizationIdentifier { get; set; }

        public string OrganizationUnitName { get; set; }

        public string OrganizationName { get; set; }

        public string CountryName { get; set; }

        public string InvoiceType { get; set; }

        public string LocationAddress { get; set; }

        public string IndustryBusinessCategory { get; set; }

        public CsrGenerationDto(string commonName, string serialNumber, string organizationIdentifier, string organizationUnitName, string organizationName, string countryName, string invoiceType, string locationAddress, string industryBusinessCategory)
        {
            CommonName = commonName;
            SerialNumber = serialNumber;
            OrganizationIdentifier = organizationIdentifier;
            OrganizationUnitName = organizationUnitName;
            OrganizationName = organizationName;
            CountryName = countryName;
            InvoiceType = invoiceType;
            LocationAddress = locationAddress;
            IndustryBusinessCategory = industryBusinessCategory;
        }
        public CsrGenerationDto()
        {

        }
        public bool IsValid(out List<string> errors)
        {
            errors = new List<string>();
            if (string.IsNullOrEmpty(CommonName))
            {
                errors.Add("Common name is mandatory field");
            }

            if (string.IsNullOrEmpty(CountryName))
            {
                errors.Add("Country name is a mandatory field.");
            }

            if (CountryName.Length > 3 || CountryName.Length < 2)
            {
                errors.Add("Invalid country code name, please provide a valid country code name");
            }

            if (string.IsNullOrEmpty(IndustryBusinessCategory))
            {
                errors.Add("Industry is mandatory filed");
            }

            if (string.IsNullOrEmpty(OrganizationUnitName))
            {
                errors.Add("Organization unit name is mandatory field");
            }

            if (string.IsNullOrEmpty(OrganizationIdentifier))
            {
                errors.Add("Organization identifier is mandatory field");
            }
            else
            {
                if (OrganizationIdentifier.Substring(10, 1) == "1" && OrganizationUnitName.Length != 10)
                {
                    errors.Add("Organization Unit Name must be the 10-digit TIN number of the individual group member whose device is being onboarded");
                }

                if (OrganizationIdentifier.Length != 15)
                {
                    errors.Add("Invalid organization identifier, please provide a valid 15 digit of your vat number");
                }

                if (OrganizationIdentifier.Substring(0, 1) != "3")
                {
                    errors.Add("Invalid organization identifier, organization identifier should be started with digit 3");
                }

                if (OrganizationIdentifier.Substring(OrganizationIdentifier.Length - 1, 1) != "3")
                {
                    errors.Add("Invalid organization identifier, organization identifier should be end with digit 3");
                }
            }

            if (string.IsNullOrEmpty(InvoiceType))
            {
                errors.Add("Invoice type is mandatory field");
            }

            if (InvoiceType.Length != 4)
            {
                errors.Add("Invalid invoice type, please provide a valid invoice type");
            }

            if (!Regex.Match(InvoiceType, "^[0-1]{4}$", RegexOptions.IgnoreCase).Success)
            {
                errors.Add("Invalid invoice type, please provide a valid invoice type");
            }

            if (string.IsNullOrEmpty(LocationAddress))
            {
                errors.Add("Location is mandatory field");
            }

            if (string.IsNullOrEmpty(OrganizationName))
            {
                errors.Add("Organization name is mandatory field");
            }

            if (string.IsNullOrEmpty(SerialNumber))
            {
                errors.Add("Serial number is a mandatory field.");
            }

            if (!Regex.Match(SerialNumber, "1-(.+)\\|2-(.+)\\|3-(.+)", RegexOptions.IgnoreCase).Success)
            {
                errors.Add("Invalid serial number. Serial number should be in the format: 1-...|2-...|3-....");
            }

            if (Regex.Match(CommonName, "[!@#$%&*_]").Success)
            {
                errors.Add("Invalid CommonName , The CommonName should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
            }

            if (Regex.Match(OrganizationUnitName, "[!@#$%&*_]").Success)
            {
                errors.Add("Invalid OrganizationUnitName. The OrganizationUnitName should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
            }

            if (Regex.Match(OrganizationName, "[!@#$%&*_]").Success)
            {
                errors.Add("Invalid OrganizationName. The OrganizationName should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
            }

            if (Regex.Match(LocationAddress, "[!@#$%&*_]").Success)
            {
                errors.Add("Invalid Location. The Location should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
            }

            if (Regex.Match(IndustryBusinessCategory, "[!@#$%&*_]").Success)
            {
                errors.Add("Invalid Industry. The Industry should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
            }

            if (errors.Count > 0)
            {
                return false;
            }

            return true;
        }
    }
}
