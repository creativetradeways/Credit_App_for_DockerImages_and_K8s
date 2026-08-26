using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;

namespace CREDIT.Integration.Application.Services.Interfaces
{
	public interface ILeanService
	{
		Task<BaseOutput<LeanIbanVerificationResponse>> VerifyIbanAsync(LeanIbanVerificationRequest request, CancellationToken token);
	}
}
