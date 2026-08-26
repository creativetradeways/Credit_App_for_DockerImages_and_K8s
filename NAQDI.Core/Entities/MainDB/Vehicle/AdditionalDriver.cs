
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Inquiry;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Vehicle
{
    [Table(nameof(AdditionalDriver), Schema ="Vcl")]
    public class AdditionalDriver : FullAuditEntity
    {

        [StringLength(15)]
        public string DriverId { set; get; }
        public string ExternalId { set; get; }
        public string DateOfBirth { set; get; }
        public int PermissibleDrivingRatio { set; get; }

        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryRequestId { set; get; }
        public InquiryRequest InquiryRequest { set; get; }

    }
}
