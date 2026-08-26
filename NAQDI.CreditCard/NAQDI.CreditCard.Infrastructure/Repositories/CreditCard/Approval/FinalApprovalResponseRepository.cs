using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Linq;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class FinalApprovalResponseRepository : Repository<FinalApprovalResponse>, IFinalApprovalResponseRepository
    {
        private readonly DbSet<FinalApprovalResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalResponseRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
