using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR
{
	// Token: 0x02000011 RID: 17
	internal class EInvoiceData
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000034C1 File Offset: 0x000016C1
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000034C9 File Offset: 0x000016C9
		public XmlDocument EInvoice { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000034D2 File Offset: 0x000016D2
		public string SellerName
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.SELLER_NAME_XPATH, "SELLER_NAME");
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000034E9 File Offset: 0x000016E9
		public string VatRegisteration
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.VAT_REGISTERATION_XPATH, "VAT_REGISTERATION");
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003500 File Offset: 0x00001700
		public string InvoiceTotal
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.INVOICE_TOTAL_XPATH, "INVOICE_TOTAL");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003517 File Offset: 0x00001717
		public string PayableAmount
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.PAYABLE_AMOUNT_XPATH, "PAYABLE_AMOUNT");
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000352E File Offset: 0x0000172E
		public string VatTotal
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.VAT_TOTAL_XPATH, "VAT_TOTAL");
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003545 File Offset: 0x00001745
		public string Certificate
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.CERTIFICATE_XPATH, "Certificate");
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000355C File Offset: 0x0000175C
		public string Signature
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.SIGNATURE_XPATH, "SIGNATURE");
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003573 File Offset: 0x00001773
		public string QR
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.QR_CODE_XPATH, "QR");
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000358A File Offset: 0x0000178A
		public string Hash
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.Hash_XPATH, "Hash");
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000035A1 File Offset: 0x000017A1
		public string Uuid
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.Invoice_UUID_XPATH, "UUID");
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000035B8 File Offset: 0x000017B8
		public string Pih
		{
			get
			{
				return SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.PIH_XPATH, "Pih");
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000035CF File Offset: 0x000017CF
		public bool IsSimplified
		{
			get
			{
				return !SharedUtilities.GetNodeAttributeValue(this.EInvoice, ConfigurationManager.Invoice_Type_XPATH, "name").StartsWith("01");
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000035F4 File Offset: 0x000017F4
		public string GetIssueDateTimeString()
		{
			string text;
			try
			{
				string date = SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.ISSUE_DATE_XPATH, "ISSUE_DATE");
				string time = SharedUtilities.GetRequiredNodeInnerText(this.EInvoice, ConfigurationManager.ISSUE_TIME_XPATH, "ISSUE_TIME");
				string timestamp;
				if (time.EndsWith("Z"))
				{
					DateTime dateTime = DateTime.ParseExact(date + "T" + time, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
					TimeZoneInfo saudiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
					timestamp = TimeZoneInfo.ConvertTimeFromUtc(dateTime, saudiTimeZone).ToString("yyyy-MM-ddTHH:mm:ss");
				}
				else
				{
					timestamp = DateTime.ParseExact(date + "T" + time, "yyyy-MM-ddTHH:mm:ss", null).ToString("yyyy-MM-ddTHH:mm:ss");
				}
				text = timestamp;
			}
			catch (Exception)
			{
				throw new Exception("[Error] Unable to get the issue dateTime value");
			}
			return text;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000036C8 File Offset: 0x000018C8
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000036D0 File Offset: 0x000018D0
		public string GeneratedHash { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000036D9 File Offset: 0x000018D9
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000036E1 File Offset: 0x000018E1
		public string GeneratedQR { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000036EA File Offset: 0x000018EA
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000036F2 File Offset: 0x000018F2
		public string GeneratedSignature { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000036FB File Offset: 0x000018FB
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003703 File Offset: 0x00001903
		public string HashedSignedProperties { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000053 RID: 83 RVA: 0x0000370C File Offset: 0x0000190C
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003714 File Offset: 0x00001914
		public string HashedCertificate { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000371D File Offset: 0x0000191D
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003725 File Offset: 0x00001925
		public X509Certificate2 ParsedCertificate { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0000372E File Offset: 0x0000192E
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003736 File Offset: 0x00001936
		public string CertificateContent { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000373F File Offset: 0x0000193F
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003747 File Offset: 0x00001947
		public string PrivateKeyContent { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003750 File Offset: 0x00001950
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003758 File Offset: 0x00001958
		public string PihContent { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003761 File Offset: 0x00001961
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003769 File Offset: 0x00001969
		public List<StepResult> Steps { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003774 File Offset: 0x00001974
		public bool IsValid
		{
			get
			{
				bool isValid = true;
				using (List<StepResult>.Enumerator enumerator = this.Steps.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.IsValid)
						{
							isValid = false;
						}
					}
				}
				return isValid;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000037CC File Offset: 0x000019CC
		public string Errors
		{
			get
			{
				string errors = string.Empty;
				foreach (StepResult step in this.Steps)
				{
					errors += string.Join(", ", step.ErrorMessages);
				}
				return errors;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003838 File Offset: 0x00001A38
		public string Warnings
		{
			get
			{
				string warnings = string.Empty;
				foreach (StepResult step in this.Steps)
				{
					warnings += string.Join(", ", step.WarningMessages);
				}
				return warnings;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000038A4 File Offset: 0x00001AA4
		public List<string> ErrorMessages
		{
			get
			{
				List<string> errors = new List<string>();
				foreach (StepResult step in this.Steps)
				{
					errors.AddRange(step.ErrorMessages);
				}
				return errors;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003904 File Offset: 0x00001B04
		public EInvoiceData(XmlDocument originalDocument)
		{
			XmlReaderSettings settings = new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Parse,
				XmlResolver = new CustomUrlResovler()
			};
			XmlReader reader = XmlReader.Create(new MemoryStream(Encoding.UTF8.GetBytes(originalDocument.OuterXml ?? "")), settings);
			this.EInvoice = new XmlDocument
			{
				PreserveWhitespace = true
			};
			if (originalDocument != null && !string.IsNullOrEmpty(originalDocument.OuterXml))
			{
				this.EInvoice.Load(reader);
			}
			this.Steps = new List<StepResult>();
		}
	}
}
