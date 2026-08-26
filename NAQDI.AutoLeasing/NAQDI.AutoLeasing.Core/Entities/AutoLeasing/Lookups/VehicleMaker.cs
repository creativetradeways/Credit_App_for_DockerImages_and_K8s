using NAQDI.AutoLeasing.Core.Entities.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(VehicleMaker))]
    public class VehicleMaker : LookupEntity
    {
        public List<VehicleModel> VehicleModels { get; set; }
    }
}
