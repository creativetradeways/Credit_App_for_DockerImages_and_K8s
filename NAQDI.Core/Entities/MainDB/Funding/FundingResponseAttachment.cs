using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Funding
{
    [Table(nameof(FundingResponseAttachment), Schema = "Fnd")]
    public class FundingResponseAttachment : FullAuditEntity
    {


        [ForeignKey(nameof(AttachmentFormat))]
        public int AttachmentCode { set; get; }
        public AttachmentFormat AttachmentFormat { set; get; }

        [StringLength(50)]
        public string AttachmentName { set; get; }
        

        [ForeignKey(nameof(FundingResponse))]
        public long FundingResponseId { set; get; }
        public FundingResponse FundingResponse { set; get; }

        public FromAttachmentTypeEnum? AttachmentType { get; set; } 
    }
} 
