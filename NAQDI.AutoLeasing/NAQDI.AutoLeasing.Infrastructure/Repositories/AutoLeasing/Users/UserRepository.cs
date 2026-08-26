using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly DbSet<User> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<User>();
            this._globalInfo = globalInfo;
        }

        public async Task<User> GetFirstOrDefault(string clientId)
        {
            return await Context.User.Where(p => p.ClientId == clientId).FirstOrDefaultAsync();
        }
    }
}
