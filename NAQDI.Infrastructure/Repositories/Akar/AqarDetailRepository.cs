using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Global;
using CREDIT.Core;
using CREDIT.Infrastructure.Data;
using CREDIT.Core.Entities.Property;
using System.Threading;
using CREDIT.Core.Repositories.Akar;

namespace CREDIT.Infrastructure.Repositories.Akar
{
    public class AqarDetailRepository : Repository<AqarDetail >, IAqarDetailRepository
    {
        private readonly DbSet<AqarDetail> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AqarDetailRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<AqarDetail>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<AqarDetail> GetAqarDetailByRequestId(long AqarId , CancellationToken token)
        {
            return await Context.AqarDetail.Where(p => p.Id == AqarId).OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync(token);

        }

        public async Task<List<AqarDetail> > GetAqarDetailsListById(IEnumerable<long> enumerable, CancellationToken token)
        {
            return await Context.AqarDetail.Include(x=>x.AdditionalInformation).Include(x => x.FeaturesAndAmenities).Include(x => x.ContentsOFProperty).Where(p => enumerable.Contains( p.Id )).ToListAsync(token);

        }
    }
}
