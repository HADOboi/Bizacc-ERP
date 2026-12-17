using System;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x0200001A RID: 26
	internal class ValidateSignInputsMiddleware : BaseMiddleware
	{
		// Token: 0x06000080 RID: 128 RVA: 0x000045F4 File Offset: 0x000027F4
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate Sign Inputs");
			eInvoiceData.Steps.Add(result);
			if (string.IsNullOrEmpty(eInvoiceData.CertificateContent))
			{
				result.ErrorMessages.Add("[Error] Invalid certificate content.");
			}
			if (string.IsNullOrEmpty(eInvoiceData.PrivateKeyContent))
			{
				result.ErrorMessages.Add("[Error] Invalid private key content.");
			}
			if (eInvoiceData.EInvoice == null || string.IsNullOrEmpty(eInvoiceData.EInvoice.OuterXml))
			{
				result.ErrorMessages.Add("[Error] Invalid or empty E-Invoice!");
			}
			try
			{
				eInvoiceData.EInvoice.DocumentElement.SetAttribute("xmlns:ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] Error Adding Extension Namespace");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}
	}
}
