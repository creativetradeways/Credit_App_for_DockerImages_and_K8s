using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.AutoLeasing.Core;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Inquiry;
using System.Threading.Tasks;
using System.Linq;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core;
using System.Threading;
using CREDIT.Core.Repositories.Sayarah;

namespace CREDIT.Infrastructure.Repositories.Sayarah
{
    public class SayarahRequestRepository : Repository<SayarahRequest>, ISayarahRequestRepository
    {
        private readonly DbSet<SayarahRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SayarahRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SayarahRequest>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<SayarahRequest> GetByExternalId(string externalId, CancellationToken token)
        {
            return await Context.SayarahRequest.FirstOrDefaultAsync(p => p.ExternalId == externalId , token); 

        }
    }
}
