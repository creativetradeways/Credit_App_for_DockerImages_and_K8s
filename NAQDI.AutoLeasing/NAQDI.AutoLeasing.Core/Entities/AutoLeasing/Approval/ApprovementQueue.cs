using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval
{
    [Table(nameof(ApprovementQueue))]
    public class ApprovementQueue : FullAuditEntity
    {
        [StringLength(15)]
        public string ExternalId { get; set; }
        [StringLength(15)]
        public string ReferenceId { get; set; }
        [StringLength(36)]
        public string QuotationNo { get; set; }
        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        [StringLength(256)]
        public string UserName { get; set; }
        [StringLength(10)]
        public string Key { get; set; }
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        public int ProductTypeId { get; set; }
        public int ProcessingTries { get; set; }
        public string ServiceRequest { get; set; }
        public string ServiceResponse { get; set; }
        public double ServiceResponseTimeInSeconds { get; set; }
        [StringLength(10)]
        public string Channel { get; set; }
        [StringLength(50)]
        public string ServerIP { get; set; }
        public int ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public DateTime? ProccessedOn { get; set; }
        public bool IsLocked { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime CancelationDate { get; set; }
        [StringLength(10)]
        public string CancelledBy { get; set; }

        public Provider Provider { set; get; }
        public User User { get; set; }
        
        public long FundingResponseId { get; set; }
        public FundingResponse FundingResponse { get; set; }

    }
}
