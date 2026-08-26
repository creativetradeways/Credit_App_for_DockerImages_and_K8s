using NAQDI.Core.Entities.PropertyLoan.Attachment;
using NAQDI.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Notifications
{
    public interface IAttachmentToUploadRepository : IRepository<AttachmentToUpload>
    {
        Task<List<AttachmentToUpload>> GetAttachmentToUploadByNotificationId(long id);
    }
}
