using NAQDI.Core.Entities.PropertyLoan.AccountCreation;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.AccountCreation
{
    public interface IAccountCreationResponseRepository : IRepository<AccountCreationResponse>
    {
        Task<AccountCreationResponse> GetFirstOrDefault(string externalId);


    }
}
