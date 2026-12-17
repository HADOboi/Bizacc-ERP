using System;

namespace ZatcaEaseOnboard.CoR
{
	// Token: 0x02000012 RID: 18
	internal interface IMiddleware
	{
		// Token: 0x06000064 RID: 100
		IMiddleware SetNext(IMiddleware next);

		// Token: 0x06000065 RID: 101
		void Execute(EInvoiceData eInvoiceData);
	}
}
