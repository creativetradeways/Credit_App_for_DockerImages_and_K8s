using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public interface IYakeenLoginHttp
    {
        [Get("/login")]
        [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "username:NAQDI_FIN_TRIAL_YAK", "password:OL2G3fp8BmqT688ZMADx")]
        Task<ApiResponse<YakeenLoginResponseDTO>> YakeenLogin([Header("app-id")] string appid,
                                                              [Header("app-key")] string appkey,
                                                              [Header("username")] string username,
                                                              [Header("password")] string password,
                                                              CancellationToken token);
}
}
