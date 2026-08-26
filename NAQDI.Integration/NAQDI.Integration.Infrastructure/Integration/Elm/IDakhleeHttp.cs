using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public interface IElmAuthHttp
    {
        [Post("/authorization/oauth2/token")]
        Task<ApiResponse<DakhleeTokenResponseDTO>> GetToken(
            [Header("Authorization")] string basicAuth,
            [Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> body);
    }

    public interface IDakhleeHttp
    {
        // DAKHLIGOSIXXXXXX - Employment Status [Gold] Service
        [Get("/dakhli/api/v1/service")]
        Task<ApiResponse<DakhleeGosiOutPutDTO>> GetEmploymentStatus(
            [Header("Authorization")] string bearerToken,
            [Header("service-identifier")] string serviceIdentifier,
            [Query] string customerId);

        // DAKHLINCGRPAYSLIPD - Payslips Service
        [Get("/dakhli/api/v1/service")]
        Task<ApiResponse<DakhleeGovernmentOutPutDTO>> GetPayslips(
            [Header("Authorization")] string bearerToken,
            [Header("service-identifier")] string serviceIdentifier,
            [Query] string nationalNumber,
            [Query] string birthDate,
            [Query] string dateType,
            [Query] string requestReason);
    }
}
