using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface IFinalApprovalResponseRepository : IRepository<FinalApprovalResponse>
    {
        Task<List<FinalApprovalResponse>> GetFinalApprovalReqAndResByUserId(string userId, List<string> refernceArr);
    }

}
