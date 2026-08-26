using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Vehicle
{
    [Table(nameof(VehicleSpecificationCode), Schema = "LkpVcl")]
    public class VehicleSpecificationCode : LookupEntity
    {
    }
      
}
