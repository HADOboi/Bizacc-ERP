using System;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000025 RID: 37
	internal class PopulateUBLExtensionsMiddleware : BaseMiddleware
	{
        // Token: 0x060000A8 RID: 168 RVA: 0x00005838 File Offset: 0x00003A38
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Populate UBL Extensions");
            eInvoiceData.Steps.Add(result);
            try
            {
                SharedUtilities.SetNodeValue(eInvoiceData.EInvoice, ConfigurationManager.SIGNATURE_XPATH, eInvoiceData.GeneratedSignature);
                SharedUtilities.SetNodeValue(eInvoiceData.EInvoice, ConfigurationManager.CERTIFICATE_XPATH, eInvoiceData.CertificateContent);
                SharedUtilities.SetNodeValue(eInvoiceData.EInvoice, ConfigurationManager.SIGNED_Properities_DIGEST_VALUE_XPATH, eInvoiceData.HashedSignedProperties);
                SharedUtilities.SetNodeValue(eInvoiceData.EInvoice, ConfigurationManager.Hash_XPATH, eInvoiceData.GeneratedHash);
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Populating UBL Extensions");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }
    }
}
