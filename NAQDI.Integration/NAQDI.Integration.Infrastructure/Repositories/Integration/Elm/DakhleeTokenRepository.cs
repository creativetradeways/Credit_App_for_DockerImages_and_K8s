using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Repositories.Integration.Elm;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Elm
{
    public class DakhleeTokenRepository : Repository<DakhleeAccessToken>, IDakhleeTokenRepository
    {
        private readonly DbSet<DakhleeAccessToken> _accessTokenDbSet;
        
        public DakhleeTokenRepository(NAQDIIntegrationContext _econtext) : base(_econtext)
        {
            _accessTokenDbSet = context.Set<DakhleeAccessToken>();
        }
        
        public async Task<DakhleeAccessToken> GetLastActiveToken(CancellationToken token)
        {
            return await _accessTokenDbSet
                .Where(x => x.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(token);
        }
    }
}
