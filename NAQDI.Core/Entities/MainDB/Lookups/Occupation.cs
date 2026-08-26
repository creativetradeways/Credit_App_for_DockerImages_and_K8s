using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(Occupation), Schema = "Lkp")]
    public class Occupation :LookupEntity
    {
        public bool? IsCitizen { get; set; }
        public bool? IsMale { get; set; }
    }
}
