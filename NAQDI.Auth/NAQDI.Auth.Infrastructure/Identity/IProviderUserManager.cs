using CREDIT.Auth.Core.Entities.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public interface IProviderUserManager
    {
		Task<ApplicationUser<string>> GetProviderUserByEmail(string email);
        Task<ApplicationUser<string>> GetProviderUserByUserId(string userId);
        Task<IEnumerable<ApplicationUser<string>>> GetProviderUsers(long providerId);
        Task<IEnumerable<ApplicationUser<string>>> GetDashboardProviderUsers(long providerId);
        IQueryable<ApplicationUser<string>> GetProviderUsersBaseQuery(long providerId);
        IQueryable<ApplicationUser<string>> GetDashboardProviderUsersExceptAdmin(long providerId);

    }
}
