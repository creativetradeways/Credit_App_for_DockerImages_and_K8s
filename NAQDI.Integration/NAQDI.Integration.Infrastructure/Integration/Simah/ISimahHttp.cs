using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Simah
{
    public interface ISimahHttp
    {
        [Post("/api/v1/Identity/login")]
        Task<ApiResponse<string>> Login([Body] ServiceLoginDTO input, CancellationToken token);

        [Post("/api/v2/enquiry/consumer/newv2")]
        Task<ApiResponse<string>> Inquiry(
            [Body] SimahRequestInputDTO input, 
            [Header("Authorization")] string authorization,
            [Header("Language")] string language,
            CancellationToken token);
    }
}
