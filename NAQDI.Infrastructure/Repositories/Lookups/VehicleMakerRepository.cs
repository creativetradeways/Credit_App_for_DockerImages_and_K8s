using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Repositories.Lookups;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Lookups
{
    public class VehicleMakerRepository : Repository<VehicleMaker>, IVehicleMakerRepository
    {
        private readonly DbSet<VehicleMaker> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleMakerRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleMaker>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<List<VehicleMaker>> GetAll(CancellationToken token)
        {
            return await Context.VehicleMaker.Include(x=>x.VehicleModels).ToListAsync(token);

        }
    }
}
