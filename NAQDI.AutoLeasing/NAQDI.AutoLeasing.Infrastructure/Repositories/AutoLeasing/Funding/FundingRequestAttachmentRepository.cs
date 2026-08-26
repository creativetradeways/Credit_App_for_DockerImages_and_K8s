using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Funding
{
    public class FundingRequestAttachmentRepository : Repository<FundingRequestAttachment>, IFundingRequestAttachmentRepository
    {
        private readonly DbSet<FundingRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestAttachmentRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingRequestAttachment>();
            this._globalInfo = globalInfo;
        }

        public async Task<FundingRequestAttachment> GetFirstOrDefault()
        {
            return null;
        }
    }
}
