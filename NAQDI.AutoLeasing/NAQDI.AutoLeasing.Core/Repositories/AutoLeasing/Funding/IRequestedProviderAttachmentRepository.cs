using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding
{
    public interface IRequestedProviderAttachmentRepository : IRepository<RequestedProviderAttachment>
    {
        Task<List<RequestedProviderAttachment>> GetAllRequestedFiles(int providerId,string externalId );
        Task<bool> SetRequestedFileIsUploaded(int fileId);
    }
}
