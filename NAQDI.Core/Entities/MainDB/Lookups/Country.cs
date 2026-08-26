using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(Country), Schema = "Lkp")]
    public class Country : LookupEntity
    {
        public string Nationalities { get; set; }
        public string iso_alpha2_code { get; set; }
    }
}
