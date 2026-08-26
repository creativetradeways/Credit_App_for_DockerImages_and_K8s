using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Output;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah
{
    public interface IVehicleDetailRepository : IRepository<VehicleDetail>
    {
        Task<VehicleDetail> GetVehicleDetailByRequestId(long id);
        Task<List<VehicleDetail>> GetVehicleDetailsListById(IEnumerable<int> enumerable);
    }
}
