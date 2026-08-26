using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Approval
{
    [Table(nameof(FinalApprovalRequestAttachment), Schema = "Aprv")]
    public class FinalApprovalRequestAttachment : FullAuditEntity
    {

        [StringLength(50)]
        public string AttachmentName { set; get; }
        [StringLength(250)]
        public string AttachmentPath { set; get; }
        public byte[] AttachmentFile { set; get; }

        [ForeignKey(nameof(FinalApprovalRequest))]
        public long FinalApprovalRequestId { set; get; }
        public FinalApprovalRequest FinalApprovalRequest { set; get; }
        [ForeignKey(nameof(AttachmentFormat))]
        public int AttachmentCode { set; get; }

        public AttachmentFormat AttachmentFormat { set; get; }
    }
}
