using System;
using ZatcaEaseOnboard.Contracts.Models;

namespace ZatcaEaseOnboard.Contracts
{
	// Token: 0x02000002 RID: 2
	public interface ICsrGenerator
	{
		// Token: 0x06000001 RID: 1
		CsrResult GenerateCsr(CsrGenerationDto csrGenerationDto, EnvironmentType environment, bool pemFormat = false);
	}
}
