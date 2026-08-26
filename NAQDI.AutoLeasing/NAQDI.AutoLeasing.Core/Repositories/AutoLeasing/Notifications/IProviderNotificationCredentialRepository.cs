using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Notifications;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications
{
    public interface IProviderNotificationCredentialRepository : IRepository<ProviderNotificationCredential>
    {
        Task<ProviderNotificationCredential> GetCredentialsByKey(string key);
    }
}
