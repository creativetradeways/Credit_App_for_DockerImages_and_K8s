using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using System.Threading;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class UserCreditCardRepository : Repository<UserCreditCard>, IUserCreditCardRepository
    {
        private readonly DbSet<UserCreditCard> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserCreditCardRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<UserCreditCard>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserCreditCard>> GetAllUserFunding(string userId , CancellationToken token)
        {
            var useractiveFundings = Context.UserCreditCard.Where(x => x.CreateUser == userId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync(token);
            else
                return null;
        }

        public async Task<UserCreditCard> GetCreditCardByReferenceId(string refId, CancellationToken token)
        {
            return await Context.UserCreditCard. Where(x => x.ReferenceId == refId).FirstOrDefaultAsync(token);
        }

        public async Task<IList<UserCreditCard>> GetUserActiveFunding(string userId, CancellationToken token)
        {

            var useractiveFundings = Context.UserCreditCard. Where(x => x.CreateUser == userId && x.IsContractSignedByNafith == true);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync(token);
            else
                return null;
        }
    }


}
