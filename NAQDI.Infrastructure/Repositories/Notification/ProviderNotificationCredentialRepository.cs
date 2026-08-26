using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Notifications;
using CREDIT.Infrastructure.Data; 
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Notification
{
    public class ProviderNotificationCredentialRepository : Repository<ProviderNotificationCredential>, IProviderNotificationCredentialRepository
    {
        private readonly DbSet<ProviderNotificationCredential> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public ProviderNotificationCredentialRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<ProviderNotificationCredential>();
            this._globalInfo = globalInfo;
        }

        public async Task<ProviderNotificationCredential> GetCredentialsByKey(string key )
        {
            return await _dbSet.SingleOrDefaultAsync(x => x.ProviderKey == key );
        }
    }
}
