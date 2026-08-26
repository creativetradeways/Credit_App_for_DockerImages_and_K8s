using System;
using System.Collections.Generic;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities. Funding;
using CREDIT.Core.Enum;

namespace CREDIT.Core.Dto.Integraion.Approval
{
    public class FinalApprovalResponseDto
    { 

        public string ReferenceId { set; get; }
        public StatusCodeEnum StatusCode { set; get; }
        public List<ErrorDto> Errors { get; set; }
        public string QuotationNo { set; get; }
        public DateTime FirstPayment { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal AnnualInterest { set; get; }
        public decimal AmountFinancing { set; get; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { set; get; }
        public decimal ProfitRate { set; get; }
        public long FinancePeriod { set; get; }
        public bool InterestRateType { set; get; } //Is it Fixed interest -> Is it Fixed interest

        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }



        #region Crd
        public string CreditCardName { get; set; }
        public int CreditCardType { get; set; }
        public string CreditCardDescription { get; set; }
        public List<FinalApprovalFeesDTO> CreditCardFees { get; set; }
        public string CreditCardFeatures { get; set; }
        #endregion

         
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; }
         

    }

 
}
