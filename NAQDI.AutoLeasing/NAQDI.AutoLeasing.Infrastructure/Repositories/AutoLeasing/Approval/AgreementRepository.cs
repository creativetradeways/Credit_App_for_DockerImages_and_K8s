using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class AgreementRepository : Repository<Agreement>, IAgreementRepository
    {
        private readonly DbSet<Agreement> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AgreementRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Agreement>();
            this._globalInfo = globalInfo; 
            _settings = settings;
        }

        public Agreement GetByRefIdAsync(string referenceId)
        {
            return Context.Agreements.FirstOrDefault(x => x.ReferenceId == referenceId);
        }
    }
}
