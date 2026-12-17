using System;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000019 RID: 25
	internal class ValidateSignatureMiddleware : BaseMiddleware
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00004200 File Offset: 0x00002400
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate EInvoice Signature");
			eInvoiceData.Steps.Add(result);
			try
			{
				sbyte[] arrCertificate = this.DecodeBase64Certificate(eInvoiceData.Certificate);
				if (arrCertificate.Length == 0)
				{
					result.ErrorMessages.Add("[Error] CODE: certificate, MESSAGE: wrong invoiceCertificate.");
				}
				sbyte[] publicKeySByteArr = null;
				try
				{
					publicKeySByteArr = this.ValidateCertificate(arrCertificate);
				}
				catch
				{
					result.ErrorMessages.Add("[Error] CODE: certificate, MESSAGE: wrong invoiceCertificate.");
				}
				if (!eInvoiceData.GeneratedHash.Equals(eInvoiceData.Hash))
				{
					result.ErrorMessages.Add("[Error] CODE: invoiceSignedDataDigestValue, MESSAGE: wrong invoice hashing.");
				}
				if (!this.ValidateSignature(eInvoiceData.Signature, eInvoiceData.GeneratedHash, publicKeySByteArr))
				{
					result.ErrorMessages.Add("[Error] CODE: signatureValue, MESSAGE: Wrong signature value.");
				}
				if (this.ValidateSignedPropertiesDigest(eInvoiceData.EInvoice))
				{
					result.ErrorMessages.Add("[Error] CODE: xadesSignedPropertiesDigestValue, MESSAGE: wrong xadesSignedPropertiesDigestValue");
				}
				if (this.ValidateSignedCertificateDigest(eInvoiceData.EInvoice, eInvoiceData.Certificate))
				{
					result.ErrorMessages.Add("[Error] CODE: signingCertificateDigestValue, MESSAGE: wrong signingCertificateDigestValue");
				}
				if (this.ValidateIssuerName(eInvoiceData.EInvoice, eInvoiceData.ParsedCertificate))
				{
					result.ErrorMessages.Add("[Error] CODE: X509IssuerName, MESSAGE: wrong X509IssuerName");
				}
				if (this.ValidateSerialNumber(eInvoiceData.EInvoice, eInvoiceData.ParsedCertificate))
				{
					result.ErrorMessages.Add("[Error] CODE: X509SerialNumber, MESSAGE: wrong X509SerialNumber");
				}
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] CODE: certificate, MESSAGE: wrong invoiceCertificate.");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000043A4 File Offset: 0x000025A4
		private sbyte[] DecodeBase64Certificate(string base64String)
		{
			return (from x in SharedUtilities.DecodeFromBase64(base64String)
				select (sbyte)x).ToArray<sbyte>();
		}

        // Token: 0x06000079 RID: 121 RVA: 0x000043D8 File Offset: 0x000025D8
        private sbyte[] ValidateCertificate(sbyte[] arrCertificate)
        {
            return (from x in SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(DotNetUtilities.FromX509Certificate(new X509Certificate2((byte[])(object)arrCertificate)).GetPublicKey()).GetEncoded()
                    select (sbyte)x).ToArray();
        }

        // Token: 0x0600007A RID: 122 RVA: 0x00004430 File Offset: 0x00002630
        private bool ValidateSignature(string signature, string xmlHashing, sbyte[] publicKeySByteArr)
        {
            sbyte[] xmlHashingBytes = (from x in SharedUtilities.DecodeFromBase64(xmlHashing)
                                       select (sbyte)x).ToArray();
            AsymmetricKeyParameter publicKey = PublicKeyFactory.CreateKey((byte[])(object)publicKeySByteArr);
            ISigner signer = SignerUtilities.GetSigner("SHA-256withECDSA");
            signer.Init(forSigning: false, publicKey);
            signer.BlockUpdate((byte[])(object)xmlHashingBytes, 0, xmlHashingBytes.Length);
            sbyte[] sigBytes = (from x in Convert.FromBase64String(signature)
                                select (sbyte)x).ToArray();
            return signer.VerifySignature((byte[])(object)sigBytes);
        }


        // Token: 0x0600007B RID: 123 RVA: 0x000044D8 File Offset: 0x000026D8
        private bool ValidateSignedPropertiesDigest(XmlDocument xmlDocument)
		{
			string text = SharedUtilities.GetNodeInnerXML(xmlDocument, ConfigurationManager.SIGNED_PROPERTIES_XPATH).Replace(" />", "/>").Replace("></ds:DigestMethod>", "/>");
			string signedPropertiesDigestValueExist = SharedUtilities.GetNodeInnerText(xmlDocument, ConfigurationManager.SIGNED_Properities_DIGEST_VALUE_XPATH);
			return SharedUtilities.EncodeToBase64(SharedUtilities.HashSha256AsString(text.Replace("\r", ""))) != signedPropertiesDigestValueExist;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000453C File Offset: 0x0000273C
		private bool ValidateSignedCertificateDigest(XmlDocument xmlDocument, string certificate)
		{
			string text = SharedUtilities.EncodeToBase64(SharedUtilities.HashSha256AsString(certificate));
			string signingCertificateDigestValueExist = SharedUtilities.GetNodeInnerText(xmlDocument, ConfigurationManager.SIGNED_Certificate_DIGEST_VALUE_XPATH);
			return text != signingCertificateDigestValueExist;
		}

        // Token: 0x0600007D RID: 125 RVA: 0x00004568 File Offset: 0x00002768
        private bool ValidateSerialNumber(XmlDocument xmlDocument, X509Certificate2 x509Certificate2)
        {
            string nodeInnerText = SharedUtilities.GetNodeInnerText(xmlDocument, ConfigurationManager.X509_SERIAL_NUMBER_XPATH);
            sbyte[] serialBytes = (from x in x509Certificate2.GetSerialNumber()
                                   select (sbyte)x).ToArray();
            return nodeInnerText != new BigInteger((byte[])(object)serialBytes).ToString();
        }

        // Token: 0x0600007E RID: 126 RVA: 0x000045CF File Offset: 0x000027CF
        private bool ValidateIssuerName(XmlDocument xmlDocument, X509Certificate2 x509Certificate2)
		{
			return SharedUtilities.GetNodeInnerText(xmlDocument, ConfigurationManager.ISSUER_NAME_XPATH) != x509Certificate2.IssuerName.Name;
		}
	}
}
