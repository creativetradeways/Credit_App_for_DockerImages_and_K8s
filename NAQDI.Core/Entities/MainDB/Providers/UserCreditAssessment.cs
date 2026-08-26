using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Providers
{
    [Table(nameof(UserCreditAssessment), Schema = "Prv")]
    public class UserCreditAssessment : TransationEntity
    {
        public UserCreditAssessment()
        {
            
        }
        public UserCreditAssessment( 
            long InquiryId, 
            long FundingRequestId, 
            long ProviderId,
            string ExternalId,
            string ClientId,
            int ClientIdTypeId,
            bool IsSaudi,
            int ProductTypeId,
            long CreditAssessmentId,
            string userId)
        {
            SetDBData(userId);
            this.InquiryId = InquiryId;
            this.FundingRequestId = FundingRequestId;
            this.ProviderId = ProviderId;
            this.ExternalId = ExternalId;
            this.ClientId = ClientId;
            this.ClientIdTypeId = ClientIdTypeId;
            this.IsSaudi = IsSaudi;
            this.ProductTypeId = ProductTypeId;
            this.AssessmentSuccess = false;
            this.CreditAssessmentId = CreditAssessmentId;
            
            this.AssessmentSuccess = false;
        }

        private void SetDBData(string userId)
        {
            this.Id = Guid.NewGuid().ToString();
            this.CreateDate = DateTime.Now;
            this.CreateUser = userId;
        }

        public bool AssessmentSuccess { get; set; }

        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryId { private set; get; }
        public virtual InquiryRequest InquiryRequest { get; private set; }


        [ForeignKey(nameof(FundingRequest))]
        public long FundingRequestId { private set; get; }
        public virtual FundingRequest FundingRequest { get; private set; }


        [ForeignKey(nameof(CreditAssessment))]
        public long CreditAssessmentId { private set; get; }
        public virtual CreditAssessment CreditAssessment { get; private set; }

        
        //[ForeignKey(nameof(Provider))]
        public long ProviderId { get; private set; }
        //public virtual Provider Provider { get; private set; }

        
        [StringLength(15)]
        public string ExternalId { private set; get; } //from inquiry

        
        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { get; private set; }
        public virtual ProductType ProductType { get; private set; }


        [StringLength(10)]
        public string ClientId { private set; get; }


        public bool IsSaudi { get; set; }

        
        [ForeignKey(nameof(ClientIdType))]
        public int ClientIdTypeId { get; private set; }
        public virtual ClientIdType ClientIdType { get; private set; }


        public bool MinSalaryAccepted { get; set; }
        public bool MinFinancingPeriodMonthsAccepted { get; set; }
        
        public bool MinAgeYearsAccepted { get; set; }
        public bool MaxAgeYearsAccepted { get; set; }
        public bool MinWorkingMonthsAccepted { get; set; }
        public bool MaxFinancingPeriodMonthsAccepted { get; set; }
        public bool MinLoanAmountAccepted { get; set; }
        public bool MaxLoanAmountAccepted { get; set; }
        public bool MilitaryRetirementAgeAccepted { get; set; }
        public bool MinSimahScoreAccepted { get; set; }
    }
}
