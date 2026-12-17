using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x0200000F RID: 15
	public class SignResult
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000025F5 File Offset: 0x000007F5
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000025FD File Offset: 0x000007FD
		public bool IsValid { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002606 File Offset: 0x00000806
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000260E File Offset: 0x0000080E
		public string ErrorMessage { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002617 File Offset: 0x00000817
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000261F File Offset: 0x0000081F
		public XmlDocument SignedEInvoice { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002628 File Offset: 0x00000828
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002630 File Offset: 0x00000830
		public List<StepResult> Steps { get; set; } = new List<StepResult>();

		// Token: 0x0600004D RID: 77 RVA: 0x0000263C File Offset: 0x0000083C
		public void SaveSignedEInvoice(string filePath)
		{
			using (TextWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(false)))
			{
				this.SignedEInvoice.Save(writer);
			}
		}
	}
}
