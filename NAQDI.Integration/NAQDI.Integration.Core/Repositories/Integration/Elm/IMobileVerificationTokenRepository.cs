using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Repositories.Base;

namespace CREDIT.Integration.Core.Repositories.Integration.Elm
{
	public interface IMobileVerificationTokenRepository : IRepository<MobileVerificationAccessToken>
	{
		Task<MobileVerificationAccessToken> GetLastActiveToken(CancellationToken token);
	}
}

