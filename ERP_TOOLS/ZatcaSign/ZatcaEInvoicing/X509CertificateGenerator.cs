using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using System.Text;
using Org.BouncyCastle.OpenSsl;

namespace ZatcaEInvoicing
{

    public class X509CertificateGenerator
    {
        public string CreateCertificate(CsrGenerationDto dto, AsymmetricCipherKeyPair ecKeyPair, bool isPemFormat, EnvironmentType environment)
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
            return Utility.ToBase64Encode(certificateStr);
        }

       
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
    public enum EnvironmentType
    {
        Production,
        Simulation,
        NonProduction
    }
}
