using System;
using Saxon.Api;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000016 RID: 22
	internal class ValidateKSASchematronMiddleware : BaseMiddleware
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00003B6C File Offset: 0x00001D6C
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate KSA Schematrons");
			eInvoiceData.Steps.Add(result);
			try
			{
				SchematronResult validationResult = SchematronValidator.ValidateSchematrons(eInvoiceData.EInvoice, ConfigurationManager.KSA_Schematrons);
				result.IsValid = validationResult.Errors.Count == 0;
				result.ErrorMessages = validationResult.Errors;
				result.WarningMessages = validationResult.Warnings;
			}
			catch (DynamicError ex)
			{
				result.ErrorMessages.Add("[Error] CODE: SaxonApiException, MESSAGE: " + ex.Message);
				result.Exception = ex;
			}
			catch (Exception ex2)
			{
				result.ErrorMessages.Add("[Error] occurred in validating Schematrons.");
				result.Exception = ex2;
			}
			base.Execute(eInvoiceData);
		}
	}
}
