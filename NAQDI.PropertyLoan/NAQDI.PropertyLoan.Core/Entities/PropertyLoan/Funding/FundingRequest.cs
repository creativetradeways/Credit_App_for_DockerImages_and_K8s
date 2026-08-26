using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Inquiry;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Funding
{
    [Table(nameof(FundingRequest))]
    public class FundingRequest : FullAuditEntity
    {

        [StringLength(15)]
        public string ExternalId { set; get; } //from inquiry

        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryId { set; get; }

        [StringLength(10)]
        public string ClientId { set; get; }
        public InquiryRequest Inquiry { set; get; }


        [ForeignKey(nameof(InquiryRequest))]
        public long? AqarDetailId { set; get; }        
        public AqarDetail AqarDetail  { set; get; }

        public ICollection<FundingResponse> Responses { set; get; }
        public bool IsInititalRequest { get; set; }
        //public ICollection<FundingRequestAttachment> AttachmentToUploadByClient { set; get; }

    }
}
