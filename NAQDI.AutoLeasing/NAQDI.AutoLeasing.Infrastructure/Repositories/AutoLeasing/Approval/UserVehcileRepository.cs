using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval
{
    public class UserVehcileRepository : Repository<UserVehcile>, IUserVehcileRepository
    {
        private readonly DbSet<UserVehcile> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserVehcileRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<UserVehcile>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserVehcile>> GetAllUserVehcile(string userId)
        {
            var useractiveFundings = Context.UserVehcile.Where(x => x.CreateUser == userId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync();
            else
                return null;
        }

        public async Task<UserVehcile> GetUserVehcileByReferenceId(string refId)
        {
            return Context.UserVehcile.Where(x => x.ReferenceId == refId).FirstOrDefault();
        }

        public async Task<IList<UserVehcile>> GetActiveUserVehcile(string userId)
        {

            var useractiveFundings = Context.UserVehcile.Where(x => x.CreateUser == userId && x.IsContractSignedByNafith == true);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync();
            else
                return null;
        }
    }


}
