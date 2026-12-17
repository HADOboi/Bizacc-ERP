using System;
using System.Linq;
using System.Xml;
using ZatcaEaseOnboard.Contracts;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.CoR;
using ZatcaEaseOnboard.CoR.Actions;
using ZatcaEaseOnboard.CoR.Validators;

namespace ZatcaEaseOnboard
{
	// Token: 0x02000004 RID: 4
	public class EInvoiceQRGenerator : IEInvoiceQRGenerator
	{
        // Token: 0x0600000B RID: 11 RVA: 0x0000237A File Offset: 0x0000057A
        private readonly CoRExecutor generateEInvoiceQRCodeExecutor;

        public EInvoiceQRGenerator()
        {
            generateEInvoiceQRCodeExecutor = new CoRExecutor().AddMiddleware<ValidateInputEInvoiceMiddleware>().AddMiddleware<GenerateHashMiddleware>().AddMiddleware<GenerateQRMiddleware>();
        }

        public QRResult GenerateEInvoiceQRCode(XmlDocument eInvoice)
        {
            EInvoiceData eInvoiceData = new EInvoiceData(eInvoice);
            generateEInvoiceQRCodeExecutor.Execute(eInvoiceData);
            return new QRResult
            {
                QR = eInvoiceData.GeneratedQR,
                IsValid = eInvoiceData.IsValid,
                ErrorMessage = eInvoiceData.Errors,
                Exception = eInvoiceData.Steps.LastOrDefault()?.Exception
            };
        }
    }
}
