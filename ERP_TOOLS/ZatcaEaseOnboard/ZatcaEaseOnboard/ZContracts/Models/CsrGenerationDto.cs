using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x02000008 RID: 8
	public class CsrGenerationDto
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		public string CommonName { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002058 File Offset: 0x00000258
		public string SerialNumber { get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002060 File Offset: 0x00000260
		public string OrganizationIdentifier { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002068 File Offset: 0x00000268
		public string OrganizationUnitName { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002070 File Offset: 0x00000270
		public string OrganizationName { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002078 File Offset: 0x00000278
		public string CountryName { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002080 File Offset: 0x00000280
		public string InvoiceType { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002088 File Offset: 0x00000288
		public string LocationAddress { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002090 File Offset: 0x00000290
		public string IndustryBusinessCategory { get; }

		// Token: 0x06000010 RID: 16 RVA: 0x00002098 File Offset: 0x00000298
		public CsrGenerationDto(string commonName, string serialNumber, string organizationIdentifier, string organizationUnitName, string organizationName, string countryName, string invoiceType, string locationAddress, string industryBusinessCategory)
		{
			this.CommonName = commonName;
			this.SerialNumber = serialNumber;
			this.OrganizationIdentifier = organizationIdentifier;
			this.OrganizationUnitName = organizationUnitName;
			this.OrganizationName = organizationName;
			this.CountryName = countryName;
			this.InvoiceType = invoiceType;
			this.LocationAddress = locationAddress;
			this.IndustryBusinessCategory = industryBusinessCategory;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000020F0 File Offset: 0x000002F0
		public bool IsValid(out List<string> errors)
		{
			errors = new List<string>();
			if (string.IsNullOrEmpty(this.CommonName))
			{
				errors.Add("Common name is mandatory field");
			}
			if (string.IsNullOrEmpty(this.CountryName))
			{
				errors.Add("Country name is a mandatory field.");
			}
			if (this.CountryName.Length > 3 || this.CountryName.Length < 2)
			{
				errors.Add("Invalid country code name, please provide a valid country code name");
			}
			if (string.IsNullOrEmpty(this.IndustryBusinessCategory))
			{
				errors.Add("Industry is mandatory filed");
			}
			if (string.IsNullOrEmpty(this.OrganizationUnitName))
			{
				errors.Add("Organization unit name is mandatory field");
			}
			if (string.IsNullOrEmpty(this.OrganizationIdentifier))
			{
				errors.Add("Organization identifier is mandatory field");
			}
			else
			{
				if (this.OrganizationIdentifier.Substring(10, 1) == "1" && this.OrganizationUnitName.Length != 10)
				{
					errors.Add("Organization Unit Name must be the 10-digit TIN number of the individual group member whose device is being onboarded");
				}
				if (this.OrganizationIdentifier.Length != 15)
				{
					errors.Add("Invalid organization identifier, please provide a valid 15 digit of your vat number");
				}
				if (this.OrganizationIdentifier.Substring(0, 1) != "3")
				{
					errors.Add("Invalid organization identifier, organization identifier should be started with digit 3");
				}
				if (this.OrganizationIdentifier.Substring(this.OrganizationIdentifier.Length - 1, 1) != "3")
				{
					errors.Add("Invalid organization identifier, organization identifier should be end with digit 3");
				}
			}
			if (string.IsNullOrEmpty(this.InvoiceType))
			{
				errors.Add("Invoice type is mandatory field");
			}
			if (this.InvoiceType.Length != 4)
			{
				errors.Add("Invalid invoice type, please provide a valid invoice type");
			}
			if (!Regex.Match(this.InvoiceType, "^[0-1]{4}$", RegexOptions.IgnoreCase).Success)
			{
				errors.Add("Invalid invoice type, please provide a valid invoice type");
			}
			if (string.IsNullOrEmpty(this.LocationAddress))
			{
				errors.Add("Location is mandatory field");
			}
			if (string.IsNullOrEmpty(this.OrganizationName))
			{
				errors.Add("Organization name is mandatory field");
			}
			if (string.IsNullOrEmpty(this.SerialNumber))
			{
				errors.Add("Serial number is a mandatory field.");
			}
			if (!Regex.Match(this.SerialNumber, "1-(.+)\\|2-(.+)\\|3-(.+)", RegexOptions.IgnoreCase).Success)
			{
				errors.Add("Invalid serial number. Serial number should be in the format: 1-...|2-...|3-....");
			}
			if (Regex.Match(this.CommonName, "[!@#$%&*_]").Success)
			{
				errors.Add("Invalid CommonName , The CommonName should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
			}
			if (Regex.Match(this.OrganizationUnitName, "[!@#$%&*_]").Success)
			{
				errors.Add("Invalid OrganizationUnitName. The OrganizationUnitName should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
			}
			if (Regex.Match(this.OrganizationName, "[!@#$%&*_]").Success)
			{
				errors.Add("Invalid OrganizationName. The OrganizationName should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
			}
			if (Regex.Match(this.LocationAddress, "[!@#$%&*_]").Success)
			{
				errors.Add("Invalid Location. The Location should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
			}
			if (Regex.Match(this.IndustryBusinessCategory, "[!@#$%&*_]").Success)
			{
				errors.Add("Invalid Industry. The Industry should only contain alphanumeric characters, and special characters ('!@#$%&*_' including the symbol for 'ampersand' and 'less than' ) are not allowed");
			}
			if (Regex.Match(this.SerialNumber, "[=]").Success)
			{
				errors.Add("Invalid SerialNumber, The SerialNumber should only contain alphanumeric characters, and special characters ('=') are not allowed");
			}
			return errors.Count <= 0;
		}
	}
}
