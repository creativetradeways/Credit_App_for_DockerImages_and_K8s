using NAQDI.Core.Entities.PropertyLoan.Approval;
using NAQDI.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Approval
{
    public interface IUserLoanRepository : IRepository<UserLoan>
    {
        Task<IList<UserLoan>> GetUserActiveFunding(string userId);
        Task<IList<UserLoan>> GetAllUserFunding(string userId);
        Task<UserLoan> GetLoanByReferenceId(string refId);
    }
}
