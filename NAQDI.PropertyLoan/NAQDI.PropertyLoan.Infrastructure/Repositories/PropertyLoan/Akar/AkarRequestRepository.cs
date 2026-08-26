using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.Aqar;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Aqar;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Aqar
{
    public class AqarRequestRepository : Repository<AqarRequest>, IAqarRequestRepository
    {
        private readonly DbSet<AqarRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AqarRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        { 
            _dbSet = Context.Set<AqarRequest>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<AqarRequest> GetByExternalId(string externalId)
        {
            return await Context.AqarRequest.FirstOrDefaultAsync(p => p.ExternalId == externalId); 

        }
    }
}
