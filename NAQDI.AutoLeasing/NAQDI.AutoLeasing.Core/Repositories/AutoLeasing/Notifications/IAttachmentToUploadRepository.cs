using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications
{
    public interface IAttachmentToUploadRepository : IRepository<AttachmentToUpload>
    {
        Task<List<AttachmentToUpload>> GetAttachmentToUploadByNotificationId(long id);
    }
}
