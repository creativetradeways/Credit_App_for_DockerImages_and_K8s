using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Repositories.Base;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Users
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetFirstOrDefault(string clientId);
    }



}
