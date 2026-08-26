using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Linq;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class FinalApprovalResponseRepository : Repository<FinalApprovalResponse>, IFinalApprovalResponseRepository
    {
        private readonly DbSet<FinalApprovalResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalResponseRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalResponse>();
            this._globalInfo = globalInfo;
        }



        public async Task<List<FinalApprovalResponse>> GetFinalApprovalReqAndResByUserId(string userId, List<string> refernceArr)
        {
            var finals = Context.FinalApprovalResponse.Include(x => x.FinalApprovalRequest)
                                      .Where(x => x.FinalApprovalRequest.UserId == userId)
                                      .Where(x => refernceArr.Contains(x.ReferenceId))
                                      .ToListAsync();
            return await finals;
        }
    }


}
