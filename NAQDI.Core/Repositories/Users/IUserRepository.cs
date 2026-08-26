using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Base;

namespace CREDIT.Core.Repositories.Users
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetFirstOrDefault(string clientId, CancellationToken token);
    }



}
