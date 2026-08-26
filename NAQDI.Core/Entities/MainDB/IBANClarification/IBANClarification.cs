using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Funding;
using CREDIT.Core.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. IBANClarification
{
    [Table(nameof(IBANClarification), Schema = "Lkp")]

    public class IBANClarification : FullAuditEntity
    {
        [StringLength(50)]
        public string BankNameAr { set; get; }
        [StringLength(50)]
        public string BankNameEn { set; get; }

        [StringLength(10)]
        public string BankCode { get; set; }
   
    }
}
