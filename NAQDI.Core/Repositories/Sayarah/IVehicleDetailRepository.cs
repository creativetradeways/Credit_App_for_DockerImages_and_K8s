using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Sayarah
{
    public interface IVehicleDetailRepository : IRepository<VehicleDetail>
    {
        Task<VehicleDetail> GetVehicleDetailByRequestId(long id, CancellationToken token);
        Task<List<VehicleDetail>> GetVehicleDetailsListById(IEnumerable<int> enumerable, CancellationToken token);
        Task<VehicleDetail> GetVehicleValueById(long VehicleId, CancellationToken token);
    }
}
