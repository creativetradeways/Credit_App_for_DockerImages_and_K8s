using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class FundingRequestRepository : Repository<FundingRequest>, IFundingRequestRepository
    {
        private readonly DbSet<FundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
