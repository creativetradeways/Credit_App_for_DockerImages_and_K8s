using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Funding.Output
{
    public class GetFundingOutputDto
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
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
        public string Key { set; get; }
        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }
        public long ProviderId { get; set; }



        #region Crd
        public string CreditCardName { set; get; }
        public string CreditCardDescription { set; get; }
        public string CreditCardFeatures { set; get; }
        public int CreditCardsProductTypeId { set; get; }
        public DateTime FirstPayment { get; set; }
        public ICollection<FundingFeesOutputDto> CreditCardFees { set; get; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
        public List<AttachmentToUploadByClientOutPut> AttachmentToUploadByClient { get; set; }
        #endregion
         
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; }  
        public VehicleDetailOutputDto VehicleDetail { set; get; }
    }
}
