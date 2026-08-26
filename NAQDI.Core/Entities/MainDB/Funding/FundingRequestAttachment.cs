using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Funding
{
    [Table(nameof(FundingRequestAttachment), Schema = "Fnd")]
    public class FundingRequestAttachment : FullAuditEntity
    {
        private FundingRequestAttachment()
        {
                
        }
        public FundingRequestAttachment(AttachmentEnum? AttachmentCode, byte[] AttachmentFile, string AttachmentName)
        {
            this.AttachmentCode = AttachmentCode;
            this.AttachmentFile = AttachmentFile;
            this.AttachmentName = AttachmentName;
        }

        [StringLength(50)]
        public string AttachmentName { private set; get; }
        [StringLength(250)]
        public string AttachmentPath { set; get; }
        public byte[] AttachmentFile { private set; get; }

        [ForeignKey(nameof(FundingRequest))]
        public long FundingRequestId { set; get; }
        public FundingRequest FundingRequest { set; get; }

        public AttachmentEnum? AttachmentCode {private set; get; }

        public AttachmentFormat AttachmentFormat { set; get; }
        public int AttachmentFormatId { set; get; }

    }
}
