using NAQDI.Core.Entities.PropertyLoan.Funding;
using NAQDI.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Funding
{
    public interface IFundingResponseRepository : IRepository<FundingResponse>
    {
        Task<List<FundingResponse>> GetAllFundingByUserIdAsync(string userId);
        Task<FundingResponse> GetFunding(string refId);
        Task<FundingResponse> GetFunding(string refId, string externalId);
        Task<FundingResponse> UpdateFundingResponse(FundingResponse response);

    }

}
