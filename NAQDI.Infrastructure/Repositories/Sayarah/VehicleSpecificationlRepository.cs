using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Repositories.Sayarah;

namespace CREDIT.Infrastructure.Repositories.Sayarah
{
    public class VehicleSpecificationlRepository : Repository<VehicleSpecification>, IVehicleSpecificationRepository
    {
        private readonly DbSet<VehicleSpecification> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleSpecificationlRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleSpecification>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }
    }
}
