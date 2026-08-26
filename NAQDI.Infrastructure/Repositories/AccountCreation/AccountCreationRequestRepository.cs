using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Repositories.AccountCreation;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.AccountCreation
{
    public class AccountCreationRequestRepository : Repository<AccountCreationRequest>, IAccountCreationRequestRepository
    {
        private readonly DbSet<AccountCreationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountCreationRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountCreationRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<AccountCreationRequest> GetFirstOrDefault(string referenceID, string clientId , CancellationToken token)
        {
            return await Context.AccountCreationRequest.Where(p => p.ClientID == clientId && p.ReferenceID == referenceID).FirstOrDefaultAsync(token);
        }
        public async Task<AccountCreationRequest> GetFirstOrDefault(string referenceID, CancellationToken token)
        {
            return await Context.AccountCreationRequest.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync(token);
        }
        public async Task<AccountCreationRequest> GetAccountCreationRequestByProductID(int productId , string clientId , CancellationToken token)
        {
            return await Context.AccountCreationRequest.Where(p => p.ClientID == clientId && p.ProductTypeId == productId)
                .OrderByDescending(x=>x.CreateDate).FirstOrDefaultAsync(token);
        }
    }


}
