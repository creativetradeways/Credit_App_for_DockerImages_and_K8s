using CREDIT.Core.Entities.Users;
using CREDIT.Core.Services;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Service
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> GetUserById(string userId, CancellationToken token)
        { 
        return await _unitOfWork.User.GetByIdAsync(userId, token);
        }
        public async Task<User> GetUserByClientId(string clientId, CancellationToken token)
        {
            var record = await _unitOfWork.User.FindAsync(x => x.ClientId == clientId, token);
            return record.FirstOrDefault();
        }

        public async Task UpdateUser(User user, CancellationToken token)
        { 
            var userToUpdate = await GetUserById(user.Id, token);
            userToUpdate.UpdatePhoneAndEmail(user?.PhoneNumber, user?.Email);

            await _unitOfWork.CompleteAsync(token);
        }
        public async Task AddUser(string userId, string clientId, string phoneNo, string email, 
            string userName, string dateOfBirth, int clientTypeId, CancellationToken token)
        {
            var user = User.CreateTheUser(userId, userName, email, phoneNo, clientId, dateOfBirth, clientTypeId);
            await _unitOfWork.User.AddAsync(user, token);
            await _unitOfWork.CompleteAsync(token);
        }
    }
}
