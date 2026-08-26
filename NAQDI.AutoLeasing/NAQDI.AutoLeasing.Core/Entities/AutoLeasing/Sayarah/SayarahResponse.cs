using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;
using NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah
{
    [Table("SayarahResponse")]
    public class SayarahResponse :AuditEntity
    {
        [Key]
        public long Id { set; get; }
        public string ReferenceId { set; get; }
        public int StatusCode { get; set; }
        public string Errors { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public DateTime QuotationDate { set; get; }
        public List<VehicleDetail> VehicleDetails { set; get; }

        [ForeignKey("SayarahRequest")]
        public long SayarahRequestId { set; get; }
        public SayarahRequest SayarahRequest { set; get; }


    }
  }
