using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class FinalApprovalRequestAttachmentRepository : Repository<FinalApprovalRequestAttachment>, IFinalApprovalRequestAttachmentRepository
    {
        private readonly DbSet<FinalApprovalRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FinalApprovalRequestAttachmentRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FinalApprovalRequestAttachment>();
            this._globalInfo = globalInfo;
        }

    }


}
