using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using System.Threading;
using Newtonsoft.Json.Linq;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class UserVehcileRepository : Repository<UserVehcile>, IUserVehcileRepository
    {
        private readonly DbSet<UserVehcile> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserVehcileRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<UserVehcile>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserVehcile>> GetAllUserVehcile(string userId, CancellationToken token)
        {
            var useractiveFundings = Context.UserVehcile.Where(x => x.CreateUser == userId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync(token);
            else
                return null;
        }

        public async Task<UserVehcile> GetUserVehcileByReferenceId(string refId , CancellationToken token)
        {
            return await Context.UserVehcile.Where(x => x.ReferenceId == refId).FirstOrDefaultAsync(token);
        }

        public async Task<IList<UserVehcile>> GetActiveUserVehcile(string userId, int ProductTypeId, CancellationToken token)
        {

            var useractiveFundings = Context.UserVehcile.Where(x => x.CreateUser == userId && x.IsContractSignedByNafith == true && x.ProductTypeId == ProductTypeId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync(token);
            else
                return null;
        }
    }


}
