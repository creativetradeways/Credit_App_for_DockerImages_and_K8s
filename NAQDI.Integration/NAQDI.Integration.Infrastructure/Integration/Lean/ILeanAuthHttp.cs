using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Lean
{
	public interface ILeanAuthHttp
	{
		[Headers("Content-Type: application/x-www-form-urlencoded")]
		[Post("/oauth2/token")]
		Task<ApiResponse<LeanTokenResponseDto>> LeanToken([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken token);
	}
}
