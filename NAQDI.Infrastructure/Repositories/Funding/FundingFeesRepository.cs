using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Users;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Core.Entities.CREDIT.Funding.Credit;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class FundingFeesRepository : Repository<FundingFees>, IFundingFeesRepository
    {
        private readonly DbSet<FundingFees> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingFeesRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingFees>();
            _globalInfo = globalInfo;
        }


    }
}
