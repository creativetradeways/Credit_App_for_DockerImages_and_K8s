using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Vehicle
{
    [Table(nameof(VehicleEngineSize), Schema = "LkpVcl")]
    public class VehicleEngineSize : LookupEntity
    {
    }
      
}
