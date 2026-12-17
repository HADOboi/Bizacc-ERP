using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Contracts
{
	// Token: 0x02000003 RID: 3
	public interface IEInvoiceHashGenerator
	{
		// Token: 0x06000002 RID: 2
		HashResult GenerateEInvoiceHashing(XmlDocument eInvoice);
	}
}
