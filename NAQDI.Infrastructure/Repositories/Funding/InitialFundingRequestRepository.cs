using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Funding;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class InitialFundingRequestRepository : Repository<InitialFundingRequest>, IInitialFundingRequestRepository
    {
        private readonly DbSet<InitialFundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InitialFundingRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<InitialFundingRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<InitialFundingRequest> GetFirstOrDefault(string externalId, int productTypeId, CancellationToken token)
        {
            return await Context.InitialFundingRequest.Where(p => p.ExternalId == externalId && p.ProductTypeId == productTypeId).FirstOrDefaultAsync(token);
        }
    }


}
