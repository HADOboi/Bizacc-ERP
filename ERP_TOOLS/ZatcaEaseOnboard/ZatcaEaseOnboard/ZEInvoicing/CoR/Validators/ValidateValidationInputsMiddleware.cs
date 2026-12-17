using System;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x0200001B RID: 27
	internal class ValidateValidationInputsMiddleware : BaseMiddleware
	{
		// Token: 0x06000082 RID: 130 RVA: 0x000046E8 File Offset: 0x000028E8
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Initialization Step");
			eInvoiceData.Steps.Add(result);
			if (eInvoiceData.CertificateContent == null || string.IsNullOrEmpty(eInvoiceData.CertificateContent.Trim()))
			{
				result.ErrorMessages.Add("[Error] Invalid certificate file content.");
			}
			if (eInvoiceData.PihContent == null || string.IsNullOrEmpty(eInvoiceData.PihContent.Trim()))
			{
				result.ErrorMessages.Add("[Error] Invalid PIH file content.");
			}
			if (eInvoiceData.EInvoice == null || string.IsNullOrEmpty(eInvoiceData.EInvoice.OuterXml))
			{
				result.ErrorMessages.Add("[Error] Invalid invoice XML content.");
			}
			try
			{
				string invoiceType = (eInvoiceData.IsSimplified ? "Simplified" : "Standard");
				StepResult stepResult = result;
				stepResult.StepName = stepResult.StepName + " (" + invoiceType + " EInvoice)";
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] Unknown Invoice Type");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}
	}
}
