using System;
using System.IO;
using System.Reflection;
using ZatcaEaseOnboard.Properties;
namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x02000008 RID: 8
	internal static class ConfigurationManager
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002718 File Offset: 0x00000918
		private static string ReadResource(string resource)
		{
			return new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)).ReadToEnd();
		}

		// Token: 0x04000007 RID: 7
		internal static string SELLER_NAME_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AccountingSupplierParty']/*[local-name() = 'Party']/*[local-name() = 'PartyLegalEntity']//*[local-name() = 'RegistrationName']";

		// Token: 0x04000008 RID: 8
		internal static string VAT_REGISTERATION_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AccountingSupplierParty']/*[local-name() = 'Party']/*[local-name() = 'PartyTaxScheme']/*[local-name() = 'CompanyID']";

		// Token: 0x04000009 RID: 9
		internal static string ISSUE_DATE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'IssueDate']";

		// Token: 0x0400000A RID: 10
		internal static string ISSUE_TIME_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'IssueTime']";

		// Token: 0x0400000B RID: 11
		internal static string INVOICE_TOTAL_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'LegalMonetaryTotal']/*[local-name() = 'TaxInclusiveAmount']";

		// Token: 0x0400000C RID: 12
		internal static string PAYABLE_AMOUNT_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'LegalMonetaryTotal']/*[local-name() = 'PayableAmount']";

		// Token: 0x0400000D RID: 13
		internal static string VAT_TOTAL_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'TaxTotal']/*[local-name() = 'TaxAmount']";

		// Token: 0x0400000E RID: 14
		internal static string SIGNATURE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'UBLExtensions']/*[local-name() = 'UBLExtension']/*[local-name() = 'ExtensionContent']/*[local-name() = 'UBLDocumentSignatures']/*[local-name() = 'SignatureInformation']/*[local-name() = 'Signature']/*[local-name() = 'SignatureValue']";

		// Token: 0x0400000F RID: 15
		internal static string CERTIFICATE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'UBLExtensions']/*[local-name() = 'UBLExtension']/*[local-name() = 'ExtensionContent']/*[local-name() = 'UBLDocumentSignatures']/*[local-name() = 'SignatureInformation']/*[local-name() = 'Signature']/*[local-name() = 'KeyInfo']/*[local-name() = 'X509Data']/*[local-name() = 'X509Certificate']";

		// Token: 0x04000010 RID: 16
		internal static string QR_CODE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AdditionalDocumentReference' and *[local-name()='ID' and .='QR']]/*[local-name() = 'Attachment']/*[local-name() = 'EmbeddedDocumentBinaryObject']";

		// Token: 0x04000011 RID: 17
		internal static string Hash_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'UBLExtensions']/*[local-name() = 'UBLExtension']/*[local-name() = 'ExtensionContent']/*[local-name() = 'UBLDocumentSignatures']/*[local-name() = 'SignatureInformation']/*[local-name() = 'Signature']/*[local-name() = 'SignedInfo']/*[local-name() = 'Reference' and @Id='invoiceSignedData']/*[local-name() = 'DigestValue']";

		// Token: 0x04000012 RID: 18
		internal static string Invoice_Type_XPATH = "//*[local-name()='Invoice']//*[local-name()='InvoiceTypeCode']";

		// Token: 0x04000013 RID: 19
		internal static string PIH_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AdditionalDocumentReference' and *[local-name()='ID' and .='PIH']]/*[local-name() = 'Attachment']/*[local-name() = 'EmbeddedDocumentBinaryObject']";

		// Token: 0x04000014 RID: 20
		internal static string SIGNED_PROPERTIES_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']";

		// Token: 0x04000015 RID: 21
		internal static string SIGNED_Properities_DIGEST_VALUE_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='SignedInfo']//*[local-name()='Reference'][2]//*[local-name()='DigestValue']";

		// Token: 0x04000016 RID: 22
		internal static string SIGNED_Certificate_DIGEST_VALUE_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='UBLExtension']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='Object']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='CertDigest']//*[local-name()='DigestValue']";

		// Token: 0x04000017 RID: 23
		internal static string X509_SERIAL_NUMBER_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='UBLExtension']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='Object']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='IssuerSerial']//*[local-name()='X509SerialNumber']";

		// Token: 0x04000018 RID: 24
		internal static string ISSUER_NAME_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='UBLExtension']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='Object']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='IssuerSerial']//*[local-name()='X509IssuerName']";

		// Token: 0x04000019 RID: 25
		internal static string PUBLIC_KEY_HASHING_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='CertDigest']//*[local-name()='DigestValue']";

		// Token: 0x0400001A RID: 26
		internal static string SIGNING_TIME_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningTime']";

		// Token: 0x0400001B RID: 27
		internal static string Invoice_UUID_XPATH = "//*[local-name()='Invoice']//*[local-name()='UUID']";

		// Token: 0x0400001C RID: 28
		internal static string Invoice_XSL_File_For_Hashing = Resources.Data_invoice;


        internal static string Remove_Elements = Resources.Data_removeElements;

        // Token: 0x0400001E RID: 30
        internal static string Add_QR_Element = Resources.Data_addQRElement;

        // Token: 0x0400001F RID: 31
        internal static string Add_Signature_Element = Resources.Data_addSignatureElement;

        // Token: 0x04000020 RID: 32
        internal static string Add_UBL_Element = Resources.Data_addUBLElement;

        // Token: 0x04000021 RID: 33
        internal static string QR_XML_File = Resources.Data_qr;

        // Token: 0x04000022 RID: 34
        internal static string Signature_File = Resources.Data_signature;

        // Token: 0x04000023 RID: 35
        internal static string UBL_File = Resources.SDK_Data_ubl;

        // Token: 0x04000024 RID: 36
        internal static string KSA_Schematrons = Resources.Data_Schematrons_20210819_ZATCA_E_invoice_Validation_Rules;

        // Token: 0x04000025 RID: 37
        internal static string EN_Schematrons = Resources.Data_Schematrons_CEN_EN16931_UBL;

        // Token: 0x04000026 RID: 38
        internal static string UBL_XSD = Resources.Data_XSD_UBL_Invoice_2_1;

        // Token: 0x04000027 RID: 39
        internal static string CommonAggregateComponents_XSD = Resources.Data_XSD_UBL_CommonAggregateComponents_2_1;

        // Token: 0x04000028 RID: 40
        internal static string CommonBasicComponents_XSD = Resources.Data_XSD_UBL_CommonBasicComponents_2_1;

        // Token: 0x04000029 RID: 41
        internal static string CommonExtensionComponents_XSD = Resources.Data_XSD_UBL_CommonExtensionComponents_2_1;

        // Token: 0x0400002A RID: 42
        internal static string CommonSignatureComponents_XSD = Resources.Data_XSD_UBL_CommonSignatureComponents_2_1;

        // Token: 0x0400002B RID: 43
        internal static string SignatureAggregateComponents_XSD = Resources.Data_XSD_UBL_SignatureAggregateComponents_2_1;

        // Token: 0x0400002C RID: 44
        internal static string SignatureBasicComponents_XSD = Resources.Data_XSD_UBL_SignatureBasicComponents_2_1;

        // Token: 0x0400002D RID: 45
        internal static string UBL_UnqualifiedDataTypes_XSD = Resources.Data_XSD_UBL_UnqualifiedDataTypes_2_1;

        // Token: 0x0400002E RID: 46
        internal static string CoreComponentTypeSchemaModule_XSD = Resources.Data_XSD_UBL_CoreComponentParameters_2_1;

        // Token: 0x0400002F RID: 47
        internal static string ExtensionContentDataType_XSD = Resources.Data_XSD_UBL_ExtensionContentDataType_2_1;

        // Token: 0x04000030 RID: 48
        internal static string QualifiedDataTypes_XSD = Resources.Data_XSD_UBL_QualifiedDataTypes_2_1;

        // Token: 0x04000031 RID: 49
        internal static string CCTS_CCT_SchemaModule_XSD = Resources.Data_XSD_CCTS_CCT_SchemaModule_2_1;

        // Token: 0x04000032 RID: 50
        internal static string UBL_XAdESv_141_XSD = Resources.Data_XSD_UBL_XAdESv141_2_1;

        // Token: 0x04000033 RID: 51
        internal static string UBL_XAdESv_132_XSD = Resources.Data_XSD_UBL_XAdESv132_2_1;

        // Token: 0x04000034 RID: 52
        internal static string UBL_Xmldsig_Core_XSD = Resources.Data_XSD_UBL_xmldsig_core_schema_2_1;

        // Token: 0x04000035 RID: 53
        internal static string[] allDatesFormats = new string[]
		{
			"yyyy-MM-dd", "yyyy/MM/dd", "yyyy/M/d", "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy", "yyyy-MM-dd", "yyyy-M-d", "dd-MM-yyyy",
			"d-M-yyyy", "dd-M-yyyy", "d-MM-yyyy", "yyyy MM dd", "yyyy M d", "dd MM yyyy", "d M yyyy", "dd M yyyy", "d MM yyyy"
		};
	}
}
