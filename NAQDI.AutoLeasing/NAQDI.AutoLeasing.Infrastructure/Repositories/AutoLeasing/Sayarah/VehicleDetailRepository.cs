using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Output;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah
{
    public class VehicleDetailRepository : Repository<VehicleDetail >, IVehicleDetailRepository
    {
        private readonly DbSet<VehicleDetail> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public VehicleDetailRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<VehicleDetail>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<VehicleDetail> GetVehicleDetailByRequestId(long VehicleId)
        {
            return await Context.VehicleDetail.Where(p => p.VehicleId == VehicleId).Include(x=>x.Mileage).Include(x=>x.VehicleColor).Include(x => x.VehicleBodyType).Include(x => x.VehicleIdType)
                .Include(x=>x.VehicleModel).Include(x=>x.VehicleMaker).Include(x=>x.City).Include(x=>x.SayarahResponse).ThenInclude(x=>x.SayarahRequest).OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync();

        }

        public async Task<List<VehicleDetail> > GetVehicleDetailsListById(IEnumerable<int> enumerable)
        {
            return await Context.VehicleDetail.Where(p => enumerable.Contains( p.VehicleId )).Include(x => x.Mileage).Include(x => x.VehicleColor).Include(x=>x.VehicleBodyType).Include(x=>x.VehicleIdType)
               .Include(x => x.VehicleModel).Include(x => x.VehicleMaker).Include(x => x.City).Include(x => x.SayarahResponse).ThenInclude(x => x.SayarahRequest).ToListAsync();

        }
    }
}
