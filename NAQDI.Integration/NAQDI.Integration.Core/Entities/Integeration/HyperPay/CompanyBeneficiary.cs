using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Entities.Integeration.HyperPay
{
    [Table(nameof(CompanyBeneficiary), Schema = "Lkp")]
    public class CompanyBeneficiary
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string BeneficiaryName { get; set; }
        public string IBAN { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string SWIFTCODE { get; set; }
        public string AccountNo { get; set; }
    }
}
