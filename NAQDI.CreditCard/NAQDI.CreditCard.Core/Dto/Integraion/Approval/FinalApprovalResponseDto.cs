using System;
using System.Collections.Generic;
using NAQDI.CreditCard.Core.Dto.Integraion.Funding;
using NAQDI.CreditCard.Core.Dto.CreditCard.Funding.Output;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Enum;

namespace NAQDI.CreditCard.Core.Dto.Integraion.Approval
{
    public class FinalApprovalResponseDto
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public List<ErrorDto> Errors { get; set; } 
        public string QuotationNo { get; set; }
        public DateTime FirstPayment { get; set; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public bool InterestRateType { get; set; }
        public string CreditCardName { get; set; }
        public int CreditCardType { get; set; }
        public string CreditCardDescription { get; set; }
        public List<FinalApprovalFeesDTO> CreditCardFees { get; set; }
        public string CreditCardFeatures { get; set; }


        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }


    }
}
