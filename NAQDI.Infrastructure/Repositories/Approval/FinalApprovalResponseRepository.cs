using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Linq;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Approval;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class FinalApprovalResponseRepository : Repository<FinalApprovalResponse>, IFinalApprovalResponseRepository
    {
        private readonly DbSet<FinalApprovalResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalResponseRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalResponse>();
            this._globalInfo = globalInfo;
        }



        public async Task<List<FinalApprovalResponse>> GetFinalApprovalReqAndResByUserId(string userId, List<string> refernceArr, int ProductTypeId , CancellationToken token)
        {
            var finals = Context.FinalApprovalResponse.Include(x => x.FinalApprovalRequest)
                                      .Where(x => x.FinalApprovalRequest.UserId == userId)
                                      .Where(x => refernceArr.Contains(x.ReferenceId))
                                      .Where(x => x.ProductTypeId == ProductTypeId)
                                      .ToListAsync(token);
            return await finals;
        }

        public async Task<List<FinalApprovalResponse>> GetFinalApprovalResponsesByUser(string userId, int ProductTypeId , CancellationToken token)
        {
            var finals = Context.FinalApprovalResponse.Include(x => x.FinalApprovalRequest)
                                      .Where(x => x.CreateUser == userId)
                                      .ToListAsync(token);
            return await finals;
        }
    }


}
