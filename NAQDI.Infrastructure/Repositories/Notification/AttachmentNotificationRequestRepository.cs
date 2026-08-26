using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Notifications;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;

namespace CREDIT.Infrastructure.Repositories.Notification
{
    public class AttachmentNotificationRequestRepository : Repository<AttachmentNotificationRequest>,
        IAttachmentNotificationRequestRepository
    {
        private readonly DbSet<AttachmentNotificationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentNotificationRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AttachmentNotificationRequest>();
            this._globalInfo = globalInfo;
        }         
    }
}
