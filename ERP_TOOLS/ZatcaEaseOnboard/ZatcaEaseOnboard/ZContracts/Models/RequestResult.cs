using System;
using System.Collections.Generic;
using System.IO;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x0200000E RID: 14
	public class RequestResult
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002588 File Offset: 0x00000788
		public bool IsValid { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002591 File Offset: 0x00000791
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002599 File Offset: 0x00000799
		public List<string> ErrorMessages { get; set; } = new List<string>();

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000025A2 File Offset: 0x000007A2
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000025AA File Offset: 0x000007AA
		public List<StepResult> Steps { get; set; } = new List<StepResult>();

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000025B3 File Offset: 0x000007B3
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000025BB File Offset: 0x000007BB
		public InvoiceRequest InvoiceRequest { get; set; }

		// Token: 0x06000043 RID: 67 RVA: 0x000025C4 File Offset: 0x000007C4
		public void SaveRequestToFile(string filePath)
		{
			File.WriteAllText(filePath, this.InvoiceRequest.Serialize());
		}
	}
}
