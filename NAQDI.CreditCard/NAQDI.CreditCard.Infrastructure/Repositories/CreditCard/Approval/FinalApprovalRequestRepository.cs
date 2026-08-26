using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class FinalApprovalRequestRepository : Repository<FinalApprovalRequest>, IFinalApprovalRequestRepository
    {
        private readonly DbSet<FinalApprovalRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalRequest>();
            this._globalInfo = globalInfo;
        }
        public async Task<FinalApprovalRequest> GetFirstOrDefault(string referenceId)
        {
            return await Context.FinalApprovalRequest.Where(p => p.ReferenceId == referenceId).FirstOrDefaultAsync();
        }
    }


}
