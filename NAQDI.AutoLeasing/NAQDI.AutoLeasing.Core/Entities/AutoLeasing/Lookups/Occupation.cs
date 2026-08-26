using NAQDI.AutoLeasing.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(Occupation))]
    public class Occupation :LookupEntity
    {
        public bool? IsCitizen { get; set; }
        public bool? IsMale { get; set; }
    }
}
