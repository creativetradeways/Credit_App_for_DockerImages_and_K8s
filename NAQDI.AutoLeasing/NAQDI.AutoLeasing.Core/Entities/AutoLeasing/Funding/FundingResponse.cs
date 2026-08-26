
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding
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
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }  
        public DateTime FirstPayment { set; get; }
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; } 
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

        public Provider Provider { set; get; }
        public FundingRequest FundingRequest { set; get; }
        public ICollection<FundingResponseAttachment> Attachmentfromfinanceprovider { set; get; }
        public ICollection<RequestedProviderAttachment> AttachmentToUploadByClient { set; get; }
     
   

    }
}
