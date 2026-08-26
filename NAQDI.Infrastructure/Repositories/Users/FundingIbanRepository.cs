using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Users;
using Org.BouncyCastle.Ocsp;
using System.Threading;
using CREDIT.Core;
using CREDIT.Infrastructure.Helpers;

namespace CREDIT.Infrastructure.Repositories.Users
{
    public class FundingIbanRepository : Repository<FundingIban>, IFundingIbanRepository
    {
        private readonly DbSet<FundingIban> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _setting;
        public FundingIbanRepository(NaqdiContext econtext, GlobalInfo globalInfo, AppSettingsConfiguration setting) : base(econtext)
        {
            _dbSet = Context.Set<FundingIban>();
            this._globalInfo = globalInfo;
            this._setting = setting;
        }

        public async Task<FundingIban> GetUserIban(string externalId, long providerId, CancellationToken token)
        {
            var iban = await _dbSet.Where(x => x.ExternalId == externalId && x.ProviderId == providerId).OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
            if (iban is not null)
            {
                iban.Iban = AesEncryption.Decrypt(iban.Iban, _setting.Settings.SecurityManager);
            }
            //   return await _dbSet.Where(x => x.ExternalId == externalId && x.ProviderId == providerId).OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
            return iban;
        }

        public async Task<FundingIban> GetUserIbanByExternalId(string refId, CancellationToken token)
        {
            //return await _dbSet.Where(x =>   x.ExternalId == refId ).OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
            var iban = await _dbSet.Where(x => x.ExternalId == refId).OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
            if (iban is not null)
            {
                iban.Iban = AesEncryption.Decrypt(iban.Iban, _setting.Settings.SecurityManager);
            }
            return iban;
        }
    }
}
