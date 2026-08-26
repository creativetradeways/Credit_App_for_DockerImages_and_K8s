using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface IUserVehcileRepository : IRepository<UserVehcile>
    {
        Task<IList<UserVehcile>> GetActiveUserVehcile(string userId);
        Task<IList<UserVehcile>> GetAllUserVehcile(string userId);
        Task<UserVehcile> GetUserVehcileByReferenceId(string refId);
    }
}
