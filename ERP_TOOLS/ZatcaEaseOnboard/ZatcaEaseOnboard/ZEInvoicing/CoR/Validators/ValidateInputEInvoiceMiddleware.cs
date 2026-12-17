using System;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000015 RID: 21
	internal class ValidateInputEInvoiceMiddleware : BaseMiddleware
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00003AF8 File Offset: 0x00001CF8
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate Input EInvoice");
			eInvoiceData.Steps.Add(result);
			if (eInvoiceData.EInvoice == null || string.IsNullOrEmpty(eInvoiceData.EInvoice.OuterXml))
			{
				result.ErrorMessages.Add("[Error] Invalid or empty E-Invoice!");
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}
	}
}
