using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000023 RID: 35
	internal class ParseCertificateMiddleware : BaseMiddleware
	{
        // Token: 0x060000A1 RID: 161 RVA: 0x000055C8 File Offset: 0x000037C8
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Parse Certificate");
            eInvoiceData.Steps.Add(result);
            try
            {
                X509Certificate2 X509Certificate2 = new X509Certificate2((byte[])(object)(from x in Encoding.UTF8.GetBytes(eInvoiceData.CertificateContent)
                                                                                          select (sbyte)x).ToArray());
                string certificate = Convert.ToBase64String(X509Certificate2.Export(X509ContentType.Cert), Base64FormattingOptions.InsertLineBreaks);
                result.ResultedValue = certificate;
                eInvoiceData.ParsedCertificate = X509Certificate2;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Parsing EInvoice Certificate");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }
    }
}
