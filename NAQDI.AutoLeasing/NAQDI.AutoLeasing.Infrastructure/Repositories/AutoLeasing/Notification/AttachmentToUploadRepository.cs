using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications;
using System.Collections.Generic;
using System.Linq;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Notification
{
    public class AttachmentToUploadRepository : Repository<AttachmentToUpload>, IAttachmentToUploadRepository
    {
        private readonly DbSet<AttachmentToUpload> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentToUploadRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AttachmentToUpload>();
            this._globalInfo = globalInfo;
        }

        public async Task<List<AttachmentToUpload>> GetAttachmentToUploadByNotificationId(long id)
        {
            return Context.AttachmentToUpload.Where(p => p.AttachmentNotificationRequestId == id).ToList();
        }
    }
}
