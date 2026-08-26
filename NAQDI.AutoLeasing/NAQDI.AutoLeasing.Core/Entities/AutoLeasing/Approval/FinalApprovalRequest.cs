using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval
{
    [Table(nameof(FinalApprovalRequest))]
    public class FinalApprovalRequest : FullAuditEntity
    {
        [StringLength(15)]
        public string ReferenceId { get; set; }

        [StringLength(50)]
        public string MobileNumber { set; get; }
        [StringLength(50)]
        public string Email { set; get; }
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
