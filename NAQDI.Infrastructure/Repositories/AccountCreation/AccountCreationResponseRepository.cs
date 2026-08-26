using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Repositories.AccountCreation;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.AccountCreation
{
    public class AccountCreationResponseRepository : Repository<AccountCreationResponse>, IAccountCreationResponseRepository
	{
        private readonly DbSet<AccountCreationResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountCreationResponseRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountCreationResponse>();
            this._globalInfo = globalInfo;
        }

      
        public async Task<AccountCreationResponse> GetFirstOrDefault(string referenceID, CancellationToken token)
        {
            return await Context.AccountCreationResponse.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync(token);
        }
   
    }


}
