using Org.BouncyCastle.Asn1.Microsoft;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.OpenSsl;

namespace ZatcaEInvoicing
{
    public static class CSRGenerator
    {
        private static readonly X509CertificateGenerator x509CertificateGenerator = new X509CertificateGenerator();
        public static CsrResult GenerateCsr(CsrGenerationDto csrGenerationDto, EnvironmentType environment, bool pemFormat = false)
        {
            CsrResult csrResult = InitializeCsrResult();
            StepResult validateCsrPropertiesStepResult = ValidateCsrProperties(csrGenerationDto);
            csrResult.Steps.Add(validateCsrPropertiesStepResult);
            if (!validateCsrPropertiesStepResult.IsValid)
            {
                csrResult.ErrorMessages = validateCsrPropertiesStepResult.ErrorMessages;
                return csrResult;
            }
            AsymmetricCipherKeyPair keyPair = GenerateKeyPair();
            StepResult generateCertificateStepResult = GenerateCertificate(csrGenerationDto, keyPair, pemFormat, environment);
            csrResult.Steps.Add(generateCertificateStepResult);
            if (!generateCertificateStepResult.IsValid)
            {
                csrResult.ErrorMessages = generateCertificateStepResult.ErrorMessages;
                return csrResult;
            }
            StepResult generatePrivateKeyResult = GeneratePrivateKey(keyPair, pemFormat);
            csrResult.Steps.Add(generatePrivateKeyResult);
            if (!generatePrivateKeyResult.IsValid)
            {
                csrResult.ErrorMessages = generatePrivateKeyResult.ErrorMessages;
                return csrResult;
            }
            csrResult.IsValid = true;
            csrResult.Csr = generateCertificateStepResult.ResultedValue;
            csrResult.PrivateKey = generatePrivateKeyResult.ResultedValue;
            csrResult.PublicKey = GetPublicKey(keyPair, pemFormat);

            return csrResult;
        }

        
        private static StepResult ValidateCsrProperties(CsrGenerationDto csrGenerationDto)
        {
            StepResult result = new StepResult("Validate CSR Properties");
            List<string> errors;
            if (!csrGenerationDto.IsValid(out errors))
            {
                result.ErrorMessages.AddRange(errors);
                result.IsValid = false;
                return result;
            }
            result.IsValid = true;
            return result;
        }
        private static StepResult GenerateCertificate(CsrGenerationDto dto, AsymmetricCipherKeyPair keyPair, bool pemFormat, EnvironmentType environment)
        {
            StepResult result = new StepResult("Generate  CSR String");
            try
            {
                string certificateStr = x509CertificateGenerator.CreateCertificate(dto, keyPair, pemFormat, environment);
                result.IsValid = true;
                result.ResultedValue = certificateStr;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Generating CSR String");
                result.Exception = ex;
                result.IsValid = false;
            }
            return result;
        }
        private static StepResult GeneratePrivateKey(AsymmetricCipherKeyPair keyPair, bool pemFormat)
        {
            StepResult result = new StepResult("Generate EC Private Key String");
            try
            {
                string privateKey = GetPrivateKey(keyPair, pemFormat);
                result.ResultedValue = privateKey;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Generating EC Private Key String");
                result.Exception = ex;
                result.IsValid = false;
            }
            return result;
        }
        private static string GetPrivateKey(AsymmetricCipherKeyPair keys, bool pemformat)
        {
            StringWriter stringWriter = new StringWriter();
            PemWriter pemWriter = new PemWriter(stringWriter);
            pemWriter.WriteObject(keys.Private);
            pemWriter.Writer.Flush();
            string privateKeyPem = stringWriter.ToString();
            if (pemformat)
            {
                return privateKeyPem;
            }
            return privateKeyPem.Replace("-----BEGIN EC PRIVATE KEY-----", "").Replace("\n", "").Replace("\r", "")
                .Replace("-----END EC PRIVATE KEY-----", "");
        }
        private static string GetPublicKey(AsymmetricCipherKeyPair keys, bool pemformat)
        {
            StringWriter stringWriter = new StringWriter();
            PemWriter pemWriter = new PemWriter(stringWriter);
            pemWriter.WriteObject(keys.Public);
            pemWriter.Writer.Flush();
            string publicKeyPem = stringWriter.ToString();
            if (pemformat)
            {
                return publicKeyPem;
            }
            return publicKeyPem.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("\n", "").Replace("\r", "")
                .Replace("-----END PUBLIC KEY-----", "");
        }
        private static AsymmetricCipherKeyPair GenerateKeyPair()
        {
            ECKeyPairGenerator eckeyPairGenerator = new ECKeyPairGenerator();
            ECKeyGenerationParameters genParam = new ECKeyGenerationParameters(SecObjectIdentifiers.SecP256k1, new SecureRandom());
            eckeyPairGenerator.Init(genParam);
            return eckeyPairGenerator.GenerateKeyPair();
        }
        private static CsrResult InitializeCsrResult()
        {
            return new CsrResult
            {
                Steps = new List<StepResult>(),
                IsValid = false
            };
        }
    }
}
