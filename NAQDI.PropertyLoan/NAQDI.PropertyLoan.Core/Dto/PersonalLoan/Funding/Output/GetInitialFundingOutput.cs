using NAQDI.Core.Dto.Integraion.Funding;
using NAQDI.Core.Enum;
using System;
using System.Collections.Generic;

namespace NAQDI.Core.Dto.Funding.Output
{
    public class GetInitialFundingOutput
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

        public List<AttachmentDto> AttachmentFromFinanceProvider { get; set; }
        public List<AttachmentToUploadByClientOutPut> AttachmentToUploadByClient { get; set; }

    }
}
