using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(City))]
    public class City : LookupEntity
    {
        public string EnglishRegion { get; set; }
        public string ArabicRegion { get; set; }
    }
}
