using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Lookups
{
    public interface IVehicleMakerRepository : IRepository<VehicleMaker>
    {
        Task<List<VehicleMaker>> GetAll( CancellationToken token);

    }
}
