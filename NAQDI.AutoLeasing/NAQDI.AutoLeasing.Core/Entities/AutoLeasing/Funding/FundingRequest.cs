using NAQDI.AutoLeasing.Core.Entities.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding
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
        public ICollection<FundingResponse> Responses { set; get; }
        public long? SelectedVehicleId { get; set; }
        public bool IsInititalRequest { get; set; }
    }
}
