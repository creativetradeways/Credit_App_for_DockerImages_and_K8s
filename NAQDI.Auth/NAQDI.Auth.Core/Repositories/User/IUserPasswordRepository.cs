using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Repositories.User
{
    public interface IUserPasswordRepository : IRepository<UserPassword>
    {
        Task<List<string>> GetOldPAssword(string id, int numberOfLastPasswords, CancellationToken token);
    }
}
