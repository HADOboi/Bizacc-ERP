using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Contracts
{
	// Token: 0x02000005 RID: 5
	public interface IEInvoiceSigner
	{
		// Token: 0x06000004 RID: 4
		SignResult SignDocument(XmlDocument eInvoice, string certificateContent, string privateKeyContent);
	}
}
