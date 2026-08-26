using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using System.Threading;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IUserVehcileRepository : IRepository<UserVehcile>
    {
        Task<IList<UserVehcile>> GetActiveUserVehcile(string userId, int ProductTypeId, CancellationToken token);
        Task<IList<UserVehcile>> GetAllUserVehcile(string userId, CancellationToken token);
        Task<UserVehcile> GetUserVehcileByReferenceId(string refId, CancellationToken token);
    }
}
