using System;
using System.Collections.Generic;

namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x0200000B RID: 11
	internal class SchematronResult
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002AED File Offset: 0x00000CED
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002AF5 File Offset: 0x00000CF5
		public List<string> Errors { get; set; } = new List<string>();

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002AFE File Offset: 0x00000CFE
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002B06 File Offset: 0x00000D06
		public List<string> Warnings { get; set; } = new List<string>();

		// Token: 0x0600001F RID: 31 RVA: 0x00002B0F File Offset: 0x00000D0F
		public List<string> GetMerged()
		{
			List<string> list = new List<string>();
			list.AddRange(this.Errors);
			list.AddRange(this.Warnings);
			return list;
		}
	}
}
