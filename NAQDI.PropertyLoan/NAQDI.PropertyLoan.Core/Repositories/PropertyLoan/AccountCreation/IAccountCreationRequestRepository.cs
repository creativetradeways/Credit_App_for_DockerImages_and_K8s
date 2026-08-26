using NAQDI.Core.Entities.PropertyLoan.AccountCreation;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.AccountCreation
{
    public interface IAccountCreationRequestRepository : IRepository<AccountCreationRequest>
    {
        Task<AccountCreationRequest> GetFirstOrDefault(string externalId, string clientId);
        Task<AccountCreationRequest> GetFirstOrDefault(string externalId);
        Task<AccountCreationRequest> GetAccountCreationRequestByProductID(int productId , string clientId);


    }
}
