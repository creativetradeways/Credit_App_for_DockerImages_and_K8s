
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Inquiry;

namespace CREDIT.Core.Entities.AutoLeasing.Inquiry
{
    [Table(nameof(AdditionalDriver))]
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
