using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using NAQDI.CreditCard.Core.Entities.CreditCard.Users;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Users;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class FundingFeesRepository : Repository<FundingFees>, IFundingFeesRepository
    {
        private readonly DbSet<FundingFees> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingFeesRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingFees>();
            _globalInfo = globalInfo;
        }


    }
}
