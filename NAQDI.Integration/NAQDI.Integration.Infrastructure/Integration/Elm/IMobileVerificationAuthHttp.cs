using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public interface IMobileVerificationAuthHttp
    {
		[Headers("Content-Type: application/x-www-form-urlencoded")]
		[Post("/authorization/oauth2/token")]
		Task<ApiResponse<MobileVerificationTokenResponseDto>> GetToken(
			[Header("Authorization")] string authorization,
			[Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, 
			CancellationToken token);
    }
}

