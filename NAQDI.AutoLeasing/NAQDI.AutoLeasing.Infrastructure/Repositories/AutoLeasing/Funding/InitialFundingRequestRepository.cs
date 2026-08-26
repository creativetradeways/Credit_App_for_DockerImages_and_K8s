using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Funding
{
    public class InitialFundingRequestRepository : Repository<InitialFundingRequest>, IInitialFundingRequestRepository
    {
        private readonly DbSet<InitialFundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InitialFundingRequestRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<InitialFundingRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<InitialFundingRequest> GetFirstOrDefault(string externalId)
        {
            return await Context.InitialFundingRequest.Where(p => p.ExternalId == externalId).FirstOrDefaultAsync();
        }
    }


}
