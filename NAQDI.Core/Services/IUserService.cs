using CREDIT.Core.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Services
{
    public interface IUserService
    {
        Task<User> GetUserById(string userId, CancellationToken token);

        Task UpdateUser(User user, CancellationToken token);
        Task AddUser(string userId, string clientId, string phoneNo, 
            string email, string userName, string dateOfBirth, int clientTypeId, CancellationToken token);
        Task<User> GetUserByClientId(string clientId, CancellationToken token);
    }
}
