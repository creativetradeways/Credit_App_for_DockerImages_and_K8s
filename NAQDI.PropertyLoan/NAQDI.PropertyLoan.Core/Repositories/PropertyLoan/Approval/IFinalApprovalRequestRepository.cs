using NAQDI.Core.Entities.PropertyLoan.Approval;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Approval
{
    public interface IFinalApprovalRequestRepository : IRepository<FinalApprovalRequest>
    {
        Task<FinalApprovalRequest> GetFirstOrDefault(string referenceId);
    }



}
