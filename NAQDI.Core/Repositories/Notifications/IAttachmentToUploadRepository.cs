using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Notifications
{
    public interface IAttachmentToUploadRepository : IRepository<AttachmentToUpload>
    {
        Task<List<AttachmentToUpload>> GetAttachmentToUploadByNotificationId(long id, CancellationToken token);
    }
}
