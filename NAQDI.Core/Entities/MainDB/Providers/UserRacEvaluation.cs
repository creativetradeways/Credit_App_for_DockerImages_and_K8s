using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(UserRacEvaluation), Schema = "Prv")]
    public class UserRacEvaluation : TransationEntity
    {
        public UserRacEvaluation()
        {
        }

        public UserRacEvaluation(
            long inquiryId,
            long fundingRequestId,
            long providerId,
            string externalId,
            string clientId,
            int clientIdTypeId,
            bool isSaudi,
            int productTypeId,
            long racCriteriaId,
            string userId)
        {
            SetDBData(userId);
            this.InquiryId = inquiryId;
            this.FundingRequestId = fundingRequestId;
            this.ProviderId = providerId;
            this.ExternalId = externalId;
            this.ClientId = clientId;
            this.ClientIdTypeId = clientIdTypeId;
            this.IsSaudi = isSaudi;
            this.ProductTypeId = productTypeId;
            this.RacCriteriaId = racCriteriaId;
            this.IsEligible = false;
        }

        private void SetDBData(string userId)
        {
            this.Id = Guid.NewGuid().ToString();
            this.CreateDate = DateTime.Now;
            this.CreateUser = userId;
        }

        public bool IsEligible { get; set; }

        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryId { private set; get; }
        public virtual InquiryRequest InquiryRequest { get; private set; }

        [ForeignKey(nameof(FundingRequest))]
        public long FundingRequestId { private set; get; }
        public virtual FundingRequest FundingRequest { get; private set; }

        [ForeignKey(nameof(RacCriteria))]
        public long RacCriteriaId { private set; get; }
        public virtual RacCriteria RacCriteria { get; private set; }

        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; private set; }
        public virtual Provider Provider { get; private set; }

        [StringLength(15)]
        public string ExternalId { private set; get; }

        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { get; private set; }
        public virtual ProductType ProductType { get; private set; }

        [StringLength(10)]
        public string ClientId { private set; get; }

        public bool IsSaudi { get; set; }

        [ForeignKey(nameof(ClientIdType))]
        public int ClientIdTypeId { get; private set; }
        public virtual ClientIdType ClientIdType { get; private set; }

        // Individual criterion flags
        public bool MinSalaryAccepted { get; set; }
        public bool LengthOfServiceAccepted { get; set; }
        public bool BasicToGrossAccepted { get; set; }
        public bool SimahScoreAccepted { get; set; }
        public bool ChequesAccepted { get; set; }
        public bool CourtCasesAccepted { get; set; }
        public bool WriteOffAccepted { get; set; }
        public bool MaxFinanceAmountAccepted { get; set; }
        public bool DelinquencyRulesAccepted { get; set; }

        // Detailed evaluation results (stored as JSON)
        [Column(TypeName = "nvarchar(max)")]
        public string EvaluationDetails { get; set; }

        public DateTime EvaluatedDate { get; set; }
    }
}
