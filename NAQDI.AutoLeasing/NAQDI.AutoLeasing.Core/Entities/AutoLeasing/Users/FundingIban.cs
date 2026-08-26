
using NAQDI.AutoLeasing.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users
{
    public class FundingIban : Entity
    {
        [StringLength(50)]
        public string Iban { get; set; }

        public string BankCode { set; get; }
        [StringLength(15)]

        public string ReferenceId { set; get; }
    }
}
