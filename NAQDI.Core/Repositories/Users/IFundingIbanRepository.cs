using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Base;

namespace CREDIT.Core.Repositories.Users
{
    public interface IFundingIbanRepository : IRepository<FundingIban>
    { 
        Task<FundingIban> GetUserIbanByExternalId(  string referenceId, CancellationToken token);

        Task<FundingIban> GetUserIban(string externalId , long providerId, CancellationToken token);

    }
}
