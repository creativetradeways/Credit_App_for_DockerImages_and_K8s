using Microsoft.EntityFrameworkCore;
using CREDIT.AutoLeasing.Core;
using CREDIT.Core;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Lookups
{
    public class NationalityRepository : Repository<Nationality>, INationalityRepository
    {
        private readonly DbSet<Nationality> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public NationalityRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Nationality>();
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<Nationality > GetByCode(string code, CancellationToken token)
        {
            return await  Context.Nationality.FirstOrDefaultAsync(x => x.Code.ToString() == code , token);
        }
    }
}
