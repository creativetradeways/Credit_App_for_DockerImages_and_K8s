
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry
{
    [Table(nameof(InitInquiry))]
    public class InitInquiry : Entity
    {
        [StringLength(10)]
        public string ClientId { get; set; }

        [StringLength(10)]
        public string ClientDateOfBirth { get; set; }
        public DateTime CreationDate { get; set; }

        public long? YakeenId { get; set; }
        public long? DakhleeId { get; set; }


        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        public User User { set; get; }


        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { set; get; }
        public ProductType ProductType { set; get; }

        public long? BlackListServiceRequestId { get; set; }
    }
}
