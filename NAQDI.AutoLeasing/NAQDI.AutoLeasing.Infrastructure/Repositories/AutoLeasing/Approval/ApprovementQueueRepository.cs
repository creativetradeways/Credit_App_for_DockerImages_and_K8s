using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.AutoLeasing.Core.Enum;
using NAQDI.AutoLeasing.Core;
using Org.BouncyCastle.Ocsp;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class ApprovementQueueRepository : Repository<ApprovementQueue>, IApprovementQueueRepository
    {
        private readonly DbSet<ApprovementQueue> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public ApprovementQueueRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<ApprovementQueue>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }
        public async Task<ApprovementQueue> GetFirstOrDefault(string refId)
        {
            return await Context.ApprovementQueue.Where(p => p.ReferenceId == refId).FirstOrDefaultAsync();
        }

        public async Task<List<ApprovementQueue>> GetListOfQueueItemByProvider()
        {
            return await Context.ApprovementQueue.Where(p => p.ErrorCode != (int)StatusCodeEnum.Success
             && p.ProcessingTries < _settings.BackgroundServiceSettings.MaxTries
             && p.ProccessedOn == null
            ).OrderByDescending(x => x.CreateDate).ToListAsync();
        }

        public async Task<ApprovementQueue> GetQueueItemByExternalId(string externalId)
        {
            return await Context.ApprovementQueue.Where(p => p.ExternalId == externalId ).FirstOrDefaultAsync();

        }
    }
}
