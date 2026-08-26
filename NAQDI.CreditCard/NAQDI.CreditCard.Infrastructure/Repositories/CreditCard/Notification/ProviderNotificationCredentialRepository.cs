using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NAQDI.CreditCard.Core.Entities.CreditCard.Notifications;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Notifications;
using NAQDI.CreditCard.Infrastructure.Data; 
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Notification
{
  
    public class ProviderNotificationCredentialRepository : Repository<ProviderNotificationCredential>, IProviderNotificationCredentialRepository
    {
        private readonly DbSet<ProviderNotificationCredential> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public ProviderNotificationCredentialRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<ProviderNotificationCredential>();
            this._globalInfo = globalInfo;
        }

        public async Task<ProviderNotificationCredential> GetCredentialsByKey(string key)
        {
            return await _dbSet.SingleOrDefaultAsync(x => x.ProviderKey == key);
        }
    }
}
