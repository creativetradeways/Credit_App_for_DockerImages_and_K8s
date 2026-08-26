using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Funding;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class FundingRequestRepository : Repository<FundingRequest>, IFundingRequestRepository
    {
        private readonly DbSet<FundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<FundingRequest> GetFirstOrDefault(string externalid, string clientid, int productTypeId , CancellationToken token)
        {
            return await Context.FundingRequest.Where(p => p.ClientId == clientid && p.ExternalId == externalid && p.ProductTypeId == productTypeId).FirstOrDefaultAsync(token);
        }
    }
}
