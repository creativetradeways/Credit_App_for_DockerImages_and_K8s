using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Approval;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class FinalApprovalRequestRepository : Repository<FinalApprovalRequest>, IFinalApprovalRequestRepository
    {
        private readonly DbSet<FinalApprovalRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalRequest>();
            this._globalInfo = globalInfo;
        }
        public async Task<FinalApprovalRequest> GetFirstOrDefault(string referenceId, int ProductTypeId , CancellationToken token)
        {
            return await Context.FinalApprovalRequest.Where(p => p.ReferenceId == referenceId && p.ProductTypeId == ProductTypeId).FirstOrDefaultAsync(token);
        }
    }


}
