using CREDIT.Integration.Core.Dto.Integeration.Providers;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using CREDIT.Integration.Core.Entities.Integeration;
using CREDIT.Integration.Core.Entities.Logging;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Inegration
{
    public interface IBlackListWebClient
    {
        Task<string> SendRequest(BlackListRequestModel request , CancellationToken token); 

    }
}
