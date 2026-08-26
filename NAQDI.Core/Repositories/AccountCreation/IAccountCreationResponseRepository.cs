using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.AccountCreation
{
    public interface IAccountCreationResponseRepository : IRepository<AccountCreationResponse>
    {
        Task<AccountCreationResponse> GetFirstOrDefault(string externalId, CancellationToken token);


    }
}
