using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah
{
    public interface ISayarahRequestRepository : IRepository<SayarahRequest>
    {
        Task<SayarahRequest>  GetByExternalId(string externalId);
    }
}
