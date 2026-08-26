using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface IApprovementQueueRepository : IRepository<ApprovementQueue>
    {
        Task<ApprovementQueue> GetFirstOrDefault(string refId);
        Task<ApprovementQueue> GetQueueItemByExternalId(string externalId);
        Task<List<ApprovementQueue>> GetListOfQueueItemByProvider();
    }

}
