using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IUserLoanRepository : IRepository<UserLoan>
    {
        Task<IList<UserLoan>> GetUserActiveFunding(string userId, int ProductTypeId, CancellationToken token);
        Task<IList<UserLoan>> GetAllUserFunding(string userId, CancellationToken token);
        Task<UserLoan> GetLoanByReferenceId(string refId, CancellationToken token);
    }
}
