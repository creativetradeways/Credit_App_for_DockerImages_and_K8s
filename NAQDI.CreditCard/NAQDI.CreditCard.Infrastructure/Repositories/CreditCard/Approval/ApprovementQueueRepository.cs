using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.CreditCard.Core.Enum;
using NAQDI.CreditCard.Core;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using Org.BouncyCastle.Ocsp;
using System.Collections.Generic;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class ApprovementQueueRepository : Repository<ApprovementQueue>, IApprovementQueueRepository
    {
        private readonly DbSet<ApprovementQueue> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public ApprovementQueueRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo,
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

        public async Task<List<ApprovementQueue>> GetListOfQueueItemByUserId(string userId)
        {
            return await Context.ApprovementQueue.Where(x => x.CreateUser == userId).ToListAsync();
        }
    }
}
