using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Infrastructure.Data; 
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Notification
{
    public class ProviderNotificationCredentialRepository : Repository<ProviderNotificationCredential>, IProviderNotificationCredentialRepository
    {
        private readonly DbSet<ProviderNotificationCredential> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public ProviderNotificationCredentialRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
