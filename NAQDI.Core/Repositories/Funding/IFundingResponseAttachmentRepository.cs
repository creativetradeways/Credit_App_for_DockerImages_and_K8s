using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Funding
{
    public interface IFundingResponseAttachmentRepository : IRepository<FundingResponseAttachment>
    {
        Task<FundingResponseAttachment> GetFirstOrDefault(long quotationResId, long code, CancellationToken token);
        Task<List<FundingResponseAttachment>> GetFundingResponseAttachmentsByFundingResponseId(List<long> ResId, CancellationToken token);
    }

}
