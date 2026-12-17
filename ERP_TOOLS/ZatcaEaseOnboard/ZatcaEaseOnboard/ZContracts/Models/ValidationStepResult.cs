using System;
using System.Collections.Generic;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x02000012 RID: 18
	public class ValidationStepResult
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000275A File Offset: 0x0000095A
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002762 File Offset: 0x00000962
		public string ValidationStepName { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000276B File Offset: 0x0000096B
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002773 File Offset: 0x00000973
		public bool IsValid { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000277C File Offset: 0x0000097C
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002784 File Offset: 0x00000984
		public List<string> ErrorMessages { get; set; } = new List<string>();

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000278D File Offset: 0x0000098D
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002795 File Offset: 0x00000995
		public List<string> WarningMessages { get; set; } = new List<string>();
	}
}
