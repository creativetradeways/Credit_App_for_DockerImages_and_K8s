using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Funding
{
    public interface IFundingResponseRepository : IRepository<FundingResponse>
    {
        Task<List<FundingResponse>> GetAllFundingByUserIdAsync(string userId, int productTypeId, CancellationToken token);
        Task<FundingResponse> GetFunding(string refId, int ProductTypeId, CancellationToken token);
        Task<FundingResponse> GetFunding(string refId, string externalId, int ProductTypeId, CancellationToken token);
        Task<FundingResponse> UpdateFundingResponse(FundingResponse response, CancellationToken token);
        Task<List<FundingResponse>> GetUserLastFundingByExternalId(string externalId, int ProductTypeId, CancellationToken token);
        Task<FundingResponse> GetUserLastFundingByExternalIdAndReferenceId(string externalId, string referenceId, int ProductTypeId, CancellationToken token);
        Task<List<FundingResponse>> GetAllFundingByUserIdAndReference(string userId, List<string> refId, int ProductTypeId, CancellationToken token);
        Task<List<FundingResponse>> GetLastActiveQuotationsByInquiryId(long inquiryId, CancellationToken token);
        Task<List<FundingResponse>> GetAllFundingsByUserIdAndTypeAsync(string userId, bool isInitital, CancellationToken token);
        Task<int> UpdateFundingResponseStatus(string referenceId, bool IsOfferAccepted, string rejectionReason, CancellationToken token);
        Task<List<FundingResponse>> GetListOfOfferRejected(string userID, CancellationToken token);
        Task<List<FundingResponse>> GetListPaymentUnUsed(string userID, CancellationToken token);
        Task<int> UpdateFundingResponsePaymentStatus(string referenceId, string userId, bool isPaymentUsed, CancellationToken token);
    }

}
