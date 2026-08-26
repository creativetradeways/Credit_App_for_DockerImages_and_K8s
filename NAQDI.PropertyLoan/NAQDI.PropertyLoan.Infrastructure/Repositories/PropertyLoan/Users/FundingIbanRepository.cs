using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Users;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Users;
using Org.BouncyCastle.Ocsp;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Users
{
    public class FundingIbanRepository : Repository<FundingIban>, IFundingIbanRepository
    {
        private readonly DbSet<FundingIban> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingIbanRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingIban>();
            this._globalInfo = globalInfo;
        }

        public async Task<FundingIban> GetUserIban(string externalId, long providerId)
        {
            return await _dbSet.Where(x => x.ExternalId == externalId && x.ProviderId == providerId).OrderByDescending(x => x.Id).FirstOrDefaultAsync();

        }

        public async Task<FundingIban> GetUserIbanByExternalId(  string refId)
        {
            return await _dbSet.Where(x =>   x.ExternalId == refId ).OrderByDescending(x => x.Id).FirstOrDefaultAsync();

        }
    }
}
