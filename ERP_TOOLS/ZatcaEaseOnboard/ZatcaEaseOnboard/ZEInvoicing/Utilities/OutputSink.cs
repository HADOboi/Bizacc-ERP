using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x0200000A RID: 10
	internal class OutputSink : IDisposable
	{
		// Token: 0x06000017 RID: 23
		[DllImport("kernel32.dll")]
		public static extern IntPtr GetStdHandle(int nStdHandle);

		// Token: 0x06000018 RID: 24
		[DllImport("kernel32.dll")]
		public static extern int SetStdHandle(int nStdHandle, IntPtr hHandle);

		// Token: 0x06000019 RID: 25 RVA: 0x00002A48 File Offset: 0x00000C48
		public OutputSink()
		{
			this._oldOutHandle = OutputSink.GetStdHandle(-11);
			this._oldErrorHandle = OutputSink.GetStdHandle(-12);
			this._oldOut = Console.Out;
			this._oldError = Console.Error;
			Console.SetOut(TextWriter.Null);
			Console.SetError(TextWriter.Null);
			OutputSink.SetStdHandle(-11, IntPtr.Zero);
			OutputSink.SetStdHandle(-12, IntPtr.Zero);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002AB9 File Offset: 0x00000CB9
		public void Dispose()
		{
			OutputSink.SetStdHandle(-11, this._oldOutHandle);
			OutputSink.SetStdHandle(-12, this._oldErrorHandle);
			Console.SetOut(this._oldOut);
			Console.SetError(this._oldError);
		}

		// Token: 0x04000037 RID: 55
		private readonly TextWriter _oldOut;

		// Token: 0x04000038 RID: 56
		private readonly TextWriter _oldError;

		// Token: 0x04000039 RID: 57
		private readonly IntPtr _oldOutHandle;

		// Token: 0x0400003A RID: 58
		private readonly IntPtr _oldErrorHandle;
	}
}
