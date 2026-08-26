using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Providers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Funding
{
    [Table(nameof(FundingResponse))]
    public class FundingResponse : FullAuditEntity
    {
        [StringLength(15)]
        public string ReferenceId { set; get; }
        [StringLength(15)]
        public string ExternalId { set; get; }

        [ForeignKey(nameof(Provider))]
        public long ProviderId { set; get; } // bank or Finance company
        public string ProviderName { set; get; }

        [ForeignKey(nameof(FundingRequest))]
        public long FundingRequestId { set; get; }
        public int StatusCode { set; get; }
        public string Errors { set; get; }
        [StringLength(36)]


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

        public Provider Provider { set; get; }
        public FundingRequest FundingRequest { set; get; }
        public ICollection<FundingResponseAttachment> AttachmentFromFinanceProvider { set; get; }
        public ICollection<RequestedProviderAttachment> AttachmentToUploadByClient { set; get; }

        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }

    }
}
