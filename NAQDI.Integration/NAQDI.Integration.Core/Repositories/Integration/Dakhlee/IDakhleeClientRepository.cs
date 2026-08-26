using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Dakhlee
{
    public interface IDakhleeClientRepository : IRepository<DakhleeClient>
    {
        Task<List<DakhleeClient>> GetAllDakhleeData(string clientId, CancellationToken token);
        Task<DakhleeClient> GetDakhleeClient(string clientId, CancellationToken token);
    }
}
