using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class InvoiceFileRepository : Repository<InvoiceFile>, IInvoiceFileRepository
    {
        private readonly DbSet<InvoiceFile> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public InvoiceFileRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<InvoiceFile>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }


    }
}
