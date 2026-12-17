using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.CoR;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard
{
	// Token: 0x02000007 RID: 7
	public class RequestGenerator : IRequestGenerator
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000025D8 File Offset: 0x000007D8
		public RequestResult GenerateRequest(XmlDocument eInvoice)
		{
			RequestResult result = new RequestResult();
			EInvoiceData eInvoiceData = new EInvoiceData(eInvoice);
			try
			{
				string hash = "";
				try
				{
					hash = eInvoiceData.Hash;
				}
				catch (Exception)
				{
				}
				string uuid = "";
				try
				{
					uuid = eInvoiceData.Uuid;
				}
				catch (Exception)
				{
				}
				string invoice = SharedUtilities.EncodeToBase64(eInvoiceData.EInvoice.OuterXml);
				InvoiceRequest request = new InvoiceRequest
				{
					InvoiceHash = hash,
					Uuid = uuid,
					Invoice = invoice
				};
				StepResult step = new StepResult("Generate Request")
				{
					IsValid = true,
					ResultedValue = request.Serialize()
				};
				result.Steps.Add(step);
				result.InvoiceRequest = request;
				result.IsValid = true;
			}
			catch (Exception ex)
			{
				string errorMessage = "[Error] failed to generate invoice request - " + ex.Message;
				StepResult step2 = new StepResult("Generate Request")
				{
					IsValid = false,
					Exception = ex
				};
				step2.ErrorMessages.Add(errorMessage);
				result.Steps.Add(step2);
				result.ErrorMessages.Add(errorMessage);
				result.IsValid = false;
			}
			return result;
		}
	}
}
