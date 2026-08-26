using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IUserCreditCardRepository : IRepository<UserCreditCard>
    {
        Task<IList<UserCreditCard>> GetUserActiveFunding(string userId, CancellationToken token);
        Task<IList<UserCreditCard>> GetAllUserFunding(string userId, CancellationToken token);
        Task<UserCreditCard> GetCreditCardByReferenceId(string refId, CancellationToken token);
    }
}
