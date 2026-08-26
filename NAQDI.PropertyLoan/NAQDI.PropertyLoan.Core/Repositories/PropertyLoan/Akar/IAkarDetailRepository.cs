
using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.Core.Repositories.PropertyLoan.Aqar
{
    public interface IAqarDetailRepository : IRepository<AqarDetail>
    {
        Task<AqarDetail> GetAqarDetailByRequestId(long id);
        Task<List<AqarDetail>> GetAqarDetailsListById(IEnumerable<long> enumerable);
    }
}
