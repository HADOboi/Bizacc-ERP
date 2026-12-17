using System;
using System.IO;
using System.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000021 RID: 33
	internal class GenerateSignatureMiddleware : BaseMiddleware
	{
        // Token: 0x0600009C RID: 156 RVA: 0x000053C4 File Offset: 0x000035C4
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Generate Signature");
            eInvoiceData.Steps.Add(result);
            try
            {
                string signature = (result.ResultedValue = GetDigitalSignature(eInvoiceData.GeneratedHash, eInvoiceData.PrivateKeyContent));
                eInvoiceData.GeneratedSignature = signature;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Generating EInvoice Signature");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }

        private string GetDigitalSignature(string xmlHashing, string privateKeyContent)
        {
            sbyte[] xmlHashingBytes = (from x in SharedUtilities.DecodeFromBase64(xmlHashing)
                                       select (sbyte)x).ToArray();
            privateKeyContent = privateKeyContent.Replace("\n", "").Replace("\t", "");
            if (!privateKeyContent.Contains("-----BEGIN EC PRIVATE KEY-----") && !privateKeyContent.Contains("-----END EC PRIVATE KEY-----"))
            {
                privateKeyContent = "-----BEGIN EC PRIVATE KEY-----\n" + privateKeyContent + "\n-----END EC PRIVATE KEY-----\n";
            }
            byte[] digitalSignatureBytes;
            using (TextReader text_reader = new StringReader(privateKeyContent))
            {
                AsymmetricKeyParameter result = ((AsymmetricCipherKeyPair)new PemReader(text_reader).ReadObject()).Private;
                ISigner signer = SignerUtilities.GetSigner("SHA-256withECDSA");
                signer.Init(forSigning: true, result);
                signer.BlockUpdate((byte[])(object)xmlHashingBytes, 0, xmlHashingBytes.Length);
                digitalSignatureBytes = signer.GenerateSignature();
            }
            return Convert.ToBase64String(digitalSignatureBytes);
        }
    }
}
