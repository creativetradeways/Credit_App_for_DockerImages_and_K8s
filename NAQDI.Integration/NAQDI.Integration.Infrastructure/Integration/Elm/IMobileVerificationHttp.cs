using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public interface IMobileVerificationHttp
    {
		[Get("/api/v1/mobile-verification/service?personId={personId}&mobileNumber={mobileNumber}")]
		Task<ApiResponse<MobileVerificationOutPutDTO>> YakeenMobileVerification(
			[AliasAs("personId")] string personId,
			[AliasAs("mobileNumber")] string mobileNumber,
			[Header("Authorization")] string authorization,
			[Header("Service-identifier")] string serviceIdentifier,
			CancellationToken token);
    }
}
