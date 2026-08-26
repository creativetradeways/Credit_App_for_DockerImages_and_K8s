using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Nafath.Input;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface INafathService
    {
       // Task<BaseOutput<SendRequestResponseModel>> SendRequest(SendRequestRequestModel model, string channel, string userId, CancellationToken token);
       // Task<BaseOutput<RetriveRequestStatusResponseModel>> RetriveRequestStatus(NafathRequestInput model, string channel, string userId, CancellationToken token);
        Task<List<BaseOutput<RetriveRequestStatusResponseModel>>> GetStatusOfPendingNafathRequests(CancellationToken token);
    }
}
