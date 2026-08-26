using CREDIT.Integration.Core.Entities.Integeration.BlackList;
using CREDIT.Integration.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Nafath
{
    public interface IBlackListServiceRequestRepository : IRepository<BlackListServiceRequest>
    {
        Task<BlackListServiceRequest> GetByClientId(string clientID, CancellationToken token);
    }



}
