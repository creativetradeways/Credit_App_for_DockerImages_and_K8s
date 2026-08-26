using System.Threading.Tasks;
using NAQDI.Core.Entities.PropertyLoan.Users;
using NAQDI.Core.Repositories.Base;

namespace NAQDI.Core.Repositories.PropertyLoan.Users
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetFirstOrDefault(string clientId);
    }



}
