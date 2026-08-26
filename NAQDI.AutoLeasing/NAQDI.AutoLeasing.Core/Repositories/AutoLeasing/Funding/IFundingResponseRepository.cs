using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding
{
	public interface IFundingResponseRepository : IRepository<FundingResponse>
	{
		Task<List<FundingResponse>> GetAllFundingByUserIdAsync(string userId);
		Task<FundingResponse> GetFunding(string refId);
		Task<FundingResponse> GetFunding(string refId, string externalId);
		Task<FundingResponse> UpdateFundingResponse(FundingResponse response);
		Task<List<FundingResponse>> GetUserLastFundingByExternalId(string externalId);
		Task<FundingResponse> GetUserLastFundingByExternalIdAndReferenceId(string externalId, string referenceId);

        Task<List<FundingResponse>> GetLastActiveQuotationsByInquiryId(long inquiryId);

	}
}
