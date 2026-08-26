using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.CreditCard.Core.Repositories.CreditCard;
using NAQDI.CreditCard.Core.Entities.CreditCard.Users;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Users;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly DbSet<User> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
