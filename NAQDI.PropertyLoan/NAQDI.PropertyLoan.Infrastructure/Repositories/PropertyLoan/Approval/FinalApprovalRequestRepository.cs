using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval
{
    public class FinalApprovalRequestRepository : Repository<FinalApprovalRequest>, IFinalApprovalRequestRepository
    {
        private readonly DbSet<FinalApprovalRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
