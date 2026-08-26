using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval
{
    public class UserCreditCardRepository : Repository<UserCreditCard>, IUserCreditCardRepository
    {
        private readonly DbSet<UserCreditCard> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserCreditCardRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<UserCreditCard>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserCreditCard>> GetAllUserFunding(string userId)
        {
            var useractiveFundings = Context.UserCreditCard.Where(x => x.CreateUser == userId);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync();
            else
                return null;
        }

        public async Task<UserCreditCard> GetCreditCardByReferenceId(string refId)
        {
            return Context.UserCreditCard.Where(x => x.ReferenceId == refId).FirstOrDefault();
        }

        public async Task<IList<UserCreditCard>> GetUserActiveFunding(string userId)
        {

            var useractiveFundings = Context.UserCreditCard.Where(x => x.CreateUser == userId && x.IsContractSignedByNafith == true);

            if (useractiveFundings.Any())
                return await useractiveFundings.ToListAsync();
            else
                return null;
        }
    }


}
