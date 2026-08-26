using System.Threading.Tasks;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using System;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IDakhleeService
    {
        Task<List<DakhleeClient>> GetAllDakhleeData(string ClientId, CancellationToken token);
        Task<BaseOutput<DakhleeResponseModel>> GetClientDakhleeData(DakhleeInfoRequestModel request, CancellationToken token);
        //Task<BaseOutput<DakhleeResponseModel>> GetClientDakhleeCachedData(DakhleeInputDTO request, CancellationToken token);
        Task<BaseOutput<DakhleeClient>> GetDakhlee(DakhleeInputDTO model, CancellationToken token);
        //Task<BaseOutput<DakhleeClient>> DakhleeGosi(DakhleeInputDTO model, CancellationToken token);
        //Task<BaseOutput<DakhleeClient>> DakhleeGovernment(DakhleeInputDTO model, CancellationToken token);
        Task<DakhleeClient> GetDakhleeClientByNin(string  ClientId, CancellationToken token);
        //(bool accepted, int months) JoinDateAccepted(DakhleeClient dakhleeClient, CancellationToken token);
        decimal SafeParseDecimalFromEncryptedString(string value);
    }
}
