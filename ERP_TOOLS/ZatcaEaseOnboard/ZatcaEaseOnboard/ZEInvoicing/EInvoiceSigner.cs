using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.CoR;
using ZatcaEaseOnboard.CoR.Actions;
using ZatcaEaseOnboard.CoR.Validators;

namespace ZatcaEaseOnboard
{
	// Token: 0x02000005 RID: 5
	public class EInvoiceSigner : IEInvoiceSigner
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002404 File Offset: 0x00000604
		public EInvoiceSigner()
		{
			this.signDocumentExecutor = new CoRExecutor().AddMiddleware<ValidateSignInputsMiddleware>().AddMiddleware<GenerateHashMiddleware>().AddMiddleware<GenerateSignatureMiddleware>()
				.AddMiddleware<ParseCertificateMiddleware>()
				.AddMiddleware<HashCertificatesMiddleware>()
				.AddMiddleware<TransformXMLResultMiddleware>()
				.AddMiddleware<PopulateSignedSignaturePropertiesMiddleware>()
				.AddMiddleware<PopulateUBLExtensionsMiddleware>()
                .AddMiddleware<GenerateHashMiddleware>()
                .AddMiddleware<GenerateQRMiddleware>()
				.AddMiddleware<FinalizeSignDocumentMiddleware>();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002454 File Offset: 0x00000654
		public SignResult SignDocument(XmlDocument eInvoice, string certificateContent, string privateKeyContent)
		{
			EInvoiceData eInvoiceData = new EInvoiceData(eInvoice)
			{
				CertificateContent = certificateContent,
				PrivateKeyContent = privateKeyContent
			};
			this.signDocumentExecutor.Execute(eInvoiceData);
			return new SignResult
			{
				SignedEInvoice = eInvoiceData.EInvoice,
				IsValid = eInvoiceData.IsValid,
				ErrorMessage = eInvoiceData.Errors,
				Steps = eInvoiceData.Steps
			};
		}

		// Token: 0x04000004 RID: 4
		private readonly CoRExecutor signDocumentExecutor;
	}
}
