

using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Repositories.Base;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Aqar
{
    public interface IAqarResponseRepository : IRepository<AqarResponse>
    {
        public Task<AqarResponse> GetByExternalId(string externalId);

    }
}
