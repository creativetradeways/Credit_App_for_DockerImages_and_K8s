using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {
        private readonly DbSet<Invoice> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public InvoiceRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo,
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
