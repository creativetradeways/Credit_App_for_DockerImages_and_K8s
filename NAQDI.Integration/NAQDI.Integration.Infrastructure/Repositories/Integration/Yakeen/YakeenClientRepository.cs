using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Global;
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
    public class YakeenClientRepository : Repository<YakeenClient>, IYakeenClientRepository
    {
        private readonly DbSet<YakeenClient> dbSet;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettingsConfiguration;
        public YakeenClientRepository(NAQDIIntegrationContext _econtext, GlobalInfo globalInfo , AppSettingsConfiguration appSettingsConfiguration ) 
            : base(_econtext)
        {
            dbSet = context.Set<YakeenClient>();
            this.globalInfo = globalInfo;
            this.appSettingsConfiguration = appSettingsConfiguration;
        }
        public async Task<YakeenClient> GetYakeenClient(string clientId, string birthdate , CancellationToken token)
        {
            var item = await dbSet.AsQueryable().FirstOrDefaultAsync(
                x => x.ClientId == clientId
            && x.DateOfBirth == birthdate
            && DateTime.Now < x.CreateDate.AddDays(appSettingsConfiguration.Settings.YakeenExpiryData) 
            && x.Expired == false
            , token);
            return item;
        }

        public async Task<YakeenClient> GetLatestYakeenClient(string clientId, CancellationToken token)
        {
            var item = await dbSet.AsNoTracking().AsQueryable().OrderByDescending(x=> x.Id).LastOrDefaultAsync(
                x => x.ClientId == clientId , token
            );
            return item;
        }



    }
}
