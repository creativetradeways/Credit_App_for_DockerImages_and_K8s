using NAQDI.Core.Entities.PropertyLoan.Inquiry;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Inquiry
{
    public interface IInquiryRequestRepository : IRepository<InquiryRequest>
    {
        Task<InquiryRequest> GetFirstOrDefault(string externalId, string clientId);
        Task<InquiryRequest> GetFirstOrDefault(string externalId);
        Task<InquiryRequest> GetInquiryRequestByProductID(int productId , string clientId);


    }
}
