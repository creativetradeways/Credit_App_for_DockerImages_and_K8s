using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Entities. Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Inquiry
{
    [Table(nameof(InitInquiry), Schema ="Inq")]
    public class InitInquiry : Entity
    {
        public static InitInquiry CreateInquiry(string ClientId, string ClientDateOfBirth, int ProductTypeId, string UserId)
        {
            if (string.IsNullOrEmpty(ClientId) ||
                string.IsNullOrEmpty(ClientDateOfBirth) ||
                ProductTypeId < 1)
            {
                throw new AppException(ExceptionEnum.FieldIsRequired);
            }

            var obj = new InitInquiry
            {
                ClientId = ClientId,
                ClientDateOfBirth = ClientDateOfBirth,
                CreationDate = DateTime.Now,
                UserId = UserId,
                ProductTypeId = ProductTypeId,
            };

            return obj;
        }
        [StringLength(10)]
        public string ClientId { get; private set; }

        [StringLength(10)]
        public string ClientDateOfBirth { get; private set; }
        public DateTime CreationDate { get; private set; }

        public long? YakeenId { get; set; }
        public long? DakhleeId { get; set; }


        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; private set; }
        public User User { set; get; }


        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { get; private set; }
        public ProductType ProductType { set; get; }

        public long? BlackListServiceRequestId { get; set; }
    }
}
