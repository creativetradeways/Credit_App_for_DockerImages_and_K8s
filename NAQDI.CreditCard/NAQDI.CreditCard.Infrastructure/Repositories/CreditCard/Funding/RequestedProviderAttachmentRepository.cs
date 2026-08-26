using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class RequestedProviderAttachmentRepository : Repository<RequestedProviderAttachment>, IRequestedProviderAttachmentRepository
    {
        private readonly DbSet<RequestedProviderAttachment> _dbSet;
    private readonly GlobalInfo _globalInfo;

    public RequestedProviderAttachmentRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
