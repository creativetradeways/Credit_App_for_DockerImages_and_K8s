using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.Entities.Lookups;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using System.Threading;
using CREDIT.Core.Repositories.Sayarah;

namespace CREDIT.Infrastructure.Repositories.Sayarah
{
    public class VehicleDetailRepository : Repository<VehicleDetail >, IVehicleDetailRepository
    {
        private readonly DbSet<VehicleDetail> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleDetailRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleDetail>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<VehicleDetail> GetVehicleDetailByRequestId(long VehicleId , CancellationToken token)
        {
            return await Context.VehicleDetail.Where(p => p.VehicleId == VehicleId).Include(x=>x.Mileage).Include(x=>x.VehicleColor).Include(x => x.VehicleBodyType).Include(x => x.VehicleIdType)
                .Include(x=>x.VehicleModel).Include(x=>x.VehicleMaker).Include(x=>x.City).Include(x=>x.SayarahResponse).ThenInclude(x=>x.SayarahRequest).OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync(token);

        }

        public async Task<List<VehicleDetail> > GetVehicleDetailsListById(IEnumerable<int> enumerable, CancellationToken token)
        {
            return await Context.VehicleDetail.Where(p => enumerable.Contains( p.VehicleId )).Include(x => x.Mileage).Include(x => x.VehicleColor).Include(x=>x.VehicleBodyType).Include(x=>x.VehicleIdType)
               .Include(x => x.VehicleModel).Include(x => x.VehicleMaker).Include(x => x.City).Include(x => x.SayarahResponse).ThenInclude(x => x.SayarahRequest).ToListAsync(token);

        }
        public async Task<VehicleDetail> GetVehicleValueById(long VehicleId, CancellationToken token)
        {
            return await Context.VehicleDetail.Where(p => p.VehicleId == VehicleId).FirstOrDefaultAsync(token);
        }
    }
}
