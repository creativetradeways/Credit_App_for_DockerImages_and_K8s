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
    public class FundingRequestRepository : Repository<FundingRequest>, IFundingRequestRepository
    {
        private readonly DbSet<FundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<FundingRequest> GetFirstOrDefault(string externalid, string clientid)
        {
            return await Context.FundingRequest.Where(p => p.ClientId == clientid && p.ExternalId == externalid).FirstOrDefaultAsync();
        }
    }
}
