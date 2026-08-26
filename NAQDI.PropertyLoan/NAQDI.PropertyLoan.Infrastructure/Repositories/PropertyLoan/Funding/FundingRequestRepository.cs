using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding
{
    public class FundingRequestRepository : Repository<FundingRequest>, IFundingRequestRepository
    {
        private readonly DbSet<FundingRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
