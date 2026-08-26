using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Providers;
using NAQDI.Core.Entities.PropertyLoan.Users;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Approval
{
    [Table(nameof(FinalApprovalRequest))]
    public class FinalApprovalRequest : FullAuditEntity
    {
        [StringLength(30)]
        public string ReferenceId { get; set; }
        [StringLength(30)]
        public string MobileNumber { set; get; }
        [StringLength(150)]
        public string Email { set; get; }
        [StringLength(24)]
        public string ClientIBAN { set; get; }
        [StringLength(10)]
        public string ClientFinanceProviderCode { set; get; }
        [StringLength(150)]
        public string PostCode { get; set; }
        [StringLength(150)]
        public string City { get; set; }
        [StringLength(150)]
        public string Longitude { get; set; }
        [StringLength(150)]
        public string BuildingNumber { get; set; }
        [StringLength(150)]
        public string Latitude { get; set; }
        [StringLength(150)]
        public string District { get; set; }
        [StringLength(150)]
        public string District_L2 { get; set; }
        [StringLength(150)]
        public string AdditionalNumber { get; set; }
        [StringLength(150)]
        public string Street { get; set; }
        [StringLength(150)]
        public string City_L2 { get; set; }
        [StringLength(150)]
        public string UnitNumber { get; set; }
        [StringLength(150)]
        public string Street_L2 { get; set; }

        public string UserId { set; get; }
        [StringLength(10)]
        public string Key { get; set; }
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        public Provider Provider { set; get; }
        public User User { get; set; }
        public virtual ICollection<FinalApprovalRequestAttachment> Attachments { get; set; }




    }
}
