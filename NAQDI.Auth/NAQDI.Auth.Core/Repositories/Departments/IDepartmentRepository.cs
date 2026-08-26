using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Core.Enum;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Repositories.Departments
{
    public interface IDepartmentRepository : IRepository<GenericEnums>
    {
        Task<IList<GenericEnums>> GetDepartmentsList(CancellationToken token);
    }
}
