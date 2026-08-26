using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core.Entities.Integeration.BlackList;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Integration.Nafath;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Nafath
{
    public class BlackListServiceRequestRepository : Repository<BlackListServiceRequest>, IBlackListServiceRequestRepository
    {
        private readonly DbSet<BlackListServiceRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public BlackListServiceRequestRepository(NAQDIIntegrationContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = context.Set<BlackListServiceRequest>();
            _globalInfo = globalInfo;
        }

        public  async Task<BlackListServiceRequest> GetByClientId(string clientID, CancellationToken token)
        {
            var item = await _dbSet.FirstOrDefaultAsync(x => x.ClientID == clientID , token);
            return item;
        }
    }
    }
