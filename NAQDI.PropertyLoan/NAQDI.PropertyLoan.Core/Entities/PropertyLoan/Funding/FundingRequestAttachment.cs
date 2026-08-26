using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Funding
{
    [Table(nameof(FundingRequestAttachment))]
    public class FundingRequestAttachment : FullAuditEntity
    {

        [StringLength(50)]
        public string AttachmentName { set; get; }
        [StringLength(250)]
        public string AttachmentPath { set; get; }
        public byte[] AttachmentFile { set; get; }

        [ForeignKey(nameof(FundingRequest))]
        public long FundingRequestId { set; get; }
        public FundingRequest FundingRequest { set; get; }

        public AttachmentEnum? AttachmentCode { set; get; }

        public AttachmentFormat AttachmentFormat { set; get; }
        public int AttachmentFormatId { set; get; }

    }
}
