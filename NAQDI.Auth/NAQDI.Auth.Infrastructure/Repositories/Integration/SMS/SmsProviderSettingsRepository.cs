using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Entities.Integeration.SMS;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.SMS;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Repositories.Integration.SMS
{
    public class SmsProviderSettingsRepository : Repository<SMSProviderSettings>, ISmsProviderSettingsRepository
    {
        private readonly DbSet<SMSProviderSettings> dbSet;
        private readonly GlobalInfo globalInfo;

        public SmsProviderSettingsRepository(NAQDIAuthContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<SMSProviderSettings>();
            this.globalInfo = globalInfo;
        }

        public async Task<SMSProviderSettings> GetFirstOrDefault(  CancellationToken token , Expression<Func<SMSProviderSettings, bool>> predicate = null)
        {
            return await context.SMSProviderSettings.FirstOrDefaultAsync(predicate, token);
        }
    }
}
