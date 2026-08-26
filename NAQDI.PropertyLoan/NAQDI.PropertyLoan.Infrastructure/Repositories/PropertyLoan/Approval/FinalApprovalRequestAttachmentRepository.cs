using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval
{
    public class FinalApprovalRequestAttachmentRepository : Repository<FinalApprovalRequestAttachment>, IFinalApprovalRequestAttachmentRepository
    {
        private readonly DbSet<FinalApprovalRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestAttachmentRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalRequestAttachment>();
            this._globalInfo = globalInfo;
        }

    }


}
