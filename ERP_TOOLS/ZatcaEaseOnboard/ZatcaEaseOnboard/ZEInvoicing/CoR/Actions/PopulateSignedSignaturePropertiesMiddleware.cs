using System;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000024 RID: 36
	internal class PopulateSignedSignaturePropertiesMiddleware : BaseMiddleware
	{
        // Token: 0x060000A3 RID: 163 RVA: 0x00005690 File Offset: 0x00003890
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Populate Signed Signature Properties");
            eInvoiceData.Steps.Add(result);
            try
            {
                string populatedSignedSignatureProperties = (result.ResultedValue = PopulateSignedSignatureProperties(eInvoiceData.EInvoice, eInvoiceData.HashedCertificate, GetCurrentTimestamp(), eInvoiceData.ParsedCertificate.IssuerName.Name, GetSerialNumberForCertificateObject(eInvoiceData.ParsedCertificate)));
                eInvoiceData.HashedSignedProperties = populatedSignedSignatureProperties;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Populating Signed Signature Properties");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }

        private string GetSerialNumberForCertificateObject(X509Certificate2 x509Certificate2)
        {
            sbyte[] serialBytes = (from x in x509Certificate2.GetSerialNumber()
                                   select (sbyte)x).ToArray();
            return new BigInteger((byte[])(object)serialBytes).ToString();
        }

        private string PopulateSignedSignatureProperties(XmlDocument document, string publicKeyHashing, string signatureTimestamp, string x509IssuerName, string serialNumber)
        {
            SharedUtilities.SetNodeValue(document, ConfigurationManager.PUBLIC_KEY_HASHING_XPATH, publicKeyHashing);
            SharedUtilities.SetNodeValue(document, ConfigurationManager.SIGNING_TIME_XPATH, signatureTimestamp);
            SharedUtilities.SetNodeValue(document, ConfigurationManager.ISSUER_NAME_XPATH, x509IssuerName);
            SharedUtilities.SetNodeValue(document, ConfigurationManager.X509_SERIAL_NUMBER_XPATH, serialNumber);
            return SharedUtilities.EncodeToBase64(SharedUtilities.HashSha256AsString(SharedUtilities.GetNodeInnerXML(document, ConfigurationManager.SIGNED_PROPERTIES_XPATH).Replace(" />", "/>").Replace("></ds:DigestMethod>", "/>")
                .Replace("\r", "")));
        }

        private string GetCurrentTimestamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss");
        }
    }
}
