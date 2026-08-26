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
    public class AccountActivationNotificationRequestRepository : Repository<AccountActivationNotificationRequest>, IAccountActivationNotificationRequestRepository
	{
        private readonly DbSet<AccountActivationNotificationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AccountActivationNotificationRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AccountActivationNotificationRequest>();
            this._globalInfo = globalInfo;
        }
        public async Task<AccountActivationNotificationRequest> GetFirstOrDefault(string referenceID)
        {
            return await Context.AccountActivationNotificationRequest.Where(p => p.ReferenceID == referenceID).FirstOrDefaultAsync();
        }
     
    }


}
