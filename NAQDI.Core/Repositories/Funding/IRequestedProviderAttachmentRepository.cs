using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Funding
{
    public interface IRequestedProviderAttachmentRepository : IRepository<RequestedProviderAttachment>
    {
        Task<List<RequestedProviderAttachment>> GetAllRequestedFiles(int providerId,string externalId , CancellationToken token);
        Task<bool> SetRequestedFileIsUploaded(int fileId, CancellationToken token);
    }
}
