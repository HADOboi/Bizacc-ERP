using System;
using System.Collections.Generic;
using System.Xml;

namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x02000009 RID: 9
	public class CustomUrlResovler : XmlUrlResolver
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002A3C File Offset: 0x00000C3C
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			throw new InvalidOperationException("[Security Issue] A security vulnerability is detected.Operation aborted");
		}

		// Token: 0x04000036 RID: 54
		private readonly HashSet<string> allowedUris;
	}
}
