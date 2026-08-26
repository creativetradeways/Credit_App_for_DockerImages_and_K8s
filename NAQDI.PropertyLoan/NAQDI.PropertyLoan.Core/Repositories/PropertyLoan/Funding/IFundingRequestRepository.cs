using NAQDI.Core.Entities.PropertyLoan.Funding;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Funding
{
    public interface IFundingRequestRepository : IRepository<FundingRequest>
    {
        Task<FundingRequest> GetFirstOrDefault(string externalid, string clientid);
    }

}
