using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Repositories.Base;
using Newtonsoft.Json.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.AccountCreation
{
    public interface IAccountCreationRequestRepository : IRepository<AccountCreationRequest>
    {
        Task<AccountCreationRequest> GetFirstOrDefault(string externalId, string clientId ,CancellationToken token);
        Task<AccountCreationRequest> GetFirstOrDefault(string externalId, CancellationToken token);
        Task<AccountCreationRequest> GetAccountCreationRequestByProductID(int productId , string clientId, CancellationToken token);


    }
}
