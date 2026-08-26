using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class FinalApprovalRequestRepository : Repository<FinalApprovalRequest>, IFinalApprovalRequestRepository
    {
        private readonly DbSet<FinalApprovalRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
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
