using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CREDIT.Core.Entities.AccountCreation
{
    [Table(nameof(AccountActivationNotificationRequest))]
    public class AccountActivationNotificationRequest : FullAuditEntity
    {
        [StringLength(15)]
        public string ReferenceID { set; get; }
        public int StatusCode { set; get; }
        [StringLength(int.MaxValue, MinimumLength = 3)]
        public string ErrorMessage { set; get; }
        public int AccountStatus { set; get; }
        [StringLength(50)]
        public string ProductNameAr { set; get; }
        [StringLength(50)]
        public string ProductNameEn { set; get; }
        [StringLength(50)]
        public string ProductDescAr { set; get; }
        [StringLength(50)]
        public string ProductDescEn { set; get; }
    }
}
