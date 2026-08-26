using NAQDI.AutoLeasing.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah
{
    [Table("VehicleSpecification")]
    public class VehicleSpecification : AuditEntity
    {

        [ForeignKey("VehicleDetail")]
        public long VehicleDetailId { set; get; }
        public VehicleDetail VehicleDetail { set; get; }
        public int VehicleSpecificationCode { set; get; }

    }
}
