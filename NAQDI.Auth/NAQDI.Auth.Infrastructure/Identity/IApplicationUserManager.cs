using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Identity;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public interface IApplicationUserManager
    {
        Task<ApplicationUser<string>> GetUserByIdAsync(string Id);
        Task<ApplicationUser<string>> GetUser(string email, string phone, string clientId, int userType);
        Task<ApplicationUser<string>> FindByAnyAsync(string name, int userType);
        Task<ApplicationUser<string>> GetUserByNin(string Nin);
        Task<ApplicationUser<string>> GetUserByNinAndEmail(string Nin, string email, int userType);
        Task<bool> UserIsExist(string Id, int userType);
        Task<string> GetUserNameByIdAsync(string Id, int userType);
        Task<ApplicationUser<string>> GetUserByEmail(string email, int userType);
        Task<ApplicationUser<string>> GetUserByPhone(string phone, int userType);
    }
}
