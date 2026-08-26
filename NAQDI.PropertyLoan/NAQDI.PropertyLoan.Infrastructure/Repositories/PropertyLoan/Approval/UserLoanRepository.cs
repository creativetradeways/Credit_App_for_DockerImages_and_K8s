using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval
{
    public class UserLoanRepository : Repository<UserLoan>, IUserLoanRepository
    {
        private readonly DbSet<UserLoan> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserLoanRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<UserLoan>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserLoan>> GetAllUserFunding(string userId)
        {
            var useractiveFundings = Context.UserLoan.Where(x => x.UserId == userId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync();
            else
                return null;
        }

        public async Task<UserLoan> GetLoanByReferenceId(string refId)
        {
            return Context.UserLoan.Where(x => x.ReferenceId == refId).FirstOrDefault();
        }

        public async Task<IList<UserLoan>> GetUserActiveFunding(string userId)
        {

            var useractiveFundings = Context.UserLoan.Where(x => x.CreateUser == userId && x.IsContractSignedByNafith == true);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync();
            else
                return null;
        }
    }


}
