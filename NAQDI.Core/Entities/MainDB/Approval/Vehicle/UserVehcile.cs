using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Approval;

namespace CREDIT.Core.Entities.CREDIT.Approval.Vehicle
{
    [Table(nameof(UserVehcile), Schema = "AprvVcl")]
    public class UserVehcile : FullAuditEntity
    {
        [StringLength(15)]
        public string ExternalId { get; set; }
        [StringLength(15)]
        public string ReferenceId { get; set; }
        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        [StringLength(256)]
        public string UserName { get; set; }
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        public int ProductTypeId { get; set; }
        [StringLength(36)]
        public string QuotationNo { get; set; }
        public Provider Provider { set; get; }

        public int VehicleIdTypeCode { set; get; }
        public string VehicleId { set; get; }
        public DateTime Date { set; get; }
        public DateTime EstimatedVehicleDeliveryTime { set; get; }

        public DateTime DeliveredDate { set; get; }
        public User User { get; set; }

        public bool? IsContractSignedByNafith { get; set; }

        public ICollection<SignedLoanContractAttachment> SignedLoanContractAttachment { get; set; }
    }
}
