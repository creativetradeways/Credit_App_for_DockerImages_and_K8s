using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.CREDIT.Funding.Credit;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Core.Entities. Providers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Funding
{
    [Table(nameof(FundingResponse), Schema = "Fnd")]
    public class FundingResponse : FullAuditEntity
    {
        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { set; get; }
        public ProductType ProductType { set; get; }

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
        public ICollection<FundingResponseAttachment> Attachmentfromfinanceprovider { set; get; }
        public ICollection<RequestedProviderAttachment> AttachmentToUploadByClient { set; get; }

        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }
        
        public DateTime FirstPayment { get; set; }
        public decimal DownPayments { get; set; }
        public decimal FinalPayments { get; set; }


        public decimal? TotalFees { set; get; }
        public decimal? ProfitAmount { get; set; }
        public decimal? RepaymentAmount { get; set; }
        public int? OfferValidity { set; get; }
        public string OfferID { set; get; }
        public bool IsOfferAccepted { set; get; }
        public string RejectionReason { set; get; }
        public bool IsPaymentUsed { set; get; }

        #region Vcl
        #endregion

        #region Crd
        public string CreditCardName { set; get; }
        public string CreditCardDescription { set; get; }
        public string CreditCardFeatures { set; get; }

        [ForeignKey(nameof(CreditCardsProduct))]
        public int? CreditCardsProductTypeId { set; get; }
        public CreditCardsProduct CreditCardsProductType { set; get; } 
    
        public ICollection<FundingFees> CreditCardFees { set; get; }
        public bool IsInititalFunding { get; set; }

        #endregion
    }
}
