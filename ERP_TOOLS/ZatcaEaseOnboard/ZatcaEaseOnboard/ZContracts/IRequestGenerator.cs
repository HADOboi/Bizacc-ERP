using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Contracts
{
	// Token: 0x02000007 RID: 7
	public interface IRequestGenerator
	{
		// Token: 0x06000006 RID: 6
		RequestResult GenerateRequest(XmlDocument eInvoice);
	}
}
