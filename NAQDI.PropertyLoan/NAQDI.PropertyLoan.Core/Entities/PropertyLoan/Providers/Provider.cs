using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Providers
{
    [Table("Provider")]
    public class Provider : FullAuditEntity
    {
        [StringLength(50)]
        public string NameAr { set; get; }
        [StringLength(50)]
        public string NameEn { set; get; }

        [StringLength(10)]
        public string Key { get; set; }
        [StringLength(2)]
        public string BankCode { set; get; }
        public string DescriptionAr { set; get; }
        public string DescriptionEn { set; get; }
        [StringLength(500)]
        public string SubmitAttachmentUrl { set; get; }
        [StringLength(500)]
        public string InitialQuotaionUrl { set; get; }
        [StringLength(500)]
        public string QuotaionUrl { set; get; }
        [StringLength(500)]
        public string ApprovalUrl { set; get; }

        [StringLength(250)]
        public string Token { set; get; }

        public int MaxTrials { get; set; }
        public DateTime? LastStart { get; set; }
        public DateTime? LastEnd { get; set; }
        public DateTime? LastSuccess { get; set; }
        public bool IsActive { get; set; }
        public string Email { set; get; }
        public string PhoneNumber { set; get; }
        public virtual ICollection<FundingResponse> FundingResponses { get; set; }
        public string VatNumber { get; set; }
        public string CrNumber { get; set; }
        public string Address { get; set; }
    }
}
