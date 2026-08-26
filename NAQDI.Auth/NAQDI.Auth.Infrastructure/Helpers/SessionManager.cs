using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Helpers
{
	public class SessionManager : ISessionManager
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IAuthUtilities _utilities;

		public SessionManager(IUnitOfWork unitOfWork, IAuthUtilities utilities)
		{
			_unitOfWork = unitOfWork;
			_utilities = utilities;
		}
		public async Task<UserSession> AddUserSessionAsync(ApplicationUser<string> user, CancellationToken token)
		{
			var newSession = new UserSession
			{
				SessionId = _utilities.GetNewReferenceId(),
				UserId = user.Id,
				UserIP = _utilities.GetUserIP(),
				UserAgent = _utilities.GetUserAgent(),
				MacAddress = _utilities.GetMacAddress(),
				DeviceName = _utilities.GetDeviceName()
			};
			await _unitOfWork.UserSession.AddAsync(newSession, token);
			await _unitOfWork.CompleteAsync(token);
			return newSession;
		}
		public async Task DeleteUserSessionsAsync(ApplicationUser<string> user, CancellationToken token)
		{
			var userSessions = await _unitOfWork.UserSession.GetActiveSessions(token, x => x.UserId == user.Id);//to be removed if decision confirmed.
			if (userSessions?.Count > 0)
			{
				foreach (var item in userSessions)
				{
					await _unitOfWork.UserSession.DeleteAsync(item);
				}
				await _unitOfWork.CompleteAsync(token);
			}
		}
	}
}
