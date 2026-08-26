using CREDIT.Core.Entities.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Vehicle
{
    [Table(nameof(VehicleMaker), Schema = "LkpVcl")]
    public class VehicleMaker : LookupEntity
    {
        public List<VehicleModel> VehicleModels { get; set; }

        [ForeignKey(nameof(VehicleSupplier))]
        public int VehicleSupplierId { get; set; }

        [JsonIgnore]
        public VehicleSupplier VehicleSupplier { get; set; }
    }
}
