using System;
using System.Collections.Generic;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x02000011 RID: 17
	public class ValidationResult
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002725 File Offset: 0x00000925
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000272D File Offset: 0x0000092D
		public bool IsValid { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002736 File Offset: 0x00000936
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000273E File Offset: 0x0000093E
		public List<ValidationStepResult> ValidationSteps { get; set; } = new List<ValidationStepResult>();
	}
}
