using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class InvoiceFileRepository : Repository<InvoiceFile>, IInvoiceFileRepository
    {
        private readonly DbSet<InvoiceFile> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public InvoiceFileRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<InvoiceFile>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }


    }
}
