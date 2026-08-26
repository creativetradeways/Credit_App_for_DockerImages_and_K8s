using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Repositories.User
{
    public class UserPasswordRepository : Repository<UserPassword>, IUserPasswordRepository
    {
        private readonly DbSet<UserPassword> dbSet;
        private readonly GlobalInfo globalInfo;

        public UserPasswordRepository(NAQDIAuthContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<UserPassword>();
            this.globalInfo = globalInfo;
        }

        public async Task<List<string>> GetOldPAssword(string id, int numberOfLastPasswords, CancellationToken token)
        {
            return await dbSet.Where(x => x.UserId == id).OrderByDescending(x => x.Id).Select(x => x.Password)
                                                  .Take(numberOfLastPasswords).ToListAsync(token);
        }
    }
}
