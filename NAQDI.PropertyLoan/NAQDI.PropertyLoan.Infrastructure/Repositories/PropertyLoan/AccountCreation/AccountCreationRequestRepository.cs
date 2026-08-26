using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.AccountCreation;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.AccountCreation;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.AccountCreation
{
    public class AccountCreationRequestRepository : Repository<AccountCreationRequest>, IAccountCreationRequestRepository
    {
        private readonly DbSet<AccountCreationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountCreationRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountCreationRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<AccountCreationRequest> GetFirstOrDefault(string referenceID, string clientId)
        {
            return await Context.AccountCreationRequest.Where(p => p.ClientID == clientId && p.ReferenceID == referenceID).FirstOrDefaultAsync();
        }
        public async Task<AccountCreationRequest> GetFirstOrDefault(string referenceID)
        {
            return await Context.AccountCreationRequest.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync();
        }
        public async Task<AccountCreationRequest> GetAccountCreationRequestByProductID(int productId , string clientId)
        {
            return await Context.AccountCreationRequest.Where(p => p.ClientID == clientId && p.ProductTypeId == productId)
                .OrderByDescending(x=>x.CreateDate).FirstOrDefaultAsync();
        }
    }


}
