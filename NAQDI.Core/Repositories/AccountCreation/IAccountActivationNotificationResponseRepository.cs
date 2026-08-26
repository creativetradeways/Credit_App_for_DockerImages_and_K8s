using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.AccountCreation
{
    public interface IAccountActivationNotificationResponseRepository : IRepository<AccountActivationNotificationResponse>
    {
        Task<AccountActivationNotificationResponse> GetFirstOrDefault(string externalId, CancellationToken token);

    }
}
