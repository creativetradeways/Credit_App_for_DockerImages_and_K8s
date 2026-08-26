using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Funding
{
    public interface IFundingRequestRepository : IRepository<FundingRequest>
    {
        Task<FundingRequest> GetFirstOrDefault(string externalid, string clientid, int productTypeId, CancellationToken token);
    }

}
