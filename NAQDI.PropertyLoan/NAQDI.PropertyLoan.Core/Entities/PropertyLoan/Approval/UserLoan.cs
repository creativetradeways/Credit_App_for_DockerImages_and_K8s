using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Providers;
using NAQDI.Core.Entities.PropertyLoan.Users;
using System.Collections.Generic;

namespace NAQDI.Core.Entities.PropertyLoan.Approval
{
    [Table(nameof(UserLoan))]
    public class UserLoan : FullAuditEntity
    {
        [StringLength(15)]
        public string ExternalId { get; set; }
        [StringLength(15)]
        public string ReferenceId { get; set; }
        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        [StringLength(256)]
        public string UserName { get; set; }
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        public decimal LoanAmount { set; get; }
        public decimal Commission { set; get; }
        public bool IsAmountTransfered { get; set; }
        public DateTime DeliverDate { set; get; }
        public decimal DeliverAmount { set; get; }
        public bool IsCommissionTransfered { get; set; }
        public DateTime CommissionTransferedDate { set; get; }
        public int ProductTypeId { get; set; }
        [StringLength(36)]
        public string QuotationNo { get; set; }
        public Provider Provider { set; get; }
        public User User { get; set; }

        public bool? IsContractSignedByNafith { get; set; } 

        public ICollection<SignedLoanContractAttachment> SignedLoanContractAttachment { get; set; }

    }
}
