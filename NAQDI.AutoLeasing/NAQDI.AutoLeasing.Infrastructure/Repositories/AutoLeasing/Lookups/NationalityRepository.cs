using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class NationalityRepository : Repository<Nationality>, INationalityRepository
    {
        private readonly DbSet<Nationality> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public NationalityRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Nationality>();
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public Nationality GetByCode(string code)
        {
            return Context.Nationality.FirstOrDefault(x => x.Code.ToString() == code);
        }
    }
}
