using System;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000017 RID: 23
	internal class ValidatePihMiddleware : BaseMiddleware
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00003C3C File Offset: 0x00001E3C
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate EInvoice PIH");
			eInvoiceData.Steps.Add(result);
			try
			{
				if (eInvoiceData.Pih != eInvoiceData.PihContent)
				{
					result.ErrorMessages.Add("[Error] CODE: KSA-13, MESSAGE : PIH is inValid");
				}
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] CODE: KSA-13, MESSAGE : PIH is inValid");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}
	}
}
