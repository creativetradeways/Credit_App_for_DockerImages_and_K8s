using NAQDI.AutoLeasing.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(Country))]
    public class Country : LookupEntity
    {
    }
}
