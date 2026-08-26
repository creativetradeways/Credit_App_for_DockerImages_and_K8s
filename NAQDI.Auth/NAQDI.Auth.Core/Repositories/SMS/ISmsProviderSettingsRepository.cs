using CREDIT.Auth.Core.Entities.Integeration.SMS;
using CREDIT.Auth.Core.Repositories.Base;
using Newtonsoft.Json.Linq;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Repositories.SMS
{
    public interface ISmsProviderSettingsRepository : IRepository<SMSProviderSettings>
    {
        Task<SMSProviderSettings> GetFirstOrDefault( CancellationToken token , Expression<Func<SMSProviderSettings, bool>> predicate = null );
    }
}
