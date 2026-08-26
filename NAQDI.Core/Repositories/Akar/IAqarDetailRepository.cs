using CREDIT.Core.Entities.Property;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Akar
{
    public interface IAqarDetailRepository : IRepository<AqarDetail>
    {
        Task<AqarDetail> GetAqarDetailByRequestId(long id, CancellationToken token);
        Task<List<AqarDetail>> GetAqarDetailsListById(IEnumerable<long> enumerable, CancellationToken token);
    }
}
