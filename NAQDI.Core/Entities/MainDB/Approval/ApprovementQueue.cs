using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Global;

namespace CREDIT.Core.Entities.Approval
{
    [Table(nameof(ApprovementQueue), Schema = "Aprv")]
    public class ApprovementQueue : FullAuditEntity
    {
        public void SetCreationData(int ProductTypeId, string ServerIP, string UserId, string UserName, long FundingResponseId)
        {
            this.Id = 0;
            this.Channel = GlobalInfo.Channel?.ToString();
            this.CreateDate = DateTime.Now;

            this.ProductTypeId = ProductTypeId;
            this.ServerIP = ServerIP;
            this.UserId = UserId;
            this.UserName = UserName;
            this.FundingResponseId = FundingResponseId;
        }

        public void SetError(string ErrorDescription)
        {
            this.ErrorDescription = ErrorDescription;
            ProccessedOn = DateTime.Now;
            ProcessingTries += 1;
        }
        public void SetProcessedOn(DateTime? processedOn)
        {
            ProccessedOn = processedOn;
        }

        [StringLength(15)]
        public string ExternalId { get; set; }
        [StringLength(15)]
        public string ReferenceId { get; set; }
        [StringLength(36)]
        public string QuotationNo { get; set; }
        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; private set; }
        [StringLength(256)]
        public string UserName { get; private set; }
        [StringLength(10)]
        public string Key { get; set; }
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { private set; get; }
        public ProductType ProductType { set; get; }
        public int ProcessingTries { get; private set; }
        public string ServiceRequest { get; set; }
        public string ServiceResponse { get; set; }
        public double ServiceResponseTimeInSeconds { get; set; }
        [StringLength(10)]
        public string Channel { get; private set; }
        [StringLength(50)]
        public string ServerIP { get; private set; }
        public int ErrorCode { get; set; }
        public string ErrorDescription { get; private set; }
        public DateTime? ProccessedOn { get; private set; }
        public bool IsLocked { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime CancelationDate { get; set; }
        [StringLength(10)]
        public string CancelledBy { get; set; }

        public Provider Provider { set; get; }
        public User User { get; set; }

        public long FundingResponseId { get; private set; }
        public FundingResponse FundingResponse { get; set; }

        public string DecisionMadeByUserId { get; set; }
        public string? RequestStatus { get; set; }
        public string ReasonOfDecision { get; set; }
        public string OfferID { set; get; }
        public bool IsPaymentUsedForRequest { get; set; } = true;
    }
}
