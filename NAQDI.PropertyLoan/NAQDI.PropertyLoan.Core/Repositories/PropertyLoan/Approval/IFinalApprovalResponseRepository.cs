using NAQDI.Core.Entities.PropertyLoan.Approval;
using NAQDI.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Approval
{
    public interface IFinalApprovalResponseRepository : IRepository<FinalApprovalResponse>
    {
        Task<List<FinalApprovalResponse>> GetFinalApprovalReqAndResByUserId(string userId, List<string> refernceArr);
    }

}
