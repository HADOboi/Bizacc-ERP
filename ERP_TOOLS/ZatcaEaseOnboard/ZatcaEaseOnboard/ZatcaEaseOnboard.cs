using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard
{
    public static class ZatcaEaseOnboard
    {
        public static string PrivateKey;
        public static string PublicKey;
        public static CsrResult GenerateCsr(CsrGenerationDto csrGenerationDto, EnvironmentType environment, bool pemFormat = false)
        {
            return new CsrGenerator().GenerateCsr(csrGenerationDto, environment, pemFormat);
        }
        public static HashResult GenerateEInvoiceHashing(XmlDocument eInvoice)
        {
            return new EInvoiceHashGenerator().GenerateEInvoiceHashing(eInvoice);
        }
        public static QRResult GenerateEInvoiceQRCode(XmlDocument eInvoice)
        {
            return new EInvoiceQRGenerator().GenerateEInvoiceQRCode(eInvoice);
        }
        public static SignResult SignDocument(XmlDocument eInvoice, string certificateContent, string privateKeyContent)
        {
            return new EInvoiceSigner().SignDocument(eInvoice, certificateContent, privateKeyContent);
        }
        public static ValidationResult ValidateEInvoice(XmlDocument eInvoice, string certificateFileContent, string pihFileContent)
        {
            return new EInvoiceValidator().ValidateEInvoice(eInvoice, certificateFileContent, pihFileContent);
        }
        public static RequestResult GenerateRequest(XmlDocument eInvoice)
        {
            return new RequestGenerator().GenerateRequest(eInvoice);
        }
    }
}
