using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Core.Entities.Aqar;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Inquiry;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Aqar;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah
{
    public class AqarResponseRepository : Repository<AqarResponse>, IAqarResponseRepository
    {
        private readonly DbSet<AqarResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AqarResponseRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<AqarResponse>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<AqarResponse> GetByExternalId(string externalId)
        {
            return await Context.AqarResponse.Where(x => x.AqarRequest.ExternalId == externalId).FirstOrDefaultAsync();
        }
    }
}
