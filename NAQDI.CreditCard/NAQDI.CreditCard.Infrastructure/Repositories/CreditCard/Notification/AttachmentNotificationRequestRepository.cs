using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Entities.CreditCard.Attachment;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Notifications;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Notification
{
    public class AttachmentNotificationRequestRepository : Repository<AttachmentNotificationRequest>,
        IAttachmentNotificationRequestRepository
    {
        private readonly DbSet<AttachmentNotificationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentNotificationRequestRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AttachmentNotificationRequest>();
            this._globalInfo = globalInfo;
        }         
    }
}
