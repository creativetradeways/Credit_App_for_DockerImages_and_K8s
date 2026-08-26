using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Lean
{
	public interface ILeanIbanHttp
	{

		[Post("/verifications/v2/iban")]
		Task<ApiResponse<LeanIbanVerificationResponse>> VerifyIban([Body] LeanIbanVerificationRequest request, [Header("Authorization")] string authorization);
	}
}
