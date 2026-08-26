using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Nafath
{
    public interface INafathRequestRepository : IRepository<NafathRequest>
    {
        Task<List<NafathRequest> > GetAllPending(CancellationToken token);
        Task<NafathRequest > GetNafathCompletedRequest(string nationalId, CancellationToken token);
        Task<NafathRequest> GetNafathCompletedRequestByTransId(string transId, CancellationToken token);
        Task<NafathRequest> GetNafathRequest(string nationalId, CancellationToken token);
        Task<NafathRequest> GetNafathRequestByRequestId(string requestId, CancellationToken token);
        int GetLastRejectedRequestsByClientId(string clientId, int maxTries, CancellationToken token);
        int GetLastRejectedRequestsByUserId(string userId, int maxTries, CancellationToken token);
        bool UserHasSuccessfulNfathCheckToday(string clientId, CancellationToken token);
    }
    


}
