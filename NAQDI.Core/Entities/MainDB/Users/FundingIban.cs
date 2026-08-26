using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Core.Entities. Users
{
    public class FundingIban : Entity
    {
     
        public string Iban { get; set; }

        public string BankCode { set; get; }
        [StringLength(15)]

        public string ExternalId { set; get; }
        public long ProviderId { set; get; }

        public string ReferenceId { get; set; }
    }
}
