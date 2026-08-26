using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.Approval;

namespace CREDIT.Core.Entities.CREDIT.Approval.Credit
{
    [Table(nameof(UserCreditCard), Schema = "AprvCrd")]
    public class UserCreditCard : FullAuditEntity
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
        public DateTime TransferDate { set; get; }
        public DateTime DeliverProduct { set; get; }
        public int ProductTypeId { get; set; }
        [StringLength(36)]
        public string QuotationNo { get; set; }
        public Provider Provider { set; get; }
        public User User { get; set; }

        public bool? IsContractSignedByNafith { get; set; }

        public ICollection<SignedLoanContractAttachment> SignedLoanContractAttachment { get; set; }
    }
}
