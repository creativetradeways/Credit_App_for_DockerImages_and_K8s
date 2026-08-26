using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups
{
    public interface IVehicleMakerRepository : IRepository<VehicleMaker>
    {
        Task<List<VehicleMaker>> GetAll();

    }
}
