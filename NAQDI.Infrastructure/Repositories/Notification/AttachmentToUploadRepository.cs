using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Core.Repositories.Notifications;
using System.Collections.Generic;
using System.Linq;
using CREDIT.Core.Entities.Attachment;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Notification
{
    public class AttachmentToUploadRepository : Repository<AttachmentToUpload>, IAttachmentToUploadRepository
    {
        private readonly DbSet<AttachmentToUpload> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentToUploadRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<AttachmentToUpload>();
            this._globalInfo = globalInfo;
        }

        public async Task<List<AttachmentToUpload>> GetAttachmentToUploadByNotificationId(long id , CancellationToken token)
        {
            return await Context.AttachmentToUpload.Where(p => p.AttachmentNotificationRequestId == id).ToListAsync(token);
        }
    }
}
