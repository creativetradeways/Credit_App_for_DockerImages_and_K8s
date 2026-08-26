using NAQDI.Core.Entities.PropertyLoan.Approval;
using NAQDI.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Approval
{
    public interface IApprovementQueueRepository : IRepository<ApprovementQueue>
    {
        Task<ApprovementQueue> GetFirstOrDefault(string refId);
        Task<ApprovementQueue> GetQueueItemByExternalId(string externalId);
        Task<ApprovementQueue> GetListOfQueueItemByProvider(string key);
        Task<List<ApprovementQueue>> GetListOfQueueItemByUserId(string userId);

    }

}
