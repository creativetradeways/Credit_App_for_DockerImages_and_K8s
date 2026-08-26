using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Sayarah
{
    public interface ISayarahRequestRepository : IRepository<SayarahRequest>
    {
        Task<SayarahRequest>  GetByExternalId(string externalId, CancellationToken token);
    }
}
