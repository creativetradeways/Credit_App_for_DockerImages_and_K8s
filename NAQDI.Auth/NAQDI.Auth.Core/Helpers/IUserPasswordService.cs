using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Helpers
{
    public interface IUserPasswordService
    {
        Task<bool> CheckIsOldPassword(string newPassword , string userId, CancellationToken token);
        Task AddUserPassword(string newPassword, string userId, CancellationToken token);
        string GeneratePassword();

	}
}
