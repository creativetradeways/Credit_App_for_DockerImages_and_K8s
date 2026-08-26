using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Funding
{
    public interface IInitialFundingRequestRepository : IRepository<InitialFundingRequest>
    {
        Task<InitialFundingRequest> GetFirstOrDefault(string externalId, int productTypeId, CancellationToken token);

    }

}
