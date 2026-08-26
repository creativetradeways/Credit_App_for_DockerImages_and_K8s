using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Yakeen
{
    public interface IYakeenClientRepository : IRepository<YakeenClient>
    {
        Task<YakeenClient> GetYakeenClient(string clientId, string birthdate, CancellationToken token);
        Task<YakeenClient> GetLatestYakeenClient(string clientId, CancellationToken token);
    }
}
