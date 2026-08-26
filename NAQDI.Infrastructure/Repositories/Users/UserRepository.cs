using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Repositories;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Users;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly DbSet<User> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<User>();
            this._globalInfo = globalInfo;
        }

        public async Task<User> GetFirstOrDefault(string clientId , CancellationToken token)
        {
            return await Context.User.Where(p => p.ClientId == clientId).AsNoTracking().FirstOrDefaultAsync(token);
        }
    }
}
