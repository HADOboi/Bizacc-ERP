using System;
using System.Collections.Generic;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x02000010 RID: 16
	public class StepResult
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002693 File Offset: 0x00000893
		// (set) Token: 0x06000050 RID: 80 RVA: 0x0000269B File Offset: 0x0000089B
		public string StepName { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000026A4 File Offset: 0x000008A4
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000026AC File Offset: 0x000008AC
		public bool IsValid { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000026B5 File Offset: 0x000008B5
		// (set) Token: 0x06000054 RID: 84 RVA: 0x000026BD File Offset: 0x000008BD
		public List<string> ErrorMessages { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000026C6 File Offset: 0x000008C6
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000026CE File Offset: 0x000008CE
		public List<string> WarningMessages { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000026D7 File Offset: 0x000008D7
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000026DF File Offset: 0x000008DF
		public Exception Exception { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000026E8 File Offset: 0x000008E8
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000026F0 File Offset: 0x000008F0
		public string ResultedValue { get; set; }

		// Token: 0x0600005B RID: 91 RVA: 0x000026F9 File Offset: 0x000008F9
		public StepResult(string stepName)
		{
			this.StepName = stepName;
			this.IsValid = false;
			this.ErrorMessages = new List<string>();
			this.WarningMessages = new List<string>();
		}
	}
}
