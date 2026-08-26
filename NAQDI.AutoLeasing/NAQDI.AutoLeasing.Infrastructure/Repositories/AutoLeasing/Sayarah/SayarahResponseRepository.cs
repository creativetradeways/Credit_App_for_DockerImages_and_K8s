using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah
{
    public class SayarahResponseRepository : Repository<SayarahResponse >, ISayarahResponseRepository
    {
        private readonly DbSet<SayarahResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SayarahResponseRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SayarahResponse>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

    }
}
