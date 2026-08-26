using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Funding
{
    [Table(nameof(FundingResponseAttachment))]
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
