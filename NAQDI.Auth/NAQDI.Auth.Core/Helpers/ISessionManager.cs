using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Helpers
{
	public interface ISessionManager
	{
		Task<UserSession> AddUserSessionAsync(ApplicationUser<string> user, CancellationToken cancellationToken);
		Task DeleteUserSessionsAsync(ApplicationUser<string> user, CancellationToken token);
	}
}
