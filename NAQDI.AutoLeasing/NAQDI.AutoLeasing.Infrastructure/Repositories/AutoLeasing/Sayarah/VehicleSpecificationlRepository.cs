using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah
{
    public class VehicleSpecificationlRepository : Repository<VehicleSpecification>, IVehicleSpecificationRepository
    {
        private readonly DbSet<VehicleSpecification> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleSpecificationlRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleSpecification>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }
    }
}
