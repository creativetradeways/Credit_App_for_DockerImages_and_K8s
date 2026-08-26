using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Approval
{
    [Table(nameof(FinalApprovalRequestAttachment))]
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
