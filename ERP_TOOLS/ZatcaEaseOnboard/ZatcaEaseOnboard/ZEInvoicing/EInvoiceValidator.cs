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
	// Token: 0x02000006 RID: 6
	public class EInvoiceValidator : IEInvoiceValidator
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000024B8 File Offset: 0x000006B8
		public EInvoiceValidator()
		{
			this.simplifiedValidateEInvoiceExecutor = new CoRExecutor().AddMiddleware<ValidateValidationInputsMiddleware>().AddMiddleware<ValidateXSDMiddleware>().AddMiddleware<ValidateENSchematronMiddleware>()
				.AddMiddleware<ValidateKSASchematronMiddleware>()
                .AddMiddleware<ParseCertificateMiddleware>()
                .AddMiddleware<GenerateHashMiddleware>()
				.AddMiddleware<GenerateQRMiddleware>()
				.AddMiddleware<ValidateQRCodeMiddleware>()
				.AddMiddleware<ValidateSignatureMiddleware>()
				.AddMiddleware<ValidatePihMiddleware>();
			this.standardValidateEInvoiceExecutor = new CoRExecutor().AddMiddleware<ValidateValidationInputsMiddleware>().AddMiddleware<ValidateXSDMiddleware>().AddMiddleware<ValidateENSchematronMiddleware>()
				.AddMiddleware<ValidateKSASchematronMiddleware>()
				.AddMiddleware<ValidatePihMiddleware>();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000252C File Offset: 0x0000072C
		public ValidationResult ValidateEInvoice(XmlDocument eInvoice, string certificateFileContent, string pihFileContent)
		{
			EInvoiceData eInvoiceData = new EInvoiceData(eInvoice)
			{
				CertificateContent = certificateFileContent,
				PihContent = pihFileContent
			};
			try
			{
				if (eInvoiceData.IsSimplified)
				{
					this.simplifiedValidateEInvoiceExecutor.Execute(eInvoiceData);
				}
				else
				{
					this.standardValidateEInvoiceExecutor.Execute(eInvoiceData);
				}
			}
			catch
			{
				this.standardValidateEInvoiceExecutor.Execute(eInvoiceData);
			}
			ValidationResult validationResult = new ValidationResult();
			validationResult.IsValid = eInvoiceData.IsValid;
			validationResult.ValidationSteps = eInvoiceData.Steps.Select((StepResult x) => new ValidationStepResult
			{
				IsValid = x.IsValid,
				ErrorMessages = x.ErrorMessages,
				WarningMessages = x.WarningMessages,
				ValidationStepName = x.StepName
			}).ToList<ValidationStepResult>();
			return validationResult;
		}

		// Token: 0x04000005 RID: 5
		private readonly CoRExecutor simplifiedValidateEInvoiceExecutor;

		// Token: 0x04000006 RID: 6
		private readonly CoRExecutor standardValidateEInvoiceExecutor;
	}
}
