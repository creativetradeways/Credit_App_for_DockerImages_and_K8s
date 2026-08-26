using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Repositories.Base;

namespace CREDIT.Integration.Core.Repositories.Integration.Lean
{
	public interface ILeanTokenRepository : IRepository<LeanAccessToken>
	{
		Task<LeanAccessToken> GetLastActiveToken(CancellationToken token);

	}
}
