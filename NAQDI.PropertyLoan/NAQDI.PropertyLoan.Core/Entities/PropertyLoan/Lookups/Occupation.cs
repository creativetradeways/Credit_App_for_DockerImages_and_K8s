using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.Core.Entities.Base;

namespace NAQDI.Core.Entities.PropertyLoan.Lookups
{
    [Table(nameof(Occupation))]
    public class Occupation :LookupEntity
    {
        public bool? IsCitizen { get; set; }
        public bool? IsMale { get; set; }
    }
}
