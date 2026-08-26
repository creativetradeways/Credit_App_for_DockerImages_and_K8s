using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class RequestedProviderAttachmentRepository : Repository<RequestedProviderAttachment>, IRequestedProviderAttachmentRepository
    {
        private readonly DbSet<RequestedProviderAttachment> _dbSet;
    private readonly GlobalInfo _globalInfo;

    public RequestedProviderAttachmentRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
    {
        _dbSet = Context.Set<RequestedProviderAttachment>();
        this._globalInfo = globalInfo;
    }

        public async Task<List<RequestedProviderAttachment>> GetAllRequestedFiles(int providerId , string externalId , CancellationToken token)
        {
            var query = _dbSet.AsQueryable();
            query = query.Where(x => x.ProviderId == providerId && !(x.IsUploaed.Value) && x.ExternalId == externalId);
            return await query.ToListAsync(token);
        }

        public async Task<bool> SetRequestedFileIsUploaded(int fileId , CancellationToken token)
        {
            var file = await _dbSet.FirstAsync(x => x.Id == fileId , token);
            file.IsUploaed = true;
            return true;
        }

    }
}
