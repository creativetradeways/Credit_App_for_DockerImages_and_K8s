using CREDIT.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.CREDIT.Vehicle
{
    [Table("SayarahResponse", Schema = "Vcl")]
    public class SayarahResponse :AuditEntity
    {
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
