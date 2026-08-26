using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Lookups
{
    
    public class VehicleMarketPlaceRepository : Repository<VehicleMarketPlace>, IVehicleMarketPlaceRepository
    {
        private readonly DbSet<VehicleMarketPlace> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleMarketPlaceRepository(NaqdiContext econtext, GlobalInfo globalInfo,
           AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleMarketPlace>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

    }
}
