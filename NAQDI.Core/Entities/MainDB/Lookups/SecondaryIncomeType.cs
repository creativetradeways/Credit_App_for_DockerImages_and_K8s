using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(SecondaryIncomeType), Schema = "Lkp")]
    public class SecondaryIncomeType : LookupEntity
    {
    }
}
