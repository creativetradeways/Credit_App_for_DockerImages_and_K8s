using System.Threading.Tasks;
using NAQDI.Core.Entities.PropertyLoan.Users;
using NAQDI.Core.Repositories.Base;

namespace NAQDI.Core.Repositories.PropertyLoan.Users
{
    public interface IFundingIbanRepository : IRepository<FundingIban>
    { 
        Task<FundingIban> GetUserIbanByExternalId(  string referenceId);

        Task<FundingIban> GetUserIban(string externalId , long providerId);

    }
}
