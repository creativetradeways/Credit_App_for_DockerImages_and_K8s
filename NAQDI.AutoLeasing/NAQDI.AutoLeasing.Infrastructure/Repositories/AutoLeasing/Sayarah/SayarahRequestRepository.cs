using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using System.Threading.Tasks;
using System.Linq;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah
{
    public class SayarahRequestRepository : Repository<SayarahRequest>, ISayarahRequestRepository
    {
        private readonly DbSet<SayarahRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SayarahRequestRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SayarahRequest>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<SayarahRequest> GetByExternalId(string externalId)
        {
            return await Context.SayarahRequest.FirstOrDefaultAsync(p => p.ExternalId == externalId); 

        }
    }
}
