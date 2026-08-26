using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Notification
{
    public class AttachmentNotificationRequestRepository : Repository<AttachmentNotificationRequest>,
        IAttachmentNotificationRequestRepository
    {
        private readonly DbSet<AttachmentNotificationRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentNotificationRequestRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AttachmentNotificationRequest>();
            this._globalInfo = globalInfo;
        }         
    }
}
