using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using CREDIT.Integration.Core.Entities.Logging;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Inegration
{
    public interface INafathWebClient
    {
        Task<string> SendRequest(SendNafathRequestModel request, string requestId, CancellationToken token);

        Task<string> RetriveRequestStatus(RetriveRequestStatusRequestModel request , CancellationToken token);

    }
}
