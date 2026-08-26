using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {
        private readonly DbSet<Invoice> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public InvoiceRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Invoice>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public Invoice GetByRefIdAsync(string referenceId)
        {
            return Context.Invoices.Include(x => x.InvoiceFile).FirstOrDefault(x => x.ReferenceId == referenceId);
        }
    }
}
