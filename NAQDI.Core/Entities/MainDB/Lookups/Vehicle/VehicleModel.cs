using CREDIT.Core.Entities.Base;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Vehicle
{
    [Table(nameof(VehicleModel), Schema = "LkpVcl")]
    public class VehicleModel : LookupEntity
    {
        [ForeignKey(nameof(VehicleMaker))]
        public int VehicleMakerId { get; set; }
        [JsonIgnore]
        public VehicleMaker VehicleMaker { get; set; }
    }
}
