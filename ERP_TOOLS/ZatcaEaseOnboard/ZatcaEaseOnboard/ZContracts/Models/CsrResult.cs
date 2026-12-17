using System;
using System.Collections.Generic;
using System.IO;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x02000009 RID: 9
	public class CsrResult
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000023F9 File Offset: 0x000005F9
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002401 File Offset: 0x00000601
		public bool IsValid { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000240A File Offset: 0x0000060A
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002412 File Offset: 0x00000612
		public List<string> ErrorMessages { get; set; } = new List<string>();

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000241B File Offset: 0x0000061B
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002423 File Offset: 0x00000623
		public string Csr { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000242C File Offset: 0x0000062C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002434 File Offset: 0x00000634
		public string PrivateKey { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000243D File Offset: 0x0000063D
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002445 File Offset: 0x00000645
		public List<StepResult> Steps { get; set; } = new List<StepResult>();

		// Token: 0x0600001C RID: 28 RVA: 0x0000244E File Offset: 0x0000064E
		public void SaveCsrToFile(string filePath)
		{
			File.WriteAllText(filePath, this.Csr);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000245C File Offset: 0x0000065C
		public void SavePrivateKeyToFile(string filePath)
		{
			File.WriteAllText(filePath, this.PrivateKey);
		}
	}
}
