using NAQDI.CreditCard.Core.Enum;
using System.Collections.Generic;
using System;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Dto.CreditCard.Funding.Output;

namespace NAQDI.CreditCard.Core.Dto.Integraion.Funding
{
    public class FundingResponseDto
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public List<ErrorDto> Errors { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public DateTime FirstPayment { get; set; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public bool InterestRateType { set; get; }
        public string CreditCardName { set; get; }
        public int CreditCardType { set; get; }
        public string CreditCardDescription { set; get; }
        public string CreditCardFeatures { set; get; }
        public ICollection<FundingFeesDto> CreditCardFees { set; get; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
        public List<AttachmentToUploadByClientOutPut> AttachmentToUploadByClient { get; set; }
        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }
    

    }
}
