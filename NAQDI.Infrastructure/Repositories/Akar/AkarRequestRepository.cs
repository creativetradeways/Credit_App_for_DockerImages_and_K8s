using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Global;
using CREDIT.Core;
using CREDIT.Infrastructure.Data;
using CREDIT.Core.Entities.Property;
using System.Threading;
using CREDIT.Core.Repositories.Akar;

namespace CREDIT.Infrastructure.Repositories.Akar
{
    public class AqarRequestRepository : Repository<AqarRequest>, IAqarRequestRepository
    {
        private readonly DbSet<AqarRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AqarRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        { 
            _dbSet = Context.Set<AqarRequest>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<AqarRequest> GetByExternalId(string externalId    , CancellationToken token)
        {
            return await Context.AqarRequest.FirstOrDefaultAsync(p => p.ExternalId == externalId, token); 

        }
    }
}
