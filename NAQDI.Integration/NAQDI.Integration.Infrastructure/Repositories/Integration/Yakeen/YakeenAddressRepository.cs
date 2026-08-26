using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Integration.Nafath;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Yakeen
{
    public class YakeenAddressRepository : Repository<YakeenAddress>, IYakeenAddressRepository
    {
        private readonly DbSet<YakeenAddress> dbSet;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettingsConfiguration;
        public YakeenAddressRepository(NAQDIIntegrationContext _econtext, GlobalInfo globalInfo , AppSettingsConfiguration appSettingsConfiguration)
            : base(_econtext)
        {
            dbSet = context.Set<YakeenAddress>();
            this.globalInfo = globalInfo;
            this.appSettingsConfiguration = appSettingsConfiguration;
        }
        public async Task<YakeenAddress> GetLatestYakeenAddress(string clientId , CancellationToken token)
        {
            var item = await context.YakeenAddresses.OrderByDescending(x=> x.Id).LastOrDefaultAsync(x => x.ClientId == clientId , token);
            return item;
        }
    }    
}
