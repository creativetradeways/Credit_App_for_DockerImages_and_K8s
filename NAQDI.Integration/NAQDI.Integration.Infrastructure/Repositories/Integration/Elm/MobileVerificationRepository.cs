using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Integration.Elm;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Elm
{
    public class MobileVerificationRepository : Repository<MobileVerificationClient>, IMobileVerificationRepository
    {
        private readonly DbSet<MobileVerificationClient> dbSet;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettings;

        public MobileVerificationRepository(NAQDIIntegrationContext _econtext, GlobalInfo globalInfo, AppSettingsConfiguration appSettings) : base(_econtext)
        {
            dbSet = context.Set<MobileVerificationClient>();
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }

        public async Task<MobileVerificationClient> GetMobileVerificationClient(string clientId, string phone, CancellationToken token)
        {
            var ElmClient = await dbSet.FirstOrDefaultAsync(x => x.ClientId == clientId && x.PhoneNumber == phone 
            && x.Status == true, token);
            return ElmClient;
        }
    }
}
