using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class AdditionalDriverRepository : Repository<AdditionalDriver>, IAdditionalDriverRepository
    {
        private readonly DbSet<AdditionalDriver> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AdditionalDriverRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<AdditionalDriver>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }


    }


}
