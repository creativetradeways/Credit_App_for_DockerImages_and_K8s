using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Approval;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class UserLoanRepository : Repository<UserLoan>, IUserLoanRepository
    {
        private readonly DbSet<UserLoan> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserLoanRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<UserLoan>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserLoan>> GetAllUserFunding(string userId, CancellationToken token)
        {
            var useractiveFundings = Context.UserLoan.Where(x => x.UserId == userId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync(token);
            else
                return null;
        }

        public async Task<UserLoan> GetLoanByReferenceId(string refId, CancellationToken token)
        {
            return await Context.UserLoan.Where(x => x.ReferenceId == refId).FirstOrDefaultAsync(token);
        }

        public async Task<IList<UserLoan>> GetUserActiveFunding(string userId, int ProductTypeId , CancellationToken token)
        {

            var useractiveFundings = Context.UserLoan.Where(x => x.CreateUser == userId && x.IsContractSignedByNafith == true && x.ProductTypeId == ProductTypeId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync(token);
            else
                return null;
        }
    }


}
