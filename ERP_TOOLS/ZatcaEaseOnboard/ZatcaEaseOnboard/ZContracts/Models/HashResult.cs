using System;
using System.IO;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x0200000B RID: 11
	public class HashResult
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002490 File Offset: 0x00000690
		public bool IsValid { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002499 File Offset: 0x00000699
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000024A1 File Offset: 0x000006A1
		public string ErrorMessage { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000024AA File Offset: 0x000006AA
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000024B2 File Offset: 0x000006B2
		public string Hash { get; set; }
		public string FileHash { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000024BB File Offset: 0x000006BB
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000024C3 File Offset: 0x000006C3
		public Exception Exception { get; set; }

		// Token: 0x06000027 RID: 39 RVA: 0x000024CC File Offset: 0x000006CC
		public void SaveHashToFile(string filePath)
		{
			File.WriteAllText(filePath, this.Hash);
		}
	}
}
