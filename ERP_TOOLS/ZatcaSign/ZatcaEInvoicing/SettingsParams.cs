using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEInvoicing
{
    public class SettingsParams
    {
        public static string SELLER_NAME_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AccountingSupplierParty']/*[local-name() = 'Party']/*[local-name() = 'PartyLegalEntity']//*[local-name() = 'RegistrationName']";

        public static string VAT_REGISTERATION_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AccountingSupplierParty']/*[local-name() = 'Party']/*[local-name() = 'PartyTaxScheme']/*[local-name() = 'CompanyID']";

        public static string ISSUE_DATE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'IssueDate']";

        public static string ISSUE_TIME_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'IssueTime']";

        public static string INVOICE_TOTAL_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'LegalMonetaryTotal']/*[local-name() = 'TaxInclusiveAmount']";

        public static string VAT_TOTAL_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'TaxTotal']/*[local-name() = 'TaxAmount']";

        public static string SIGNATURE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'UBLExtensions']/*[local-name() = 'UBLExtension']/*[local-name() = 'ExtensionContent']/*[local-name() = 'UBLDocumentSignatures']/*[local-name() = 'SignatureInformation']/*[local-name() = 'Signature']/*[local-name() = 'SignatureValue']";

        public static string CERTIFICATE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'UBLExtensions']/*[local-name() = 'UBLExtension']/*[local-name() = 'ExtensionContent']/*[local-name() = 'UBLDocumentSignatures']/*[local-name() = 'SignatureInformation']/*[local-name() = 'Signature']/*[local-name() = 'KeyInfo']/*[local-name() = 'X509Data']/*[local-name() = 'X509Certificate']";

        public static string QR_CODE_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AdditionalDocumentReference' and *[local-name()='ID' and .='QR']]/*[local-name() = 'Attachment']/*[local-name() = 'EmbeddedDocumentBinaryObject']";

        public static string Hash_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'UBLExtensions']/*[local-name() = 'UBLExtension']/*[local-name() = 'ExtensionContent']/*[local-name() = 'UBLDocumentSignatures']/*[local-name() = 'SignatureInformation']/*[local-name() = 'Signature']/*[local-name() = 'SignedInfo']/*[local-name() = 'Reference' and @Id='invoiceSignedData']/*[local-name() = 'DigestValue']";

        public static string Invoice_Type_XPATH = "//*[local-name()='Invoice']//*[local-name()='InvoiceTypeCode']";

        public static string PIH_XPATH = "/*[local-name() = 'Invoice']/*[local-name() = 'AdditionalDocumentReference' and *[local-name()='ID' and .='PIH']]/*[local-name() = 'Attachment']/*[local-name() = 'EmbeddedDocumentBinaryObject']";

        public static string SIGNED_PROPERTIES_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']";

        public static string SIGNED_Properities_DIGEST_VALUE_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='SignedInfo']//*[local-name()='Reference'][2]//*[local-name()='DigestValue']";

        public static string SIGNED_Certificate_DIGEST_VALUE_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='UBLExtension']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='Object']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='CertDigest']//*[local-name()='DigestValue']";

        public static string X509_SERIAL_NUMBER_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='UBLExtension']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='Object']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='IssuerSerial']//*[local-name()='X509SerialNumber']";

        public static string ISSUER_NAME_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='UBLExtension']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='Object']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='IssuerSerial']//*[local-name()='X509IssuerName']";

        public static string PUBLIC_KEY_HASHING_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningCertificate']//*[local-name()='Cert']//*[local-name()='CertDigest']//*[local-name()='DigestValue']";

        public static string SIGNING_TIME_XPATH = "//*[local-name()='Invoice']//*[local-name()='UBLExtensions']//*[local-name()='ExtensionContent']//*[local-name()='UBLDocumentSignatures']//*[local-name()='SignatureInformation']//*[local-name()='Signature']//*[local-name()='QualifyingProperties']//*[local-name()='SignedProperties']//*[local-name()='SignedSignatureProperties']//*[local-name()='SigningTime']";

        public static string[] allDatesFormats = new string[19]
        {
        "yyyy-MM-dd", "yyyy/MM/dd", "yyyy/M/d", "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy", "yyyy-MM-dd", "yyyy-M-d", "dd-MM-yyyy",
        "d-M-yyyy", "dd-M-yyyy", "d-MM-yyyy", "yyyy MM dd", "yyyy M d", "dd MM yyyy", "d M yyyy", "dd M yyyy", "d MM yyyy"
        };

        public static string Embeded_InvoiceXSLFileForFormatting = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.format.xsl";

        public static string Embeded_InvoiceXSLFileForHashing = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.invoice.xsl";

        public static string Embeded_Remove_Elements_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.removeElements.xsl";

        public static string Embeded_Add_QR_Element_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.addQRElement.xsl";

        public static string Embeded_Add_Signature_Element_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.addSignatureElement.xsl";

        public static string Embeded_Add_UBL_Element_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.addUBLElement.xsl";

        public static string Embeded_QR_XML_File_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.qr.xml";

        public static string Embeded_Signature_File_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.signature.xml";

        public static string Embeded_UBL_File_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.ubl.xml";

        public static string Embeded_License_Config_File_PATH = "ZatcaEInvoicing.xsl.SDKNETFrameWorkLib.Data.config.xsd";

        public static string Embeded_EN_Schematrons_PATH
        {
            get
            {
                string ENSchematronsPath = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["ENSchematronsPath"] != null)
                {
                    ENSchematronsPath = appConfig.AppSettings.Settings["ENSchematronsPath"].Value;
                }
                if (string.IsNullOrEmpty(ENSchematronsPath))
                {
                    ENSchematronsPath = ConfigurationManager.AppSettings["ENSchematronsPath"];
                }
                return ENSchematronsPath;
            }
        }

        public static string Embeded_KSA_Schematrons_PATH
        {
            get
            {
                string KSASchematronsPath = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["KSASchematronsPath"] != null)
                {
                    KSASchematronsPath = appConfig.AppSettings.Settings["KSASchematronsPath"].Value;
                }
                if (string.IsNullOrEmpty(KSASchematronsPath))
                {
                    KSASchematronsPath = ConfigurationManager.AppSettings["KSASchematronsPath"];
                }
                return KSASchematronsPath;
            }
        }

        public static string Embeded_UBL_XSD_PATH
        {
            get
            {
                string Embeded_UBL_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_UBL_XSD_PATH"] != null)
                {
                    Embeded_UBL_XSD_PATH = appConfig.AppSettings.Settings["Embeded_UBL_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_UBL_XSD_PATH))
                {
                    Embeded_UBL_XSD_PATH = ConfigurationManager.AppSettings["Embeded_UBL_XSD_PATH"];
                }
                return Embeded_UBL_XSD_PATH;
            }
        }

        public static string Embeded_CommonAggregateComponents_XSD_PATH
        {
            get
            {
                string Embeded_CommonAggregateComponents_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_CommonAggregateComponents_XSD_PATH"] != null)
                {
                    Embeded_CommonAggregateComponents_XSD_PATH = appConfig.AppSettings.Settings["Embeded_CommonAggregateComponents_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_CommonAggregateComponents_XSD_PATH))
                {
                    Embeded_CommonAggregateComponents_XSD_PATH = ConfigurationManager.AppSettings["Embeded_CommonAggregateComponents_XSD_PATH"];
                }
                return Embeded_CommonAggregateComponents_XSD_PATH;
            }
        }

        public static string Embeded_CommonBasicComponents_XSD_PATH
        {
            get
            {
                string Embeded_CommonBasicComponents_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_CommonBasicComponents_XSD_PATH"] != null)
                {
                    Embeded_CommonBasicComponents_XSD_PATH = appConfig.AppSettings.Settings["Embeded_CommonBasicComponents_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_CommonBasicComponents_XSD_PATH))
                {
                    Embeded_CommonBasicComponents_XSD_PATH = ConfigurationManager.AppSettings["Embeded_CommonBasicComponents_XSD_PATH"];
                }
                return Embeded_CommonBasicComponents_XSD_PATH;
            }
        }

        public static string Embeded_CommonExtensionComponents_XSD_PATH
        {
            get
            {
                string Embeded_CommonExtensionComponents_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_CommonExtensionComponents_XSD_PATH"] != null)
                {
                    Embeded_CommonExtensionComponents_XSD_PATH = appConfig.AppSettings.Settings["Embeded_CommonExtensionComponents_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_CommonExtensionComponents_XSD_PATH))
                {
                    Embeded_CommonExtensionComponents_XSD_PATH = ConfigurationManager.AppSettings["Embeded_CommonExtensionComponents_XSD_PATH"];
                }
                return Embeded_CommonExtensionComponents_XSD_PATH;
            }
        }

        public static string Embeded_CommonSignatureComponents_XSD_PATH
        {
            get
            {
                string Embeded_CommonSignatureComponents_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_CommonSignatureComponents_XSD_PATH"] != null)
                {
                    Embeded_CommonSignatureComponents_XSD_PATH = appConfig.AppSettings.Settings["Embeded_CommonSignatureComponents_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_CommonSignatureComponents_XSD_PATH))
                {
                    Embeded_CommonSignatureComponents_XSD_PATH = ConfigurationManager.AppSettings["Embeded_CommonSignatureComponents_XSD_PATH"];
                }
                return Embeded_CommonSignatureComponents_XSD_PATH;
            }
        }

        public static string Embeded_SignatureAggregateComponents_XSD_PATH
        {
            get
            {
                string Embeded_SignatureAggregateComponents_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_SignatureAggregateComponents_XSD_PATH"] != null)
                {
                    Embeded_SignatureAggregateComponents_XSD_PATH = appConfig.AppSettings.Settings["Embeded_SignatureAggregateComponents_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_SignatureAggregateComponents_XSD_PATH))
                {
                    Embeded_SignatureAggregateComponents_XSD_PATH = ConfigurationManager.AppSettings["Embeded_SignatureAggregateComponents_XSD_PATH"];
                }
                return Embeded_SignatureAggregateComponents_XSD_PATH;
            }
        }

        public static string Embeded_SignatureBasicComponents_XSD_PATH
        {
            get
            {
                string Embeded_SignatureBasicComponents_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_SignatureBasicComponents_XSD_PATH"] != null)
                {
                    Embeded_SignatureBasicComponents_XSD_PATH = appConfig.AppSettings.Settings["Embeded_SignatureBasicComponents_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_SignatureBasicComponents_XSD_PATH))
                {
                    Embeded_SignatureBasicComponents_XSD_PATH = ConfigurationManager.AppSettings["Embeded_SignatureBasicComponents_XSD_PATH"];
                }
                return Embeded_SignatureBasicComponents_XSD_PATH;
            }
        }

        public static string Embeded_UBL_UnqualifiedDataTypes_XSD_PATH
        {
            get
            {
                string Embeded_UBL_UnqualifiedDataTypes_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_UBL_UnqualifiedDataTypes_XSD_PATH"] != null)
                {
                    Embeded_UBL_UnqualifiedDataTypes_XSD_PATH = appConfig.AppSettings.Settings["Embeded_UBL_UnqualifiedDataTypes_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_UBL_UnqualifiedDataTypes_XSD_PATH))
                {
                    Embeded_UBL_UnqualifiedDataTypes_XSD_PATH = ConfigurationManager.AppSettings["Embeded_UBL_UnqualifiedDataTypes_XSD_PATH"];
                }
                return Embeded_UBL_UnqualifiedDataTypes_XSD_PATH;
            }
        }

        public static string Embeded_CoreComponentTypeSchemaModule_XSD_PATH
        {
            get
            {
                string Embeded_CoreComponentTypeSchemaModule_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_CoreComponentTypeSchemaModule_XSD_PATH"] != null)
                {
                    Embeded_CoreComponentTypeSchemaModule_XSD_PATH = appConfig.AppSettings.Settings["Embeded_CoreComponentTypeSchemaModule_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_CoreComponentTypeSchemaModule_XSD_PATH))
                {
                    Embeded_CoreComponentTypeSchemaModule_XSD_PATH = ConfigurationManager.AppSettings["Embeded_CoreComponentTypeSchemaModule_XSD_PATH"];
                }
                return Embeded_CoreComponentTypeSchemaModule_XSD_PATH;
            }
        }

        public static string Embeded_ExtensionContentDataType_XSD_PATH
        {
            get
            {
                string Embeded_ExtensionContentDataType_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_ExtensionContentDataType_XSD_PATH"] != null)
                {
                    Embeded_ExtensionContentDataType_XSD_PATH = appConfig.AppSettings.Settings["Embeded_ExtensionContentDataType_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_ExtensionContentDataType_XSD_PATH))
                {
                    Embeded_ExtensionContentDataType_XSD_PATH = ConfigurationManager.AppSettings["Embeded_ExtensionContentDataType_XSD_PATH"];
                }
                return Embeded_ExtensionContentDataType_XSD_PATH;
            }
        }

        public static string Embeded_QualifiedDataTypes_XSD_PATH
        {
            get
            {
                string Embeded_QualifiedDataTypes_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_QualifiedDataTypes_XSD_PATH"] != null)
                {
                    Embeded_QualifiedDataTypes_XSD_PATH = appConfig.AppSettings.Settings["Embeded_QualifiedDataTypes_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_QualifiedDataTypes_XSD_PATH))
                {
                    Embeded_QualifiedDataTypes_XSD_PATH = ConfigurationManager.AppSettings["Embeded_QualifiedDataTypes_XSD_PATH"];
                }
                return Embeded_QualifiedDataTypes_XSD_PATH;
            }
        }

        public static string Embeded_CCTS_CCT_SchemaModule_XSD_PATH
        {
            get
            {
                string Embeded_CCTS_CCT_SchemaModule_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_CCTS_CCT_SchemaModule_XSD_PATH"] != null)
                {
                    Embeded_CCTS_CCT_SchemaModule_XSD_PATH = appConfig.AppSettings.Settings["Embeded_CCTS_CCT_SchemaModule_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_CCTS_CCT_SchemaModule_XSD_PATH))
                {
                    Embeded_CCTS_CCT_SchemaModule_XSD_PATH = ConfigurationManager.AppSettings["Embeded_CCTS_CCT_SchemaModule_XSD_PATH"];
                }
                return Embeded_CCTS_CCT_SchemaModule_XSD_PATH;
            }
        }

        public static string Embeded_UBL_XAdESv_XSD_PATH
        {
            get
            {
                string Embeded_UBL_XAdESv_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_UBL_XAdESv_XSD_PATH"] != null)
                {
                    Embeded_UBL_XAdESv_XSD_PATH = appConfig.AppSettings.Settings["Embeded_UBL_XAdESv_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_UBL_XAdESv_XSD_PATH))
                {
                    Embeded_UBL_XAdESv_XSD_PATH = ConfigurationManager.AppSettings["Embeded_UBL_XAdESv_XSD_PATH"];
                }
                return Embeded_UBL_XAdESv_XSD_PATH;
            }
        }

        public static string Embeded_UBL_Xmldsig_Core_XSD_PATH
        {
            get
            {
                string Embeded_UBL_Xmldsig_Core_XSD_PATH = "";
                Configuration appConfig = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                if (appConfig != null && appConfig.AppSettings != null && appConfig.AppSettings.Settings["Embeded_UBL_Xmldsig_Core_XSD_PATH"] != null)
                {
                    Embeded_UBL_Xmldsig_Core_XSD_PATH = appConfig.AppSettings.Settings["Embeded_UBL_Xmldsig_Core_XSD_PATH"].Value;
                }
                if (string.IsNullOrEmpty(Embeded_UBL_Xmldsig_Core_XSD_PATH))
                {
                    Embeded_UBL_Xmldsig_Core_XSD_PATH = ConfigurationManager.AppSettings["Embeded_UBL_Xmldsig_Core_XSD_PATH"];
                }
                return Embeded_UBL_Xmldsig_Core_XSD_PATH;
            }
        }

    }
}
