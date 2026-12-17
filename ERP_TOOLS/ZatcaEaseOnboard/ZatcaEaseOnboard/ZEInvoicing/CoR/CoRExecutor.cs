using System;
using System.Collections.Generic;
using System.Linq;

namespace ZatcaEaseOnboard.CoR
{
	// Token: 0x02000010 RID: 16
	internal class CoRExecutor
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00003450 File Offset: 0x00001650
		public CoRExecutor AddMiddleware<T>() where T : IMiddleware, new()
		{
			T next = new T();
			if (this.COTs.Count > 0)
			{
				this.COTs.Last<IMiddleware>().SetNext(next);
			}
			this.COTs.Add(next);
			return this;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000349A File Offset: 0x0000169A
		public void Execute(EInvoiceData invoice)
		{
			this.COTs[0].Execute(invoice);
		}

		// Token: 0x0400003E RID: 62
		private readonly List<IMiddleware> COTs = new List<IMiddleware>();
	}
}
