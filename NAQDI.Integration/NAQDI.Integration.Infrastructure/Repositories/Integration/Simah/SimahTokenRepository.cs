using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Threading;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Simah
{
    public class SimahTokenRepository : Repository<SimahToken>, 
        CREDIT.Integration.Core.Repositories.Integration.Simah.ISimahTokenRepository
    {
        private readonly DbSet<SimahToken> dbSet;
        private readonly GlobalInfo globalInfo;

        public SimahTokenRepository(NAQDIIntegrationContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<SimahToken>();
            this.globalInfo = globalInfo;
        }

        public async Task<SimahToken> GetLastActive24HToken(CancellationToken token)
        {
            // Get the most recent active token created within the last 24 hours
            var activetoken = await dbSet
                .Where(x => x.IsActive && x.CreationDate > DateTime.Now.AddHours(-24))
                .OrderByDescending(x => x.CreationDate)
                .FirstOrDefaultAsync(token);
            
            return activetoken;
        }
    }
}
