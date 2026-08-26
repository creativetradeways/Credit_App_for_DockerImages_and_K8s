using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class VehicleModelRepository : Repository<VehicleModel >, IVehicleModelRepository
    {
        private readonly DbSet<VehicleModel> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleModelRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleModel>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

    }
}
