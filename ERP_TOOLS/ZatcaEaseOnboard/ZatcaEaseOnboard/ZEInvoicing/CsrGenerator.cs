using System;
using System.Collections.Generic;
using System.IO;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using ZatcaEaseOnboard.Contracts;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard
{
	// Token: 0x02000002 RID: 2
	public class CsrGenerator : ICsrGenerator
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public CsrGenerator()
		{
			this.x509CertificateGenerator = new X509CertificateGenerator();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002064 File Offset: 0x00000264
		public CsrResult GenerateCsr(CsrGenerationDto csrGenerationDto, EnvironmentType environment, bool pemFormat = false)
		{
			CsrResult csrResult = this.InitializeCsrResult();
			StepResult validateCsrPropertiesStepResult = this.ValidateCsrProperties(csrGenerationDto);
			csrResult.Steps.Add(validateCsrPropertiesStepResult);
			if (!validateCsrPropertiesStepResult.IsValid)
			{
				csrResult.ErrorMessages = validateCsrPropertiesStepResult.ErrorMessages;
				return csrResult;
			}
			AsymmetricCipherKeyPair keyPair = this.GenerateKeyPair();
			StepResult generateCertificateStepResult = this.GenerateCertificate(csrGenerationDto, keyPair, pemFormat, environment);
			csrResult.Steps.Add(generateCertificateStepResult);
			if (!generateCertificateStepResult.IsValid)
			{
				csrResult.ErrorMessages = generateCertificateStepResult.ErrorMessages;
				return csrResult;
			}
			StepResult generatePrivateKeyResult = this.GeneratePrivateKey(keyPair, pemFormat);
			csrResult.Steps.Add(generatePrivateKeyResult);
			if (!generatePrivateKeyResult.IsValid)
			{
				csrResult.ErrorMessages = generatePrivateKeyResult.ErrorMessages;
				return csrResult;
			}
			csrResult.IsValid = true;
			csrResult.Csr = generateCertificateStepResult.ResultedValue;
			csrResult.PrivateKey = generatePrivateKeyResult.ResultedValue;
			return csrResult;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002126 File Offset: 0x00000326
		private CsrResult InitializeCsrResult()
		{
			return new CsrResult
			{
				Steps = new List<StepResult>(),
				IsValid = false
			};
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002140 File Offset: 0x00000340
		private StepResult ValidateCsrProperties(CsrGenerationDto csrGenerationDto)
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

		// Token: 0x06000005 RID: 5 RVA: 0x00002180 File Offset: 0x00000380
		private StepResult GenerateCertificate(CsrGenerationDto dto, AsymmetricCipherKeyPair keyPair, bool pemFormat, EnvironmentType environment)
		{
			StepResult result = new StepResult("Generate  CSR String");
			try
			{
				string certificateStr = this.x509CertificateGenerator.CreateCertificate(dto, keyPair, pemFormat, environment);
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

		// Token: 0x06000006 RID: 6 RVA: 0x000021EC File Offset: 0x000003EC
		private StepResult GeneratePrivateKey(AsymmetricCipherKeyPair keyPair, bool pemFormat)
		{
			StepResult result = new StepResult("Generate EC Private Key String");
			try
			{
				string privateKey = this.GetPrivateKey(keyPair, pemFormat);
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

		// Token: 0x06000007 RID: 7 RVA: 0x00002250 File Offset: 0x00000450
		private string GetPrivateKey(AsymmetricCipherKeyPair keys, bool pemformat)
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
			return privateKeyPem.Replace("-----BEGIN EC PRIVATE KEY-----", "").Replace("\n", "").Replace("\r", "").Replace("-----END EC PRIVATE KEY-----", "");
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022C8 File Offset: 0x000004C8
		private AsymmetricCipherKeyPair GenerateKeyPair()
		{
			ECKeyPairGenerator eckeyPairGenerator = new ECKeyPairGenerator();
			ECKeyGenerationParameters genParam = new ECKeyGenerationParameters(SecObjectIdentifiers.SecP256k1, new SecureRandom());
			eckeyPairGenerator.Init(genParam);
			return eckeyPairGenerator.GenerateKeyPair();
		}

		// Token: 0x04000001 RID: 1
		private readonly X509CertificateGenerator x509CertificateGenerator;
	}
}
