using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Notifications;
using System.Collections.Generic;
using System.Linq;
using NAQDI.CreditCard.Core.Entities.CreditCard.Attachment;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Notification
{
    public class AttachmentToUploadRepository : Repository<AttachmentToUpload>, IAttachmentToUploadRepository
    {
        private readonly DbSet<AttachmentToUpload> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentToUploadRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
