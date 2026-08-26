using NAQDI.AutoLeasing.Core.Entities.Base;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(VehicleModel))]
    public class VehicleModel : LookupEntity
    {
        [ForeignKey(nameof(VehicleMaker))]
        public int VehicleMakerId { get; set; }
        [JsonIgnore]
        public VehicleMaker VehicleMaker { get; set; }
    }
}
