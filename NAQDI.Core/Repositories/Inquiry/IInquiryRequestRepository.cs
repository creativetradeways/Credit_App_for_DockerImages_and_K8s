using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Inquiry
{
    public interface IInquiryRequestRepository : IRepository<InquiryRequest>
    {
        Task<InquiryRequest> GetFirstOrDefault(string externalId, string clientId, int productTypeId, CancellationToken token);
        Task<InquiryRequest> GetFirstOrDefault(string externalId, int ProductTypeId, CancellationToken token);
        Task<List<InquiryRequest>> GetInquiriesForClient(string clientId, CancellationToken token);
        Task<InquiryRequest> GetInquiryRequestByProductID(int productId , string clientId, CancellationToken token);

        Task<InquiryRequest> GetLastInquiryForClient(string clientId, int ProductTypeId, CancellationToken token);
        Task<InquiryRequest> GetLastInquiryWithRelatedDataForClient(string clientId, int ProductTypeId, CancellationToken token);
        Task<RBDataModels> GetRBDataMapping(int EducationId, int SocialStatusId, int SecondaryIncomeTypeId, int selectedMilitaryRank, CancellationToken token);
    }
}
