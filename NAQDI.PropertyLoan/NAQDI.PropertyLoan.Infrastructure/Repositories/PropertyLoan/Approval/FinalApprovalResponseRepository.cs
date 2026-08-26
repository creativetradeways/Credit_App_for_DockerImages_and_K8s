using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval
{
    public class FinalApprovalResponseRepository : Repository<FinalApprovalResponse>, IFinalApprovalResponseRepository
    {
        private readonly DbSet<FinalApprovalResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalResponseRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
