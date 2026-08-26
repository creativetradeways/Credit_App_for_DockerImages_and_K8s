using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Providers
{
    [Table(nameof(Provider), Schema = "Prv")]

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
        public bool IsBank{ get; set; }


        #region PL
        [StringLength(500)]
        public string PLSubmitAttachmentUrl { set; get; }
        [StringLength(500)]
        public string PLInitialQuotaionUrl { set; get; }
        [StringLength(500)]
        public string PLQuotaionUrl { set; get; }
        [StringLength(500)]
        public string PLApprovalUrl { set; get; }
        #endregion

        #region Crd

        [StringLength(500)]
        public string CrdSubmitAttachmentUrl { set; get; }
        [StringLength(500)]
        public string CrdInitialQuotaionUrl { set; get; }
        [StringLength(500)]
        public string CrdQuotaionUrl { set; get; }
        [StringLength(500)]
        public string CrdApprovalUrl { set; get; }

        #endregion

        #region AL

        [StringLength(500)]
        public string ALSubmitAttachmentUrl { set; get; }
        [StringLength(500)]
        public string ALInitialQuotaionUrl { set; get; }
        [StringLength(500)]
        public string ALQuotaionUrl { set; get; }
        [StringLength(500)]
        public string AlApprovalUrl { set; get; }

        #endregion

        #region HL

        [StringLength(500)]
        public string HLSubmitAttachmentUrl { set; get; }
        [StringLength(500)]
        public string HLInitialQuotaionUrl { set; get; }
        [StringLength(500)]
        public string HLQuotaionUrl { set; get; }
        [StringLength(500)]
        public string HLApprovalUrl { set; get; }

        #endregion

        
        public int? ProviderTypeId { get; set; }
        public ProviderType ProviderType { get; set; }
    }
}
