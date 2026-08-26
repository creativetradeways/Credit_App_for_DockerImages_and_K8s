using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Vehicle
{
    [Table("VehicleSpecification", Schema = "Vcl")]
    public class VehicleSpecification : AuditEntity
    {

        [ForeignKey("VehicleDetail")]
        public long VehicleDetailId { set; get; }
        public VehicleDetail VehicleDetail { set; get; }
        public int VehicleSpecificationCode { set; get; }

    }
}
