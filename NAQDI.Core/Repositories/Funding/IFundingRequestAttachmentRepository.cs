using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Funding
{
    public interface IFundingRequestAttachmentRepository : IRepository<FundingRequestAttachment>
    {
        Task<FundingRequestAttachment> GetFirstOrDefault(CancellationToken token);
    }

}
