using System;
using Saxon.Api;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000013 RID: 19
	internal class ValidateENSchematronMiddleware : BaseMiddleware
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00003990 File Offset: 0x00001B90
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate EN Schematrons");
			eInvoiceData.Steps.Add(result);
			try
			{
				SchematronResult validationResult = SchematronValidator.ValidateSchematrons(eInvoiceData.EInvoice, ConfigurationManager.EN_Schematrons);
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
