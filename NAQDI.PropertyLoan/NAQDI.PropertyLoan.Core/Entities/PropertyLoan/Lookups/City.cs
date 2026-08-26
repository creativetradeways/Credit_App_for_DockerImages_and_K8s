using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.Core.Entities.Base;

namespace NAQDI.Core.Entities.PropertyLoan.Lookups
{
    [Table(nameof(City))]
    public class City : LookupEntity
    {
        public string EnglishRegion { get; set; }
        public string ArabicRegion { get; set; }
    }
}
