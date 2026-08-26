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
    public class AgreementRepository : Repository<Agreement>, IAgreementRepository
    {
        private readonly DbSet<Agreement> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AgreementRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo,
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
