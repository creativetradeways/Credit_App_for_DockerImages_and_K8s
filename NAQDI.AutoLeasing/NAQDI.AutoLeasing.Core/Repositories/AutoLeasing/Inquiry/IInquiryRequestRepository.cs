using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Inquiry
{
    public interface IInquiryRequestRepository : IRepository<InquiryRequest>
    {
        Task<InquiryRequest> GetFirstOrDefault(string externalId, string clientId);
        Task<InquiryRequest> GetFirstOrDefault(string externalId);
        Task<InquiryRequest> GetInquiryRequestByProductID(int productId , string clientId);
        Task<InquiryRequest> GetLastInquiryForClient(string clientId);
        Task<InquiryRequest> GetLastInquiryWithRelatedDataForClient(string clientId);

    }
}
