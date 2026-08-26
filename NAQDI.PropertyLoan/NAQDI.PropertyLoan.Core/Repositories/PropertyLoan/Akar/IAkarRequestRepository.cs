
using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;
namespace NAQDI.Core.Repositories.PropertyLoan.Aqar
{
    public interface IAqarRequestRepository : IRepository<AqarRequest>
    {
        Task<AqarRequest>  GetByExternalId(string externalId);
    }
}
