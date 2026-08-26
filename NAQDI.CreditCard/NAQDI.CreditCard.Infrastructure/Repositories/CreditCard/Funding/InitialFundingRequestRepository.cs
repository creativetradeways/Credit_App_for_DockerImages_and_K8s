using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class InitialFundingRequestRepository : Repository<InitialFundingRequest>, IInitialFundingRequestRepository
    {
        private readonly DbSet<InitialFundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InitialFundingRequestRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
