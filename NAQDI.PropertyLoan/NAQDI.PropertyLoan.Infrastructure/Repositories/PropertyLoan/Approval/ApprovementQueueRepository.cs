using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.PropertyLoan.Core.Enum;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;
using Org.BouncyCastle.Ocsp;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval
{
    public class ApprovementQueueRepository : Repository<ApprovementQueue>, IApprovementQueueRepository
    {
        private readonly DbSet<ApprovementQueue> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public ApprovementQueueRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo,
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

        public async Task<ApprovementQueue> GetListOfQueueItemByProvider(string key)
        {
            return await Context.ApprovementQueue.Where(p => p.ErrorCode != (int)StatusCodeEnum.Success
             && p.ProcessingTries < _settings.BackgroundServiceSettings.MaxTries
             && p.ProccessedOn == null
             && p.Key.ToLower() == key.ToLower()
            ).OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync();
        }

        public  async Task<List<ApprovementQueue>> GetListOfQueueItemByUserId(string userId)
        {
            return await Context.ApprovementQueue.Where(x => x.CreateUser == userId).ToListAsync();
        }

        public async Task<ApprovementQueue> GetQueueItemByExternalId(string externalId)
        {
            return await Context.ApprovementQueue.Where(p => p.ExternalId == externalId ).FirstOrDefaultAsync();

        }
    }
}
