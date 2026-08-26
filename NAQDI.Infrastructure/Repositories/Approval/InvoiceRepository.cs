using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {
        private readonly DbSet<Invoice> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public InvoiceRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Invoice>();
            this._globalInfo = globalInfo; 
            _settings = settings;
        }

        public async Task<Invoice> GetByRefIdAsync(string referenceId, CancellationToken token)
        {
            return await Context.Invoices.Include(x => x.InvoiceFile).Where(x => x.ReferenceId == referenceId).FirstOrDefaultAsync(token);
        }
    }
}
