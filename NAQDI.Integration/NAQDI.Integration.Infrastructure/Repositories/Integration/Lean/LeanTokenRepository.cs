using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Repositories.Integration.Lean;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Lean
{
	public class LeanTokenRepository : Repository<LeanAccessToken>, ILeanTokenRepository
	{
		private readonly DbSet<LeanAccessToken> _accessTokenDbSet;
		public LeanTokenRepository(NAQDIIntegrationContext _econtext) : base(_econtext)
		{
			_accessTokenDbSet = context.Set<LeanAccessToken>();
		}
		public async Task<LeanAccessToken> GetLastActiveToken(CancellationToken token)
		{
			return await _accessTokenDbSet
				.Where(x => x.ExpiresAt > DateTime.UtcNow)
				.OrderByDescending(x => x.CreatedAt)
				.FirstOrDefaultAsync(token);
		}
	}
}
