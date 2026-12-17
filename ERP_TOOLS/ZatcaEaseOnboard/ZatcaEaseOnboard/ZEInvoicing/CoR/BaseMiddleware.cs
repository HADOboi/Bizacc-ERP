using System;

namespace ZatcaEaseOnboard.CoR
{
	// Token: 0x0200000F RID: 15
	internal abstract class BaseMiddleware : IMiddleware
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00003429 File Offset: 0x00001629
		public IMiddleware SetNext(IMiddleware next)
		{
			this.next = next;
			return next;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003433 File Offset: 0x00001633
		public virtual void Execute(EInvoiceData eInvoiceData)
		{
			IMiddleware middleware = this.next;
			if (middleware == null)
			{
				return;
			}
			middleware.Execute(eInvoiceData);
		}

		// Token: 0x0400003D RID: 61
		private IMiddleware next;
	}
}
