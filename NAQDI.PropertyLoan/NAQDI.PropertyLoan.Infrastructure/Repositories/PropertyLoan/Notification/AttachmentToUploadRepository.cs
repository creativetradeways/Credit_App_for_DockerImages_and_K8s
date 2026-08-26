using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Notifications;
using System.Collections.Generic;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Attachment;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Notification
{
    public class AttachmentToUploadRepository : Repository<AttachmentToUpload>, IAttachmentToUploadRepository
    {
        private readonly DbSet<AttachmentToUpload> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public AttachmentToUploadRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
