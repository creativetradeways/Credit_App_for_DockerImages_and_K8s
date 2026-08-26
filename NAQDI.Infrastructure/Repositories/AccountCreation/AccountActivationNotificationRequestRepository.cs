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
    public class AccountActivationNotificationRequestRepository : Repository<AccountActivationNotificationRequest>, IAccountActivationNotificationRequestRepository
	{
        private readonly DbSet<AccountActivationNotificationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountActivationNotificationRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountActivationNotificationRequest>();
            this._globalInfo = globalInfo;
        }
        public async Task<AccountActivationNotificationRequest> GetFirstOrDefault(string referenceID, CancellationToken token)
        {
            return await Context.AccountActivationNotificationRequest.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync(token);
        }
     
    }


}
