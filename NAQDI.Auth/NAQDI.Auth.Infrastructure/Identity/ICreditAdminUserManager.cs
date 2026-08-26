using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Identity;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public interface ICreditAdminUserManager
    {        
        Task<ApplicationUser<string>> GetAdminUser(string email, string phone);
        Task<ApplicationUser<string>> GetAdminUserByEmail(string email);
        Task<ApplicationUser<string>> GetAdminUserById(string id);
    }
}
