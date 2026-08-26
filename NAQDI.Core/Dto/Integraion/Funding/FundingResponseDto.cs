using CREDIT.Core.Enum;
using System.Collections.Generic;
using System;
using CREDIT.Core.Entities. Funding;
using CREDIT.Core.Dto. Funding.Output;
using CREDIT.Core.Dto.Integraion.Funding;

namespace CREDIT.Core.Dto.Integraion.Funding
{
    public class FundingResponseDto
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public List<ErrorDto> Errors { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public DateTime FirstPayment { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal AnnualInterest { set; get; }
        public decimal FlatRate { get; set; }
        public decimal AmountFinancing { get; set; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { get; set; }
        public decimal ProfitRate { get; set; }
        public int FinancePeriod { get; set; }
        public bool InterestRateType { set; get; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
        public List<AttachmentToUploadByClientOutPut> AttachmentToUploadByClient { get; set; }

        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }


        #region Crd
        public string CreditCardName { set; get; }
        public int CreditCardType { set; get; }
        public string CreditCardDescription { set; get; }
        public string CreditCardFeatures { set; get; }
        public ICollection<FundingFeesDto> CreditCardFees { set; get; }
        #endregion

        #region AL
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; }
        #endregion
        public decimal? TotalFees { set; get; }
        public decimal? ProfitAmount { get; set; }
        public decimal? RepaymentAmount { get; set; }
        public int? OfferValidity { set; get; }
        public string OfferID { set; get; }
    }

}