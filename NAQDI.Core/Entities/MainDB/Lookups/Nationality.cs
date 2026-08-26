using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(Nationality), Schema = "Lkp")]
    public class Nationality : LookupEntity
    {
    }
}
