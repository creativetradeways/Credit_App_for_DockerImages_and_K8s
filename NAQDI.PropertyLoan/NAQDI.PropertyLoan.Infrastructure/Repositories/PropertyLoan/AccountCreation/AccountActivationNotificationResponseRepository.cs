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
    public class AccountActivationNotificationResponseRepository : Repository<AccountActivationNotificationResponse>, IAccountActivationNotificationResponseRepository
	{
        private readonly DbSet<AccountActivationNotificationResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountActivationNotificationResponseRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountActivationNotificationResponse>();
            this._globalInfo = globalInfo;
        }
        public async Task<AccountActivationNotificationResponse> GetFirstOrDefault(string referenceID)
        {
            return await Context.AccountActivationNotificationResponse.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync();
        }
       
    }


}
