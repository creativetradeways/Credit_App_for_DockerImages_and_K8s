using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Approval;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class FinalApprovalRequestAttachmentRepository : Repository<FinalApprovalRequestAttachment>, IFinalApprovalRequestAttachmentRepository
    {
        private readonly DbSet<FinalApprovalRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestAttachmentRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalRequestAttachment>();
            this._globalInfo = globalInfo;
        }

    }


}
