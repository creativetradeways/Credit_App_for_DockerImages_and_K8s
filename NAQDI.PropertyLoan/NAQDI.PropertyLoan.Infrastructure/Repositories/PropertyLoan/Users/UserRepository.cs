using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Users;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Users;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly DbSet<User> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
