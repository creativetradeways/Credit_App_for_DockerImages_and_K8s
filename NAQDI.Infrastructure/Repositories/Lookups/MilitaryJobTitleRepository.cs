using CREDIT.Core;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;

namespace CREDIT.Infrastructure.Repositories.Lookups
{
    public class MilitaryJobTitleRepository : Repository<MilitaryJobTitle>, IMilitaryJobTitleRepository 
    {
        private readonly DbSet<MilitaryJobTitle> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public MilitaryJobTitleRepository(NaqdiContext context, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(context)
        {
            _dbSet = Context.Set<MilitaryJobTitle>();
            _globalInfo = globalInfo;
            _settings = settings;
        }
        public async Task<List<MilitaryJobTitle>> GetByIdsAsync(List<int> ids, CancellationToken token)
        {
            return await _dbSet.Where(entity => ids.Contains(entity.Id)).ToListAsync(token);
        }
    }
}
