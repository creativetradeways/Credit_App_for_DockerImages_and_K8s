using NAQDI.Core.Entities.PropertyLoan.Notifications;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Notifications
{
    public interface IProviderNotificationCredentialRepository : IRepository<ProviderNotificationCredential>
    {
        Task<ProviderNotificationCredential> GetCredentialsByKey(string key);
    }
}
