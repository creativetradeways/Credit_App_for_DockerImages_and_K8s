using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding
{
    public class InitialFundingRequestRepository : Repository<InitialFundingRequest>, IInitialFundingRequestRepository
    {
        private readonly DbSet<InitialFundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InitialFundingRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
