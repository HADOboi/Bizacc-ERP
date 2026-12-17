using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using System.Reflection;
using System.Security.Cryptography.Xml;

namespace ZatcaEInvoicing
{
    public class ZatcaEInvoicing
    {
        
        public static AsymmetricCipherKeyPair GenerateKeyPair()
        {
            ECKeyPairGenerator keyPairGenerator = new ECKeyPairGenerator("ECDSA");
            keyPairGenerator.Init(new KeyGenerationParameters(new SecureRandom(), 256));
            return keyPairGenerator.GenerateKeyPair();
        }
        
        public static string getSignedXML(string UnsignedXML,string Certificate,string PrivateKey)
        {
            File.WriteAllText("temp.xml", UnsignedXML);
            Result r = new EInvoiceSigningLogic().SignDocument("temp.xml", Certificate, PrivateKey);
            File.Delete("temp.xml");
            if (r.IsValid)
            {
               return r.ResultedValue;
            }
            else
            {
                return r.ErrorMessage;
            }
           
        }
        public static string getQrCodeFromSignedXML(string SignedXML)
        {
            File.WriteAllText("temp.xml", SignedXML);
            Result r = QRCodeTools.GenerateEInvoiceQRCode("temp.xml");
            File.Delete("temp.xml");
            if (r.IsValid)
            {
                return r.ResultedValue;
            }
            else
            {
               return r.ErrorMessage;
            }
        }
        public static CsrResult GenerateCSR(CsrGenerationDto csrGenerationDto, EnvironmentType environment, bool pemFormat = false)
        {
            return CSRGenerator.GenerateCsr(csrGenerationDto, environment, pemFormat);
        }

    }
}