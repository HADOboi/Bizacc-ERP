using System;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000022 RID: 34
	internal class HashCertificatesMiddleware : BaseMiddleware
	{
        // Token: 0x0600009F RID: 159 RVA: 0x00005540 File Offset: 0x00003740
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Hash Certificate");
            eInvoiceData.Steps.Add(result);
            try
            {
                string hashedCertificate = (result.ResultedValue = SharedUtilities.EncodeToBase64(SharedUtilities.HashSha256AsString(eInvoiceData.CertificateContent)));
                eInvoiceData.HashedCertificate = hashedCertificate;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Hashing Certificate");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }
    }
}
