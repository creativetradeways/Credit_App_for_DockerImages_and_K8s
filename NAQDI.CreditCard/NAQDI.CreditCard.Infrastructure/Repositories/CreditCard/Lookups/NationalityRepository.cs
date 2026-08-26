using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core;
using NAQDI.CreditCard.Core.Entities.CreditCard.Lookups;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class NationalityRepository : Repository<Nationality>, INationalityRepository
    {
        private readonly DbSet<Nationality> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public NationalityRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Nationality>();
            this._globalInfo = globalInfo; 
            _settings = settings;
        }

        public Nationality GetByCode(string code)
        {
            return Context.Nationality. FirstOrDefault(x => x.Code.ToString() == code);
        }
    }
}
