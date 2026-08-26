using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using Refit;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Inegration
{
    public interface IDakhleeWebClient
    {
        Task<DakhleeResponseModel> GetClientDakhleeData(DakhleeInfoRequestModel request, CancellationToken token);
        Task<DakhleeGosiOutPutDTO> DakhleGosi(DakhleeInputDTO model, CancellationToken token);
        Task<DakhleeGovernmentOutPutDTO> DakhleGovernment(DakhleeInputDTO model, CancellationToken token);

    }
}
