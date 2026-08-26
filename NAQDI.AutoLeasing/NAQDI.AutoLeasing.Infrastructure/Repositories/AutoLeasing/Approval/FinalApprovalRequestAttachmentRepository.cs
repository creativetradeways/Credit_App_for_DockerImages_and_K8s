using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class FinalApprovalRequestAttachmentRepository : Repository<FinalApprovalRequestAttachment>, IFinalApprovalRequestAttachmentRepository
    {
        private readonly DbSet<FinalApprovalRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestAttachmentRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalRequestAttachment>();
            this._globalInfo = globalInfo;
        }

    }


}
