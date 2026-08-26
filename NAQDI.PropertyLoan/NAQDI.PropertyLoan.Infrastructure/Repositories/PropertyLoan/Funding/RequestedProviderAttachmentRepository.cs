using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding
{
    public class RequestedProviderAttachmentRepository : Repository<RequestedProviderAttachment>, IRequestedProviderAttachmentRepository
    {
        private readonly DbSet<RequestedProviderAttachment> _dbSet;
    private readonly GlobalInfo _globalInfo;

    public RequestedProviderAttachmentRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
    {
        _dbSet = Context.Set<RequestedProviderAttachment>();
        this._globalInfo = globalInfo;
    }

        public async Task<List<RequestedProviderAttachment>> GetAllRequestedFiles(int providerId , string externalId )
        {
            var query = _dbSet.AsQueryable();
            query = query.Where(x => x.ProviderId == providerId && !(x.IsUploaed.Value) && x.ExternalId == externalId);
            return await query.ToListAsync();
        }

        public async Task<bool> SetRequestedFileIsUploaded(int fileId)
        {
            var file = await _dbSet.FirstAsync(x => x.Id == fileId);
            file.IsUploaed = true;
            return true;
        }

    }
}
