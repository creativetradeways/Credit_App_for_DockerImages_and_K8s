using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(City), Schema = "Lkp")]
    public class City : LookupEntity
    {
        public string EnglishRegion { get; set; }
        public string ArabicRegion { get; set; }
    }
}
