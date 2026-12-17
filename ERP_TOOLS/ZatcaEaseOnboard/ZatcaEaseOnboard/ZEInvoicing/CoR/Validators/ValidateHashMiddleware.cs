using System;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000014 RID: 20
	internal class ValidateHashMiddleware : BaseMiddleware
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00003A60 File Offset: 0x00001C60
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate Hash");
			eInvoiceData.Steps.Add(result);
			try
			{
				if (eInvoiceData.Hash != eInvoiceData.GeneratedHash)
				{
					result.ErrorMessages.Add("[Error] The generated Hash is different from the one exists in the XML file.");
				}
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] Hash Parsing for validation failed!");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}
	}
}
