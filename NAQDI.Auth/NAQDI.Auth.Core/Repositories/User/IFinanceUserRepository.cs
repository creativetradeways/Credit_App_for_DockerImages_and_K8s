using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Repositories.User
{
    public interface IFinanceUserRepository : IRepository<FinanceUser>
    {
        Task<IList<FinanceUserDto>> GetAllFinanceUser(CancellationToken token);
        Task<FinanceUser> GetFinanceUserByID(string id, CancellationToken token);
    }
}
