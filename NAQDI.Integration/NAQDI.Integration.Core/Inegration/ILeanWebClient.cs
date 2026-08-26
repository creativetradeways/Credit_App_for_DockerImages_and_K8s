using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;

namespace CREDIT.Integration.Core.Inegration
{
	public interface ILeanWebClient
	{
		Task<LeanIbanVerificationResponse> VerifyIban(LeanIbanVerificationRequest request, CancellationToken token);

	}
}
