using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.AutoLeasing.Core;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core;
using CREDIT.Core.Repositories.Sayarah;

namespace CREDIT.Infrastructure.Repositories.Sayarah
{
    public class SayarahResponseRepository : Repository<SayarahResponse >, ISayarahResponseRepository
    {
        private readonly DbSet<SayarahResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public SayarahResponseRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<SayarahResponse>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

    }
}
