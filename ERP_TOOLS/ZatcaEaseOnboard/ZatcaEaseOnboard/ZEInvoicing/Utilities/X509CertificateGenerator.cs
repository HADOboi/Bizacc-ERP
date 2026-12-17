using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Pkcs;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x0200000E RID: 14
	internal class X509CertificateGenerator
	{
		// Token: 0x06000030 RID: 48 RVA: 0x000031E0 File Offset: 0x000013E0
		internal string CreateCertificate(CsrGenerationDto dto, AsymmetricCipherKeyPair ecKeyPair, bool isPemFormat, EnvironmentType environment)
		{
			X509Name subject = this.CreateCertificateSubjectName(dto);
			X509Name san = this.CreateCertificateOtherAttributes(dto);
			DerSet extensionsSet = this.X509ExtensionsGenerator(san, environment);
			Pkcs10CertificationRequest pkcs10CertificationRequest = new Pkcs10CertificationRequest("SHA256withECDSA", subject, ecKeyPair.Public, extensionsSet, ecKeyPair.Private);
			StringBuilder stringBuilder = new StringBuilder();
			PemWriter pemWriter = new PemWriter(new StringWriter(stringBuilder));
			pemWriter.WriteObject(pkcs10CertificationRequest);
			pemWriter.Writer.Flush();
			string certificateStr = stringBuilder.ToString();
			if (isPemFormat)
			{
				return certificateStr;
			}
			return SharedUtilities.EncodeToBase64(certificateStr);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003258 File Offset: 0x00001458
		private X509Name CreateCertificateOtherAttributes(CsrGenerationDto csrGenerationDto)
		{
			List<DerObjectIdentifier> list = new List<DerObjectIdentifier>();
			list.Add(X509Name.Surname);
			list.Add(X509Name.UID);
			list.Add(X509Name.T);
			list.Add(new DerObjectIdentifier("2.5.4.26"));
			list.Add(X509Name.BusinessCategory);
			List<string> sanValues = new List<string> { csrGenerationDto.SerialNumber, csrGenerationDto.OrganizationIdentifier, csrGenerationDto.InvoiceType, csrGenerationDto.LocationAddress, csrGenerationDto.IndustryBusinessCategory };
			return new X509Name(list.ToArray(), sanValues.ToArray(), new X509DefaultEntryConverter());
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000032F8 File Offset: 0x000014F8
		private X509Name CreateCertificateSubjectName(CsrGenerationDto csrGenerationDto)
		{
			List<DerObjectIdentifier> list = new List<DerObjectIdentifier>();
			list.Add(X509Name.C);
			list.Add(X509Name.OU);
			list.Add(X509Name.O);
			list.Add(X509Name.CN);
			List<string> subjectValues = new List<string> { csrGenerationDto.CountryName, csrGenerationDto.OrganizationUnitName, csrGenerationDto.OrganizationName, csrGenerationDto.CommonName };
			return new X509Name(list.ToArray(), subjectValues.ToArray(), new X509DefaultEntryConverter());
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000337C File Offset: 0x0000157C
		private DerSet X509ExtensionsGenerator(X509Name san, EnvironmentType environment)
		{
			string templateName = this.GetCertificateTemplateName(environment);
			X509Extensions extensions = new X509Extensions(new Dictionary<DerObjectIdentifier, X509Extension>
			{
				{
					new DerObjectIdentifier("1.3.6.1.4.1.311.20.2"),
					new X509Extension(false, new DerOctetString(new DerPrintableString(templateName)))
				},
				{
					X509Extensions.SubjectAlternativeName,
					new X509Extension(false, new DerOctetString(new DerSequence(new DerTaggedObject(4, san))))
				}
			});
			return new DerSet(new AttributePkcs(PkcsObjectIdentifiers.Pkcs9AtExtensionRequest, new DerSet(extensions)));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000033F4 File Offset: 0x000015F4
		private string GetCertificateTemplateName(EnvironmentType environment)
		{
			switch (environment)
			{
			case EnvironmentType.Production:
				return "ZATCA-Code-Signing";
			case EnvironmentType.Simulation:
				return "PREZATCA-Code-Signing";
			case EnvironmentType.NonProduction:
				return "TSTZATCA-Code-Signing";
			default:
				return "ZATCA-Code-Signing";
			}
		}
	}
}
