using System;
using System.Collections.Generic;

namespace ZatcaEaseOnboard.CoR.Models
{
	// Token: 0x0200001D RID: 29
	public class ErrorWarningResult
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004B64 File Offset: 0x00002D64
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00004B6C File Offset: 0x00002D6C
		public List<string> ValidationErrors { get; set; } = new List<string>();

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004B75 File Offset: 0x00002D75
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00004B7D File Offset: 0x00002D7D
		public List<string> ValidationWarnings { get; set; } = new List<string>();
	}
}
