using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Repositories.User;
using System.Threading;

namespace CREDIT.Auth.Infrastructure.Repositories.User
{
    public class UserSessionRepository : Repository<Core.Entities.User.UserSession>, IUserSessionRepository
    {
        private readonly DbSet<Core.Entities.User.UserSession> dbSet;
        private readonly GlobalInfo globalInfo;

        public UserSessionRepository(NAQDIAuthContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<Core.Entities.User.UserSession>();
            this.globalInfo = globalInfo;
        }

        public async Task<List<Core.Entities.User.UserSession>> GetActiveSessions(CancellationToken token , Expression<Func<Core.Entities.User.UserSession, bool>> predicate = null)
        {
            return await dbSet.AsQueryable().Where(predicate).OrderByDescending(x => x.CreatedDate).ToListAsync(token);
        }
    }
}
