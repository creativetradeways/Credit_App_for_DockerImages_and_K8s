using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface IFinalApprovalRequestRepository : IRepository<FinalApprovalRequest>
    {
        Task<FinalApprovalRequest> GetFirstOrDefault(string referenceId);
    }



}
