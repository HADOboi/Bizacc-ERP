
using System;
using System.Drawing;
using System.IO;

namespace ZatcaEaseOnboard.Contracts.Models
{
	// Token: 0x0200000D RID: 13
	public class QRResult
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002526 File Offset: 0x00000726
		// (set) Token: 0x06000032 RID: 50 RVA: 0x0000252E File Offset: 0x0000072E
		public bool IsValid { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002537 File Offset: 0x00000737
		// (set) Token: 0x06000034 RID: 52 RVA: 0x0000253F File Offset: 0x0000073F
		public string ErrorMessage { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002548 File Offset: 0x00000748
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002550 File Offset: 0x00000750
		public string QR { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002559 File Offset: 0x00000759
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002561 File Offset: 0x00000761
		public Exception Exception { get; set; }

		// Token: 0x06000039 RID: 57 RVA: 0x0000256A File Offset: 0x0000076A
		public void SaveQRToFile(string filePath)
		{
			File.WriteAllText(filePath, this.QR);
		}
		
	}
}
