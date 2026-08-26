using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Property;
using System.Threading;
using CREDIT.Core.Repositories.Akar;

namespace CREDIT.Infrastructure.Repositories.Akar
{
    public class AqarResponseRepository : Repository<AqarResponse>, IAqarResponseRepository
    {
        private readonly DbSet<AqarResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AqarResponseRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<AqarResponse>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<AqarResponse> GetByExternalId(string externalId , CancellationToken token)
        {
            return await Context.AqarResponse.Where(x => x.AqarRequest.ExternalId == externalId).FirstOrDefaultAsync(token);
        }
    }
}
