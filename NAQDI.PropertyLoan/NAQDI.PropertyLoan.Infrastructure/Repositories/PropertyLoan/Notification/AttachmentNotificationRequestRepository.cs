using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Attachment;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Notification
{
    public class AttachmentNotificationRequestRepository : Repository<AttachmentNotificationRequest>,
        IAttachmentNotificationRequestRepository
    {
        private readonly DbSet<AttachmentNotificationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentNotificationRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AttachmentNotificationRequest>();
            this._globalInfo = globalInfo;
        }         
    }
}
