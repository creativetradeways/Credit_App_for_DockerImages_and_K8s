using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Funding;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class FundingRequestAttachmentRepository : Repository<FundingRequestAttachment>, IFundingRequestAttachmentRepository
    {
        private readonly DbSet<FundingRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestAttachmentRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingRequestAttachment>();
            this._globalInfo = globalInfo;
        }

        public async Task<FundingRequestAttachment> GetFirstOrDefault(CancellationToken token)
        {
            return null;
        }
    }
}
