using NAQDI.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Entities.PropertyLoan.Users
{
    public class FundingIban : Entity
    {
        [StringLength(50)]
        public string Iban { get; set; }

        public string BankCode { set; get; }
        [StringLength(15)]

        public string ExternalId { set; get; }
        public long ProviderId { set; get; }
    }
}
