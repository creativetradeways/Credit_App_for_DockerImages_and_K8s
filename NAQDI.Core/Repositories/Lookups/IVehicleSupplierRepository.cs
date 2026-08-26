using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Repositories.Base;

namespace CREDIT.Core.Repositories.Lookups
{
    public interface IVehicleSupplierRepository : IRepository<VehicleSupplier>
    {
        //Task<List<VehicleSupplier>> GetAll(CancellationToken token);

    }
}
