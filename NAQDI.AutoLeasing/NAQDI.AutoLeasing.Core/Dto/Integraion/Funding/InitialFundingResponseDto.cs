
using System.Collections.Generic;
using System;
using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Output;
using NAQDI.AutoLeasing.Core.Enum;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Funding
{
    public class InitialFundingResponseDto
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public List<ErrorDto> Errors { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }

        public DateTime FirstPayment { set; get; }
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal Annualinterest { set; get; }
        public decimal AmountFinancing { set; get; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { set; get; }
        public decimal ProfitRate { set; get; }
        public int FinancePeriod { set; get; }
        public bool InterestRateType { set; get; }
        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
        public List<AttachmentToUploadByClientOutPut> AttachmentToUploadByClient { get; set; }
         
    }
}
