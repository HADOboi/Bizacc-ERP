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
	// Token: 0x02000003 RID: 3
	public class EInvoiceHashGenerator : IEInvoiceHashGenerator
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000022F6 File Offset: 0x000004F6
		public EInvoiceHashGenerator()
		{
			this.generateEInvoiceHashExecutor = new CoRExecutor().AddMiddleware<ValidateInputEInvoiceMiddleware>().AddMiddleware<GenerateHashMiddleware>();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002314 File Offset: 0x00000514
		public HashResult GenerateEInvoiceHashing(XmlDocument eInvoice)
		{
			EInvoiceData eInvoiceData = new EInvoiceData(eInvoice);
			this.generateEInvoiceHashExecutor.Execute(eInvoiceData);
			HashResult hashResult = new HashResult();
			hashResult.Hash = eInvoiceData.GeneratedHash;
			hashResult.FileHash = eInvoiceData.Hash;
            hashResult.IsValid = eInvoiceData.IsValid;
			hashResult.ErrorMessage = eInvoiceData.Errors;
			StepResult stepResult = eInvoiceData.Steps.LastOrDefault<StepResult>();
			hashResult.Exception = ((stepResult != null) ? stepResult.Exception : null);
			return hashResult;
		}

		// Token: 0x04000002 RID: 2
		private readonly CoRExecutor generateEInvoiceHashExecutor;
	}
}
