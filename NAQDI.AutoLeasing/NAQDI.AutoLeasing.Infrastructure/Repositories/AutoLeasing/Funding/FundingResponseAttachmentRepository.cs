using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Funding
{
    public class FundingResponseAttachmentRepository : Repository<FundingResponseAttachment>, IFundingResponseAttachmentRepository
    {
        private readonly DbSet<FundingResponseAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseAttachmentRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingResponseAttachment>();
            this._globalInfo = globalInfo;
        }


        public async Task<FundingResponseAttachment> GetFirstOrDefault(long fundingResId, long code)
        {
            return await Context.FundingResponseAttachment.Where(p => p.FundingResponseId == fundingResId && p.AttachmentCode == code).FirstOrDefaultAsync();

        }
    }
}
