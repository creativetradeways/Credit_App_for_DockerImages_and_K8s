using NAQDI.Core.Enum;
using System.Collections.Generic;
using System;
using NAQDI.Core.Entities.PropertyLoan.Funding;
using NAQDI.Core.Dto.Funding.Output;

namespace NAQDI.Core.Dto.Integraion.Funding
{
    public class FundingResponseDto
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public List<ErrorDto> Errors { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public DateTime FirstPayment { set; get; }
        public decimal DownPayments { get; set; }
        public decimal FinalPayments { get; set; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal AnnualInterest { set; get; }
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
    }
}