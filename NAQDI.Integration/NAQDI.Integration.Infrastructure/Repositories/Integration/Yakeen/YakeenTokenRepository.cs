using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Yakeen
{
    public class YakeenTokenRepository : Repository<YakeenToken>, IYakeenTokenRepository
    {
        private readonly DbSet<YakeenToken> dbSet;
        private readonly GlobalInfo globalInfo;

        public YakeenTokenRepository(NAQDIIntegrationContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<YakeenToken>();
            this.globalInfo = globalInfo;
        }

        public async Task<YakeenToken> GetLastActive24HToken(CancellationToken token)
        {
            var activetoken = await dbSet.FirstOrDefaultAsync(x => x.CreationDate > DateTime.Now.AddHours(-24) , token );
            if (activetoken != null)
                return activetoken;
            else
                return null;
        }
    }
}
