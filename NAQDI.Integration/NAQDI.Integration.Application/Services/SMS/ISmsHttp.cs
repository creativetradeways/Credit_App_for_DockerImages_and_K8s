using Refit;

namespace CREDIT.Integration.Application.Services.SMS
{
    public interface ISmsHttp
    {
        [Post("/gw/sendsms.php")]
        [Headers("Content-Type: application/json")]
        Task<ApiResponse<STCSMSResponseDto>> Send([Body] MsegatSmsRequestDto request, CancellationToken token);
    }
}
