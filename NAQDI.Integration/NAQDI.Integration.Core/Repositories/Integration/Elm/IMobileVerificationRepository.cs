using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Elm
{
    public interface IMobileVerificationRepository : IRepository<MobileVerificationClient>
    {
        Task<MobileVerificationClient> GetMobileVerificationClient(string clientId, string phone, CancellationToken token);
    }
}
