using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IFinalApprovalResponseRepository : IRepository<FinalApprovalResponse>
    {
        Task<List<FinalApprovalResponse>> GetFinalApprovalReqAndResByUserId(string userId, List<string> refernceArr, int ProductTypeId, CancellationToken token);
        Task<List<FinalApprovalResponse>> GetFinalApprovalResponsesByUser(string userId, int ProductTypeId, CancellationToken token);
    }

}
