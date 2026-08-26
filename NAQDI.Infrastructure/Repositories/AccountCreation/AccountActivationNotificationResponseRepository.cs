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
    public class AccountActivationNotificationResponseRepository : Repository<AccountActivationNotificationResponse>, IAccountActivationNotificationResponseRepository
	{
        private readonly DbSet<AccountActivationNotificationResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountActivationNotificationResponseRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountActivationNotificationResponse>();
            this._globalInfo = globalInfo;
        }
        public async Task<AccountActivationNotificationResponse> GetFirstOrDefault(string referenceID , CancellationToken token)
        {
            return await Context.AccountActivationNotificationResponse.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync(token);
        }
       
    }


}
