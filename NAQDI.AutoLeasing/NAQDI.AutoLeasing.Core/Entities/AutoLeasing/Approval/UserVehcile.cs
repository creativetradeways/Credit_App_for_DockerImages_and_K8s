using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;
using System.Collections.Generic;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval
{
    [Table(nameof(UserVehcile))]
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

    public class SignedLoanContractAttachment : FullAuditEntity
    {
        [ForeignKey(nameof(AttachmentFormat))]
        public int AttachmentCode { set; get; }
        public AttachmentFormat AttachmentFormat { set; get; }
        public string ReferenceId { set; get; }
        public string SignContractDetails { get; set; }
        public bool? IsContractSignedByNafith { get; set; }

        [StringLength(100)]
        public string AttachmentNameAr { set; get; }

        [StringLength(100)]
        public string AttachmentNameEn { set; get; }
        public string FileName { get; set; }

        [ForeignKey(nameof(UserVehcile))]
        public long UserVehcileId { get; set; }
        public virtual UserVehcile UserVehcile { get; set; }
    }
}
