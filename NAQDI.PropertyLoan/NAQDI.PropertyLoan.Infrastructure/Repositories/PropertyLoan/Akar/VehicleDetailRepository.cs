using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Core.Entities.Aqar;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Aqar;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Infrastructure.Data;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah
{
    public class AqarDetailRepository : Repository<AqarDetail >, IAqarDetailRepository
    {
        private readonly DbSet<AqarDetail> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AqarDetailRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<AqarDetail>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<AqarDetail> GetAqarDetailByRequestId(long AqarId)
        {
            return await Context.AqarDetail.Where(p => p.Id == AqarId).OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync();

        }

        public async Task<List<AqarDetail> > GetAqarDetailsListById(IEnumerable<long> enumerable)
        {
            return await Context.AqarDetail.Include(x=>x.AdditionalInformation).Include(x => x.FeaturesAndAmenities).Include(x => x.ContentsOFProperty).Where(p => enumerable.Contains( p.Id )).ToListAsync();

        }
    }
}
