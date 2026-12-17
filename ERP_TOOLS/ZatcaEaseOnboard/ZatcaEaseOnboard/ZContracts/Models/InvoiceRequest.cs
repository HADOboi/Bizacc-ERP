using System;
using Newtonsoft.Json;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x0200000C RID: 12
	public class InvoiceRequest
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000024E2 File Offset: 0x000006E2
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000024EA File Offset: 0x000006EA
		[JsonProperty(PropertyName = "invoiceHash")]
		public string InvoiceHash { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000024F3 File Offset: 0x000006F3
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000024FB File Offset: 0x000006FB
		[JsonProperty(PropertyName = "uuid")]
		public string Uuid { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002504 File Offset: 0x00000704
		// (set) Token: 0x0600002E RID: 46 RVA: 0x0000250C File Offset: 0x0000070C
		[JsonProperty(PropertyName = "invoice")]
		public string Invoice { get; set; }

		// Token: 0x0600002F RID: 47 RVA: 0x00002515 File Offset: 0x00000715
		public string Serialize()
		{
			return JsonConvert.SerializeObject(this);
		}
	}
}
