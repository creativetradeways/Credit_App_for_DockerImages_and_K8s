using NAQDI.Core.Entities.PropertyLoan.Funding;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Funding
{
    public interface IFundingResponseAttachmentRepository : IRepository<FundingResponseAttachment>
    {
        Task<FundingResponseAttachment> GetFirstOrDefault(long quotationResId, long code);
    }

}
