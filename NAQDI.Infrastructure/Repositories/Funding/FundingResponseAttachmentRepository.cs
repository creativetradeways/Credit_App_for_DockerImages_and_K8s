using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Funding;
using System.Collections.Generic;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class FundingResponseAttachmentRepository : Repository<FundingResponseAttachment>, IFundingResponseAttachmentRepository
    {
        private readonly DbSet<FundingResponseAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseAttachmentRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingResponseAttachment>();
            this._globalInfo = globalInfo;
        }


        public async Task<FundingResponseAttachment> GetFirstOrDefault(long fundingResId, long code , CancellationToken token)
        {
            return await Context.FundingResponseAttachment.Where(p => p.FundingResponseId == fundingResId && p.AttachmentCode == code).FirstOrDefaultAsync(token);

        }

        public async Task<List<FundingResponseAttachment>> GetFundingResponseAttachmentsByFundingResponseId(List<long> ResId, CancellationToken token)
        {

            return await Context.FundingResponseAttachment.Where(p => ResId.Any(x => x.Equals(p.FundingResponseId))).ToListAsync(token);

        }
    }
}
