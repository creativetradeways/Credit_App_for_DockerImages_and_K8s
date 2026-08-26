using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Core.Repositories.User
{

    public interface IUserSessionRepository : IRepository<UserSession>
    {
        Task<List<UserSession>> GetActiveSessions( CancellationToken token , Expression<Func<UserSession, bool>> predicate = null);
    }
}
