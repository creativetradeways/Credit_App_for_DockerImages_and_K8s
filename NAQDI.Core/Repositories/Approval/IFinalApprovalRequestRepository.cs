using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IFinalApprovalRequestRepository : IRepository<FinalApprovalRequest>
    {
        Task<FinalApprovalRequest> GetFirstOrDefault(string referenceId, int ProductTypeId, CancellationToken token);
    }



}
