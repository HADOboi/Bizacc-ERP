using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Contracts
{
	// Token: 0x02000006 RID: 6
	public interface IEInvoiceValidator
	{
		// Token: 0x06000005 RID: 5
		ValidationResult ValidateEInvoice(XmlDocument eInvoice, string certificateFileContent, string pihFileContent);
	}
}
