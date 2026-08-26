using NAQDI.AutoLeasing.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah
{
    [Table("SayarahRequest")]
    public class SayarahRequest : AuditEntity
    {
        [Key]
        public long Id { set; get; }
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }
        public string ClientId { set; get; }
        public string VehicleMakerCode { set; get; }
        public string VehicleModelCode { set; get; }
        public int VehicleModelYear { set; get; }
        public bool NewVehicle { set; get; }
        public List<SayarahResponse> SayarahResponse { set; get;}
    }
}
