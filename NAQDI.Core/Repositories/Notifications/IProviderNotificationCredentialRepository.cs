using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Notifications
{
    public interface IProviderNotificationCredentialRepository : IRepository<ProviderNotificationCredential>
    {
        Task<ProviderNotificationCredential> GetCredentialsByKey(string key);
    }
}
