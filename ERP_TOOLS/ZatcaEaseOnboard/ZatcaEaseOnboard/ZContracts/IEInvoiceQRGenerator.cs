using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Contracts
{
	// Token: 0x02000004 RID: 4
	public interface IEInvoiceQRGenerator
	{
		// Token: 0x06000003 RID: 3
		QRResult GenerateEInvoiceQRCode(XmlDocument eInvoice);
	}
}
