using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Notifications;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications;
using NAQDI.AutoLeasing.Infrastructure.Data; 
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Notification
{
  
    public class ProviderNotificationCredentialRepository : Repository<ProviderNotificationCredential>, IProviderNotificationCredentialRepository
    {
        private readonly DbSet<ProviderNotificationCredential> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public ProviderNotificationCredentialRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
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
