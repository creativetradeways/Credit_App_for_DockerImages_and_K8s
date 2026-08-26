using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using CREDIT.Core.Repositories.Providers;

namespace CREDIT.Infrastructure.Repositories.Providers
{
    public class RacCriteriaVersionRepository : Repository<RacCriteriaVersion>, IRacCriteriaVersionRepository
    {
        private readonly DbSet<RacCriteriaVersion> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public RacCriteriaVersionRepository(NaqdiContext context, GlobalInfo globalInfo) : base(context)
        {
            _dbSet = Context.Set<RacCriteriaVersion>();
            _globalInfo = globalInfo;
        }

        public async Task<List<RacCriteriaVersion>> GetVersionsByRacCriteriaIdAsync(
            long racCriteriaId,
            CancellationToken token)
        {
            return await _dbSet
                .Where(x => x.RacCriteriaId == racCriteriaId && !x.IsDeleted)
                .OrderByDescending(x => x.VersionNumber)
                .ToListAsync(token);
        }

        public async Task<RacCriteriaVersion> GetVersionByNumberAsync(
            long racCriteriaId,
            int versionNumber,
            CancellationToken token)
        {
            return await _dbSet
                .FirstOrDefaultAsync(x =>
                    x.RacCriteriaId == racCriteriaId &&
                    x.VersionNumber == versionNumber &&
                    !x.IsDeleted,
                    token);
        }
    }
}
