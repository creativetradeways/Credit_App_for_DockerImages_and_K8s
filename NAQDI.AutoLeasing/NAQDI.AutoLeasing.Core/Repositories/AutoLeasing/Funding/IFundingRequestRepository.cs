using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding
{
    public interface IFundingRequestRepository : IRepository<FundingRequest>
    {
        Task<FundingRequest> GetFirstOrDefault(string externalid, string clientid);
    }

}
